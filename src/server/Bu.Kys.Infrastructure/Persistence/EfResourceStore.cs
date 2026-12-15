using System.Linq.Expressions;
using System.Reflection;
using Bu.Kys.Application.Common;
using Bu.Kys.Application.Resources;
using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// <see cref="ResourceCatalog"/> tanımlarındaki tablolara genel erişim. Varlık türü çalışma anında bilindiği için
/// sorgular ifade ağaçlarıyla kurulur; yine de hepsi parametreli SQL'e çevrilir.
/// </summary>
public sealed class EfResourceStore(KysDbContext db) : IResourceStore
{
    /// <summary>API çıktısına hiçbir zaman konmayan alanlar.</summary>
    private static readonly HashSet<string> HiddenProperties = ["PasswordHash", "TokenHash"];

    private static readonly MethodInfo ListMethod = typeof(EfResourceStore).GetMethod(nameof(ListTypedAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;
    private static readonly MethodInfo FindMethod = typeof(EfResourceStore).GetMethod(nameof(FindTypedAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;
    private static readonly MethodInfo OptionsMethod = typeof(EfResourceStore).GetMethod(nameof(OptionsTypedAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;
    private static readonly MethodInfo JoinsMethod = typeof(EfResourceStore).GetMethod(nameof(JoinTargetsAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;
    private static readonly MethodInfo RemoveJoinsMethod = typeof(EfResourceStore).GetMethod(nameof(RemoveJoinsAsync), BindingFlags.NonPublic | BindingFlags.Instance)!;

    public Task<ResourcePage> ListAsync(ResourceDefinition definition, ResourceQuery query, IReadOnlyCollection<Guid>? confidentialUnits, CancellationToken ct) =>
        (Task<ResourcePage>)ListMethod.MakeGenericMethod(definition.EntityType).Invoke(this, [definition, query, confidentialUnits, ct])!;

    public async Task<IDictionary<string, object?>?> GetAsync(ResourceDefinition definition, Guid id, CancellationToken ct)
    {
        var entity = await FindAsync(definition.EntityType, id, tracking: false, ct);
        if (entity is null) return null;
        var record = ToRecord(entity);
        await AddMultiValuesAsync(definition, [record], ct);
        return record;
    }

    public async Task<bool> ExistsAsync(ResourceDefinition definition, Guid id, CancellationToken ct) =>
        await FindAsync(definition.EntityType, id, tracking: false, ct) is not null;

    public Task<IReadOnlyList<ResourceOption>> OptionsAsync(ResourceDefinition definition, CancellationToken ct) =>
        (Task<IReadOnlyList<ResourceOption>>)OptionsMethod.MakeGenericMethod(definition.EntityType).Invoke(this, [definition, ct])!;

    public async Task<Guid> CreateAsync(ResourceDefinition definition, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        var entity = Activator.CreateInstance(definition.EntityType, nonPublic: true)!;
        var id = Guid.NewGuid();
        Set(entity, "Id", id);
        if (definition.EntityType.GetProperty("IsActive") is not null && !values.ContainsKey("IsActive")) Set(entity, "IsActive", true);
        if (definition.EntityType.GetProperty("CreatedAtUtc")?.PropertyType == typeof(DateTimeOffset) && !values.ContainsKey("CreatedAtUtc"))
            Set(entity, "CreatedAtUtc", DateTimeOffset.UtcNow);
        Apply(definition, entity, values);
        db.Add(entity);
        await ReplaceJoinsAsync(definition, id, values, ct);
        await SaveAsync(ct);
        return id;
    }

    public async Task UpdateAsync(ResourceDefinition definition, Guid id, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        var entity = await FindAsync(definition.EntityType, id, tracking: true, ct) ?? throw new NotFoundException("Kayıt bulunamadı.");
        Apply(definition, entity, values);
        if (definition.EntityType.GetProperty("UpdatedAtUtc") is not null) Set(entity, "UpdatedAtUtc", DateTimeOffset.UtcNow);
        await ReplaceJoinsAsync(definition, id, values, ct);
        await SaveAsync(ct);
    }

    public async Task DeleteAsync(ResourceDefinition definition, Guid id, CancellationToken ct)
    {
        var entity = await FindAsync(definition.EntityType, id, tracking: true, ct) ?? throw new NotFoundException("Kayıt bulunamadı.");
        if (definition.EntityType.GetProperty("IsActive") is not null)
        {
            Set(entity, "IsActive", false);
            if (definition.EntityType.GetProperty("UpdatedAtUtc") is not null) Set(entity, "UpdatedAtUtc", DateTimeOffset.UtcNow);
        }
        else
        {
            await ReplaceJoinsAsync(definition, id, definition.Fields.Where(f => f.Link is not null)
                .ToDictionary(f => f.Name, _ => (object?)new List<Guid>()), ct);
            db.Remove(entity);
        }
        await SaveAsync(ct);
    }

    public async Task<UserScope> GetUserScopeAsync(Guid userId, IReadOnlySet<string> permissions, CancellationToken ct)
    {
        var units = await db.UserRoles.AsNoTracking().Where(x => x.UserId == userId).Select(x => x.UnitId).ToListAsync(ct);
        return new UserScope(userId, permissions, units.Any(x => x is null), units.OfType<Guid>().Distinct().ToList());
    }

    public async Task<bool> IsWithinRestrictionWindowAsync(string scope, DateOnly today, CancellationToken ct)
    {
        var windows = db.Set<EditRestrictionWindow>().AsNoTracking().Where(x => x.Scope == scope);
        return !await windows.AnyAsync(ct) || await windows.AnyAsync(x => x.StartsOn <= today && x.EndsOn >= today, ct);
    }

    public async Task AddApprovalLogAsync(string resourceKey, Guid recordId, string action, string? note, Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        db.Add(new ApprovalLog { Id = Guid.NewGuid(), ResourceKey = resourceKey, RecordId = recordId, Action = action, Note = note, UserId = userId, CreatedAtUtc = now });
        await SaveAsync(ct);
    }

    public async Task AddActivityLogAsync(string resourceKey, Guid recordId, string action, string summary, Guid? unitId, Guid? userId, DateTimeOffset now, CancellationToken ct)
    {
        db.Add(new ActivityLog
        {
            Id = Guid.NewGuid(), ResourceKey = resourceKey, RecordId = recordId, Action = action,
            Summary = summary.Length > 500 ? summary[..500] : summary, UnitId = unitId, UserId = userId, CreatedAtUtc = now,
        });
        await SaveAsync(ct);
    }

    public async Task AddRevisionAsync(string resourceKey, Guid recordId, int revisionNo, string snapshotJson, Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        db.Add(new RecordRevision
        {
            Id = Guid.NewGuid(), OwnerType = resourceKey, OwnerId = recordId, RevisionNo = revisionNo, Snapshot = snapshotJson,
            Summary = $"Revizyon {revisionNo}", RevisedByUserId = userId, RevisedAtUtc = now,
        });
        await SaveAsync(ct);
    }

    public async Task<IReadOnlyList<HistoryEntry>> GetHistoryAsync(string resourceKey, Guid recordId, CancellationToken ct)
    {
        var approvals = await (
            from log in db.Set<ApprovalLog>().AsNoTracking()
            where log.ResourceKey == resourceKey && log.RecordId == recordId
            join user in db.Users.AsNoTracking() on log.UserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            select new HistoryEntry("approval", log.Action, log.Note, user != null ? user.FullName : null, log.CreatedAtUtc)).ToListAsync(ct);
        var revisions = await (
            from revision in db.Set<RecordRevision>().AsNoTracking()
            where revision.OwnerType == resourceKey && revision.OwnerId == recordId
            join user in db.Users.AsNoTracking() on revision.RevisedByUserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            select new HistoryEntry("revision", "revise", revision.Summary, user != null ? user.FullName : null, revision.RevisedAtUtc)).ToListAsync(ct);
        return [.. approvals.Concat(revisions).OrderByDescending(x => x.At)];
    }

    public async Task<IReadOnlyList<FileResponse>> ListFilesAsync(string ownerType, Guid ownerId, CancellationToken ct) =>
        await (
            from file in db.Set<Attachment>().AsNoTracking()
            where file.OwnerType == ownerType && file.OwnerId == ownerId
            join user in db.Users.AsNoTracking() on file.UploadedByUserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            orderby file.UploadedAtUtc descending
            select new FileResponse(file.Id, file.FileName, file.ContentType, file.SizeBytes, user != null ? user.FullName : null, file.UploadedAtUtc))
            .ToListAsync(ct);

    public async Task<Guid> AddFileAsync(string ownerType, Guid ownerId, string fileName, string storagePath, string? contentType, long size, Guid userId, DateTimeOffset now, CancellationToken ct)
    {
        var file = new Attachment
        {
            Id = Guid.NewGuid(), OwnerType = ownerType, OwnerId = ownerId, FileName = fileName, StoragePath = storagePath,
            ContentType = contentType?.Length > 120 ? null : contentType, SizeBytes = size, UploadedByUserId = userId, UploadedAtUtc = now,
        };
        db.Add(file);
        await SaveAsync(ct);
        return file.Id;
    }

    public async Task<(string OwnerType, Guid OwnerId, string FileName, string StoragePath, string? ContentType)?> GetFileAsync(Guid fileId, CancellationToken ct)
    {
        var file = await db.Set<Attachment>().AsNoTracking().SingleOrDefaultAsync(x => x.Id == fileId, ct);
        return file is null ? null : (file.OwnerType, file.OwnerId, file.FileName, file.StoragePath, file.ContentType);
    }

    public async Task DeleteFileAsync(Guid fileId, CancellationToken ct)
    {
        await db.DeleteWhereAsync(db.Set<Attachment>().Where(x => x.Id == fileId), ct);
    }

    // ── Genel sorgular ─────────────────────────────────────────────

    private async Task<ResourcePage> ListTypedAsync<T>(ResourceDefinition definition, ResourceQuery query, IReadOnlyCollection<Guid>? confidentialUnits, CancellationToken ct)
        where T : class
    {
        IQueryable<T> source = db.Set<T>().AsNoTracking();
        var parameter = Expression.Parameter(typeof(T), "x");

        if (!query.IncludeInactive && typeof(T).GetProperty("IsActive") is not null)
            source = source.Where(Expression.Lambda<Func<T, bool>>(Expression.Property(parameter, "IsActive"), parameter));

        foreach (var (name, raw) in query.Filters ?? new Dictionary<string, string>())
        {
            var property = typeof(T).GetProperties().FirstOrDefault(p => JsonNames.Camel(p.Name) == name && !HiddenProperties.Contains(p.Name));
            if (property is null) throw new ArgumentException($"'{name}' alanına göre süzülemez.");
            var value = ParseFilter(property.PropertyType, raw);
            var body = Expression.Equal(Expression.Property(parameter, property), Expression.Constant(value, property.PropertyType));
            source = source.Where(Expression.Lambda<Func<T, bool>>(body, parameter));
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = Expression.Constant(query.Search.Trim().ToLowerInvariant());
            Expression? any = null;
            foreach (var field in definition.Fields.Where(f => f.Kind is FieldKind.Text or FieldKind.LongText))
            {
                var property = Expression.Property(parameter, field.Name);
                var contains = Expression.AndAlso(
                    Expression.NotEqual(property, Expression.Constant(null, typeof(string))),
                    Expression.Call(Expression.Call(property, nameof(string.ToLower), Type.EmptyTypes), nameof(string.Contains), Type.EmptyTypes, term));
                any = any is null ? contains : Expression.OrElse(any, contains);
            }
            if (any is not null) source = source.Where(Expression.Lambda<Func<T, bool>>(any, parameter));
        }

        if (confidentialUnits is not null && source is IQueryable<QualityDocument> documents)
        {
            var units = confidentialUnits.ToList();
            source = (IQueryable<T>)documents.Where(d => d.Confidentiality == "public" || d.Confidentiality == "staff" || units.Contains(d.UnitId));
        }

        var total = await source.CountAsync(ct);
        var sorted = Sort(source, definition.DefaultSort);
        var items = await sorted.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToListAsync(ct);
        var records = items.Select(x => (IDictionary<string, object?>)ToRecord(x)).ToList();
        await AddMultiValuesAsync(definition, records, ct);
        return new ResourcePage(records, total, query.Page, query.PageSize);
    }

    private static IQueryable<T> Sort<T>(IQueryable<T> source, string sort)
    {
        var descending = sort.StartsWith('-');
        var name = sort.TrimStart('-');
        var property = typeof(T).GetProperty(name) ?? typeof(T).GetProperty("Id")!;
        var parameter = Expression.Parameter(typeof(T), "x");
        var key = Expression.Lambda(Expression.Property(parameter, property), parameter);
        var ordered = (IOrderedQueryable<T>)source.Provider.CreateQuery<T>(Expression.Call(
            typeof(Queryable), descending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy),
            [typeof(T), property.PropertyType], source.Expression, Expression.Quote(key)));
        var idKey = Expression.Lambda(Expression.Property(parameter, "Id"), parameter);
        return ordered.Provider.CreateQuery<T>(Expression.Call(
            typeof(Queryable), nameof(Queryable.ThenBy), [typeof(T), typeof(Guid)], ordered.Expression, Expression.Quote(idKey)));
    }

    private static object? ParseFilter(Type type, string raw)
    {
        var target = Nullable.GetUnderlyingType(type) ?? type;
        if (raw.Length == 0 || raw == "null") return Nullable.GetUnderlyingType(type) is not null || !type.IsValueType ? null : throw new ArgumentException("Süzgeç değeri geçersiz.");
        try
        {
            return target switch
            {
                _ when target == typeof(Guid) => Guid.Parse(raw),
                _ when target == typeof(int) => int.Parse(raw),
                _ when target == typeof(short) => short.Parse(raw),
                _ when target == typeof(bool) => bool.Parse(raw),
                _ when target == typeof(string) => raw,
                _ => throw new FormatException(),
            };
        }
        catch (Exception exception) when (exception is FormatException or OverflowException)
        {
            throw new ArgumentException("Süzgeç değeri geçersiz.");
        }
    }

    private Task<object?> FindAsync(Type type, Guid id, bool tracking, CancellationToken ct) =>
        (Task<object?>)FindMethod.MakeGenericMethod(type).Invoke(this, [id, tracking, ct])!;

    private async Task<object?> FindTypedAsync<T>(Guid id, bool tracking, CancellationToken ct) where T : class
    {
        IQueryable<T> source = db.Set<T>();
        if (!tracking) source = source.AsNoTracking();
        var parameter = Expression.Parameter(typeof(T), "x");
        var body = Expression.Equal(Expression.Property(parameter, "Id"), Expression.Constant(id));
        return await source.SingleOrDefaultAsync(Expression.Lambda<Func<T, bool>>(body, parameter), ct);
    }

    private async Task<IReadOnlyList<ResourceOption>> OptionsTypedAsync<T>(ResourceDefinition definition, CancellationToken ct) where T : class
    {
        IQueryable<T> source = db.Set<T>().AsNoTracking();
        var items = await Sort(source, definition.DefaultSort).Take(2000).ToListAsync(ct);
        return items.Select(item => ToRecord(item))
            .Select(record => new ResourceOption((Guid)record["id"]!, ResourceValues.Label(definition, record)
                + (record.TryGetValue("isActive", out var active) && active is false ? " (pasif)" : "")))
            .ToList();
    }

    private static Dictionary<string, object?> ToRecord(object entity)
    {
        var record = new Dictionary<string, object?>();
        foreach (var property in entity.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            if (!HiddenProperties.Contains(property.Name))
                record[JsonNames.Camel(property.Name)] = property.GetValue(entity);
        return record;
    }

    private static void Set(object entity, string name, object? value) => ResourceValues.Property(entity.GetType(), name).SetValue(entity, value);

    private static void Apply(ResourceDefinition definition, object entity, IReadOnlyDictionary<string, object?> values)
    {
        var multi = definition.Fields.Where(f => f.Link is not null).Select(f => f.Name).ToHashSet();
        foreach (var (name, value) in values)
            if (!multi.Contains(name))
                Set(entity, name, value);
    }

    // ── Çoka çok alanlar ─────────────────────────────────────────────

    private async Task AddMultiValuesAsync(ResourceDefinition definition, IReadOnlyList<IDictionary<string, object?>> records, CancellationToken ct)
    {
        if (records.Count == 0) return;
        var ids = records.Select(r => (Guid)r["id"]!).ToList();
        foreach (var field in definition.Fields.Where(f => f.Link is not null))
        {
            var link = field.Link!;
            var pairs = await (Task<List<(Guid Owner, Guid Target)>>)JoinsMethod.MakeGenericMethod(link.JoinType).Invoke(this, [link, ids, ct])!;
            var byOwner = pairs.ToLookup(p => p.Owner, p => p.Target);
            foreach (var record in records)
                record[JsonNames.Camel(field.Name)] = byOwner[(Guid)record["id"]!].ToList();
        }
    }

    private async Task<List<(Guid Owner, Guid Target)>> JoinTargetsAsync<TJoin>(MultiLink link, List<Guid> ownerIds, CancellationToken ct) where TJoin : class
    {
        var rows = await db.Set<TJoin>().AsNoTracking()
            .Where(x => ownerIds.Contains(EF.Property<Guid>(x, link.OwnerProperty)))
            .Select(x => new { Owner = EF.Property<Guid>(x, link.OwnerProperty), Target = EF.Property<Guid>(x, link.TargetProperty) })
            .ToListAsync(ct);
        return rows.Select(x => (x.Owner, x.Target)).ToList();
    }

    private async Task ReplaceJoinsAsync(ResourceDefinition definition, Guid ownerId, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        foreach (var field in definition.Fields.Where(f => f.Link is not null))
        {
            if (values.GetValueOrDefault(field.Name) is not List<Guid> targets) continue;
            var link = field.Link!;
            await (Task)RemoveJoinsMethod.MakeGenericMethod(link.JoinType).Invoke(this, [link, ownerId, ct])!;
            foreach (var target in targets)
            {
                var join = Activator.CreateInstance(link.JoinType, nonPublic: true)!;
                Set(join, link.OwnerProperty, ownerId);
                Set(join, link.TargetProperty, target);
                db.Add(join);
            }
        }
    }

    private async Task RemoveJoinsAsync<TJoin>(MultiLink link, Guid ownerId, CancellationToken ct) where TJoin : class
    {
        var existing = await db.Set<TJoin>().Where(x => EF.Property<Guid>(x, link.OwnerProperty) == ownerId).ToListAsync(ct);
        db.RemoveRange(existing);
    }

    private async Task SaveAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException postgres)
        {
            db.ChangeTracker.Clear();
            throw postgres.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => new ConflictException("Aynı kod veya ada sahip bir kayıt zaten var."),
                PostgresErrorCodes.ForeignKeyViolation => new ConflictException("Seçilen ilişkili kayıt bulunamadı ya da bu kayda bağlı başka kayıtlar var."),
                PostgresErrorCodes.CheckViolation => new ArgumentException("Girilen değerlerden biri izin verilen aralığın dışında."),
                _ => exception,
            };
        }
    }
}

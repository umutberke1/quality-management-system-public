using System.Text.Json;
using Bu.Kys.Application.Auth;
using Bu.Kys.Application.Common;
using Bu.Kys.Domain.Identity;

namespace Bu.Kys.Application.Resources;

/// <summary>
/// Kılavuzdaki bütün kalite ekranlarının ortak iş kuralları: yetki (izin + birim kapsamı), doğrulama,
/// onay akışı, revizyon geçmişi, kısıtlama zamanları, işlem kaydı ve dosya ekleri.
/// </summary>
public sealed class ResourceService(IResourceStore store, IFileStorage files, IPasswordHasher passwordHasher, TimeProvider time)
{
    public const long MaxFileBytes = 20 * 1024 * 1024;

    public static readonly IReadOnlySet<string> AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".odt", ".ods", ".txt", ".csv", ".png", ".jpg", ".jpeg", ".zip",
    };

    public static IReadOnlyList<ResourceMetadata> Catalog() => ResourceCatalog.All.Select(ToMetadata).ToList();

    public Task<UserScope> ScopeAsync(Guid userId, IReadOnlySet<string> permissions, CancellationToken ct) =>
        store.GetUserScopeAsync(userId, permissions, ct);

    public Task<ResourcePage> ListAsync(string key, ResourceQuery query, UserScope scope, CancellationToken ct)
    {
        var definition = Definition(key);
        // Birime özel ve gizli dokümanları yalnız o birim ve kurum geneli yetkililer görür.
        IReadOnlyCollection<Guid>? confidentialUnits = scope.IsGlobal ? null : scope.UnitIds;
        return store.ListAsync(definition, query with { PageSize = Math.Clamp(query.PageSize, 1, 500), Page = Math.Max(query.Page, 1) },
            confidentialUnits, ct);
    }

    public async Task<IDictionary<string, object?>> GetAsync(string key, Guid id, CancellationToken ct) =>
        await store.GetAsync(Definition(key), id, ct) ?? throw new NotFoundException("Kayıt bulunamadı.");

    public Task<IReadOnlyList<ResourceOption>> OptionsAsync(string key, CancellationToken ct) => store.OptionsAsync(Definition(key), ct);

    public async Task<IDictionary<string, object?>> CreateAsync(string key, IReadOnlyDictionary<string, JsonElement> body, UserScope scope, CancellationToken ct)
    {
        var definition = Writable(key);
        var values = ResourceValues.Read(definition, body, isCreate: true);
        await EnsureCanWriteAsync(definition, scope, values, ct);
        await EnsureRestrictionWindowAsync(definition, scope, ct);

        if (definition.Approval is { } flow) values[definition.StatusField!] = flow.Draft;
        if (definition.Key == "users") PrepareUser(values, body, requirePassword: true);
        if (definition.Key == "evaluation_reports") values["UploadedByUserId"] = scope.UserId;
        if (definition.Key == "quality_documents") values["CurrentVersionNo"] = 0;

        var id = await store.CreateAsync(definition, values, ct);
        var created = await GetAsync(key, id, ct);
        await LogAsync(definition, id, "create", "eklendi", created, scope, ct);
        return created;
    }

    public async Task<IDictionary<string, object?>> UpdateAsync(string key, Guid id, IReadOnlyDictionary<string, JsonElement> body, UserScope scope, CancellationToken ct)
    {
        var definition = Writable(key);
        var current = await GetAsync(key, id, ct);
        await EnsureCanWriteAsync(definition, scope, ToValues(definition, current), ct);

        var values = ResourceValues.Read(definition, body, isCreate: false);
        // Yetki, kaydın değişiklikten sonraki haline göre de denetlenir (ör. başka birime taşıma).
        var merged = ToValues(definition, current);
        foreach (var (name, value) in values) merged[name] = value;
        await EnsureCanWriteAsync(definition, scope, merged, ct);
        await EnsureRestrictionWindowAsync(definition, scope, ct);

        if (definition.Approval is { } flow)
        {
            var status = current[JsonNames.Camel(definition.StatusField!)] as string;
            if (status == flow.Pending)
                throw new ConflictException("Onay bekleyen kayıt düzenlenemez; önce onaylanmalı veya reddedilmelidir.");
            // Onaylanmış kayıt değişirse yeniden onaya gönderilmelidir (revizyon).
            if (status == flow.Approved) values[definition.StatusField!] = flow.Draft;
        }

        if (definition.TracksRevisions && current.TryGetValue("revisionNo", out var revisionValue) && revisionValue is int revisionNo)
        {
            await store.AddRevisionAsync(key, id, revisionNo, JsonSerializer.Serialize(current), scope.UserId, time.GetUtcNow(), ct);
            values["RevisionNo"] = revisionNo + 1;
        }

        if (definition.Key == "users") PrepareUser(values, body, requirePassword: false);

        await store.UpdateAsync(definition, id, values, ct);
        var updated = await GetAsync(key, id, ct);
        await LogAsync(definition, id, "update", "güncellendi", updated, scope, ct);
        return updated;
    }

    public async Task DeleteAsync(string key, Guid id, UserScope scope, CancellationToken ct)
    {
        var definition = Writable(key);
        var current = await GetAsync(key, id, ct);
        await EnsureCanWriteAsync(definition, scope, ToValues(definition, current), ct);
        if (definition.Key == "users" && id == scope.UserId)
            throw new ConflictException("Kendi hesabınızı pasifleştiremezsiniz.");

        await store.DeleteAsync(definition, id, ct);
        var verb = definition.EntityType.GetProperty("IsActive") is not null ? "pasifleştirildi" : "silindi";
        await LogAsync(definition, id, "delete", verb, current, scope, ct);
    }

    public async Task<IDictionary<string, object?>> SubmitAsync(string key, Guid id, string? note, UserScope scope, CancellationToken ct)
    {
        var (definition, flow, current) = await ApprovalContextAsync(key, id, ct);
        await EnsureCanWriteAsync(definition, scope, ToValues(definition, current), ct);
        var status = current[JsonNames.Camel(definition.StatusField!)] as string;
        if (status != flow.Draft && status != flow.RejectedTo)
            throw new ConflictException("Yalnız taslak veya reddedilmiş kayıt onaya gönderilebilir.");
        return await ChangeStatusAsync(definition, id, flow.Pending, "submit", "onaya gönderildi", note, scope, ct);
    }

    public async Task<IDictionary<string, object?>> ApproveAsync(string key, Guid id, string? note, UserScope scope, CancellationToken ct)
    {
        var (definition, flow, current) = await ApprovalContextAsync(key, id, ct);
        EnsureApprover(scope);
        if (current[JsonNames.Camel(definition.StatusField!)] as string != flow.Pending)
            throw new ConflictException("Yalnız onay bekleyen kayıt onaylanabilir.");

        var extra = new Dictionary<string, object?>();
        if (definition.EntityType.GetProperty("ApprovedByUserId") is not null)
        {
            extra["ApprovedByUserId"] = scope.UserId;
            extra["ApprovedAtUtc"] = time.GetUtcNow();
        }
        if (definition.Key == "quality_documents" && current.TryGetValue("currentVersionNo", out var v) && v is int versionNo)
            extra["CurrentVersionNo"] = versionNo + 1;

        return await ChangeStatusAsync(definition, id, flow.Approved, "approve", "onaylandı", note, scope, ct, extra);
    }

    public async Task<IDictionary<string, object?>> RejectAsync(string key, Guid id, string? note, UserScope scope, CancellationToken ct)
    {
        var (definition, flow, current) = await ApprovalContextAsync(key, id, ct);
        EnsureApprover(scope);
        if (string.IsNullOrWhiteSpace(note))
            throw new ArgumentException("Reddetme gerekçesi zorunludur.");
        if (current[JsonNames.Camel(definition.StatusField!)] as string != flow.Pending)
            throw new ConflictException("Yalnız onay bekleyen kayıt reddedilebilir.");
        return await ChangeStatusAsync(definition, id, flow.RejectedTo, "reject", "reddedildi", note, scope, ct);
    }

    public async Task<IReadOnlyList<HistoryEntry>> HistoryAsync(string key, Guid id, CancellationToken ct)
    {
        Definition(key);
        return await store.GetHistoryAsync(key, id, ct);
    }

    public async Task ResetPasswordAsync(Guid userId, string password, UserScope scope, CancellationToken ct)
    {
        var definition = Writable("users");
        if (!scope.Has(Permissions.UsersManage) || !scope.IsGlobal)
            throw new ForbiddenException("Parola değiştirme yetkiniz yok.");
        await GetAsync("users", userId, ct);
        if (password.Length < AuthService.MinimumPasswordLength)
            throw new ArgumentException($"Parola en az {AuthService.MinimumPasswordLength} karakter olmalıdır.");
        await store.UpdateAsync(definition, userId, new Dictionary<string, object?> { ["PasswordHash"] = passwordHasher.Hash(password) }, ct);
        await store.AddActivityLogAsync("users", userId, "update", "Kullanıcı parolası yenilendi", null, scope.UserId, time.GetUtcNow(), ct);
    }

    // ── Dosyalar ─────────────────────────────────────────────

    public async Task<IReadOnlyList<FileResponse>> ListFilesAsync(string key, Guid id, CancellationToken ct)
    {
        var definition = Definition(key);
        if (!definition.Files) throw new NotFoundException("Bu kayda dosya eklenemez.");
        return await store.ListFilesAsync(key, id, ct);
    }

    public async Task<FileResponse> UploadAsync(string key, Guid id, string fileName, string? contentType, long size, Stream content, UserScope scope, CancellationToken ct)
    {
        var definition = Writable(key);
        if (!definition.Files) throw new NotFoundException("Bu kayda dosya eklenemez.");
        var current = await GetAsync(key, id, ct);
        await EnsureCanWriteAsync(definition, scope, ToValues(definition, current), ct);

        var safeName = Path.GetFileName(fileName).Trim();
        var extension = Path.GetExtension(safeName);
        if (safeName.Length == 0 || safeName.Length > 255) throw new ArgumentException("Dosya adı geçersiz.");
        if (!AllowedExtensions.Contains(extension)) throw new ArgumentException($"{extension} uzantılı dosya yüklenemez.");
        if (size <= 0 || size > MaxFileBytes) throw new ArgumentException("Dosya boş olamaz ve en fazla 20 MB olabilir.");

        var path = await files.SaveAsync(content, extension.ToLowerInvariant(), ct);
        var now = time.GetUtcNow();
        var fileId = await store.AddFileAsync(key, id, safeName, path, contentType, size, scope.UserId, now, ct);
        await LogAsync(definition, id, "file", $"dosya eklendi ({safeName})", current, scope, ct);
        return (await store.ListFilesAsync(key, id, ct)).Single(f => f.Id == fileId);
    }

    public async Task<StoredFile> DownloadAsync(Guid fileId, CancellationToken ct)
    {
        var file = await store.GetFileAsync(fileId, ct) ?? throw new NotFoundException("Dosya bulunamadı.");
        return new StoredFile(file.FileName, file.ContentType, files.OpenRead(file.StoragePath));
    }

    public async Task DeleteFileAsync(Guid fileId, UserScope scope, CancellationToken ct)
    {
        var file = await store.GetFileAsync(fileId, ct) ?? throw new NotFoundException("Dosya bulunamadı.");
        var definition = Writable(file.OwnerType);
        var current = await GetAsync(file.OwnerType, file.OwnerId, ct);
        await EnsureCanWriteAsync(definition, scope, ToValues(definition, current), ct);
        await store.DeleteFileAsync(fileId, ct);
        files.Delete(file.StoragePath);
    }

    // ── Yardımcılar ─────────────────────────────────────────────

    private static ResourceDefinition Definition(string key) =>
        ResourceCatalog.Find(key) ?? throw new NotFoundException("Böyle bir ekran yok.");

    private static ResourceDefinition Writable(string key)
    {
        var definition = Definition(key);
        if (definition.ReadOnly) throw new ForbiddenException("Bu kayıtlar yalnız görüntülenebilir.");
        return definition;
    }

    private async Task<(ResourceDefinition, ApprovalFlow, IDictionary<string, object?>)> ApprovalContextAsync(string key, Guid id, CancellationToken ct)
    {
        var definition = Writable(key);
        if (definition.Approval is not { } flow) throw new NotFoundException("Bu kayıt onay akışına sahip değil.");
        return (definition, flow, await GetAsync(key, id, ct));
    }

    private static void EnsureApprover(UserScope scope)
    {
        if (!scope.Has(Permissions.RecordsApprove) || !scope.IsGlobal)
            throw new ForbiddenException("Onaylama yetkiniz yok. Onay Kalite Koordinatörlüğü tarafından verilir.");
    }

    /// <summary>
    /// İzin şart. Birime bağlı kayıtlarda birim kullanıcısı yalnız kendi biriminin kaydını yazabilir;
    /// birime bağlı olmayan kayıtları yalnız kurum geneli yetkisi olanlar yazabilir.
    /// </summary>
    private async Task EnsureCanWriteAsync(ResourceDefinition definition, UserScope scope, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        if (!scope.Has(definition.Permission))
            throw new ForbiddenException("Bu işlem için yetkiniz yok.");
        if (scope.IsGlobal) return;

        var unitId = await ResolveUnitAsync(definition, values, ct);
        if (unitId is null || !scope.UnitIds.Contains(unitId.Value))
            throw new ForbiddenException("Yalnız yetkili olduğunuz birimin kayıtlarında işlem yapabilirsiniz.");
    }

    private async Task<Guid?> ResolveUnitAsync(ResourceDefinition definition, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        if (definition.UnitField is { } unitField)
            return values.GetValueOrDefault(unitField) as Guid?;
        if (definition.UnitFromParent is not { } parent)
            return null;
        if (values.GetValueOrDefault(parent.ForeignKey) is not Guid parentId)
            return null;

        var parentDefinition = Definition(parent.ParentResource);
        var parentRecord = await store.GetAsync(parentDefinition, parentId, ct);
        return parentRecord is null ? null : await ResolveUnitAsync(parentDefinition, ToValues(parentDefinition, parentRecord), ct);
    }

    private async Task EnsureRestrictionWindowAsync(ResourceDefinition definition, UserScope scope, CancellationToken ct)
    {
        if (definition.RestrictionScope is not { } restriction || scope.Has(Permissions.SystemManage)) return;
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        if (!await store.IsWithinRestrictionWindowAsync(restriction, today, ct))
            throw new ConflictException("Bu kayıtlar yalnız Sistem Yöneticisinin belirlediği kısıtlama zamanları içinde eklenip düzenlenebilir.");
    }

    private async Task<IDictionary<string, object?>> ChangeStatusAsync(
        ResourceDefinition definition, Guid id, string status, string action, string verb, string? note, UserScope scope,
        CancellationToken ct, Dictionary<string, object?>? extra = null)
    {
        var values = extra ?? [];
        values[definition.StatusField!] = status;
        await store.UpdateAsync(definition, id, values, ct);
        var now = time.GetUtcNow();
        await store.AddApprovalLogAsync(definition.Key, id, action, note?.Trim(), scope.UserId, now, ct);
        var updated = await GetAsync(definition.Key, id, ct);
        await LogAsync(definition, id, action, verb, updated, scope, ct);
        return updated;
    }

    private async Task LogAsync(ResourceDefinition definition, Guid id, string action, string verb, IDictionary<string, object?> record, UserScope scope, CancellationToken ct)
    {
        var unitId = await ResolveUnitAsync(definition, ToValues(definition, record), ct);
        var summary = $"{definition.Title}: \"{ResourceValues.Label(definition, record)}\" {verb}";
        await store.AddActivityLogAsync(definition.Key, id, action, summary, unitId, scope.UserId, time.GetUtcNow(), ct);
    }

    /// <summary>API çıktısındaki camelCase kaydı, PascalCase alan sözlüğüne çevirir.</summary>
    private static Dictionary<string, object?> ToValues(ResourceDefinition definition, IDictionary<string, object?> record)
    {
        var result = new Dictionary<string, object?>();
        foreach (var property in definition.EntityType.GetProperties())
            if (record.TryGetValue(JsonNames.Camel(property.Name), out var value))
                result[property.Name] = value;
        return result;
    }

    private void PrepareUser(Dictionary<string, object?> values, IReadOnlyDictionary<string, JsonElement> body, bool requirePassword)
    {
        if (values.GetValueOrDefault("Username") is string username) values["Username"] = UserAccount.NormalizeIdentifier(username);
        if (values.GetValueOrDefault("Email") is string email)
        {
            if (!email.Contains('@')) throw new ArgumentException("E-posta adresi geçersiz.");
            values["Email"] = UserAccount.NormalizeIdentifier(email);
        }

        if (!requirePassword) return;
        var password = body.TryGetValue("password", out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;
        if (password is null || password.Length < AuthService.MinimumPasswordLength)
            throw new ArgumentException($"Parola en az {AuthService.MinimumPasswordLength} karakter olmalıdır.");
        values["PasswordHash"] = passwordHasher.Hash(password);
        values["CreatedAtUtc"] = time.GetUtcNow();
    }

    private static ResourceMetadata ToMetadata(ResourceDefinition d) => new(
        d.Key,
        d.Title,
        d.Fields.Select(f => new FieldMetadata(
            JsonNames.Camel(f.Name), f.Label, JsonNames.Camel(f.Kind.ToString()), f.Required, f.Lookup, f.Options, f.InList,
            f.ReadOnly || d.ReadOnly, f.Kind is FieldKind.Text or FieldKind.LongText ? ResourceValues.MaxLength(d.EntityType, f.Name) : null)).ToList(),
        d.UnitField is null ? null : JsonNames.Camel(d.UnitField),
        d.YearField is null ? null : JsonNames.Camel(d.YearField),
        d.StatusField is null ? null : JsonNames.Camel(d.StatusField),
        d.Approval is not null,
        d.Files,
        d.EntityType.GetProperty("IsActive") is not null,
        d.ReadOnly,
        d.Permission,
        d.Children.Select(c => c with { ForeignKey = JsonNames.Camel(c.ForeignKey) }).ToList());
}

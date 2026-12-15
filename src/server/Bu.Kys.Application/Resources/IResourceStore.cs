namespace Bu.Kys.Application.Resources;

/// <summary>Kaynak kayıtlarına veritabanı erişimi. Değerler varlığın kendi CLR türlerindedir.</summary>
public interface IResourceStore
{
    Task<ResourcePage> ListAsync(ResourceDefinition definition, ResourceQuery query, IReadOnlyCollection<Guid>? onlyUnits, CancellationToken cancellationToken);
    Task<IDictionary<string, object?>?> GetAsync(ResourceDefinition definition, Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<ResourceOption>> OptionsAsync(ResourceDefinition definition, CancellationToken cancellationToken);
    Task<Guid> CreateAsync(ResourceDefinition definition, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken);
    Task UpdateAsync(ResourceDefinition definition, Guid id, IReadOnlyDictionary<string, object?> values, CancellationToken cancellationToken);
    /// <summary><c>IsActive</c> alanı varsa pasifleştirir, yoksa siler.</summary>
    Task DeleteAsync(ResourceDefinition definition, Guid id, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(ResourceDefinition definition, Guid id, CancellationToken cancellationToken);

    Task<UserScope> GetUserScopeAsync(Guid userId, IReadOnlySet<string> permissions, CancellationToken cancellationToken);
    Task<bool> IsWithinRestrictionWindowAsync(string scope, DateOnly today, CancellationToken cancellationToken);

    Task AddApprovalLogAsync(string resourceKey, Guid recordId, string action, string? note, Guid userId, DateTimeOffset now, CancellationToken cancellationToken);
    Task AddActivityLogAsync(string resourceKey, Guid recordId, string action, string summary, Guid? unitId, Guid? userId, DateTimeOffset now, CancellationToken cancellationToken);
    Task AddRevisionAsync(string resourceKey, Guid recordId, int revisionNo, string snapshotJson, Guid userId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<IReadOnlyList<HistoryEntry>> GetHistoryAsync(string resourceKey, Guid recordId, CancellationToken cancellationToken);

    Task<IReadOnlyList<FileResponse>> ListFilesAsync(string ownerType, Guid ownerId, CancellationToken cancellationToken);
    Task<Guid> AddFileAsync(string ownerType, Guid ownerId, string fileName, string storagePath, string? contentType, long size, Guid userId, DateTimeOffset now, CancellationToken cancellationToken);
    Task<(string OwnerType, Guid OwnerId, string FileName, string StoragePath, string? ContentType)?> GetFileAsync(Guid fileId, CancellationToken cancellationToken);
    Task DeleteFileAsync(Guid fileId, CancellationToken cancellationToken);
}

/// <summary>Dosyaların kendisi veritabanında değil, bu depoda (sunucuda bir klasör) tutulur.</summary>
public interface IFileStorage
{
    Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken);
    Stream OpenRead(string storagePath);
    void Delete(string storagePath);
}

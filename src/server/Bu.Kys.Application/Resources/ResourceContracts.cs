using System.Text.Json;

namespace Bu.Kys.Application.Resources;

public sealed record ResourceQuery(
    string? Search = null,
    IReadOnlyDictionary<string, string>? Filters = null,
    bool IncludeInactive = false,
    int Page = 1,
    int PageSize = 50);

public sealed record ResourcePage(IReadOnlyList<IDictionary<string, object?>> Items, int Total, int Page, int PageSize);

public sealed record ResourceOption(Guid Id, string Label);

/// <summary>İsteği yapan kullanıcı: izinleri, kurum geneli yetkisi olup olmadığı ve yetkili olduğu birimler.</summary>
public sealed record UserScope(Guid UserId, IReadOnlySet<string> Permissions, bool IsGlobal, IReadOnlyCollection<Guid> UnitIds)
{
    public bool Has(string permission) => Permissions.Contains(permission);
}

public sealed record ApprovalRequest(string? Note);

public sealed record HistoryEntry(string Kind, string Action, string? Note, string? UserName, DateTimeOffset At);

public sealed record FileResponse(Guid Id, string FileName, string? ContentType, long SizeBytes, string? UploadedBy, DateTimeOffset UploadedAtUtc);

public sealed record StoredFile(string FileName, string? ContentType, Stream Content);

/// <summary>Arayüze gönderilen katalog: alan ve seçenek bilgileri.</summary>
public sealed record ResourceMetadata(
    string Key,
    string Title,
    IReadOnlyList<FieldMetadata> Fields,
    string? UnitField,
    string? YearField,
    string? StatusField,
    bool Approval,
    bool Files,
    bool CanDeactivate,
    bool ReadOnly,
    string Permission,
    IReadOnlyList<ChildLink> Children);

public sealed record FieldMetadata(
    string Name,
    string Label,
    string Kind,
    bool Required,
    string? Lookup,
    IReadOnlyList<FieldOption>? Options,
    bool InList,
    bool ReadOnly,
    int? MaxLength);

public static class JsonNames
{
    public static string Camel(string pascal) => JsonNamingPolicy.CamelCase.ConvertName(pascal);
}

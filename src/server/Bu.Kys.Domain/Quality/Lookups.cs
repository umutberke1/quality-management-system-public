using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Sistem Yönetimi altındaki tanım listeleri (BKYS kılavuzu s. 76-95).
// Bu sınıflar şimdilik yalnız veritabanı modelidir; iş kuralları API yazılırken eklenecek.

/// <summary>Personel unvanı (ör. Müdür).</summary>
public sealed class Title
{
    public Guid Id { get; set; }
    [MaxLength(120)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Performans parametrelerinin ölçü birimi (ör. Adet, Yüzde, Gün).</summary>
public sealed class MeasurementUnit
{
    public Guid Id { get; set; }
    [MaxLength(60)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Faaliyet planlarında seçilen kaynak (ör. Finansman / FS).</summary>
public sealed class ActivityResource
{
    public Guid Id { get; set; }
    [MaxLength(20)] public string ShortName { get; set; } = string.Empty;
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Süreç performansı ve faaliyet sonuçlarından tespit edilen uygunsuzluk türü.</summary>
public sealed class FindingType
{
    public Guid Id { get; set; }
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>İyileştirme planlarında seçilen iyileştirme alanı.</summary>
public sealed class ImprovementArea
{
    public Guid Id { get; set; }
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Değerlendirme raporu türü (ör. Öz Değerlendirme, YGG Raporu).</summary>
public sealed class EvaluationType
{
    public Guid Id { get; set; }
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Kalite belge kodu (ad + kısa kod).</summary>
public sealed class QualityDocumentCode
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Doküman türü (Yönetmelik, Prosedür, Politika, Görev Tanımı, Talimat...).</summary>
public sealed class DocumentType
{
    public Guid Id { get; set; }
    [MaxLength(120)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// YGG/KİDR dönemi, iç değerlendirme dönemi ve iç kontrol dönemi tek tabloda tutulur.
/// <see cref="PeriodType"/>: <c>ygg_kidr</c>, <c>internal_evaluation</c>, <c>internal_control</c>.
/// </summary>
public sealed class Period
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string PeriodType { get; set; } = string.Empty;
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? Year { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Süreç / performans parametresi ekleme-düzenleme kısıtlama zamanı.
/// <see cref="Scope"/>: <c>process</c> veya <c>performance_parameter</c>.
/// </summary>
public sealed class EditRestrictionWindow
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string Scope { get; set; } = string.Empty;
    public DateOnly StartsOn { get; set; }
    public DateOnly EndsOn { get; set; }
}

/// <summary>İdari performans hedefi; ana başlık veya bir ana başlığın alt başlığı.</summary>
public sealed class AdministrativeTarget
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Herhangi bir kayda bağlı dosya. Dosyanın kendisi veritabanında saklanmaz, yalnız yolu tutulur.
/// <see cref="OwnerType"/> kaydın türünü (ör. <c>document_version</c>, <c>activity_plan_month</c>), <see cref="OwnerId"/> kimliğini verir.
/// </summary>
public sealed class Attachment
{
    public Guid Id { get; set; }
    [MaxLength(60)] public string OwnerType { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
    [MaxLength(255)] public string FileName { get; set; } = string.Empty;
    [MaxLength(500)] public string StoragePath { get; set; } = string.Empty;
    [MaxLength(120)] public string? ContentType { get; set; }
    public long SizeBytes { get; set; }
    public Guid? UploadedByUserId { get; set; }
    public DateTimeOffset UploadedAtUtc { get; set; }
}

/// <summary>Süreç gibi revize edilen kayıtların revizyon geçmişi; önceki hali JSON olarak saklanır.</summary>
public sealed class RecordRevision
{
    public Guid Id { get; set; }
    [MaxLength(60)] public string OwnerType { get; set; } = string.Empty;
    public Guid OwnerId { get; set; }
    public int RevisionNo { get; set; }
    public string? Summary { get; set; }
    public string? Snapshot { get; set; }
    public Guid? RevisedByUserId { get; set; }
    public DateTimeOffset RevisedAtUtc { get; set; }
}

/// <summary>
/// Onay geçmişi: kaydı kim onaya gönderdi, kim onayladı ya da reddetti ve gerekçesi.
/// <see cref="Action"/>: <c>submit</c>, <c>approve</c>, <c>reject</c>.
/// </summary>
public sealed class ApprovalLog
{
    public Guid Id { get; set; }
    [MaxLength(60)] public string ResourceKey { get; set; } = string.Empty;
    public Guid RecordId { get; set; }
    [MaxLength(20)] public string Action { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

/// <summary>Genel Bakış'taki "Son hareketler" için işlem kaydı. Bir yıldan eski kayıtlar silinir.</summary>
public sealed class ActivityLog
{
    public Guid Id { get; set; }
    [MaxLength(60)] public string ResourceKey { get; set; } = string.Empty;
    public Guid RecordId { get; set; }
    [MaxLength(20)] public string Action { get; set; } = string.Empty;
    [MaxLength(500)] public string Summary { get; set; } = string.Empty;
    public Guid? UnitId { get; set; }
    public Guid? UserId { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

/// <summary>Genel rapor kontrol listesi maddesi (birim, yıl ve madde bazında tamamlanma).</summary>
public sealed class ReportChecklistItem
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public int Year { get; set; }
    [MaxLength(250)] public string Item { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public string? Note { get; set; }
}

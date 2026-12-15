using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Politika (kılavuz s. 1) ve Belge Yönetimi (s. 62-69). Dosyalar veritabanında değil, yalnız yolları tutulur.

/// <summary>
/// Kalite dokümanı (politika, prosedür, talimat, kalite el kitabı...).
/// <see cref="Confidentiality"/>: <c>public</c> (herkese açık), <c>staff</c> (personel), <c>unit</c> (birime özel), <c>confidential</c> (gizli).
/// <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>published</c>, <c>archived</c>.
/// </summary>
public sealed class QualityDocument
{
    public Guid Id { get; set; }
    public Guid DocumentTypeId { get; set; }
    public Guid? QualityDocumentCodeId { get; set; }
    public Guid UnitId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    [MaxLength(20)] public string Confidentiality { get; set; } = "staff";
    [MaxLength(20)] public string Status { get; set; } = "draft";
    public int CurrentVersionNo { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Doküman revizyonu; önceki sürümler saklanır.</summary>
public sealed class QualityDocumentVersion
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public int VersionNo { get; set; }
    public DateOnly RevisionDate { get; set; }
    public string? ChangeDescription { get; set; }
    [MaxLength(500)] public string? StoragePath { get; set; }
    public Guid? CreatedByUserId { get; set; }
}

/// <summary>
/// Doküman talebi. <see cref="RequestType"/>: <c>new</c>, <c>revision</c>, <c>cancel</c>.
/// <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>, <c>rejected</c>.
/// </summary>
public sealed class DocumentRequest
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public int Year { get; set; }
    [MaxLength(20)] public string RequestType { get; set; } = "new";
    public Guid? DocumentId { get; set; }
    [MaxLength(250)] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "draft";
    public Guid? RequestedByUserId { get; set; }
}

/// <summary>Hizmet standardı envanteri satırı.</summary>
public sealed class ServiceStandard
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    [MaxLength(250)] public string ServiceName { get; set; } = string.Empty;
    public string? LegalBasis { get; set; }
    public string? RequiredDocuments { get; set; }
    [MaxLength(60)] public string? CompletionTime { get; set; }
    public bool IsActive { get; set; } = true;
}

using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Paydaş İlişkileri (kılavuz s. 40-41), anket sonuçları (s. 42), İyileştirme (s. 60-61), Raporlar (s. 70-75),
// iç değerlendirme komisyonu (s. 87-88) ve Duyurular (s. 96-98).

/// <summary>Paydaş önceliklendirme tablosu satırı (Sistem Yöneticisi tanımlar). <see cref="Category"/>: <c>internal</c>, <c>external</c>.</summary>
public sealed class Stakeholder
{
    public Guid Id { get; set; }
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    [MaxLength(20)] public string Category { get; set; } = "external";
    public short? Priority { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Birimin yıllık paydaş ilişkileri tablosu dokümanı (dosya <see cref="Attachment"/> ile bağlanır).</summary>
public sealed class StakeholderRelationTable
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public int Year { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Anket sonucu. <see cref="SurveyType"/>: <c>satisfaction</c>, <c>student</c>, <c>employee</c>, <c>stakeholder</c>,
/// <c>supplier</c>, <c>event</c>, <c>employee_performance</c>, <c>leadership</c>.
/// </summary>
public sealed class SurveyResult
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string SurveyType { get; set; } = string.Empty;
    public Guid? UnitId { get; set; }
    public int Year { get; set; }
    [MaxLength(250)] public string Title { get; set; } = string.Empty;
    public int? ParticipantCount { get; set; }
    public decimal? Score { get; set; }
    public string? Notes { get; set; }
}

/// <summary>İyileştirme planı. <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>, <c>completed</c>.</summary>
public sealed class ImprovementPlan
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public Guid? ImprovementAreaId { get; set; }
    public Guid? FindingTypeId { get; set; }
    public Guid? ProcessId { get; set; }
    public int Year { get; set; }
    public string Finding { get; set; } = string.Empty;
    public string PlannedImprovement { get; set; } = string.Empty;
    /// <summary>"Unvan-Ad Soyad" biçiminde sorumlu.</summary>
    [MaxLength(160)] public string? Responsible { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "draft";
}

/// <summary>
/// YGG veya KİDR rapor çağrısı: dönem, açıklama ve sorumlu birimler; örnek şablon <see cref="Attachment"/> ile bağlanır.
/// <see cref="ReportKind"/>: <c>ygg</c>, <c>kidr</c>.
/// </summary>
public sealed class ReportCall
{
    public Guid Id { get; set; }
    public Guid PeriodId { get; set; }
    [MaxLength(10)] public string ReportKind { get; set; } = string.Empty;
    public string? Description { get; set; }
}

/// <summary>Rapor çağrısından sorumlu birim.</summary>
public sealed class ReportCallUnit
{
    public Guid ReportCallId { get; set; }
    public Guid UnitId { get; set; }
}

/// <summary>
/// Değerlendirme raporu (iç değerlendirme, öz değerlendirme, birim YGG / KİDR raporu); dosya <see cref="Attachment"/> ile bağlanır.
/// <see cref="ApprovalStatus"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>, <c>rejected</c>.
/// </summary>
public sealed class EvaluationReport
{
    public Guid Id { get; set; }
    public Guid EvaluationTypeId { get; set; }
    public Guid? PeriodId { get; set; }
    public Guid? ReportCallId { get; set; }
    public Guid UnitId { get; set; }
    public int Year { get; set; }
    [MaxLength(250)] public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    [MaxLength(20)] public string ApprovalStatus { get; set; } = "draft";
    public Guid? UploadedByUserId { get; set; }
}

/// <summary>İç değerlendirme komisyonu üyeliği (birim, dönem, kişi).</summary>
public sealed class EvaluationCommitteeMember
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public Guid PeriodId { get; set; }
    public Guid UserId { get; set; }
    public string? Description { get; set; }
    [MaxLength(20)] public string ApprovalStatus { get; set; } = "draft";
    public bool IsActive { get; set; } = true;
}

/// <summary>Duyuru. <see cref="Importance"/>: <c>low</c>, <c>important</c>, <c>very_important</c>.</summary>
public sealed class Announcement
{
    public Guid Id { get; set; }
    [MaxLength(250)] public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    [MaxLength(20)] public string Importance { get; set; } = "low";
    public DateOnly PublishFrom { get; set; }
    public DateOnly? PublishUntil { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? CreatedByUserId { get; set; }
}

/// <summary>Duyurunun gösterileceği rol.</summary>
public sealed class AnnouncementRole
{
    public Guid AnnouncementId { get; set; }
    public Guid RoleId { get; set; }
}

/// <summary>Kullanıcının duyuruyu okuduğu an.</summary>
public sealed class AnnouncementRead
{
    public Guid AnnouncementId { get; set; }
    public Guid UserId { get; set; }
    public DateTimeOffset ReadAtUtc { get; set; }
}

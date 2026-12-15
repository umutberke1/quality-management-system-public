using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// İç Kontrol Yönetimi (kılavuz s. 5-9) ve KİS Uyum Eylem Planı Gerçekleşme (s. 57-59).

/// <summary>İç kontrol unsuru (Kontrol Ortamı, Risk Değerlendirme...).</summary>
public sealed class InternalControlComponent
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
}

/// <summary>İç kontrol standardı (KOS-1 Etik Değerler ve Dürüstlük...).</summary>
public sealed class InternalControlStandard
{
    public Guid Id { get; set; }
    public Guid ComponentId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Alt standart (genel şart) ve mevcut durumu.</summary>
public sealed class InternalControlSubStandard
{
    public Guid Id { get; set; }
    public Guid StandardId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    public string Requirement { get; set; } = string.Empty;
    public string? CurrentStatus { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Uyum eylem planındaki eylem ve gerçekleşmesi.
/// <see cref="Status"/>: <c>planned</c>, <c>in_progress</c>, <c>completed</c>.
/// </summary>
public sealed class InternalControlAction
{
    public Guid Id { get; set; }
    public Guid SubStandardId { get; set; }
    public Guid? PeriodId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    public string PlannedAction { get; set; } = string.Empty;
    public Guid? ResponsibleUnitId { get; set; }
    public string? CollaboratingUnits { get; set; }
    public string? ExpectedOutput { get; set; }
    public DateOnly? DueDate { get; set; }
    [MaxLength(30)] public string Status { get; set; } = "planned";
    public string? RealizationNote { get; set; }
    public DateOnly? CompletedOn { get; set; }
}

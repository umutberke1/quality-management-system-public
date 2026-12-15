using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Risk Yönetimi (kılavuz s. 21-40).

/// <summary>
/// Risk kütüğü kaydı. <see cref="RiskType"/>: <c>process</c>, <c>activity_plan</c>, <c>strategic_plan</c>,
/// <c>administrative_target</c>, <c>performance_parameter</c>; türüne göre ilgili bağlantı alanı doludur.
/// Etki ve olasılık 1-5 arasıdır; önem derecesi etki × olasılık olarak hesaplanır.
/// <see cref="Status"/>: <c>not_evaluated</c>, <c>mitigated</c>, <c>not_mitigated</c>.
/// </summary>
public sealed class Risk
{
    public Guid Id { get; set; }
    [MaxLength(30)] public string RiskType { get; set; } = string.Empty;
    public Guid UnitId { get; set; }
    public Guid? ProcessId { get; set; }
    public Guid? ActivityId { get; set; }
    public Guid? StrategicIndicatorId { get; set; }
    public Guid? AdministrativeTargetId { get; set; }
    public Guid? PerformanceParameterId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string? Causes { get; set; }
    public string? Consequences { get; set; }
    [MaxLength(160)] public string? EvaluationResponsible { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    public short Impact { get; set; }
    public short Probability { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "not_evaluated";
    public bool IsActive { get; set; } = true;
}

/// <summary>Riski önlemek için yapılacak faaliyet (Faaliyet Gir / Bitir). <see cref="Status"/>: <c>planned</c>, <c>in_progress</c>, <c>completed</c>.</summary>
public sealed class RiskAction
{
    public Guid Id { get; set; }
    public Guid RiskId { get; set; }
    public string Description { get; set; } = string.Empty;
    [MaxLength(160)] public string? Responsible { get; set; }
    public DateOnly? DueDate { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "planned";
    public DateOnly? StartedOn { get; set; }
    public DateOnly? FinishedOn { get; set; }
}

/// <summary>Risk izleme / revizyon tablosu satırı (Değerlendir).</summary>
public sealed class RiskRevision
{
    public Guid Id { get; set; }
    public Guid RiskId { get; set; }
    public DateOnly RevisedOn { get; set; }
    public short Impact { get; set; }
    public short Probability { get; set; }
    public string? Description { get; set; }
    [MaxLength(20)] public string Status { get; set; } = string.Empty;
    public Guid? RevisedByUserId { get; set; }
}

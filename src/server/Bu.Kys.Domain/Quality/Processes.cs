using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Süreç Yönetimi (kılavuz s. 10-16), Süreç Performans İzleme (s. 46-52), Performans Parametreleri (s. 92-93).

/// <summary>
/// Üst, ana ve alt süreçler tek tabloda, üst süreç ilişkisiyle tutulur (süreç kütüğü).
/// <see cref="Level"/>: <c>top</c>, <c>main</c>, <c>sub</c>. <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>.
/// </summary>
public sealed class Process
{
    public Guid Id { get; set; }
    public Guid? ParentId { get; set; }
    [MaxLength(10)] public string Level { get; set; } = string.Empty;
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public string? Purpose { get; set; }
    public string? Scope { get; set; }
    public string? Inputs { get; set; }
    public string? Outputs { get; set; }
    public Guid? OwnerUnitId { get; set; }
    public int RevisionNo { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "draft";
    public bool IsActive { get; set; } = true;
}

/// <summary>Süreç ilişkileri şeması için iki süreç arasındaki bağ.</summary>
public sealed class ProcessRelation
{
    public Guid Id { get; set; }
    public Guid SourceProcessId { get; set; }
    public Guid TargetProcessId { get; set; }
    [MaxLength(250)] public string? Description { get; set; }
}

/// <summary>Alt sürece bağlı iş akışı.</summary>
public sealed class Workflow
{
    public Guid Id { get; set; }
    public Guid ProcessId { get; set; }
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>İş akışının sıralı adımı.</summary>
public sealed class WorkflowStep
{
    public Guid Id { get; set; }
    public Guid WorkflowId { get; set; }
    public int StepNo { get; set; }
    public string Description { get; set; } = string.Empty;
    [MaxLength(160)] public string? Responsible { get; set; }
}

/// <summary>
/// Birimin ana sürece tanımladığı performans parametresi.
/// <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>.
/// </summary>
public sealed class PerformanceParameter
{
    public Guid Id { get; set; }
    public Guid ProcessId { get; set; }
    public Guid UnitId { get; set; }
    public Guid? StrategicIndicatorId { get; set; }
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public Guid? MeasurementUnitId { get; set; }
    public decimal? Weight { get; set; }
    public string? MeasurementMethod { get; set; }
    [MaxLength(30)] public string? MeasurementFrequency { get; set; }
    [MaxLength(30)] public string? TargetFrequency { get; set; }
    public Guid? ReportingUnitId { get; set; }
    public Guid? ReportingUserId { get; set; }
    public string? EvaluationMethod { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "draft";
    public bool IsActive { get; set; } = true;
}

/// <summary>Parametrenin yıl ve dönem bazında hedef ve gerçekleşme değeri.</summary>
public sealed class PerformanceParameterValue
{
    public Guid Id { get; set; }
    public Guid ParameterId { get; set; }
    public int Year { get; set; }
    /// <summary>Yıl içindeki dönem (aylık 1-12, çeyrek 1-4, yıllık 1).</summary>
    public int PeriodNo { get; set; } = 1;
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
    public string? Note { get; set; }
}

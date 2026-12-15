using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Stratejik Plan Yönetimi (kılavuz s. 2-4) ve Stratejik Plan Performans İzleme (s. 42-45).

/// <summary>Stratejik plan dönemi; misyon ve vizyon da burada tutulur (Sistem Yöneticisi tanımlar).</summary>
public sealed class StrategicPlan
{
    public Guid Id { get; set; }
    [MaxLength(160)] public string Name { get; set; } = string.Empty;
    public int StartYear { get; set; }
    public int EndYear { get; set; }
    public string? Mission { get; set; }
    public string? Vision { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Amaç (A1, A2...).</summary>
public sealed class StrategicAim
{
    public Guid Id { get; set; }
    public Guid StrategicPlanId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(500)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Hedef (H1, H2...).</summary>
public sealed class StrategicGoal
{
    public Guid Id { get; set; }
    public Guid AimId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(500)] public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}

/// <summary>Performans göstergesi (PG1.1.1...).</summary>
public sealed class StrategicIndicator
{
    public Guid Id { get; set; }
    public Guid GoalId { get; set; }
    [MaxLength(30)] public string Code { get; set; } = string.Empty;
    [MaxLength(500)] public string Name { get; set; } = string.Empty;
    /// <summary>Hedefe etkisi (yüzde).</summary>
    public decimal? ImpactOnGoal { get; set; }
    [MaxLength(30)] public string? MonitoringFrequency { get; set; }
    [MaxLength(30)] public string? ReportingFrequency { get; set; }
    /// <summary>Plan dönemi başlangıç değeri.</summary>
    public decimal? BaselineValue { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>Göstergeden sorumlu birim(ler).</summary>
public sealed class StrategicIndicatorUnit
{
    public Guid IndicatorId { get; set; }
    public Guid UnitId { get; set; }
}

/// <summary>Göstergenin yıllık hedef ve gerçekleşme değeri; birim boşsa kurum geneli.</summary>
public sealed class StrategicIndicatorValue
{
    public Guid Id { get; set; }
    public Guid IndicatorId { get; set; }
    public Guid? UnitId { get; set; }
    public int Year { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
}

/// <summary>İdari performans hedefinin birim ve yıl bazında hedef ve gerçekleşme değeri.</summary>
public sealed class AdministrativeTargetValue
{
    public Guid Id { get; set; }
    public Guid TargetId { get; set; }
    public Guid UnitId { get; set; }
    public int Year { get; set; }
    public decimal? TargetValue { get; set; }
    public decimal? ActualValue { get; set; }
}

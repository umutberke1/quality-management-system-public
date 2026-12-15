using System.ComponentModel.DataAnnotations;

namespace Bu.Kys.Domain.Quality;

// Faaliyet Planlarının Yönetimi (kılavuz s. 17-20), Faaliyet Performans İzleme (s. 52-57), Sistem Yönetimi birim faaliyet planları (s. 91).

/// <summary>Sistem Yöneticisinin tanımladığı birim faaliyet planı (üst süreç, iç kontrol standardı, eylem planı kodu).</summary>
public sealed class ActivityPlanDefinition
{
    public Guid Id { get; set; }
    [MaxLength(250)] public string Name { get; set; } = string.Empty;
    public Guid? ProcessId { get; set; }
    public Guid? InternalControlStandardId { get; set; }
    [MaxLength(30)] public string? ActionPlanCode { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Birimin yıllık faaliyeti. <see cref="Status"/>: <c>draft</c>, <c>pending</c>, <c>approved</c>, <c>rejected</c>.
/// Onay Kalite Koordinatörlüğü tarafından verilir.
/// </summary>
public sealed class UnitActivity
{
    public Guid Id { get; set; }
    public Guid UnitId { get; set; }
    public Guid DefinitionId { get; set; }
    public Guid? ProcessId { get; set; }
    public Guid? StrategicGoalId { get; set; }
    public int Year { get; set; }
    public string Description { get; set; } = string.Empty;
    [MaxLength(160)] public string? ResponsiblePerson { get; set; }
    public DateOnly? StartsOn { get; set; }
    public DateOnly? EndsOn { get; set; }
    [MaxLength(20)] public string Status { get; set; } = "draft";
    public Guid? ApprovedByUserId { get; set; }
    public DateTimeOffset? ApprovedAtUtc { get; set; }
}

/// <summary>Faaliyet için seçilen kaynak.</summary>
public sealed class UnitActivityResource
{
    public Guid ActivityId { get; set; }
    public Guid ResourceId { get; set; }
}

/// <summary>Faaliyetin planlandığı ve gerçekleştiği ay; kanıt dosyaları <see cref="Attachment"/> ile bağlanır.</summary>
public sealed class UnitActivityMonth
{
    public Guid Id { get; set; }
    public Guid ActivityId { get; set; }
    public int Month { get; set; }
    public bool IsPlanned { get; set; }
    public bool IsRealized { get; set; }
    public string? RealizationNote { get; set; }
}

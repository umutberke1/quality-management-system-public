namespace Bu.Kys.Application.Insights;

/// <summary>Genel Bakış: kayıtlardan hesaplanan özet. Oranlar 0-100 arası yüzdedir; veri yoksa null.</summary>
public sealed record DashboardResponse(
    int Year,
    int PendingApprovals,
    int RisksUnderWatch,
    int ActivitiesAwaitingEvidence,
    int PublishedOrActive,
    StrategicSummary Strategic,
    PdcaSummary Pdca,
    IReadOnlyList<RecentActivity> Recent,
    IReadOnlyList<PendingTask> Tasks,
    IReadOnlyList<AnnouncementSummary> Announcements);

public sealed record StrategicSummary(decimal? OverallRate, int IndicatorsOnTarget, int IndicatorsWithData, IReadOnlyList<RateRow> ByAim);

/// <summary>PUKÖ: Planla = onaylı faaliyet oranı, Uygula = gerçekleşen ay oranı, Kontrol Et = girilen performans verisi oranı, Önlem Al = tamamlanan iyileştirme oranı.</summary>
public sealed record PdcaSummary(decimal? Plan, decimal? Do, decimal? Check, decimal? Act, decimal? Overall);

public sealed record RateRow(string Code, string Name, decimal? Target, decimal? Actual, decimal? Rate);

public sealed record RecentActivity(string Summary, string? UserName, string? UnitName, DateTimeOffset At, string ResourceKey, Guid RecordId);

public sealed record PendingTask(string ResourceKey, Guid RecordId, string Title, string? UnitName, string Status);

public sealed record AnnouncementSummary(Guid Id, string Title, string Content, string Importance, DateOnly PublishFrom, bool IsRead);

/// <summary>Rapor tablosu: sütun başlıkları ve satırlar (değerler metin veya sayı).</summary>
public sealed record ReportTable(string Title, IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<object?>> Rows);

public interface IQualityInsights
{
    Task<DashboardResponse> DashboardAsync(int year, Guid? unitId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Kılavuzdaki performans ve izleme raporları. <paramref name="name"/> bilinmiyorsa null döner.</summary>
    Task<ReportTable?> ReportAsync(string name, int year, Guid? unitId, CancellationToken cancellationToken);
    Task MarkAnnouncementReadAsync(Guid announcementId, Guid userId, CancellationToken cancellationToken);
    /// <summary>Saklama süresi dolan işlem ve giriş kayıtlarını siler.</summary>
    Task<int> PurgeExpiredLogsAsync(DateTimeOffset olderThan, CancellationToken cancellationToken);
}

using Bu.Kys.Application.Insights;
using Bu.Kys.Application.Resources;
using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Quality;
using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// Genel Bakış ve Raporlar ekranlarının hesapları. Veri hacmi küçük olduğu için (birkaç on bin satır)
/// sorgular gerekli kolonları çeker, oranlar bellekte hesaplanır.
/// </summary>
public sealed class QualityInsights(KysDbContext db, TimeProvider time) : IQualityInsights
{
    private const string Pending = "pending";

    public async Task<DashboardResponse> DashboardAsync(int year, Guid? unitId, Guid userId, CancellationToken ct)
    {
        var approvals = await ApprovalRowsAsync(unitId, ct);
        var unitNames = await db.Units.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name, ct);

        var risksUnderWatch = await db.Set<Risk>().AsNoTracking()
            .Where(r => r.IsActive && r.Status != "mitigated" && (unitId == null || r.UnitId == unitId)).CountAsync(ct);

        var now = time.GetUtcNow();
        var lastMonth = year < now.Year ? 12 : year == now.Year ? now.Month : 0;
        var months = await (
            from month in db.Set<UnitActivityMonth>().AsNoTracking()
            join activity in db.Set<UnitActivity>().AsNoTracking() on month.ActivityId equals activity.Id
            where activity.Year == year && (unitId == null || activity.UnitId == unitId)
            select new { month.Month, month.IsPlanned, month.IsRealized, activity.Status }).ToListAsync(ct);
        var awaitingEvidence = months.Count(m => m.IsPlanned && !m.IsRealized && m.Month <= lastMonth && m.Status == "approved");

        var activities = await db.Set<UnitActivity>().AsNoTracking()
            .Where(a => a.Year == year && (unitId == null || a.UnitId == unitId)).Select(a => a.Status).ToListAsync(ct);
        var parameterValues = await ParameterValuesAsync(year, unitId, ct);
        var improvements = await db.Set<ImprovementPlan>().AsNoTracking()
            .Where(p => p.Year == year && (unitId == null || p.UnitId == unitId)).Select(p => p.Status).ToListAsync(ct);

        var plan = Rate(activities.Count(s => s == "approved"), activities.Count);
        var planned = months.Count(m => m.IsPlanned && m.Month <= Math.Max(lastMonth, 1));
        var @do = Rate(months.Count(m => m.IsPlanned && m.IsRealized), planned);
        var check = Rate(parameterValues.Count(v => v.Target is not null && v.Actual is not null), parameterValues.Count(v => v.Target is not null));
        var act = Rate(improvements.Count(s => s == "completed"), improvements.Count);
        decimal?[] pdca = [plan, @do, check, act];
        var pdcaKnown = pdca.Where(x => x is not null).Select(x => x!.Value).ToList();

        var recent = await (
            from log in db.Set<ActivityLog>().AsNoTracking()
            where unitId == null || log.UnitId == unitId
            join user in db.Users.AsNoTracking() on log.UserId equals user.Id into users
            from user in users.DefaultIfEmpty()
            orderby log.CreatedAtUtc descending
            select new { log.Summary, UserName = user != null ? user.FullName : null, log.UnitId, log.CreatedAtUtc, log.ResourceKey, log.RecordId })
            .Take(8).ToListAsync(ct);

        return new DashboardResponse(
            year,
            approvals.Count(a => a.Status == Pending),
            risksUnderWatch,
            awaitingEvidence,
            approvals.Count(a => a.Status is "approved" or "published"),
            await StrategicAsync(year, unitId, ct),
            new PdcaSummary(plan, @do, check, act, pdcaKnown.Count == 0 ? null : Math.Round(pdcaKnown.Average(), 1)),
            recent.Select(r => new RecentActivity(r.Summary, r.UserName, r.UnitId is { } u ? unitNames.GetValueOrDefault(u) : null, r.CreatedAtUtc, r.ResourceKey, r.RecordId)).ToList(),
            // Öncelikli işler: önce onay bekleyenler, sonra reddedilen ve taslakta kalan kayıtlar.
            approvals.Where(a => a.Status is Pending or "rejected" or "draft")
                .OrderBy(a => a.Status == Pending ? 0 : a.Status == "rejected" ? 1 : 2).ThenBy(a => a.ResourceKey).Take(12)
                .Select(a => new PendingTask(a.ResourceKey, a.Id, a.Title, a.UnitId is { } u ? unitNames.GetValueOrDefault(u) : null, a.Status)).ToList(),
            await AnnouncementsAsync(userId, ct));
    }

    public async Task<ReportTable?> ReportAsync(string name, int year, Guid? unitId, CancellationToken ct)
    {
        var units = await db.Units.AsNoTracking().Where(u => unitId == null || u.Id == unitId).OrderBy(u => u.Name).ToListAsync(ct);
        switch (name)
        {
            case "activity-plans":
            {
                var rows = await (
                    from month in db.Set<UnitActivityMonth>().AsNoTracking()
                    join activity in db.Set<UnitActivity>().AsNoTracking() on month.ActivityId equals activity.Id
                    where activity.Year == year
                    select new { activity.UnitId, activity.Id, month.IsPlanned, month.IsRealized }).ToListAsync(ct);
                var activityCounts = await db.Set<UnitActivity>().AsNoTracking().Where(a => a.Year == year)
                    .GroupBy(a => a.UnitId).Select(g => new { UnitId = g.Key, Total = g.Count(), Approved = g.Count(a => a.Status == "approved") })
                    .ToListAsync(ct);
                return new ReportTable($"{year} birim faaliyet planı gerçekleşme raporu",
                    ["Birim", "Faaliyet sayısı", "Onaylı faaliyet", "Planlanan ay", "Gerçekleşen ay", "Gerçekleşme oranı (%)"],
                    units.Select(u =>
                    {
                        var counts = activityCounts.FirstOrDefault(c => c.UnitId == u.Id);
                        var unitRows = rows.Where(r => r.UnitId == u.Id).ToList();
                        var plannedMonths = unitRows.Count(r => r.IsPlanned);
                        var realized = unitRows.Count(r => r.IsPlanned && r.IsRealized);
                        return (IReadOnlyList<object?>)[u.Name, counts?.Total ?? 0, counts?.Approved ?? 0, plannedMonths, realized, Rate(realized, plannedMonths)];
                    }).Where(r => (int)r[1]! > 0 || unitId is not null).ToList());
            }
            case "strategic-plan":
            {
                var summary = await IndicatorRatesAsync(year, unitId, ct);
                return new ReportTable($"{year} stratejik plan performans izleme",
                    ["Gösterge kodu", "Gösterge", "Hedef", "Gerçekleşme", "Başarı oranı (%)"],
                    summary.Select(r => (IReadOnlyList<object?>)[r.Code, r.Name, r.Target, r.Actual, r.Rate]).ToList());
            }
            case "process-performance":
            {
                var values = await ParameterValuesAsync(year, unitId, ct);
                var processes = await db.Set<Process>().AsNoTracking().ToDictionaryAsync(p => p.Id, p => (p.Code, p.Name), ct);
                return new ReportTable($"{year} ana süreç performans izleme",
                    ["Süreç kodu", "Süreç", "Parametre sayısı", "Veri girilen", "Başarı düzeyi (%)"],
                    values.GroupBy(v => v.ProcessId).OrderBy(g => processes.GetValueOrDefault(g.Key).Code)
                        .Select(g => (IReadOnlyList<object?>)[processes.GetValueOrDefault(g.Key).Code, processes.GetValueOrDefault(g.Key).Name,
                            g.Select(v => v.ParameterId).Distinct().Count(), g.Count(v => v.Actual is not null), Average(g.Select(v => SuccessRate(v.Target, v.Actual)))])
                        .ToList());
            }
            case "unit-process-performance":
            {
                var values = await ParameterValuesAsync(year, null, ct);
                return new ReportTable($"{year} birim süreç performans raporu",
                    ["Birim", "Parametre sayısı", "Başarı düzeyi (%)"],
                    units.Select(u => (IReadOnlyList<object?>)[u.Name, values.Where(v => v.UnitId == u.Id).Select(v => v.ParameterId).Distinct().Count(),
                        Average(values.Where(v => v.UnitId == u.Id).Select(v => SuccessRate(v.Target, v.Actual)))]).ToList());
            }
            case "risk-status":
            {
                var risks = await db.Set<Risk>().AsNoTracking().Where(r => r.IsActive && (unitId == null || r.UnitId == unitId))
                    .Select(r => new { r.RiskType, r.Status, Score = r.Impact * r.Probability }).ToListAsync(ct);
                return new ReportTable("Risk durumu",
                    ["Risk türü", "Toplam", "Değerlendirilmedi", "Giderildi", "Giderilmedi", "Yüksek önemli (≥15)"],
                    ResourceCatalog.RiskTypes.Select(t =>
                    {
                        var list = risks.Where(r => r.RiskType == t.Value).ToList();
                        return (IReadOnlyList<object?>)[t.Label, list.Count, list.Count(r => r.Status == "not_evaluated"), list.Count(r => r.Status == "mitigated"),
                            list.Count(r => r.Status == "not_mitigated"), list.Count(r => r.Score >= 15)];
                    }).ToList());
            }
            case "internal-control":
            {
                var actions = await (
                    from action in db.Set<InternalControlAction>().AsNoTracking()
                    join sub in db.Set<InternalControlSubStandard>().AsNoTracking() on action.SubStandardId equals sub.Id
                    join standard in db.Set<InternalControlStandard>().AsNoTracking() on sub.StandardId equals standard.Id
                    join period in db.Set<Period>().AsNoTracking() on action.PeriodId equals period.Id into periods
                    from period in periods.DefaultIfEmpty()
                    where (period == null || period.Year == null || period.Year == year) && (unitId == null || action.ResponsibleUnitId == unitId)
                    select new { standard.ComponentId, action.Status }).ToListAsync(ct);
                var components = await db.Set<InternalControlComponent>().AsNoTracking().OrderBy(c => c.Code).ToListAsync(ct);
                return new ReportTable($"{year} KİS uyum eylem planı gerçekleşme",
                    ["İç kontrol unsuru", "Eylem sayısı", "Tamamlanan", "Gerçekleşme oranı (%)"],
                    components.Select(c =>
                    {
                        var list = actions.Where(a => a.ComponentId == c.Id).ToList();
                        var done = list.Count(a => a.Status == "completed");
                        return (IReadOnlyList<object?>)[c.Name, list.Count, done, Rate(done, list.Count)];
                    }).ToList());
            }
            case "surveys":
            {
                var results = await db.Set<SurveyResult>().AsNoTracking().Where(s => s.Year == year && (unitId == null || s.UnitId == unitId))
                    .Select(s => new { s.SurveyType, s.ParticipantCount, s.Score }).ToListAsync(ct);
                return new ReportTable($"{year} anket sonuçları",
                    ["Anket türü", "Anket sayısı", "Toplam katılımcı", "Ortalama puan"],
                    ResourceCatalog.SurveyTypes.Select(t =>
                    {
                        var list = results.Where(r => r.SurveyType == t.Value).ToList();
                        return (IReadOnlyList<object?>)[t.Label, list.Count, list.Sum(r => r.ParticipantCount ?? 0), Average(list.Select(r => r.Score))];
                    }).ToList());
            }
            case "checklist":
            {
                var items = await db.Set<ReportChecklistItem>().AsNoTracking().Where(i => i.Year == year).Select(i => new { i.UnitId, i.IsCompleted }).ToListAsync(ct);
                return new ReportTable($"{year} genel rapor kontrol listesi",
                    ["Birim", "Madde sayısı", "Tamamlanan", "Tamamlanma oranı (%)"],
                    units.Select(u =>
                    {
                        var list = items.Where(i => i.UnitId == u.Id).ToList();
                        return (IReadOnlyList<object?>)[u.Name, list.Count, list.Count(i => i.IsCompleted), Rate(list.Count(i => i.IsCompleted), list.Count)];
                    }).Where(r => (int)r[1]! > 0 || unitId is not null).ToList());
            }
            default:
                return null;
        }
    }

    public async Task MarkAnnouncementReadAsync(Guid announcementId, Guid userId, CancellationToken ct)
    {
        if (await db.Set<AnnouncementRead>().AnyAsync(x => x.AnnouncementId == announcementId && x.UserId == userId, ct)) return;
        if (!await db.Set<Announcement>().AnyAsync(x => x.Id == announcementId, ct))
            throw new Application.Common.NotFoundException("Duyuru bulunamadı.");
        db.Add(new AnnouncementRead { AnnouncementId = announcementId, UserId = userId, ReadAtUtc = time.GetUtcNow() });
        await db.SaveChangesAsync(ct);
    }

    public async Task<int> PurgeExpiredLogsAsync(DateTimeOffset olderThan, CancellationToken ct)
    {
        var activity = await db.DeleteWhereAsync(db.Set<ActivityLog>().Where(x => x.CreatedAtUtc < olderThan), ct);
        var logins = await db.DeleteWhereAsync(db.Set<LoginRecord>().Where(x => x.CreatedAtUtc < olderThan), ct);
        return activity + logins;
    }

    // ── Yardımcılar ─────────────────────────────────────────────

    private sealed record ApprovalRow(string ResourceKey, Guid Id, string Title, Guid? UnitId, string Status);

    private sealed record ParameterValueRow(Guid ParameterId, Guid ProcessId, Guid UnitId, decimal? Target, decimal? Actual);

    /// <summary>Onay akışı olan bütün kayıtların durumları.</summary>
    private async Task<List<ApprovalRow>> ApprovalRowsAsync(Guid? unitId, CancellationToken ct)
    {
        var rows = new List<ApprovalRow>();
        rows.AddRange(await db.Set<UnitActivity>().AsNoTracking().Where(x => unitId == null || x.UnitId == unitId)
            .Select(x => new ApprovalRow("unit_activities", x.Id, x.Description, x.UnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<Process>().AsNoTracking().Where(x => x.IsActive && (unitId == null || x.OwnerUnitId == unitId))
            .Select(x => new ApprovalRow("processes", x.Id, x.Code + " " + x.Name, x.OwnerUnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<PerformanceParameter>().AsNoTracking().Where(x => x.IsActive && (unitId == null || x.UnitId == unitId))
            .Select(x => new ApprovalRow("performance_parameters", x.Id, x.Name, x.UnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<ImprovementPlan>().AsNoTracking().Where(x => unitId == null || x.UnitId == unitId)
            .Select(x => new ApprovalRow("improvement_plans", x.Id, x.PlannedImprovement, x.UnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<QualityDocument>().AsNoTracking().Where(x => x.IsActive && (unitId == null || x.UnitId == unitId))
            .Select(x => new ApprovalRow("quality_documents", x.Id, x.Code + " " + x.Name, x.UnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<DocumentRequest>().AsNoTracking().Where(x => unitId == null || x.UnitId == unitId)
            .Select(x => new ApprovalRow("document_requests", x.Id, x.Title, x.UnitId, x.Status)).ToListAsync(ct));
        rows.AddRange(await db.Set<EvaluationReport>().AsNoTracking().Where(x => unitId == null || x.UnitId == unitId)
            .Select(x => new ApprovalRow("evaluation_reports", x.Id, x.Title, x.UnitId, x.ApprovalStatus)).ToListAsync(ct));
        rows.AddRange(await db.Set<EvaluationCommitteeMember>().AsNoTracking().Where(x => x.IsActive && (unitId == null || x.UnitId == unitId))
            .Select(x => new ApprovalRow("evaluation_committee_members", x.Id, "İç değerlendirme komisyonu üyeliği", x.UnitId, x.ApprovalStatus)).ToListAsync(ct));
        return rows.Select(r => r with { Title = r.Title.Length > 120 ? r.Title[..117] + "..." : r.Title }).ToList();
    }

    private async Task<List<ParameterValueRow>> ParameterValuesAsync(int year, Guid? unitId, CancellationToken ct) =>
        await (
            from value in db.Set<PerformanceParameterValue>().AsNoTracking()
            join parameter in db.Set<PerformanceParameter>().AsNoTracking() on value.ParameterId equals parameter.Id
            where value.Year == year && parameter.IsActive && (unitId == null || parameter.UnitId == unitId)
            select new ParameterValueRow(parameter.Id, parameter.ProcessId, parameter.UnitId, value.TargetValue, value.ActualValue)).ToListAsync(ct);

    private async Task<StrategicSummary> StrategicAsync(int year, Guid? unitId, CancellationToken ct)
    {
        var indicators = await IndicatorRatesAsync(year, unitId, ct);
        var withData = indicators.Where(i => i.Rate is not null).ToList();
        var aims = await (
            from indicator in db.Set<StrategicIndicator>().AsNoTracking()
            join goal in db.Set<StrategicGoal>().AsNoTracking() on indicator.GoalId equals goal.Id
            join aim in db.Set<StrategicAim>().AsNoTracking() on goal.AimId equals aim.Id
            where indicator.IsActive && aim.IsActive
            select new { IndicatorCode = indicator.Code, aim.Code, aim.Name }).ToListAsync(ct);
        var byAim = aims.GroupBy(a => (a.Code, a.Name)).OrderBy(g => g.Key.Code)
            .Select(g => new RateRow(g.Key.Code, g.Key.Name, null, null,
                Average(indicators.Where(i => g.Any(a => a.IndicatorCode == i.Code)).Select(i => i.Rate)))).ToList();
        return new StrategicSummary(Average(withData.Select(i => i.Rate)), withData.Count(i => i.Rate >= 100), withData.Count, byAim);
    }

    /// <summary>Gösterge başına yıl hedefi ve gerçekleşmesi. Birim verilmezse kurum geneli satırı, yoksa birimlerin toplamı kullanılır.</summary>
    private async Task<List<RateRow>> IndicatorRatesAsync(int year, Guid? unitId, CancellationToken ct)
    {
        var indicators = await db.Set<StrategicIndicator>().AsNoTracking().Where(i => i.IsActive).OrderBy(i => i.Code)
            .Select(i => new { i.Id, i.Code, i.Name }).ToListAsync(ct);
        var values = await db.Set<StrategicIndicatorValue>().AsNoTracking().Where(v => v.Year == year)
            .Select(v => new { v.IndicatorId, v.UnitId, v.TargetValue, v.ActualValue }).ToListAsync(ct);
        return indicators.Select(i =>
        {
            var rows = values.Where(v => v.IndicatorId == i.Id).ToList();
            var chosen = unitId is not null ? rows.Where(v => v.UnitId == unitId).ToList()
                : rows.Any(v => v.UnitId is null) ? rows.Where(v => v.UnitId is null).ToList() : rows;
            decimal? target = chosen.Any(v => v.TargetValue is not null) ? chosen.Sum(v => v.TargetValue ?? 0) : null;
            decimal? actual = chosen.Any(v => v.ActualValue is not null) ? chosen.Sum(v => v.ActualValue ?? 0) : null;
            return new RateRow(i.Code, i.Name, target, actual, SuccessRate(target, actual));
        }).ToList();
    }

    private async Task<List<AnnouncementSummary>> AnnouncementsAsync(Guid userId, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var roleIds = await db.UserRoles.AsNoTracking().Where(r => r.UserId == userId).Select(r => r.RoleId).ToListAsync(ct);
        var targeted = db.Set<AnnouncementRole>().AsNoTracking();
        return await (
            from a in db.Set<Announcement>().AsNoTracking()
            where a.IsActive && a.PublishFrom <= today && (a.PublishUntil == null || a.PublishUntil >= today)
                  && (!targeted.Any(t => t.AnnouncementId == a.Id) || targeted.Any(t => t.AnnouncementId == a.Id && roleIds.Contains(t.RoleId)))
            orderby a.PublishFrom descending
            select new AnnouncementSummary(a.Id, a.Title, a.Content, a.Importance, a.PublishFrom,
                db.Set<AnnouncementRead>().Any(r => r.AnnouncementId == a.Id && r.UserId == userId)))
            .Take(5).ToListAsync(ct);
    }

    private static decimal? SuccessRate(decimal? target, decimal? actual) =>
        target is > 0 && actual is not null ? Math.Round(Math.Min(actual.Value / target.Value, 1m) * 100, 1) : null;

    private static decimal? Rate(int part, int total) => total == 0 ? null : Math.Round(part * 100m / total, 1);

    private static decimal? Average(IEnumerable<decimal?> values)
    {
        var known = values.Where(v => v is not null).Select(v => v!.Value).ToList();
        return known.Count == 0 ? null : Math.Round(known.Average(), 1);
    }
}

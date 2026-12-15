using Bu.Kys.Application.Common;
using Bu.Kys.Application.Insights;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bu.Kys.Api.Controllers;

/// <summary>Genel Bakış, Performans Yönetimi raporları ve duyuru okundu bilgisi.</summary>
[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class InsightsController(IQualityInsights insights, TimeProvider time) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardResponse>> Dashboard([FromQuery] int? year, [FromQuery] Guid? unitId, CancellationToken ct) =>
        Ok(await insights.DashboardAsync(year ?? time.GetUtcNow().Year, unitId, CurrentUser.Id(User), ct));

    [HttpGet("reports/{name}")]
    public async Task<ActionResult<ReportTable>> Report(string name, [FromQuery] int? year, [FromQuery] Guid? unitId, CancellationToken ct) =>
        Ok(await insights.ReportAsync(name, year ?? time.GetUtcNow().Year, unitId, ct) ?? throw new NotFoundException("Böyle bir rapor yok."));

    [HttpPost("announcements/{id:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct)
    {
        await insights.MarkAnnouncementReadAsync(id, CurrentUser.Id(User), ct);
        return NoContent();
    }
}

using System.Security.Claims;
using System.Text.Json;
using Bu.Kys.Api.Auth;
using Bu.Kys.Application.Resources;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bu.Kys.Api.Controllers;

/// <summary>
/// Kılavuzdaki kalite ekranlarının ortak uç noktaları. <c>{key}</c> değerleri <c>GET /api/v1/resources</c> kataloğundadır.
/// Liste süzgeçleri <c>?filter.alanAdi=değer</c> biçimindedir.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/resources")]
public sealed class ResourcesController(ResourceService service) : ControllerBase
{
    private const string FilterPrefix = "filter.";

    [HttpGet]
    public ActionResult<IReadOnlyList<ResourceMetadata>> Catalog() => Ok(ResourceService.Catalog());

    [HttpGet("{key}")]
    public async Task<ActionResult<ResourcePage>> List(string key, [FromQuery] string? search, [FromQuery] bool includeInactive = false,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
    {
        var filters = Request.Query.Where(q => q.Key.StartsWith(FilterPrefix, StringComparison.Ordinal))
            .ToDictionary(q => q.Key[FilterPrefix.Length..], q => q.Value.ToString());
        return Ok(await service.ListAsync(key, new ResourceQuery(search, filters, includeInactive, page, pageSize), await ScopeAsync(ct), ct));
    }

    [HttpGet("{key}/options")]
    public async Task<ActionResult<IReadOnlyList<ResourceOption>>> Options(string key, CancellationToken ct) =>
        Ok(await service.OptionsAsync(key, ct));

    [HttpGet("{key}/{id:guid}")]
    public async Task<ActionResult<IDictionary<string, object?>>> Get(string key, Guid id, CancellationToken ct) =>
        Ok(await service.GetAsync(key, id, ct));

    [HttpPost("{key}")]
    public async Task<ActionResult<IDictionary<string, object?>>> Create(string key, [FromBody] Dictionary<string, JsonElement> body, CancellationToken ct)
    {
        var created = await service.CreateAsync(key, body, await ScopeAsync(ct), ct);
        return Created($"/api/v1/resources/{key}/{created["id"]}", created);
    }

    [HttpPut("{key}/{id:guid}")]
    public async Task<ActionResult<IDictionary<string, object?>>> Update(string key, Guid id, [FromBody] Dictionary<string, JsonElement> body, CancellationToken ct) =>
        Ok(await service.UpdateAsync(key, id, body, await ScopeAsync(ct), ct));

    [HttpDelete("{key}/{id:guid}")]
    public async Task<IActionResult> Delete(string key, Guid id, CancellationToken ct)
    {
        await service.DeleteAsync(key, id, await ScopeAsync(ct), ct);
        return NoContent();
    }

    [HttpPost("{key}/{id:guid}/submit")]
    public async Task<ActionResult<IDictionary<string, object?>>> Submit(string key, Guid id, [FromBody] ApprovalRequest? request, CancellationToken ct) =>
        Ok(await service.SubmitAsync(key, id, request?.Note, await ScopeAsync(ct), ct));

    [HttpPost("{key}/{id:guid}/approve")]
    public async Task<ActionResult<IDictionary<string, object?>>> Approve(string key, Guid id, [FromBody] ApprovalRequest? request, CancellationToken ct) =>
        Ok(await service.ApproveAsync(key, id, request?.Note, await ScopeAsync(ct), ct));

    [HttpPost("{key}/{id:guid}/reject")]
    public async Task<ActionResult<IDictionary<string, object?>>> Reject(string key, Guid id, [FromBody] ApprovalRequest? request, CancellationToken ct) =>
        Ok(await service.RejectAsync(key, id, request?.Note, await ScopeAsync(ct), ct));

    [HttpGet("{key}/{id:guid}/history")]
    public async Task<ActionResult<IReadOnlyList<HistoryEntry>>> History(string key, Guid id, CancellationToken ct) =>
        Ok(await service.HistoryAsync(key, id, ct));

    [HttpPost("users/{id:guid}/password")]
    public async Task<IActionResult> ResetPassword(Guid id, [FromBody] PasswordRequest request, CancellationToken ct)
    {
        await service.ResetPasswordAsync(id, request.Password ?? string.Empty, await ScopeAsync(ct), ct);
        return NoContent();
    }

    [HttpGet("{key}/{id:guid}/files")]
    public async Task<ActionResult<IReadOnlyList<FileResponse>>> Files(string key, Guid id, CancellationToken ct) =>
        Ok(await service.ListFilesAsync(key, id, ct));

    [HttpPost("{key}/{id:guid}/files")]
    [RequestSizeLimit(ResourceService.MaxFileBytes + 1024 * 1024)]
    public async Task<ActionResult<FileResponse>> Upload(string key, Guid id, IFormFile file, CancellationToken ct)
    {
        await using var stream = file.OpenReadStream();
        return Ok(await service.UploadAsync(key, id, file.FileName, file.ContentType, file.Length, stream, await ScopeAsync(ct), ct));
    }

    [HttpGet("files/{fileId:guid}")]
    public async Task<IActionResult> Download(Guid fileId, CancellationToken ct)
    {
        var file = await service.DownloadAsync(fileId, ct);
        return File(file.Content, "application/octet-stream", file.FileName);
    }

    [HttpDelete("files/{fileId:guid}")]
    public async Task<IActionResult> DeleteFile(Guid fileId, CancellationToken ct)
    {
        await service.DeleteFileAsync(fileId, await ScopeAsync(ct), ct);
        return NoContent();
    }

    private Task<UserScope> ScopeAsync(CancellationToken ct) => CurrentUser.ScopeAsync(User, service, ct);
}

public sealed record PasswordRequest(string? Password);

internal static class CurrentUser
{
    public static Guid Id(ClaimsPrincipal user) => Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public static Task<UserScope> ScopeAsync(ClaimsPrincipal user, ResourceService service, CancellationToken ct) =>
        service.ScopeAsync(Id(user), user.FindAll(SessionTokenAuthenticationHandler.PermissionClaim).Select(c => c.Value).ToHashSet(), ct);
}

using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bu.Kys.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/units")]
public sealed class UnitsController(IUnitService unitService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<UnitResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<UnitResponse>>> List(
        [FromQuery] bool includeInactive = false,
        CancellationToken cancellationToken = default) =>
        Ok(await unitService.ListAsync(includeInactive, cancellationToken));

    [HttpPost]
    [Authorize(Policy = Permissions.UnitsManage)]
    [ProducesResponseType<UnitResponse>(StatusCodes.Status201Created)]
    public async Task<ActionResult<UnitResponse>> Create([FromBody] CreateUnitRequest request, CancellationToken cancellationToken)
    {
        var unit = await unitService.CreateAsync(request, cancellationToken);
        return Created($"/api/v1/units/{unit.Id}", unit);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permissions.UnitsManage)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Deactivate(Guid id, CancellationToken cancellationToken)
    {
        await unitService.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}

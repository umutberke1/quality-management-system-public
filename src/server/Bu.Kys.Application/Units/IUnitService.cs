namespace Bu.Kys.Application.Units;

public interface IUnitService
{
    Task<IReadOnlyList<UnitResponse>> ListAsync(bool includeInactive, CancellationToken cancellationToken);
    Task<UnitResponse> CreateAsync(CreateUnitRequest request, CancellationToken cancellationToken);
    Task DeactivateAsync(Guid id, CancellationToken cancellationToken);
}

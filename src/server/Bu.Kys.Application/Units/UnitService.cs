using Bu.Kys.Application.Common;
using Bu.Kys.Domain.Units;

namespace Bu.Kys.Application.Units;

public sealed class UnitService(IUnitRepository repository) : IUnitService
{
    public async Task<IReadOnlyList<UnitResponse>> ListAsync(bool includeInactive, CancellationToken cancellationToken)
    {
        var units = await repository.ListAsync(includeInactive, cancellationToken);
        return units.Select(ToResponse).ToArray();
    }

    public async Task<UnitResponse> CreateAsync(CreateUnitRequest request, CancellationToken cancellationToken)
    {
        var normalizedCode = request.Code.Trim().ToUpperInvariant();
        if (await repository.CodeExistsAsync(normalizedCode, cancellationToken))
            throw new ConflictException($"{normalizedCode} kodlu birim zaten mevcut.");

        if (request.ParentId is Guid parentId && await repository.GetAsync(parentId, cancellationToken) is null)
            throw new NotFoundException("Üst birim bulunamadı.");

        var unit = OrganizationalUnit.Create(normalizedCode, request.Name, request.ParentId);
        await repository.AddAsync(unit, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ToResponse(unit);
    }

    public async Task DeactivateAsync(Guid id, CancellationToken cancellationToken)
    {
        var unit = await repository.GetAsync(id, cancellationToken)
            ?? throw new NotFoundException("Birim bulunamadı.");

        unit.Deactivate();
        await repository.SaveChangesAsync(cancellationToken);
    }

    private static UnitResponse ToResponse(OrganizationalUnit unit) =>
        new(unit.Id, unit.Code, unit.Name, unit.ParentId, unit.IsActive, unit.CreatedAtUtc);
}

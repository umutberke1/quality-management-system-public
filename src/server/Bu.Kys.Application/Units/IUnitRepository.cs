using Bu.Kys.Domain.Units;

namespace Bu.Kys.Application.Units;

public interface IUnitRepository
{
    Task<IReadOnlyList<OrganizationalUnit>> ListAsync(bool includeInactive, CancellationToken cancellationToken);
    Task<OrganizationalUnit?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken);
    Task AddAsync(OrganizationalUnit unit, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Units;

namespace Bu.Kys.Infrastructure.Persistence;

public sealed class InMemoryUnitRepository : IUnitRepository
{
    private readonly Lock sync = new();
    private readonly List<OrganizationalUnit> units =
    [
        OrganizationalUnit.Create("REK", "Rektörlük"),
        OrganizationalUnit.Create("KAL", "Kalite Koordinatörlüğü")
    ];

    public Task<IReadOnlyList<OrganizationalUnit>> ListAsync(bool includeInactive, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sync)
        {
            IReadOnlyList<OrganizationalUnit> result = units
                .Where(unit => includeInactive || unit.IsActive)
                .OrderBy(unit => unit.Code)
                .ToArray();
            return Task.FromResult(result);
        }
    }

    public Task<OrganizationalUnit?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sync) return Task.FromResult(units.SingleOrDefault(unit => unit.Id == id));
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sync) return Task.FromResult(units.Any(unit => unit.Code == code));
    }

    public Task AddAsync(OrganizationalUnit unit, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (sync) units.Add(unit);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.CompletedTask;
    }
}

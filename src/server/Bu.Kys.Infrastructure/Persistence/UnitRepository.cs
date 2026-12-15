using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Units;
using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

public sealed class UnitRepository(KysDbContext dbContext) : IUnitRepository
{
    public async Task<IReadOnlyList<OrganizationalUnit>> ListAsync(bool includeInactive, CancellationToken cancellationToken)
    {
        var query = dbContext.Units.AsNoTracking();
        if (!includeInactive) query = query.Where(x => x.IsActive);
        return await query.OrderBy(x => x.Code).ToListAsync(cancellationToken);
    }

    public Task<OrganizationalUnit?> GetAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Units.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken) =>
        dbContext.Units.AnyAsync(x => x.Code == code, cancellationToken);

    public Task AddAsync(OrganizationalUnit unit, CancellationToken cancellationToken) =>
        dbContext.Units.AddAsync(unit, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}

using Bu.Kys.Application.Auth;
using Bu.Kys.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

public sealed class AuthRepository(KysDbContext dbContext) : IAuthRepository
{
    public Task<UserAccount?> FindUserByIdentifierAsync(string normalizedIdentifier, CancellationToken cancellationToken) =>
        dbContext.Users.SingleOrDefaultAsync(
            x => x.Username == normalizedIdentifier || x.Email == normalizedIdentifier, cancellationToken);

    public Task<UserAccount?> GetUserAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.Users.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task<bool> AnyUserAsync(CancellationToken cancellationToken) => dbContext.Users.AnyAsync(cancellationToken);

    public Task AddUserAsync(UserAccount user, CancellationToken cancellationToken) =>
        dbContext.Users.AddAsync(user, cancellationToken).AsTask();

    public Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken) =>
        dbContext.UserRoles.AddAsync(userRole, cancellationToken).AsTask();

    public async Task<UserAccess> GetAccessAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roles = await (
            from userRole in dbContext.UserRoles
            join role in dbContext.Roles on userRole.RoleId equals role.Id
            where userRole.UserId == userId && role.IsActive
            select new { role.Id, role.Name })
            .Distinct()
            .ToListAsync(cancellationToken);

        var roleIds = roles.Select(x => x.Id).ToArray();
        var permissions = await (
            from grant in dbContext.RolePermissions
            join permission in dbContext.Permissions on grant.PermissionId equals permission.Id
            where roleIds.Contains(grant.RoleId)
            select permission.Code)
            .Distinct()
            .ToListAsync(cancellationToken);

        return new UserAccess(
            roles.Select(x => x.Name).Order(StringComparer.Ordinal).ToArray(),
            permissions.Order(StringComparer.Ordinal).ToArray());
    }

    public Task AddSessionAsync(UserSession session, CancellationToken cancellationToken) =>
        dbContext.UserSessions.AddAsync(session, cancellationToken).AsTask();

    public Task<UserSession?> FindSessionByTokenHashAsync(string tokenHash, CancellationToken cancellationToken) =>
        dbContext.UserSessions.AsNoTracking().SingleOrDefaultAsync(x => x.TokenHash == tokenHash, cancellationToken);

    public Task<UserSession?> FindSessionByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dbContext.UserSessions.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public Task AddLoginRecordAsync(LoginRecord record, CancellationToken cancellationToken) =>
        dbContext.Set<LoginRecord>().AddAsync(record, cancellationToken).AsTask();

    public Task DeleteSessionsExpiredBeforeAsync(DateTimeOffset threshold, CancellationToken cancellationToken) =>
        dbContext.DeleteWhereAsync(dbContext.UserSessions.Where(x => x.ExpiresAtUtc < threshold), cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => dbContext.SaveChangesAsync(cancellationToken);
}

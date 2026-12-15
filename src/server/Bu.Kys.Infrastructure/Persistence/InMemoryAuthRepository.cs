using Bu.Kys.Application.Auth;
using Bu.Kys.Domain.Identity;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// Veritabanı olmadan çalışırken kullanılan kullanıcı deposu. API yeniden başlatılınca sıfırlanır.
/// </summary>
public sealed class InMemoryAuthRepository : IAuthRepository
{
    private readonly Lock sync = new();
    private readonly List<UserAccount> users = [];
    private readonly List<UserRole> userRoles = [];
    private readonly List<UserSession> sessions = [];

    public Task<UserAccount?> FindUserByIdentifierAsync(string normalizedIdentifier, CancellationToken cancellationToken)
    {
        lock (sync)
            return Task.FromResult(users.SingleOrDefault(x => x.Username == normalizedIdentifier || x.Email == normalizedIdentifier));
    }

    public Task<UserAccount?> GetUserAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (sync) return Task.FromResult(users.SingleOrDefault(x => x.Id == id));
    }

    public Task<bool> AnyUserAsync(CancellationToken cancellationToken)
    {
        lock (sync) return Task.FromResult(users.Count > 0);
    }

    public Task AddUserAsync(UserAccount user, CancellationToken cancellationToken)
    {
        lock (sync) users.Add(user);
        return Task.CompletedTask;
    }

    public Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken)
    {
        lock (sync) userRoles.Add(userRole);
        return Task.CompletedTask;
    }

    public Task<UserAccess> GetAccessAsync(Guid userId, CancellationToken cancellationToken)
    {
        lock (sync)
        {
            var roleIds = userRoles.Where(x => x.UserId == userId).Select(x => x.RoleId).ToHashSet();
            var roles = SystemRoles.All.Where(role => roleIds.Contains(role.Id) && role.IsActive).ToArray();
            var permissionIds = SystemRoles.Grants.Where(grant => roleIds.Contains(grant.RoleId)).Select(grant => grant.PermissionId).ToHashSet();
            return Task.FromResult(new UserAccess(
                roles.Select(role => role.Name).Order(StringComparer.Ordinal).ToArray(),
                Permissions.All.Where(permission => permissionIds.Contains(permission.Id)).Select(permission => permission.Code).Order(StringComparer.Ordinal).ToArray()));
        }
    }

    public Task AddSessionAsync(UserSession session, CancellationToken cancellationToken)
    {
        lock (sync) sessions.Add(session);
        return Task.CompletedTask;
    }

    public Task<UserSession?> FindSessionByTokenHashAsync(string tokenHash, CancellationToken cancellationToken)
    {
        lock (sync) return Task.FromResult(sessions.SingleOrDefault(x => x.TokenHash == tokenHash));
    }

    public Task<UserSession?> FindSessionByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        lock (sync) return Task.FromResult(sessions.SingleOrDefault(x => x.Id == id));
    }

    public List<LoginRecord> LoginRecords { get; } = [];

    public Task AddLoginRecordAsync(LoginRecord record, CancellationToken cancellationToken)
    {
        LoginRecords.Add(record);
        return Task.CompletedTask;
    }

    public Task DeleteSessionsExpiredBeforeAsync(DateTimeOffset threshold, CancellationToken cancellationToken)
    {
        lock (sync) sessions.RemoveAll(x => x.ExpiresAtUtc < threshold);
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

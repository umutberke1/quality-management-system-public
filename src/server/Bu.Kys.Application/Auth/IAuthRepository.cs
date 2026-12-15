using Bu.Kys.Domain.Identity;

namespace Bu.Kys.Application.Auth;

public interface IAuthRepository
{
    /// <summary>Normalleştirilmiş kullanıcı adı veya e-postayla kullanıcıyı bulur.</summary>
    Task<UserAccount?> FindUserByIdentifierAsync(string normalizedIdentifier, CancellationToken cancellationToken);
    Task<UserAccount?> GetUserAsync(Guid id, CancellationToken cancellationToken);
    Task<bool> AnyUserAsync(CancellationToken cancellationToken);
    Task AddUserAsync(UserAccount user, CancellationToken cancellationToken);
    Task AddUserRoleAsync(UserRole userRole, CancellationToken cancellationToken);
    Task<UserAccess> GetAccessAsync(Guid userId, CancellationToken cancellationToken);
    Task AddSessionAsync(UserSession session, CancellationToken cancellationToken);
    Task<UserSession?> FindSessionByTokenHashAsync(string tokenHash, CancellationToken cancellationToken);
    Task<UserSession?> FindSessionByIdAsync(Guid id, CancellationToken cancellationToken);
    /// <summary>Bitişinin üzerinden verilen süre geçmiş oturumları siler (saklama süresi).</summary>
    Task DeleteSessionsExpiredBeforeAsync(DateTimeOffset threshold, CancellationToken cancellationToken);
    /// <summary>Kullanıcı giriş kayıtları ekranı için başarılı ve başarısız girişler.</summary>
    Task AddLoginRecordAsync(LoginRecord record, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string passwordHash, string password);
}

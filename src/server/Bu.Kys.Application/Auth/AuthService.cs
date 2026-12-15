using Bu.Kys.Application.Common;
using Bu.Kys.Domain.Identity;

namespace Bu.Kys.Application.Auth;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<AuthenticatedSession?> ValidateTokenAsync(string token, CancellationToken cancellationToken);
    Task LogoutAsync(Guid sessionId, CancellationToken cancellationToken);
    Task<bool> EnsureInitialAdministratorAsync(InitialAdministrator administrator, CancellationToken cancellationToken);
}

/// <summary>Veritabanında hiç kullanıcı yokken oluşturulacak ilk yönetici (yalnız geliştirme ortamı).</summary>
public sealed record InitialAdministrator(string Username, string Email, string FullName, string Password);

public sealed class AuthService(IAuthRepository repository, IPasswordHasher passwordHasher, TimeProvider timeProvider) : IAuthService
{
    public const string InvalidCredentialsMessage = "E-posta, kullanıcı adı veya parola hatalı.";
    public const int MinimumPasswordLength = 8;
    public static readonly TimeSpan SessionLifetime = TimeSpan.FromHours(8);
    public static readonly TimeSpan RememberedSessionLifetime = TimeSpan.FromDays(30);
    /// <summary>DBA rehberi: süresi dolmuş oturum belirteçleri 30 gün saklanır.</summary>
    public static readonly TimeSpan ExpiredSessionRetention = TimeSpan.FromDays(30);

    // Bilinmeyen kullanıcıda da parola doğrulaması yapılır; yanıt süresi kullanıcının var olup olmadığını ele vermez.
    private static string? timingEqualizerHash;

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var identifier = UserAccount.NormalizeIdentifier(request.Identifier ?? string.Empty);
        var password = request.Password ?? string.Empty;
        if (identifier.Length == 0 || password.Length == 0)
            throw new UnauthorizedException(InvalidCredentialsMessage);

        var user = await repository.FindUserByIdentifierAsync(identifier, cancellationToken);
        if (user is null)
        {
            passwordHasher.Verify(timingEqualizerHash ??= passwordHasher.Hash("timing-equalizer"), password);
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        var now = timeProvider.GetUtcNow();
        if (!passwordHasher.Verify(user.PasswordHash, password) || !user.IsActive)
        {
            await repository.AddLoginRecordAsync(new LoginRecord { Id = Guid.NewGuid(), UserId = user.Id, IsSucceeded = false, CreatedAtUtc = now }, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedException(InvalidCredentialsMessage);
        }

        var (token, tokenHash) = SessionTokens.Create();
        var session = new UserSession(user.Id, tokenHash, now, now + (request.Remember ? RememberedSessionLifetime : SessionLifetime));

        await repository.DeleteSessionsExpiredBeforeAsync(now - ExpiredSessionRetention, cancellationToken);
        await repository.AddSessionAsync(session, cancellationToken);
        user.RecordLogin(now);
        await repository.AddLoginRecordAsync(new LoginRecord { Id = Guid.NewGuid(), UserId = user.Id, IsSucceeded = true, CreatedAtUtc = now }, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        var access = await repository.GetAccessAsync(user.Id, cancellationToken);
        return new LoginResponse(token, session.ExpiresAtUtc, ToResponse(user, access));
    }

    public async Task<AuthenticatedSession?> ValidateTokenAsync(string token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token)) return null;

        var session = await repository.FindSessionByTokenHashAsync(SessionTokens.Hash(token), cancellationToken);
        if (session is null || !session.IsActiveAt(timeProvider.GetUtcNow())) return null;

        var user = await repository.GetUserAsync(session.UserId, cancellationToken);
        if (user is null || !user.IsActive) return null;

        var access = await repository.GetAccessAsync(user.Id, cancellationToken);
        return new AuthenticatedSession(session.Id, ToResponse(user, access));
    }

    public async Task LogoutAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await repository.FindSessionByIdAsync(sessionId, cancellationToken);
        if (session is null) return;
        session.Revoke(timeProvider.GetUtcNow());
        await repository.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> EnsureInitialAdministratorAsync(InitialAdministrator administrator, CancellationToken cancellationToken)
    {
        if (await repository.AnyUserAsync(cancellationToken)) return false;

        if (administrator.Password.Length < MinimumPasswordLength)
            throw new ArgumentException($"İlk yönetici parolası en az {MinimumPasswordLength} karakter olmalıdır.");

        var user = UserAccount.Create(
            administrator.Username, administrator.Email, administrator.FullName,
            passwordHasher.Hash(administrator.Password), timeProvider.GetUtcNow());
        await repository.AddUserAsync(user, cancellationToken);
        await repository.AddUserRoleAsync(new UserRole(user.Id, SystemRoles.ByCode(SystemRoles.SystemAdministrator).Id, null), cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CurrentUserResponse ToResponse(UserAccount user, UserAccess access) =>
        new(user.Id, user.Username, user.Email, user.FullName, access.Roles, access.Permissions);
}

namespace Bu.Kys.Domain.Identity;

/// <summary>
/// Giriş oturumu. İstemciye verilen belirtecin kendisi saklanmaz, yalnız SHA-256 özeti tutulur.
/// </summary>
public sealed class UserSession
{
    private UserSession() { }

    public UserSession(Guid userId, string tokenHash, DateTimeOffset createdAtUtc, DateTimeOffset expiresAtUtc)
    {
        if (expiresAtUtc <= createdAtUtc)
            throw new ArgumentException("Oturum bitiş zamanı başlangıçtan sonra olmalıdır.", nameof(expiresAtUtc));

        Id = Guid.NewGuid();
        UserId = userId;
        TokenHash = tokenHash;
        CreatedAtUtc = createdAtUtc;
        ExpiresAtUtc = expiresAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset? RevokedAtUtc { get; private set; }

    public bool IsActiveAt(DateTimeOffset now) => RevokedAtUtc is null && ExpiresAtUtc > now;

    public void Revoke(DateTimeOffset now) => RevokedAtUtc ??= now;
}

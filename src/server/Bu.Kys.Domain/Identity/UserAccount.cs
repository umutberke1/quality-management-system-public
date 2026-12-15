namespace Bu.Kys.Domain.Identity;

/// <summary>
/// Sisteme giriş yapan kişi. Parola yalnız hash olarak tutulur.
/// </summary>
public sealed class UserAccount
{
    private UserAccount() { }

    private UserAccount(Guid id, string username, string email, string fullName, string passwordHash, DateTimeOffset createdAtUtc)
    {
        Id = id;
        Username = username;
        Email = email;
        FullName = fullName;
        PasswordHash = passwordHash;
        IsActive = true;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string FullName { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>Unvan (titles tablosu); boş olabilir.</summary>
    public Guid? TitleId { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }
    public DateTimeOffset? LastLoginAtUtc { get; private set; }

    public static UserAccount Create(string username, string email, string fullName, string passwordHash, DateTimeOffset now)
    {
        var normalizedUsername = NormalizeIdentifier(username);
        var normalizedEmail = NormalizeIdentifier(email);
        var normalizedName = fullName.Trim();

        if (normalizedUsername.Length is < 3 or > 60)
            throw new ArgumentException("Kullanıcı adı 3-60 karakter olmalıdır.", nameof(username));

        if (normalizedEmail.Length is < 5 or > 160 || !normalizedEmail.Contains('@'))
            throw new ArgumentException("Geçerli bir e-posta adresi girilmelidir.", nameof(email));

        if (normalizedName.Length is < 3 or > 120)
            throw new ArgumentException("Ad soyad 3-120 karakter olmalıdır.", nameof(fullName));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Parola hash'i boş olamaz.", nameof(passwordHash));

        return new UserAccount(Guid.NewGuid(), normalizedUsername, normalizedEmail, normalizedName, passwordHash, now);
    }

    /// <summary>Kullanıcı adı ve e-posta büyük/küçük harf duyarsız karşılaştırılır.</summary>
    public static string NormalizeIdentifier(string value) => value.Trim().ToLowerInvariant();

    public void RecordLogin(DateTimeOffset now) => LastLoginAtUtc = now;

    public void ChangePasswordHash(string passwordHash, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Parola hash'i boş olamaz.", nameof(passwordHash));
        PasswordHash = passwordHash;
        UpdatedAtUtc = now;
    }

    public void Deactivate(DateTimeOffset now)
    {
        IsActive = false;
        UpdatedAtUtc = now;
    }
}

namespace Bu.Kys.Application.Auth;

public sealed record LoginRequest(string Identifier, string Password, bool Remember);

public sealed record CurrentUserResponse(
    Guid Id,
    string Username,
    string Email,
    string FullName,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAtUtc, CurrentUserResponse User);

/// <summary>Belirteci doğrulanmış istek için oturum ve kullanıcı bilgisi.</summary>
public sealed record AuthenticatedSession(Guid SessionId, CurrentUserResponse User);

/// <summary>Kullanıcının rol adları ve izin kodları.</summary>
public sealed record UserAccess(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions);

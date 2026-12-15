using System.Security.Claims;
using System.Text.Encodings.Web;
using Bu.Kys.Application.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Bu.Kys.Api.Auth;

/// <summary>
/// <c>Authorization: Bearer &lt;belirteç&gt;</c> başlığındaki oturum belirtecini veritabanındaki oturumla doğrular.
/// </summary>
public sealed class SessionTokenAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IAuthService authService)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "SessionToken";
    public const string PermissionClaim = "permission";
    public const string SessionIdClaim = "session_id";
    private const string BearerPrefix = "Bearer ";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string? header = Request.Headers.Authorization;
        if (header is null || !header.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.NoResult();

        var session = await authService.ValidateTokenAsync(header[BearerPrefix.Length..].Trim(), Context.RequestAborted);
        if (session is null)
            return AuthenticateResult.Fail("Oturum geçersiz veya süresi dolmuş.");

        Context.Items[typeof(AuthenticatedSession)] = session;
        var user = session.User;
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(SessionIdClaim, session.SessionId.ToString()),
            .. user.Roles.Select(role => new Claim(ClaimTypes.Role, role)),
            .. user.Permissions.Select(permission => new Claim(PermissionClaim, permission)),
        ];
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, SchemeName));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, SchemeName));
    }
}

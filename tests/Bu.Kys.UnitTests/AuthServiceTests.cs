using Bu.Kys.Application.Auth;
using Bu.Kys.Application.Common;
using Bu.Kys.Domain.Identity;
using Bu.Kys.Infrastructure.Persistence;

namespace Bu.Kys.UnitTests;

public sealed class AuthServiceTests
{
    private static readonly InitialAdministrator Admin = new("Kalite.Admin", "Kalite.Admin@Belek.edu.tr", "Kalite Yöneticisi", "test-parolasi");

    [Fact]
    public async Task LoginAsync_AcceptsUsernameOrEmailCaseInsensitively()
    {
        var (service, _, _) = await CreateServiceWithAdminAsync();

        var byUsername = await service.LoginAsync(new(" KALITE.ADMIN ", Admin.Password, false), default);
        var byEmail = await service.LoginAsync(new("kalite.admin@belek.edu.tr", Admin.Password, false), default);

        Assert.Equal("kalite.admin", byUsername.User.Username);
        Assert.Equal(byUsername.User.Id, byEmail.User.Id);
        Assert.NotEqual(byUsername.Token, byEmail.Token);
        Assert.Contains("Sistem Yöneticisi", byUsername.User.Roles);
        Assert.Contains(Permissions.UnitsManage, byUsername.User.Permissions);
    }

    [Theory]
    [InlineData("kalite.admin", "yanlis-parola")]
    [InlineData("olmayan.kullanici", "test-parolasi")]
    [InlineData("", "")]
    public async Task LoginAsync_RejectsInvalidCredentialsWithSameMessage(string identifier, string password)
    {
        var (service, _, _) = await CreateServiceWithAdminAsync();

        var error = await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new(identifier, password, false), default));

        Assert.Equal(AuthService.InvalidCredentialsMessage, error.Message);
    }

    [Fact]
    public async Task LoginAsync_RejectsInactiveUser()
    {
        var (service, repository, time) = await CreateServiceWithAdminAsync();
        var user = await repository.FindUserByIdentifierAsync("kalite.admin", default);
        user!.Deactivate(time.GetUtcNow());

        await Assert.ThrowsAsync<UnauthorizedException>(() => service.LoginAsync(new("kalite.admin", Admin.Password, false), default));
    }

    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 24 * 30)]
    public async Task LoginAsync_SetsSessionLifetimeByRememberChoice(bool remember, int expectedHours)
    {
        var (service, _, time) = await CreateServiceWithAdminAsync();

        var response = await service.LoginAsync(new("kalite.admin", Admin.Password, remember), default);

        Assert.Equal(time.GetUtcNow().AddHours(expectedHours), response.ExpiresAtUtc);
    }

    [Fact]
    public async Task ValidateTokenAsync_ReturnsUserUntilSessionExpires()
    {
        var (service, _, time) = await CreateServiceWithAdminAsync();
        var login = await service.LoginAsync(new("kalite.admin", Admin.Password, false), default);

        var valid = await service.ValidateTokenAsync(login.Token, default);
        time.Advance(AuthService.SessionLifetime + TimeSpan.FromSeconds(1));
        var expired = await service.ValidateTokenAsync(login.Token, default);

        Assert.Equal("kalite.admin", valid?.User.Username);
        Assert.Null(expired);
        Assert.Null(await service.ValidateTokenAsync("uydurma-belirtec", default));
    }

    [Fact]
    public async Task LogoutAsync_RevokesOnlyThatSession()
    {
        var (service, _, _) = await CreateServiceWithAdminAsync();
        var first = await service.LoginAsync(new("kalite.admin", Admin.Password, false), default);
        var second = await service.LoginAsync(new("kalite.admin", Admin.Password, false), default);
        var firstSession = await service.ValidateTokenAsync(first.Token, default);

        await service.LogoutAsync(firstSession!.SessionId, default);

        Assert.Null(await service.ValidateTokenAsync(first.Token, default));
        Assert.NotNull(await service.ValidateTokenAsync(second.Token, default));
    }

    [Fact]
    public async Task LoginAsync_DeletesSessionsExpiredLongerThanRetention()
    {
        var (service, repository, time) = await CreateServiceWithAdminAsync();
        var old = await service.LoginAsync(new("kalite.admin", Admin.Password, false), default);
        var oldHash = SessionTokens.Hash(old.Token);

        time.Advance(AuthService.SessionLifetime + AuthService.ExpiredSessionRetention + TimeSpan.FromMinutes(1));
        await service.LoginAsync(new("kalite.admin", Admin.Password, false), default);

        Assert.Null(await repository.FindSessionByTokenHashAsync(oldHash, default));
    }

    [Fact]
    public async Task EnsureInitialAdministratorAsync_CreatesAdministratorOnlyOnce()
    {
        var (service, _, _) = CreateService();

        Assert.True(await service.EnsureInitialAdministratorAsync(Admin, default));
        Assert.False(await service.EnsureInitialAdministratorAsync(Admin with { Username = "ikinci.admin", Email = "ikinci@belek.edu.tr" }, default));
    }

    [Fact]
    public async Task EnsureInitialAdministratorAsync_RejectsShortPassword()
    {
        var (service, _, _) = CreateService();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.EnsureInitialAdministratorAsync(Admin with { Password = "kisa" }, default));
    }

    [Fact]
    public void SessionTokens_StoresOnlyHashOfToken()
    {
        var (token, hash) = SessionTokens.Create();

        Assert.NotEqual(token, hash);
        Assert.Equal(64, hash.Length);
        Assert.Equal(hash, SessionTokens.Hash(token));
    }

    private static async Task<(AuthService Service, InMemoryAuthRepository Repository, ManualTimeProvider Time)> CreateServiceWithAdminAsync()
    {
        var created = CreateService();
        await created.Service.EnsureInitialAdministratorAsync(Admin, default);
        return created;
    }

    private static (AuthService Service, InMemoryAuthRepository Repository, ManualTimeProvider Time) CreateService()
    {
        var repository = new InMemoryAuthRepository();
        var time = new ManualTimeProvider(new DateTimeOffset(2026, 12, 8, 9, 0, 0, TimeSpan.Zero));
        return (new AuthService(repository, new PlainTestHasher(), time), repository, time);
    }

    /// <summary>Servis testlerini hızlandırmak için; gerçek hash'leme Pbkdf2PasswordHasherTests'te sınanır.</summary>
    private sealed class PlainTestHasher : IPasswordHasher
    {
        public string Hash(string password) => "test$" + password;
        public bool Verify(string passwordHash, string password) => passwordHash == "test$" + password;
    }

    private sealed class ManualTimeProvider(DateTimeOffset start) : TimeProvider
    {
        private DateTimeOffset now = start;
        public override DateTimeOffset GetUtcNow() => now;
        public void Advance(TimeSpan by) => now += by;
    }
}

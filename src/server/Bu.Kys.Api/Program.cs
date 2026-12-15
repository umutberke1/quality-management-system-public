using Bu.Kys.Api;
using Bu.Kys.Api.Auth;
using Bu.Kys.Api.Middleware;
using Bu.Kys.Application.Auth;
using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Identity;
using Microsoft.AspNetCore.Authentication;
using Bu.Kys.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options => options.SwaggerDoc("v1", new()
{
    Title = "BU Kalite Yönetim Sistemi API",
    Version = "v1"
}));
builder.Services.AddHealthChecks();
builder.Services.AddScoped<IUnitService, UnitService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<RetentionCleanupService>();
builder.Services
    .AddAuthentication(SessionTokenAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, SessionTokenAuthenticationHandler>(SessionTokenAuthenticationHandler.SchemeName, null);
builder.Services.AddAuthorization(options =>
{
    // Her izin kodu aynı adla bir politika olur: [Authorize(Policy = Permissions.UnitsManage)]
    foreach (var permission in Permissions.All)
        options.AddPolicy(permission.Code, policy => policy.RequireClaim(SessionTokenAuthenticationHandler.PermissionClaim, permission.Code));
});
builder.Services.AddCors(options => options.AddPolicy("frontend", policy => policy
    .WithOrigins(builder.Configuration["Frontend:Origin"] ?? "http://localhost:5173")
    .AllowAnyHeader()
    .AllowAnyMethod()));

// Okul sunucusunda TLS'i ters vekil (nginx) sonlandırır; şema, istemci IP'si ve ana makine X-Forwarded-* başlıklarından gelir.
// Başlıklara yalnız güvenilen vekilden gelince uyulur: varsayılan döngü adresidir, ek vekil IP'leri
// ForwardedHeaders:TrustedProxies (virgülle ayrılmış) ile verilir.
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost;
    var trusted = builder.Configuration["ForwardedHeaders:TrustedProxies"] ?? "";
    foreach (var address in trusted.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
    {
        if (System.Net.IPAddress.TryParse(address, out var ip)) options.KnownProxies.Add(ip);
    }
});

var app = builder.Build();
app.UseForwardedHeaders();
// Yalnız yerel geliştirme veritabanında açılır; merkezi sunucuda DDL yetkisi yoktur, tabloları DBA ekibi kurar.
if (app.Configuration.GetValue<bool>("Persistence:ApplyMigrations"))
{
    await app.Services.ApplyDatabaseMigrationsAsync();
}
await app.Services.EnsureInMemoryDatabaseAsync();
// İlk yönetici varsayılan olarak yalnız yerel ortamda (yerel PostgreSQL veya bellek içi depo) oluşturulur.
var usesLocalStore = app.Configuration.GetValue<bool>("Persistence:ApplyMigrations")
    || !string.Equals(app.Configuration["Persistence:Provider"], "Postgres", StringComparison.OrdinalIgnoreCase);
if (app.Environment.IsDevelopment() && usesLocalStore)
{
    await app.Services.SeedInitialAdministratorAsync(app.Configuration, app.Logger);
}
else if (app.Configuration.GetValue<bool>("Seed:AllowOnServer"))
{
    // Merkezi veritabanında yalnız bilinçli açılırsa ve kullanıcı tablosu boşsa test yöneticisi oluşturulur (yalnız sahte test hesabı;
    // parola .env'den gelir, veritabanında hash olarak saklanır). Hesap oluşunca Seed__AllowOnServer ve parola .env'den kaldırılmalıdır.
    try
    {
        await app.Services.SeedInitialAdministratorAsync(app.Configuration, app.Logger);
    }
    catch (Exception exception)
    {
        app.Logger.LogError(exception, "Sunucuda ilk yönetici oluşturulamadı; API yine de başlatılıyor.");
    }
}
app.UseExceptionHandler();
app.UseMiddleware<CorrelationIdMiddleware>();
// Okul sunucusunda HTTPS yönlendirmesini ters vekil yapar, API düz HTTP dinler; orada Https:Redirect=false kalmalıdır
// (açılırsa vekil ile API arasında yönlendirme döngüsü oluşabilir).
if (!app.Environment.IsDevelopment() && app.Configuration.GetValue("Https:Redirect", true))
{
    app.UseHttpsRedirection();
}
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "BU KYS API v1"));
// live hiçbir kontrol çalıştırmaz (veritabanına gitmez); ready yalnız "ready" etiketli kontrolleri çalıştırır.
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains(DependencyInjection.ReadyTag)
});
app.MapControllers();
app.Run();

public partial class Program;

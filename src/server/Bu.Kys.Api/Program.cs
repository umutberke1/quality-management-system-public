using Bu.Kys.Api;
using Bu.Kys.Api.Auth;
using Bu.Kys.Api.Middleware;
using Bu.Kys.Application.Auth;
using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Identity;
using Microsoft.AspNetCore.Authentication;
using Bu.Kys.Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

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

var app = builder.Build();
// Yalnız yerel geliştirme veritabanında açılır; merkezi sunucuda DDL yetkisi yoktur, tabloları DBA ekibi kurar.
if (app.Configuration.GetValue<bool>("Persistence:ApplyMigrations"))
{
    await app.Services.ApplyDatabaseMigrationsAsync();
}
await app.Services.EnsureInMemoryDatabaseAsync();
// İlk yönetici yalnız yerel ortamda (yerel PostgreSQL veya bellek içi depo) oluşturulur; merkezi veritabanında hiç çalışmaz.
var usesLocalStore = app.Configuration.GetValue<bool>("Persistence:ApplyMigrations")
    || !string.Equals(app.Configuration["Persistence:Provider"], "Postgres", StringComparison.OrdinalIgnoreCase);
if (app.Environment.IsDevelopment() && usesLocalStore)
{
    await app.Services.SeedInitialAdministratorAsync(app.Configuration, app.Logger);
}
app.UseExceptionHandler();
app.UseMiddleware<CorrelationIdMiddleware>();
// Okul sunucusunda henüz yalnız HTTP portları var; orada Https:Redirect=false ile kapatılır.
// Sertifika veya HTTPS sonlandıran bir ters vekil kurulunca yeniden açılmalıdır.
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

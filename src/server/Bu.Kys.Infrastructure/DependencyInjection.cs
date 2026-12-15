using Bu.Kys.Application.Auth;
using Bu.Kys.Application.Units;
using Bu.Kys.Infrastructure.Persistence;
using Bu.Kys.Infrastructure.Security;
using Bu.Kys.Infrastructure.Storage;
using Bu.Kys.Application.Resources;
using Bu.Kys.Application.Insights;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Bu.Kys.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Yalnız /health/ready uç noktasında çalışan kontrollerin etiketi.</summary>
    public const string ReadyTag = "ready";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();

        var provider = configuration["Persistence:Provider"] ?? "InMemory";
        if (provider.Equals("Postgres", StringComparison.OrdinalIgnoreCase))
        {
            var connectionString = configuration.GetConnectionString("KysDatabase")
                ?? throw new InvalidOperationException("Postgres kullanılırken KysDatabase bağlantı dizesi tanımlanmalıdır.");
            services.AddDbContext<KysDbContext>(options => KysDbContextOptions.Configure(options, connectionString));
            services.AddSingleton<DatabaseHealthCheck>();
            services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database", tags: [ReadyTag]);
        }
        else
        {
            // Yerel geliştirme ve testler: aynı EF modeli bellek içi veritabanında çalışır, veri uygulama kapanınca silinir.
            var root = new InMemoryDatabaseRoot();
            services.AddDbContext<KysDbContext>(options => options.UseInMemoryDatabase("bu-kys", root));
        }

        services.AddScoped<IUnitRepository, UnitRepository>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<IResourceStore, EfResourceStore>();
        services.AddScoped<IQualityInsights, QualityInsights>();
        services.AddScoped<ResourceService>();
        var storageRoot = configuration["Storage:Root"] ?? Path.Combine(AppContext.BaseDirectory, "storage");
        services.AddSingleton<IFileStorage>(new LocalFileStorage(storageRoot));
        return services;
    }

    /// <summary>
    /// Hiç kullanıcı yoksa <c>Seed:Admin*</c> ayarlarıyla ilk yöneticiyi oluşturur.
    /// Yalnız yerel geliştirmede çağrılır; parola ayarı yoksa hiçbir şey yapmaz.
    /// Parola depoya yazılmaz: .env (Docker) veya dotnet user-secrets ile verilir.
    /// </summary>
    public static async Task SeedInitialAdministratorAsync(this IServiceProvider services, IConfiguration configuration, ILogger logger)
    {
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:AdminPassword tanımlı değil; ilk yönetici hesabı oluşturulmadı.");
            return;
        }

        await using var scope = services.CreateAsyncScope();
        var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
        var created = await authService.EnsureInitialAdministratorAsync(new InitialAdministrator(
            configuration["Seed:AdminUsername"] ?? "kalite.admin",
            configuration["Seed:AdminEmail"] ?? "kalite.admin@belek.edu.tr",
            configuration["Seed:AdminFullName"] ?? "Kalite Yöneticisi",
            password), CancellationToken.None);
        if (created)
            logger.LogInformation("İlk yönetici hesabı oluşturuldu.");
    }

    /// <summary>Bellek içi veritabanında tabloları ve başlangıç verilerini oluşturur (merkezi veritabanında çağrılmaz).</summary>
    public static async Task EnsureInMemoryDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<KysDbContext>();
        if (!dbContext.Database.IsRelational()) await dbContext.Database.EnsureCreatedAsync();
    }

    public static async Task ApplyDatabaseMigrationsAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetService<KysDbContext>()
            ?? throw new InvalidOperationException("Migration uygulamak için Persistence:Provider Postgres olmalıdır.");
        await dbContext.Database.MigrateAsync();
    }
}

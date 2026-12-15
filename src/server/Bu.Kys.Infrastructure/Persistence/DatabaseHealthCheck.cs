using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// Merkezi veritabanı 18 ekiple paylaşıldığı için bağlantı en fazla dakikada bir denenir;
/// aradaki isteklere son sonuç döner.
/// </summary>
public sealed class DatabaseHealthCheck(IServiceScopeFactory scopeFactory, TimeProvider timeProvider) : IHealthCheck
{
    public static readonly TimeSpan CacheDuration = TimeSpan.FromSeconds(60);

    private readonly SemaphoreSlim gate = new(1, 1);
    private HealthCheckResult? lastResult;
    private DateTimeOffset lastCheckedAt;

    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await gate.WaitAsync(cancellationToken);
        try
        {
            var now = timeProvider.GetUtcNow();
            if (lastResult is { } cached && now - lastCheckedAt < CacheDuration)
            {
                return cached;
            }

            await using var scope = scopeFactory.CreateAsyncScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<KysDbContext>();
            bool canConnect;
            try
            {
                canConnect = await dbContext.Database.CanConnectAsync(cancellationToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                canConnect = false;
            }

            lastResult = canConnect
                ? HealthCheckResult.Healthy("Veritabanına bağlanıldı.")
                : HealthCheckResult.Unhealthy("Veritabanına bağlanılamadı.");
            lastCheckedAt = now;
            return lastResult.Value;
        }
        finally
        {
            gate.Release();
        }
    }
}

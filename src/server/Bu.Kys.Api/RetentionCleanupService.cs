using Bu.Kys.Application.Insights;

namespace Bu.Kys.Api;

/// <summary>
/// Günde bir kez, bir yıldan eski işlem ve giriş kayıtlarını siler (DBA rehberi: hızlı büyüyen tablolar için saklama süresi).
/// Süresi dolan oturumlar ayrıca her girişte temizlenir.
/// </summary>
public sealed class RetentionCleanupService(IServiceScopeFactory scopes, TimeProvider time, ILogger<RetentionCleanupService> logger) : BackgroundService
{
    public static readonly TimeSpan LogRetention = TimeSpan.FromDays(365);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(24));
        try
        {
            do
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    var removed = await scope.ServiceProvider.GetRequiredService<IQualityInsights>()
                        .PurgeExpiredLogsAsync(time.GetUtcNow() - LogRetention, stoppingToken);
                    if (removed > 0) logger.LogInformation("Saklama süresi dolan {Count} kayıt silindi.", removed);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    logger.LogWarning(exception, "Eski kayıtlar temizlenemedi; bir sonraki gün yeniden denenecek.");
                }
            }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // Uygulama kapanıyor; hata değildir.
        }
    }
}

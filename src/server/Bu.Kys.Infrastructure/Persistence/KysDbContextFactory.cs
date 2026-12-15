using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Bu.Kys.Infrastructure.Persistence;

/// <summary>
/// Yalnız "dotnet ef" araçları içindir; migration ve SQL betiği üretmek veritabanına bağlanmaz.
/// </summary>
public sealed class KysDbContextFactory : IDesignTimeDbContextFactory<KysDbContext>
{
    public KysDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__KysDatabase")
            ?? "Host=localhost;Port=5432;Database=bu_kys;Username=bu_kys";
        var options = new DbContextOptionsBuilder<KysDbContext>();
        KysDbContextOptions.Configure(options, connectionString);
        return new KysDbContext(options.Options);
    }
}

using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

public static class KysDbContextOptions
{
    public static DbContextOptionsBuilder Configure(DbContextOptionsBuilder options, string connectionString) =>
        options
            .UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable(KysDbContext.MigrationsHistoryTable, KysDbContext.SchemaName))
            .UseSnakeCaseNamingConvention();
}

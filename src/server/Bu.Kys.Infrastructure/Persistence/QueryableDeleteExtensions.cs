using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.Infrastructure.Persistence;

internal static class QueryableDeleteExtensions
{
    /// <summary>
    /// PostgreSQL'de tek DELETE komutuyla siler. Bellek içi veritabanı toplu silmeyi desteklemediği için
    /// orada kayıtlar yüklenip tek tek silinir (yalnız yerel geliştirme ve testler).
    /// </summary>
    public static async Task<int> DeleteWhereAsync<T>(this DbContext db, IQueryable<T> query, CancellationToken ct) where T : class
    {
        if (db.Database.IsRelational()) return await query.ExecuteDeleteAsync(ct);
        var items = await query.ToListAsync(ct);
        db.Set<T>().RemoveRange(items);
        await db.SaveChangesAsync(ct);
        return items.Count;
    }
}

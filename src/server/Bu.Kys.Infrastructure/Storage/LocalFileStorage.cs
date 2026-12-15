using Bu.Kys.Application.Resources;

namespace Bu.Kys.Infrastructure.Storage;

/// <summary>
/// Dosyaları sunucudaki bir klasörde (<c>Storage:Root</c>) saklar. Veritabanına yalnız göreli yol yazılır.
/// Dosya adı rastgele üretilir; kullanıcının verdiği ad yol olarak hiç kullanılmaz.
/// </summary>
public sealed class LocalFileStorage(string root) : IFileStorage
{
    private readonly string root = Path.GetFullPath(root);

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken cancellationToken)
    {
        var relative = Path.Combine(DateTime.UtcNow.ToString("yyyy-MM"), $"{Guid.NewGuid():N}{extension}");
        var full = Resolve(relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using var target = File.Create(full);
        await content.CopyToAsync(target, cancellationToken);
        return relative.Replace('\\', '/');
    }

    public Stream OpenRead(string storagePath)
    {
        var full = Resolve(storagePath);
        if (!File.Exists(full)) throw new Application.Common.NotFoundException("Dosya sunucuda bulunamadı.");
        return File.OpenRead(full);
    }

    public void Delete(string storagePath)
    {
        var full = Resolve(storagePath);
        if (File.Exists(full)) File.Delete(full);
    }

    private string Resolve(string relative)
    {
        var full = Path.GetFullPath(Path.Combine(root, relative));
        if (!full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new ArgumentException("Geçersiz dosya yolu.");
        return full;
    }
}

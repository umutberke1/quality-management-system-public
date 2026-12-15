namespace Bu.Kys.Domain.Identity;

/// <summary>Kullanıcı giriş kaydı (Sistem Yönetimi → Kullanıcı Giriş Kayıtları). Bir yıldan eski kayıtlar silinir; IP adresi tutulmaz.</summary>
public sealed class LoginRecord
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public bool IsSucceeded { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
}

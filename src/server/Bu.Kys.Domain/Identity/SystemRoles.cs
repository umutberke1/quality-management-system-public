namespace Bu.Kys.Domain.Identity;

/// <summary>
/// Sistemle birlikte gelen izinler. Kodlar API yetki politikalarında kullanılır.
/// </summary>
public static class Permissions
{
    public const string UnitsManage = "units.manage";
    public const string UsersManage = "users.manage";
    public const string RecordsApprove = "records.approve";
    public const string RecordsManage = "records.manage";
    public const string SystemManage = "system.manage";

    public static readonly Permission[] All =
    [
        new(Guid.Parse("20000000-0000-0000-0000-000000000001"), UnitsManage, "Birim yönetimi"),
        new(Guid.Parse("20000000-0000-0000-0000-000000000002"), UsersManage, "Kullanıcı ve yetki yönetimi"),
        new(Guid.Parse("20000000-0000-0000-0000-000000000003"), RecordsApprove, "Kayıt onaylama"),
        new(Guid.Parse("20000000-0000-0000-0000-000000000004"), RecordsManage, "Kalite kaydı ekleme ve düzenleme"),
        new(Guid.Parse("20000000-0000-0000-0000-000000000005"), SystemManage, "Sistem tanımlarını yönetme"),
    ];
}

/// <summary>
/// BKYS kılavuzundaki temel roller. Yeni roller ileride Sistem Yönetimi → Roller ekranından eklenecek.
/// </summary>
public static class SystemRoles
{
    public const string SystemAdministrator = "sistem_yoneticisi";
    public const string QualityManager = "kalite_yoneticisi";
    public const string UnitUser = "birim_kullanicisi";

    public static readonly Role[] All =
    [
        new(Guid.Parse("10000000-0000-0000-0000-000000000001"), SystemAdministrator, "Sistem Yöneticisi"),
        new(Guid.Parse("10000000-0000-0000-0000-000000000002"), QualityManager, "Kalite Yöneticisi"),
        new(Guid.Parse("10000000-0000-0000-0000-000000000003"), UnitUser, "Birim Kullanıcısı"),
    ];

    public static Role ByCode(string code) => All.Single(role => role.Code == code);

    /// <summary>Hangi rolün hangi izinlere sahip olduğu.</summary>
    public static readonly RolePermission[] Grants =
    [
        .. Permissions.All.Select(permission => new RolePermission(ByCode(SystemAdministrator).Id, permission.Id)),
        new(ByCode(QualityManager).Id, PermissionId(Permissions.UnitsManage)),
        new(ByCode(QualityManager).Id, PermissionId(Permissions.RecordsApprove)),
        new(ByCode(QualityManager).Id, PermissionId(Permissions.RecordsManage)),
        new(ByCode(UnitUser).Id, PermissionId(Permissions.RecordsManage)),
    ];

    private static Guid PermissionId(string code) => Permissions.All.Single(permission => permission.Code == code).Id;
}

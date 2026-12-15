namespace Bu.Kys.Domain.Identity;

/// <summary>Kullanıcılara atanan rol (ör. Sistem Yöneticisi, Birim Kullanıcısı).</summary>
public sealed class Role
{
    private Role() { }

    public Role(Guid id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
        IsActive = true;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    /// <summary>Rolün İngilizce adı (kılavuz: Rol Tanımlama ekranı).</summary>
    public string? NameEn { get; private set; }
    public bool IsActive { get; private set; }
}

/// <summary>Bir rolün yapabileceği tek bir işlem (ör. units.manage).</summary>
public sealed class Permission
{
    private Permission() { }

    public Permission(Guid id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
}

public sealed class RolePermission
{
    private RolePermission() { }

    public RolePermission(Guid roleId, Guid permissionId)
    {
        RoleId = roleId;
        PermissionId = permissionId;
    }

    public Guid RoleId { get; private set; }
    public Guid PermissionId { get; private set; }
}

/// <summary>
/// Kullanıcıya verilen rol. UnitId boşsa rol tüm birimlerde geçerlidir;
/// doluysa yalnız o birim için yetki verilmiştir (kılavuz: Kişi Yetkilendirme).
/// </summary>
public sealed class UserRole
{
    private UserRole() { }

    public UserRole(Guid userId, Guid roleId, Guid? unitId)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RoleId = roleId;
        UnitId = unitId;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid RoleId { get; private set; }
    public Guid? UnitId { get; private set; }
}

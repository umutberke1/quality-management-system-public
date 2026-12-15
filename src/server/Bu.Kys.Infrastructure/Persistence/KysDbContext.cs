using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Units;
using Microsoft.EntityFrameworkCore;
using IdentityPermissions = Bu.Kys.Domain.Identity.Permissions;

namespace Bu.Kys.Infrastructure.Persistence;

public sealed class KysDbContext(DbContextOptions<KysDbContext> options) : DbContext(options)
{
    /// <summary>
    /// Merkezi veritabanında DBA ekibinin ayırdığı şema. Ham SQL dahil her yerde bu sabit kullanılır.
    /// </summary>
    public const string SchemaName = "belek_quality_assurance";

    public const string MigrationsHistoryTable = "__ef_migrations_history";

    private static readonly DateTimeOffset SeedCreatedAtUtc = new(2026, 12, 7, 0, 0, 0, TimeSpan.Zero);

    public DbSet<OrganizationalUnit> Units => Set<OrganizationalUnit>();
    public DbSet<UserAccount> Users => Set<UserAccount>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);
        ConfigureIdentity(modelBuilder);
        QualityModelConfiguration.Configure(modelBuilder);
        modelBuilder.Entity<OrganizationalUnit>(entity =>
        {
            entity.ToTable("units", t => t.HasCheckConstraint("ck_units_category", "category IS NULL OR category IN ('academic', 'administrative')"));
            entity.HasKey(x => x.Id).HasName("pk_units");
            entity.Property(x => x.Id).HasColumnName("id");
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.ParentId).HasColumnName("parent_id");
            entity.Property(x => x.Category).HasColumnName("category").HasMaxLength(20);
            entity.Property(x => x.IsActive).HasColumnName("is_active").IsRequired();
            entity.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();
            entity.Property(x => x.UpdatedAtUtc).HasColumnName("updated_at_utc");
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_units_code");
            entity.HasOne<OrganizationalUnit>().WithMany().HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict).HasConstraintName("fk_units_parent");

            var rootId = Guid.Parse("00000000-0000-0000-0000-000000000001");
            entity.HasData(
                new { Id = rootId, Code = "REK", Name = "Rektörlük", ParentId = (Guid?)null, IsActive = true, CreatedAtUtc = SeedCreatedAtUtc },
                new { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Code = "KLT", Name = "Kalite Koordinatörlüğü", ParentId = (Guid?)rootId, IsActive = true, CreatedAtUtc = SeedCreatedAtUtc },
                new { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Code = "MMF", Name = "Mühendislik ve Mimarlık Fakültesi", ParentId = (Guid?)rootId, IsActive = true, CreatedAtUtc = SeedCreatedAtUtc });
        });
    }

    /// <summary>
    /// Kullanıcı, rol, izin ve oturum tabloları. Kolon adları snake_case kuralından gelir.
    /// Roller ve izinler başlangıç verisidir; kullanıcılar uygulama üzerinden eklenir.
    /// </summary>
    private static void ConfigureIdentity(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Username).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(160).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(120).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(200).IsRequired();
            entity.HasIndex(x => x.Username).IsUnique().HasDatabaseName("ux_users_username");
            entity.HasIndex(x => x.Email).IsUnique().HasDatabaseName("ux_users_email");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_roles_code");
            entity.HasData(SystemRoles.All);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.ToTable("permissions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Code).HasMaxLength(60).IsRequired();
            entity.Property(x => x.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_permissions_code");
            entity.HasData(IdentityPermissions.All);
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.ToTable("role_permissions");
            entity.HasKey(x => new { x.RoleId, x.PermissionId });
            entity.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Permission>().WithMany().HasForeignKey(x => x.PermissionId).OnDelete(DeleteBehavior.Restrict);
            entity.HasData(SystemRoles.Grants);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.ToTable("user_roles");
            entity.HasKey(x => x.Id);
            entity.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<Role>().WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<OrganizationalUnit>().WithMany().HasForeignKey(x => x.UnitId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.UserId, x.RoleId, x.UnitId }).IsUnique().AreNullsDistinct(false)
                .HasDatabaseName("ux_user_roles_user_role_unit");
        });

        modelBuilder.Entity<UserSession>(entity =>
        {
            entity.ToTable("user_sessions");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.TokenHash).HasMaxLength(64).IsRequired();
            entity.HasOne<UserAccount>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => x.TokenHash).IsUnique().HasDatabaseName("ux_user_sessions_token_hash");
            entity.HasIndex(x => x.ExpiresAtUtc).HasDatabaseName("ix_user_sessions_expires_at_utc");
        });
    }
}

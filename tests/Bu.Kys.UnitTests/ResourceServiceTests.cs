using System.Text.Json;
using Bu.Kys.Application.Common;
using Bu.Kys.Application.Resources;
using Bu.Kys.Domain.Identity;
using Bu.Kys.Domain.Quality;
using Bu.Kys.Infrastructure.Persistence;
using Bu.Kys.Infrastructure.Security;
using Bu.Kys.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;

namespace Bu.Kys.UnitTests;

/// <summary>Kılavuz ekranlarının ortak kuralları; bellek içi EF veritabanıyla çalışır, kayıtlar sahte veridir.</summary>
public sealed class ResourceServiceTests : IDisposable
{
    private static readonly Guid Rectorate = Guid.Parse("00000000-0000-0000-0000-000000000001");
    private static readonly Guid Quality = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private static readonly Guid Engineering = Guid.Parse("00000000-0000-0000-0000-000000000003");

    private readonly string storageRoot = Path.Combine(Path.GetTempPath(), "bu-kys-tests", Guid.NewGuid().ToString("N"));
    private readonly KysDbContext db;
    private readonly ResourceService service;
    private readonly Guid adminId;
    private readonly Guid unitUserId;

    public ResourceServiceTests()
    {
        db = new KysDbContext(new DbContextOptionsBuilder<KysDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        db.Database.EnsureCreated();
        var hasher = new Pbkdf2PasswordHasher();
        var admin = UserAccount.Create("kalite.admin", "kalite.admin@ornek.edu.tr", "Sahte Yönetici", hasher.Hash("test-parolasi"), DateTimeOffset.UtcNow);
        var unitUser = UserAccount.Create("birim.kullanici", "birim@ornek.edu.tr", "Sahte Birim Kullanıcısı", hasher.Hash("test-parolasi"), DateTimeOffset.UtcNow);
        db.AddRange(admin, unitUser,
            new UserRole(admin.Id, SystemRoles.ByCode(SystemRoles.QualityManager).Id, null),
            new UserRole(unitUser.Id, SystemRoles.ByCode(SystemRoles.UnitUser).Id, Engineering));
        db.SaveChanges();
        adminId = admin.Id;
        unitUserId = unitUser.Id;
        service = new ResourceService(new EfResourceStore(db), new LocalFileStorage(storageRoot), hasher, TimeProvider.System);
    }

    public void Dispose()
    {
        db.Dispose();
        if (Directory.Exists(storageRoot)) Directory.Delete(storageRoot, recursive: true);
    }

    private Task<UserScope> AdminAsync() => service.ScopeAsync(adminId,
        new HashSet<string> { Permissions.RecordsManage, Permissions.RecordsApprove, Permissions.UnitsManage }, default);

    private Task<UserScope> UnitUserAsync() => service.ScopeAsync(unitUserId, new HashSet<string> { Permissions.RecordsManage }, default);

    private static Dictionary<string, JsonElement> Body(object value) =>
        JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(JsonSerializer.Serialize(value))!;

    private static object Risk(Guid unitId, int impact = 4) => new
    {
        unitId, riskType = "process", description = "Sahte risk: laboratuvar cihazı arızası", impact = impact.ToString(), probability = "3",
        status = "not_evaluated",
    };

    [Fact]
    public void Catalog_CoversEveryManualModule()
    {
        var keys = ResourceService.Catalog().Select(x => x.Key).ToHashSet();
        string[] expected =
        [
            "quality_documents", "strategic_plans", "strategic_aims", "strategic_goals", "strategic_indicators", "internal_control_standards",
            "internal_control_sub_standards", "processes", "unit_activities", "risks", "risk_revisions", "stakeholders",
            "stakeholder_relation_tables", "survey_results", "improvement_plans", "document_requests", "service_standards",
            "evaluation_reports", "report_calls", "announcements", "units", "user_roles", "edit_restriction_windows", "roles",
        ];
        Assert.All(expected, key => Assert.Contains(key, keys));
    }

    [Fact]
    public async Task UnitUser_CanWriteOnlyOwnUnitRecords()
    {
        var scope = await UnitUserAsync();

        var created = await service.CreateAsync("risks", Body(Risk(Engineering)), scope, default);
        Assert.Equal(Engineering, created["unitId"]);
        Assert.Equal((short)4, created["impact"]);

        await Assert.ThrowsAsync<ForbiddenException>(() => service.CreateAsync("risks", Body(Risk(Quality)), scope, default));
        // Birime bağlı olmayan tanımları birim kullanıcısı değiştiremez.
        await Assert.ThrowsAsync<ForbiddenException>(() => service.CreateAsync("titles", Body(new { name = "Müdür" }), scope, default));
    }

    [Fact]
    public async Task Create_ValidatesRequiredFieldsAndChoices()
    {
        var scope = await AdminAsync();

        var missing = await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("risks", Body(new { unitId = Engineering, riskType = "process", impact = "3", probability = "3", status = "not_evaluated" }), scope, default));
        Assert.Contains("Risk tanımı", missing.Message);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync("risks", Body(Risk(Engineering, impact: 9)), scope, default));
    }

    [Fact]
    public async Task ApprovalFlow_UnitSubmits_QualityCoordinatorApprovesOrRejects()
    {
        var definition = await SeedActivityDefinitionAsync();
        var unitScope = await UnitUserAsync();
        var adminScope = await AdminAsync();

        var activity = await service.CreateAsync("unit_activities", Body(new
        {
            unitId = Engineering, definitionId = definition, year = 2026, description = "Sahte faaliyet: laboratuvar güvenlik eğitimi",
            resourceIds = new[] { await SeedResourceAsync() },
        }), unitScope, default);
        var id = (Guid)activity["id"]!;
        Assert.Equal("draft", activity["status"]);
        Assert.Single((List<Guid>)activity["resourceIds"]!);

        var pending = await service.SubmitAsync("unit_activities", id, null, unitScope, default);
        Assert.Equal("pending", pending["status"]);
        await Assert.ThrowsAsync<ForbiddenException>(() => service.ApproveAsync("unit_activities", id, null, unitScope, default));
        await Assert.ThrowsAsync<ConflictException>(() => service.UpdateAsync("unit_activities", id, Body(new
        {
            unitId = Engineering, definitionId = definition, year = 2026, description = "Değişiklik",
        }), unitScope, default));
        await Assert.ThrowsAsync<ArgumentException>(() => service.RejectAsync("unit_activities", id, " ", adminScope, default));

        var rejected = await service.RejectAsync("unit_activities", id, "Takvim eksik", adminScope, default);
        Assert.Equal("rejected", rejected["status"]);
        await service.SubmitAsync("unit_activities", id, null, unitScope, default);
        var approved = await service.ApproveAsync("unit_activities", id, "Uygun", adminScope, default);
        Assert.Equal("approved", approved["status"]);
        Assert.Equal(adminId, approved["approvedByUserId"]);

        var history = await service.HistoryAsync("unit_activities", id, default);
        Assert.Equal(["approve", "submit", "reject", "submit"], history.Select(h => h.Action));
        Assert.Contains(history, h => h.Note == "Takvim eksik");
    }

    [Fact]
    public async Task ProcessUpdate_WritesRevisionAndRespectsRestrictionWindow()
    {
        var adminScope = await AdminAsync();
        var process = await service.CreateAsync("processes", Body(new
        {
            level = "main", code = "S-01", name = "Sahte Eğitim-Öğretim Süreci", ownerUnitId = Engineering,
        }), adminScope, default);
        var id = (Guid)process["id"]!;

        var revised = await service.UpdateAsync("processes", id, Body(new
        {
            level = "main", code = "S-01", name = "Sahte Eğitim-Öğretim Süreci (revize)", ownerUnitId = Engineering,
        }), adminScope, default);
        Assert.Equal(1, revised["revisionNo"]);
        Assert.Contains(await service.HistoryAsync("processes", id, default), h => h.Kind == "revision");

        // Geçmişte kalmış bir kısıtlama zamanı varsa birim kullanıcısı süreç ekleyemez.
        db.Add(new EditRestrictionWindow { Id = Guid.NewGuid(), Scope = "process", StartsOn = new DateOnly(2020, 1, 1), EndsOn = new DateOnly(2020, 1, 31) });
        await db.SaveChangesAsync();
        var unitScope = await UnitUserAsync();
        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync("processes", Body(new
        {
            level = "sub", code = "S-01.1", name = "Sahte alt süreç", ownerUnitId = Engineering,
        }), unitScope, default));
    }

    [Fact]
    public async Task ChildRecord_TakesUnitFromParent()
    {
        var risk = await service.CreateAsync("risks", Body(Risk(Engineering)), await UnitUserAsync(), default);
        var riskId = (Guid)risk["id"]!;

        var action = await service.CreateAsync("risk_actions", Body(new { riskId, description = "Sahte önlem: yedek cihaz", status = "planned" }),
            await UnitUserAsync(), default);
        Assert.Equal(riskId, action["riskId"]);

        var otherRisk = await service.CreateAsync("risks", Body(Risk(Quality)), await AdminAsync(), default);
        var unitScope = await UnitUserAsync();
        await Assert.ThrowsAsync<ForbiddenException>(() => service.CreateAsync("risk_actions",
            Body(new { riskId = (Guid)otherRisk["id"]!, description = "Başka birimin riski", status = "planned" }), unitScope, default));
    }

    [Fact]
    public async Task Files_AreStoredOutsideDatabaseAndValidated()
    {
        var scope = await UnitUserAsync();
        var risk = await service.CreateAsync("risks", Body(Risk(Engineering)), scope, default);
        var id = (Guid)risk["id"]!;

        await using var pdf = new MemoryStream("%PDF sahte"u8.ToArray());
        var file = await service.UploadAsync("risks", id, "kanit.pdf", "application/pdf", pdf.Length, pdf, scope, default);
        Assert.Equal("kanit.pdf", file.FileName);

        await using var download = (await service.DownloadAsync(file.Id, default)).Content;
        Assert.Equal("%PDF sahte", await new StreamReader(download).ReadToEndAsync());

        await using var script = new MemoryStream([1, 2, 3]);
        await Assert.ThrowsAsync<ArgumentException>(() => service.UploadAsync("risks", id, "zararli.exe", null, 3, script, scope, default));
    }

    [Fact]
    public async Task Dashboard_CountsPendingApprovalsAndRisks()
    {
        var definition = await SeedActivityDefinitionAsync();
        var scope = await UnitUserAsync();
        var activity = await service.CreateAsync("unit_activities", Body(new
        {
            unitId = Engineering, definitionId = definition, year = 2026, description = "Sahte faaliyet",
        }), scope, default);
        await service.SubmitAsync("unit_activities", (Guid)activity["id"]!, null, scope, default);
        await service.CreateAsync("risks", Body(Risk(Engineering)), scope, default);

        var dashboard = await new QualityInsights(db, TimeProvider.System).DashboardAsync(2026, null, adminId, default);

        Assert.Equal(1, dashboard.PendingApprovals);
        Assert.Equal(1, dashboard.RisksUnderWatch);
        Assert.Single(dashboard.Tasks);
        Assert.NotEmpty(dashboard.Recent);
    }

    [Fact]
    public async Task Users_PasswordIsHashedAndNeverReturned()
    {
        var created = await service.CreateAsync("users", Body(new
        {
            username = "Yeni.Personel", email = "Yeni.Personel@ornek.edu.tr", fullName = "Sahte Personel", isActive = true, password = "gecici-parola",
        }), await service.ScopeAsync(adminId, new HashSet<string> { Permissions.UsersManage }, default), default);

        Assert.Equal("yeni.personel", created["username"]);
        Assert.False(created.ContainsKey("passwordHash"));
        var stored = await db.Users.SingleAsync(u => u.Username == "yeni.personel");
        Assert.NotEqual("gecici-parola", stored.PasswordHash);
    }

    private async Task<Guid> SeedActivityDefinitionAsync()
    {
        var definition = new ActivityPlanDefinition { Id = Guid.NewGuid(), Name = "Sahte eğitim faaliyetleri" };
        db.Add(definition);
        await db.SaveChangesAsync();
        return definition.Id;
    }

    private async Task<Guid> SeedResourceAsync()
    {
        var resource = new ActivityResource { Id = Guid.NewGuid(), ShortName = "FS", Name = "Finansman" };
        db.Add(resource);
        await db.SaveChangesAsync();
        return resource.Id;
    }
}

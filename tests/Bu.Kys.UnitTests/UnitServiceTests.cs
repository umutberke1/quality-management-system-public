using Bu.Kys.Application.Common;
using Bu.Kys.Application.Units;
using Bu.Kys.Domain.Units;

namespace Bu.Kys.UnitTests;

public sealed class UnitServiceTests
{
    [Fact]
    public async Task CreateAsync_NormalizesCodeAndPersistsUnit()
    {
        var repository = new FakeUnitRepository();
        var service = new UnitService(repository);

        var result = await service.CreateAsync(new(" mmf ", "Mühendislik Fakültesi", null), default);

        Assert.Equal("MMF", result.Code);
        Assert.Single(repository.Units);
        Assert.True(result.IsActive);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateCode()
    {
        var repository = new FakeUnitRepository(OrganizationalUnit.Create("KLT", "Kalite Koordinatörlüğü"));
        var service = new UnitService(repository);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.CreateAsync(new("klt", "Başka Birim", null), default));
    }

    [Fact]
    public async Task DeactivateAsync_MarksExistingUnitInactive()
    {
        var unit = OrganizationalUnit.Create("OGR", "Öğrenci İşleri");
        var repository = new FakeUnitRepository(unit);
        var service = new UnitService(repository);

        await service.DeactivateAsync(unit.Id, default);

        Assert.False(unit.IsActive);
    }

    private sealed class FakeUnitRepository(params OrganizationalUnit[] seed) : IUnitRepository
    {
        public List<OrganizationalUnit> Units { get; } = [.. seed];
        public Task<IReadOnlyList<OrganizationalUnit>> ListAsync(bool includeInactive, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<OrganizationalUnit>>(Units.Where(x => includeInactive || x.IsActive).ToArray());
        public Task<OrganizationalUnit?> GetAsync(Guid id, CancellationToken cancellationToken) =>
            Task.FromResult(Units.SingleOrDefault(x => x.Id == id));
        public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken) =>
            Task.FromResult(Units.Any(x => x.Code == code));
        public Task AddAsync(OrganizationalUnit unit, CancellationToken cancellationToken)
        {
            Units.Add(unit);
            return Task.CompletedTask;
        }
        public Task SaveChangesAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}

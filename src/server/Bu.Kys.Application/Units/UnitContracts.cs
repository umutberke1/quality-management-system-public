namespace Bu.Kys.Application.Units;

public sealed record UnitResponse(
    Guid Id,
    string Code,
    string Name,
    Guid? ParentId,
    bool IsActive,
    DateTimeOffset CreatedAtUtc);

public sealed record CreateUnitRequest(string Code, string Name, Guid? ParentId);

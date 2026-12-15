namespace Bu.Kys.Domain.Units;

public sealed class OrganizationalUnit
{
    private OrganizationalUnit() { }

    private OrganizationalUnit(Guid id, string code, string name, Guid? parentId)
    {
        Id = id;
        Code = code;
        Name = name;
        ParentId = parentId;
        IsActive = true;
        CreatedAtUtc = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public Guid? ParentId { get; private set; }
    /// <summary>Birim türü: <c>academic</c> veya <c>administrative</c> (kılavuz: Akademik/İdari). Boş olabilir.</summary>
    public string? Category { get; private set; }
    public bool IsActive { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset? UpdatedAtUtc { get; private set; }

    public static OrganizationalUnit Create(string code, string name, Guid? parentId = null)
    {
        var normalizedCode = code.Trim().ToUpperInvariant();
        var normalizedName = name.Trim();

        if (normalizedCode.Length is < 2 or > 20)
            throw new ArgumentException("Birim kodu 2-20 karakter olmalıdır.", nameof(code));

        if (normalizedName.Length is < 3 or > 160)
            throw new ArgumentException("Birim adı 3-160 karakter olmalıdır.", nameof(name));

        return new OrganizationalUnit(Guid.NewGuid(), normalizedCode, normalizedName, parentId);
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}

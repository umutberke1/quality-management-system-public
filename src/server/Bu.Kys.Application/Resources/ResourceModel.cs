namespace Bu.Kys.Application.Resources;

/// <summary>Arayüzün form ve tabloyu nasıl çizeceğini belirleyen alan türü.</summary>
public enum FieldKind
{
    Text,
    LongText,
    Number,
    Integer,
    Year,
    Month,
    Date,
    Boolean,
    Choice,
    Lookup,
    MultiLookup,
}

public sealed record FieldOption(string Value, string Label);

/// <summary>Çoka çok ilişki: <paramref name="JoinType"/> tablosunda sahibi <paramref name="OwnerProperty"/>, hedefi <paramref name="TargetProperty"/> tutar.</summary>
public sealed record MultiLink(Type JoinType, string OwnerProperty, string TargetProperty);

/// <param name="Name">Varlıktaki C# özellik adı (PascalCase). API'de camelCase kullanılır.</param>
public sealed record ResourceField(
    string Name,
    string Label,
    FieldKind Kind,
    bool Required = false,
    string? Lookup = null,
    IReadOnlyList<FieldOption>? Options = null,
    bool InList = true,
    bool ReadOnly = false,
    MultiLink? Link = null);

/// <summary>Onay akışının durum değerleri. Reddedilen kayıt <paramref name="RejectedTo"/> durumuna döner.</summary>
public sealed record ApprovalFlow(string Draft, string Pending, string Approved, string RejectedTo);

/// <summary>Detay penceresinde gösterilen alt kayıtlar (ör. riskin faaliyetleri).</summary>
public sealed record ChildLink(string Resource, string ForeignKey, string Title);

/// <summary>Kaydın birimi üst kayıttan geliyorsa: <paramref name="ForeignKey"/> ile <paramref name="ParentResource"/> kaydına gidilir.</summary>
public sealed record ParentUnit(string ForeignKey, string ParentResource);

/// <summary>Bir ekranın (kılavuzdaki sekmenin) dayandığı tablo ve kuralları.</summary>
public sealed record ResourceDefinition(string Key, string Title, Type EntityType, string Permission, IReadOnlyList<ResourceField> Fields)
{
    /// <summary>Seçim listelerinde ve son hareketlerde görünen ad için kullanılan alanlar.</summary>
    public IReadOnlyList<string> LabelFields { get; init; } = ["Name"];
    public string? UnitField { get; init; }
    public ParentUnit? UnitFromParent { get; init; }
    public string? YearField { get; init; }
    public string? StatusField { get; init; }
    public ApprovalFlow? Approval { get; init; }
    public bool Files { get; init; }
    public IReadOnlyList<ChildLink> Children { get; init; } = [];
    /// <summary>Doluysa ekleme/düzenleme yalnız bu kapsamdaki kısıtlama zamanlarında yapılabilir.</summary>
    public string? RestrictionScope { get; init; }
    /// <summary>Düzenlemede önceki hal revizyon geçmişine yazılır ve <c>RevisionNo</c> artar.</summary>
    public bool TracksRevisions { get; init; }
    /// <summary>Yalnız okunur kaynak (ör. giriş kayıtları).</summary>
    public bool ReadOnly { get; init; }
    public string DefaultSort { get; init; } = "Code";
}

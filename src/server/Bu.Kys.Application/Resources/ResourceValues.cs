using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace Bu.Kys.Application.Resources;

/// <summary>İstekten gelen JSON değerlerini varlığın CLR türlerine çevirir ve doğrular.</summary>
public static class ResourceValues
{
    public static PropertyInfo Property(Type entityType, string name) =>
        entityType.GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"{entityType.Name}.{name} özelliği yok.");

    public static int? MaxLength(Type entityType, string name) =>
        entityType.GetProperty(name)?.GetCustomAttribute<MaxLengthAttribute>()?.Length;

    /// <summary>
    /// Gönderilen yazılabilir alanları okur, türüne çevirir ve doğrular. Eklemede zorunlu alanlar eksik olamaz.
    /// Çoka çok alanlar <see cref="List{Guid}"/> olarak döner.
    /// </summary>
    public static Dictionary<string, object?> Read(ResourceDefinition definition, IReadOnlyDictionary<string, JsonElement> body, bool isCreate)
    {
        var values = new Dictionary<string, object?>();
        foreach (var field in definition.Fields.Where(f => !f.ReadOnly))
        {
            // Gönderilmeyen alan değişmez; eklemede zorunlu alan gönderilmek zorundadır.
            if (!body.TryGetValue(JsonNames.Camel(field.Name), out var element))
            {
                if (isCreate && field.Required) throw new ArgumentException($"'{field.Label}' alanı zorunludur.");
                continue;
            }

            object? value = Convert(definition, field, element);

            if (field.Kind == FieldKind.MultiLookup)
            {
                values[field.Name] = value ?? new List<Guid>();
                continue;
            }

            if (value is string text) value = text.Trim().Length == 0 ? null : text.Trim();

            if (field.Required && value is null)
                throw new ArgumentException($"'{field.Label}' alanı zorunludur.");

            var property = Property(definition.EntityType, field.Name);
            if (value is null && property.PropertyType.IsValueType && Nullable.GetUnderlyingType(property.PropertyType) is null)
            {
                // Zorunlu olmayan sayı/bool alanı boş bırakıldı: varsayılan değer (false, 0) kullanılır.
                value = Activator.CreateInstance(property.PropertyType);
            }

            values[field.Name] = value;
        }

        return values;
    }

    private static object? Convert(ResourceDefinition definition, ResourceField field, JsonElement element)
    {
        if (element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined) return null;

        try
        {
            if (field.Kind == FieldKind.MultiLookup)
            {
                if (element.ValueKind != JsonValueKind.Array) throw new FormatException();
                return element.EnumerateArray().Select(x => Guid.Parse(x.GetString()!)).Distinct().ToList();
            }

            var property = Property(definition.EntityType, field.Name);
            var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
            var raw = element.ValueKind == JsonValueKind.String ? element.GetString()! : element.GetRawText();
            if (type != typeof(string) && string.IsNullOrWhiteSpace(raw)) return null;

            object result = type switch
            {
                _ when type == typeof(string) => raw,
                _ when type == typeof(Guid) => Guid.Parse(raw),
                _ when type == typeof(int) => int.Parse(raw, CultureInfo.InvariantCulture),
                _ when type == typeof(short) => short.Parse(raw, CultureInfo.InvariantCulture),
                _ when type == typeof(long) => long.Parse(raw, CultureInfo.InvariantCulture),
                _ when type == typeof(decimal) => decimal.Parse(raw.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture),
                _ when type == typeof(bool) => bool.Parse(raw),
                _ when type == typeof(DateOnly) => DateOnly.Parse(raw[..Math.Min(10, raw.Length)], CultureInfo.InvariantCulture),
                _ when type == typeof(DateTimeOffset) => DateTimeOffset.Parse(raw, CultureInfo.InvariantCulture),
                _ => throw new FormatException(),
            };

            Validate(definition, field, result);
            return result;
        }
        catch (Exception exception) when (exception is FormatException or OverflowException or InvalidOperationException)
        {
            throw new ArgumentException($"'{field.Label}' alanının değeri geçersiz.");
        }
    }

    private static void Validate(ResourceDefinition definition, ResourceField field, object value)
    {
        if (value is string text && MaxLength(definition.EntityType, field.Name) is { } max && text.Trim().Length > max)
            throw new ArgumentException($"'{field.Label}' en fazla {max} karakter olabilir.");

        if (field.Options is { } options && !options.Any(o => o.Value == System.Convert.ToString(value, CultureInfo.InvariantCulture)))
            throw new ArgumentException($"'{field.Label}' için geçersiz seçim.");

        switch (field.Kind)
        {
            case FieldKind.Month when value is int month && month is < 1 or > 12:
                throw new ArgumentException($"'{field.Label}' 1 ile 12 arasında olmalıdır.");
            case FieldKind.Year when value is int year && year is < 2000 or > 2100:
                throw new ArgumentException($"'{field.Label}' geçerli bir yıl olmalıdır.");
        }
    }

    /// <summary>Kayıt için okunabilir kısa ad (son hareketler ve seçim listeleri).</summary>
    public static string Label(ResourceDefinition definition, IDictionary<string, object?> record)
    {
        var parts = definition.LabelFields
            .Select(name => record.TryGetValue(JsonNames.Camel(name), out var v) ? v : null)
            .Where(v => v is not null and not Guid)
            .Select(v => v is DateOnly d ? d.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : System.Convert.ToString(v, CultureInfo.InvariantCulture))
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToList();
        var label = parts.Count > 0 ? string.Join(" - ", parts) : definition.Title;
        return label.Length > 120 ? label[..117] + "..." : label;
    }
}

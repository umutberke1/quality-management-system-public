# Veri Tanımlama Standardı

## PostgreSQL düzeni

- Her iş alanı ayrı şema kullanır: `identity`, `quality`, `audit`.
- Tablo ve sütun adları küçük harf `snake_case` biçimindedir.
- Birincil anahtarlar `uuid`, zaman alanları `timestamptz` türündedir.
- Zorunlu alanlar `NOT NULL`, iş kimlikleri benzersiz kısıt ile korunur.
- Silme yerine iş kayıtlarında pasife alma tercih edilir.
- Yabancı anahtar silme davranışı açıkça tanımlanır; hiyerarşik birimlerde `RESTRICT` kullanılır.

## İlk veri yapısı

`quality.units` tablosu `id`, `code`, `name`, `parent_id`, `is_active`, `created_at_utc` ve `updated_at_utc` alanlarından oluşur. `code` benzersizdir; `parent_id` aynı tabloya bağlanır.

## API veri sözleşmesi

- JSON alanları `camelCase` biçimindedir.
- Tanımsız isteğe bağlı değerler `null` olur.
- Tarihler ISO 8601 UTC biçiminde aktarılır.
- Hata yanıtları `application/problem+json` kullanır.

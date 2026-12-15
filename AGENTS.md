# AI Ajanları İçin Ortak Kurallar

Bu depoda iki geliştirici farklı AI araçlarıyla çalışır: biri **Claude Code**, diğeri **Codex**.
Bu dosya iki aracın da uyduğu tek kural kaynağıdır. Codex bu dosyayı doğrudan okur; Claude Code
`CLAUDE.md` üzerinden içe aktarır. Yeni bir kural eklenecekse araca özel dosyaya değil **buraya** yazın.

İnsanlar için ayrıntılı akış [CONTRIBUTING.md](CONTRIBUTING.md) dosyasındadır; bu dosya onunla çelişmez.

## Git akışı

- `main` dalına doğrudan commit veya push yapma. Her iş için `feature/…`, `fix/…`, `design/…` veya `docs/…` dalı aç ve `main` hedefli pull request ile birleştir.
- İşe başlamadan önce `git fetch` ve `git pull` yap; başkasının açık dalında aynı dosyalar üzerinde çalışılıyorsa önce kullanıcıya sor.
- Diğer geliştiricinin dalına push etme ve `push --force` kullanma. Rebase veya amend yalnızca henüz push edilmemiş kendi commit'lerinde yapılabilir.
- Commit mesajları: `feat: …`, `fix: …`, `design: …`, `docs: …`, `chore: …` önekiyle, emir kipinde ve tek amaçlı.
- Birleştirme çakışmasında diğer geliştiricinin değişikliğini silme; iki tarafı da koruyan çözüm üret veya kullanıcıya sor.

## Çakışmaları önleme

- İstenen iş dışında toplu değişiklik yapma: tüm dosyayı yeniden biçimlendirme, satır sonu çevirme, toplu yeniden adlandırma, bağımlılık güncelleme gibi işler ayrı bir PR'da ve kullanıcı onayıyla yapılır.
- Değişiklikleri küçük ve konuya odaklı tut; aynı PR'a ilgisiz düzeltmeler ekleme.
- Diğer aracın yapılandırma dosyalarını silme veya yeniden düzenleme (aşağıdaki tabloya bakın).

## Dosya biçimi

- `.editorconfig` ve `.gitattributes` geçerlidir: UTF-8, **LF** satır sonu, 2 boşluk girinti, dosya sonunda yeni satır.
- Windows betikleri (`*.cmd`, `*.bat`, `*.ps1`) CRLF kalır.
- Arayüz metinleri Türkçedir; Türkçe karakterleri doğru kullan (ı, ğ, ş, ç, ö, ü, İ).

## Proje yapısı

| Yol | İçerik |
| --- | --- |
| `index.html`, `app.js`, `styles.css` | Kök statik frontend taslağı |
| `src/client/` | React + Vite istemcisi |
| `src/server/`, `tests/` | .NET API ve birim testleri |
| `PRODUCT.md`, `DESIGN.md` | Ürün ve tasarım kararlarının tek kaynağı; tasarım değişikliklerinde bunlara uy |
| `QualityDocuments/`, `docs/` | SPICE kalite belgeleri; ikili Office dosyalarını AI ile düzenleme |

## Merkezi veritabanı kuralları

Okulun merkezi PostgreSQL 17 veritabanını DBA ekibi (Ekip 18) yönetir; sunucu diğer ekiplerle paylaşılır. Aşağıdakiler DBA kararlarının özetidir ("Proje tercihi" diye işaretlenenler bizim kuralımızdır). Asıl kaynak DBA ekibinin ekip içinde paylaşılan rehberidir (depoda yoktur); bu özet onunla çelişirse rehber geçerlidir. Esnetmek gerekiyorsa çözüm üretme, kullanıcıya "DBA'ya sorulmalı" de.

- Veritabanı ve okul sunucusu erişim bilgileri ekip içinde özel olarak paylaşılır; depoya yazılmaz.
- Merkezi veritabanında DDL yetkimiz yoktur. `Persistence:ApplyMigrations` yalnız yerelde açılır; sunucuda `Database.Migrate()` / `EnsureCreated()` çalışmamalıdır.
- Model değişince: yeni migration → `dotnet ef migrations script --idempotent` ile `ops/postgres/schema.sql` (araç başa BOM ekler, psql bunda hata verir; dosya BOM'suz UTF-8 olmalı) → boş PostgreSQL 17'de dene (proje tercihi: iki kez) → DBA'ya gönderilir. DBA "tamam" demeden o tabloyu kullanan sürüm yayına alınmaz.
- Betikte şunlar bulunamaz: `GRANT`, `REVOKE`, rol/kullanıcı komutları, `CREATE EXTENSION`, `SET ROLE`, `SET search_path`, `ALTER DEFAULT PRIVILEGES`, `COPY`, `public.` atfı, başka şema adı, `DROP SCHEMA`, `DROP DATABASE`, `DROP TABLE`, `DROP COLUMN`, `TRUNCATE`.
- Proje için tek şema ve tek kullanıcı vardır. Şema adı yalnız `KysDbContext.SchemaName` sabitindedir (ham SQL dahil); tablo ve kolon adları snake_case olur.
- `create_date`, `create_by`, `update_date`, `update_by` kolonlarını modele ekleme; DBA ekler, sunucu doldurur.
- Geri alınabilir silme için `is_active` kullan.
- Proje tercihi: parola ve token yalnız hash olarak saklanır.
- Ortak `public` tabloları (uygulama sorguları için; migration betiğinde `public.` atfı yine yasaktır):
  - `roles`, `permissions`, `role_permissions`: yalnız okunur.
  - `users`, `user_roles`, `sessions`, `password_reset_tokens`: yalnız projemizin oluşturduğu satırlar görülür ve değiştirilir.
  - `audit_logs`: kendi işlemlerimizin kayıtları okunur, doğrudan yazılmaz.
  - Bu tabloları kullanmak zorunlu değildir. Kimlik doğrulama eklenirken bunların mı, kendi şemamızdaki tabloların mı kullanılacağını kullanıcıya sor.
- Dosya ve görsel veritabanında saklanmaz, yalnız yol/URL tutulur. Hızlı büyüyen tablolar için saklama süresi belirle.
- Sık yoklama (polling) yapma, `Maximum Pool Size` değerini büyütme; yük testi DBA'ya haber vermeden yapılmaz.
- Merkezi veritabanına yalnız sahte test verisi yazılır (KVKK).
- Bağlantı şifresi hiçbir dosyaya veya commit'e yazılmaz; yerelde `dotnet user-secrets`, sunucuda git dışı `.env` kullanılır (bkz. `README.md`).

## AI araç yapılandırması

| Yol | Sahibi | Not |
| --- | --- | --- |
| `CLAUDE.md`, `.claude/` | Claude Code | `.claude/skills/impeccable`, `.claude/launch.json` |
| `AGENTS.md` | Ortak | Bu dosya |
| `.agents/skills/` | Codex | `.agents/skills/impeccable` |

- **Impeccable** tasarım yeteneği iki araçta da kuruludur ve **aynı sürümde** olmalıdır (şu an 4.8.1). Güncellerken `pbakaus/impeccable` deposundan `.claude/skills/impeccable` ve `.agents/skills/impeccable` klasörlerini birlikte güncelle. CI, iki sürüm farklıysa hata verir.
- Impeccable'ın yerel çıktıları (`.impeccable/…`) ve indirdiği ikili dosyalar git'e eklenmez.

## Commit öncesi kontroller

- `node --check app.js`
- İstemci değiştiyse `src/client` içinde `npm test` ve `npm run build`
- Sunucu değiştiyse `dotnet test Bu.Kys.slnx`
- Arayüz değişikliklerini masaüstü ve mobil genişlikte tarayıcıda kontrol et; konsolda hata olmamalı.
- Gizli anahtar, parola veya kişisel veri commit'leme (`.env` dosyaları git dışıdır).

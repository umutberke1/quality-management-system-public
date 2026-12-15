# Antalya Belek Üniversitesi Kalite Yönetim Sistemi

BU KYS, üniversitenin kalite belgelerini, süreçlerini, faaliyetlerini, risklerini ve performans kayıtlarını tek web uygulamasında yönetmek için geliştirilmektedir. Depo şu anda ENG.6 Yazılım Yapılandırması aşamasındadır.

## Mevcut geliştirme artımı

BKYS 1.5 kullanım kılavuzundaki 13 modül veritabanına bağlı olarak çalışır:

- React ve TypeScript ile responsive yönetim arayüzü
- ASP.NET Core REST API ve Swagger
- Controller, Service ve Repository ayrımı
- Veritabanı yokken bellek içi repository, hazır olduğunda EF Core ile PostgreSQL; projeye ayrılmış tek şema (`belek_quality_assurance`, `KysDbContext.SchemaName`)
- Kılavuzdaki her ekran için ortak kayıt API'si (`/api/v1/resources/{ekran}`): listeleme, süzme, ekleme, düzenleme, pasife alma
- Onaya gönderme / onay / ret akışı, revizyon geçmişi, birim bazlı yazma yetkisi ve süreç kısıtlama zamanları
- Dosya ve kanıt yükleme (en fazla 20 MB; dosyalar `Storage:Root` klasöründe, veritabanında yalnız yolu)
- Genel Bakış özeti (`/api/v1/dashboard`) ve performans raporları (`/api/v1/reports/{rapor}`), Excel uyumlu CSV dışa aktarma
- xUnit servis testleri
- Docker Compose geliştirme ortamı

Kök dizindeki `index.html`, `styles.css` ve `app.js` dosyaları önceki statik prototiptir. Ürün kodu `src/client` ve `src/server` altında geliştirilir.

Herkese açık kopya: <https://github.com/umutberke1/quality-management-system-public>. Bu kopya geçmişsizdir ve sunucu erişim bilgileri ile DBA belgeleri çıkarılmıştır; geliştirme özel depoda sürer.

## Yerel çalıştırma

### Gereksinimler

- .NET SDK 10
- Node.js 24 ve npm
- PostgreSQL 17 veya Docker Desktop

### Docker ile

```powershell
Copy-Item .env.example .env
docker compose up --build
```

- Web: `http://localhost:5173`
- API: `http://localhost:8080`
- Swagger: `http://localhost:8080/swagger`
- Sağlık kontrolü: `http://localhost:8080/health/live`

### Docker olmadan

API varsayılan olarak `InMemory` repository ile çalışır; PostgreSQL kurulumu gerekmez:

```powershell
$env:DOTNET_CLI_HOME = Join-Path (Get-Location) '.dotnet-cli'
dotnet restore Bu.Kys.slnx
dotnet run --project src/server/Bu.Kys.Api
```

Ayrı bir terminalde:

```powershell
Set-Location src/client
npm install
npm run dev
```

### Giriş hesabı

Uygulamaya giriş API üzerinden yapılır; parolalar PBKDF2 ile hash'lenir, oturum belirteci veritabanında yalnız SHA-256 özeti olarak tutulur. Yerelde, veritabanında hiç kullanıcı yokken ilk yönetici `kalite.admin` (`kalite.admin@belek.edu.tr`, rol: Sistem Yöneticisi) otomatik oluşturulur. Parolası depoda yoktur:

- Docker ile: `.env` dosyasındaki `SEED_ADMIN_PASSWORD` değeri (en az 8 karakter). Hesap zaten oluşmuşsa değeri değiştirmek parolayı değiştirmez; yerel veritabanını sıfırlamak için `docker compose down -v`.
- Docker olmadan: `dotnet user-secrets set "Seed:AdminPassword" "<parola>" --project src/server/Bu.Kys.Api`

Merkezi okul veritabanında bu hesap varsayılan olarak oluşturulmaz. Sunucuda deneme için `.env` içinde `SEED_ALLOW_ON_SERVER=true` ve `SEED_ADMIN_PASSWORD=<parola>` verilirse, yalnız kullanıcı tablosu boşsa aynı test yöneticisi oluşturulur; hesap oluşunca bu iki satır `.env` dosyasından silinir.

Bu modda API yeniden başlatıldığında bütün kayıtlar sıfırlanır. Docker'daki API 8080 portunu kullanıyorsa yerel API'yi 8090'da çalıştırıp istemciyi `npm run dev -- --mode local-api` ile başlatın (Claude Code için `.claude/launch.json` içindeki `api` ve `client-api`).

### Test veritabanı ve sahte veri

Modülleri denemek için Docker'daki PostgreSQL'de ayrı bir `bu_kys_test` veritabanı kullanılır. Kayıtlar API yeniden başlatılınca kaybolmaz.

1. `docker compose up -d database` ile veritabanını başlatın (`.env` dosyası gerekir).
2. API'yi test veritabanıyla 8090'da başlatın. Veritabanı yoksa oluşturulur; bağlantı parolası `.env` dosyasından okunur:

   ```powershell
   powershell -ExecutionPolicy Bypass -File ops/test-data/start-test-api.ps1
   ```

3. Başka bir terminalde sahte veriyi yükleyin. Parola, ilk yönetici için tanımladığınız `Seed:AdminPassword` değeridir:

   ```powershell
   $env:KYS_TEST_PASSWORD = '<yerel yönetici parolası>'
   node ops/test-data/seed-test-data.mjs
   ```

4. İstemciyi `npm run dev -- --mode local-api` ile başlatın (Claude Code için `.claude/launch.json` içindeki `api-testdb` ve `client-api`).

Betik 47 ekrana yaklaşık 220 kayıt ekler: birimler, stratejik plan ve göstergeler, süreçler, faaliyetler, riskler, belgeler, anketler, duyurular. Kayıtlar onay akışının farklı adımlarında bırakılır (taslak, onay bekliyor, onaylandı, reddedildi). Bu sayede onay ekranları, risk matrisi ve raporlar dolu görünür. Veri zaten yüklüyse betik bir şey eklemez; `--force` ile ikinci bir takım eklenir. Sıfırdan başlamak için API'yi durdurup veritabanını silin (betik bir sonraki başlatmada yeniden oluşturur):

```powershell
docker compose exec database psql -U bu_kys -d postgres -c "drop database bu_kys_test"
```

Bütün kayıtlar uydurmadır. Betik yerel olmayan bir adrese yalnız `--allow-remote` ile yükler; merkezi veritabanına yükleme yapılacaksa önce ekiple konuşun.

### PostgreSQL'e geçiş

PostgreSQL hazır olduğunda `Persistence__Provider=Postgres` ayarını kullanın. Yerelde tabloları EF Core migration'ları kurar (`Persistence__ApplyMigrations=true`); Docker Compose bu iki ayarı otomatik yapar. Merkezi okul veritabanında migration çalıştırılmaz: `dotnet ef migrations script --idempotent` çıktısı (`ops/postgres/schema.sql`) DBA ekibine gönderilir. İstemci ve API sözleşmeleri değişmeden kalır.

Merkezi veritabanının bağlantı dizesi (şifre dahil) depoya, `appsettings*.json` veya `docker-compose*.yml` dosyalarına yazılmaz. Yerelde `dotnet user-secrets`, sunucuda git dışı `.env` dosyası kullanılır:

```powershell
dotnet user-secrets set "ConnectionStrings:KysDatabase" "Host=<db-sunucusu>;Port=5432;Database=<veritabani>;Username=<kullanici>;Password=<sifre>;SSL Mode=Require;Search Path=<sema>" --project src/server/Bu.Kys.Api
```

Sağlık kontrolleri: `/health/live` yalnız sürecin ayakta olduğunu söyler ve veritabanına gitmez. `/health/ready` PostgreSQL kullanılırken veritabanı bağlantısını dener; paylaşılan sunucuyu yormamak için sonuç 60 saniye önbellekte tutulur.

### Okul sunucusuna dağıtım

Sunucuda (Ekip 03 container'ı) veritabanı servisi çalışmaz; API merkezi PostgreSQL'e bağlanır. Servisler Docker `--network host` (compose’ta `network_mode: host`) ile ayağa kalkar: web `3000`, API `4000` portunu dinler. Dışarıdaki ters vekil (`3003` → `3000`, `4003` → `4000`) `https://bukalite.yaztasarim.com.tr/` isteklerini web’e, `/api/` isteklerini API’ye iletir ve TLS’i sonlandırır.

```bash
git clone https://github.com/umutberke1/quality-management-system.git && cd quality-management-system
cp .env.server.example .env   # KYS_DATABASE_CONNECTION satırını DBA'dan gelen bilgilerle doldurun
docker compose -f docker-compose.server.yml up -d --build
ss -ltn | grep -E ':(3000|4000)\b'        # iki port da dinlemeli
curl http://127.0.0.1:4000/health/ready
curl https://bukalite.yaztasarim.com.tr/health/ready
```

Repo özelse sunucuda klonlamak için GitHub erişimi (deploy key veya token) gerekir; bunlar depoya yazılmaz. HTTP→HTTPS yönlendirmesini ve TLS'i dışarıdaki vekil yapar, bu yüzden API'de `Https__Redirect=false` kalır (açılırsa yönlendirme döngüsü olur). API `X-Forwarded-For/Proto/Host` başlıklarını işler; vekil aynı makinede değilse IP'si `.env` içindeki `FORWARDED_PROXY_IPS` ile verilir. Tablolar DBA tarafından kurulduğundan `Persistence__ApplyMigrations` sunucuda kapalı kalır.

### Herkese açık kopyayı güncelleme

Herkese açık depoya bu depo hiçbir zaman doğrudan push edilmez; geçmişinde sunucu bilgileri vardır. Güncelleme yalnız şu betikle yapılır (Git Bash):

```bash
ops/public/publish-public.sh                 # origin/main'i ../quality-management-system-public klasörüne aktarır
REF=HEAD ops/public/publish-public.sh        # henüz birleşmemiş bir sürümü aktarmak için
```

Betik sunucu belgelerini siler, bağlantı bilgilerini yer tutucuyla değiştirir, Office belgeleri dahil tüm dosyaları `ops/public/forbidden-patterns.txt` desenlerine ve genel şifre/IP kalıplarına göre tarar; bir eşleşme bulursa commit oluşturmadan durur. Push etmez: `git -C ../quality-management-system-public show --stat` ile inceleyip kendiniz push edin. Herkese açık depodaki `public-guard` iş akışı aynı taramayı her push ve PR'da yeniden çalıştırır; desenler orada `FORBIDDEN_PATTERNS` sırrında durur. Yeni bir gizli değer (sunucu, kullanıcı adı, port) projeye girerse önce `forbidden-patterns.txt` dosyasına ve bu sırra ekleyin. `ops/public/` klasörü herkese açık kopyaya aktarılmaz.

## Doğrulama

```powershell
$env:DOTNET_CLI_HOME = Join-Path (Get-Location) '.dotnet-cli'
dotnet test Bu.Kys.slnx
npm --prefix src/client test
npm --prefix src/client run build
```

ENG.6 yöntemleri ve izlenebilirlik kayıtları `docs/eng6` klasöründedir.

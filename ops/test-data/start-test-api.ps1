# Yerel test veritabanıyla (Docker PostgreSQL, bu_kys_test) API'yi 8090'da başlatır.
# Veritabanı kullanıcı adı ve parolası çalışma anında .env dosyasından okunur; hiçbir dosyaya yazılmaz.
$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..\..')
$envFile = Join-Path $root '.env'
if (-not (Test-Path $envFile)) { throw ".env bulunamadı: $envFile" }

$settings = @{}
foreach ($line in Get-Content $envFile) {
  if ($line -match '^\s*([A-Z_]+)\s*=\s*(.*)\s*$') { $settings[$Matches[1]] = $Matches[2].Trim('"') }
}
$user = if ($settings['POSTGRES_USER']) { $settings['POSTGRES_USER'] } else { 'bu_kys' }
$database = if ($env:KYS_TEST_DATABASE) { $env:KYS_TEST_DATABASE } else { 'bu_kys_test' }

# Test veritabanı yoksa oluşturulur.
$exists = docker compose -f (Join-Path $root 'docker-compose.yml') exec -T database psql -U $user -d postgres -tAc "select 1 from pg_database where datname = '$database'"
if ($exists -ne '1') {
  docker compose -f (Join-Path $root 'docker-compose.yml') exec -T database psql -U $user -d postgres -c "create database $database" | Out-Null
}

$env:Persistence__Provider = 'Postgres'
$env:Persistence__ApplyMigrations = 'true'
$env:ConnectionStrings__KysDatabase = "Host=localhost;Port=5432;Database=$database;Username=$user;Password=$($settings['POSTGRES_PASSWORD'])"
dotnet run --project (Join-Path $root 'src\server\Bu.Kys.Api') --launch-profile http --urls http://localhost:8090

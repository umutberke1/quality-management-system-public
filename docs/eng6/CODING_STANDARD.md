# Kodlama Standardı

## Kapsam

Bu standart BU KYS istemci, API, uygulama, alan modeli, veri erişimi ve test koduna uygulanır.

## C# ve ASP.NET Core

- .NET 10, nullable reference types ve implicit usings kullanılır.
- İsimler İngilizce, kullanıcı mesajları Türkçe yazılır.
- API akışı Controller, Service ve Repository katmanlarını izler.
- Controller yalnızca HTTP sözleşmesini yönetir; iş kuralları Service katmanındadır.
- Repository veri erişimini kapsüller; alan modeli Entity Framework bağımlılığı taşımaz.
- Asenkron I/O işlemlerinde `CancellationToken` zincir boyunca aktarılır.
- Hatalar Problem Details ile döndürülür.
- Kimlikler `Guid`, zamanlar UTC `DateTimeOffset` olarak tutulur.
- Gizli bilgiler kaynak koduna yazılmaz; ortam değişkeni veya secret store kullanılır.

## TypeScript ve React

- TypeScript `strict` modu zorunludur; `any` kullanılmaz.
- Sunucu verisi Redux Toolkit async thunk ile alınır.
- Bileşenler erişilebilir HTML kullanır; yalnız görsel etiket bırakılmaz.
- Formlar yükleniyor, hata, boş ve başarılı durumlarını açıkça gösterir.
- API adresi `VITE_API_URL` değişkeninden alınır.

## Git ve inceleme

- Geliştirme `feature/`, `fix/`, `docs/` dallarında yapılır.
- Pull request en az bir ekip üyesi tarafından incelenir.
- Birleştirme öncesi sunucu testleri, istemci testleri ve üretim derlemesi geçmelidir.

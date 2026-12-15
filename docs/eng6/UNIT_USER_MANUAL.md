# Birim Yönetimi Kullanım Kılavuzu

## Amaç

Birim yönetimi ekranı, üniversitenin fakülte, bölüm ve idari birim kayıtlarını tek hiyerarşide tutar. Bu sürüm listeleme, yeni birim ekleme ve birimi pasife alma işlemlerini kapsar.

## Ekrana erişim

Uygulamanın sol menüsünden **Birim yönetimi** seçilir. Mobil görünümde önce sol üstteki menü düğmesi açılır.

## Yeni birim ekleme

1. **Yeni birim** düğmesine basın.
2. Benzersiz bir birim kodu girin. Sistem kodu büyük harfe dönüştürür.
3. Birim adını girin.
4. Kayıt bir alt birimse üst birimi seçin; değilse **Üst birim yok** seçeneğini koruyun.
5. **Birimi kaydet** düğmesine basın.

API bağlantısı yoksa ekran kayıt işlemini göndermez ve yeniden deneme seçeneği gösterir.

## Birimi pasife alma

Birim listesinden ilgili kaydın pasife alma eylemi seçilir. Sistem kaydı fiziksel olarak silmez; `IsActive` değerini `false` yapar. Böylece geçmiş ilişkiler korunur.

## Hata durumları

- Aynı birim kodu ikinci kez kullanılamaz.
- Birim adı ve kodu boş bırakılamaz.
- API erişilemiyorsa liste üzerinde hata bildirimi ve **Yeniden dene** eylemi görünür.
- Beklenmeyen sunucu hataları korelasyon kimliğiyle kaydedilir.

## Teknik destek için kayıt

Sorun bildiriminde işlem zamanı, kullanılan birim kodu, ekrandaki hata metni ve varsa korelasyon kimliği paylaşılır. Parola veya kişisel veri ekran görüntüsüne eklenmez.

# Yazılım Birimi Test Stratejisi

## Amaç

Her yazılım biriminin ENG.4 kabul ölçütlerini ve ENG.5 tasarım sorumluluğunu karşıladığını hızlı ve tekrarlanabilir biçimde doğrulamak.

## Test düzeyleri

1. Alan modeli testleri doğrulama ve durum geçişlerini sınar.
2. Servis testleri iş kurallarını sahte repository ile sınar.
3. API entegrasyon testleri HTTP sözleşmesini ve Problem Details yanıtlarını sınar.
4. İstemci testleri yükleme, hata, boş durum ve kullanıcı işlemlerini sınar.

## İlk test olayları

| Kimlik | Yazılım birimi | Ön koşul | İşlem | Beklenen sonuç |
| --- | --- | --- | --- | --- |
| UT-ORG-001 | UnitService | Kod kullanılmıyor | Birim oluştur | Kod büyük harfe çevrilir ve kayıt eklenir |
| UT-ORG-002 | UnitService | Aynı kodlu kayıt var | Birim oluştur | ConflictException oluşur |
| UT-ORG-003 | UnitService | Aktif kayıt var | Pasife al | `IsActive` false olur |
| UT-WEB-001 | App | API boş liste döndürür | Uygulama açılır | ENG.6 özeti ve Hazır durumu görünür |

## Tamamlama kriteri

Test komutu sıfır çıkış koduyla tamamlanmalı, başarısız test bulunmamalı ve sonuç TEST_RECORD.md dosyasına işlenmelidir.

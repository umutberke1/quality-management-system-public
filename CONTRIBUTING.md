# Katkı Rehberi

Bu depo iki veya daha fazla geliştiricinin aynı frontend üzerinde güvenli biçimde çalışabilmesi için kısa ömürlü dallar ve pull request akışı kullanır.

## Başlangıç

1. Depoyu klonlayın.
2. `main` dalını güncelleyin.
3. Her iş için ayrı bir dal açın.

```bash
git switch main
git pull
git switch -c feature/kisa-aciklama
```

## Dal adları

- `feature/...`: yeni özellik
- `fix/...`: hata düzeltmesi
- `design/...`: UI/UX düzenlemesi
- `docs/...`: belge değişikliği

Türkçe karakter ve boşluk kullanmayın. Kısa, açıklayıcı adlar tercih edin.

## Commit mesajları

Emir kipinde, tek amacı anlatan kısa mesajlar yazın:

```text
feat: risk filtrelerini ekle
fix: mobil menü taşmasını düzelt
design: tablo okunabilirliğini artır
docs: kurulum adımlarını güncelle
```

## Pull request akışı

1. Değişiklikleri kendi dalınıza gönderin.
2. `main` hedefli pull request açın.
3. Açıklamada neyin ve neden değiştiğini yazın.
4. UI değişikliklerinde masaüstü ve mobil ekran görüntüsü ekleyin.
5. Diğer geliştiricinin incelemesinden sonra birleştirin.

Doğrudan `main` dalına geliştirme yapmayın. GitHub üzerinde dal koruması etkinleştirildiğinde en az bir inceleme onayı istenmelidir.

## Yerel kontrol

Pull request öncesinde:

- `app.js` sözdizimini kontrol edin.
- Sayfayı masaüstü ve mobil genişlikte açın.
- Tarayıcı konsolunda hata olmadığını doğrulayın.
- Yeni dosyalarda gizli anahtar veya kişisel bilgi bulunmadığından emin olun.

# Aşama 9C · Nihai regresyon

[Issue #39](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/39) · Unity 6000.3.29f1 · Başlangıç `4c342067a67225502b2be65d2c9d7788f7eeef97`

## Düzeltmeler

- Gameplay sahnesindeki Training Target varsayılan olarak kapalı. Yetenek testleri hedefi yalnız kendi sahnelerinde açar. Prefablar korundu. Yeni PlayMode denetimi ve Windows x64 Player, 1 tanımlı hedefin 0 etkin örneği olduğunu doğruladı.
- Şef önizleme testinin tam koşusunda ve hedefli tekrarında Unity, önceki Gameplay'den kalan ses sırasında dinleyicinin bulunmadığını bildirdi. Dinleyiciyi test coroutine'i içinde ekleyen ilk deneme başarısız oldu. Dinleyici senkron test kurulumuna alındı ve sökümde kaldırıldı. Aynı çift test 2/2 geçti. Animasyon, kemik, taban ve beklenmeyen log denetimleri korundu.

## Testler

| Koşu | Geçti | Başarısız | Atlandı |
| --- | ---: | ---: | ---: |
| .NET Release tamamı | 82 | 0 | 0 |
| Unity EditMode tamamı | 61 | 0 | 0 |
| Unity PlayMode ilk tam koşu | 89 | 1 | 0 |
| Unity PlayMode son hedefli tekrar | 2 | 0 | 0 |
| Python gait analizi | 15 | 0 | 0 |

İlk koşu ve son tekrar birlikte 90 ayrı PlayMode testini doğruladı. Normal Gameplay'deki Şef hareketi, kilo, yetenekler, animasyon olayları, Lokmacı'nın üç saldırısı, F3, ses olayları ve müzik, profil seçimi, pause, restart, sonuç ve menü geçişi testleri geçti. Üç önceki koşullu test bu kez çalıştı ve geçti. Aşama 6 deneyi 180 saldırı kaydetti. 9A karşılaştırması 48 benzersiz AttackID'de 23 isabet ve 25 ıska kaydetti. Profil yolu testi ayrı denetim şirketi ve uygulama kimliğiyle çalıştı. [Koşu sonuçları](test-results.tsv)

## Windows Player

Başarılı x64 kabul derlemesi, ayrı uygulama kimliği ve yalnız ölçüm için eklenen bir gözlem betiği kullandı. Gerçek MainMenu üzerinden Gameplay açıldı. Otomatik klavye girdisiyle Şef 113,81 m hareket etti, 69,45 kg'a ulaştı. Lokmacı A1, A2 ve A3'ü seçti. Beş farklı AttackID ile beş ıska ve beş gerçek Q güncellemesi oluştu. Öğrenme 0 → 5 oldu ve izole JSON dosyasından 5 olarak geri yüklendi. Üç kişisel AI dosyası ve paketli temel profil SHA-256 ile 4/4 eşleşti. Windows Player logunda kritik hata görülmedi.

i7-13620H, RTX 4060 Laptop GPU, 16 GB RAM, Windows 11, Direct3D 11. Pencereli 1280×720, PC kalite profili, VSync kapalı ve FPS sınırı yok. 5 saniye ısınma sonrası odaktaki Gameplay'de 20,002 saniye ve 13.394 kare izlendi. Kare süresi ana kare döngüsünde gerçek zaman farkıdır.

| Ortalama FPS | Medyan kare süresi | P95 kare süresi |
| ---: | ---: | ---: |
| 669,65 | 1,419 ms | 2,663 ms |

Ölçüm tek donanım ve kısa bir rota içindir. [Windows Player kanıtı](windows-player.txt)

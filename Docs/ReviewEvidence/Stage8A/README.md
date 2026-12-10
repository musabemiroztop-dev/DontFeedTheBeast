# Aşama 8A · Şef teslim hazırlığı

**Durum: BLOCKED.** Issue #27'deki görev devri doğrulandı. Ders teslimi standardı ve kalıcı Gameplay bağlantısı için Musab'ın açık onayı bekleniyor. 100 mm yatay ve 30 mm düşey destek eşikleri yürürlükte. [Ekip kararı](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [Taslak PR](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

## Bağlantı hazırlığı

- Normal Gameplay sahnesi `Player.prefab` örneğini kullanıyor. `Replaceable Player Visual` ayrı bir görsel dal. Onaydan sonra bu dal devre dışı bırakılıp mevcut ChefPreview tek görsel olarak bağlanabilir. Oyuncu kökündeki kapsül, hareket, yetenekler ve kaynak bileşenleri aynı prefab örneğinden devam eder.
- ChefPreview'un Animator denetleyicisi ve `ChefWeightVisual` mevcut. `ChefPlayerAnimation` ve 5F ayak yerleşiminin Şef köküne bağlanması bekliyor. `ChefPlayerAnimation.Bind` için sahnenin `PlayerStats` ve `FoodSpawnDirector` örnekleri kullanılabilir. Yemek animasyonu gerçek `FoodCollected` olayına bağlı.
- Kalıcı değişiklikten sonra MainMenu üzerinden normal tur açılışında tek aktif Animator, kapalı root motion, üç kilo görünümü ve restart doğrulanmalı. Mevcut olay testi Şefi kendi oluşturuyor. Kalıcı prefabı kullanan testte bu geçici bağlantı kaldırılmalı ve Eat, bağımsız Hit ve Sprint durumları açıkça doğrulanmalı.

## Görsel kabul

Önceki normal Gameplay kamerası görüntüleri incelemede kullanılabilir. Bunlar geçici ChefPreview ile alınmış ölçüm kanıtlarıdır. 8A için kalıcı bağlantı, yeni kamera kaydı, performans ve fiziksel Escape/Pause doğrulaması bekliyor. Kozmetik kusurlar için yeni kabul kaydı henüz yok. [Mevcut Gameplay kamerası](../Stage8Chef/Revision5L/gameplay.jpg)

## Hedefli doğrulama · Unity 6000.3.29f1

- EditMode 3 geçti, 0 başarısız, 0 atlandı. [Test XML'i](edit-unity.xml)
- PlayMode 44 geçti, 0 başarısız, 0 atlandı. Normal sahnenin hareket, sprint, dodge, yemek ödülü, duraklatma ve yeniden başlatma kontrolleri ile geçici Şef'in klip, kilo ve eylem kontrolleri bu sayıya dahil. [Test XML'i](play-unity.xml)
- Üç kişisel AI dosyası ve paketlenmiş base profil SHA-256 kontrolünde eşleşti. Takip edilen yerel farklar da başlangıçtaki Git diff ile SHA-256 düzeyinde eşleşti.

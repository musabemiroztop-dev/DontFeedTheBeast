# Şef Revizyon 5B · Gameplay ayak teması ölçümü

Temel model ve klipler Revizyon 5A commit'i `309ecaba5bdd005cb56e5ff86dbd6538a35e5bb9` ile aynı. `Gameplay.unity` hâlâ prosedürel Şef görünümünü kullanıyor. PlayMode testi, kaydedilmiş sahneye dokunmadan `ChefPreview` prefabını o sahnenin gerçek oyuncu köküne taktı ve eski görünümü oturum boyunca kapattı. `PlayerMovement`, `CharacterController`, kaynak sistemi, `GameClock`, fizik çarpışmaları ve Gameplay kamerası çalıştı. Yemek ve düşman yönetmenleri koşular arasında rastgele etkiyi önlemek için kapatıldı. AI profilleri test dizinine yönlendirildi.

## Tekrar çalıştırma

Unity 6000.3.29f1 kullan. `DFTB_CHEF_GAIT_OUTPUT` için ayrı bir çıktı dizini seç. `DFTB_CHEF_GAIT_VARIANT` değerini önce `baseline`, sonra `cadence_probe` yap. Aynı projede PlayMode Test Runner ile `ChefGameplayGaitTests.RecordsTheImportedChefOverRealGameplayMovement` testini her ayar için ayrı çalıştır. Batch çalıştırmak için aşağıdaki argümanlar kullanıldı. Kamera kaydı için bir grafik aygıtı ve Direct3D 11 kullanıldı.

```text
Unity.exe -batchmode -force-d3d11 -runTests -projectPath "<proje>" -testPlatform PlayMode -testFilter ChefGameplayGaitTests -testResults "<sonuç.xml>" -logFile "<editor.log>"
```

`python summarize_gait.py gait-summary.csv baseline-frames.csv cadence_probe-frames.csv` komutu kaydedilen iki koşuyu özetler.

## Ölçüm yöntemi

- Her ağırlık yeni bir Gameplay sahnesinde ölçülür. Başlangıç XZ konumu `(-5, -12)`. Gerçek giriş eylemine test klavyesiyle sırasıyla boş, W, W, A ve boş giriş verilir. Süreler 0,35 / 1,65 / 0,90 / 1,20 / 0,80 saniyedir. İkinci W fazında mevcut `SetSpeedScale` arayüzüyle hız %65'e indirilir. Düz fazın oturmuş bölümünde hız düşüşü, 90° dönüş ve Idle'a dönüş test tarafından kontrol edilir.
- Şef görseline kapsülün zemin üzerindeki payı için bir kez düşey montaj ofseti uygulanır. Sonra hareket sırasında konumu oyuncu kökü belirler. Animator, bu test montajında gerçekleşen yatay kök hızı 0,12 m/s'yi geçince Walk durumuna alınır. Temel koşu 1×, deneme hareket sırasında 1,35× klip zamanına sahiptir. Her iki koşuda root motion kapalıdır.
- Oyuncu hareketi, animasyon ve takip kamerası güncellendikten sonra saniyede en çok 120 örnek alınır. Ham CSV'de gerçek zaman damgası, oyun saati, Unity ve oyun delta süresi, kök konumu, yönü ve hızı, Animator durumu ve fazı ile iki ayak kemiği ve taban işaretinin dünya koordinatları bulunur.
- Ayağın işareti, başlangıç pozunda her tabanın alt 25 mm'sine düşen sabit vertex grubunun merkezidir. Temas için kapsül zemine basmalı ve tabanın en alçak noktası gerçek Floor çarpıştırıcısının ışın kesişimine ±25 mm içinde olmalıdır. Özet, aynı faz ve ayakta en az üç ardışık temas örneğini bir pencere sayar. 50 ms'den büyük ölçüm araları pencereyi keser. Kayma, pencerenin ilk taban işaretine göre en büyük yatay uzaklıktır.
- Bu, taban geometrisine dayalı bir temas tahminidir. Özellikle ağır formda yerden çok az yükselen ayak da temas bandına girebilir. Kameranın PNG okuması ölçüm fazının sonunda yapıldı. Zaman damgaları ölçüm koşusuna aittir. Donanım FPS, frame pacing ve Windows Player performansı ölçülmedi.

## Ham kanıt

[Temel koşu CSV](baseline-frames.csv) · [Kadans denemesi CSV](cadence_probe-frames.csv) · [Ayak ve faz bazında özet](gait-summary.csv)

## Bulgular

Sayılar her fazda iki ayağın temas pencereleri arasındaki en büyük yatay kaymadır. Sol değer 1×, sağ değer 1,35× kadans denemesidir.

| Kilo | Düz hız, m/s | Düz yürüme, m | Hız değişimi, m | 90° dönüş, m | Walk → Idle, m |
|---:|---:|---:|---:|---:|---:|
| 60 | 5,89 | 4,52 → 3,26 | 1,89 → 1,86 | 4,39 → 3,25 | 0,34 → 0,35 |
| 500 | 3,33 | 2,44 → 1,73 | 0,99 → 0,94 | 2,45 → 1,87 | 0,08 → 0,09 |
| 1.000 | 3,03 | 2,21 → 1,59 | 0,87 → 0,84 | 2,21 → 1,80 | 0,08 → 0,08 |
| 2.000 | 2,90 | 2,15 → 1,51 | 0,84 → 0,79 | 2,11 → 1,80 | 0,08 → 0,08 |

Sabit Idle sırasında ölçülen yatay taban hareketi iki koşuda da 0,00 m. Idle → Walk, düz fazın ilk karelerine dahildir. Animator kök delta hareketi her koşuda 0 m. Taban hareketi, 1× düz yürüyüşte kökün yatay ilerleyişinin ayaklara göre medyan yaklaşık %6–13'ünü karşılıyor. Kökü mevcut hareket sistemi ilerletirken in-place Walk klibindeki yerel adımın geri stroku yetersiz kalıyor. Revizyon 5A'nın 2,595 m çevrimdışı sonucu ayrı bir yönteme dayanıyordu.

Kadans denemesi düz yürüyüş tepe kaymasını yaklaşık %28–30 düşürdü. 1,51–3,26 m aralığında kayma sürdü ve 60 ile 500 kg duruş fazı biraz kötüleşti. Deneme test aracıyla sınırlı kaldı. Rig, klip, prefab ve oyun hareketi üretim davranışıyla korundu. 2.000 kg model tekrar Blender'da tarandı. 82 Idle/Walk karesinde önlük eteği ile ceket veya pantolon kesişmedi. Üst yan bağlantının en büyük ölçümü 52,89 mm.

## Gameplay kamera görüntüleri

| Kilo | Düz yürüyüş | Dönüş sonrası |
|---:|---|---|
| 60 | [1×](baseline-60-walk.png) · [1,35×](cadence_probe-60-walk.png) | [1×](baseline-60-turn.png) · [1,35×](cadence_probe-60-turn.png) |
| 500 | [1×](baseline-500-walk.png) · [1,35×](cadence_probe-500-walk.png) | [1×](baseline-500-turn.png) · [1,35×](cadence_probe-500-turn.png) |
| 1.000 | [1×](baseline-1000-walk.png) · [1,35×](cadence_probe-1000-walk.png) | [1×](baseline-1000-turn.png) · [1,35×](cadence_probe-1000-turn.png) |
| 2.000 | [1×](baseline-2000-walk.png) · [1,35×](cadence_probe-2000-walk.png) | [1×](baseline-2000-turn.png) · [1,35×](cadence_probe-2000-turn.png) |

Unity EditMode 60/60 geçti. İlgili PlayMode testleri temel koşuda 3/3, kadans denemesinde 3/3 geçti. Başarısız ve atlanan test yok. PlayMode kapsamı bu ölçüm, izole Şef klip testi ve mevcut Gameplay WASD yön/duruş testi ile sınırlı.

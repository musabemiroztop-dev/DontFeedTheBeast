# Aşama 8 — Onaylı UI/UX ve Performans Eki


---

## 9/10 — UI/UX, menüler, HUD — KULLANICI ONAYLI (4 Aralık 2026)

**Görsel kaynak:** `References/07_UI_UX_Menu_HUD_APPROVED.png`. Bu bir **onaylı sanat hedefi**, doğrudan kullanılabilir Unity UI atlası değil. Referansın üzerindeki stat sayıları, AI güncellemeleri, skor ve cooldown miktarları bir ekran tasarımının örnek değerleridir: çalışma zamanındaki gerçek veriden okunmalıdır. GDD / runtime kaynakları daima üstündür.

**Görsel kimlik:** Sıcak kırmızı/bordo, altın sarısı, krem ve kontrollü mor/turkuaz; yuvarlatılmış köşeli stilize festival tabelaları, okunabilir ikonlar, tutarlı tipografi, hafif animasyon. Küçük çözünürlük ve geniş ekran testleri; Türkçe metinde taşma olmayacak. Animasyonlar ve dekor her zaman input/okunabilirlikten sonra gelir.

### Ana menü — ONAYLI
- Arka planda **güneşli festival kolezyumu**, şef ve mor ağırlıklı hibrit Lokmacı; hafif hareketli ama düşük maliyetli sahne veya optimize edilmiş temsil.
- Büyük, okunaklı `DON'T FEED THE BEAST` başlığı.
- İki **ayrı AI başlangıç profili kartı**: `Sıfırdan Öğrenen Canavar` ve `Önceden Eğitilmiş Canavar`. Güncelleme sayısı **gerçek profil verisinden**; görseldeki örnek metin rakam değildir.
- Belirgin `OYUNA BAŞLA`; Yemek Rehberi, Ayarlar, Nasıl Oynanır ve mevcut iş akışında geçerli olan Çıkış navigasyonu. Kart seçimi ve oyunu başlatma mevcut Stage 7 mantığını korur.
- Mevcut Aşama 7 kayıt, iki AI profil ayrımı, duraklatma ve menü akışının kodu yeniden yazılmaz; görsel katman iyileştirilir.

### ESC / Pause — ONAYLI
- Arkada oyun görüntüsü hafif kararır; blur yalnız performans uygunsa ve kalite profili izin verirse. Ortada ahşap/bordo/altın festival tabelası.
- `Devam Et`, `Yeniden Başlat`, `Yemek Rehberi`, `Ayarlar`, `Ana Menü` açık seçenekleri. ESC ile aç/kapat; paneldeyken navigasyon ve yeniden başlatma güvenilir.
- GameClock ile oyun gerçekten durur: AI, simülasyon, yemek ömrü, cooldown, açlık, süre vb. mevcut pause sözleşmesi korunur; pause UI geçiş efektleri unscaled zamanla çalışabilir.

### TAB Festival Rehberi — ONAYLI TASARIM; YENİ INPUT ÖZELLİĞİ
- TAB için bağlayıcı önceki P0 ataması bulunmadığından bu **yeni kullanıcı tasarım kararıdır**; başka kontrollerle çakışma kontrolü şart.
- Oyun içi bilgi paneli: `Yemekler`, `Kontroller`, `Yetenekler`; gerekirse kısa oyun bilgisi. Yemek tablosunda **7 yemeğin gerçek** `FoodDefinition` puan/kg/açlık/enerji değerleri yer alır.
- Panel görünürken **simülasyonu durdur** ancak ESC Pause ile iki ayrı bağımsız pause/unpause durumuna düşüp gameplay'i yanlışlıkla devam ettirme. Tek yetkili pause state ve tutarlı geri dönüş.
- Kullanıcı ilk girişte kısa/atlanabilir rehber tanıtımını görür; istediği zaman ana menü / ESC / TAB üzerinden bilgiye döner.

### Oyun içi HUD — ONAYLI
- **Sol üst:** Tam **5 ayrı kalp**; yüksek öncelikli **kilo (kg, ondalıklı)** göstergesi; açlık (0–100, yükseldikçe tehlike ve turuncu→kırmızı), enerji (0–100, turkuaz).
- **Sağ üst:** Gerçek skor + gerçek hayatta kalma süresi.
- **Alt orta:** `Sol Tık` Omuz Atışı, `Q` Belly Slam, `E` Shockwave, `Space` Kaçınma. Tüm kartlar ikon+tuş+isim taşır. Hazır, cooldown, kilitli ve enerji-yetersiz durumları **renkten bağımsız olarak da** ayrışır.
- Cooldown: koyu radyal dolgu/kaplama + kalan süre; kilit: gri + gerekli gerçek kg; enerji yetersiz: durum metni/ikon; hazır: kısa altın parlama. Mevcut GDD kilo eşikleri ve histerezis korunur: Belly Slam açılma 40 kg/kapanma 37 kg; Shockwave açılma 80 kg/kapanma 77 kg.
- Yemek alındığında geçici (~1,5–2 sn) görsel bildirimi: gerçek puan, net kg, açlık, enerji. Art arda alımlarda üst üste yığılma ve çakışma engellenir. Kaynak tek `FoodDefinition` ve olay verisidir.
- Gerekiyorsa Lokmacı HP barı ve kritik saldırı telegraph görünür kalır. HUD hedefi varsayımsal rakamları sabit kodlamaz.

### Game Over — ONAYLI
- `Festival Bitti!` temalı sonuç paneli, yenilgi pozu, gerçek skor, hayatta kalma süresi, en yüksek kilo, yenen yemek sayısı, AI güncellemesi, varsa yeni rekor vurgusu.
- Tekrar Oyna ve Ana Menü; kalıcı profil ve öğrenme kayıtları korunur.

### UI kabul testleri
1. Başlangıç profillerinin seçimi gerçek iki AI profilini çalıştırıyor mu?
2. ESC/TAB aç-kapa, Escape ile dönüş, klavye/fare etkileşimi ve GameClock durdurması çakışıyor mu?
3. HUD canlı statlardan güncelleniyor, kilo/enerji/cooldown/skill kilidi doğru mu?
4. Tüm grafik profilleri, 720p, 900p, 1080p, 1440p ve farklı ekran oranlarında metinler okunuyor mu?
5. Düşük grafik kalitesinde tehlike alanları ve erişilebilir metin kontrastı korunuyor mu?

## 10/10 — Windows performans, kalite profilleri ve optimizasyon — KULLANICI ONAYLI (4 Aralık 2026)

**BU DEĞERLER GERÇEK DONANIMDA ÖLÇÜLMÜŞ SİSTEM GEREKSİNİMLERİ DEĞİL, GELİŞTİRME HEDEFLERİDİR.** Kullanıcının güçlü RTX 5070 bilgisayarındaki testler, GTX 1050 Ti/1650 performansını ispatlamaz. Yayın için minimum/önerilen sistem gereksinimleri gerçek Windows Player ölçümü olmadan kesinmiş gibi yazılmayacak.

| Hedef sınıf | Yaklaşık referans donanım | Grafik / çözünürlük | Hedef |
|---|---|---|---|
| Giriş | GTX 1050 Ti 4 GB, 8 GB RAM | 720p–900p Düşük | 30 FPS |
| Ana performans hedefi | GTX 1650 4 GB, 16 GB RAM | 1080p Düşük/Orta | 60 FPS |
| Orta | GTX 1660 Super / RTX 2060, 16 GB RAM | 1080p Yüksek | 60 FPS |
| Güçlü | RTX 3060 / 4060 / 5070 ve üstü | 1080p–1440p Yüksek/Ultra | 60–120 FPS (hedef) |

**Grafik kalite presetleri:** Düşük, Orta, Yüksek, Ultra. Kullanıcıda çözünürlük, FPS limiti (30/60/120/sınırsız), VSync, gölge, efekt ve uygun kalite seçenekleri. İsteğe bağlı kamera sarsıntısı azalt/kapat. Varsayılan preset gerçek cihaz bilgisine göre güvenli seçilsin; otomatik tespit iddia edilmeden önce test edilsin. Render scale, gölge, anti-aliasing, postprocess, kalabalık, VFX yoğunluğu preset ile azalabilir. Hiçbir kalite seviyesinde temel **kilo deformasyonu**, saldırı telegraph, aktif hit alanı, gerekli HUD ve oyun mekanikleri kapatılmaz. 120 FPS için 8,33ms, 60 FPS için 16,67ms, 30 FPS için 33,33ms yaklaşık kare bütçesidir.

**Optimizasyon stratejisi:**
- URP kalitesine uygun Render Scale/gölge/postprocess ayarları; gereksiz overdraw ve ışıkları azalt.
- Kolezyum modüler mesh/material, SRP Batcher ve uygun instance stratejisi; kalabalıkta yakın/orta/uzak temsiller ve görünmeyen nesneleri elemeye yönelik ayarlar.
- Şefin **tek rig + kesintisiz blendshape/shape key** yaklaşımı: kilo değişiminde sürekli mesh/character instantiate etme, her karede tüm mesh'i yeniden oluşturma veya gereksiz fizik hesaplama. Görsel kilo alt/üst kalite profillerinde değişmeye devam eder.
- Mermi, yemek pickup ve sık VFX için uygun object pooling; mevcut saldırı kimliği, AI öğrenme ve GameClock/respawn semantiğini bozmadan.
- VFX için kaliteye göre dekoratif parçacık azalt; saldırı alanlarının şekli, uyarı süresi ve okunurluğu her kalitede aynı.
- Ses eşzamanlı oynatma sınırlaması, yoğun olaylarda klip tekrarını/işitsel yığılmayı azalt; UI'da gereksiz layout rebuild ve durum güncellemesini azalt.
- Testler Unity Editor fps sayacı değil, **Development Windows Player / Profiler** ile izlenmeli; gerektiğinde yayın yapılandırmasıyla karşılaştırılmalı.

**Performans kabul testleri:** Ana menü ve menü geçişleri; 20/60/120/220/320/500/1000 kg aralığında görsel şekil, hareket ve kare süresi; yedi yemek spawn/despawn/pickup; üç AI saldırısı; eşzamanlı Shockwave+bomba+HUD bildirimleri; ESC Pause ve TAB Rehber; uzun süreli çalışmada RAM/VRAM, managed alloc ve GC; ortalama FPS, 1% low, CPU/GPU frametime ve takılma anları. Test donanımı, çözünürlük, preset, kayıt koşulu, test sürümü ve sonuçlar açıkça raporlanır. Ulaşılamayan hedefler gizlenmez. Gerçek düşük sınıf donanım yoksa hedef **doğrulanmamış** diye işaretlenir.

**Kapsam/öncelik:** Mevcut Aşama 7 UI ve 2B HUD sistemlerinin görsel geliştirilmesi; TAB rehberi, kalite ayarları ve geniş optimizasyon yeni taleplerdir. Issue #27'nin animasyon/ses P0 teslimlerini geciktirmemek için ekip protokolüyle sıralanmalı. Bu belge, GDD veya Issue kabul kıstaslarını kullanıcı tek başına sessizce değiştirmiş sayılmaz; gelişmiş UI/perf işleri uygun alt iş veya sonraki PR olarak planlanabilir.

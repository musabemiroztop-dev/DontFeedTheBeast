# Ortak geliştirme sırası

Bu dosya iki geliştirici ve onların bağımsız yapay zekâ oturumları için tek resmî geliştirme sırasıdır. Kapsamı [ders GDD v1.0](Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md) belirler. [Tam oyun GDD v1.2](Dont_Feed_The_Beast_GDD_Tam_Oyun_v1_2_Gonderime_Hazir.md) tasarım referansıdır. Ders tesliminin P0 kabulü tamamlanmadan P1 veya P2 işi sıraya alınmaz. Sıra ya da kapsam değişikliği iki geliştiricinin onayıyla PR üzerinden yapılır.

## Durumu okuma

- `COMPLETED` ilgili PR'ın `main` dalına birleştirildiğini ve kabul kanıtının kaydedildiğini gösterir. Bağlı Issue birleştirme sonrası kapanır.
- `READY` önkoşulları tamamlanmış ve üstlenilebilir tek sıradaki görevi gösterir. Güncel `main` kopyası ve açık Issue/PR kayıtları birlikte kontrol edilir.
- `IN_PROGRESS` geçici sahibi Issue'da kayıtlı olan aktif işi gösterir. PR incelemesi de bu durumun içindedir.
- `BLOCKED` önceki birleştirme veya belirli bir önkoşul bekleniyor demektir. Sebep bağımlılık sütununda ya da aktif işin Issue kaydında bulunur. Bekleyen sıranın üzerinden atlanmaz.

`main` üzerindeki tablo birleştirmelerle güncellenir. Bir `READY` satırının Issue'sunda tek geçici sahip ve aktif üstlenme kaydı varsa işin fiilî durumu `IN_PROGRESS` olur. Açık PR incelemesinde de aynı sahiplik sürer. Birleştirmeye hazırlanan PR, kendi satırını `COMPLETED` ve önkoşulları karşılandıysa yalnız sonraki satırı `READY` yapar. Bu geçiş PR birleştirildiğinde yürürlüğe girer. Kayıtlar tutarsızsa [ekip protokolünü](TEAM_WORKFLOW.md) kullanın.

`—` ayrı kayıt veya geçici sahip olmadığını gösterir. Issue bağlantısı boş olan görev üstlenilmeden önce ilgili Issue açılır ya da mevcut kayıt bağlanır. Görev tamamlandığında geçici sahiplik sona erer.

## P0 tablosu

| Sıra | Aşama | Durum | Issue | PR | Geçici sahip | Bağımlılık veya bekleme nedeni |
|---:|---|---|---|---|---|---|
| 01 | 0 · Unity ve repo altyapısı | COMPLETED | — | [#1](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/1) | — | Başlangıç |
| 02 | 1A · Arena, hareket ve kamera | COMPLETED | [#2](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/2) | [#3](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/3) | — | Aşama 0 |
| 03 | 1B · Kaçınma, cooldown ve GameClock | COMPLETED | [#4](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/4) | [#5](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/5) | — | Aşama 1A |
| 04 | 2A · PlayerStats ve oyuncu kaynakları | COMPLETED | [#7](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/7) | [#9](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/9) | — | Aşama 1B tamamlandı |
| 05 | 2B · Oyuncu yetenekleri ve HUD | COMPLETED | [#10](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/10) | [#11](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/11) | — | Aşama 2A kaynakları tamamlandı |
| 06 | 3 · Arena ve yedi yemek | COMPLETED | [#12](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/12) | [#13](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/13) | — | Aşama 2A kaynakları ve Aşama 2B yetenekleri tamamlandı |
| 07 | 4 · Q-Learning ve saldırı kaydı | COMPLETED | [#18](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/18) | [#19](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/19) | — | Durum kodlama, Q politikası ve tek sonuç sözleşmesi doğrulandı. |
| 08 | 5 · Lokmacı ve A1/A2/A3 | COMPLETED | [#20](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/20) | [#21](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/21) | — | Gameplay entegrasyonu, üç saldırı ve öğrenme sonuçları doğrulandı. |
| 09 | 6 · AI profilleri ve öğrenme kanıtı | COMPLETED | [#22](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22) | [#23](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/23), [#24](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/24) | — | [Canlı ve otomatik kabul kanıtı](ReviewEvidence/Stage6/Live/Final/README.md) kaydedildi. |
| 10 | 7 · Ana menü, pause ve sonuç | COMPLETED | [#25](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/25) | [#26](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/26) | — | [Test ve canlı kabul kanıtı](ReviewEvidence/Stage7/README.md) |
| 11 | 8 · Animasyon, olay sesleri ve müzik | COMPLETED | [#27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) | [#30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30), [#31](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/31), [#32](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/32), [#33](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/33), [#34](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/34), [#35](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/35) | — | 8A–8D ve [8E bütünleşik kabul](ReviewEvidence/Stage8E/README.md) tamamlandı. |
| 12 | 9 · Teslim kontrolü ve yayın | IN_PROGRESS | [#43](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43) (teslim kaydı) | [#36](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/36), [#38](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/38), [#40](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/40), [#42](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/42) | musabemiroztop-dev | 9A–9E tamamlandı. 9F video yayımlandı, LinkedIn bekliyor. 9G nihai temizlik ve Ekampüs açık. [Güncel durum](RELEASE_STATUS.md) |

## Kapsam, kabul ve testler

### 01 · Aşama 0 · Unity ve repo altyapısı

- **Kapsam ve kabul.** Unity 6000.3.29f1, 3D URP, repo düzeni, Force Text, görünür `.meta` dosyaları, test altyapısı ve Project CI.
- **Doğrulama.** PR #1 `4b12793` ile `main` dalına birleştirildi. PR'da yerel .NET 2/2, Unity EditMode 2/2, PlayMode 1/1 ve açılışta 0 Console hatası kayıtlı. Ayrı Issue kaydı yok. [Project CI](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/44923750438)

### 02 · Aşama 1A · Arena, hareket ve kamera

- **Kapsam ve kabul.** Kalıcı Gameplay sahnesi, URP arena, Player prefabı, kamera göreli WASD, 1,25× sprint, çapraz hız normalizasyonu, dönüş, duruş, tezgâh ve dört duvar çarpışması, köşede kamera takibi ve Build Profiles bağlantısı.
- **Doğrulama.** PR #3 `31565b4` ile `main` dalına birleştirildi ve Issue #2 kapandı. Yerel .NET 7/7 ve Unity EditMode 4/4, PlayMode 7/7. [Project CI](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/44960456719)

### 03 · Aşama 1B · Kaçınma, cooldown ve GameClock

- **Kapsam ve kabul.** Space ile yönlü kaçınma, tek basış, 1,8 sn cooldown, çarpışma ve yere bağlılık. GameClock pause/resume, duraklatılmış Space girdisinin atılması ve sahne kapanınca zaman ölçeğinin geri yüklenmesi.
- **Doğrulama.** PR #5 `3625abc` ile `main` dalına birleştirildi ve Issue #4 kapandı. Yerel .NET 10/10 ve Unity EditMode 5/5, PlayMode 13/13. Ekip manuel oynanış kontrolünü 7/7 olarak onayladı. [Project CI](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/44962966989)

### 04 · Aşama 2A · PlayerStats ve oyuncu kaynakları

- **Kapsam ve kabul.** `PlayerStats` kilo, açlık, enerji ve beş kalbin tek otoritesi olur. Başlangıç 60 kg, 20 açlık, 100 enerji ve 5 kalp. Kilo en az 10 kg olup üst sınır yoktur. Denge değerleri yapılandırılabilir. Kilo hızı etkiler, sprint ve kaçınma enerji tüketir, enerji bitince yürüyüş sürer.
- **Test.** Unity EditMode/PlayMode ile zaman ölçeği, kaynak değişimi, doygun açlıkta kalp kaybı, hasar koruması, çift hasarın önlenmesi, 0 HP bildirimi ve önceki hareket testleri. Sahne dışı kaynak kuralları ortak C# kaynaklarıyla .NET CI'da doğrulanır.
- **Doğrulama.** Unity 6000.3.29f1 EditMode 6/6, PlayMode 19/19. Yerel .NET Release 27/27. PlayMode, Gameplay sahnesinde sanal klavyeyle hareket, sprint, kaçınma maliyeti, çarpışma, pause/resume ve ölüm sonrası kaynakların durmasını doğruladı.

### 05 · Aşama 2B · Oyuncu yetenekleri ve HUD

- **Kapsam ve kabul.** Her kiloda Omuz Atışı ve Space kaçınma. Belly Slam 40 kg'da açılır ve 37 kg altında kapanır. Shockwave 80 kg'da açılır ve 77 kg altında kapanır. Yetenekler enerji ve cooldown kullanır. HUD kilo, açlık, enerji, beş kalp, skor, süre ve Sol Tık/Q/E/Space durumunu gösterir. Kilitli yetenekler gereken kiloyu gösterir. Şefin görünümü ağırlıkla sürekli değişir. En az üç genel form ayırt edilir.
- **Test.** EditMode'da kesintisiz görsel büyüme ve prefab denetimi. .NET'te eşik ve cooldown kuralları. PlayMode'da Gameplay sahnesindeki hedefe hasar, itme ve sersemletme, HUD'un gerçek değerleri, 16–2.000 kg arası görsel değişim, duraklatma ve reset. Lokmacı bağlantısı Aşama 5'te doğrulanır.
- **Doğrulama.** Unity EditMode 12/12, PlayMode 30/30, yerel .NET Release 32/32. Game View'da 16–2.000 kg örnekleri kaydedildi. Unity Console 0 hata ve 0 uyarı gösterdi.
- [Aşama 2B görsel yönü ve referansları (tarihsel)](https://github.com/musabemiroztop-dev/DontFeedTheBeast/blob/e2a4b54e564e36d7b982056ea82901d29b672553/Docs/VisualReferences/VISUAL_DIRECTION.md)

### 06 · Aşama 3 · Arena ve yedi yemek

- **Kapsam ve kabul.** Ekmek, Salata, Mercimek Çorbası, Hamburger, Pizza, Adana Kebap ve İskender Kebap, GDD'deki değer ve ömürlerle `FoodDefinition` olarak bulunur. Erişilebilir ve kotası olan spawn, süresi dolmadan uyarı, despawn ve toplama çalışır. Her `FoodInstanceID` etkilerini ve skoru bir kez uygular.
- **Test.** Yedi veri kaydının GDD ile eşleşmesi, tekrarlı temasın ödülü yinelememesi, erişilemeyen alana spawn olmaması ve GameClock pause sırasında yemek ömrünün donması.
- **Doğrulama.** Unity 6000.3.29f1 EditMode 24/24, PlayMode 35/35 ve yerel .NET Release 40/40 geçti. PlayMode gerçek Gameplay sahnesinde spawn, toplama, skor, kaynaklar, pause, despawn ve reseti doğruladı. Game View'da arena, yedi yemek ve süre sonu uyarı halkaları görüldü. Play Mode Console 0 hata ve 0 uyarı gösterdi.

### 07 · Aşama 4 · Q-Learning ve saldırı kaydı

- **Kapsam ve kabul.** `StateEncoder`, `QLearningPolicy` ve `AttackAttemptTracker` ile 54 durum, 3 eylem ve 162 Q değeri korunur. Politika geçerli eylemler arasından seçer. Her `AttackID` tek sonuç ve tek öğrenme güncellemesi üretir.
- **Test.** Saf C# .NET CI testlerinde durum kodlama, geçerli eylem maskesi, sabit Q değerleriyle seçim, güncelleme ve yinelenen `AttackID` reddi. Gerçek saldırı entegrasyonu Aşama 5'te doğrulanır.

### 08 · Aşama 5 · Lokmacı ve A1/A2/A3

- **Kapsam ve kabul.** Tek Lokmacı türü yaklaşır, hasar alır, ölür ve yeniden doğar. Politikaca seçilen A1 mermi, A2 alan bombası ve A3 hazırlık çizgisi ile ayrı aktif hasar hitbox'ı olan hücum uygulanır. Uyarı ile hasar alanı tutarlıdır. Oyuncu yetenekleri ve saldırı sonuçları ortak sağlık ve öğrenme akışına bağlanır.
- **Test.** PlayMode'da her eylemin politikadan seçilmesi, isabet/kaçırma/kesilme, A3 hitbox hasarı, tek `AttackID` sonucu, canavar hasarı/ölümü/yeniden doğması ve pause sırasında saldırı sürelerinin donması.

### 09 · Aşama 6 · AI profilleri ve öğrenme kanıtı

- **Kapsam ve kabul.** Aynı politika sınıfı sıfır ve gerçek denemelerle ön eğitimli başlangıç sağlar. `pretrained_base` korunur. `untrained_personal` ve `pretrained_personal` ayrı, sürümlü kayıtlarda devam eder. Tur sırasında gözlemlenebilir öğrenme ve kontrollü karşılaştırma belgelenir.
- **Test.** .NET/Unity ile eksik veya bozuk kayıt, model tabanının korunması, profillerin birbirini ezmemesi ve yeniden açınca öğrenmenin sürmesi. Eğitimden ayrı bir senaryoda durum, eylem, ödül ve güncelleme dağılımı raporlanır.

### 10 · Aşama 7 · Ana menü, pause ve sonuç

- **Kapsam ve kabul.** İki AI profili ana menüden seçilip açılır. ESC pause paneli devam, yeniden başlat ve ana menüyü destekler. 0 HP sonucu skor, süre, en yüksek kilo, yiyecek ve AI güncellemelerini gösterir. Yeniden başlatma turu sıfırlar ve kişisel öğrenme kaydını korur.
- **Test.** PlayMode'da iki profil ve tam ekran akışı. Pause sırasında fizik, kaynaklar, yemek ömrü, saldırılar ve eğitim durur. Menüye dönüş veya yeniden başlatma zamanı normal hâline getirir.

### 11 · Aşama 8 · Animasyon, olay sesleri ve müzik

- **Kapsam ve kabul.** Oyuncu ve Lokmacı animasyonları ilgili oyun olaylarına ve isabet anlarına bağlıdır. Üç saldırının sesleri ayırt edilir. Yemek, hasar ve oyuncu yetenekleri olay sesi üretir. Döngüsel müzik, müzik/SFX ayarı ve varlık lisans kayıtları vardır.
- **Kullanıcı kararları.** Şef ve Lokmacı için Blender’da kaliteli, stilize 3B karakterler ve animasyonlar hedeflenir. [Onaylı Aşama 8 sanat referansları](VisualReferences/Stage8_Final/README_FIRST.md) esas alınır. Kolezyum, yemekler, HUD, saldırı VFX’leri, olay sesleri ve müzik aynı festival kimliğini yansıtmalı. Kilo dengesi için [geliştirme günlüğündeki oyuncu geri bildirimi](DEVELOPMENT_LOG.md#3-aralık-2026--aşama-7--ana-menü-duraklatma-ve-sonuç) esas alınır.
- **Üretim ve doğrulama.** Codex, Blender üretimini ve Unity entegrasyonunu mümkün olduğunca otomatikleştirir. GPT Plus/Codex kullanım limitini korumak için mevcut test kanıtları değerlendirilir ve değişikliğin etkilediği kontroller çalıştırılır.
- **Test.** Unity PlayMode'da klip ve olay bağları. Görsel/işitsel oynanış kontrolünde üç saldırı işareti, oyuncu dönüşümleri, ses ayrımı, müzik döngüsü ve pause davranışı doğrulanır.

### 12 · Aşama 9 · Teslim kontrolü ve yayın

- **Kapsam ve kabul.** P0 kabul listesi ve Windows smoke testi. Herkese açık repo ve indirilebilir build, 2–5 dk açık video, en az iki gerçek ekran görüntülü README ve LinkedIn ekip gönderisi yayımlanır. İki geliştirici Ekampüs'e ayrı ayrı yalnız GitHub ve LinkedIn URL'lerini girer.
- **Test.** Temiz Windows makinesinde tam tur, iki AI girişi ve yeniden başlatma. Açık repo/build/video/LinkedIn bağlantıları oturum kapalıyken doğrulanır. Her iki bireysel gönderimin kanıtı ekipçe teyit edilir.
- **Windows yayın kabulü.** Yayın uygulamasının görünen adını doğrula. Önceki Windows Development derlemelerinde kaydedilen uyarıları yayın derlemesinde kontrol et ve sonucu kaydet. [Aşama 6 derleme kaydı](DEVELOPMENT_LOG.md#2-aralık-2026--aşama-06--canlı-doğrulama-ve-windows-player) · [Aşama 7 derleme kaydı](ReviewEvidence/Stage7/README.md#testler)


### Güncel teslim kontrol noktası · 15 Aralık 2026

[RELEASE_STATUS.md](RELEASE_STATUS.md) 9A–9G alt aşamalarının güncel durumunu, kanıtlarını ve yayın kapılarını tutar. 9E, Musab’ın itch.io indirme ve açılış kabulüyle tamamlandı. 9F kapsamında LinkedIn, 9G kapsamında nihai depo temizliği ve Ekampüs teslimleri bekliyor.

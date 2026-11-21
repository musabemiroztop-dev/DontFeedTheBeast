# DON'T FEED THE BEAST
## BLM0364 Oyun Programlama — Ders Projesi GDD v1.0

**Bursa Teknik Üniversitesi · Bilgisayar Mühendisliği**  
**Hedef:** İki kişilik ekip için dört haftalık, oynanabilir ve herkese açık ilk sürüm  
**Belge türü:** Ders teslimine yönelik *vertical slice* / kapsam ve uygulama sözleşmesi  
**Tek kaynak / ana ürün tasarımı:** `Dont_Feed_The_Beast_GDD_Tam_Oyun_v1_2_Gonderime_Hazir` (Ana GDD v1.2)  
**İlişki:** **Bu belge ana GDD'nin yerine geçmez. Aynı oyunun aynı Unity projesi içinde ilk teslim kapsamını tanımlar.**

> **Projenin vaadi:** “Ye, büyü, güçlen; ama seni gözlemleyip saldırı seçimini geliştiren canavara yakalanma.”
>
> **Teslim stratejisi:** Önce geçersiz sayılma risklerini ve puanlanan özellikleri eksiksiz çalıştırmak; ardından kalan zamanda oyunun ayırt edici kilo–yemek–komedi kimliğini güçlendirmek. 100/100 hedeflenir, garanti edilmez; gerçek değerlendirme öğretim görevlisine aittir.

---

# 1. Ayrı oyun değil: ana GDD ile bağlayıcı uyum

## 1.1 Ürün kararı

Ders tesliminde ortaya çıkan oyun, daha sonra yeniden yazılıp terk edilecek bir “ödev demosu” **olmayacaktır**. GitHub reposu, Unity projesi, veri tipleri, AI modeli, profil dosyaları ve çekirdek oyun mantığı teslimden sonra korunacak; tam oyunun içerikleri bunların üzerine genişletilecektir. Yayımlanan ilk sürüm `0.1 — Course Vertical Slice`, gelecekteki sürümler aynı ürünün `0.2`, `0.3`, `1.0` gibi devamlarıdır. Oyunun adı **DON'T FEED THE BEAST**, temel dünyası **Büyük Açık Büfe**, ana oyun modu **Endless Survival** olarak kalır.

## 1.2 Değişmeyecek sözleşmeler

1. **Tek 3D Unity proje/repo:** Teslimden sonra ikinci Unity projesine taşınılmaz. Mevcut GamePlay sahnesi genişletilir, gerektiğinde yeni sahneler eklenir.
2. **Tek oyuncu, izometrik kamera, kapalı arena:** Aynı açı, aynı karakter ve aynı kontrol mantığı. Bölüm geçme ya da ayrı bir “savaş oyunu” oluşturulmaz.
3. **Kilo + açlık + enerji + 5 kalp:** Ana GDD'de olduğu gibi başlangıç 60 kg, minimum 10 kg, maksimum yok; üç ana HUD bilgisi ve ayrı kalpler.
4. **Yemek veri modeli:** Bu sürümde yalnız seçilmiş yiyecekler üretilir; geri kalan 22 yemek `FoodDefinition` sistemine sonradan veri olarak eklenebilir.
5. **Savaş:** Omuz Atışı her kiloda, Kaçınma her kiloda, Belly Slam 40 kg'da, Shockwave 80 kg'da açılır. Geliştirme sürümünde bu eylemler basit görsel sunumlu olabilir; sistem arayüzleri korunur.
6. **Aynı üç AI eylemi:** A1 Food Projectile, A2 Food Bomb, A3 Dash Attack. Eğitimsiz ve ön eğitimli seçeneklerin ikisi de aynı C# tabular Q-Learning sınıfını kullanır.
7. **Aynı AI durumu:** 3 mesafe × 3 oyuncu eylemi × 2 kilo sınıfı × 3 kaçınma tepkisi = **54 durum**, **3 eylem**, **162 Q değeri**. Bir aylık sürümde bazı durumlara az girilmesi şemayı değiştirme gerekçesi değildir.
8. **Aynı AI kayıt sınırı:** `pretrained_base` değiştirilemez; `pretrained_personal` ve `untrained_personal` birbirini ezemez.
9. **Öğrenme ile dünya zorluğu ayrı:** Öğrenme yalnız modelin saldırı seçme kararını günceller; gizli hasar/hız artışı değildir.
10. **Veri odaklı mimari:** Unity `ScriptableObject` içerik tanımları; çalışma zamanı ağırlığı, sağlık, Q-değerleri ve sayaçlar ayrı runtime nesnelerinde tutulur.

## 1.3 Bu sürümde ne değişebilir?

**Özelliklerin bulunması değil, yalnız kapsamı küçülür.** Büyük Açık Büfe'nin tek oynanabilir merkezi bölgesi, Lokmacı adlı bir canavar türü, katalogdaki seçili yemekler, az animasyon ve sade efektler vardır. Sonraki sürümde daha çok bölge/düşman/yemek/kozmetik/etkinlik eklenir. Bu sürümün kayıtları ileride kırılmaması için `schemaVersion` taşır.

# 2. Teslimde tam olarak hangi oyun oynanacak?

## 2.1 Tek cümlelik oyuncu deneyimi

Oyuncu, Büyük Açık Büfe'nin çevrili merkezinde yemek toplayıp büyür; açlığını ve enerjisini yönetirken, üç farklı saldırıyı öğrenen bir Lokmacanavarın baskısına karşı kaçınır veya kiloya bağlı yeteneklerini kullanır; olabildiğince uzun hayatta kalır ve yüksek skor yapar.

## 2.2 Oyuncunun göreceği bir tur

1. Ana menü açılır. **“Sıfırdan Öğrenen Canavar”** veya **“Önceden Eğitilmiş Canavar”** seçilir; profilin güncelleme sayısı görünür. Başlatılır.
2. Oyuncu 60 kg, 20 açlık, 100 enerji, 5 kalple arenaya girer. İlk birkaç saniyede yemek ve HUD ile etkileşir.
3. Yemekler farklı konumlarda ortaya çıkar; toplandıklarında puan/kilo/açlık/enerjiye etkileri işler. En az birkaç tür yemek görsel olarak farklıdır.
4. Lokmacı oyuncuya yaklaşır. Saldırı fırsatında Q-Learning **A1/A2/A3 arasından seçim yapar**. Görünür uyarı, ses ve ardından saldırı gelir.
5. Oyuncu hareket eder, kaçınır, Omuz Atışı/Belly Slam/Shockwave ile karşılık verebilir. Canavarın HP'si azalır, yenilirse bir süre sonra aynı tür yeni canavar gelir.
6. Saldırı sonucunda AttackID ile sonuç kaydedilir ve Q tablosu güncellenir; kaydedilen model sonraki turda kullanılır. Dünya baskısı kademeli artabilir ama AI öğrenmesi yerine geçmez.
7. Can sıfırlanınca sonuç ekranı skor, hayatta kalınan süre, en yüksek kilo, yenen yemek sayısı ve AI güncelleme sayısını gösterir. Yeniden dene veya menüye dönülür.

**Oyun sonu:** HP = 0. **Zaman sınırı veya bölüm sonu yok.** Ders videosu için 2–5 dakikalık kesitler kaydedilir; oyun 5. dakikada zorla sona ermez.

# 3. Rubrik ve geçerlilik matrisi — hiçbir puan unutulmayacak

| Ders şartı | Puan / önem | Bu sürümde somut teslim | Kabul kanıtı |
|---|---:|---|---|
| Öğrenen, mimarisi ekipçe yazılmış yerel AI | **Geçerlilik** | C# `QLearningPolicy` ve canlı eğitim; 54×3 Q; oyunlar arası kayıt | Kaynak kod + Q güncelleme günlükleri + karşılaştırmalı test |
| A1 Food Projectile | 20 | Gerçek hasar verebilen ayrı mermi eylemi | AI karar logu, animasyon, isabet/kaçırma |
| A2 Food Bomb | 20 | Geri sayımlı zemin bombası, alan hasarı | Uyarı, patlama, kaçınma/isabet logu |
| A3 Dash Attack | 20 | Hazırlık/çizgi, **aktif vuruş hitbox'ı**, hasar ve ayrı çözümleme | AI karar logu, görsel/işitsel farklılık, hasar testi |
| Ana menü | 5 | Oyna, iki AI başlangıcı, ayarlar/çıkış | Menüden iki modla ayrı oyun başlatılır |
| Pause menüsü | 10 | ESC: devam / yeniden başlat / ana menü | Açlık, timer, saldırı, yiyecek süreleri durur/yeniden sürer |
| Aksiyona bağlı ses | 10 | Yeme, 3 düşman eylemi, hasar, oyuncu yeteneği | Gerçek olay tetiklediğinde uygun SFX duyulur |
| Arka plan müziği | 5 | Oyun sahnesinde döngüsel müzik | Müzik sürer, pause davranışı tutarlı |
| Karakter animasyonları | 10 | Oyuncu idle/walk/eat/hit; canavar move ve A1/A2/A3 | Görünür animasyonlar oyun durumlarıyla eşleşir |
| GitHub + branch + PR + test + CI | **Zorunlu süreç** | Gün 1'den repo, korumalı main, her feature PR, otomatik test | Repo PR geçmişi, başarılı Actions iş akışları |
| Herkese açık build / video / README / LinkedIn / Ekampüs | **Geçerlilik** | Tam gönderim kontrol listesi | Erişilebilir URL'ler ve iki kişinin ayrı Ekampüs gönderimi |

**Puanlanan toplam: 60 + 5 + 10 + 10 + 5 + 10 = 100 puan.** Her üç saldırı **AI modelinin karar verdiği** ayrı düşman aksiyonu olmalıdır. Bir saldırıyı `if/else` ile seçmek veya yalnız süs efekti göstermek kriteri karşılamaz. Özellikle A3, yalnız `transform.position` ile ileri kayma şeklinde bırakılmaz; benzersiz **saldırı hitbox'ı ve hasar davranışı** bulunur. Puan yorumu nihai olarak ders değerlendiricisine aittir; ilk haftada kısa kanıt videosuyla bu ayrım teyit ettirilebiliyorsa risk daha da azalır.

# 4. Kapsam: teslim edilecek, fırsat kalırsa, daha sonra

## 4.1 Teslim sürümünün bağlayıcı kapsamı (P0)

- **Sahne:** Bir ana menü + bir oynanabilir merkez arena + sonuç ekranı/pause panelleri. Büyük Açık Büfe'nin görsel dili korunur.
- **Karakter:** Tek kontrol edilebilir 3D karakter; WASD, sprint, kaçınma; Omuz Atışı, Belly Slam, Shockwave; kilo bazlı hız, en az üç belirgin görünüş/animasyon farkı.
- **Kaynaklar:** 60 kg başlangıç, 10 kg alt sınır, sınırsız üst kilo; açlık, enerji, 5 kalp, skor, hayatta kalma süresi.
- **Yemek:** Ana GDD'deki yedi gerçek içerik tanımı: **Ekmek, Salata, Mercimek Çorbası, Hamburger, Pizza, Adana Kebap, İskender Kebap**. Birisi yenince tek sefer puan/kilo/açlık/enerji işler; spawn/despawn ve basit yeme animasyonu olur.
- **Düşman:** Tek tür **Lokmacı**, HP ve ölüm/respawn döngüsü; üç AI eylemi, telegraph, hasar ve adil karşı oynama; model ve veri kayıtları.
- **AI:** Eğitimsiz + önceden eğitilmiş menü seçimleri, aynı model sınıfı, ayrı kayıt, oyun içinde online öğrenme, test ve görünür debug kanıtı.
- **Sunum:** Gerçek animator/prosedürel karakter animasyonları, olay-tetikli ses, sürekli arka plan müziği; anlaşılır HUD ve pause.
- **Süreç/teslim:** GitHub PR/CI/testleri, itch.io veya denk public build, 2–5 dk public video, README + 2 ekran görüntüsü, LinkedIn ve iki ayrı Ekampüs gönderimi.

## 4.2 Yalnız P0 bitip testleri geçerse yapılacak (P1)

**Tek bir üç-lokmalı Dev İskender**, basit göbek yaylanması, küçük combo sayacı, nadir yemek duyurusu, daha temiz VFX ve hit feedback, ikinci Lokmacı spawn'ı. Bunlar ana oyunun kimliğini görünür kılar ancak hiçbir P0 gereksinimin veya geçerli teslimin önüne geçmez. P1 eksikse P0 oyunu yine aynı ürünün oynanabilir sürümüdür.

## 4.3 Ana GDD v1.2'de mevcut, bu teslimde henüz üretilmeyecek (P2)

Büyük Açık Büfe'nin beş ayrı bölgesinin tamamı, 22 yemeğin tamamı, diğer dört dev ziyafet, Hızbaz/Tombik Muhafız/Şefbaşı, dünya olaylarının tamamı, canavarın yemek çalması, run yükseltmeleri, iki para birimi ve kozmetik mağazası, görev/başarım sistemi, geniş istatistikler, ileri göbek fiziği/320+ özel gösteriler, ayrıntılı seslendirme, tam erişilebilirlik menüsü. **Bunlar ana GDD'den silinmiyor**; oyun teslimi sonrasında modüler biçimde açılacak.

**Scope freeze ilkesi:** P0'nun tümü çalışmadan P1/P2 başlatılmaz. Bir özellik beklenenden uzun sürerse görsel kalite sadeleşir; yapay zekâ öğrenmesi, üç saldırı veya gönderim adımlarından vazgeçilmez.

# 5. Kontroller, kamera, oyun zamanı ve sahne akışı

| Girdi | Eylem | İlk sürümün kuralı |
|---|---|---|
| WASD | Hareket | Kamera açısına uygun izometrik hareket, sabit kontrol duygusu |
| Shift | Sprint | Enerji tüketir, kilo kaybını hızlandırır, açlığı artırır |
| Space | Kaçınma | Kısa yönlü sıyrılma, cooldown, enerji maliyeti |
| Sol tık | Omuz Atışı | Tüm kilolarda açık, kısa menzil ve düşük hasar |
| Q | Belly Slam | 40 kg'da açılır, düşman sersemletir/hasar verir |
| E | Shockwave | 80 kg'da açılır, çevresel geri itme + hasar |
| F | Etkileşim | P1 Dev İskender eklenirse üç aşamalı yeme için; P0'da gereksiz yere kullanılmaz |
| ESC | Pause / Resume | Tam simülasyon duraklatma, menü ile aynı giriş davranışı |

**Kamera:** Tek takipçi izometrik perspektif; oyuncu 120 kg üstüne geçince yumuşak biçimde hafif açılabilir. Oyuncunun görüntüsü bomba uyarısını örtemez. Kamera 3D fizik hareketini bozmaz.

**GameClock:** Açlık, yürüme kaynak değişimleri, AI karar fırsatları, saldırı zamanlayıcıları, yemek ömrü, skor süresi ve hasar süresi ortak simülasyon saatine bağlıdır. Pause sırasında hepsi donar; UI menü animasyonları gerçek zamanla çalışabilir. Menüye dönüş bekleyen saldırı teşebbüslerini teknik iptal olarak kapatır, sahte ceza/ödül yazmaz.

# 6. Oyuncu kaynakları ve kilo sistemi — tam oyunun çekirdeği

**Başlangıç:** 60 kg / Açlık 20 / Enerji 100 / HP 5. **Kilo alt sınırı 10, üst sınırı yok.** HUD'da ağırlık en görünür kaynaklardan biridir. Stat güncellemesi tek `PlayerStats` bileşeninden gider; yemek, sprint, hasar farklı kopyalarda sayıyı değiştirmez.

**Hareket formülü (ana GDD v1.2 ile aynı ilk test hipotezi):**  
`walkSpeed(m) = 2.8 + 4.2 / (1 + ((max(m, 10) - 10) / 110)^1.3)` (metre/sn).  
Yürüme kilo değişimi ~−0,05 kg/sn, sprintte toplam ~−0,25 kg/sn; sprint enerji ~−9/sn, hareket enerji geri kazanımı ~+4/sn, kısa dinlenme ~+7/sn; sprint açlığına ~+0,30/sn. Açlık doğal artışı ~+0,50/sn. **Tümü ScriptableObject denge varlığına taşınır; bu rakamlar gerçek oyun testi öncesinde kesin değildir.**

**Kilo eşikleri ve yetenek:** Belly Slam 40 kg'da açılır, 37 kg altına düşünce kapanır; Shockwave 80'de açılır, 77 altına inince kapanır. 40 ve 80 sınırında bir kare açılıp kapanma görülmez. Hız sıfıra düşmez; collider oyuncunun dev görünüşüyle sınırsız büyümez. 10–39, 40–79, 80+ için **en az üç fark edilir** karakter duruşu/göbek hacmi/ayak basma hissi teslim hedefidir. 120/220/320+ artışına şimdiden açık veri/eğri yapısı kurulur, ayrıntılı animasyonlar P2'dir.

**Kilitli yetenek mesajları:** Q veya E uygun değilse “40 kg gerekli”, “Yetersiz enerji” veya “Bekleme süresi” net olarak gösterilir. Düşman sersemlemesi ve oyuncunun hasar koruma süresi küçük ama hissedilebilir olur.

**Sağlık ve açlık:** Açlık 100'de iken örnek 12 sn'de 1 kalp kaybı. Düşman saldırısı oyuncuya belirlenmiş hasarı verince yaklaşık 1,0–1,3 sn invulnerability; aynı kare çift hasar yok. HP 0 olduğunda oyun hemen `GameOver` durumuna geçer ve Q açısından devam edemeyen saldırı teşebbüsleri belirli kuralla sonuçlanır.

# 7. Yemekler, puan, nadirlik ve tekrar oynama

## 7.1 Gerçek FoodDefinition veri kümesi

Yedi tanımın başlangıç sayıları ana GDD v1.2'den alınır; sonraki içerik aynı tabloya yeni satır ekler.

| Yemek | Puan | Kg+ | Açlık− | Enerji | Sınıf |
|---|---:|---:|---:|---:|---|
| Ekmek | 10 | 1,8 | 11 | 0 | Yaygın |
| Salata | 20 | 0,4 | 22 | +3 | Yaygın |
| Mercimek çorbası | 40 | 1,2 | 26 | +2 | Orta |
| Hamburger | 65 | 5,5 | 27 | 0 | Orta |
| Pizza | 75 | 7,0 | 31 | −2 | Orta |
| Adana kebap | 75 | 5,0 | 32 | +6 | Nadir |
| İskender kebap | 95 | 7,0 | 38 | +3 | Nadir |

**Toplama:** Normal yemeğe çarpışma/mesafe ile temas, ~0,15–0,90 sn kısa yeme animasyonunun başlatılması, puanın/istatistiğin aynı anda tek sefer uygulanması. Bir `FoodInstanceID` yalnız bir kez tüketilebilir. Spawn/respawn sistemi aktif yemek kotası tutar; erişilemeyen duvar arkasına yemek koymaz. Yerdeki yiyecekler ana GDD'deki kendi sürelerinde yok olur; kaybolmadan önce görünür uyarı verilir. Bu sürümde dev yemekler P1 olduğundan normal yemek için F basılı tutma yoktur.

**Mekanik kimlik:** Ekmek hızlı ama az puan, salata hafif kalma stratejisi, mercimek çorbası dengeli, hamburger/pizza ağırlaşma, Adana/İskender yüksek riskli skor sağlar. Bir yiyecek kendi türünde herkes için otomatik olarak en iyi seçim olamaz; spawn sıklığı ve mesafe buna göre ayarlanır.

**Skor:** Yiyecek puanı ana kaynaktır; canavar öldürmek az sayıda bonus verir. Yerel rekor sonuç ekranında gösterilir. Combo P1'dir; skor sisteminde gelecek combo çarpanını kabul eden giriş noktası bulunur.

# 8. Canavar ve üç AI saldırısı — değerlendirme için kritik alan

**İlk canavar:** `Lokmacı`. Oyuncuya anlaşılır biçimde yaklaşır, HP'si vardır, oyuncu vurduğunda tepki verir, öldüğünde kaybolur ve `WorldDirector` uygun gecikmeyle yeniden doğurur. Temel hareket/navigation kural tabanlı olabilir. **Saldırı seçimi kesinlikle kural tabanlı değildir.**

| Eylem | Görünür eylem | Oyuncuya olumsuz etkisi | Karşı oyun | Öğrenme sonucu |
|---|---|---|---|---|
| **A1 Food Projectile** | Atış pozu + uçan yiyecek mermisi + iz/SFX | Temasta kalp azaltır | Yana hareket veya Space | İsabet/kaçırma/korumalı temas |
| **A2 Food Bomb** | Zeminde desenli uyarı; ör. 1,6 sn sonra patlama | Alan hasarı, yemekten uzaklaşmaya zorlama | Alanı terk et, zamanında kaçın | İsabet/kaçırma/engel |
| **A3 Dash Attack** | Hazırlık pozu + yön çizgisi + hücum **hasar hitbox'ı** | Temasta kalp azaltır ve kısa baskı uygular | Çizgiden çık, Space, Belly Slam ile kes | İsabet/kaçırma/kesilme |

**A3 değerlendirme güvenliği:** `transform` ile hızlı konum değiştirmek tek başına puanlık üçüncü aksiyon olarak sunulmaz. `DashAttack` ayrı `IAttackAction` bileşenidir; hazırlık süresi, ayrı ses/animasyon, geçici **aktif çarpma hitbox'ı**, hasar ve `AttackID` sonucu vardır. Öğretim görevlisinin “hareket değil bağımsız aksiyon” değerlendirmesi hakkında emin olunamıyorsa **ilk hafta ders yürütücüsüne kısa demo/video ile sorulur**; mevcut ana GDD'yi sessizce yeniden tasarlamak yerine kriter resmen netleştirilir.

**Hasar adaleti:** Vuruş alanı ile gösterilen uyarı çakışır; 80+ kg oyuncunun en yavaş hareketinde bile bombadan kaçabilmesi hedeflenir. Bomba uyarısı 1,5–1,7 sn ile test edilir. Eşzamanlı ataklar oyuncuyu çaresiz bırakmaz. Saldırı sırasında canavar sersemletilirse işlem tek `Interrupted` sonucu alır. Saldırıyı birden fazla kez vurmuş gibi saymak yasaktır.

**Saldırı devri:** `AttackCoordinator` yalnızca saldırı için fırsat ve bütçe oluşturur; Q modeline `state + validActions` yollar; gelen `A1/A2/A3` seçimini icraya gönderir. Menzi̇l/cooldown/geometri **yalnız fiziksel olarak imkânsız aksiyonları** maskeleyebilir. Oyuncu yemek yiyor diye zorla bomba, koşuyor diye zorla dash seçmek yasaktır. Üç eylemin de sık görülen durumlarda uygulanabilirliği test edilir.

# 9. Q-Learning teknik sözleşmesi

## 9.1 Modelin gerçek girdileri

`StateEncoder`:  
`DistanceBand` = Yakın / Orta / Uzak (3).  
`PlayerActionBand` = Hareketli / Duruyor / Dev yemek ritüeli (3).  
`WeightBandForAI` = Hafif-Orta / Ağır (2).  
`DodgeReactionBand` = Erken / Son An / Seyrek-Belirsiz (3).  
**3 × 3 × 2 × 3 = 54 durum.** P0'da dev yemek ritüeli henüz aktif olmayabilir; ilgili durumlar şimdilik seyrek/boş kalabilir; ana şema değişmez. `A1/A2/A3 = 3 eylem`, toplam Q tablosu 162 hücre.

## 9.2 AI aksiyon seçimi

1. `AttackCoordinator` saldırı fırsatında, seçim öncesi **durumu** üretir ve fiziksel `validActions` listesini çıkarır.
2. `QLearningPolicy.SelectAction(state, validActions, epsilon, rng)` çağrılır. Epsilon-greedy karar **model içinde** alınır. Q değeri eşitse rastgele eşitlik bozma yapılır; öğrenilmemiş model tüm eylemlere eşit şans tanır.
3. Seçilen `action` ve `state` benzersiz `AttackID` ile izlenir. Hangi eylemi seçeceği kararı hiçbir canavar `if/else` bloğundan gelmez.
4. Uyarı, animasyon, hedef geometrisi, hasar ve savunma sonucu aynı `AttackID`'de kapanır.
5. `AttackAttemptTracker` tek sonuç üretir; `QLearningPolicy.Update(...)` yalnız geçerli deneme için **bir kez** çağrılır.

**Q güncellemesi:**  
`Q(s,a) ← Q(s,a) + α [r + γ max_a' Q(s',a') − Q(s,a)]`.  
İlk hipotezler `α = 0,15`, `γ = 0,90`, başlangıç keşfi `ε = 0,65`, alt sınır `ε ≥ 0,08` (testle değişir). Çözümlenmiş saldırılara göre sayacın artışı ve epsilon düşüşü ayarlanır; yeni/ön eğitimli modeller aynı matematiği kullanır.

**Ödüller:** Gerçek HP isabeti +10; oyuncuyu yerinden ettirme ölçülebiliyorsa +1 (aynı isabete eklenmez); tamamen kaçırma −3; oyuncu tarafından kesilme −4; invulnerability vuruşu 0; teknik iptal **güncelleme yok**. `terminal state` durumunda sonraki Q terimi 0'dır. Her koşulda tek attackID → tek eğitim sonucu.

**Seyrek durum için öğrenilmiş öncül:** Ana GDD'deki ziyaret sayısına dayalı Qglobal yumuşatması kullanılabilir; bunun içeriği *eğitimden türeyen Q istatistiği* olmalıdır, elle atanmış “oyuncu durursa bombayı seç” puanı değildir.

## 9.3 Saldırı sonucu ve yetki ayrımı

- `EnemyAIController` politikadan saldırı kimliği talep eder; **kendisi tür belirlemez**.
- `AttackAction` bileşenleri yalnız seçilen eylemi uygular; hedef hesaplama ve fizik işleyebilir, yeni eylem seçemez.
- `AttackCoordinator` eşzamanlı tehdidi ve cooldown'ı ayarlar; canavarın hangi eylemi seçeceğini ayarlamaz.
- `WorldDirector` dünya zamanı/spawn zorluğunu belirler; Q tablosuna müdahale etmez.
- `PlayerStats` ve `GameClock` ortak otoritedir; saldırı/yiyecek/menü doğrudan keyfi değer değiştirmez.

**Doğrudan test:** Aynı sabit `state` için Q tablosunda A2'yi en yüksek yapıp epsilon=0 seçince sonuç A2; başka state'te A3 yüksekse A3. Bu test, `if` ile gizli saldırı tercihinin bulunmadığına dair somut yazılım kanıtıdır.

# 10. Eğitimsiz / ön eğitimli profil ve gerçekten öğrenme kanıtı

## 10.1 İki menü girişi — aynı sınıf, farklı veri

| Menü başlangıcı | İlk yükleme | Oynadıkça yazılan dosya | Sıfırlama |
|---|---|---|---|
| **Sıfırdan Öğrenen** | İlk kullanımda bütün Q = 0, ziyaret = 0; yüksek epsilon | `untrained_personal.json` | Açık kullanıcı onayı ile yalnız bu kişisel profil |
| **Önceden Eğitilmiş** | Paketlenmiş, gerçek denemelerle eğitilmiş `pretrained_base.json` | `pretrained_personal.json` | Yalnız kişisel uyarlama sıfırlanır; `pretrained_base` korunur |

**Kritik:** Önceden eğitilmiş başlangıç, öğrenmeyi **durdurmaz**. Her iki mod da oyun sırasında Q günceller. Menüde “sıfırdan başlayan profil — N eğitim güncellemesi” ifadesi bulunur; oyuncunun ikinci turunu hâlâ sıfır öğrenilmiş gibi etiketlemeyiz. Salt-okunur base paket asset'inde tutulur; oynanabilir kişisel dosyalar `Application.persistentDataPath` altındadır.

## 10.2 Gerçek pretraining prosedürü

1. Aynı oyun motoru, aynı `StateEncoder`, `QLearningPolicy`, `AttackAttemptTracker` ve saldırı isabet mantığıyla test oyuncusu veya ekibin oynadığı kayıtlı seanslarda eğitim verisi topla.
2. Saldırı sayısı, ziyaret edilen durumlar, eylem frekansı, isabet/kaçırma oranları ve ortalama ödülü logla. Öğrenen Q değerlerini diske kaydet.
3. Eğitim örneklerinden yeterli sayıda farklı kaçınma tarzı (erken kaçınan, son anda kaçınan, az kaçınan), kilo ve mesafe durumu oluştur. **Ön model sabitelleştirilmiş el yapımı `if/else` tablosu değildir.**
4. Tamamlanmış eğitim anlık görüntüsünü `pretrained_base.json` olarak versiyonla ve paketle. Bu dosya readonly kabul edilir.
5. Eğitimden **ayrı** senaryo/oyuncu rotalarında eğitimsiz ve ön eğitimli modelleri karşılaştır. Bir ön eğitimli modelin her durumda mükemmel olması beklenmez; en az belirli davranış sınıflarında öğrenilen tercih farklılaşmasını ve ölçülebilir faydayı göster.
6. Sonuçları `Docs/AI_Evaluation.md` ve kanıt ekran görüntüsü/kısa videoya bağla. Başarı yoksa “öğrendi” diye sahte metrik üretme; durum/ödül/saldırı dengesi değişir.

**İspat hedefi:** 100+ geçerli saldırı içeren ilk denemelerle sonraki benzer sayıda denemenin Q değişimi, seçim frekansı ve sonuç dağılımı karşılaştırılır; her eylemin modelce seçildiği demo logu görülebilir. “100+” tasarım örneklem hedefidir, başarının garantisi veya öğretim görevlisinin zorunlu eşiği değildir. Önemli olan kontrollü, tekrarlanabilir **gerçek veri** sunulmasıdır.

## 10.3 Sıfır veri ve çökme senaryoları

Eksik/bozuk kişisel kayıt otomatik olarak pretrained base üzerine yazılmaz. Önce yedek yüklenir; o da yoksa yalnız etkilenen profil güvenli başlangıçla kurulur ve oyuncuya bildirilir. AI kaydı `schemaVersion`, `modelVersion`, `trainingCount`, `Q`, `visitCounts`, `epsilon` içerir. Dosya yazımı mümkünse geçici dosyaya yaz → doğrula → yedeği koru → değiştir. Unity Editor ve public build aynı mantığı uygular. Oyuncu ayarları, high score ve kişisel AI dosyaları birbirine karışmaz.

# 11. Oyun dengesi, ilk beş dakika ve düşman baskısı

| Tur evresi | Beklenen sahne | Geliştirme amaçları |
|---|---|---|
| 0–30 sn | 60 kg karakter, yakın yemekler; ilk kilo geri bildirimi | Oyuncu kontrolü ve HUD anlaşılır |
| 30–90 sn | İlk Lokmacı ve telegraph; ilk saldırı | A1/A2/A3 ile karşılaşma mümkün |
| 1–3 dk | Daha çok yemek ve enerji–kilo tercihi | Ağırlaşma/hafif kalma farklı hissedilir |
| 3–5 dk | Canavar saldırıları sıklaşır; oynayan kişi yeteneklerini dener | Dünya baskısı, AI kararından bağımsız |
| 5+ dk | Oyun bitmeden sürer; daha iyi skor ve kaçınma | Sonsuz survival çekirdeği korunur |

**Düşman planı:** P0 güvenilirliği için **bir etkin Lokmacı** ile başla. İkinci normal düşman yalnız P1 ve koordinatör testleri geçerse aktif edilir. Öğrenmenin kanıtı için çok düşman gerekli değildir; tek düşmanda aynı Q modeli ve profiller mevcuttur. `WorldDirector` sınıfı daha sonra genişlemeye hazır olur.

**Adil saldırılar:** Her saldırı öncesi okunabilir uyarı, tutarlı hitbox, yeterli kaçış alanı, ses + görsel çift ipucu; aynı hasarı birden fazla collider mesajından saymama. Canavarın ilk 10 saniyede oyuncuyu öldürmesine izin verme; saldırılar arasındaki bekleme, kullanıcı hareket etmek için zaman bulacak şekilde ayarlanır. Sıfır enerji oyuncuyu hareketsiz bırakmaz. 10 kg altına inilemez ve 320+ kg'da da hız 0 olmaz.

# 12. Ekranlar, HUD, animasyon ve ses tasarımı

## 12.1 Ekran akışı

`MainMenu` → `Gameplay` → `GameOver` → `Retry` veya `MainMenu`. `Gameplay` içinden `ESC` → `PausePanel` → `Resume / Restart / Main Menu`. Yeniden başlatma, aktif saldırıları temizler, run skorunu sıfırlar ama **seçilmiş AI kişisel model geçmişini silmez**. Eğitimsiz ve ön eğitimli seçim her yeni tur için açıkça korunur/görünür.

**MainMenu:** Başlık/logo, Oyna, iki başlangıç profili (radio/seçim), profilin eğitim güncelleme sayısı, Kontroller, Ses ayarı, Çıkış. Profil sıfırlama P0 için basit onaylı buton olabilir; en az yanlışlıkla modeli silme yolu yoktur.

**PausePanel:** Devam et, Yeniden Başlat, Ana Menü; durum değişince oyun zamanı, saldırı zamanlayıcısı, fizik ve kaynak değişimi durur. İki kez ESC ile aç/kapat, menüye dönünce audio/clock kilitli kalmaz.

**HUD:** Sol üst KG, Açlık, Enerji; beş kalp küçük ayrı; sağ üst Skor/Süre; alt kısım Q/E/Space yetenek durumu; ekranda saldırı uyarıları. İsteğe bağlı küçük `AI Debug` açılabilir: durum, seçilen eylem, epsilon, son ödül ve güncelleme sayısı. Debug gösterimi kullanıcıyı rahatsız etmez; video için görünür kanıt sağlar.

## 12.2 Karakter animasyonu — puanı güvenceye alma

**Oyuncu:** idle, yürüyüş/koşu, yemek yeme (gövde/kol katmanı; hareketi kesmez), hasar alma, ölüm; temel Omuz Atışı/Belly Slam/Shockwave tetikleri. **Lokmacı:** idle, yaklaşma, A1 atış, A2 bomba bırakma, A3 dash hazırlığı/hücumu, darbe/ölüm. Her klibin giriş koşulu belirli gameplay olayıdır. Vuruş etkin kare ile görsel kare uyuşur; geçerli hasar animasyonun bitmesini beklemez.

**Görsel kilo geri bildirimi:** Tek oynanabilir mesh/rig üzerinde göbek, kol, bacak/ayak basma ve gövde salınımı **en az üç okunabilir form** ile büyür. Şimdilik ileri blendshape/komple rig üretimi şart değildir; ama **HUD sayısı dışında gözle görülen dönüşüm** şarttır. Göbek için kısa ikincil yaylanma basit animasyonla yapılabilir, fizik motoru hareket motorundan ayrıdır.

## 12.3 Ses kontrol listesi

Ayrı ses kaynağı/klip: yemek alma veya çiğneme; yürüyüş/ayak sesi; A1 mermi fırlatma ve çarpma; A2 yerleştirme/geri sayım/patlama; A3 hazırlık/dash/vurma; oyuncu hasar alma; Belly Slam/Shockwave; menü tıkı; oyun sonu. **Her eylem sesini kendi eylem olayı tetikler**. En az bir lisanslı/telif açısından kullanılabilir döngüsel oyun müziği bulunur. Ses ayarları `Music` ve `SFX` olarak ayrılabilir. Kaynağı belirsiz telifli popüler müzik kullanılmaz; kaynak/lisans README veya `Credits.md` dosyasında belirtilir.

# 13. Unity projesi ve geleceğe açık teknik mimari

## 13.1 Proje yapısı

```text
DontFeedTheBeast/                  (tek GitHub reposu)
  Assets/_Game/
    Art/ Audio/ Materials/ Prefabs/
    Scenes/MainMenu.unity
    Scenes/Gameplay.unity
    Scripts/
      Core/             GameManager, GameClock, RunState
      Player/           PlayerMotor, PlayerStats, PlayerAbilityController
      Food/             FoodDefinition, FoodInstance, FoodSpawnService
      Enemy/            EnemyController, Health, IAttackAction, 3 AttackActions
      AI/               StateEncoder, QLearningPolicy, AttackAttemptTracker,
                        AttackCoordinator, QProfileRepository
      World/            WorldDirector, SafeSpawnPoints
      UI/               MenuController, HUDController, PauseController
      Audio/            AudioDirector
      Persistence/      SaveService
    Config/             ScriptableObject denge ve içerik verileri
    Tests/EditMode/     Unity Test Framework
    Tests/PlayMode/     Unity Test Framework
  Packages/             manifest ve lock
  ProjectSettings/      Unity ayarları
  Docs/                 Ana_GDD_v1.2, Ders_GDD_v1.0, AI_Evaluation, Evidence
  .github/workflows/    CI
  README.md
  .gitignore
```

**Aynı proje üzerinde büyüme:** `FoodDefinition` listesine yeni yemek eklenebilir; `EnemyDefinition` ile Hızbaz/Şefbaşı türleri çoğalır; `ZoneController` ile beş bölge açılır; `RunUpgradeService`, `QuestManager`, `CosmeticService` ayrı modüller hâlinde eklenir. Yarınki ödev için gereksiz soyutlama fabrikaları yazılmaz; yalnız kritik veri sözleşmeleri sabitlenir.

## 13.2 Veri akışı

`FoodInstance` → `PlayerStats.ApplyFood(FoodDefinition)` → `StatsChanged / FoodConsumed` → HUD/Audio/BodyMorph.  
`AttackCoordinator` → `StateEncoder` → `QLearningPolicy.SelectAction` → seçilen `IAttackAction` → `AttackAttemptTracker.Resolve` → `QLearningPolicy.Update` → `QProfileRepository.Save`.  
`PlayerHealth` → `GameOver` → `ResultsUI` + yüksek skor.  
`GameClock` → pause altında bütün oyun simülasyonu.

**Kod standardı:** Bileşenler başka bileşenlerin private alanlarını kendince kurcalamaz. UI veri kaynağı değildir. Rastgelelik deterministik tohumla test edilebilir; runtime görselliği bu test tohumuna mahkûm değildir. `FoodDefinition` ve saldırı parametreleri editörden ayarlanır. Magic number sayısını azaltmak için BalanceConfig bulunur.

## 13.3 Sahne çakışmasını azaltma

İki kişi aynı `Gameplay.unity` dosyasını eşzamanlı değiştirmez. **Kişi A Gameplay sahnesinin entegrasyon sahibidir**; Kişi B düşman, AI ve saldırıları **prefab/script** olarak geliştirir; sahneye alınmaları PR veya kısa eşli entegrasyonla yapılır. Her prefab'ın `.meta` dosyası commit edilir. Otomatik Unity asset serialization `Force Text`, Visible Meta Files ayarları açılır.

# 14. GitHub, PR, branch ve test / CI — ilk günden

## 14.1 Değişmez iş akışı

1. Ortak repo açılır, iki kişi de contributor olarak erişir. Unity `.gitignore`, `Assets + .meta`, `Packages`, `ProjectSettings`, `Docs` izlenir. `Library`, `Temp`, `Logs`, `Obj`, `Builds`, `UserSettings` izlenmez.
2. İlk ortak iskelet hazırlandıktan sonra **`main` branch koruması**: doğrudan push yok; PR ve gerekli otomatik testler olmadan merge yok. Kurulumun ilk repository-init commit'i dışındaki bütün geliştirmeler PR ile yapılır.
3. Her özellik yeni branch: `feat/player-motor`, `feat/food-system`, `feat/ai-qlearning`, `feat/enemy-attacks`, `feat/ui-menus`, `feat/audio-animation`, `fix/save-profile`, `docs/release`.
4. PR açıklaması: ne değişti / nasıl denendi / test kanıtı / ekran görüntüsü (görsel değişimde) / ana GDD ile ilişkisi. İkinci ekip üyesi gözden geçirir; CI yeşil olduğunda merge edilir.
5. **Her özellik için test kodu** PR'da bulunur. Kritik saf C# mantığı Unity sahnesinden bağımsız test edilebilir biçimde yazılır. Doğrudan `main` commit yapılmaz.

## 14.2 CI stratejisi: iki katman

**Zorunlu ilk otomasyon:** GitHub Actions üzerinde her PR ve `main` merge'inde çalışan, Unity bağımlılığı olmayan oyun/AI çekirdek C# testleri. Basit `dotnet test` tabanlı NUnit/xUnit projesi, Unity ile aynı ilgili **saf C# kaynaklarını** referans alır; ikinci ve farklı bir AI implementasyonu değildir. Bu yol Unity lisans sırrı gerektirmeden başlatılabilir. Q eylem seçme, güncelleme, save isimleri, kilo clamp, kaynak matematiği ve FoodID idempotence için testler buradan çalışır.

**Unity özellik testleri:** Unity Test Framework EditMode/PlayMode testleri: prefab/Animator bağları, HUD, gerçek hitbox, pause, sahne açılışı. Mümkünse lisans/secrets ayarları yapılarak GameCI/Unity başsız test çalıştırması da Actions'a eklenir. Unity editörünü CI üzerinde çalıştırmak lisans/aktivasyon kurulumu gerektirebilir; **bu risk ilk üç gün içinde doğrulanır**, son haftaya bırakılmaz. Çekirdek test CI'sinin çalışması, PlayMode doğrulaması yapılmadan “her şey test edildi” anlamına gelmez.

**Minimum merge kapısı:** İlgili saf C# testleri geçmeli, Unity editöründe derleme hatası olmamalı, PlayMode etkileyen feature için uygun Unity test kodu ve yerel test sonucu PR'da bulunmalı. Actions mümkünse her iki katmanı otomatik çalıştırır. Hangi testin CI'da, hangisinin yerelde koştuğu README/Docs'ta dürüstçe belirtilir.

## 14.3 Somut test envanteri

| Test | Kanıtladığı şey | En az uygulama tipi |
|---|---|---|
| `Q_ZeroTable_TieBreaksRandomly` | Eğitimsiz model tek sabit aksiyon değildir | Saf C# unit |
| `Q_ChoosesHighestAvailableQ_WhenEpsilonZero` | Kararı model verir; geçersiz eylem seçilmez | Saf C# unit |
| `Q_UpdateChangesOnlyExpectedCell` | Ödül gerçekten Q'yu günceller | Saf C# unit |
| `StateEncoder_Produces0To53` | 54 durum kodlaması tutarlıdır | Saf C# unit |
| `PretrainedBase_IsNeverOverwritten` | Eğitimsiz/eğitimli dosyalar ayrıdır | Saf C# unit + entegrasyon |
| `Profiles_KeepSeparateVisitCounts` | Bir profil diğerine bulaşmaz | Saf C# unit |
| `AttackID_ResolvesOnce` | Tek saldırı çifte ödül vermez | Saf C# unit |
| `FoodID_AwardsOnce` | Aynı yiyecek çift skor/kilo vermez | Saf C# unit |
| `Weight_ClampsAt10AndHasSpeedFloor` | Kilo asla sıfır hız üretmez | Saf C# unit |
| `Abilities_Use40_37_80_77Thresholds` | Histerezis ve eşikler çalışır | Saf C# unit |
| `Pause_FreezesClockAndAttack` | Pause'da oyun akmaz | Unity PlayMode |
| `A1_A2_A3_ApplyDamageAndTelegraph` | Üç saldırı gerçek, farklı, olumsuz etkilidir | Unity PlayMode |
| `PlayerAnimation_TransitionsOnAction` | Karakter animasyonları olaylarla çalışır | Unity PlayMode |
| `MainMenu_StartsBothProfiles` | İki menü seçimi gerçek profile bağlanır | Unity PlayMode |
| `Build_SmokeTest` | Public build açılır, tur başlar, ölüm ve retry işler | Windows manuel smoke + mümkünse CI build |

# 15. İki kişilik görev dağılımı — birleşme riski düşük

## Kişi A — Oyun/oyuncu ve sunum sahibi

**Sorumlu:** Unity sahne düzeni, oyuncu hareketi/kaçınma, `PlayerStats`, kilo-form görünümü, yemek tanımları ve spawn, HUD, ana menü/pause/sonuç, oyuncu animasyonu, ses entegrasyonu, gameplay build. **Testleri:** PlayerStats, FoodID, menü/pause, hareket/çarpışma, görüntü/oyun hissi. **Entegrasyon yetkisi:** `Gameplay.unity` sahne sahibi.

## Kişi B — Canavar ve öğrenen AI sahibi

**Sorumlu:** Lokmacı prefabı ve health; A1 mermi, A2 bomba, A3 darbeli dash; `QLearningPolicy`, 54-state encoder, AttackID/Tracker, saldırı koordinatörü, eğitimsiz/ön eğitimli profil JSON'ları, eğitim verisi, AI testleri, DebugOverlay. **Testleri:** Q güncelleme, aksiyon seçme, AttackID, save/profile ayrımı, 3 saldırı, öğrenme raporu. **Entegrasyon yetkisi:** Enemy/AI prefab ve bağımsız scriptler.

## Ortak ve ayrı ayrı görünür katkı

İkiniz de repo contributor'ı olacaksınız, birbirinizin PR'ını inceleyeceksiniz. Kişi A yalnız görselle uğraşan, Kişi B yalnız algoritma yapan kişi olmayacak: her iki kişi kod, test ve belge commit'i üretecek. Son hafta video senaryosu, README, itch yayını, LinkedIn, lisans kontrolü, Ekampüs gönderimi **ortak sorumluluk**; tek kişiye bırakılmayacak.

**Entegrasyon ritmi:** Her gün/iki günde kısa çalışan build; haftada en az iki kez ikiniz birden aynı oyunun son `main` durumunu açıp 5 dakikalık test yapar. Uzun ömürlü feature branch tutmak yerine 1–3 günlük küçük PR'lar tercih edilir. Bütün görevlerin gerçek ilerleyişi GitHub Issues/Project panosunda görünür.

# 16. Dört haftalık gerçekçi takvim ve kapılar

**Toplam:** 28 gün + mümkünse 2 gün sürpriz payı. Tam teslim tarihi öğretim görevlisinin duyurusuyla kesinleştirilir; bu belge “bir ay” varsayımıyla planlanmıştır. İlk iki haftada oynanabilir iskelet, üçüncü haftada öğrenen AI kanıtı, son haftada yayına hazır sürüm hedeflenir.

| Zaman | Kişi A | Kişi B | Haftalık çıkış / kapı |
|---|---|---|---|
| **1. hafta (Gün 1–7)** | Repo/sahne, PlayerMotor, Stats/HUD, 2–3 örnek yemek | Saf C# Q modeli + test, StateEncoder, Enemy prefab, save taslağı | **Kapı 1:** Ana menüden arena açılır; yemek toplanır; saf AI testi CI'da yeşil |
| **2. hafta (Gün 8–14)** | 7 yemek, kaynak döngüsü, oyuncu yetenekleri, pause/sonuç | A1/A2/A3 gerçek hasar+uyarı; AttackID, online Q update | **Kapı 2:** 3 saldırılı tek Lokmacı ile oynanabilir sürekli tur; pause ve sonuç çalışır |
| **3. hafta (Gün 15–21)** | Karakter animasyonları, kilo biçimleri, HUD/SFX/BGM, menü seçimleri | 3 JSON profil, gerçek ön eğitim, yerel öğrenme karşılaştırması, attack testleri | **Kapı 3:** İki model menüden çalışır, Q güncellemeleri kalır; tam rubrik özellikleri gösterilebilir |
| **4. hafta (Gün 22–28)** | Build/itch, 2+ ekran görüntüsü, video, son UX ve kontrol düzeltmeleri | AI değerlendirme raporu, CI/test son bakımı, README teknik bölüm, build smoke | **Kapı 4:** Public build + public 2–5 dk video + README + LinkedIn + iki Ekampüs gönderimi |

**Sert kural:** 3. hafta bitiminde üç AI aksiyonu, öğrenme, iki mod, ana menü, pause, ses ve animasyon kanıtı hazır değilse P1 ve bütün yeni içerikler dondurulur. 4. hafta “büyük yeni mekanik” haftası değildir. 27. güne kadar public linklerin doğrulanması ve iki kişinin erişim kontrolü bitmiş olmalıdır. Teslime birkaç saat kala ilk kez Unity build almamak esastır.

## 16.1 Günlük ilk adımlar (ilk 3 gün)

**Gün 1:** Unity sürümünü iki makinede eşitle; boş proje/sahne + Version Control ayarları; GitHub repo ve iki contributor; `.gitignore`; `main` koruması; feature branch/ilk PR; `Assets/_Game` klasörleri; basit `GameManager`, `GameClock`; CI için boş geçmeyen ilk çekirdek test.

**Gün 2:** Kişi A hareket ve stat çekirdeği; Kişi B state encoder, 54×3 Q tablosu, epsilon-greedy ve test; model kararları konsolda A1/A2/A3 olarak görünür; en basit düşman prefabı sahneye alınır.

**Gün 3:** İlk yemek pickup/hud; AI'nın ilk gerçek saldırı placeholder'ı; `PretrainedBase` vs kişisel kaydın dosya yerleşim testi; Actions test raporu; Unity Test Runner/CI lisans kurulumu riski çözülür veya belgelenmiş alternatif plan hazırlanır.

## 16.2 Kapı geçişi / durdurma koşulu

**Hafta 1 çıkışı yoksa:** Yeni yemek ve görsel ayrıntı ekleme; önce repo/CI, hareket ve Q modeli çalışsın.  
**Hafta 2 çıkışı yoksa:** Yeni canavar, dev yemek, ortam etkinliği yok; önce üç saldırının AI ile tetiklenmesi ve hasarı.  
**Hafta 3 çıkışı yoksa:** Görev/kostüm/alan genişletme yok; önce iki profil ve öğrenmenin gerçek kaydı.  
**Hafta 4:** Yalnız kritik bug, test, build, yayın ve teslim. Her kapıda bir **oynanabilir build** tutulur.

# 17. Teslimden önce yapılacak kabul testleri

## 17.1 Saldırı ve AI kabul sahneleri

- [ ] Yeni `untrained_personal` profilinde Q/ziyaret sayıları sıfırdır; ilk seçimler tek eyleme kitlenmez.
- [ ] Oyun sırasında A1, A2, A3 seçiminin her biri **modelin çıktısı** ile tetiklenir; ayrı animasyon, ses ve gerçek oyuncu aleyhine etki bulunur.
- [ ] `AttackCoordinator` için `if (playerIsEating) ChooseBomb` benzeri kural bulunmaz; eylem seçim testi epsilon=0 ile doğrulanır.
- [ ] Birkaç başarılı/başarısız saldırı sonrası Q değişir, tur biter; yeniden açınca öğrenme korunur.
- [ ] `pretrained_base` dosyası değişmez; `pretrained_personal` oynarken güncellenir; `untrained_personal` bundan etkilenmez.
- [ ] Her iki menü seçeneği aynı 54×3 model sınıfını kullanır; bu seçim README'de belgelenir.
- [ ] Sabit bir senaryoda en az bir davranışta ön eğitimli tercih dağılımı eğitimsize göre farklılaşır; sonuçlar gerçek ölçümle raporlanır.
- [ ] Bomba/mermi/dash için uyarı, hasar, kaçırma ve korunma olayları doğru kapanır.

## 17.2 Oyun / görsel / süre kabul sahneleri

- [ ] Oyuncu başlar: 60 kg, 20 açlık, 100 enerji, 5 kalp; kilo 10 altına düşmez ve üst sınır yoktur.
- [ ] En az üç kilo görünüşü oyuncu tarafından fark edilir; ağırlaşınca yavaşlar ama hareket eder.
- [ ] 7 yemek görsel ve veri olarak farklıdır; hiçbir yemek birden fazla kez ödül vermez.
- [ ] Omuz Atışı, kaçınma, 40 kg Belly Slam ve 80 kg Shockwave çalışır; cooldown ve enerji sınırlaması vardır.
- [ ] Canavar HP azalır, ölür; yeni canavar kısa ara sonrası gelir.
- [ ] Ana menü, pause, devam/yeniden başlat/ana menü, sonuç ekranı çalışır.
- [ ] Pause sırasında süre, açlık, yemek ömrü, saldırı ve model eğitim işlemleri ilerlemez.
- [ ] Oyun süresince aksiyon SFX, arka plan müziği, oyuncu ve canavar animasyonları görünür/duyulur.
- [ ] Windows public build temiz bir makinede açılır; tek oyun turu tamamlanır; yeniden başlatma çalışır.

## 17.3 Yayın ve geçerlilik kabul sahneleri

- [ ] Tek repo ve her iki contributor görünür; main'e doğrudan geliştirme commit'i yoktur.
- [ ] PR, review, feature test kodu ve CI geçmişi değerlendirici tarafından görülebilir.
- [ ] `Assets`/`.meta`/`Packages`/`ProjectSettings` kaynakta vardır; `Library` ve derleme önbelleği repo içinde değildir.
- [ ] README hikâye/oynanış, en az iki gerçek ekran görüntüsü, public oyun linki ve public video linki içerir.
- [ ] 2–5 dakika kamuya açık video oynanışı ve AI modlarını/üç eylemi net gösterecek şekilde hazırlanmıştır.
- [ ] Public itch.io/benzeri oyun sayfası başkalarının erişimine açıktır; build gerçekten indirilebilir/oynanabilir.
- [ ] Ekip tanıtımı içeren görselli LinkedIn gönderisi, GitHub ve public build bağlantılarını içerir; iki kişi etiketlenebilir.
- [ ] **İki ekip üyesi de Ekampüs'e yalnız iki URL gönderir: GitHub ve LinkedIn.** Açıklama, video URL'si, itch URL'si veya üçüncü bağlantı Ekampüs'e eklenmez.

# 18. Kamuya açık video ve demo anlatımı

**Video hedef uzunluğu:** 3–4 dakika (dersin izin verdiği 2–5 dakika içinde). Gerçek oynanış gösterilir; yalnız menü/slayt videosu değildir. Örnek akış:

| Zaman | Görüntü / kanıt |
|---|---|
| 0:00–0:20 | Oyun adı, kısa oynanış ve ekip |
| 0:20–0:55 | Eğitimsiz model seçimi; HUD/yemek/kilo değişimi |
| 0:55–1:50 | A1/A2/A3'ün her birinin gerçek saldırısı, ses ve animasyon |
| 1:50–2:30 | Kaçınma/Belly Slam/Shockwave, kilo etkisi, pause |
| 2:30–3:15 | Model güncelleme sayısı; yeniden açınca dosyanın kalması; ön eğitimli mod |
| 3:15–3:50 | Kısa öğrenme karşılaştırması, sonuç ekranı, itch/GitHub bilgisi |

Örnek zamanlar esnektir. Sahte şekilde kurgulanmış “AI IQ yükseldi” overlay'i kullanılmaz; gerçek `DebugOverlay` sayılarına veya rapora dayanılır. Ses telif hakkı ve kayıt izinleri kontrol edilir.

# 19. README, itch.io, LinkedIn ve Ekampüs sözleşmesi

**README.md zorunlu bölümler:** Oyun adı + tek paragraf hikâye, temel oynanış/tuşlar, iki AI modu ve learning açıklaması, ekip katkıları, en az 2 gerçek oyun içi screenshot (`Docs/Screenshots/*.png`), indirilebilir/oynanabilir **public itch.io linki**, **public video linki**, kuruluma/çalıştırmaya dair kısa not, lisans/asset kredileri, tercihen CI badge. Linklerin tıklanabilirliğini GitHub'ın normal sayfasında gizli oturumda test edin.

**itch.io / benzeri:** Windows build ZIP, oyunun kısa açıklaması, ekran görüntüsü, kontroller, minimum sistem gereksinimi, görünür sürüm numarası; görünürlük **Public**. Public link incognito/başka cihazda test edilir. Bir güncelleme yapılırsa aynı sayfa altında yeni sürüm yayımlanır; farklı ürün sayfasına geçilmez.

**LinkedIn:** Bir ekip üyesi görselli gönderi paylaşır ve diğer üyeyi etiketler. Gönderide takım/oyun özeti, public playable link ve GitHub linki vardır. İkinizin de erişebildiği public gönderi URL'si alınır.

**Ekampüs:** Her iki kişi de **aynı iki URL'yi** ayrı ayrı girer: (1) GitHub repo, (2) LinkedIn gönderi. **Yalnız iki bağlantı, başka açıklama metni veya üçüncü link yok.** Video ve itch bağlantıları zaten README'de bulunur.

**Geçersiz gönderim riski:** İstenilen yayın, video, README, LinkedIn, repo veya bireysel gönderim maddelerinden birinin eksikliği değerlendirme dışı kalmaya yol açabilir. Bu nedenle son gün teknik geliştirme değil, teslim doğrulama günüdür.

# 20. Tasarım ve teslim riskleri — baştan çözüm

| Risk | Belirti | Önleyici karar |
|---|---|---|
| 3. aksiyon sırf hareket sayılır | Dash yalnız translate ile yapılır | Ayrı A3 hasarlı hitbox/telegraph/animasyon; mümkünse ilk hafta hocaya kanıt göster |
| AI kararları gizlice koşul tabanlı | Canavar kodunda `if(distance) bomb` | `SelectAction` tek karar girişi, model testleri, PR kontrolü |
| Pretrained gerçekte eğitilmemiş | Elle Q sayıları yazılmış | Gerçek saldırı verisiyle eğitim ve değerlendirme kaydı |
| Model hiç farklılaşmıyor | Her durum seyrek, Q aynı | 54 durum ve öğrenilmiş global prior; gerçek test senaryolarını tekrarla |
| Eğitimsiz, ön eğitimliyi eziyor | Tek `model.json` kullanımı | Üç ayrı dosya ve salt-okunur base testi |
| CI son hafta çalışmıyor | Unity lisans/secrets sorunu | Gün 1–3'te çalışan saf C# Actions; Unity runner kurulumunu erken dene |
| Unity sahne merge çatışması | İki kişi aynı Gameplay.unity değiştiriyor | Sahne sahibi A, B prefab ve script PR'ları |
| Kilo sadece sayı oluyor | HUD büyüyor ama karakter aynı | En az üç görsel form ve hareket değişimi P0 |
| Aşırı kapsam | 22 yemek/5 alan/mağaza deneniyor | P0 → P1 → P2 sıralaması, P2 ders sonrası |
| Son gün build/yayın yetişmiyor | İlk build Gün 27 | Her hafta oynanabilir build; Gün 22'de public yayın denemesi |
| Telifli ses/görsel sorunu | Kaynağı belirsiz asset | Ekip üretimi veya açık uygun lisans; Credits.md |
| Tek kişi göndermeyi unutuyor | Sadece bir Ekampüs kaydı | Son checklist iki kişi tarafından ayrı işaretlenir |

# 21. P0 tamamlandıktan sonra ana GDD v1.2'ye geri büyüme

Ders sürümünü teslim ettikten sonra **aynı GitHub reposu, aynı Unity projesi ve aynı kayıtlardan** devam edilir. Aşağıdaki genişlemeler `v1.2` ana GDD'nin sırasını takip eder:

1. **İçerik genişlemesi:** Kalan 15 yemeği `FoodDefinition` olarak ekle; tüm 22'lik tablo ve beş dev ziyafeti aç. P1'deki Dev İskender varsa üstüne inşa et.
2. **Arena genişlemesi:** Merkez alana Büyük Açık Büfe'nin diğer bölgelerini, tezgâh, fizik etkileşim, dönemsel tehlike ve festival zirvelerini ekle.
3. **Düşman çeşitliliği:** Aynı Q-Learning eylem sözleşmesi üzerinden Hızbaz, Tombik Muhafız, Şefbaşı varyantlarını ve ortak Q paylaşımını aç. Düşman sayısı ve koordinasyon ayrıca test edilir.
4. **Yemek rekabeti:** EnemyFoodInteraction ile işaretli lokma çalma ve geri alma; modelin yalnız saldırı seçimini öğrendiği gerçeği korunur.
5. **Ekonomiler ve ilerleme:** Şefin Teklifi tur yükseltmeleri, rekorlar/başarımlar, yalnız kozmetik kalıcı mağaza.
6. **Görsel/işitsel cilâ:** Kilo katmanları 120/220/320/600+, gelişmiş göbek fiziği, yeni animasyonlar, şölen sesleri, performans/erişilebilirlik.
7. **AI iyileştirmesi:** 54×3 modelin ölçümlerini koru; yalnız veriyle gerekçelenirse daha zengin gözlemler/model sürümü ekle. Eski profili sessizce farklı şemaya yükleme; açık versiyon yükseltme/migrasyon uygula.

**Kesin kırmızı çizgi:** Ders için yapılan kısa yol, tam oyunda atılacak bağımsız prototip kodu olmamalı. Veri sınıfları/ID'ler ve save sözleşmesi korunur; dekoratif placeholder mesh, ses ve animasyonların sonradan değiştirilmesi normaldir. P0 içerik azlığı, ana oyun vizyonundan vazgeçmek anlamına gelmez.

# 22. Onay ve geliştirmeye başlama şartı

**Bu belgenin kapsam onayı şu anlamdadır:** Ekibin dört haftada yapacağı ilk playable build açıkça tanımlıdır; rubriğin her maddesi bir özelliğe, bir teste ve bir teslim kanıtına bağlıdır; ana GDD v1.2 tek uzun vadeli ürün referansı olarak kalır.

**Henüz doğrulanmamış unsurlar:** Öğrenmenin farklı oyuncularda nicel başarısı; Unity'de kilo/ivme ve saldırı uyarısı dengesi; değerlendirme komisyonunun A3'e vereceği nihai yorum; ekibin makinesindeki Unity CI lisans kurulumu; gerçek build'in halka açık sayfada sorunsuz açılması. Bunlar gizlenmez, ilk 3 hafta aktif olarak test edilir.

**Başlangıç için karar:** İlk gün Unity projesini ve repo/CI'yı kurun; Kişi A oyuncu ve yemek altyapısını, Kişi B Q-Learning ve saldırı altyapısını PR'larla geliştirmeye başlasın. Tam oyun GDD v1.2 korunur. **Hedef aynı oyunun önce ders teslimine uygun sağlam çekirdeği, ardından tam sürümüdür.**

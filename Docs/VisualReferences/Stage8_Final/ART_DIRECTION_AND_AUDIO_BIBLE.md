# DON'T FEED THE BEAST — Aşama 8 Sanat ve Ses Üretim Paketi

**Sürüm:** FINAL v3 — 4 Aralık 2026\
**Durum:** 1–10 tasarım kararları ve Şef ikinci karakter konsepti kullanıcı tarafından ONAYLI. Aşama 8 uygulamasına başlama onayı ayrı gereklidir.\
**Proje:** `C:\Projects\DontFeedTheBeast`\
**Issue:** https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27

> Bu **nihai ONAYLI SANAT REFERANSI** paketi; geliştirme açısından **planlama ve referans** içindir. Tek başına Issue sahipliği, branch oluşturma, kod değiştirme, yayın veya Aşama 8'e başlama yetkisi vermez. Mevcut GDD v1.0 P0, GDD v1.2, AGENTS.md ve ekip iş akışı bağlayıcıdır. Onaylanan konsept görselleri **3D model, rig, animasyon, oynanabilir Unity sahnesi veya gerçek ses dosyası değildir**.

## 0. Referansların kesinlik düzeyi

| Dosya | Durum | Kullanım |
|---|---|---|
| `References/01_Chef_Final_APPROVED.png` | **NİHAİ KONSEPT ONAYLI** | Kullanıcı iki tasarım arasından ikinci Şef tasarımını seçti; yüz, kıyafet, kilo checkpoint ve pozları için öncelikli görsel referans. Görseldeki büyüme geçişleri yine kesintisiz uygulanır. |
| `References/03_Lokmaci_Hybrid_APPROVED.png` | ONAYLI TEMEL YÖN | Hibrit Lokmacı; aşağıdaki mor ağırlık, omuz/kulak düzeltmeleri **resimde henüz tam uygulanmış değil**. |
| `References/04_Coliseum_APPROVED.png` | ONAYLI GÖRSEL | Arena mimarisi, kamera, zemin, dekor ve ışık. |
| `References/05_Animation_VFX_APPROVED.png` | ONAYLI SANAT DİLİ | Animasyon ve VFX tasarım referansı; gerçek oynanış davranışına uyarlanır. |
| `References/06_Food_Style_ONLY_VALUES_INVALID.png` | GÖRSEL TARZ ONAYLI, SAYILAR GEÇERSİZ | Sadece yemek çizimlerini kullan. **Üzerindeki puan/kg/enerji sayıları hatalı ve kullanılamaz.** |


### Kullanıcı tarafından kesinleştirilen Şef görseli (FINAL v3)

**Nihai referans:** `References/01_Chef_Final_APPROVED.png`. Kullanıcı, 4 Aralık 2026'da iki Şef konseptinden **ikinciyi** seçmiştir. İlk seçenek **reddedilmemiş olsa da seçilmemiştir** ve nihai üretim paketine alternatif/karşıt referans olarak konulmamıştır. Önceki v2 sürümünde yer alan iki `PROPOSED` Şef görseli v3'ten kaldırılmıştır. Şefin kıyafetinin kırmızı/beyaz/siyah renk dengesi, bıyığı, yüzü, sekiz kilosu ve güçlü silueti bu tek sayfaya dayanacaktır. Son kilo noktaları birer *sanat checkpoint'i* olup ayrı prefab ya da anlık eşik değişikliği değildir.

**Onaylı diğer görseller:** `03_Lokmaci_Hybrid_APPROVED.png` (not: morun baskınlığı, daha küçük kulak ve güçlü omuz için metindeki son revizyonlar resme göre önceliklidir), `04_Coliseum_APPROVED.png`, `05_Animation_VFX_APPROVED.png`, `07_UI_UX_Menu_HUD_APPROVED.png`. `06_Food_Style_ONLY_VALUES_INVALID.png` yalnız çizim estetiği için onaylıdır: sayısal verileri kullanma.

## 1/8 Genel sanat kimliği — ONAYLI

**%60** yüksek kaliteli ve detaylı stilize çizgi film 3D + **%25** yumuşak/sevimli/komik karakter dili + **%15** güçlü aksiyon vurgusu. Sıcak, canlı ve tutarlı palet; karakter siluetleri izometrik kameradan okunabilir. Eğlenceli yemek festivali; korku ya da hipergerçekçilik değil. Tekstil, deri, yiyecek, taş ve efektlerin görsel tutarlılığı sağlanacak. Gereksiz aşırı parıltı ve görsel karmaşadan kaçınılacak.

## 2/8 Şef ana karakteri — TASARIM VE İKİNCİ GÖRSEL KONSEPT ONAYLI

Ana tip **%70 karakterli/komik profesyonel şef + %30 sevimli klasik şef**. Erkek, orta boylu ve hafif karikatürize oranlar; büyükçe kafa, hafif büyük el/ayak, belirgin gövde. Kırmızı şef ceketi; beyaz yüksek şef şapkası; siyah pantolon ve koyu ayakkabı; beyaz detay, siyah kemer/önlük bağı. Belirgin kaşlar, biraz büyük burun, küçük sade komik bıyık. Sempatik, iştahlı, gerektiğinde panikleyen ama korkak olmayan; güçlü ve hantal da olabilen maskot. Başlangıç kilosu **60 kg** ve hafif göbekli siluet. Görsel çizimler karakteri 20 kg'da çok ince gösterebilir; bu bir sanat kılavuzudur, otomatik ölçü değildir.

Önerilen temel klip hedefi: Idle, Walk, Run, Eat, Hit, Death, Shoulder Charge, Belly Slam, Shockwave. Ders P0 minimumlarına öncelik ver. Çarpışma/hareket/controller GDD uyumunu koru.

## 3/8 Kilo dönüşümü — ONAYLI VE KRİTİK

**OYUN SINIFI / YETENEK EŞİĞİ AYRIDIR; GÖRÜNÜŞ KESİNTİSİZDİR.** Aynı yetenek aralığındaki 20 ve 40 kg şef gözle görülür derecede farklı olacak. 39.9→40.0 kg geçişinde mesh/siluet patlaması veya anlık model değişimi olmayacak. Ondalıklı değerler desteklenecek. Sekiz görsel kontrol noktası: **20, 40, 60, 80, 120, 220, 320, 500 kg**. Bunlar ayrı oyuncu karakterleri ya da yeni yetenek eşikleri değildir. 500+ ve 1000 kg'da artış devam eder, ilerleyen ağırlıklarda görsel büyüme hızı azalır.

Şiddet: düşük/orta kiloda kontrollü, **220+ kg civarında daha komik/abartılı**; geçiş her zaman kademeli. Değişen bölgeler: en çok karın, bel, yanak, gövde; orta düzey kol, kalça, üst bacak; az alt bacak, önkol, boyun; eller, ayaklar, şapka çok az/sabit. Yüz kimliği (kaş, burun, bıyık) korunsun. Ceket esneyip otursun; kemer/önlük ilişkisi düzgün olsun; kıyafet delinmesin ve mesh iç içe geçmesin. Hareket gittikçe ağır/hantal ama kontrol edilebilir; `CharacterController` ve kök çarpışma şekli görsel hacimden ayrı. Gereken yerde Blender Shape Keys → Unity Blend Shapes, rig, düzeltici shape ve sınırlı prosedürel hareket kullanılabilir. Yakın/köşe açılarında clipping, ayak temasları, kamera ve performans kontrol edilsin.

## 4/8 Lokmacı — ONAYLI HİBRİT YÖN

**%75 güçlü arena canavarı + %25 sevimli yaramaz**. Mor ana renk, turkuaz kol/sırt/yan vurgu, krem yüz/göbek, turuncu saç, altın belirgin boynuzlar. Son onay: ilk mor konseptin **geniş omuzları/güçlü kolları** korunacak; hibrit konseptin **kulakları bir miktar küçültülecek**, boynuzları belirginleşecek; mor baskın kalacak, turkuaz daha sınırlı kullanılacak. Kısa kuyruk, sade festival kemeri/bileklikleri. Kalın kaş, kurnaz sırıtma, hafif sivri dişler. Kişilik **%70 kurnaz/kendini beğenmiş + %30 sakar**, üç saldırı belirgin siluet pozlarına sahip.

Lokmacı klipleri: Idle, Move, A1 Projectile (tek kol hazırlık/fırlatma), A2 Bomb (iki elle hazırlık), A3 Windup/Charge (tüm gövde, yere basış/hücum), Hit, Death. AI Q-Learning saldırı seçimi ve hasar/hitbox zamanları korunacak; animasyon hasarın uygulanmasını geciktirmeyecek.

## 5/8 Arena / kolezyum — ONAYLI GÖRSEL

**%80 güneşli festival + %20 büyülü detay**. Zemin **%75 açık kumtaşı büyük plakalar + %25 düşük kontrastlı festival mozaikleri**. Merkezde büyük ama düşük kontrastlı yemek arması; dışta dekoratif halkalar. İki/üç kat büyük taş tribün, kemerler, stilize seyirci kalabalığı; yakında düşük poligonlu 3D, uzakta ucuz temsiller. Kırmızı-altın bayraklar/flamalar, yemek tezgâhları, kasalar, fıçılar, büyük altın çatal-kaşık giriş heykeli. Küçük mor/magenta büyülü vurgu ışıkları; ana ışık **%85 sıcak öğleden sonra güneşi + %15 büyülü vurgu**. Oynanabilir merkez temiz; dekorlar kamera, yemeğe erişim, saldırı telegraph, AI veya çarpışmayı engellemesin. Mevcut arena aynı ürün/sahne; sıfırdan yeni bölge açma.

Başlangıç paleti: kumtaşı `#E6C89B`, terracotta `#BC7455`, festival kırmızısı `#A83E4B`, altın `#E9B84B`, büyülü mor `#6F559B`. Bunlar referanstır, Unity ışığında yeniden ayarlanabilir.

## 6/8 Yedi yemek + bilgi UX — ONAYLI

Stil: iştah açıcı, yüksek kaliteli, yumuşak hatlı ve tanınabilir 3D. **Yemekler yüz/kol/bacak taşıyan karakterlere dönüşmeyecek.** Ekmek, salata, mercimek çorbası, hamburger, pizza, Adana kebap, İskender kebap; Türk yemeklerinin bileşenleri ayırt edilebilir. Zeminde küçük süzülme/hafif vurgu ve gölge, kısa toplama efekti. Mevcut 7 FoodDefinition veri ve mekanikleri korunur.

**GERÇEK ders GDD v1.0 §7.1 başlangıç değerleri** (oyun içi ScriptableObject güncelliği uygulanırken ayrıca doğrulanmalı):

| Yemek | Puan | Kilo+ | Açlık− | Enerji | Nadirlik |
|---|---:|---:|---:|---:|---|
| Ekmek | 10 | 1,8 kg | 11 | 0 | Yaygın |
| Salata | 20 | 0,4 kg | 22 | +3 | Yaygın |
| Mercimek çorbası | 40 | 1,2 kg | 26 | +2 | Orta |
| Hamburger | 65 | 5,5 kg | 27 | 0 | Orta |
| Pizza | 75 | 7,0 kg | 31 | −2 | Orta |
| Adana kebap | 75 | 5,0 kg | 32 | +6 | Nadir |
| İskender kebap | 95 | 7,0 kg | 38 | +3 | Nadir |

**UX onay:** Ana menüden ve Pause menüsünden isteğe bağlı **Yemek Rehberi** (yedi değer tablosu); ilk oyunda kısa ve atlanabilir tanıtım; yemek alınırken ~1,5–2 sn kısa ve örtüşmeyen puan/kg/açlık/enerji bildirimi. Bilgiler sabit görsele gömülmeyecek; tek veri kaynağı `FoodDefinition` olacak. Reel stat artışı kapasiteye takılıyorsa 'tanım değeri' ve 'uygulanan net değişim' ayrımı tutarlı yapılacak. Menü/rehber UI işi ders P0 teslimini geciktirmeyecek; iş akışı kapsamına göre konumlandırılacak.

**DİKKAT:** `06_Food_Style_ONLY_VALUES_INVALID.png` içindeki örnek puan/kg/enerji rakamları **tamamen geçersiz**. Yalnız yemeklerin 3D görünümünü referans al.

## 7/8 Animasyon, VFX, HUD ve kamera — ONAYLI

Animasyon dili **%50 akıcı + %35 komik + %15 güçlü aksiyon**. Göbek/gövde kademeli gecikme ve sınırlı squash/stretch: düşük kiloda az, 120+ hissedilir, 220+ daha eğlenceli ama kontrollü. VFX dili **%45 çizgi film + %20 büyülü + %35 fiziksel**. Omuz Atışı hız izi/temas; Belly Slam tok darbe/göbek/toz; Shockwave açılan halka/zemin; Dodge kısa iz; Lokmacı A1 mermi izi; A2 okunabilir zemin uyarısı/patlama; A3 yön/şiddetli hücum; yemek kısa pickup parıltısı; hasar geri bildirimi. Tehlike alanlarını asla gizleme. Hafif/kısa **kapatılabilir** kamera tepkisi; izometrik kadraj ve input korunur. Yetenek açılma HUD bildirimi kısa, temiz, ekran merkezini kaplamaz. Mevcut cooldown, ses, can ve kilo göstergeleri korunur.

## 8/8 Ses ve müzik kimliği — ONAYLI

Ses paleti **%40 komik çizgi film + %35 tok aksiyon + %25 festival/arcade**. Oyun müziği **%55 neşeli yemek festivali + %35 arena mücadele + %10 fantastik vurgu**. Kilo arttıkça ayak, efor ve Belly Slam ton/katmanları **kesintisiz** derinleşir; sıkıcı tekrara ve işitsel yorgunluğa izin verme. Lokmacı homurtuları seyrek; A1/A2/A3 farklı telegraph, ses ve isabet kimlikleri. Menü klik, yemek pickup/çiğneme, hit, dodge, oyuncu yetenekleri, enemy hit/death, game over ve rekor sesleri. Döngüsel oyun müziği; gerekirse özgün kısa menü/game over müziği. Genel/Müzik/Efekt ayarları ve Pause/Resume davranışı korunur; kritik saldırı uyarıları müziğin üstünden okunur. Özgün Python sentezi/katmanlama ve ticari oyuna uygun izinli kaynaklar kullanılabilir. Sesler gerçek WAV/OGG olarak üretilip Unity olaylarına bağlanmalı; bu paket henüz gerçek audio asset içermiyor.

## Dış kaynak kullanım ve lisans protokolü

Kullanıcı, ücret ödemeden ve lisans koşulları izin veriyorsa internetteki materyal, 3D asset, rig, animasyon, VFX, SFX, müzik kaynaklarını kullanmaya prensipte izin verdi. Öncelik CC0 veya uyumlu ticari lisanslar. CC BY kullanılıyorsa yazar ve atıf bilgisi korunur. CC BY-NC, lisansı belirsiz, çalıntı veya varlık paketinin yeniden dağıtılmasına izin vermeyen yanlış kullanım yasak. Mixamo, Unity Asset Store vb. kaynaklar için kendi ilgili lisans koşullarına uy. Rastgele EXE/kurulum çalıştırma; ücretli hizmet veya riskli dış hesap eylemi için ayrı izin al. `ASSET_LICENSES_TEMPLATE.csv` dosyasını doldur. Bu paketteki **AI-konsept görselleri**, sıfırdan tasarlanan özgün oyun görselleri için yönlendirmedir; doğrudan mesh veya oyun içi texture sayılmaz.

## Kabul kapıları / Codex'e uygulanabilir görev stratejisi

- **Kapı 0:** Kullanıcı açık başlangıç onayı ve Issue #27 sahipliği/ekip protokolü; mevcut sekiz yerel fark, AI kişisel profilleri, paket Q model, stash, yedekler korunur. Ana `main`'e doğrudan yazma.
- **Kapı 1:** Blender MCP doğrudan erişim; ilk karakter rig + tek kısa klip; `.blend` → FBX → Unity test sahnesi. Ölçek, yön, clip, root, weight skin, animasyon ve kamera görüntüsü doğrulanır.
- **Kapı 2:** Kullanıcı tarafından onaylanan ikinci Şef konseptine göre 8 kilo checkpoint, kesintisiz morph/idle/walk/run, kıyafet/çarpışma, animasyon ve 3D Game View kalitesinin karşılaştırmalı kontrolü. Yeni 3D yorumlar referansa sadık olmalı; önemli sanat sapmaları kullanıcıya bildirilir.
- **Kapı 3:** Lokmacı hibrit görünümü, doğrudan A1/A2/A3 bağları; gerçek hitbox/AI değişmez.
- **Kapı 4:** Yemek görünümü ve UI, VFX/SFX/müzik olay entegrasyonları; dış varlık lisans envanteri.
- **Kapı 5:** PlayMode hedefli testler, Game View görsel/işitsel kabul, kıyafet clipping, kaynaklar/AI profilleri, müzik loop, Pause ve FPS/performans. PR ve bağımsız ekip incelemesi. Aşama 9'a geçme.

## Codex için kısa başlangıç notu

**Önce paket ve orijinal repo/GDD reflerini oku; kullanıcıdan açık Aşama 8 başlama yetkisi gelmediyse sadece planı kontrol et.** Onaydan sonra kendi tercih ettiğin geri alınabilir Blender MCP / bpy / Unity Editor automation / Python / CLI yöntemlerini kullan. Bu paket oyun içi ses, rig, FBX, Unity prefabi veya kod içermez: bunlar geliştirilecek teslimlerdir. Hedef kalite konseptlerle kıyaslanacak ama resimlerin birebir 3D çıktısı garanti değildir.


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

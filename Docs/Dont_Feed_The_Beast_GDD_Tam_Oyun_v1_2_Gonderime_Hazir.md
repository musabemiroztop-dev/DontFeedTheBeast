# DON'T FEED THE BEAST
## TAM OYUN GDD — GÖNDERİME HAZIR TASARIM REFERANSI v1.2

**Belge tarihi:** 19 Kasım 2026 · **Belge durumu:** Tam oyun için ekipçe paylaşılabilir TASARIM REFERANSI. Mekanik kararlar belirli; sayısal denge ve eğlence prototipte doğrulanacaktır.  
**Tür:** 3D izometrik arcade / aksiyon / sonsuz hayatta kalma / hafif roguelite  
**Platform:** Windows PC (öncelikli), çevrimdışı; itch.io odaklı dağıtım  
**Motor önerisi:** Unity 6.3 LTS, Universal Render Pipeline; proje başladığında kesin editör patch'i ekibin iki bilgisayarında aynı seçilecek.  
**Oyuncu sayısı:** Tek oyunculu · **Kamera:** Açılı üstten 3D / izometrik  
**Çalışma adı:** *DON'T FEED THE BEAST*. Ad ve marka benzerliği kamuya açık yayından önce ayrıca doğrulanacak.  
**Amaç:** Bir aylık ders ödevinin kesilmiş listesi değil, **tamamlanmış oyunun uygulanabilir tasarım hedefi**. Ders projesi kapsamı GDD onayından sonra ayrı hazırlanacaktır.

> **Oyun vaadi:** “Ye, büyü, dönüş ve hayatta kal. Sen festivalde yemeklerin peşinden koşarken rakibin hangi saldırının sende işe yaradığını öğreniyor. Ama yiyecekleri kaptırma!”

**Tasarımın üç omurgası:** (1) Gözle görülür kilo ve fizik komedisi; (2) risk/ödül ve beslenme kararı; (3) yerel, kalıcı biçimde öğrenen ve adil oynayan canavar. Diğer bütün sistemler bu üçünü güçlendirir.

**Bu sürümün değişiklikleri:** v1.1 ayrıntılı denetiminde altı kritik boşluk kapatıldı: hafif kiloda saldırısız kalma, yetenek eşiklerinin belirsizliği, dev ziyafet ödülleri, normal lokma/kombo zamanlaması, AI durumunun gerçekten öğrenilebilir olması ve görevlerin tur süresiyle uyumu. Başlangıç modu ve yeniden başlatma kuralları da netleştirildi. Sürüm farkları: Bölüm 39. Tasarımın gerçek eğlencesi oyun testi olmadan “garanti mükemmel” ilan edilmez.

---

## İçindekiler

| Tasarım ve oynanış (1–10) | Düşman, dünya ve ilerleme (11–20) |
|---|---|
| 1. Oyun kimliği | 11. Canavar kadrosu |
| 2. Hedef deneyim | 12. Üç AI saldırısı |
| 3. Dünya ve ton | 13. Öğrenen AI mimarisi |
| 4. Oynanış çekirdeği | 14. Dünya zorluğu ve ritim |
| 5. Tur ve model profilleri | 15. Arena ve etkinlikler |
| 6. Kilo ve fizik | 16. Skor ve combo |
| 7. Kaynaklar | 17. Tur yükseltmeleri |
| 8. Yemek sistemi | 18. Kozmetik ilerleme |
| 9. Özel tüketilebilirler | 19. Görevler ve istatistik |
| 10. Yetenekler ve savaş | 20. Arayüz ve HUD |

| Kontrol, üretim ve denge (21–30) | Vizyon doğrulama (31–40) |
|---|---|
| 21. Kontroller | 31. Kilitlenmiş kararlar |
| 22. Animasyon ve göbek fiziği | 32. Denge değişkenleri |
| 23. Yemek VFX | 33. Ders sürümü ayrımı |
| 24. Ses ve müzik | 34. Oynanış sahneleri |
| 25. Sanat ve kamera | 35. Tekrar oynanabilirlik |
| 26. Öğretici ve erişilebilirlik | 36. Üretim kalitesi |
| 27. Unity mimarisi | 37. Denge deneyleri |
| 28. Adalet ve anti-farm | 38. Tasarım riskleri |
| 29. Kabul kriterleri | 39. v1.0 → v1.2 farkları |
| 30. Tam içerik envanteri | 40. Çelişki denetimi |

---
# 1. Yönetici özeti ve oyun kimliği

Oyuncu, büyük ve sınırları belirli bir yemek arenasında dolaşan sevimli, komik, sürekli acıkan bir karakteri yönetir. Yiyecek toplamak puan kazandırır ve açlığı azaltır; fakat kilo kazandırır. Kilo büyüdükçe karakterin göbeği, kolları, bacakları, çarpışma hissi, yürüyüşü, dönüşleri, yemek yeme animasyonları ve çıkardığı sesler değişir. Hafifken çevik, ağırken güçlüdür. Aşırı kilo, düşük enerji, açlık ve saldırgan canavarlar birlikte anlık taktikler üretir.

Arenadaki canavar(lar) yalnızca oyuncuyu kovalayan basit düşmanlar değildir. Üç farklı saldırı arasından seçim yapan, çevrim içi öğrenen **ortak bir Q-Learning modeli** kullanırlar. Oyuncunun hareket/kaçınma zamanlaması, yeme davranışı, mesafesi ve ağırlık kategorisi saldırıların sonucunu etkiler. Yön/rota istatistikleri ileride ölçülebilir ancak modelin kararında kullanılmıyorsa yön öğrenme iddiası yapılmaz. Model öğrenmeyi oyunlar arasında saklar. Oyuncu, eğitimsiz ve önceden eğitilmiş model deneyimlerini aynı menüden karşılaştırabilir.

**Ayırt edici üç sütun:**

1. **Yaşayan kilo/fizik komedisi:** Kilo sadece HUD sayısı değil, görülen ve hissedilen bir dönüşüm.
2. **Karar gerektiren yemek ekonomisi:** Her lokma puan, açlık, kilo, enerji, tüketme süresi ve risk arasında seçimdir.
3. **Hatırlayan rakip:** Canavar saldırıları sabit senaryolardan değil, oyun boyunca güncellenen yerel öğrenme modelinden seçilir.

**Tasarım ilkeleri:** Anlaşılır tehdit, komik geri bildirim, kısa ve hızlı tekrar oynama döngüsü, adil öğrenen AI, tek oturumda hissedilen gelişim, kozmetiklerin oynanış avantajı vermemesi. Oyun komiktir; oyuncunun bedenini aşağılayan değil, çizgi-film fiziğinin abartısını seven bir üsluba sahiptir.

# 2. Hedef deneyim ve oyuncu profili

**Hedef kitle:** Kısa ve tekrar oynanabilir arcade oyunlarını, yüksek skor kovalamayı, fizik komedisini, değişen karakter görünüşünü ve öğrenen düşman fikrini seven PC oyuncuları.

**Beklenen deneyim:** İlk 20 saniyede yemek toplayıp kilo artışını görme; ilk 90 saniyede açlık ve enerji ikilemini anlama; ilk birkaç dakikada farklı yemek ve özel hareketleri deneyimleme; ilerleyen sürede canavarın kaçış alışkanlıklarına karşı daha etkili davranmaya başladığını sezme. Bir tur bittikten sonra “bu sefer farklı beslenip farklı rota deneyelim” düşüncesiyle yeniden oynama.

**Oturum tipi:** Sonsuz hayatta kalma; standart, orta deneyimli oyuncu için bir seansın yaklaşık 8–18 dakika sürmesi hedeflenir. Bu bir süre sınırı değildir: iyi oyuncu daha uzun süre hayatta kalabilir. İlk öğrenme sürecinde daha kısa turlar normaldir.

**Oyuncu fantezisi:** İnce, çevik bir yiyiciden sarsıntılı adımlar atan devasa ama güçlü bir yemek savaşçısına dönüşmek; sonunda dev İskender tabağını komik bir ritüelle mideye indirmek; bunun karşılığında çevikliği feda edip canavarları tek hamlede dağıtmak.

# 3. Tema, dünya, hikâye ve ton

## 3.1 Kurgu

Yılın en büyük yemek festivali, türlü yemeklerin bitmek bilmediği **Büyük Açık Büfe** arenasında düzenlenir. Kahramanımız “bir tabak daha” demekten vazgeçmeyen yuvarlak bir çizgi-film karakteridir. Festivalin çevresinde dolaşan yaramaz **Lokmacanavarlar** yalnızca yemeği çalmakla kalmaz; oyuncunun hangi savaş davranışlarını tekrar ettiğini de deneme sonuçlarından öğrenir. Her başarısız hücumdan sonra taktiklerini geliştirirler. Oyuncu daha iyi beslendikçe güçlenir; rakip ise davranışlardan ders çıkarır.

Oyunun adı iki anlam taşır: Oyuncu sürekli yediği için kendini dev bir “canavara” dönüştürür; aynı zamanda aynı kaçış hareketlerini tekrarlayarak öğrenen rakibi bilgiyle “besler”.

## 3.2 Anlatım yaklaşımı

Uzun sinematik veya diyalog yoktur. Açılışta 10–15 saniyelik eğlenceli animasyon, kısa ekran yazıları, görsel tabelalar, canavar mimikleri, festival spikeri ve başarı cümleleriyle hikâye aktarılır. Asıl anlatı oyuncunun tur içinde yarattığı absürt durumlardan doğar.

## 3.3 Sanatsal ton

Renkli, neşeli, hafif absürt, çizgi-film slapstick. Kan/gore yok. Yiyecekler iştah açıcı biçimde stilize edilir. Komedi, göbek dalgalanması, ufak sendeleme, zemini sarsan iniş, kocaman yemeği iki lokmada bitirme ve telaşlı canavar tepkileriyle kurulur.

# 4. Oynanış çekirdeği: üç karar, üç zaman ölçeği

**Oyunun başarılı olması için oyuncunun tekrar tekrar verdiği üç anlamlı karar vardır:** (A) *Hangi yemeği, hangi bedelle alacağım?* (B) *Kilo avantajımı mı, hareket avantajımı mı büyüteceğim?* (C) *Bu canavarın saldırısına karşı kaçacak mıyım, onu savuşturup yemeği mi koruyacağım?* Bu kararları değiştirmeyen yeni içerik çekirdek sisteme eklenmez; görev, kostüm veya VFX olarak kalır.

**10–20 saniyelik mikro döngü:** Yemek/tehlike gör → rotayı seç → yemeği kap veya rakibi uzaklaştır → puan/kilo/açlık/enerji geri bildirimini gör → bir sonraki fırsata yönel. Tek bir yiyecek toplamak küçük ve hızlı bir tatmin olmalıdır. Her lokmada uzun animasyonla oyuncuyu durdurmayız.

**2–4 dakikalık orta döngü:** Kilo eşiği/yetenek değişir → yeni bölge etkinliği ortaya çıkar → oyuncu mevcut beslenme stratejisini yeniden değerlendirir → sınırlı yükseltme seçer veya mini-boss/ziyafet olayına girer.

**Turdan tura büyük döngü:** Rekor/başarım/kozmetik biriktir; aynı arenada farklı ağırlık stratejisiyle yeniden oyna; canavar modeli bu arada saldırı tercihlerini kendi kayıt profilinde güncellemeye devam eder. Meta ilerleme oynanış istatistiği satın almaz.

**İlk tur hedef sahne akışı (yönlendirici, zorunlu senaryo değil):** İlk 15 saniyede birkaç yemek ve ilk kilo animasyonu; 30–60 saniyede yaklaşan temel canavarın ilk okunur saldırısı; 1–2 dakikada en az bir strateji değişikliği; 3–5 dakikada ilk güçlü bölge etkinliği veya özel ziyafet; 6–9 dakikada ilk Şefbaşı gösterisi; sonraki turlarda oyuncunun farklı rota ve beden ağırlıklarıyla yeni sonuçlar görmesi. Oyunun başlaması için açılış filmi izlemek şart değildir; atlanabilir.

**Kaybetme nedeni okunur olmalı:** Öldüğünde sonuç ekranı *son hasar nedeni + önemli kaynak durumu + kısa bir taktik ipucu* gösterebilir; AI bilinçli niyet sahibiymiş gibi sahte açıklamalar vermez. Ölmek, 'neden kaybettim?' sorusuna yanıt taşımalıdır.

**Oynamanın asıl ödülü:** Yanlışlıkla komik bir dev tabağa atlamak, yeni kilo formunda göbeğin komik tepki vermesi, son saniye kaçış, canavarın çaldığı yemeği geri kapmak, nadir lokmayı tehlikenin içinden çekip çıkarmak. Sistemler bu anları üretmek için var; salt özellik sayısını artırmak için değil.

# 5. Oyun akışı, oturum biçimi ve modeller

**Tek ana mod:** Sınırları belli, kalıcı yerleşimli büyük arenada **Endless Survival**. Zorunlu bölüm atlama, hikâye finali, zorunlu oyun sonu boss'u yok. Standart oyuncu için tasarım hedefi 8–18 dakikalık tur; ustalar çok daha uzun yaşayabilir. Bu yalnızca hedef, oyuna zaman sınırı konmaz.

**Bir tur:** Menüde model başlangıç profili seçilir; **tam sürümün ilk yayımlanacak kural seti Standart'tır** (Rahat/Kaos ayrı ürün kararıdır, mevcut ana sürümde seçilmez) → kısa oyun giriş ekranı → oyuncu 60 kg, 20 açlık, 100 enerji, 5 kalple başlar → canlı yemek/tehlike döngüsü → etkinlik ve seçime bağlı yükseltmeler → HP sıfırlanırsa sonuç ve kayıt → yeniden dene/menü. Devam kaydı zorunlu ana özellik değildir; eksik turda oyundan çıkmak sonucu geçersiz kılabilir, fakat kalıcı para ve AI geçmişi güvenli anlarda diske yazılır.

**Model başlangıç profilleri (her ikisi de öğrenir):**

- **Sıfırdan Gelişen / Eğitimsiz başlangıç:** İlk kurulumda boş Q-değerleri ve yüksek keşif; oynadıkça `untrained_personal` dosyasına öğrenir. İkinci turda artık tam anlamıyla 'eğitimsiz' değildir. Menü öğrenme sayacını gösterir. Kullanıcı açık onayla yalnız bu kaydı sıfırlayabilir.
- **Önceden Eğitilmiş başlangıç:** Aynı Q-Learning sınıfı ve durum/eylem şemasının önceden eğitilmiş `pretrained_base` anlık görüntüsüyle başlar. Oyuncuyla öğrendikleri `pretrained_personal` dosyasına gider; paket içindeki temel dosya asla değişmez. Kişisel uyarlama ayrıca sıfırlanabilir.
- **Eğitim alanı:** Düşük riskli kontrolleri öğretir; normal tur rekorunu veya canlı AI eğitim profillerini değiştirmez. Teste ayrılmış profil yalnız geliştirici araçlarında bulunur.

**Adalet ve karşılaştırılabilirlik:** İlk yayımlanacak tam sürümde yalnız **Standart kural seti** vardır; kullanıcı profil seçer, dünya zorluğu tek kalibrasyona sahiptir. Gelecekte Rahat/Kaos gibi modlar tasarlanırsa AI dosyaları ve rekorları ayrı tutulmalıdır. Aynı kullanıcı bir profilde deneyim biriktirdikçe rakibin davranışı evrilir, fakat öğrenme doğrudan hız, gizli hasar veya canavar sayısı artışı vermez. Canavarın modelini sıfırlama erişilebilir ve açık bir seçimdir; oyuncuyu kalıcı bir güçlük tuzağına sokmayız.

**Tur sonu:** Puan, süre, zirve kg, yemek çeşitliliği, yenilen yemekler, canavar yenme, başarılı kaçınma, combo, ölüm nedeni, kazanılan kalıcı altın, seçili AI profili ve son turda yapılan AI güncelleme sayısı. 'AI seni öğrendi' ibaresi yalnızca kanıtlanabilir bağlamlarda sınırlı ve dikkatli kullanılır.

# 6. Oyuncu hareketi, kilo eğrisi ve dönüşüm

## 6.1 Temel fizik felsefesi

3D izometrik bakışta **oyuncu kontrolü arcade kadar güvenilir, gövde hissi fizik kadar komik** olmalıdır. WASD/sol stick hareket; fare/sağ stick nişan ve bakış; sprint; kaçınma; bütün ağırlıklarda Omuz Atışı; Belly Slam; Shockwave; büyük tabak etkileşimi. Hareket için kontrol edilip test edilmiş motor; göbek, kıyafet ve basışlar için ikincil animasyon kullanılır. Oyuncunun kolu/karını fizik nedeniyle kontrol sistemini devre dışı bırakmaz.

## 6.2 Kilo kuralları ve erişilebilir stratejiler

- Başlangıç **60 kg**, minimum **10 kg**, **maksimum kilo YOK**. 10 kg'a inmek doğrudan öldürmez; açlık 100 olduğunda HP kaybı devam eder.
- Kilo artışı yiyeceklerden, kilo azalışı hareket/koşu ve bazı yüksek eforlu yeteneklerden gelir. HUD'daki kg değeri gerçekçi kilogram metabolizması değil, açıklanmış **arcade kilo birimidir**.
- Yüksek kilo görsel beden hacmini sınırsız sayısal ilerlemeye rağmen **azalan artış eğrisiyle** büyütür; kamera ve güvenli çarpışma alanı bunlarla aynı hızda şişmez. 320, 600, 1.000 kg ve ötesinde görünüş, basış, yemek animasyonları ve VFX yeni aşamalara girer; yalnızca bir sayı artıyormuş gibi durmaz.
- Tüm ana yollar ve önemli yiyecek bölgeleri **her ağırlıkta erişilebilir**. Hacimli gövde çoğunlukla kozmetiktir; oyun içi gerçek `hurtbox` ve navigasyon kapsülü adildir. Saldırının görünür işareti ile gerçek vuruş bölgesi örtüşür.
- 60 kg başlayıp düşük kilo stratejisine geçmek anlamlı eforla mümkün olmalı; 'hafif oyun' yalnız ilk saniye yaşanıp kaybolan bir mod değildir. Çorba/salata gibi az kilo getiren yemekler bunu destekler. Kilo aralıklarının hedefleri zorunlu görev değil, **oynanış tarzı seçenekleridir**.

## 6.3 Kilo sınıfları ve birbiriyle yarışan avantajlar

| Aralık | Kontrol / görsel davranış | Avantaj | Bedel / karşı oyun |
|---|---|---|---|
| 10–39 kg | Seri adımlar, keskin dönüş, zayıf göbek salınımı | En iyi kaçınma, rotalara hızlı yetişme, dar geçişlerde kestirme | Düşük itme/hasar; düşmanı durdurmak zor |
| 40–79 kg | Kontrollü yürüyüş, hafif göbek; Belly Slam aktif | Denge, yakın mesafede alan açma | Hız ilk kez belirgin düşer |
| 80–119 kg | Açık göbek dönüşümü ve ağır basış; Shockwave açılır | Çevresel kontrol, grupla başa çıkma | Enerji disiplini gerekir |
| 120–219 kg | Büyük ritmik adımlar ve daha yavaş yön değişimi | Daha iyi sersemletme, bazı tezgâhları itme | Bombaları daha erken okumalı |
| 220–319 kg | Dev beden komedisi ve güçlü darbe | Tezgâhları parçalama, kalabalığı yarma, iri şölenleri daha rahat tamamlama | Düşük ivme, gürültülü hareket |
| 320+ kg | Gösterişli dev dönüşümler, devamlı artan beden tepkisi | Mega Belly Slam biçimi, iri efektler ve büyük alan kontrolü | Kamera/görüş ve saldırı adaleti kritik |

**Kilo eşiği kuralı:** Belly Slam ilk kez **40 kg**, Shockwave **80 kg** görüldüğünde etkinleşir. Sürekli eşik titremesini önlemek için açık kaldıkları sürece ancak **37 kg altı / 77 kg altı** olunca kapanırlar; kapandıktan sonra yeniden açılma **40/80 kg** üzerinde gerçekleşir (tek taraflı 3 kg histerezis). Karakter 37–39 kg arasındayken önceden açılmış Belly Slam kısa süre kullanılabilir; aynı ağırlıkta yeni açılmayan oyuncuya gizli yeni beceri verilmez, HUD mevcut durumu açık gösterir. 320+ Mega Belly Slam ayrı tuş değil Belly Slam'in güçlü varyantıdır. Bu sayede 20 kg'da Shockwave spam'i yapıp hem ultra çevik hem ultra güçlü olma istismarı engellenir.

## 6.4 Hareket ve enerji için ilk ayar eğrileri

**Yalnızca ilk oynanabilir prototip için önerilen örnek formül:** `walkSpeed(m)=2.8 + 4.2 / (1 + ((max(m,10)-10)/110)^1.3)` metre/sn. Bu değer, 10 kg'da 7 m/sn, 60 kg'da yaklaşık 5,9 m/sn ve çok yüksek kiloda 2,8 m/sn'ye yaklaşır; **asla sıfır olmaz**. Ağır karakterin dönüş, durma ve sprint ivmesi ayrıca eğrilere bağlanır. Oyuncu tepkisinin belirgin olmaması veya çok yavaş hissetmesi durumunda eşikler yeniden ayarlanır.

**Başlangıç kaynak katsayıları (kilitlenmemiş test değerleri):** Yürürken kilo −0,05 kg/sn; sprintte toplam −0,25 kg/sn; etkili koşu enerji −9/sn; normal hareket sırasında enerji +4/sn; kısa dinlenmede +7/sn; sprint açlık +0,30/sn ek. Sprint hız çarpanı yaklaşık ×1,25; ağır kiloda aynı çarpan uygulanırken ivme daha yavaş olabilir. Yeteneklerin kendi enerji ve kg maliyetleri vardır. Enerji bittiğinde normal yürüme ve yemek alma sürer, oyuncu kilitlenmez. Sürekli sprint, yenilenmeden çok enerji tüketir.

**Önemli üretim testi:** Başlangıç 60 kg'dan **hafif 10–39 kg bandına**, düşük kilo getiren yiyecekleri seçip hareket eden bir oyuncunun yaklaşık 3–6 dakika içinde inebilmesi hedeflenir; bir başka oyuncu normal/yoğun yiyerek aynı sürede 80+ kg'a ulaşabilir. Bunlar prototip ölçüm hedefidir, kesin garanti değildir.

## 6.5 Dünyayla kilo etkileşimi

Yeni sistem yüklemek yerine mevcut arenanın birkaç nesnesi kiloya tepki verir: hafif karakterin kullanabildiği kısa ama riskli kestirme geçişler; orta kilonun itebildiği küçük yemek arabası; ağırın ittirebildiği tezgâh; 220+ oyuncunun kırabildiği bazı komik dekorlar. **Kritik rota hiçbir zaman kilitlenmez.** Engeller kırıldığında kolay skor çiftçiliği oluşmaz, nesnelerin sonlu kullanım veya yeniden kurulma kuralı vardır. Zayıf oyuncu da aynı yemeğe daha uzun yoldan erişebilir.

## 6.6 Kamera ve çarpışma güvenliği

Kamera boyu, karakterin ekrandaki kapladığı alanı yönetmek için azalan artışla açılır; önemli tehdit işaretleri okunur kalır. Görsel karın/holografik silüet, gerçekte darbe alınmayan kısımlarda haksız çarpışma üretmez. Ana oyuncu kapsülünün yarıçapı örnek olarak 0,55–0,80 m aralığında kalır. Ağır saldırıların vurma alanları kiloyla ayrıca büyür, **alınan hasar alanı aynı oranda büyümez.** Kamera yakınlaşması animasyonu istemsizce oyuncuyu düşmanların içine taşımaz.

# 7. Dört kaynak: kilo, açlık, enerji ve sağlık

HUD'da **üç ana bilgi** sürekli görünür: **kilo (kg), açlık (0–100, yükseldikçe kötü), enerji (0–100)**. Sağlık **5 kalple** daha küçük ayrı alanda durur. Yeni bir 'tokluk' veya 'mide' kaynağı açılmaz: karar yükü zaten yeterli.

| Kaynak | Artar | Azalır | Oyundaki görevi |
|---|---|---|---|
| Kilo | Normal yemek ve dev ziyafet | Yürüme, sprint, yüksek efor | Oyuncu biçimini ve iki karşıt stratejiyi belirler |
| Açlık | Zaman, sprint/aktivite, bazı etkinlikler | Yemek | Saklanmayı ve yalnız düşman dövmeyi caydırır, yiyecek aramaya iter |
| Enerji | Yürüme/dinlenme, özel enerji içeceği, seçili besin | Sprint, kaçınma, savaş yetenekleri | Sürekli kaçış ve yetenek spam'ine sınır koyar |
| Sağlık | Nadir sağlık iksiri/özel ödül | Düşman, sıcak zemin, kritik açlık | Turun bitiş koşuludur |

**İlk denge önerisi:** Başlangıç 60 kg / 20 açlık / 100 enerji / 5 kalp. Açlık temel artışı yaklaşık **+0,50/sn**; sprint sırasında buna **+0,30/sn** ek. 100 açlıkta örneğin 12 saniyede bir kalp kaybı; yemekle 100'ün altına dönünce kaynak kaynaklı hasar döngüsü durur. Saldırı ve açlık hasarı aynı anda geldiyse ayrı invulnerability kuralları çift cezayı önler. Bu değerler simülasyonla test edilecektir.

**Bilinçli tasarım:** Çok yemek toplayan oyuncunun açlığı çoğu zaman sorun olmayabilir. Bu bir kusur değildir; açlık, düşmandan kaçtığı, nadir yemek kovaladığı, iyileşme beklediği ve düşük kilo stratejisini sürdürdüğü anlarda baskı yaratır. **Her gösterge her saniye eşit derecede tehlikeli olmak zorunda değil.** Ancak üçü de davranışları anlamlı değiştirmelidir. Açlığı yapay biçimde cezalandırıcı hâle getirip 'daha az yemek seç' fantezisini öldürmeyiz.

**Enerji davranışı:** Sıfır enerjide oyuncu yürüyebilir; en az kaçınmaya yetecek kadar enerji geri kazanabilmesi için güvenli hareket sırasında da yavaş yenilenir. Enerji içeceği **yalnız enerji verir**, kg/açlık düşürmez. Sağlık iksiri **yalnız sağlık verir**. Gıda üçlü kaynak etkisine sahip olabilir; enerji eksi veren tatlılar ve artı veren dengeli öğünler ayrı seçimler üretir.

**Açlık uyarıları:** 65'te ilk gurultu, 85'te belirgin ikon, 100'de nabız/hasar; ses kısılabilse de görsel uyarı sürer. HP kalplerinde kısa hasar koruması vardır. Yemeği iptal ederken kazanılmamış ödül veya açlık indirimi verilmez. Kilo ve açlık değişimi `deltaTime` ile tutarlı ve oyun duraklatılınca tamamen durur.

# 8. Yemek ekonomisi: her lokma bir tercih

## 8.1 Yemek verisi ve karar profilleri

Bir yemek yalnızca 'puan ve kilo' değildir. Her FoodDefinition içinde **kimlik, tür, kategori, puan, kilo artışı, açlık azaltma, enerji etkisi, porsiyon, yenme süresi, nadirlik, bölge tercihi, görünme süresi, silüet/VFX/SFX, ortaya çıkma kuralı ve AI/yeme yarışması etkileşimi** bulunur. Tüm kilo değerleri arcade ilerleme değerleridir; gerçek beslenme iddiası değildir. Oyuncu yemek önceliğini **puan, açlık, kilo ve tüketme riski** arasında belirler.

**Dört temel profil:** (1) *Çevik dostu*: az kilo, orta açlık giderme, düşük puan; (2) *Dengeli*: orta kilo, iyi açlık/enerji; (3) *Gösterişli*: bol puan, yüksek kilo ve animasyon; (4) *Büyük risk/büyük kazanç*: çok puan, nadir ve uzun/tehlikeli tüketim. Aynı kategori bütün açılardan üstün olmamalıdır. Efsanevi antrikot yüksek değerli olabilir, ama az bulunur, açıkça ilan edilir, tehlikeli bölgeye düşer ve yemesi zaman alır. Yemeklerin 'yerde kalma' değerleri adil ulaşım süresinden kısa tutulmaz.

## 8.2 Tam sürümün başlangıç yemek kataloğu (22 temel yiyecek)

Aşağıdaki tablo **ilk denge hipotezi**dir; oyun testlerinde sayılar değişebilir. `Süre` tek seferlik normal tüketimi; `Ömür` yerde kaybolana kadar süreyi belirtir. Büyük tabaklar ayrı porsiyon profili kullanır. Katalog korunur; bu bir aylık sadeleştirme listesi değildir.

| Yemek | Puan | Kg+ | Açlık− | Enerji | Sınıf | Tüketim | Ömür |
|---|---:|---:|---:|---:|---|---:|---:|
| Ekmek | 10 | 1,8 | 11 | 0 | Yaygın | 0,15 sn | 32 sn |
| Patates kızartması | 25 | 2,2 | 12 | −2 | Yaygın | 0,20 sn | 30 sn |
| Tost | 35 | 3,0 | 19 | 0 | Yaygın | 0,25 sn | 30 sn |
| Lahmacun | 32 | 2,1 | 20 | +1 | Yaygın | 0,25 sn | 28 sn |
| Simit | 18 | 1,5 | 12 | 0 | Yaygın | 0,18 sn | 32 sn |
| Salata | 20 | 0,4 | 22 | +3 | Yaygın | 0,28 sn | 32 sn |
| Donut | 30 | 3,0 | 9 | 0 | Yaygın | 0,16 sn | 26 sn |
| Tavuk | 55 | 2,5 | 30 | +8 | Orta | 0,45 sn | 30 sn |
| Mercimek çorbası | 40 | 1,2 | 26 | +2 | Orta | 0,40 sn | 30 sn |
| Döner | 60 | 4,0 | 25 | +4 | Orta | 0,45 sn | 28 sn |
| Pide | 50 | 3,6 | 24 | +1 | Orta | 0,40 sn | 30 sn |
| Hamburger | 65 | 5,5 | 27 | 0 | Orta | 0,48 sn | 28 sn |
| Pizza | 75 | 7,0 | 31 | −2 | Orta | 0,55 sn | 30 sn |
| Makarna | 60 | 4,5 | 30 | 0 | Orta | 0,45 sn | 30 sn |
| Kumpir | 62 | 6,0 | 32 | −2 | Orta | 0,50 sn | 30 sn |
| Adana kebap | 75 | 5,0 | 32 | +6 | Nadir | 0,75 sn | 24 sn |
| İskender kebap | 95 | 7,0 | 38 | +3 | Nadir | 0,90 sn | 24 sn |
| Urfa kebap | 70 | 4,5 | 32 | +5 | Nadir | 0,70 sn | 24 sn |
| Sushi | 90 | 2,5 | 25 | +4 | Nadir | 0,90 sn | 22 sn |
| Baklava | 100 | 8,0 | 14 | −8 | Nadir | 0,75 sn | 24 sn |
| Pasta | 80 | 8,0 | 18 | −4 | Nadir | 0,80 sn | 22 sn |
| Antrikot | 120 | 2,0 | 34 | +10 | Efsanevi | 1,60 sn | 24 sn |

**İlk nadirlik tabanı:** Yaygın %55 / orta %30 / nadir %12 / efsanevi %3; olay, bölge ve aktif nesne kotası bu oranı etkiler. En nadir yemeği almak için sırf ekranda zamanlayıcı görüp çaresiz hissetme tasarlanmamıştır: duyuru, görünür işaret ve ulaşılabilir konum zorunlu. Efsanevilerin çok avantajlı olması **erişim riski, rekabet ve zaman** ile dengelenir, sırf 9 saniyede kaybolduğu için değil.

## 8.3 Küçük yiyecek ile büyük ziyafet ayrımı

- **Atıştırmalık/normal tabak:** Oyuncu yakınından geçerek toplar; gövde/kol katmanında 0,15–0,90 saniyelik çiğneme animasyonu oynar, **hareket ve yönlendirme kesilmez**. Puan, kilo, açlık, enerji ve combo **toplama işlemi kesinleştiği anda** tek seferde işlenir; animasyon ödülü geciktirmez. Birkaç yiyecek peş peşe alınırsa animasyonları kısaltılır veya birleştirilir, aynı anda birden çok uzun çiğneme oynatılmaz. `FoodInstanceID` ikinci kez ödül alamaz.
- **Festival dev tabağı:** Haritada görünür, dikkat çekici, **tüm kilo sınıfları tarafından ulaşılabilir**. F tuşuna basılı tutularak aşamalı yenir. Üç aşamada **yalnız tamamlanan lokmanın puanı/kilosu/açlığı/enerjisi** tek seferde verilir; normal lokmalardan farklı olarak toplanma anında toplu ödül yoktur. Oyuncu hareketle/kaçınmayla iptal edebilir; yenmemiş kısım kaldığı yerden devam eder veya zaman dolunca kaybolur. Bölünmüş ödül tekrar başlanarak farm edilemez. Bir tabak 3 aşamaya bölünürken küsuratlar son aşamada tamamlanır; toplam katalog değerleri asla aşılmaz.
**Beş dev ziyafet çeşidi — ilk denge hipotezi:** Normal 22 yiyeceğe ek festival olaylarıdır; her çeşidin tek bir kalıcı kimliği ve üç ödenebilir lokma aşaması vardır. Aşağıdaki toplamlar üç aşamanın **tamamı** içindir; sık doğmazlar ve yenirken saldırı riski vardır.

| Dev ziyafet | Toplam puan | Toplam kg+ | Toplam açlık− | Toplam enerji | Tüketim (3 lokma) | İlk ömür hedefi |
|---|---:|---:|---:|---:|---:|---:|
| Dev İskender | 450 | 36 | 75 | +6 | 4,2 sn | 40 sn |
| Dev Adana şöleni | 420 | 30 | 70 | +8 | 4,2 sn | 40 sn |
| Dev pizza | 420 | 42 | 65 | −6 | 4,5 sn | 42 sn |
| Dev baklava tepsisi | 550 | 48 | 30 | −12 | 3,9 sn | 40 sn |
| Şiş kebap kulesi | 480 | 32 | 75 | +12 | 4,5 sn | 42 sn |

Dev tabakların ömrü, bulundukları konuma göre **en yavaş oyuncunun yol uzunluğu + tam tüketim + karar/tehlike payı** ile gerekirse uzatılır. 40–42 saniye sınırsız garanti değildir. Başlayan oyuncu süre dolarken kısa, en fazla 5 sn tek kullanımlık tamamlama payı alabilir; etkileşimi sürekli iptal ederek bunu çoğaltamaz. Bu ziyafetler, yüksek kiloya erişmeyi makul sürede mümkün kılacak ama tek başına bütün oyunu çözmeyecek şekilde dengelenir. Başlangıç hedefi: iyi oynayan ve ağırlaşmayı tercih eden bir oyuncu **yaklaşık 8–12 dakika içinde** 300 kg civarını deneyimleyebilmeli; doğrulama için turlar ölçülür.

- **300 kg dev İskender anı:** Karakter tabağı kavrar, gözleri parlar, sos/kırıntı çıkar, göbeği gecikmeli üç dalga yapar, ayaklar zemini tok basar, komik ama kısa memnuniyet animasyonu gelir. Hafif karakter aynı tabağa erişebilir ama farklı küçük lokma/çaba animasyonları görür; ağır karakterin şölen gösterişi ve göbek fiziği belirginleşir. Anlamlı risk: yaklaşan canavar karşısında son lokmayı bırakıp kaçmak mı, ödülü tamamlamak mı?
- **Animasyon adaleti:** Dev yemek sırasında tehdit uyarısı gizlenmez; etkileşim ilk hareket komutuyla hızlı iptal olur. Yemeği animasyonda 'bitirdim' sanıp sonrasında kazanılamayan ödül yaşanmamalıdır. Yeteneğin kiloyla açılıp kapanması, yemek aşaması tam bittiğinde hesaplanır.

## 8.4 Yiyeceklerin doğması ve yok olması

Beş bölgenin her birinde güvenli spawn hacmi, tür ağırlıkları, ekranda bulunabilecek nesne kotası ve bölge etkinliği bulunur. Spawn sistemi oyuncuyu ve canavarları aynı dar noktada kilitlemez; kritik öğünleri ulaşılamaz engel arkasına koymaz. Nadir yemekler için **minimum yürüme süresi + yeme süresi + reaksiyon payı** kadar erişilebilir ömür doğrulanır; örnek 65×65 m arenada bu 20–30 saniyedir. Yok olmadan önce 4 saniyelik belirgin titreşim/ışık ve kısa ses olur. Aktif yiyecek yoğunluğu, oyuncunun tamamen aç kalmasını engelleyecek alt sınırın üzerinde tutulur.

## 8.5 Kilo ve yemek için çift taraflı rekabet

Lokmacanavarlar bazı **ödül taşıyan yemeklerle fiziksel olarak etkileşebilir**: yiyeceği kapıp kaçabilir, belirli etkinlikte yiyerek kısa süreli güçlenebilir, yere düşürdükleri lokma oyuncuya yeniden fırsat yaratabilir. Başlangıç etkileşimleri düşmanın hareket/temas sistemi ve etkinlik kurallarından doğar; **'AI çalmayı öğrendi' diye sahte iddia edilmez**. AI saldırı türü seçiminde eğitim alır; 'yemek çalma' ileride ayrıca öğrenilen eyleme dönüştürülecekse modelin eylem uzayına açıkça eklenir ve test edilir.

**Adalet:** Her canavar her yemeği anında yok edemez. Rekabet özel işaretli öğünlerle veya sınırlı bir canavar türünün sınırlı sıklıkta yaptığı hareketle başlar; oyuncunun hayatta kalmak için gerekli sıradan yiyecek kaynağı boğulmaz. Çalınan nadir yemek geri alınabilir; bazen ödülün bir kısmı kurtarılabilir. Yiyecek yarışı karakterin açlığını değil, risk/ödül kararını büyütür.

# 9. Özel tüketilebilirler ve güçlendirmeler

Yiyeceklerle aynı 'sağlık/enerji/puan' mantığında her şeyi birbirine karıştırmayız. **Eşyalar görünüşten ve HUD ikonundan farklı bir kategori olarak tanınır.**

| Eşya | Etki | Önemli sınır |
|---|---|---|
| Enerji içeceği | Enerji +40 | **Açlığı azaltmaz, kilo eklemez**; enerji 100'ü geçmez |
| Sağlık kapsülü/iksiri | +1 kalp (çok özel ödülde +2) | 5 kalp sınırı ve düşük spawn oranı |
| Tek darbeli kalkan | Bir sonraki saldırı hasarını önler | En fazla 1 aktif, tehlike işaretini ortadan kaldırmaz |
| Geçici hız ayakkabısı | 10–15 sn ivme/hız desteği | Ağır oyuncuyu hafif sınıfa dönüştürmez |
| Lokma mıknatısı | Küçük yiyecek toplama yarıçapı | Dev yemek ve rakibin tuttuğu yemekleri otomatik bitirmez |

**Birleştirilip kaldırılan taslak öğeler:** Soğutucu jel **ayrı bir eşya olarak çıkarılır**; yalnız 'Sıcak Izgara' karşısında anlamlıydı ve arayüzü kalabalıklaştırıyordu. Combo saati **ayrı tüketilebilir olarak çıkarılır**; aynı işlevi tur içi 'Combo Ustası' yükseltmesi üstlenir. Nadir yemek konumu bildiren anlık 'Festival işareti' de ayrı eşya değildir; bilgi ihtiyacını 'Lezzet Sezgisi' yükseltmesi ve dünya duyuruları çözer. Bu tasarım kesintisi bir aylık kapsam azaltması değildir; bitmiş oyunda gereksiz tekrar önlemedir.

**Tüketilebilir kullanım standardı:** Anlık toplananlar otomatik çalışır veya tek aktif el eşyası yuvasında saklanır. R ile sağlık/enerji gibi stoklu eşyalar kullanılır; öncelik ve ikon net olmalıdır. 5 kalpte sağlık kapsülü boşa harcanamaz, 100 enerjide içecek otomatik tüketilip ziyan olmaz. Üzerinde taşınan eşya bir adedi geçebilir mi ayrı kapasiteyle belirlenir (başlangıç 1). Aynı buff'ın üst üste sonsuz yığılması yasaktır. Ses/görsel etki kritik uyarıların üstünü örtmez.

# 10. Yetenekler, düşman savaşı ve kontrol ekonomisi

## 10.1 Savaşın görevi

Oyunun merkezi düşman öldürmek değil, **yemeği kapmak için alan kazanmak**. Düşmanı öldürmek kısa rahatlama, makul puan ve tur jetonu sağlar; düşman farm'ı en iyi puan kaynağı olamaz. Oyuncunun 'elimdeki yemek gitti, bari savaşayım' durumu savaşın önemini gösterir; bütün turu arena shooter'a çevirmek amaçlanmaz.

## 10.2 Hareket ve aktif yetenekler

| Eylem | Etki | Enerji/cooldown için ilk hipotez | Kiloyla ilişki |
|---|---|---|---|
| **Omuz Atışı (Sol tık / gamepad RT)** | Kısa menzilli zayıf itme; çalınan yiyeceği savunmada temel karşı hamle | 6 enerji / 1,2 sn | **Her kiloda açık**; hafifte çok düşük hasar, ağırda da Belly Slam'in yerini tutmaz |
| Kaçınma (Space) | Kısa yönlü sıyrılma, iyi zamanlama skoru | 18 enerji / 1,8 sn | Her kiloda var; 10–40 kg en çevik, 320+ zor ama işe yarar |
| Belly Slam (Q) | Önündeki kısa alanda hasar + kısa sersemletme | 24 enerji / 5 sn | 40+ kg aktif; ağırlaştıkça etki ve animasyon büyür |
| Shockwave (E) | Çevrede itme + hasar + geçici alan açma | 36 enerji / 9 sn | 80+ kg aktif; güç 120/220'de kademeli artar |
| Mega Belly Slam (Q varyantı) | Geniş, komik yere vurma ve güçlü itme | 35 enerji / 7 sn | 320+; ayrı tuş/sınırsız silah değil |

**Çakışma kuralı:** Omuz Atışı, hafif oyuncunun tamamen savunmasız kalmamasını sağlar: düşük hasarlıdır; tek başına canavar farm'ını kazançlı yapmaz, taşıyıcı canavarı birkaç vuruşla durdurabilir. Ağır sınıfın Belly Slam gücünü ve Shockwave alan kontrolünü ikame etmez. Kaçınma, tehlikeden kaçmanın ana karşılığıdır; Belly Slam ve Shockwave saldırı kesmek/alan açmak için yarar. Hasar, sersemletme ve alan artışı ayrı üst sınırlara sahiptir. Çok yüksek kiloda bile tek basış tüm haritayı silmez. Enerji 0 olsa da hareket ve küçük yemek alma sürer. Kullanılamayan yetenek açık neden gösterir: düşük kilo, yetersiz enerji veya cooldown.

**Yetenek animasyonu:** Omuz Atışı küçük kol/omuz dürtmesi ve dar ama net vuruş işareti kullanır; düşük kilo formuna özel kısa bir animasyonu vardır. Vuruş başlangıcı/hit zamanı ve VFX birbirini tutar. Belly Slam'de kısa hazırlık + darbe + esneme; Shockwave'de tehlike uyarılarının üstünü örtmeyen halka. Gövde sallanması hareket komutunu gereksizce kilitlemez. Saldırı anında oyuncunun başlangıç yönü nişan yönünü takip eder. Kontrol dışı büyük fizik savrulmaları ana motoru değiştirmez.

## 10.3 Düşman HP ve nefes alma penceresi

Canavarların canı vardır; oyuncu saldırısı hasar verir, sersemletir, canavarı öldürebilir. Canavar öldüğünde kısa komik devrilme + yiyecek/jeton efekti, sonra uygun gecikmeyle yeni tehdit gelir. **Anında yerine yenisi spawn edilmez.** Dünya akışının yoğunluğu aktif canavar kotasına ve tur safhasına bağlıdır; oyuncunun öldürmesi yeni canavar yetiştirme makinesine dönüşmez.

**İlk ödül yönü:** Canavar öldürme skoru normal değerli tek bir yiyeceğin puanının yaklaşık yarısı/aynısı civarında, özellikle seri öldürmeye azalan ödül; az tur jetonu, düşük olasılıklı enerji ikramı. Kalıcı altın çoğunlukla tur sonu performansından gelir. Mini-boss daha cömerttir ama riskli ziyafetten otomatik daha değerli değildir.

## 10.4 Hasar adaleti ve koruma

HP kaybından sonra örnek 1,0–1,3 sn hasar dokunulmazlığı; iki canavarın aynı karede oyuncuyu sıfırlaması engellenir. Güçlü saldırı ile aynı anda yemek toplama veya yetenek kullanma olayları deterministik öncelikle çözülür. Oyuncuya karşılık verilemeyen seri sersemletme yok. Şefbaşı'nın saldırı alanı büyüse bile telgrafı buna uygun uzar. Durumları gösteren saydam düşman HP çubukları ekranı kaplamaz.

# 11. Canavar kadrosu, karakterleri ve yiyecek rekabeti

Ana düşman ailesi **Lokmacanavarlar**: sevimli ve yaramaz; festivalin yemeklerine göz dikerler. Hepsi aynı saldırı Q-tablosu mimarisini kullanır; farklı canavarlar aynı anda aynı seçimi yapmak zorunda değildir. Türleri yalnızca farklı HP/hız tabloları olarak sunmak yerine **oyuncuyu farklı bir karar almaya zorlayan rollere** sahiptir.

| Tür | Rol ve fark | Doğal karşı oyun | Yiyecekle ilişkisi |
|---|---|---|---|
| **Lokmacı** | Temel anlaşılır takipçi; saldırı telegraph'ını öğretir | Görünür hazırlık sonrası kaçın/karşılık ver | İşaretli normal lokmaları bazen kapar |
| **Hızbaz** | Açık rota ve yanlara kaçışı baskılar; daha kısa yaklaşma, zayıf gövde | Yön değiştirip kısa alan kontrolü kullan | Nadir yemeğe yarışıp kaçabilir, dövülünce düşürür |
| **Tombik Muhafız** | Büyük tehlike alanıyla yemeğe giriş çıkışı kontrol eder | Erken rota değişimi, Shockwave ile uzaklaştırma | Nadir tabağın çevresinde geçici engel yaratabilir |
| **Şefbaşı** | Belirli festival zirvelerinde görünen gösterişli mini-boss; tek hedef baskı ve ritim değişimi | Üç AI saldırısına dikkat, aşamalı güvenli pencereler | Dev şölenin riskini yükseltir, yenilince ziyafet açabilir |

**Kısıt:** Her normal canavar için üç AI seçilen saldırı da uygulanabilir; Hızbaz sadece Dash Attack kullanan kural-bazlı bir modele indirgenmez. Türün hareket/HP ve saldırı icra parametreleri farklıdır; **hangi saldırının seçileceğine Q-model karar verir.** Şefbaşı aynı üç eylemin görsel güçlendirilmiş hâllerini kullanır; özel sunumun gizli dördüncü kural saldırısına dönüşmesine izin verilmez. Kendi özel şov efektleri hasar vermeyen çevresel görsellik olabilir.

**Çalınan yiyecek çözümü:** Yiyeceğin sahipliliği oyuncu/yer/canavar olmak üzere tek yerde tutulur; aynı yiyecek iki tarafça aynı anda puanlanamaz. Canavar yemeği kaptığında 0,5 sn görsel uyarı; kaçarken kısa süre yakalanabilir; öldüğünde lokmanın belirlenmiş payını düşürür. Bu mekanik yemek döngüsünü yoğunlaştırır ama oyuncunun yaşaması için gereken bütün yiyecekleri düşman alamaz. Çalma davranışı için zorunlu kontrol ayrı olup öğrenmenin odağı hâlâ saldırı seçimi olabilir; arayüz bu sınırı dürüst anlatır.

# 12. Üç AI kontrollü saldırı, telgraf ve karşı oyun

| AI eylemi | İcra | Uyarı | Taktik karşılık |
|---|---|---|---|
| **A1 — Food Projectile** | Hedefin mevcut/öngörülen kısa hareketine atılan, görülebilir yiyecek mermisi | Atış pozu, uçan nesne izi, ayırt edilir ses | Yan adım, uygun örtü, son an kaçınma |
| **A2 — Food Bomb** | Hedefin yakınındaki zemine gecikmeli patlayan komik yemek paketi | Renk + desenli işaretli alan, 1,6 sn örnek geri sayım | Alanı terk et, zamanı doğru oku, Shockwave ile araya mesafe koy |
| **A3 — Dash Attack** | Kısa hazırlık + görülebilir çizgide hücum | Geri çekilme, yön çizgisi ve farklı uyarı sesi | Çizgiden çık, zamanında dodge, Belly Slam ile saldırıyı kes |

**Ana kural:** `AttackCoordinator` bir canavara geçerli saldırı kararı fırsatı verdiğinde, hangi eylemin oynanacağını **Q-Learning seçer**. `if (playerIsEating) UseBomb();` gibi bir kural yoktur. Kural tabanlı olan yalnızca *kararın ne zaman isteneceği, animasyonun nasıl çalışacağı, güvenli hedef koordinatı ve zararın nasıl uygulanacağı*dır.

**Eylem uygunluğu:** Fiziksel olarak mümkün olmayan eylem (ör. saldırı henüz cooldown'da, dash yolu geometrik olarak tıkalı, bomba hedefi sahne dışında) maskelenebilir; **yapısal tasarımda üç eylem de yaygın yakın/orta/uzak durumlarda anlamlı** tutulur. Her saldırının 'tüm menzillerde seçim şansı' ile en az biri tamamen anlamsız kalacaksa oyun alanı / saldırı menzili yeniden ayarlanır. Maskeleme oyuncu davranışına göre gizli seçim hilesi değildir; maske nedeniyle hangi eylemler elendiği test logunda tutulur.

**Doğru tahmin vaadi:** Q-model öncelikle *hangi saldırı ailesinin* belirli gözlemde daha etkili olduğunu öğrenir. Mermi hedefleme için basit fiziksel öngörü kullanılır; model bunu mistik bir zihin okuma gibi pazarlamaz. **Sol/sağ yönü dünya eksenine göre kodlamak**, üç saldırının simetrik geometrisinde çoğu zaman yapay bir fark üretirdi. Bu nedenle ilk model son saldırılara verilen **erken/son-an/seyrek veya belirsiz kaçınma tepkisini** ölçer. Farklı saldırı ailelerinin bu davranışlara farklı karşılıkları olduğunda gerçekten seçim öğrenilebilir; testte etkisi yoksa özelliği yeniden tasarlarız. Kaçış yönü/rota telemetride tutulabilir; nişan ofseti öğrenilmiyorsa oyuncuya "sağa kaçmanı öğrendi" diye iddia edilmez. İleride nişan ofsetlerinin de öğrenilmesi hedeflenirse açık model/eylem sürümü gerektirir.

**Görsel/hissettirilen adalet:** Uyarı oyuncu kilo 320+ olduğunda da işe yaramalı. Çıkış mesafesi + oyuncu hurtbox + en kötü hız + insan reaksiyon payı ile telegraph süresi hesaplanır. Örnek: 2,2 m yarıçap + 0,65 m core hurtbox ve en yavaş 2,8 m/sn yürüyüş için tam merkezden dışarı çıkma 1,02 sn sürer; buna **en az 0,30–0,40 sn tepki payı** eklenir. Bu nedenle 1,35 sn bomba uyarısı sınırda olabilir; oyun testinde **1,5–1,7 sn** ile başlamak daha emniyetlidir. Kaçınma ve yetenekler alternatif karşı oyun sağlar. Ağır oyuncunun saldırıdan uzaklaşması imkânsızsa uyarı süresi/alan küçültülür, modelin gücü artırılmaz.

**Tehdit bütçesi:** Aynı anda maksimum tehlike sayısı oyuncuya göre kontrollü; iki bomba eşzamanlı kaçınılmaz şekilde üst üste gelemez. Canavarın saldırısı stunda iptal edilirse deneme kaydı tek bir başarısızlık sonucu alır; bedava ikinci ödül yok. Sağlık dokunulmazlığı süresinde vurulmuş saldırıyı başarı saymak yerine 'korumalı temas' olarak kaydetmek gerekir.

# 13. Çevrimdışı öğrenen AI: açık model sözleşmesi

## 13.1 Ne öğreniyoruz, ne öğrenmiyoruz?

**Model:** Unity C# içinde ekibin yazdığı, yerel çalışan **tabular Q-Learning**. Saldırının *A1 / A2 / A3* türü modelin çıktısıdır. Rota bulma, temel takip, animasyon, fizik, zamanlayıcı, telegraph ve çarpışma kurallara veya Unity araçlarına dayanabilir. 'Yapay zekâ öğreniyor' sözü yalnızca gözlemlerden eylem seçimi ve ödül güncellemeleri için kullanılır. Derin sinir ağı, Python sunucusu, harici API zorunlu veya varsayılan değildir.

## 13.2 Küçük ve işe yarar durum uzayı

**Tam vizyonun başlangıç modeli:** 4 gözlem kullanır: (1) oyuncu mesafesi **yakın / orta / uzak (3)**; (2) oyuncu eylemi **hareketli / duruyor / yemek ritüelinde (3)**; (3) oyuncu ağırlığı **hafif-orta / ağır (2)**; (4) son birkaç **saldırı uyarısına tepki** **erken kaçınma / son anda kaçınma / seyrek veya belirsiz (3)**. Böylece **3×3×2×3 = 54 durum; 3 eylem; 162 Q-hücresi** oluşur. Bu, önceki 486 durum/1.458 hücreli taslağın yerine geçer. İki kilo sınıfı AI modeli içindir; oyuncunun animasyonundaki altı kilo bandı aynı kalır. Yapay zekâ oyuncunun 320 kg üstünde olduğunu dövüş davranışına açıkça entegre etmek istersek bunun gerçekten yarar sağladığı kanıtlandıktan sonra durum alanı sürümlenerek genişletilir.

**Neden 54?** İlk 10 dakikada sınırlı sayıda saldırı denemesi vardır. Çok büyük durum uzayında model çoğu kombinasyonu hiç görmez. Mümkünse ilk öğrenme grafiği **54 durumluk** sözleşme üzerinde ölçülür. Eksik veri için `global action prior` (her saldırının genel öğrenilmiş ortalama değeri), yeterli ziyaret sayısında bağlam Q-değerine ağırlık vererek kullanılır. Örnek yumuşatma: `Qeff(s,a) = (n/(n+k))*Q(s,a) + (k/(n+k))*Qglobal(a)`; burada `n`, bu bağlam/eylemin ziyaret sayısı, `k` ilk testte 5 civarı bağlam önceliğidir. Bu bir gizli kural seçimi değil, **öğrenilen Q-değerlerinden** türetilmiş değer düzeltmesidir. Açık eylem maskelemesi ve seçilen efektif değerler geliştirme loglarında görülür.

**Durum zaman penceresi:** Savunma alışkanlığı için son 3–5 geçerli saldırı uyarısına verilen tepkiler kaydedilir; çoğunlukla uyarının ilk yarısında kaçınılıyorsa "erken", son bölümünde kaçınılıyorsa "son anda", veri yetersiz veya oyuncu nadir dodge kullanıyorsa "belirsiz/seyrek" kodlanır. 'Yemek ritüelinde' sadece oyuncunun F basılı tuttuğu dev ziyafet gibi gerçekten açık kaldığı anlar için geçerlidir. Normal 0,2 sn lokma toplama durumu diye AI'yı sahte veriyle eğitmeyiz.

## 13.3 Karar, deneme ve ödül sırası

1. Canavar attack token alır; gerçek saldırı başlangıcındaki `state`, `validActions` ve `action` kaydedilir.
2. Epsilon-greedy, yalnız **geçerli eylemler** arasından seçim yapar: keşif olasılığı ε ile rastgele; diğer durumda Q-değerleri üzerinden seçim. Q eşitse random tie-break yapılır. İlk açılışta Q=0 ve yüksek ε olduğu için gerçekten rastgele kararlardır.
3. `AttemptID` ile saldırı hazırlanır; hedef seçilir; telegraph ve icra başlar. Aynı saldırıya birden fazla canavar dokunsa da eylemin kredisi bu ID'ye bağlıdır.
4. Deneme bir kez sonuçlanır: **isabet, isabetsiz, oyuncu yeteneğiyle kesilme, dokunulmazlığa temas, teknik iptal**. Teknik iptal (sahne yüklenmesi/tehlike sınırı) eğitimden çıkarılır.
5. Normal öğrenme: `Q[s,a] ← Q[s,a] + α(r + γ max_{a'∈Valid(s')} Q[s',a'] − Q[s,a])`. `s'` denemenin çözülme anında örneklenir; yoksa terminal durum ve gelecek değer sıfırdır. Çoklu canavarlar tek ana modelde sırayla güncellenir.
6. Önerilen ödül prototipi: **gerçek HP isabeti +10**, başarılı tehdit/yerinden etme +1, tamamen kaçırma −3, kesilme −4, korumalı temas 0, teknik iptal güncelleme yok. Aynı olayı iki farklı ödül etiketine katlayıp modelin güçlenmesini çarpıtma; örneğin HP isabeti almış bir saldırı aynı anda 'alan zorladı' diye +1 daha kazanmaz.

**Güvenlik sınırları:** `α≈0,12–0,20`, `γ≈0,80–0,95`, başlangıç `ε≈0,55–0,70`, taban `ε≥0,08` deneysel değerlerdir. Önceden eğitilmiş temel profilde düşük fakat sıfır olmayan keşif bulunur. Eğitim güncellemesi yalnız sonuçlanan eylemlerden sonra yapılır. Canavarın öğrenmesi sonucu **isabet gücü, nişan hatası veya saldırı hızı için gizli çarpan** verilmez; yalnız eylem seçme dağılımı değişir.

## 13.4 Aynı anda çok canavar ve ortak öğrenme

Birden çok canavarın kendi karar öncesi gözlemi, kendi AttackID'si, cooldown'ı ve güvenli hedefi vardır; Q-tablosu ortaktır. Tek merkezî koordinatör `maxSimultaneousTelegraphs`, `attackBudget` ve oyuncunun rahatlama penceresini uygular. **Koordinatör A1/A2/A3 seçmez.** Bir saldırı oyuncu canını aldıktan hemen sonra ikinci saldırının haksız biçimde aynı karede hasar vermesi engellenir. Ölüm yeni bir Q-model başlatmaz.

## 13.5 Öğrenmenin görünür anlatımı

Canavar 'öğrendi' diye sahte avantaj sağlayan efekt kullanılmaz. Belirli davranış profillerinde seçilen eylem yüzdeleri gerçekten değiştiğinde küçük ve **kesin olmayan** ifadeler kullanılabilir: 'Lokmacanavarlar farklı bir saldırı deniyor!' veya 'Bu kaçışın işe yaramayabilir...'. İstersen ayarlardan bilgi paneli açılarak *son 20 saldırı seçimi / toplam eğitim güncellemesi / isabet oranı* gibi gerçek sayılar görülebilir. Başlangıçta 'AI IQ %96' gibi anlamsız gösterge yok.

## 13.6 Kalıcı dosyalar ve mod ayrımı

- `untrained_personal`: Sıfırdan başlayan oyuncu eğitimi; sadece kendi dosyasına yazar.
- `pretrained_base`: Paketlenmiş eğitim anlık görüntüsü, salt okunur. Aynı `QModel`, aynı özellik/aksiyon şemasıyla önceden oluşturulur; kullanıcı kaydı bunu **asla ezmez**.
- `pretrained_personal`: Korunan `pretrained_base` verilerinin ilk kopyası ve sonraki kullanıcı uyarlaması.
- Her dosyada `schemaVersion`, `modelVersion`, `trainingCount`, `epsilon`, Q-değerleri, ziyaret sayıları, kayıt kontrol özeti ve yedek bulunur. Kayıt geçici dosya → doğrulama → dosya değiştirme yolunu izler. Versiyon uyumsuz ise açık ve güvenli sıfırlama/göç akışı vardır.
- Menüde eğitimsiz başlangıç seçeneğinin durumu **0 güncelleme / N güncelleme** olarak anlaşılır görünür. Oyuncu kişisel modelini sıfırlamayı seçebilir; korunan temel öğretilmiş profil sıfırlama butonuna tabi değildir.
- **Zorluk ve AI öğrenmesi ayrı:** Tam sürümün ilk yayını tek Standart dünya dengesiyle gelir. İleride farklı dünya modları eklenirse her birinin öğrenme kimliği ve rekoru ayrılır; tek profildeki dünya hasarı geçmişi Q-öğrenmesine karışmaz.

## 13.7 Eğitim ve ölçüm protokolü

Gerçek öğrenmeyi kanıtlamak için bot oyuncular veya tekrar üretilebilir insan senaryolarıyla **aynı dünya seed'leri, benzer hareket ve kilo rotası, sabit saldırı kuralları** altında ilk 50–100 saldırı ile sonraki eşit büyüklükteki denemeleri karşılaştır. **İsabet oranı tek başına yetmez:** eylem yüzdeleri, durum ziyaretleri, Q-değeri değişimleri, ödül ortalaması ve kolay/sabit/rotası değişen oyuncu tiplerinde performans karşılaştırılır. Düşman sayısı artarken vuruş sayısı artarsa bunu AI'nın öğrendiği diye raporlamak yanlıştır. Eğitimli ön model geliştirici botlarıyla **oyundan önce gerçekten eğitilerek** oluşturulur; uydurma Q-tablosu 'eğitilmiş' sayılmaz.

**Dikkat:** Q-Learning'in her oyuncu ve her turda mutlaka daha çok isabet ettirmesi garanti değildir. Testte öğrenmiyorsa model ölçeği/ödül/karar sıklığı yeniden gözden geçirilir; grafik uydurulmaz. Öğrenen rakibin kalıcı biçimde yenilmez olması kabul edilmez: saldırı hızları, uyarı ve fiziksel karşı oyun sabit; kontrol oyuncudadır.

# 14. Dünya zorluğu, ritim ve akılda kalan olaylar

**Dünya Yönetmeni (WorldDirector)** oyuncunun ne kadar süredir hayatta kaldığını temel alarak yeni canavar, etkinlik, yemek rekabeti ve mini-boss ritmi oluşturur. **Q-Learning bu sayıları artırmaz.** Aynı dünya safhasında model seçimleri değiştiği için 'düşman öğrendi' hissi oluşabilir.

| Tur süresi | Normal aktif canavar üst hedefi | Oyuna özel olay | Oyuncunun hedef kararı |
|---|---:|---|---|
| 0–2 dk | 1 | Sakin festival girişi, ilk kilo dönüşümü | Öğren, yemeği seç |
| 2–4 dk | 1 | Tek bölgede yiyecek rotasyonu | Rotayı değiştir/ilk riskleri al |
| 4–6 dk | 2 | Lezzet Yağmuru veya özel ziyafet | Kalabalık mı, güvenli rota mı? |
| 6–9 dk | 2 + dönemsel Şefbaşı | İlk festival zirvesi | Mini-boss'a mı, büyük yemeğe mi? |
| 9–12 dk | 3 | Bölgesel olay birleşimi | Kaynak dengesi ve tehdidi oku |
| 12–15 dk | 3 | Yeni festival zirvesi | Farklı kilo stratejisini dene |
| 15+ dk | 4 civarında üst sınır | Artan çeşit ve olay ritmi | Kötüleştirilmiş oran değil ustalık |

**Bir turda heyecan grafiği:** 'sıradan yemek → küçük tehdit → ödül → şov → kısa rahatlama' tekrarlanır. Her 4–6 dakikada bir **Festival Zirvesi** (özel dev yemek, Şefbaşı, bol yiyecek yağmuru gibi) ilan edilir; oyuncu yaklaşan zirveye hazırlanır. Şefbaşı her seferinde zorunlu değil, ama festivale özgü bir an yaratır. Zirve sırasında başka tehlike etkinliği sınırlanır. 15 dakikadan sonra **sadece daha fazla canavar** ile zorluk artırılmaz; alan kompozisyonu ve riskli fırsatlar değişir.

**İlk başlangıç yumuşatma:** İlk 30 saniyede oyuncunun yanında ölümcül saldırı veya üst üste çevre tuzağı yok; yeni oyuncu kilo dönüşümünü görür. Tecrübeli oyuncu aynı sahneyi durup izlemek zorunda değil. İlk 2 dakika içinde en az iki farklı türde yiyecek ve en az iki farklı risk profili görme hedefi vardır.

**Nefes penceresi:** Şefbaşı yenilince 6–10 saniye kontrollü rahatlama ve ödül. Normal düşman ölümünde 3–5 sn durumuna uygun gecikme; bütün haritada düşmanların sonsuza kaybolması olmaz. Aynı anda maksimum bir kritik bölge olayına, iki düşük düzeyli yan olay eşlik edebilir. Çok yoğunluk hissedildiğinde world director yoğunluğu azaltabilir, ama oyuncunun gerçek skoruna göre dinamik hile yapmaz.

# 15. Arena, alan kimliği, etkinlikler ve görünür rekabet

## 15.1 Büyük Açık Büfe tek arena

**Temel düzen:** Açık, yaklaşık **65×65 metre** büyüklüğünde başlangıç bloklama hedefi; 5 okunur ve birbirine bağlı bölge. Kesin ölçek hareket testiyle kilitlenir. Harita görünür sınırlarla kapalı, ana rotaları geniş, güçlü kilo görsellerine rağmen ana collider her yerde geçer. Görüş kesen dekor, yaklaşıldığında saydamlaştırılabilir. Öğünler sadece dekor üzerinde asılı kalmaz; gerçek kolay erişilir zeminler üzerindedir.

| Bölge | Yemek/karar kimliği | Farklılık | Kilo ile etkileşim |
|---|---|---|---|
| Merkez Meydanı | Güvenli temel yemek ve rota bağlantıları | Hızlı kesişim, orta risk | Her oyuncuya ana bağlantı |
| Kebap Sokağı | Adana/Urfa, döner, İskender, pide | Kısa yarış ve dar ama açık yollar | Ağır oyuncu minik kebap tezgâhını itebilir |
| Tatlı Çarşısı | Yüksek puan ve kilo: baklava/donut/pasta | Kaygan sos olasılığı, canlı tehlike | 120+ bazı dekoru açabilir |
| Hafif Lezzet Köşesi | Çorba, salata, tavuk | Daha düşük skor, daha sakin geçiş | Hafif kestirmeyi daha rahat kullanır |
| Şölen Sahnesi | Dev yemek ve Şefbaşı | Açık tehlike ve büyük ödül | Her kilo erişir; büyük formda özel yeme animasyonu |

**Bölge risk dengesi:** Hiçbir bölge tek başına 'en iyi yemek, en düşük risk, en yüksek skor' olamaz. Hafif strateji köşede sonsuza kamp kurarak yüksek skor kazanamaz; değerli nadirlik ve etkinlik diğer bölgelere de çeker. Ağır oyuncu haritanın uzak köşesindeki nadir yemeğe yetişsin diye nadir duyuru/konum tasarlanır.

## 15.2 Altı temel dünya olayı

| Olay | Ön bilgi | Oyuncu için seçim |
|---|---|---|
| Lezzet Yağmuru | İşaretli bölgede 5 sn anons | Kısa sürede yoğun yiyecek için açık riske koş |
| Dev Şölen | Büyük 3D tabak, yer/mini-harita bildirimi | Aşamalı yemeği bitirip ödülü al mı, kaç mı? |
| Kaygan Sos | Desenli parlak zemin, sınır | Kestirme ama kayma kontrolü; alternatif yoldan git |
| Sıcak Izgara | Isınan zemin rengi/deseni, önce ışık/ses | Etkinleşmeden zemini terk et |
| Canavar Telaşı | Spiker ve görünen kısa risk uyarısı | Kısa süre daha yoğun pozisyon baskısı |
| Sakin Lokma | Sıcak festival ışığı ve güvenli işaret | Nefes al/enerji yenile, değerli öğün için rota kur |

**Etkinlik etkileşimi:** 'Lezzet Yağmuru' sırasında canavar belirli işaretli yiyeceklere yetişebilir; 'Dev Şölen' bir çeşit mini-arena savaşı doğurabilir; 'Sakin Lokma' sadece hasar almayan oyuncuya nefes fırsatı verir, dokunulmazlık kodu olarak kötüye kullanılmaz. Dünyadaki her tehlike ses+renk+doku ile anlatılır.

## 15.3 Spawn konum testi ve erişilebilirlik

- Örnek sürekli **12–20 küçük yemek**, nadir etkinlikte birkaç ek yemek; aktif dünya nesneleri havuzlanır. Bu başlangıç profili açlık/süre simülasyonlarıyla ayarlanır.
- Genel yemek ömrü **22–32 sn**; efsanevi de aynı fizikî erişim kurallarına tabidir, nadirlik tek başına ömrü gereksizce 9 saniye yapmaz. Dünyadaki objenin yaklaşma hesabında en ağır oyuncunun yürüyüş hızı esas alınır.
- Nadir/şölen ortaya çıktığında player-to-food yolculuk süresi + etkileşim süresi + minimum reaksiyon payının üzerinde süre veririz. İlk hedef örnek: 10–18 m yön mesafesi ve 22–30 sn yiyecek ömrü.
- Yiyecek yok olurken kademeli uyarı; 'tam yenecekken kayboldu' bug'ı önlemek için etkileşim başlamış dev ziyafet kısa **tamamlama payı** alır; oyuncu zaman dolduğu sırada kasıtlı şekilde sahneyi sonsuza donduramaz.
- Spawn, ölüm/respawn, canavar AI kararı ve oyuncu yenilgisinden bağımsız ayrı mantık katmanlarında tutulur. Hiçbir tehlike doğrudan oyuncu üzerinde görünmeden aktifleşmez.

# 16. Puan, combo, ustalık ve risk-ödül

**Skorun ana kaynağı yemeklerdir.** Oyuncu sırf düşman döverek veya haritada dolaşıp zaman geçirerek en iyi yüksek skoru çıkaramaz. Kilo yüksek olduğu için otomatik yüksek çarpan verilmez; hafif ve ağır stillerin her biri yüksek skora ulaşabilir.

**Normal puan:** `round((temel yemek puanı + çeşitlilik bonusu + risk bonusu) × combo çarpanı) + ayrı ustalık bonusu`; aynı lokma yalnız bir kez puanlanır. Ustalık bonusu (ör. son saniye kaçınma) yemek kombosuyla yeniden çarpılmaz. Öncelik sırası: aynı `FoodInstanceID` için tek kesinleşme, önce temel yemek ödülü, sonra combo ve risk bonusu; büyük ziyafetin aşamaları ayrıca kaydedilir. **Combo normal yemekte toplama anında, dev tabakta ise tamamlanan lokma aşamasında** yükselir; normal yiyecek için ilk örnek pencere 6 sn. Dev yemekte her lokma aşaması komboyu uzatabilir, ancak tek tabak üç ayrı yemek sayılmaz; tek `FoodInstanceID` yalnız bir tür çeşitliliği/tek yeme olayı olarak kaydedilir.

**Combo basamakları (tuning):** 3 farklı/toplu yiyecekte ×1,2; 5'te ×1,5; 8+'da ×1,8 tavan. **Yemek çeşitliliği** (son 5 yemeğin farklı türlerden olması) küçük ek puanla desteklenir; oyuncuyu tek ekmek spawn'ı üzerinde hızla gezip sonsuz puan farm'ına itmeyiz. Çeşitlilik bonusu aynı yemekten sürekli kaçmanın zorunlu cezası değildir.

**Ustalık ödülleri:** Gerçek tehlike sınırından zamanında kaçışta küçük puan ve tatmin edici ses; ıskalama yoluyla sonsuz kaçış puanı yok, her AttackID tek bonus. Riskli duyurulan yemek için risk bonusu; canavar öldürmeye kontrollü puan; zamanla küçük skor akışı ancak açlıktan/köşede beklemekten kârlı değil. Çift ödüllendirme önlenir: aynı olayın 'son anda kaçış' + 'bomba alanından çıkış' gibi iki puan bonusu olmamalı.

**Puan açıklanabilirliği:** HUD bir büyük puan yağmuruna dönmez; normal lokma sayısı, combo ve ağırlık sıçraması ayrı ritimde görünür. Sonuç ekranı hangi stratejinin puan yarattığını yansıtır.

# 17. Tur yükseltmeleri ve iki para birimi

## 17.1 Ekonomiler birbirinden ayrıdır

**Tur Jetonu:** O tur içindeki yiyecek başarıları, risk ve canavar yenilgisinden kazanılır; **sadece o turdaki** seçeneklere harcanır, oyun bitince sıfırlanır. **Kalıcı Altın:** Sonuç ekranı ve başarımlarla kazanılır; yalnız kozmetik, emote ve görsel sunuma harcanır. Oyun içi gerçek para, reklam veya metagüç satışı yoktur.

## 17.2 Satın alma akışı: kiosk yerine Şefin Teklifi

Önceki taslakta haritanın ortasında kiosk açmak oyuncuyu tehlike altında menü okumaya zorluyordu. **Yeni tam oyun kararı:** Belirli kilometre taşlarında (ör. 3., 6., 10. dakikalar; yüksek skor eşiği gibi) **Şefin Teklifi** ekranda 3 rastgele, birbirinden farklı yükseltme seçeneği gösterir. **Tek oyunculu oyun bu kısa seçimde tamamen durur;** oyuncunun kasıtlı olarak saat/tehlike kazanmasına izin vermez çünkü pause süresinde simülasyon ilerlemez. Jeton yetiyorsa bir tanesi alınır; yetmiyorsa 'bedava küçük takviye/atla' sunulabilir. Her seçim tur başına 8–15 saniyelik hedef akış; oyuna dönerken 1 sn güvenli görsel hazırlık. **Dünyadaki durup alışveriş edilen kiosklar kaldırılır;** mağaza meta kozmetik menüde kalır.

**İlk teklifin adaleti:** İlk Şefin Teklifi, normal yiyecek toplayan bir oyuncunun ulaşabileceği jeton fiyatını garanti eder veya gerçekten ücretsiz bir temel seçim verir; oyuncu ilk ekranda sadece 'parasızsın' görmez.

**İlk yükseltme havuzu (8 net rol):**

| Yükseltme | Etki | Denge / sınır |
|---|---|---|
| Yaylı Ayakkabı | İvme/dönüş + | Kilo eğrisini ortadan kaldırmaz, en fazla 3 seviye |
| Darbe Kalkanı | Hasar koruması / nadir ikram | En fazla 1 aktif kalkan, tekrar alım elinde stoklanmaz |
| Lokma Mıknatısı | Küçük lokma toplama menzili + | Dev tabak otomatik tamamlanmaz |
| Güçlü Göbek | Belly Slam hasar/kontrol + | Enerji ve cooldown devam, üst seviye sınırı |
| Derin Nefes | Enerji yenilenmesi + | Sonsuz sprint oluşturmaz |
| Combo Ustası | Combo penceresi biraz + | Skor çarpanı tavanı değişmez; combo saati kaldırılmıştır |
| Soğukkanlı Şef | Saldırı telgrafını biraz önce fark etme | AI saldırı seçimini engellemez; kritik uyarı uzar |
| Lezzet Sezgisi | Nadir öğünleri kısa süre önceden görme | Nadir doğum oranını artırmaz |

**Taktik eşitlik:** Ağır karaktere sadece hız artıran yükseltmelerin çıkması veya hafif oyuncuya kullanamayacağı Shockwave kuvvetlendiricisi dayatılması engellenir. Seçenek üreticisi bu **geçerlilik/çeşitlilik** filtresini kullanır; modelin üç saldırı seçimine karışmaz. Tur sonunda alınan bütün yükseltmeler silinir. Uzun turlarda bütün geliştirmeler üst sınıra gelirse seçim ekranı tekrar tekrar çıkmaz; bunun yerine az ödüllü festival ödülleri verilir.

# 18. Kalıcı ilerleme, kozmetikler ve kişiselleştirme

Kalıcı sistemler oyuncuyu tekrar gelmeye teşvik eder fakat güç dengesini bozmaz. **Kalıcı para ile hız, hasar, AI avantajı, can veya kilo eşiği satılmaz.**

**Karakter görünümleri:** Temel karakter; aşçı; hamburger kostümü; astronot; korsan; robot; altın renk; festival maskotu; kebap ustası kıyafeti; şekerleme temalı kostüm.

**Kişiselleştirme:** Şapka, gözlük, göbek üstü çıkartma, ayak izi efekti, özel yeme efekti, zafer pozu, emote, küçük HUD çerçeve teması, farklı ama işitilebilir ses paketi. Kostümler 10 kg'dan 320+ kg'a kadar büyük forma uyum sağlayan mesh/blend shape varyantlarına sahiptir; beden büyüyünce kıyafet yok olmaz veya komik biçimde bozulmaz.

**Mağaza:** Fiyat, ön izleme, kilit durumu, kalıcı kayıt, satın alma onayı. Oyun gerçek para istemez. Tam sürüm için başlangıç dağıtım modeli ücretsiz PC oyunu; kozmetik para sadece oynanarak kazanılır.

# 19. Görevler, başarımlar ve tekrar oynanabilirlik

## 19.1 Görev sınıfları

**Tur içi görevler:** 2 hamburger veya döner ye; 5 bombadan kaç; 6 farklı yemek türü topla; 3 canavar yen; 1 dev tabak bitir; 3 dakikayı hasar almadan tamamla. Bunlar **görev havuzu**dur, üçü aynı anda rastgele seçilir; spawn kotaları ve 8–18 dakikalık tipik tur içinde ölçülebilir olmalıdır. **15 hamburger ye** gibi uzun sayaçlar tek tur görevi değil, **birikimli başarım** olur.

**Kilo stratejisi görevleri:** 30 kg altında 3 dakika hayatta kal; 120 kg üstünde 5 dakika yaşa; 320 kg'ı gör; 320+ ağırlıkta bir dev İskender ye; 40 kg'dan 100 kg'a tek turda çık; belli süre kilo aralığını koru.

**AI ile ilgili görevler:** Aynı tür saldırıdan arka arkaya üç kez hasarsız kaç; eğitilmiş canavarla beş dakika yaşa; farklı yönlere kaçınmayı öğren; üç saldırı tipinin hepsini tek turda gör. Görevler modelin gerçek iç durumuna dair kesin olmayan iddialarda bulunmaz.

**İlerleme biçimi:** Günlük zorunlu giriş sistemi olmadan kalıcı başarımlar + isteğe bağlı üç tur görevi; tekrar eden görevlerde ödül istismarına sınır. Ana oyunu oynamak için görev tamamlamak gerekmez.

## 19.2 Rekorlar ve istatistikler

Yerel yüksek skor (AI başlangıç profili ayrı; gelecekte ayrı zorluk modu gelirse o da ayrı), en uzun hayatta kalma, en yüksek kilo, toplam tüketilen yemek, en çok yenilen yemek türü, toplam canavar yenme, toplam kaçınma, kişisel istatistik ekranı. Global çevrim içi sıralama çekirdek tamamlanmış oyun için zorunlu bir ihtiyaç değildir; ayrı ürün kararı gerektirir. Oyuncu verisi cihaz üzerinde tutulur.

# 20. Arayüz ve oyunun ekran akışı

## 20.1 Ana menü

**Oyna**, **Canavarın öğrenme başlangıcı: Sıfırdan / Önceden Eğitilmiş**, **Eğitim Alanı**, **Kozmetik Mağaza**, **Başarımlar ve Görevler**, **İstatistikler**, **Ayarlar**, **Çıkış**. Model seçiminin altında **eğitim sayacı** vardır: 'Bu profil 0 saldırıdan öğrenmiş' veya 'Bu profil 1.242 saldırı sonucundan öğrenmiş'. Sıfırdan profil turlar ilerledikçe hâlâ menüde 'başlangıç yolu: sıfırdan' olarak kalır; oyuncuya hâlâ rastgele model olduğu söylenmez. İki profil de aynı model türüdür; ayrı kayıt dosyalarına sahiptir.

## 20.2 HUD: az ama önemli bilgi

- **Sol üst:** Kilo kg (büyüme anı vurgulu), Açlık 0–100 (yüksek değer kötü), Enerji 0–100. Sağlık ayrı **5 kalp**.
- **Sağ üst:** Skor, süre, combo ve yerel rekor; kısa olay duyurusu.
- **Alt kenar:** Sol tık Omuz Atışı, Q Belly Slam, E Shockwave, Space Dodge, R aktif tüketilebilirin kalan/yetersiz enerji/cooldown durumu; tur jetonu ikonu.
- **Dünya içi:** Üç farklı saldırının okunur işaretleri, canavar HP çubukları, kaybolmaya yaklaşan yemekler, nadir yemek işaretleri, etkinlik ilanı. Birbiriyle yarışan oyuncu/monster lokma sahipliği dünyada görünür.
- **İsteğe bağlı istatistik ekranı:** Model seçilme dağılımı ve AI eğitim denemeleri; genel HUD'da gizli ve zorlayıcı değil.

## 20.3 Diğer akışlar

**Pause (ESC):** Devam, tekrar başlat, ayarlar, kontrol rehberi, ana menü. `Time.timeScale` ile birlikte cooldown, spawn, hareket, model kararları ve tüketim animasyonları da durur; yalnız menü UI animasyonları gerçek zamanla çalışabilir. 'Şefin Teklifi' ekranı yalnız dünya uygun/tehdit yoğunluğu düşük anda açılır; simülasyon donarken menüye çıkıp geri dönme istismarı test edilir.

**Oyun sonu:** Puan, süre, en yüksek kilo, kazanılan kalıcı altın, yenen yemek sayısı/çeşitleri, en iyi combo, canavar yenme, kaçınma, ölüm nedeni, AI profili, turda yapılmış gerçek Q-güncellemesi sayısı; yeniden oyna/menü. **Kayıt sorunu olursa sonuç ekranı tamamlanmamış ödülü verilmiş gibi göstermez**.

**Yardım ve ilk öğrenme:** Hareket/yemek → kilo → enerji/açlık → savunma → üç canavar uyarısı → Q/E yetenekleri → model profilleri sırasıyla kısa etkileşimler. Metin azaltılıp sahne içine işaret konur.

# 21. Kontroller, erişilebilir giriş ve eylem öncelikleri

| Tuş (PC) | Eylem | Önemli açıklama |
|---|---|---|
| WASD | Hareket | Kilo ivmeyi değiştirir ama komut gecikmez |
| Fare / sağ stick | Bakış/hedef | Tam 3D izometrik düzlemde doğrultu gösterir |
| Shift | Sprint | Enerji + kg maliyeti, otomatik kesilebilir |
| Sol tık / gamepad RT | Omuz Atışı | Her kilo sınıfında düşük hasarlı, kısa menzilli aktif karşı hamle |
| Space | Kaçınma | Tüm kilolarda kullanılabilir; ağırda farklı mesafe |
| Q | Belly Slam | En az 40 kg, durum/cooldown/enerji kontrolü |
| E | Shockwave | En az 80 kg, durum/cooldown/enerji kontrolü |
| F / gamepad eşlemesi | Dev ziyafet, Şefin Teklifi/çevre etkileşimi | Yalnız yakın ve mümkünken komut çıkar |
| R | Aktif tüketilebilir | 1 ana stok yuvası, sağlık/enerji boşa harcanmaz |
| ESC | Duraklatma | Simülasyon durur, kaydı korur |

**Hareket-animasyon önceliği:** Normal lokma alımı ve ödülü temas anında kesinleşir; kısa yemek animasyonu daha sonra oynasa da combo ve kilo tekrar hesaplanmaz. Normal lokma alımı hareketi kesmez; dev ziyafet ilk hareket/dodge girdisinde iptal edilebilir; ölüm animasyonu içindeyken girdi çalışmaz; pause her zaman güvenilir çalışır. Kilo eşiklerinde Q/E geçişi keskin ve şaşırtıcı olmasın diye HUD ikonu kısa bir bildirim verir.

**Tam sürüm:** Tuş atama, gamepad profili, hedef nişanı işareti, sağ/sol elle oynanabilir kontrol seçenekleri, UI ölçek, kritik seslere görsel eşlik, ekran sarsıntısı kapatma, otomatik tekrarlı çiğneme seslerini kısma, Türkçe/İngilizce, düşük efekt ve foto-duyarlılık için güvenli flaş modu.

# 22. Görsel dönüşüm ve fizik komedisi: oyunun vitrini

**Bu bölüm kozmetik sonradan yapılacak iş değil, oyunun temel oynanış vaadidir.** Kilo arttıkça ekrandaki beden biçimi, adım frekansı, durma ivmesi, ağırlık merkezinin hissi, göbek/kol salınımı, çarpma ve yeme ritüeli değişir. Yalnız `transform.localScale *= ...` yaklaşımı bu hedefi karşılamaz.

| Kilo / an | Görsel eylem | Ses ve animasyon notu |
|---|---|---|
| 10–39 kg | Minik çevik seri adımlar; bekleme sırasında hızlı baş hareketi | Hafif patik patik basış |
| 40–79 kg | Hafif göbek çıkıntısı, rahat yemek coşkusu, Belly Slam | Kısa tok darbe + göbek gecikmeli yay |
| 80–119 kg | Göbek/kol deformasyonu ve ilk belirgin ağır koşu | Basış frekansı düşer, nefes artar |
| 120–219 kg | İri sallanan karın; durduktan sonra minik toparlanma | Bas ve yumuşak ikincil ses, abartısız |
| 220–319 kg | Komik yer basışı, kolların dengesi, büyük yemeğe özel jest | Tok ayak sesi, ufak zemin tozu |
| 320–599 kg | Dev İskenderi iki elle kavrama; üç lokmalık ziyafet; göbekte dalga | Tabak, sos, lokma, sevinç, kısa gülünç final |
| 600–999 kg | Daha geniş gövde salınımı, 3D görüşü kapatmayan ekstra VFX | Derinleşen basış katmanı, daha fazla ses değil daha farklı ses |
| 1.000 kg ve üstü | Sınırsız kilo sayacı + logaritmik görsel büyüme + dönemsel yeni reaksiyonlar | Kamera ve collider limitte, sıfır hareket sorunu yok |

**Animasyon mimarisi:** Modüler rig + blend tree, görünüş için blend shape/şekil profilleri, göbek/kollar/aksesuar için düşük maliyetli ikincil kemik animasyonu. Kıyafetlerin tüm vücut profillerine uygun mesh deformasyonu vardır; yaşanan dönüşüm kendi üzerinde kıyafet kırılması/ayak zemine batması yaratmaz. Her normal yemeğin ayrı çiğneme sesi; *yemek kategorisi başına* ortak iskelet animasyonu + farklı prop/sos/ek ses (22 ayrı tam motion capture zorunlu değil).

**Dev İskender koreografisi (imza sahne):** Kamera ana oyun açısından çok az vurgu yapar; 1. lokmada tabak kaptırma/baş hareketi, 2. lokmada göbek sarsıntısı, 3. lokmada komik rahatlama/mini sevinç. Her tamamlanan lokmada ilgili ödül tek sefer verilir. Oyuncu istendiğinde kaçabilir; kesintiden sonra sıradaki lokmadan sürdürür; son yiyecek kaybolma uyarısı görülebilir. Oyunun kısa sosyal medya klip potansiyeli bu tip **oyun tarafından üretilen, zorla izletilmeyen** anlardan gelir.

**Kamera sarsıntısı/etkiler:** Varsayılan hafif; %0 ayarlanabilir. İzometrik açı ve tehdit işareti asla gözden kaybolmaz. Göbek salınımı vurulacak alanın yalan gösterilmesine neden olmaz. Bedenle alay eden veya aşağılayıcı sözcükler kullanılmaz; çizgi-film fiziğinin neşesi öne çıkar.

# 23. Yemek görselliği ve görsel efektler

**Yiyecek okurluğu:** Tek bakışta yemek tanınmalı. Gereksiz gerçekçilik yerine stilize düşük/orta poligon ama iştah açıcı malzeme, silüet ve renk. Türk yemekleri özellikle tanınabilir olmalı: İskender'in yoğurt/sos tabağı, kebabın şiş/ızgara detayı, baklavanın tepsi ritmi.

**Yeme VFX:** Kırıntılar, sos parçacıkları, küçük yağ buharı, puan sıçraması, kg sayacının yumuşak zıplaması, memnuniyet yıldızları. Yiyecek tipine göre farklı; her lokmada büyük ekran patlaması yok.

**Kilo VFX:** Eşiklerde kısa “yeni ağırlık hissi” animasyonu; göbekte yayılan dalga; çok ağır adımlarda küçük zemin tozu; 320+ özel hareketlerde büyük ama okunabilir etki. Görsel efekt, çarpışma ve gerçek hasar alanını yalan söyleyerek geniş göstermez.

**Canavar VFX:** Fırlatılan yiyeceğin izi, bomba hazırlık halkası, dash yön çizgisi, sersemletme yıldızları, hasar sayıları (opsiyonel), kontrollü ölüm efekti.

**Yiyecek yarışında görsel sahiplik:** Yerde/çalınmış/düşürülmüş yiyecekler farklı küçük ikon taşır; aynı anda iki kişiye ödül vermemek yalnız teknik çözüm değil, görsel okunurluk kuralıdır.

# 24. Ses tasarımı ve müzik

## 24.1 Ses aileleri

- **Yemek:** Çıtır (simit, tost), yumuşak lokma (pizza), sulu/soslu (İskender), yoğun ızgara (kebap), tatlı (baklava), tabak/çatal sesleri. Aynı sesin hafif pitch/volume çeşitleriyle tekrar yorgunluğu azaltılır.
- **Karakter:** Hafif/ağır ayak sesleri, nefes, göbek salınımı için yumuşak vurgu, açlık gurultusu, enerji düşüşü, hasar, komik zafer tepkisi. İnsan bedenini aşağılayıcı değil, sevimli slapstick.
- **Yetenek:** Belly Slam'e tok bas ve çarpma, Shockwave'e katmanlı düşük frekans + halka, çevik kaçınmaya hızlı sürtünme.
- **Canavar:** Üç saldırının birbirine karışmayan hazırlık sesleri; canlı ama rahatsız etmeyen gülüşler; sersemleme ve yenilgi.
- **Dünya:** Festival ortamı, büfe anonsu, kızgın ızgara, tatlı çarşısı, özel yiyecek duyurusu.
- **Arayüz:** Para, satın alma, görev, yeni rekor, combo, nadir yemek, hata/onay.

## 24.2 Müzik yaklaşımı

Hızlı, neşeli, hafif kaotik, telifsiz özgün festival/arcade müzik kimliği. Menü için akılda kalıcı tema; normal tur için döngü; risk/mini-boss için ek vurmalı ve bas katmanı; sonuç ekranı için kısa melodik kapanış. Müzik dünya gerilimiyle yoğunlaşır; modelin “zekâ seviyesini” kanıtsız temsil etmez.

## 24.3 Ses karışımı ve erişilebilirlik

Ana ses, müzik, efekt, ortam ve canavar sesleri ayrı ses gruplarıdır. Kritik bomba/dash uyarıları müziğin altında kaybolmaz; kısa ducking yapılır. İsteğe bağlı “çiğneme seslerini azalt”, “ekran sarsıntısını azalt” ve “ani yüksek sesi sınırla” seçenekleri vardır. Kritik ses olaylarının görsel karşılığı zorunludur.

**Ödül ve yemek rekabeti miks kuralı:** Antrikot/özel İskender doğduğunda kısa ayrı jingle, canavar lokma kapınca farklı komik kaçırma sesi; kritik saldırı uyarısı bunların üstüne çıkar. Yemeği her aşamada yedim sesi yalnız ödül gerçekten verildiğinde çalınır.

# 25. Sanat yönetimi, kamera ve okunabilirlik

**Stil:** Pastel ama güçlü kontrastlı toon/shaded 3D; yumuşak kenarlar; sevimli yüzler; parlak yemek tezgâhları; sahte fizik ile vurgu. Dış dünya gerektiren gerçekçi bir restoran simülasyonu hedeflenmez.

**Kamera:** Açılı üstten 3D (yaklaşık 35–55 derece); oyuncuya bağlı yumuşak takip; ağırlaşınca akıllı zoom-out; tehlikeye göre hafif kadraj kaydırma. Kamera hedeflenen yemekleri, düşman telgrafını ve yönlendirme işaretlerini görünür kılar. Duvarlar kamerayı kapatınca saydamlaşabilir.

**Kontrast disiplini:** Yemeklerde sıcak renk ve okunur silüet; enerji/sağlık eşyalarında ayrı ikon; tehlikelerde renk+şekil; kozmetik kıyafetler tehlike okurluğunu bozmaz.

**Arayüz dili:** Öncelikli Türkçe; tam sürümde İngilizce çeviri ve dil değişimi. Türk yemek adları İngilizce açıklamayla korunabilir.

**Kompozisyon sırası:** Oyuncu ve tehlike > kritik yemek/çalıntı işareti > canavar > dekor > kozmetik VFX. 300 kg dev İskender sahnesinde bile en yüksek öncelik yakındaki bombanın telgrafıdır.

# 26. Öğretici, kullanıcı deneyimi ve erişilebilirlik

**Öğretici sırası:** (1) Yürü/yemek al, (2) kilo artışını gör, (3) açlık ve enerji, (4) sprint/kaçın, (5) canavarın üç işareti, (6) Belly Slam, (7) Shockwave, (8) AI modlarını anla. Öğretici birkaç kısa bölümden oluşur; ana oyuna başlamak için uzun zorunlu metin şart değildir.

**Erişilebilirlik ayarları:** Yazı ve HUD ölçeklendirme, hareket titremesini azaltma, ekran sarsıntısı kapatma, düşük görsel efekt, renk körlüğünde de anlaşılabilir desenli işaretler, yeniden tuş atama, ses grubu ayarı, altyazı/kritik sesin görsel karşılığı, gamepad, Türkçe/İngilizce. İlk açılışta yüksek hareket ve flaş efektleri kontrollü gelir.

**Hata önleme:** Pause sırasında ekranın gerçek durması; oyun sırasında kritik menünün dikkat dağıtmaması; kayıp kayıt için yedek; alt-tab sonrası ses ve giriş kararlılığı; bozuk AI modelinde güvenli başlangıç.

**Yetenek eşiği öğretimi:** İlk kez 80 kg üzerine çıkan oyuncuya bir kez kısa Shockwave ipucu gösterilir; kilo tekrar altına indiğinde hata değil, anlaşılır bir 'yeterli kilo yok' bildirimi vardır. **Geliştirici HUD'u** normal oyuncunun ekranını kaplamaz; açılırsa yalnız yerel istatistik gösterir.

# 27. Unity teknik mimarisi ve veri sözleşmeleri

**Motor hedefi:** Proje başında iki geliştiricinin de kurabileceği aynı **Unity 6.3 LTS** editör sürümü + URP + yeni Input System. Unity 6.3 LTS'nin üretim dönemi destekli LTS olduğu resmi Unity kaynaklarında belirtilir; kesin **patch numarası**, yarın iki bilgisayarda da kurulduktan sonra `ProjectVersion.txt` ile kilitlenecektir. <https://unity.com/releases/unity-6/support>

## 27.1 Kurgu katmanları

| Katman | Önerilen sistem | Görevi |
|---|---|---|
| Core | `GameStateMachine`, `GameSession`, `EventBus` | Menü/Tur/Pause/GameOver geçişleri ve olayların sırayla işlenmesi |
| Input/Player | `PlayerController`, `WeightSystem`, `VitalsSystem`, `AbilitySystem`, `PlayerVisualRig` | Girdi, hız, kilo, sağlık, yetenek ve gövde görünüşünün ayrılması |
| Food | `FoodDefinition` (ScriptableObject), `FoodInstance`, `FoodSpawnDirector`, `FeastInteraction` | 22 yemek verisi; tek sefer ödül; 3 aşamalı dev tabak |
| Enemy | `EnemyController`, `EnemyCombat`, `EnemyFoodInteraction` | Canavar hareketi, HP, saldırı icrası, çalınan lokma |
| AI | `StateEncoder`, `QLearningPolicy`, `AttackAttemptTracker`, `AttackCoordinator` | Öğrenilebilir eylem seçimi, ödül, eşzamanlı tehdit bütçesi |
| World | `WorldDirector`, `ZoneController`, `EventScheduler`, `SpawnBudget` | Dünya zorluğu ve festival zirvesi, oyuncu hareketini izleme |
| Meta | `ScoreComboService`, `RunUpgradeService`, `ProfileEconomy`, `QuestManager` | Puan, tur jetonu, kozmetik kayıtları, başarımlar |
| UX | `HUDController`, `MenuController`, `AudioDirector`, `CameraDirector` | Görüş, ses, menü, erişilebilirlik |
| Persistence/QA | `SaveService`, `TelemetryLocal`, `DebugOverlay`, `TestHarness` | Yedekli kayıt, çevrimdışı metrik, tekrarlanabilir test |

**Önemli:** `FoodDefinition` gibi ScriptableObject varlıkları **sabit içerik verisi** içindir; çalışırken değişen açlık, Q-değeri ve ziyaret sayısı ScriptableObject üzerine kaydedilmez. Unity'nin ScriptableObject'leri veri tanımlarını merkezileştirmek için önerdiği standart yaklaşımla uyumludur. <https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject>

## 27.2 Kaynak veri sözleşmesi

- **Her yemek olayı** `FoodInstanceID` taşır; `Available → Reserved → Consumed` veya `Stolen → Dropped/Expired` durum geçişi tek otoriteden yapılır. `Consumed` bir kereden fazla puan/kilo veremez.
- **Her saldırı** `AttackID`, saldırı kaynağı, oyuncunun `state` kaydı, eylem, sonuç, hasar ve ödül bilgisini taşır. İkinci canavar vursa ilk saldırının ödülünü iki kez artırmaz.
- **Her AI profili** `schemaVersion` ile bağlanır; pretrained dosyası dağıtımdaki varlık dosyası, kişisel öğrenme `persistentDataPath` içindedir. Untrained ve pretrained kişiseller hiçbir zaman aynı adla yazılmaz.
- **Oyun zamanı** `GameClock`: duraklatma, yiyecek ömrü, açlık, yetenek, AI koordinasyonu aynı simülasyon zamanına bağlıdır; UI gerçek zamanla yumuşak hareket edebilir.
- **Tüm denge parametreleri** ScriptableObject/konfigürasyon şeklinde dışsallaştırılır. Kodda 22 yemek için 22 `if` bloğu veya 40 ayrı magic number tutulmaz.

## 27.3 Performans ve görünüş

Oyuncu hareket motoru ile göbek fizik efektleri farklı komponentlerde; göbek simülasyonu collider dengelemesini bozmaz. Yemek, mermi, VFX ve altın için pooling. Başlangıç kalitesi 1080p/60 FPS hedefler; düşük görsel ayarda en az stabil 30 FPS. Görüş/AI güncellemesi her kare yapılmaz, olay veya örnekleme ile yapılır. 320, 600, 1.000+ kg stres, 4 normal canavar + Şefbaşı, 20 yiyecek + bir dev ziyafet, iki çevre olayı aynı karede ayrı performans testidir. FPS için bellek sınırı ve işlemci bütçesi test sırasında ölçülür.

## 27.4 Kayıtlar, güvenlik, test ve yayın

`Application.persistentDataPath` altında oyuncu ayarları, rekor/kozmetik, ayrı iki AI profili, yedekler. **Geçici dosyaya yaz → JSON doğrulama → önceki dosya yedeği → yeni dosyaya geçir**; beklenmedik kapanmada bozulmuş kaydı yükleyip oyunu çökertme. Eski şemayı doğrudan yorumlamayıp belirli bir göç adımı uygula. Kişisel model ve kozmetik kayıtları sıfırlama seçeneklerini ayrı tut.

GitHub ilk günden; `main` korumalı, her yeni özellik kendi branch ve pull request, Unity `Library` Git'e eklenmez; kaynak ve `Packages` tutulur. Temel CI: derleme mümkünse build + EditMode test; en az her PR'da statik/otomatik test. Oynanabilir Windows build, tuşlar, README, lisans, görsel/ses kaynakları için izin belgeleri, 2–5 dk oynanış görüntüsü, itch.io bağlantısı ve dersin ayrıca istediği paylaşım bağlantıları. Ders kapsamı GDD'den ayrıca türetilir; bu paragraf tam oyunun içerik kısıtlaması değildir.

# 28. Denge prensipleri, istismarlar ve adalet matrisi

**Üç yaşayabilir oynanış şekli (hepsinde temel Omuz Atışı bulunur):**

1. **Hafif Kaçak:** 10–39 kg bandına stratejik olarak inip az kilo getiren yiyeceklerle oyunda kalma. Yüksek hareket, düşük savaş gücü; zayıf Omuz Atışı ile yemek kapana müdahale edebilir. Ana avantaj riskli yemeğe yetişme ve son saniye kaçış.
2. **Dengeli Gurme:** 40–119 kg bandında Belly Slam ve zaman zaman Shockwave, daha çok yemek türü, kontrollü combo. Güç/hız dengesi.
3. **Ağır Şölen Ustası:** 120–320+ kg ile zorlu rotaları itme/çarpma, büyük dev tabak ritüeli, dalga etkisi ve güçlü savunma. Hareketi daha yavaş ama alanı kontrol eder.

**Tasarım testi:** Her strateji benzer deneyimde anlamlı yüksek skora ulaşabilmeli; bir strateji sürekli daha az puan veriyorsa o bandın daha çok kozmetiği olması sorunu çözmez. 'Hafif' oyunun açılışta 60 kg olduğu için imkânsız hâle gelmemeli; 'ağır' ölümcül bomba karşısında çaresiz kalmamalı.

**Önlenmesi gereken istismarlar:**

| İstismar / hata | Önleyici sözleşme |
|---|---|
| Yemek çift puan/kilo verir | FoodInstanceID ve tek tüketim durumu |
| Dev lokmayı yarıda keserek tekrar ödül almak | Lokma aşamaları ayrı bir kez ödüllendirilir |
| Aynı bombadan defalarca kaçış puanı | AttackID başına en fazla bir kaçınma bonusu |
| Canavar farm'ı yiyerek kazanmaktan iyi | Seri öldürmeye sınırlı ve azalan ödül; skorun çoğu yemek |
| 320+ kg'da kaçınılmaz hasar | Minimum hız, core hurtbox, telgraf hesabı ve erişilebilir rota testi |
| AI sahte öğreniyor | Aynı koşulda Q kayıtları ve eylem tercihi karşılaştırılır |
| Çalınan lokma açlıktan ölme döngüsü yaratır | Çalınabilir yiyecek kotası, temel yemeğe garantili erişim |
| Kiosk/pause ile saati sömürme | Şefin Teklifi sırasında tüm simülasyon zamanı durur |
| Her tur aynı nadir yemek tek doğru tercih | Risk/mesafe/tüketim/tehlike dengesi, rarity limitleri |
| Kiloyla beden büyüyüp çarpışma tıkar | Sınırlandırılmış navigasyon collider, logaritmik görsel eğri |
| Kalıcı altın oynanış avantajı verir | Mağaza yalnız kozmetik |
| Model profil bozulur veya diğerini ezer | Ayrı dosya adı, checksum, yedek, salt-okunur base |

**Açık tasarım sözü:** Oyuncu sağken ve ana arena etkin olduğunda, kendini kurtarmak için **en az bir uygulanabilir eylem** (kaçın, yürü, yetenek, önceden konumlan) sunulur; yalnızca ölüm anından önce başlamış bileşik hatalardan kaynaklanan kaçınılmaz ölüm istisna olabilir. Oyuncuya habersiz ölüm yaratmak kabul edilmez.

# 29. Ölçüm, oyun testi ve kabul kriterleri

Mükemmel eğlenceyi kâğıt üzerinde garanti edemeyiz. Bu GDD'nin tamamlanmış oyunun **ölçülebilir davranışını** tarif etmesi gerekir. Omuz Atışı dahil bütün yeteneklerin karşı oyun dengesi gerçek turlarla doğrulanır. Aşağıdaki hedeflerden biri kötü çıkarsa yeni özellik eklemek yerine kök sorun giderilir.

| Sistem | Hedef / kabul | Test tasarımı |
|---|---|---|
| İlk 20 sn | Oyuncu ilk yemeği yer, kilo artışını ve görüntü tepkisini anlar | Sessiz gözlem, açıklama yapılmadan yeni oyuncu |
| İlk 3 dk | En az iki farklı yemek kararının farkını sezer; saldırı uyarılarını öğrenir | 5 farklı oyuncuya ilk tur testi |
| Kilo stratejisi | Hafif/dengeli/ağır stillerin hepsi skor üretebilir; hafif stil tamamen saldırısız değildir | Benzer tecrübede 5'er tur, bölge/puan karşılaştırma |
| Kilo sınırsız | 320/600/1.000/10.000 kg'da oyun donmaz, hız sıfır olmaz | Hızlı kilo debug simülasyonu ve collider testi |
| Açlık/enerji | Sprint sonsuz değil; açlık belirli durumlarda gerçek risk | Basit oyuncu botları: açgözlü, seçici, sadece kaçan |
| Yemek adaleti | Nadir yemeğe görüldüğü anda erişmek fiziksel olarak mümkündür | 10–39 ve 320+ kg için konum bazlı path/time testi |
| Dev ziyafet | İptal/yeniden başlatma sahte ödül vermez; komik görünür | F spam, hasar anı, süre bitişi, 300 kg görsel test |
| AI eylemi | A1/A2/A3 model tarafından seçilebilir; koşulsuz hardcode yok | Karar logu + 3 eylemin seçilebildiği durum testi |
| AI öğrenme | Q güncellemeleri gerçek ödülden gelir; davranış dağılımı değişebilir | Tek seed + bot politika testleri + önce/sonra |
| AI modelleri | Eğitimsiz kişisel veri, pretrained base'i değiştiremez | Dosya koruma, checksum ve reset testi |
| Tehdit adaleti | 320+ kilogramda bomba/dash'a karşı uygulanabilir karşılık | Worst-case hız + telegraph süre testi |
| Canavar yemek yarışı | Önemli yemeği alabilir, oyuncu bazen geri kazanabilir | Race-condition, düşen yiyecek sahibini doğrula |
| Ekonomi | Bir turdaki güç kalıcı olmaz, kozmetik istatistik vermez | Yeni tur ve kayıt yükle testi |
| UX/Ses | Üç saldırı sesi ayırt edilir; çiğneme sesi kısılabilir | Sessiz mod, altyazı, renk körlüğü biçim testi |
| Performans | Stres sahnesi hedef FPS bandında | Oyuncu/AI/yiyecek/event eşzamanlı yük testi |

**Oynanış kararı için hedef araştırma:** İlk kez oynayan 5–8 kişiye *Nerede eğlendin? Neden öldün? Bir tur daha oynar mısın? Kilo değişimi kararını etkiledi mi? Canavarın eylem seçimi fark edilir miydi?* diye sor. 'Eğlenir misin?' diye teorik onay istemek yerine davranışı ve tekrar oynama isteğini ölç. Eğlenmedilerse 22 yemeği 40'a çıkarmak çözüm sayılmaz.

# 30. Tam sürüm içerik envanteri: tasarıma bağlı hedef

**Çekirdek:** Tek bounded büyük arena; üç ana HUD metriği + 5 kalp; 10 kg alt sınır ve kilo üst sınırı yok; üç yaşayabilir kilo stratejisi; 22 yemek; beş ana bölge; 6 çevre olayı; 4 canavar sınıfı; 3 Q-Learning kontrollü saldırı; ortak model, iki eğitim başlangıç profili; ai kalıcı öğrenme; fizik komedisi; dev ziyafet; göbek/kol/kostüm dönüşümü; canavarın sınırlı yemek çalması; oyuncunun Omuz Atışı/Belly Slam/Shockwave/kaçınma/sprint hareketleri; combo ve skor.

**İçerik çeşitliliği:** 22 normal yemek ve en az 5 dev şölen sunumu (dev İskender, dev Adana, dev pizza, dev baklava, şiş kebap kulesi); 5 özel eşya; 8 tur içi yükseltme; 10 kostüm; aksesuar ve emote; yerel başarımlar ve 3 seçmeli tur görevi; 4 müzik durumu (menü, tur, zirve/mini-boss, sonuç); türlerine göre ayrışan yemek/monstr sesleri; birden çok kilo-bandı animasyon profili.

**Arayüz ve ürün:** Menü, model seçimi, eğitim alanı, koşullu yükseltme seçimi, pause, sonuç ve neden öldüm, rekor/istatistik, kozmetik mağaza, ayarlar; PC tuş atama/gamepad; Türkçe/İngilizce; ekran sarsıntısı ve çiğneme sesini azaltma; renk/desen uyarıları; güvenli çevrimdışı kayıt; Windows PC dağıtımı ve içerik izinleri.

**Artık bağımsız özellik olmayanlar:** `Soğutucu jel`, `Combo saati`, `Festival işareti` ve harita içi `Kiosk`. Bunların işlevleri sırasıyla çevre adaleti ve mevcut Upgrade/Şefin Teklifi sistemine yedirilmiştir. Sayılardaki değişiklik bir aylık ders sürümünü değil, **tam oyun kalitesini** iyileştirmek içindir.

# 31. Kilitlenmiş kararlar, gerekçeler ve ürün sınırları

1. **Ana mod Endless Survival:** Bölüm listesi veya zorunlu final boss yok. Festival zirveleri tur içinde ritim sağlar.
2. **Tek büyük bağlı arena:** Beş bölge ve etkinlikler; dünya sürekli rastgele labirente dönüşmez.
3. **Sınırsız kilogram + 10 kg alt sınır:** Görünüş ve kilo ilerler, hız sıfıra inmez, collider dünyayı kilitlemez.
4. **Başlangıç 60 kg:** Hem ağır hem hafif stratejiye geçiş yolu gerçek koşullarda ölçülür.
5. **Üç ana kaynak ve 5 kalp:** Kilo-açlık-enerji ayrı; sağlık dördüncü büyük ana bar değildir.
6. **Kebap kimliği önemli:** Adana, Urfa, döner, İskender ve dev İskender oyunun özgün mizahını taşır.
7. **Kısa lokma akışı kesmez; ziyafet aşamalıdır:** 300 kg ritüeli vardır ama savaşın ortasında kontrol haksızca kilitlenmez.
8. **Saldırıyı Q-Learning seçer:** Üç AI eylemi kurallarla seçilemez. 54 durum/3 eylem başlangıç hedefidir; genişletme yalnız kanıtla yapılır.
9. **Dünya baskısı ve AI öğrenmesi farklıdır:** Daha çok düşman=öğrenme değildir.
10. **İki ayrı model başlangıcı:** Eğitimsiz ilk yol ile pretrained aynı mimari; pretrained base salt okunur.
11. **Canavarlar yemek için de rakiptir:** Fiziksel yiyecek yarışması vardır; şimdilik 'çalma davranışını Q öğrendi' iddiası yok.
12. **Ağır form güç sunar, hafif form kontrol sunar:** Kaynaklar ve kombo her iki stile alan tanır.
13. **Ayrı kiosk yok:** 'Şefin Teklifi' zaman durduran kısa ve adil yükseltme ekranıdır.
14. **Birebir işlev tekrarı olan eşyalar yok:** Soğutucu jel ve combo saati kalıcı içerik listesinden çıkarılır.
15. **Meta ekonomi oynanış gücü satmaz:** Kozmetik para yalnızca kozmetik sağlar.
16. **Çevrimdışı ve PC odaklı ürün:** Sunucu, API, canlı servis, çevrim içi skor zorunluluğu, gerçek para ve multiplayer temel ürüne girmez.
17. **Ürün kimliği komik ama incitici değil:** Beden değişimi çizgi-film fiziği; oyuncuların bedenine hakaret espri değil.
18. **Şimdi kapsam kırpma yok:** Bir aylık ders sürümü yalnız bu ana GDD onayından sonra ayrı yazılır.

# 32. Sayısal denge değişkenleri (kesin özellik kararı değil)

**Ana mekanik kararları kilitliyiz; aşağıdaki sayılar oyun oynanmadan kesinleşemez.** Bu belirsizlik tasarımın eksik olduğu anlamına değil, oyuna dönüştürmek için ölçüm gerektirdiğine işaret eder.

| Ayar | Başlangıç hipotezi | Testte hangi hedefe göre karar? |
|---|---|---|
| Başlangıç/minimum kg | 60 kg / 10 kg | 3 stil erişilebilir mi? |
| Kilo bantları | 40/80/120/220/320 kg | Kullanıcı değişimi görünür hissediyor mu? |
| Ağır min yürüyüş | 2,8 m/sn'ye yaklaşma | Bomba/arena mesafesine yetişme hakkı var mı? |
| Açlık | +0,50/sn; sprint +0,30/sn | Düşük kilo seçimi ve anti-kamp çalışıyor mu? |
| Kilo kaybı | yürüyüş −0,05/sn; sprint −0,25/sn | 60 kg → 40 kg 3–6 dakika hedefi gerçekçi mi? |
| Enerji | sprint −9/sn; hareket +4/sn; dinlenme +7/sn | Sonsuz sprint yok, bekleme sıkıcı değil mi? |
| Bomba uyarısı | 1,5–1,7 sn | 320+ kg'da makul kaçınma payı var mı? |
| Yemek ömrü | 22–32 sn | En uzak ulaşılabilir spawn pozisyonları adil mi? |
| Normal yemek sayısı | 12–20 aktif | Açlık ve rota çeşitliliği dengeleniyor mu? |
| 3 eylem AI | 54 ayrık durum / 162 Q-hücre | Görülebilir eğitim ve tekrar edilebilir test var mı? |
| Q-Learning | α≈0,15, γ≈0,90, ε başlangıç≈0,65 | Denemelerle öğrenme var, istismar yok mu? |
| Aynı anda canavar | 1–4 normal; dönemsel Şefbaşı | Uyarı yoğunluğu okunur mu? |
| Upgrade ritmi | ~3, 6, 10 dk ve sonrası seyrek | Menü akışı bölüyor mu? |
| Skor kombo | ×1,2 / ×1,5 / ×1,8 | Tek tür farm'ı mı, çeşitliliği mi ödüllendiriyor? |

**Oyun testine dayalı revizyon disiplini:** Sayısal ayarlar değişebilir; yeni bir metre, yeni saldırı, yeni para, yeni boss veya yeni oyun modu eklenmesi **özellik/ürün tasarım değişikliğidir** ve ayrıca gerekçe gerektirir. Mekanik kararları her gün yeniden yazmayız.

# 33. Tam oyun sonrası ders sürümü türetme kararı

**Bu belge bir aylık ödevin değil, oyuncuya yayımlanmasını istediğimiz tamamlanmış oyunun hedef tasarımıdır.** İlk iş, buradaki ürün kimliğini iki kişi için anlaşılır ve kararlı hâle getirmektir. Tam GDD onaylanınca ayrı bir **Ders Projesi / Vertical Slice Kapsamı** hazırlanır; öğretim görevlisinin AI eğitimi, üç eylem, menü, ses, animasyon, GitHub/PR/CI, yayın ve sunum koşullarını karşılayan bir aylık uygulama seçilir. Ders sürümünde bazı içerikler henüz bulunmasa da bu ana GDD silinmez veya küçültülmez.

**Bir sonraki belgede (şu belgenin yerine değil):** İki kişilik iş bölümü, dört haftalık teslim takvimi, ilk oynanabilir sürüm tanımı, kabul testleri, teknik branch yapısı, GitHub kanıtları, itch.io build, video ve paylaşım bağlantıları. O planın başlatılması için artık tam oyunun amacı, en kritik mantık sözleşmeleri ve tutarlı dünyası belirlenmiştir.

# 34. Tam oyun deneyiminin örnek sahneleri (oyuncunun göreceği şey)

Bu sahneler zorunlu script/cutscene değil; sistemlerin **kendiliğinden üretmesini istediğimiz deneyim örnekleridir**.

**Sahne A — İlk iştah:** 60 kg bir oyuncu Kebap Sokağı'nda iki lahmacun, bir tavuk toplar; HUD'da kilo hareket eder, karakterin yürüme animasyonu hafif değişir, Belly Slam ile Lokmacı'yı iter. İlk kez oynayan kişi *'yedikçe gerçekten değişiyorum'* der. Ani bir ışınlanma veya zorlama kamera yakınlaşması yoktur.

**Sahne B — Hafif kaçak:** Oyuncu çorba/salata seçerek ve koşarak 40 kg altına iner; Belly Slam kapanır, daha hızlı döner, son saniye bombadan kaçıp rare yemek alır. Kalori kıtlığı değil **bilinçli zayıf savaş-güçlü hareket** tercihi oynar. Hareketin yüksek skor getirmesi mümkündür; oyun onu yeniden ağırlaşmaya zorlamaz.

**Sahne C — Dev İskender krizi:** 300 kg oyuncu Şölen Sahnesi'nde dev İskender'i 3 aşamada yiyor. İki lokmada sos sıçrar, göbek gecikmeli sallanır, kilo artar. Üçüncü lokmaya yaklaşırken bomba uyarısı belirir. İptal edip kaçarsa iki lokmanın hakkını tutar; kalırsa son ödülü alabilir ama savunmayı doğru zamanlamalıdır. Bu seçim *risk/ödül, komedi ve fizik* sistemlerini tek anda yaşatır.

**Sahne D — Açgözlü rakip:** Nadir antrikot duyurulur. Hızbaz yakındaki işaretli yemeğe oyuncudan önce davranır; oyuncu onu Belly Slam ile sersemletip yemeği düşürür; aynı anda Şefbaşı alana girmek üzereyken tabağı alma kararı verir. AI'nın saldırı tercihi gerçek Q-modelden; yemeği kapma yerel hareket/temas kuralından gelir. Oyuncuya **'çalma davranışını öğrendi' diye yalan söylemeyiz**.

**Sahne E — Canavar davranışı değişti:** Aynı kullanıcı uyarılar gelir gelmez erken kaçındığı için, model gerçek testlerde bu gözlem altında farklı bir saldırı tipinin ödülünü daha yüksek bulmaya başlamıştır. Seçim yüzdeleri değişir; oyuncu tek bir kaçış numarasına aşırı güvenemediğini fark eder. Bu sonuç garanti edilmiş sinematik değil; ölçülebilir öğrenme gerçekleşirse ortaya çıkan bir deneyimdir.

**Sahne F — 20. dakika:** Oyuncu 600+ kg, hız tabanı korunmuş; geniş Şok Dalgası ile alan açarken nadir yemek için erkenden pozisyon alır; kısa festival zirvesi oyunun tekdüzeliğini kırar. Canavar sayısı sonsuza çıkmadığı için performans çökmez. Skor ve risk hâlâ yemek kararına bağlıdır.

Bu örneklerdeki **ortak kural:** Her yeni sistem en az bir akılda kalıcı sahneyi güçlendirmeli. Vitrin değerindeki bir animasyon oyunun hızını sürekli kesiyorsa sadeleştirilir; sırf görkemli diye tutulmaz.

# 35. Düzenli canlı operasyon olmadan tekrar oynanabilirlik

**Dönüp dönüp oynama nedeni kozmetik satın almak değildir.** Rekabetin birincil kaynağı kişinin kendi tur rekoru; ikincil kaynak farklı kilo stratejilerini keşfetme; üçüncül kaynak canavarın eylem seçimlerinin seanslar arasında değişmesine karşı yeni taktikler denemedir. Görevler bu ana motivasyonlara hedef koyar, onların yerine geçmez.

**Görev tasarımı ilkesi:** '15 hamburger ye' gibi salt sayaçların yanına *'40 kg altında 4 dakika yaşa'*, *'3 farklı bölgeden 3 farklı yemek türüyle combo kur'*, *'1 dev ziyafeti hasar almadan tamamla'*, *'Şefbaşı öncesinde en az iki tehditten ustalıkla kaç'*, *'üç saldırının her biriyle yüzleş'* gibi oynama biçimi görevleri konur. Bir görevin ödülü güzelleştirme/başarım/kozmetik paradır, istatistik gücü değil.

**Tur sonunda üç çıkarım:** (1) Skorumu hangi yemekler/olaylar yükseltti? (2) Beni hangi durum öldürdü? (3) Önümüzdeki turda daha hafif mi, daha ağır mı oynayacağım? Ekran sayılarından bunları çıkarabilen oyuncu 'bir tur daha' demeye daha yatkındır.

**Anti-farm ilkesi:** Sonu gelmeyen roguelite turlarda ulaşılabilir tüm yükseltmeler tavanına varabilir. Bundan sonra yeni sonsuz istatistik katsayısı yerine kontrollü puan, kozmetik/başarım ilerlemesi ve festival zirvesi ile motivasyon devam eder. Her başarım sonrası sahte günlük giriş takvimi kurulmaz. İnternet bağlantısı olmadan oynanır; küresel skor sahtekârlığı sorunu gereksiz yere ürüne dahil edilmez.

**Yüksek skor adaleti:** Eğitimsiz başlanmış/önceden eğitilmiş profillerle oynanan yüksek skorlar ayrı kategoriye girer. Kendi kişisel AI'sını sıfırlamış oyuncu ile 500 eğitim saldırısı görmüş oyuncunun tur rekoru **aynı kişisel tabloda karşılaştırılabilir**, ama oyuncuya hangi AI durumu ile oynadığı ayrıca açıkça gösterilir. Resmî çevrim içi rekabet yoksa buna 'adil küresel rekabet' adı verilmez.

# 36. Üretim kalitesi: sanatsal kimlik, ses ve içerik kaynakları

**Görsel dil:** Renkli ama okunur **stylized 3D toon**, aşırı gerçekçi yiyecek/göbek fiziği değil. Arenanın beş bölgesi kendi paleti, tabela formu ve yiyecek silüetiyle 2 saniyede ayrılır. Yemekler oyunun iştah açıcı vitrini olduğu için (özellikle İskender sosu, Adana şişi, baklava tepsisi) basit şekil ve malzemelerle tanınır. Kamerada küçük görünen ekmek/lahmacun ayırt edilebilir olmalı; aşırı parçacık yiyeceği kapatmamalı.

**Karakter marka kimliği:** Tek bir kolay tanınan ana silüet, büyük mimikler, kilo değişimiyle birlikte tutarlı yüz oranları. Kostüm 'aynı karakterin farklı kıyafeti' gibi okunur, görsel göbek hareketi her kostümde yaşar. Animasyonlar utanılacak/alay edilecek beden değil, komik çizgi-film fiziği üzerine kurulur.

**Özgün ses ailesi:** Üç düşman saldırısı birbirinden farklı hazırlık sesi taşır. Küçük yiyecek kategorileri çıtır/yumuşak/soslu/ızgara/tatlı olarak gruplanır; her biri 3–5 varyasyon/pitch küçük değişim kullanır. Sık yenilen yiyecek sesleri müzikle yarışmaz. **Çiğneme sesi azaltma** ayarı temel kalite hedefidir. 320+ kg'da sadece ses şiddeti yükselmez; daha derin basış ve ritim/zemin karşılığı gelir.

**Müzik ritmi:** Menü neşeli tema; ana tur loop; festival zirvesinde katman eklenmesi; sonuçta kısa kapanış. Tehlike ikazı müziği gerektiğinde kısa düşürür. Mini-boss şovu canavarı gizlemez. Telifsiz diye rastgele kaynak kullanılmaz: sanat, model, VFX, font ve sesin her biri için ticari/yayın izni ve lisans kaydı tutulur. Gerçek marka/logoların izinsiz kullanımı yok; öğün adları genel yemek adlarıdır.

**Sahne kontrast sözleşmesi:** Oyuncu kontur/ayak zemini açık; bomba alanı çizgi/desen ve ses; yiyecek nadirliği biçim/parlaklıkla; enerji iksiri yiyecekten farklı ikon; canavarın çaldığı tabak benzersiz sahiplik işareti. Renk tek başına asla hayatta kalma sinyali değildir.

## 36.1 İsteğe bağlı rahatlık ve erişilebilirlik

UI ölçek, fare/gamepad ayarları, tuş atama, ekran sarsıntısı azaltma, ikincil göbek sallanmasını azaltma (salt görsel), VFX bütçesi, ses miks grupları, kritik olaylarda yazı/görüntü, foto-duyarlılık için düşük flaş, desteklenen çözünürlük seçenekleri, oyun duraklatma/alt-tab güvencesi. Buradaki seçenekler oyuncunun fiziksel hasar hesabını değiştirmez; gördüğü bilgi ve konforu iyileştirir.

# 37. Başlangıç denge deneyleri ve karşılaştırma yöntemleri

**Aşağıdaki sayılar 'bitmiş oyun dengesi' değil, nasıl test yapacağımızı gösteren örnektir.** Sistemi doğru kurmanın yolu sırayla açlık, kilo, enerji ve yiyeceği oyun hızına karşı ölçmektir.

**Deney 1 — Açlık:** 0,50/sn temel açlık, 60 sn'de 30 açlık demek. Bir salata −22 açlık gideriyorsa, yalnız salata yiyen ve sprint atmayan oyuncunun ortalama 1,4 salata/dakika yemesi kritik açlıktan kaçmasına yetebilir. Ancak haritada yiyecek seçmek/yetişmek zaman alır, canavarlar baskı yapar; oyunda bunu test ederiz. 'Açlığı her an kritik yapalım' demek oyunu daha iyi yapmaz.

**Deney 2 — Kilo:** 60 sn'nin 45 sn normal yürüme ve 15 sn sprint olduğu örnek tur parçasında kilo kaybı 45×0,05 + 15×0,25 = **6,0 kg/dakika**. Aynı sürede iki salata yenirse +0,8 kg ve net ~−5,2 kg, böylece 60 kg'dan 40 kg'a yaklaşık 4 dakika civarında inme mümkündür. Buna karşılık iki pizza +14 kg vereceği için aynı koşulda net +8 kg; iki stil gerçekten ayrılır. Bu örnek doğrudan gerçek tur temposu değildir, amaç sistemin matematiksel olarak **strateji değiştirilebilir** olmasıdır.

**Deney 3 — Ağır oyuncunun bomba kaçışı:** 2,2 m patlama yarıçapı ve 0,65 m hurtbox ile merkezden uzaklaşma yaklaşık 2,85 m. 2,8 m/sn ile 1,02 sn hareket gerektirir; 0,35 sn insan tepki payıyla **1,37 sn taban**. Bu nedenle önce 1,5–1,7 sn telegraph deneriz ve testte daha uzun gerekebilir. Gerçek çarpışma/hız verisi farklıysa formül güncellenir; telegraph gizli şekilde AI öğrenmesine göre kısaltılmaz.

**Deney 4 — Nadir yemeğe erişim:** 18 m ötede antrikot doğarsa 2,8 m/sn ağır yürüme hızıyla düz çizgide 6,43 sn; +1,6 sn yenme +2 sn karar payı = ~10,0 sn. Dolambaçlı yol/tehlike için 24 sn ömür adildir; 9 sn ömür o an için keyfi bir ceza olurdu. Açı/engel yüzünden yol 30 m ise 24 sn hâlâ test edilmelidir; spawn sisteminde **navpath uzunluğu** kullanılmalı.

**Deney 5 — AI:** 54 durum×3 eylem = 162 Q-hücresi. Oyun sırasında her durum eşit görülmez; modelin kaç farklı hücreyi gerçekten deneyimlediği kaydedilir. Global eylem ortalaması + az ziyaretli durumlarda yumuşak geri dönüş, ilk turlarda boşa öğrenme hissini azaltır. Test eğitimsiz ve eğitilmiş profiller için aynı rakip botu ve aynı dünya seed'iyle yapılır. Toplam düşman sayısı arttığı için daha çok isabet olursa 'AI öğrendi' sayılmaz.

**Denge düzeltme sırası:** (1) Kontrol güvenilirliği, (2) yiyeceğe erişim/tempo, (3) kilo stiline göre puan üretimi, (4) tehlike adaleti, (5) AI öğrenme ölçümü, (6) yükseltme ekonomisi, (7) ek içerik kozmetiği. Başka sırada yeni ses veya kostüm eklemek sorunlu ilk dakikayı kurtarmaz.

# 38. Tasarım riskleri ve net çözümler

| Risk | Olası hasar | Baştan alınan önlem | Başarısızlık işareti |
|---|---|---|---|
| Çok metrik, az karar | HUD kalabalık, zayıf eğlence | 3 ana kaynak, her birinin farklı görevi | Oyuncu göstergeleri görmezden gelir |
| Ağır form çok yavaş | 320 kg yalnız ceza olur | 2,8 m/sn hız tabanı, güçlü alan kontrolü | 320+ turlar kısa/sinir bozucu |
| Hafif stile ulaşılmaz | Tek gerçek strateji ağırlaşma | Gerçek kilo kaybı ve düşük kg yemekleri | Kimse 40 kg altını seçmez |
| AI yalnız rastgele gibi | Oyunun ana vaadi çöker | 54 durum, gerçek eğitim, lokal log | Seçim yüzdeleri/ödül değişmez |
| AI oyuncuyu eziyor | Kalıcı öğrenme ceza olur | Uyarı, threat budget, reset, keşif | Eskiden kaçılabilen saldırı imkânsız olur |
| Yemek teması zayıf | Oyun sıradan shooter olur | Puanın çoğu yemekten, yiyecek rekabeti | Oyuncu yemek yerine sadece öldürür |
| Uzun animasyon sinir bozar | Komedi dur-kalk olur | Küçük lokma yürürken, dev tabak iptal | Oyuncu şölenleri görmezden gelir |
| Tekdüze sonsuz tur | 10 dakika sonra tekrar | Festival zirvesi, çeşit/rota hedefi | Uzun turda 'yeni şey olmuyor' denir |
| Çok efekt okunurluğu yok eder | Haksız hasar ve yorulma | Kontrast önceliği, düşük VFX modu | Tehdit işareti görülemiyor |
| İçerik sayısı mühendisliği boğar | Geliştirme durur | Veri odaklı içerik; önce davranış doğrulanır | Her yiyecek yeni script ister |
| Kayıt uyumsuzluğu | AI/kozmetik veri kaybı | Dosya şeması, yedek, ayrı profil | Bir güncellemeden sonra sıfırlanır |
| Görünür öğrenme iddiası yanlış | Güven kaybı | Öğrenme metriklerini dürüst göster | Kod yalnız zorluk artırır |

**Oyunu şişirmeme ilkesi:** Yeni bir özellik ancak (i) çekirdek üç karardan birini değiştirecek, (ii) kolay öğretilecek, (iii) mevcut sisteme veri/etkileşim olarak bağlanacak ve (iv) en az bir yeni ilginç oynanış anı üretecekse kabul edilir. Bu tasarıma düşman türü, para sistemi veya ek metre eklemek için **gerekçe** istenir.

# 39. GDD sürüm kaydı: V1.0 → V1.2

**Yeniden düzenlenenler:**

- **Açlık/enerji/kilo** birbiriyle ölçülebilir ilk prototip katsayılarına bağlandı; hafif oyun stratejisi açılış 60 kg'dan erişilebilir tutuldu.
- **Ağır hareket** logaritmik/azalan getirili hız-görsel eğrisine ve gerçek karşı oyun kurallarına bağlandı. 320+, 1.000+ hareket kilidi yok.
- **Yetenek eşiği** kilo düşünce geçici kapanma, ±3 kg histerezis ve ayrı tuş olmayan Mega Belly Slam ile netleştirildi.
- **Yemek ömürleri** kritik biçimde düzeltildi: nadir yemekler keyfi 9–12 sn'de kaybolmaz. Dev tabaklar tüm kilo sınıflarına açık, aşamalı, iptal edilebilir ve her lokma tek ödüllü.
- **Canavar yiyecek yarışı** ana temaya bağlandı; fakat Q-Learning'in gerçekte ne öğrendiği konusunda iddia dürüst tutuldu.
- **Q-Learning durumu** örnek 486'dan ilk eğitim için daha örneklenebilir 54 duruma indirildi; geçerli aksiyon maskeleme, ödül kredisi, global yedek değer, test ve kayıt sürümü açıklandı.
- **AI adaleti** belirgin telegraph, gerçek kaçış hesabı, koordinatör sınırı ve ayrı dünya zorluğu ile netleşti.
- **Festival zirvesi** sonsuz tur temposunu çeşitlendirdi; canavar spam'ı çözüm olmaktan çıkarıldı.
- **Combo** çeşitlilik ve tek olay ödülüyle, **upgradeler** 'Şefin Teklifi'yle yeniden düzenlendi.

**Bilinçli çıkarılanlar:** Soğutucu jel (tek olaylık niş eşya), combo saati (Combo Ustası ile yineleniyor), anlık Festival işareti (Lezzet Sezgisi'yle yineleniyor), harita içi kiosk (aksiyon/satın alma gerilimi şişiyor). **Başka hiçbir tam oyun ana sistemi sırf bir aylık teslim var diye çıkarılmadı.**

**Korunan kimlik:** 3D izometrik, tek oyunculu, sonsuz hayatta kalma; 10 kg alt sınır/sınırsız üst; üç gösterge + kalpler; geniş kebap/yemek kataloğu; Belly Slam, Shockwave, kaçınma; canavara hasar ve öldürme; üç AI kontrollü saldırı; öğrenmenin kalıcı olması; eğitimli/eğitimsiz model; beş bölge; dinamik etkinlik; oyuncunun göbek dönüşümü; tur yükseltmeleri; görev/başarım/kozmetik; yerel Windows oyunu.

## 39.1 v1.1 → v1.2 son denetim düzeltmeleri

- **Hafif oyuncu** artık saldırısız kalmaz: bütün ağırlıklarda zayıf **Omuz Atışı** vardır. Böylece 10–39 kg'da yiyeceğini kaptıran oyuncunun en az bir aktif müdahalesi olur; Belly Slam/Shockwave eşikleri önemini korur.
- **Kilo yetenek açılma/kapanma kuralı** ilk açılış 40/80, kapanış 37 altı/77 altı, yeniden açılış 40/80 biçiminde tek, açık sözleşmeye döndü. Önceki 40–43/80–83 belirsizliği kaldırıldı.
- **Beş dev yemek** gerçek veri profili kazandı: üç aşamalı toplam puan/kilo/açlık/enerji, tüketim süresi ve erişim temelli ömür. 300 kg imza sahnesinin tipik ağır turlarda erişilebilir olması ölçülecek.
- **Normal yemekler** anında puanlanır; kısa yeme animasyonu yalnız sunumdur. **Dev ziyafet** ise ancak tamamlanan lokmaya ödül verir. Combo da aynı tekil kayıt olayına bağlıdır; çift ödül ve animasyon yarışı çelişkisi kapandı.
- **AI 54 durumunu** koruyup sol/sağ kaçış yönü yerine saldırıya verilen erken/geç tepki kullanır. Böylece Q'nun gerçekten farklı saldırı verimi gözlemleyebileceği bağlam hedeflenir; modelin öğrenmediği yön tahmini oyuncuya vaat edilmez.
- **Görevler** 8–18 dakikalık tipik turla uyumlu hâle getirildi; uzun '15 hamburger' sayacı birikimli başarıma taşındı.
- **İlk tam yayının zorluğu Standart** olarak sabitlendi; öğrenme profili seçimi bundan bağımsızdır. Diğer zorluk modları mevcut içeriğe yanlışlıkla dahil edilmez.
- **Üretim öncesi gerçek test gerekliliği** değişmedi: bu belge nihai oyuncu eğlencesinin garanti belgesi değil, ekip için tutarlı uygulanacak tasarım referansıdır.

# 40. Son tasarım kontrolü: çelişki ve tamamlanma matrisi

| Kritik soru | V1.2 kararı | Uygulamada kanıt |
|---|---|---|
| 60 kg'dan hafif stratejiye geçilir mi? | Evet, bilinçli yiyecek ve hareketle hedef 3–6 dk | Kilo/enerji simülasyonu |
| 320+ kg'da oyuncu hareket eder mi? | Evet, hız pozitif tabanda | Hız testi 320/600/1000/10000 kg |
| Büyük göbek kapıyı tıkar mı? | Hayır; görsel deformasyon ≠ navigasyon collider | Yüksek kilo harita rotası testi |
| Kilo azalınca yetenekler ne olur? | İlk açılış/yeniden açılış 40/80, kapanış 37 altı/77 altı | 36,9/37/39,9/40 ve 76,9/77/79,9/80 sınır testi |
| Enerji bitince oyuncu ne yapar? | Yürür, yemek yer, yavaş yeniler | 0 enerji test sahnesi |
| Açlık her tur anlamlı mı? | Anti-kamp ve yiyecek kararı; sürekli yiyene kriz dayatılmaz | Üç oyuncu stili deneyi |
| Nadir yiyeceğe ağır oyuncu erişebilir mi? | Ömür yol mesafesiyle doğrulanır | Spawn/path uzunluğu testi |
| Dev ziyafet çift ödül verir mi? | Hayır, lokma ID başına tek kayıt | F/dodge/expire/HP stres testi |
| Dev ziyafet 20 kg'da mümkün mü? | Evet, animasyon farkı var | Hafif ve ağır bitirme testi |
| Beş dev ziyafetin ödül ve ömür kuralları açık mı? | Evet, üç aşama toplam ödüle eşit, ömür yol ile doğrulanır | Tüm 5 türde kısmi lokma / ağırlık / ulaşım testi |
| Hafif oyuncu çalınan yemeğe müdahale edebilir mi? | Evet, düşük hasarlı Omuz Atışı her kiloda açık | 10 kg ve 39 kg saldırı/geri kazanım testi |
| Üç canavar saldırısını kim seçer? | Aynı Q-Learning modelinin kararı | Karar logu ve kod denetimi |
| Koordinatör saldırıyı gizlice belirler mi? | Hayır, sadece zaman/tehdit bütçesi | Aksiyon maskesi ve koordinatör testi |
| Canavarın yemek çalmasını Q öğrendi mi? | Şimdilik hayır; ikisi ayrı mekanizma | UI/rapor anlatım kontrolü |
| Birden çok canavar aynı hafızayı kullanır mı? | Evet, tek Q tablosu, ayrı giriş gözlemleri | Çoklu saldırı güncellemesi |
| Pretrained base'e yazılır mı? | Hayır, salt okunur paket + ayrı uyarlama | Dosya hash testi |
| Oyun sonunda kilolar/upgrade/AI ne olur? | Kilo/upgrade sıfırlanır; AI ve kozmetik kalır | GameOver→Replay testi |
| Dünya zorlaşması AI öğrenmesi midir? | Hayır, iki sistem ayrı | Seed sabit karşılaştırmalı deney |
| Sonu gelmeyen tur düşman spam'ına mı döner? | Hayır, sınırlı aktif sayı + festival ritmi | 20–40 dk stres turu |
| Kozmetik güç kazandırır mı? | Hayır | Profil/istatistik karşılaştırması |
| Tam oyun ile ödev kapsamı karıştırıldı mı? | Hayır, ayrı ikinci belge gerekir | GDD başlığı ve sürüm metni |

**Son durum:** Bu doküman **ekipçe paylaşılabilecek, tasarım açısından denetlenmiş bir tam oyun hedefi** tanımlar. V1.2 tasarım referansı olarak onaylanabilir; bir aylık ödev planı ve bütün oyun prototipi bunun ayrı türevleridir. Oynanışın 'mükemmel' olduğunu doğrulamaz: hedef ancak Unity prototipi, tekrar tekrar tur testi ve gerçek oyuncu davranışıyla doğrulanabilir. İki geliştiricinin aynı tasarımı okuması için kural boşlukları, açık riskler ve ölçüm yöntemleri yazılmıştır. **Bundan sonraki çalışma bu GDD'yi yeniden hayal etmek değil, ölçerek gerçekleştirmek** olmalıdır.

# Geliştirme günlüğü

## 21 Kasım 2026 · Aşama 0

- Ders GDD v1.0 ilk oynanabilir sürümün kapsamını belirler. Tam oyun GDD v1.2 aynı projenin ilerideki tasarım referansıdır.
- Windows masaüstü hedefi için Unity 6.3 LTS ve Universal 3D şablonu seçildi. Kesin Editör sürümü `ProjectSettings/ProjectVersion.txt` üzerinden paylaşılır.
- GitHub’da özel repo ve başlangıç README commit’i oluşturuldu. Unity kurulumu ve ekip altyapısı ayrı `setup/unity-project` dalından incelenir. Teslimde repo herkese açılmalıdır.
- İkinci üyenin katılımı kendi GitHub hesabıyla daha sonra yapılır. Sahne entegrasyonu, ilgili Issue’nun o anki sahibine aittir.
- İlk Actions iş akışı lisans sırrı gerektirmeyen .NET testlerini çalıştırır. Varlık, sahne ve PlayMode kontrolleri Unity Test Runner’da doğrulanır. Barındırılan Unity CI lisansı sağlandığında ayrıca değerlendirilir.

- Hub'da oluşturulan proje Unity 6000.3.29f1 ile açıldı. `SampleScene` yüklendi. URP 17.3.0, yeni Input System, Force Text ve Visible Meta Files doğrulandı.
- Şablonun isteğe bağlı Unity AI Assistant paketi Package Manager ile çıkarıldı. Proje yerel olarak oluşturuldu.
- Yerel .NET 2/2, Unity EditMode 2/2 ve PlayMode 1/1 geçti. Unity testleri aynı kaynakların geçici, başsız test kopyasında çalıştırıldı.

## 22 Kasım 2026 · Aşama 1A

- Kalıcı `Gameplay` sahnesi eklendi ve Build Profiles sahne listesinde ilk etkin sahne oldu. Büyük Açık Büfe'nin 28 × 24 m arenasında dört çarpışmalı duvar, üç tezgâh, değiştirilebilir 3D yer tutucular ve mevcut URP ile uyumlu malzeme ve ışıklandırma var. Sahne ve prefab sahipliği Issue #2'de kaydedildi.
- `Player` prefabı mevcut Input System varlığındaki Move ve Sprint eylemlerini kullanır. WASD kamera düzleminde hareket ettirir. Çapraz giriş normalize edilir, iki Shift tuşu sprinti etkinleştirir ve oyuncu kademeli hızlanır, durur ve yön değiştirir. 60 kg başlangıç referansına 5,9 m/sn ve 1,25× sprint ayarlandı. Hareket bileşeni sonraki aşamalarda dışarıdan hız ölçeği ve sprint izni alabilir.
- Perspektif kamera 48° eğim ve 45° yatay açıyla yumuşak takip eder. Takip sınırları oyuncuya arena köşelerinde kadraj payı bırakır. Kamera mesafesi ileride dışarıdan ölçeklenebilir.
- Unity 6000.3.29f1 ve Direct3D 11 ile EditMode 4/4, PlayMode 7/7 geçti. PlayMode gerçek Gameplay sahnesini yükledi. Tuşlar, çapraz hız, sprint, dönüş, duruş, tezgâh çarpışması, dört duvar ve güneybatı köşesindeki kamera kadrajı doğrulandı. Son koşuların Unity derleyici ve çalışma zamanı hata sayısı 0.
- Yerel .NET Release testleri 7/7 geçti. Bu koşu Unity'den bağımsız olarak repo kontrollerini ve oyunla aynı C# hız hesabını test eder.

## 22 Kasım 2026 · Aşama 1B

- Issue #4 kapsamında `Gameplay` sahnesine `GameClock`, `Player` prefabına `PlayerDodge` eklendi. Mevcut Input System varlığı Space tuşunu `Player/Dodge` eylemine bağlar. Kaçınma, giriş varsa kamera düzlemindeki yönü, aksi halde karakterin bakış yönünü kilitler. Yürüyüş, sprint ve kaçınma aynı `CharacterController` üzerinden çarpışır.
- Başlangıç ayarları 0,22 sn süre, 12 m/sn hız, en çok 2,64 m mesafe ve başlangıçtan itibaren 1,8 sn cooldown. Space basılı kalınca yeni kaçınma başlamaz. 18 enerji değeri Inspector'da yapılandırılır. Gelecekteki oyuncu sistemleri kaçınma iznini ve mesafe ölçeğini değiştirebilir. `DodgeStarted` başarılı başlangıcın simülasyon zamanını ve yönünü bildirir.
- `GameClock` geçen simülasyon süresini ve kare adımını sunar. Duraklatma Unity `timeScale` değerini sıfırlayarak fizik, hareket, kamera ve cooldown süresini dondurur. Devam etme ve sahneden çıkma önceki zaman ölçeğini geri yükler. Duraklatılmışken basılan Space devam ederken işlenmez.
- Unity 6000.3.29f1 ile EditMode 5/5, PlayMode 13/13 geçti. PlayMode, Gameplay sahnesini ve önceki WASD, sprint, kamera ve arena sınırı testlerini de çalıştırdı. Yerel .NET Release 10/10 geçti. Cooldown eşiği ve uzun karede kaçınma süresi aynı C# kaynağıyla ayrıca test edildi.
- Gameplay sahnesi Unity Editor Game ekranında görsel olarak kontrol edildi. Aynı açık Editor oturumunda Test Runner, sanal Input System klavyesiyle PlayMode koşusunu 13/13 tamamladı. Console 0 hata ve 0 uyarı gösterdi.

## 22 Kasım 2026 · Ortak geliştirme sırası

- P0 görev sırası ve güncel görev durumları [ortak sıra dosyasında](SHARED_TASK_QUEUE.md) tutulur. Üstlenme, inceleme ve devir kuralları [ekip iş akışındadır](TEAM_WORKFLOW.md).
- Aşama 0, 1A ve 1B'nin `main` dalına birleştirildiği GitHub'da doğrulandı. Sonraki P0 işinde kaynak çekirdeği Aşama 2A, yetenekler ve HUD Aşama 2B olarak sıralandı. Aşama 2A Issue'su atanmadan açıldı. [Altyapı Issue #6](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/6) · [Aşama 2A Issue #7](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/7)

## 22 Kasım 2026 · Aşama 2A

- `PlayerStats` kilo, açlık, enerji ve sağlığın Unity tarafındaki tek erişim noktasıdır. Saf C# `PlayerResources` kuralları Unity ve .NET tarafından paylaşılır. Player prefabı `PlayerStatsBalance` varlığını, Gameplay sahnesi de bileşenin GameClock bağlantısını tutar.
- Başlangıç 60 kg, 20 açlık, 100 enerji ve 5 kalp. Kilo 10 kg altında kalamaz. GDD formülü 60 kg'da 5,891 m/sn, 10.000 kg'da 2,812 m/sn verir. Yürüme ve sprint kaynak değişimleri çarpışma sonrası yatay yer değiştirmeye dayanır. Enerji tükenince yürüyüş ve yenilenme sürer. Sprint için yeni bir Shift basışı gerekir.
- Başlayan kaçınma 18 enerji harcar ve 1,8 sn cooldown kullanır. Reddedilen giriş enerji harcamaz. Tam açlıkta geçirilen her 12 simülasyon saniyesi bir kalbe mal olur. Savaş hasarı 1,2 sn koruma başlatır. İki kaynak aynı karede can düşüremez. Ölüm bir kez bildirilir, kaynak ilerleyişini durdurur ve aktif kaçınmayı temizler.
- Duraklatma kaynakları ve iki hasar zamanlayıcısını GameClock ile dondurur. `ResetForRun()` başlangıç kaynaklarını ve kaynak zamanlayıcılarını geri yükler. [Issue #7](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/7) · [PR #9](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/9)
- Unity 6000.3.29f1 ile EditMode 6/6 ve PlayMode 19/19 geçti. PlayMode gerçek Gameplay sahnesinde Input System sanal klavyesini kullandı ve önceki oynanış testlerini de çalıştırdı. Açık Editor Game ekranında arena ve PlayerStats bağlantıları incelendi. Unity Console 0 hata ve 0 uyarı gösterdi. Yerel .NET Release 27/27 geçti.

## 22 Kasım 2026 · Aşama 2B

- Gameplay sahnesinde Sol Tık Omuz Atışı (6 enerji, 1,2 sn), Q Belly Slam (24 enerji, 5 sn) ve E Shockwave (36 enerji, 9 sn) kullanılır. Space kaçınma 18 enerji ve 1,8 sn olarak korunur. Belly Slam 40/37 kg, Shockwave 80/77 kg eşiklerini izler. GameClock cooldown ve efekt sürelerini yönetir. Duraklatma girdileri atılır, ölüm yeni kullanımı kapatır ve hayatta kalma süresini sabitler. `ResetForRun()` kilitleri, cooldown'ları, süreyi ve hedefi başlangıç durumuna getirir.
- Antrenman hedefinin 12 HP'si vardır. Omuz Atışı 1 hasar ve hafif itme, Belly Slam 3 hasar ve 0,8 sn sersemletme, Shockwave 2 alan hasarı ve dışa itme uygular. Aynı hedefin birden çok collider'ı tek isabet sayılır. Katı geometri isabeti engeller. Etkiler `IAttackTarget` ve `AttackHit` üzerinden iletilir.
- Unity UI HUD'u gerçek kaynakları, beş kalbi, yetenek durumlarını ve hayatta kalma süresini gösterir. Skor başlangıçta 0'dır. Kırmızı ceketli şefin `Replaceable Player Visual` dalında yalnızca görsel oranlar değişir. İki terimli, azalan marjinal artışlı eğri 16/26/36 kg arasında ve 320 kg sonrasında da artar. Play Mode'da görsel bileşenin Inspector'ı 16–2.000 kg örneklerini ve özel kilo girişini sunar.
- Sekiz özgün PNG'nin SHA-256 değerleri Masaüstü kaynaklarıyla eşleşir. 01–04 şef, kilo görünümü, HUD ve VFX'e temel olur. 05–08 stadyum, yemek ve Lokmacı için sonraki aşamalarda kullanılacak konseptlerdir. [Issue #10](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/10) · [PR #11](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/11) · [Görsel yön (tarihsel)](https://github.com/musabemiroztop-dev/DontFeedTheBeast/tree/e2a4b54e564e36d7b982056ea82901d29b672553/Docs/VisualReferences/Asama_2B)
- Unity 6000.3.29f1 EditMode 12/12, PlayMode 30/30 ve yerel .NET Release 32/32 geçti. PlayMode gerçek Gameplay sahnesinde sanal fare ve klavyeyle yetenekleri, hedefi, HUD mesh'lerini, collider ayrımını ve önceki hareket testlerini doğruladı.
- Unity Editor Game View'da HUD, üç saldırının efekt kayıtları ve 16/26/36/60/80/120/220/320/500/1.000/2.000 kg örnekleri kaydedildi. Play Mode Console sayaçları 0 hata ve 0 uyarı gösterdi. Nihai karakter ve HUD görünümü ekip onayı bekleyen prototiptir.

### PR #11 kod inceleme düzeltmesi

- Üç saldırının enerji, bekleme süresi, hasar, menzil, itme ve sersemletme ayarları Player prefabındaki `PlayerAbilities` bileşeninde düzenlenir. Başlangıç değerleri ve GDD kilo eşikleri korundu. Oyun, HUD ve efektler aynı ayarları kullanır.
- Cooldown ancak enerji harcaması başarılı olursa başlar. Başarısız harcama hedefe ve efektlere ulaşmaz. Kaynak değişikliği bildiriminden aynı saldırı yeniden çağrılırsa ikinci harcama engellenir.
- Unity 6000.3.29f1 EditMode 16/16, PlayMode 32/32 ve yerel .NET Release 34/34 geçti. Gameplay sahnesinde prefab kaynağı, GameClock ve Input Actions bağlantıları doğrulandı. PlayMode testi düzenlenen altı değerin saldırıya ve HUD için sunulan duruma yansıdığını doğruladı.
- Açık kullanıcı oturumu korunarak ayrı proje kopyasında Gameplay açıldı. Son Play Mode Console kontrolü 0 hata ve 0 uyarı verdi.

## 22 Kasım 2026 · Aşama 3

- Gameplay sahnesine üç tribün katı, seyirciler, kemerler, büyük yarışma ekranları, bayraklar, tezgâhlar ve renkli ışıklar içeren kolezyum prefabı eklendi. Önceki oynanabilir alanın çarpışmaları korundu. İzometrik kadraj için kamera görüş açısı 48°'den 54°'ye çıkarıldı. Tekrarlanan dekorlar ortak malzeme ve birleştirilmiş mesh'ler kullanır.
- Mimari için 05 Arena Gladyatör Stadyumu, ekran ve dekor için 06 Arena Yarışma Atmosferi, modeller için 07 Yemek Modelleri Tarz referans alındı. Arena ve yemekler stilize prototip varlıklardır. [Görsel yön (tarihsel)](https://github.com/musabemiroztop-dev/DontFeedTheBeast/tree/e2a4b54e564e36d7b982056ea82901d29b672553/Docs/VisualReferences/Asama_3)
- Ekmek, Salata, Mercimek Çorbası, Hamburger, Pizza, Adana Kebap ve İskender Kebap ayrı `FoodDefinition` kayıtları ve 3B prefablar kullanır. Skor ve kaynak etkileri Ders GDD tablosundan, haritada kalma süreleri Ders GDD'nin yönlendirdiği Tam Oyun GDD tablosundan alındı.
- 16 spawn noktası arasından geçerli olanlar seçilir. Kota 7, eksik kotayı doldurma aralığı 1,6 simülasyon saniyesidir. Yemekler bitişe 4 saniye kala uyarı halkası gösterir. Toplama skor ve oyuncu kaynaklarını bir kez günceller. GameClock duraklatıldığında süreler donar. Tur sıfırlandığında aktif yemekler ve skor temizlenip başlangıç kotası yeniden doldurulur. [Issue #12](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/12)
- Unity 6000.3.29f1 EditMode 24/24, PlayMode 35/35 ve yerel .NET Release 40/40 geçti. Ayrı proje kopyasında Game View'da tribünler, yarışma ekranları, yedi yemek ve süre sonu uyarı halkaları görüldü. Play Mode Console 0 hata ve 0 uyarı gösterdi. Game View kontrolü başlangıç kadrajıyla sınırlıydı. Toplama, reset ve GameClock pause otomatik PlayMode testlerinde doğrulandı. [PR #13](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/13)

## 23 Kasım 2026 · Aşama 3 kolezyum iyileştirmesi

- Dört duvarın iç yüzleri arasındaki oynanabilir saha 28 × 24 m'den 40 × 34 m'ye çıktı. Zemin alanı 672 m²'den 1.360 m²'ye büyüdü (%102,4 artış). Kuzeydoğudaki Paprika tezgâhı merkez bağlantısını koruyor, Mint ve Honey tezgâhları yan rotalara taşındı. Tezgâh süsleri ve zemin mozaiği collider kullanmaz.
- Merkezde şef şapkası mozaiği, taş geçiş şeritleri ve yemek konumu halkaları var. Çarpışmasız taş avlu, saha ile tribünlerin tabanını birleştiriyor. Kolezyumun yuvarlatılmış dış hattında katmanlı tribünler, ana kapı, kemerler, sütunlar, kuleler, yemek temalı ekranlar, sancaklar ve festival ışıkları yer alıyor. Güneybatıdaki düşük tribünler, oyuncu duvara yaklaşırken kamera görüşünü açık tutmak için kullanılıyor.
- Kalabalık farklı baş, gövde ve kol siluetleriyle oluşturuldu. Tribün mimarisi dört, hareketli seyirciler sekiz birleştirilmiş mesh grubu kullanıyor. Hareket hafif grup tezahüratı olarak uygulanıyor. Ekranlar ve festival süsleri stilize prototip geometriler.
- İlk sahne yüklenişi 72 m uzaktan başlayan 2,75 saniyelik geniş açıyla açılıyor. GameClock bu sırada simülasyonu, girişleri ve yemeklerin ilk dolumunu bekletiyor. HUD takip kamerasına geçildiğinde gösteriliyor. Kullanıcı duraklatması kamera geçişini de durduruyor. Normal takip 45° yönü koruyor, hedef mesafesi 16,5 m, görüş açısı 54° ve takip sınırları 17 × 14,6 m yarı genişlik/derinlik.
- 16 aday yemek noktası yeniden dağıtıldı. Başlangıç dolumu merkeze yakın rotaları kapsıyor. Yedi yemek, aktif kota, skor, kaynak etkileri, yok olma ve yeniden doğma süreleri mevcut kuralları izliyor. [Issue #14](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/14)
- Unity 6000.3.29f1 ile EditMode 25/25 ve PlayMode 37/37, yerel .NET Release 40/40 geçti. Dört sınır, yüksek kiloda köşe kadrajı, tüm yemek adaylarının zemin ve açıklık kontrolü, toplama, skor, kaynaklar, pause, reset ve açılış geçişi otomatik testlerde doğrulandı.
- Game View'da en yüksek mimari nokta 15,22 m olarak ölçüldü. 12 stadyum renderer'ı ve başlangıçta yedi aktif yemek görüldü. Son izole Play Mode Console ölçümü 0 hata ve 0 uyarı verdi. [Açılış](ReviewEvidence/Stage3Coliseum/01-wide-intro.png) · [Oynanış](ReviewEvidence/Stage3Coliseum/03-follow-and-food.png) · [Tribünler](ReviewEvidence/Stage3Coliseum/05-grandstand-crowd.png)

### PR #15 inceleme sonrası ayarlar

- Yemekler 16 sabit nokta yerine dört duvar collider'ının iç yüzlerinden ve arena zemininden türetilen alanda sürekli X/Z örnekleriyle doğuyor. Örneklerin %55'i merkez ağırlıklı, %45'i tüm alanda eşit dağılımlı. Arama yemek başına 32 denemeyle sınırlı. Zemin, engel açıklığı, oyuncuya en az 2 m ve diğer yemeklere en az 2,2 m mesafe doğrulanıyor. Test seed'i aynı koşullardaki yerleşimi tekrar üretiyor. Normal resetler aynı rastgele akışı ilerletiyor. Sabit turkuaz zemin işaretleri kaldırıldı. Yedi yemek, aktif kota, GDD değerleri, toplama ve süre sonu işaretleri korundu.
- Güneybatı tribünü dört katlı hale geldi. Geniş açıda bütün mimari görünür. Takip kamerası saha düzleminin dışındayken oyuncu, görünür yemekler, antrenman hedefi ve saha görüş ışınlarını örten üst parçalar geçici olarak gizleniyor. Alt mimari yerinde kalıyor. Seyirciler 12 birleşik mesh ve ortak shader kullanıyor. Shader her seyirci için farklı faz, hız ve genlik uygular. Ayaklar sabit, bazı seyirciler hareketsiz. Hareket normal oyunda simülasyon saatini, açılışta ölçeklenmemiş zamanı izliyor. Kullanıcı oyunu duraklatınca seyirciler de duruyor.
- İlk Play, sahne yüklemesi ve tur sıfırlaması 0,9 saniyelik geniş bekleme dahil yaklaşık 3,6 saniyelik açılış başlatıyor. Uzun kareler açılışı atlayamaz. Kamera yaklaşırken girişler, kaynaklar ve yemek yaşam süreleri duruyor. HUD kontrol başladığında görünür. Kullanıcı pause durumu ayrıca korunuyor.
- Prototip dengesi PlayerStatsBalance üzerinde yürüyüşte 0,08, sprintte 0,50 kg/sn. Sprint maliyeti 9 enerji/sn, yürüyüş yenilenmesi 4 enerji/sn olarak korundu. 50 ms adımlı, yemeksiz, tam enerjiye kadar yürüyerek toparlanılan modelde 60 kg'dan 40 kg'a iniş önce yaklaşık 177 sn, yeni ayarlarda 82 sn. Bu modelde yeni ayarla eşikte açlık yaklaşık %71. Altı saniyelik kesintisiz sprintte 3 kg kayıp var. Q için 40/37 ve E için 80/77 kg histerezisi, doğrudan alt eşiğin altına geçene kadar korunuyor. HUD kilosu tek ondalık gösteriyor. GDD ve ortak görev sırası önceki haliyle duruyor.
- Unity 6000.3.29f1 EditMode 25/25 ve PlayMode 43/43, yerel .NET Release 47/47 geçti. Son Game View oturumunda Console 0 hata ve 0 uyarı gösterdi. İlk Play ve reset açılışı tekrarlandı. İki turda yedi yemeğin yerleşimi değişti. Güneybatı köşesinde 60, 80, 320 ve 2.000 kg örneklerinde yalnızca bir üst tribün bölümü gizlendi. Seyirci hareketi 0,65 saniye arayla iki karede kaydedildi. [Game View kayıtları](ReviewEvidence/Stage3Coliseum/Final)

## 26 Kasım 2026 · Aşama 3 sabit açılı kamera

- Gameplay takibi merkezde 50° eğim, 45° yatay yön ve 17 m mesafe kullanıyor. Kenarlarda kamera saha sınırının içinde kalarak yükseliyor. Perspektif kadraj gerektiğinde oyuncuya doğru kayıyor. Kamera konumu ve kadrajı yumuşatılır. Geniş açı açılışı, tribün ve seyirci renderer'ları ve oynanış dengesi korunur. [Issue #16](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/16)
- Unity 6000.3.29f1 EditMode 25/25, proje PlayMode 44/44 ve .NET Release 47/47 geçti. Dört duvar, dört köşe, dört kilo ve üç kamera seçeneği karşılaştırıldı. [Test ve görsel kanıt](ReviewEvidence/Stage3FixedCamera)

### PR #17 sabit yükseklik

- Son kamera açılıştan sonra 50° eğim, 45° yatay yön ve merkezde 17 m mesafe kullanır. Kamera sınırları sahanın her kenarında 2,4 m dışarıya alınmıştır. Konumun yatay bileşenleri sınırlanır ve perspektif kaydırması yumuşatılır. Game View turunda kamera yüksekliği merkez, duvar ve köşelerde yaklaşık 14,12 m ölçüldü. [Karşılaştırma kareleri](ReviewEvidence/Stage3FixedCamera)
- Game View'da şef merkezde, dört duvar ve dört köşede görünür kaldı. Güneybatıya yürüyüş ve sprintle dönüşte tribünlerin aniden kaybolması, kamera kırpılması veya titreme gözlenmedi. PlayMode testi 60, 80, 320 ve 2.000 kg için sabit takip yüksekliğini de kontrol eder.
- Son sürümde Unity 6000.3.29f1 EditMode 25/25, PlayMode 44/44 ve yerel .NET Release 47/47 geçti.

## 27 Kasım 2026 · Aşama 4 · Q-Learning ve saldırı kaydı

- `StateEncoder` yatay mesafeyi 4 ve 10 m, ağırlığı 80 kg eşikleriyle kodlar. Hareket, durma ve dev yemek ritüeli ayrı durumlardır. Unity adaptörü mesafe ve yatay hızı CharacterController'dan, ağırlığı PlayerStats'tan okur ve GameClock duraklamasında veya açılışta karar girdisi üretmez.
- Kaçınma tepkisi son beş geçerli uyarıya bakar. En az üç gözlem ve çoğunluk gerekir. Uyarının ilk yarısı erken, ikinci yarısı son an olarak sayılır. Uyarıyı çalıştıran saldırı aynı simülasyon saatinden başlangıç, bitiş ve ilk kaçınma zamanını verir.
- 54 × 3 Q tablosu sıfırdan başlar. Keşif ve eşitlik rastgele, seçim fiziksel eylem maskesiyle sınırlıdır. Alfa 0,15, gamma 0,90. Epsilon 0,65'ten başlar, her öğrenme güncellemesinde 0,995 ile çarpılır ve 0,08'de durur.
- Koordinatör seçimi politikadan alır ve her denemeye benzersiz AttackID verir. Kayıt tek sonucu kabul eder. HP isabeti +10, yalnız yerinden ettirme +1, kaçırma −3, kesilme −4 ve hasar korumasına temas 0 ödül üretir. Teknik iptal öğrenmeyi atlar. Terminal durumda sonraki Q katkısı sıfırdır. Sonraki durumun geçerli eylem maskesi, devam değerinin hesabında da uygulanır. [Issue #18](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/18)
- Unity 6000.3.29f1 EditMode 38/38 ve PlayMode 44/44, yerel .NET Release 59/59 geçti. EditMode ve .NET durum bantlarını, 162 Q hücresini, keşif ve eşitlik davranışını, geçerli eylemleri, Q formülünü, ödülleri ve tek sonuç korumasını birlikte doğruladı. Oyuncu durumu adaptörü Unity EditMode'da ayrıca test edildi. Fiziksel saldırı entegrasyonu Aşama 5'in kapsamındadır.

## 27 Kasım 2026 · Aşama 5 · Lokmacı

- Gameplay sahnesindeki tek Lokmacı ilk sekiz simülasyon saniyesinden sonra doğar. Sekiz canı vardır. Dört arena duvarı konum sınırlarını belirler. Oyuncu saldırıları mevcut `IAttackTarget` üzerinden can, itme ve sersemletme uygular. Ölümden beş simülasyon saniyesi sonra tek Lokmacı geri gelir.
- A1 altın nişan çizgisinden sonra süpürme çarpışmalı yiyecek mermisi fırlatır. A2 mercan çemberle 1,6 saniye uyarır ve 1,65 m yarıçapta patlar. A3 turkuaz şeritten sonra ayrı kutu hitbox'ını hücum boyunca etkinleştirir. Üç saldırının temasında PlayerStats bir kalp hasarını ve hasar korumasını yönetir. Her saldırının ayrı kısa sesi vardır.
- Koordinatör Q modeline oyuncu durumunu, menzili ve fiziksel engel maskesini verir. Yürütücü modelin seçtiği saldırıyı çalıştırır. Saldırı sonrası 1,5 saniyelik toparlanma süresi vardır. GameClock duraklayınca uyarı, mermi, hücum ve yeniden doğma süreleri donar. Ölüm, turun sıfırlanması ve sahneden çıkış bekleyen saldırıyı teknik iptalle kapatır. Geçerli uyarıların ilk kaçınma zamanı sonraki durum örneğine aktarılır. [Issue #20](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/20)
- Unity 6000.3.29f1 EditMode 39/39, PlayMode 53/53 ve yerel .NET Release 61/61 geçti. Dokuz Lokmacı PlayMode testi model seçimini, gerçek hasarı, aktif hücum hitbox'ını, ağır oyuncunun bombadan yürüyerek çıkmasını, Q ile kesmeyi, hasar korumasını, duraklamayı, ölümü ve yeniden doğmayı kapsar. Eski köşe kamerası testinin kare başına ölçümü bir koşuda takıldı ve tam paket tekrarında geçti. [Game View kareleri](ReviewEvidence/Stage5Lokmaci)

## 30 Kasım 2026 · AI-06 · Unity testlerinde AI profil izolasyonu

- PlayMode Test Runner, sahne etkinleşmeden önce geçici kayıt yolunu seçiyor ve her test başlangıcında yeni bir dizin ayırıyor. Lokmacı yöneticisi etkinleştiği test dizinini kapanana kadar kullanıyor. Gecikmiş sahne kapanışı, önceki testin profilini kendi dizinine yazıyor. Normal Play başlangıcı, domain reload kapalıyken de test yolu atamasını sıfırlıyor.
- Eski kodda iki izolasyon regresyonu kayıt yolu denetiminde başarısız oldu. Yeni durumda iki regresyon Unity'nin yerleşik tekrarında geçti. Unity 6000.3.29f1 EditMode 50/50, PlayMode 56/56 ve .NET Release 72/72 geçti. Normal Play kontrolünde ayrılmış profil yüklendi ve güncelleme diske yazıldı. Console 0 hata ve 0 uyarı gösterdi.
- Gerçek profil dizini işlem öncesinde ve sonrasında yoktu. Altı sahte kayıt, yedek ve geçici dosyanın SHA-256 değerleri eşleşti. Paketlenmiş `pretrained_base.json` SHA-256 değeri korundu. Yerel düzeltme [Issue #22](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22) için devir ve bağımsız inceleme bekliyor.

### AI-06 bağımsız inceleme düzeltmesi

- Lokmacı yöneticisi etkinleştiği anda geçerli olan mutlak AI profil yolunu yakalıyor. Sonraki yükleme, kayıt ve profil seçiminde bu yolu kullanıyor. Yeniden etkinleşme yeni yolu yakalıyor.
- İki yeni regresyon normal profil → test yolu ile test A → B geçişlerini kapsıyor. Önceki kodda normal profil regresyonu başarısız oldu. Düzeltmeyle Unity 6000.3.29f1 hedefli PlayMode 14/14 ve .NET Release 72/72 geçti. Normal profil vakası yalnız ayrılmış `DFTB_Audit_Only / DFTB_AI06_PathPinning` test kopyasında çalışıyor. Ayrı normal Play doğrulamasında domain reload kapalıyken geçici yol temizlendi. Sahte profil 1 güncellemeyle yüklendi ve kapanışta 2 yazıldı.


## 2 Aralık 2026 · Aşama 0–6 · Teknik denetim ve regresyon düzeltmeleri

- Oyuncu turu sıfırlanınca bekleyen hareket ve kaçınma girdileri temizleniyor. Duraklamadan çıkılan sıfır simülasyon süreli kare kaynak harcamıyor. HUD eşik altı değerleri üst banda yuvarlamıyor. Yedi yemek türü için 6/3/1 doğma ağırlıkları ve Lokmacı yenilince tur puanına eklenen 20 puan regresyon testleriyle kayıt altına alındı.
- Profil dosyası kimliği doğrulanıyor. Atomik profil yazımı ve geçerli yedekten okuma test edildi. Ölümde terminal Q güncellemesi diske yazılıyor. Profil değişiminde önce eski profil güvenli biçimde kaydediliyor. A3 hücum uyarısı, taranan hitbox ve engel davranışı birlikte doğrulandı.
- İzole gerçek Gameplay deneyinde 108 eğitim ve 72 ayrı değerlendirme saldırısı kaydedildi. Aday paket modeli 108 ziyareti içeriyor. Aynı değerlendirme rotalarında çevrimiçi sıfır başlangıcın ortalama ödülü 2,778, eğitimli başlangıcın 3,500 oldu. Sonuçlar bu rotalar için geçerli. [AI ölçümü](AI_Evaluation.md)
- Unity 6000.3.29f1 EditMode 57/57, PlayMode 69/69 ve .NET Release 80/80 geçti. Yeni paket modelle hedefli PlayMode koşusunda sekiz test geçti ve isteğe bağlı eğitim deneyi atlandı. Domain reload kapalı normal Play doğrulamasında sahte profil kaydedildi ve Console 0 hata, 0 uyarı gösterdi. [Test kanıtı](ReviewEvidence/Stage6/TEST_RESULTS.md)
- Resmî kabul, kullanıcıyla Game View doğrulaması ve [Issue #22](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22) üzerindeki ekip devri bekliyor. Aşama 7 BLOCKED. [Hazırlık durumu](ReviewEvidence/Stage6/STAGE7_READINESS.md)

## 2 Aralık 2026 · Aşama 0–6 · Canlı doğrulama ve Windows Player

- Unity 6000.3.29f1, commit `1b9c53f` ve izole Gameplay kopyasıyla ilk açılışı ve Play giriş-çıkışını tamamladı. Console ilk tur sonunda 0 hata, 0 uyarı gösterdi. İki ayrı kişisel profilde on canlı saldırının tekil AttackID, Q ve ziyaret artışları kaydedildi.
- Windows x64 Development build 0 hata ve 486 uyarıyla tamamlandı. Çalıştırılabilir dosya, izole eğitimsiz profili 5 → 10 güncelledi. Görsel Player yakalaması ile kalan canlı kontrol ve bağımsız GitHub kabulü bekliyor. [Canlı kanıtlar](ReviewEvidence/Stage6/Live/README.md)

## 2 Aralık 2026 · Aşama 0–6 · Nihai canlı kanıt

- Windows Player'ın kendi penceresinde açılış, arena, materyaller ve HUD doğrulandı. Editor'de Build Profiles, Inspector, 16:9 ve 16:10, yedi kilo ve yemek modeli, dört sınır ve dört köşe belgelendi.
- A1/A2/A3 isabet, kaçış, Q kesilmesi, tek AttackID sonucu ve profil geçişindeki teknik iptal canlı kaydedildi. Ayrı dosyalarda yükleme, terminal checkpoint ve kontrollü yedek kurtarması doğrulandı. [Canlı kanıt](ReviewEvidence/Stage6/Live/Final/README.md)
- Ekip devrinin ikinci teyidi bekleniyor. [PR #24](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/24) · [Issue #22](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22)

## 2 Aralık 2026 · Aşama 6 · Kapanış kararı

- Aşama 6 kanıtları 12/12 kontrol grubu, .NET 80/80, GUI EditMode 57/57, önceki tam PlayMode 69/69 ve GUI PlayMode 67 geçti, 0 başarısız, 2 koşullu atlama içerir. Windows Player görseli ve izole profil doğrulaması kaydedildi. [Kabul kanıtı](ReviewEvidence/Stage6/Live/Final/README.md)
- Depo sahibi musabemiroztop-dev, Hüseyin ile doğrudan görüşmesini ve işi devralma kararını bildirdi. Hüseyin GitHub üzerinden devir teyidi veya inceleme kaydı bırakamadı. Depo sahibi yalnız PR #24 ve Issue #22 için yazılı devir kaydına tek seferlik kapanış istisnası verdi. Bu karar depo sahibine aittir. Hüseyin adına GitHub onayı ya da bağımsız inceleme kaydı oluşturulmadı. Ekip protokolü değişmedi. [Issue #22 karar kaydı](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22#issuecomment-7356037176)
- PR #24 birleştirilince Aşama 6 COMPLETED, Aşama 7 READY olur. Aşama 7 geliştirmesi ayrı kullanıcı talimatı bekliyor. [PR #24](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/24)

## 3 Aralık 2026 · Aşama 7 · Ana menü, duraklatma ve sonuç

- MainMenu iki kişisel AI profilini gerçek güncelleme sayaçlarıyla gösterir. Gameplay seçilen profili açar. Yeniden başlatma ve menüye dönüş, geçerli AI öğrenmesini kaydettikten sonra sahne değiştirir.
- Escape GameClock ile turu duraklatır. Tur sonu HP sıfıra indiğinde açılır. Sonuçlar gerçek skoru, süreyi, en yüksek kiloyu, yemek sayısını, AI güncellemelerini ve kalıcı yerel rekoru gösterir.
- **Aşama 8 için oyuncu geri bildirimi:** Hareket ederken kilo kaybı yeterince hissedilmiyor. Kilo arttıkça hareket hızı azalmaya devam etmeli. Ağır karakter hantal ve komik görünürken arena içinde hareket edebilmeli. Kilo verme, yeniden çevikleşmeye izin veren hissedilir bir strateji olmalı. Aşama 7 mevcut hız ve kilo formüllerini korur.
- [Aşama 7 çalışma kaydı](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/25) · [Test ve görsel kanıtlar](ReviewEvidence/Stage7/README.md)

## 4 Aralık 2026 · Aşama 8 öncesi · Onaylı sanat referansları

- Kullanıcının onayladığı FINAL v3 görselleri, sanat ve ses rehberi, arayüz ve performans eki, yemek değerleri, performans hedefleri ve lisans şablonu [Stage8_Final](VisualReferences/Stage8_Final/README_FIRST.md) altında toplandı. [Görsel yön](VisualReferences/VISUAL_DIRECTION.md) bu klasörü Aşama 8 ve sonrası için yetkili kaynak olarak belirler. Önceki sekiz konsept Git geçmişinde tarihsel kayıt olarak erişilebilir.
- Yemek görseli yalnız stil referansıdır. Sayısal değerler Ders GDD v1.0 §7.1’e, oyun içi gösterim FoodDefinition verisine dayanır. Performans değerleri ölçüm öncesi hedeflerdir. Dokümantasyon aktarımı Aşama 8 geliştirmesinden ayrı yürütülür. [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27)

## 5 Aralık 2026 · Aşama 8 · İlk Şef görsel kabulü

- Onaylı ikinci Şef konseptine göre Blender kaynağı, 60 kg nötr model, tek rig, WeightLoss/WeightGain ve Idle/Walk hazırlandı. Unity’de ayrı ChefPreview prefabi ile ChefArtPreview sahnesi kuruldu. [İlk görsel kabul kanıtları](ReviewEvidence/Stage8Chef/README.md)
- Ölçek, sekiz kilo kontrolü, 1000 kg üzerindeki büyüme, hedefli EditMode ve izole PlayMode doğrulandı. Oynanış sahnelerine entegrasyon, Run, yüksek kilo animasyon taraması ve donanım performans ölçümü sonraki incelemeye bırakıldı. Şefin görsel onayı bekleniyor. [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27)

### Aynı gün · Şef görsel düzeltmesi

- İlk görsel incelemedeki omuz, şapka, yüz geçişleri, kumaş ve önlük geri bildirimleri taslak PR #30 üzerinde uygulandı. 20–2.000 kg on kontrol noktası, aynı rig ve Idle/Walk klipleriyle ölçüldü. [Karşılaştırmalar ve test kanıtları](ReviewEvidence/Stage8Chef/Revision2/README.md)
- Şef FBX’i içe aktarılırken animasyondaki sabit kilo eğrileri ayıklandı. Unity EditMode 2/2 ve PlayMode 1/1 geçti. İlk görsel onay bekleniyor.

### Aynı gün · Şef Revizyon 3

- Onaylı Şef çizimine göre ağır formun gövde kesitleri, sırt, bel, kalça, kol ve önlük uyumu yeniden düzenlendi. 60 kg detayları ve 120–2.000 kg yan silueti karşılaştırıldı. Aynı rig ve Idle/Walk klipleri korundu. [Revizyon 3 görselleri ve ölçümleri](ReviewEvidence/Stage8Chef/Revision3/README.md)
- Blender on ağırlığı ölçtü. Unity EditMode 2/2 ve PlayMode 1/1 geçti. İlk görsel kabul bekleniyor. [Taslak PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

### Aynı gün · Şef Revizyon 4

- Sürekli görsel kilo deformasyonu, 120–2.000 kg aralığında göğüs, sırt, bel, kalça, kol ve bacakların hacmini birlikte artırıyor. Önlük eteği ve bel bağı yeniden şekillendirildi, beyaz ceket paneli ceketin yüzeyine alındı ve altı altın düğme şekil hedefleri boyunca yüzeye yerleştirildi.
- Tek rig ve Idle/Walk klipleriyle 60 ve 500 kg hareket kayıtları, beş kilo için hareket kontrolleri ve aynı ölçekli 500/1.000/2.000 kg ön ve yan panoları alındı. Gerçek oyun hızındaki ayak kayması ölçümü ve görsel kabul açık. [Revizyon 4 kanıtları](ReviewEvidence/Stage8Chef/Revision4/README.md) · [Taslak PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

## 6 Aralık 2026 · Aşama 8 · Şef Revizyon 5A

- Önlüğün üst yan bağlantısı ağır kilo hedeflerinde bel bağına uyarlandı. 2.000 kg örnek ölçümü 139,73 mm'den 52,79 mm'ye düştü. Kök hızının oyun formülünden alındığı Blender ölçümünde destek ayağı kayması sürdü. Şefin nihai görsel kabulü ve donanım performans doğrulaması açık. [Revizyon 5A kanıtları](ReviewEvidence/Stage8Chef/Revision5/README.md)

### Aynı gün · Şef Revizyon 5B

- Rig'li Şef, yalnızca test sırasında gerçek Gameplay oyuncusuna bağlandı. Dört kiloda ayak konumları, oyun zamanlaması ve destek pencereleri kaydedildi. 1,35× kadans düz yürümede kaymayı azalttı, kök hareketi ile adım mesafesi uyuşmazlığı sürdü. Kadans değişikliği test içinde kaldı. EditMode 60/60 ve iki hedefli PlayMode koşusunda ayrı ayrı 3/3 geçti. [Ölçüm ve Gameplay görüntüleri](ReviewEvidence/Stage8Chef/Revision5B/README.md)

### Şef Revizyon 5D

- 5C Unity Gameplay kayıtları iki ayak, dört ağırlık ve hareket fazlarına göre analiz edildi. 1,35× kadans düz yürüyüşte tepe kaymasını yaklaşık %28–30 azalttı, dönüş girişinde dört ağırlıkta da artırdı. Kök ilerlemesi, gövde dönüşü ve yerel adım katkıları ayrı ölçüldü. [Analiz, grafikler ve Revizyon 5E planı](ReviewEvidence/Stage8Chef/Revision5D/README.md)

## 7 Aralık 2026 · Aşama 8 · Şef Revizyon 5E

- Şef alt görevi proje sahibine [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) üzerinden devredildi. Mevcut PR dalı 5D commit’inden sürdürüldü.
- Eşleştirilmiş gerçek Gameplay koşularında dünya ankrajı, hıza bağlı adım ve Generic rig IK ile düz yürüyüş p95’i dört kiloda 0,6 mm veya altına indi. Keskin dönüşte ölçülen destek ayağı yüksekliği üretim bağlantısını engelliyor. [5E ölçümleri ve hareket kayıtları](ReviewEvidence/Stage8Chef/Revision5E/README.md)

## 8 Aralık 2026 · Aşama 8 · Şef Revizyon 5F

- İş, Issue #27 üzerinden `f2fe567` WIP aktarımından sürdürüldü. Sabit boy için üst `WeightBulk` düzeltildi. Sekiz Unity eylem klibi kaydedildi. İkinci poz taramasında kliplerin en derin taban penetrasyonu 273,28 mm'den 8,09 mm'ye indi.
- Dört kiloda Gameplay düz yürüyüşü, hız değişimi, dönüş, 180° yön değişimi, sprint ve duruş ölçüldü. 5E'nin milimetre düzeyindeki performansı, 30 mm dönüş sınırı ve gerçek karşı ayak desteği birlikte kabul ölçütü olarak tutuldu. Kumaş taramasındaki açık kesişimler kalıcı sahne entegrasyonunu bekletiyor. [Ölçümler, testler ve görseller](ReviewEvidence/Stage8Chef/Revision5F/README.md)

### 9 Aralık 2026 · Şef Revizyon 5F devamı

- 520 yeni klip örneğinde ölüm ve omuz atışındaki önlük kesişimleri giderildi. Poz zamanları kaynak klip süresiyle kaydedildi. Kol–karın kesişimleri ayrı açık madde. Hedefli PlayMode 5/5.
- Aktif pivot sırasında karşı ayağın dünya ankrajı kısa Idle geçişinde korundu. 12 rotada 30 mm dönüş yüksekliği ve karşı ayak desteği doğrulandı. Düz yürüyüş tepe kayması 2,92 mm ölçüldü. Yatay dönüş kayması ve sprint destek yüksekliği nedeniyle kalıcı Gameplay entegrasyonu bekliyor. [5F kanıtları](ReviewEvidence/Stage8Chef/Revision5F/README.md)
- Ayrı 240 mm yatay kalça telafisi denemesi 12 rotayı tamamladı. 1.000 kg sola dönüşte iyileşme görülürken 2.000 kg sola dönüşte ve 60 kg sprint duruş geçişinde yer değiştirme arttı. Deneme üretim dalına alınmadı.
- Dönüşteki zemin düzlemi düzeltmesi sprintte de denendi. Taban yükselmesi giderildi, ancak sprint yatay tepe kayması 91,56 mm'den 330,57 mm'ye çıktı. Deneme korunmadı. Sonraki düzeltmede destek devrinin zamanlaması ve gerçek taban teması birlikte doğrulanmalı.

## 9 Aralık 2026 · Aşama 8 · Şef Revizyon 5G

- Dört kiloda üçer tekrarla, üç farklı öngörülü destek devri adayı ölçüldü. Adayların hepsi en az bir dönüş veya fiziksel destek kontrolünde başarısız oldu. 5F IK kodu korundu.
- Walk ve Sprint için sınırlı kol açısı düzeltmesi eklendi. 60 kg kol–karın kesişimi kamera okuması kapalı taramada önceki 89/94'ten 31/103'e geriledi. 60 kg önlük–pantolon kesişimi ve ağır formlardaki kol–karın kesişimleri sürüyor. Kamera okuması kapalı 12 rotanın dönüş testi geçti. Kalıcı Gameplay bağlantısı ve Windows performans kabulü açık. [5G ölçümleri, oynanış kaydı ve testler](ReviewEvidence/Stage8Chef/Revision5G/README.md)

## Aşama 8 · Şef Revizyon 5H

- Unity Gameplay'de kare başına kök, ayak, IK hedefi ve fiziksel taban teması kaydedildi. 1.000 kg sola dönüşte erişim sorunu önceki sağ dönüşün basışında başlıyor. 2.000 kg sprintte sağ ayağın hedefi, tabanın 30 mm'yi aşmasından 74–79 ms önce erişim dışına çıkıyor.
- Öngörülü pivot süresi sola dönüşü kısmen iyileştirdi, ancak ağır sprinti kötüleştirdi. Kıyafet adayı 60 kg önlük–pantolon kesişimini artırdı. İki aday üretime alınmadı. Köşe kamera testi, konum örneğini ilgili kare süresiyle karşılaştırıyor. [5H ham kayıtları ve testler](ReviewEvidence/Stage8Chef/Revision5H/README.md)

## Aşama 8 · Şef Revizyon 5I

- Dört ağırlığın eşleştirilmiş Gameplay rotasında fiziksel erişim bütçesi çıkarıldı. 60 kg sprintin medyan koşulunda 95 ms boyunca gereken kök ilerlemesi 538 mm, en elverişli yatay erişim çapı yaklaşık 516 mm.
- Güncel girdi ve kök hızına bakan iki adım planlama denemesi, kabul eşiklerini birlikte sağlamadı. 5F IK ve 5G kol düzeltmesi korundu. Ayrı Blender poz tekrarında önlük yan açıklığı 60 kg önlük–pantolon kesişimini 25/104'ten 11/104'e indirdi. Unity'de giydirilmiş üretim düzeltmesi ve performans kabulü açık. [5I ölçümleri](ReviewEvidence/Stage8Chef/Revision5I/README.md)

## Aşama 8 · Şef Revizyon 5J

- Önlük yan açıklığı Blender ve FBX'e yerel Shape Key olarak işlendi. Unity'de 60 kg gerçek Gameplay taramasında 11/104 kesişimli poz kaldı. 520 klip pozunda önlük ile ceket, pantolon veya diz arasında kesişim bulunmadı.
- Sprint döngüsü ve görsel pelvis dönüşü ayrı koşularda ölçüldü. Sprintte destek kayması düştü, ancak diz pozu ve frenleme kabulü açık. Pelvis denemesi dönüş eşiklerini sağlamadı. Hareket adayları üretime alınmadı.
- Gameplay kayıt aracı GPU okumasını asenkron yapıyor ve PNG kodlamasını rotadan sonraya erteliyor. Görüntülü rota aynı eşikle geçti. [5J hareket, kıyafet ve test kanıtları](ReviewEvidence/Stage8Chef/Revision5J/README.md)

## Aşama 8 · Şef Revizyon 5K

- Özel sprint, frenleme ve 90°/180° dönüş klipleri dört kiloda üçer gerçek Gameplay rotasında ayrı denendi. 60 kg minimum sprint diz açısı 51,4° → 80,1° oldu. Sprintte 60 ve 1.000 kg destek yüksekliği 30 mm'yi aştı. Frenlemede 500 kg çift taban yükselişi 26,8 ms sürdü. Dönüş adayında 60 kg yatay kayması 768,7 mm'ye ulaştı.
- Yerel önlük karşı biçimi 60 kg kesişimli pozları 11/104'ten 4–5/104'e düşürdü. Geri dönüşte penetrasyon derinleşti. Kilo ve poza duyarlı omuz–dirsek adayı 1.000 ve 2.000 kg'da kol–karın kesişimini azalttı. 500 kg'da 100/104 poz çakıştı.
- Aday klipler ve kıyafet düzeltmeleri arşivlendi. 5F ayak yerleşimi, 5G kol düzeltmesi, 5J önlük Shape Key'i ve asenkron kamera kaydı teslimde korundu. Kalıcı Gameplay bağlantısı ve Windows Player kabulü açık. [5K rotaları, animasyonlar, BVH taramaları ve test raporları](ReviewEvidence/Stage8Chef/Revision5K/README.md)

## 10 Aralık 2026 · Aşama 8 · Şef Revizyon 5L

- Erişime bağlı sprint ve dönüş adımları, fiziksel taban ölçümüyle dört kiloda üçer rotada değerlendirildi. Sprint destek yüksekliği dört kiloda 30 mm altında kaldı. 500 kg sprint 116,4 mm yatay kayma, 60 kg frenleme 34,1 ms çift taban yükselişi ve 2.000 kg ters dönüş 624,9 mm yatay kayma verdi. Hareket kabulü açık.
- Düz yürüyüşe bağlı önlük karşı biçimi ve 500–1.000 kg arasında kademeli açılan omuz–dirsek telafisi ayrı kıyafet koşusunda değerlendirildi. Musab'ın incelemesi için normal Gameplay kamerası, yakın plan, animasyon kareleri ve BVH bulguları birlikte kaydedildi. [5L kabul raporu](ReviewEvidence/Stage8Chef/Revision5L/README.md)
- 5L adayları arşivlendi. Korunan sürümde .NET 82/82, Python 15/15, EditMode 60/60 ve PlayMode 82 geçti, 0 başarısız, 2 koşullu atlama. Üç kişisel AI kayıt dosyası ve paketlenmiş base profil SHA-256 kontrolünden geçti. Kalıcı entegrasyon ve Windows Player kabulü açık.

## Aşama 8A · Şef teslim hazırlığı

- Ders teslimi kapsamı ve kalıcı Şef entegrasyonu için Musab'ın açık kararı Issue #27'de istendi. Bağlantı noktaları belirlendi. Hedefli Unity EditMode 3/3 ve PlayMode 44/44 geçti. Kalıcı entegrasyon onay bekliyor. [8A kabul ve devir notu](ReviewEvidence/Stage8A/README.md)
- Musab, Şef entegrasyonunu ve ders teslimi kozmetik standardını onayladı. Mevcut Şef normal Player ve Gameplay sahnesine bağlandı. Menü başlangıcı, on animasyon ve kritik oynanış kontrolleri hedefli koşuda geçti. Unity EditMode 9/9, PlayMode 53/53 ve AI SHA-256 4/4. [Onay](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581189628) · [Kabul ve kamera görüntüleri](ReviewEvidence/Stage8A/README.md)

## Aşama 8B · Lokmacı

- 8A PR #30 ana dala birleşti. Issue #27, rutin aşama geçişi ve teknik kabul sonrası merge yetkisini kaydetti. Kapsamlı tasarım değişikliği ve nihai yayın için ayrı onay gerekiyor.
- Onaylı Lokmacı referansından özgün Blender modeli, 10 kemikli rig ve sekiz animasyon üretildi. Mevcut düşman prefabı yeni görünümü kullanıyor. Oyun olayları Animator'ı sürüyor. Unity EditMode 1/1, PlayMode 26 geçti, 0 başarısız, 1 koşullu atlama ve AI SHA-256 4/4. [8B kabul ve üç saldırı görüntüsü](ReviewEvidence/Stage8B/README.md)

## 12 Aralık 2026 · Aşama 8C · Oyun ses efektleri

- Şef, Lokmacı ve menü olaylarına 20 özgün kısa efekt eklendi. Ayak adımları gerçek kapsül hareketinden, saldırı sesleri mevcut uyarı, fırlatma, patlama ve isabet evrelerinden geliyor.
- Genel/Efekt ayarları ile pause, sonuç, tekrar ve menü akışı hedefli PlayMode 18/18 ile doğrulandı. EditMode 4/4, .NET Release 82/82, Python 7/7. [8C kabul ve lisans kaydı](ReviewEvidence/Stage8C/README.md)

## 12 Aralık 2026 · Aşama 8D · Arka plan müziği

- Festival Arenası 120 BPM'de 32 ölçülük, 64 saniyelik özgün bir döngüdür. Gameplay mevcut AudioDirector üzerinden tek müzik kaynağını kullanıyor. Music ve Efekt ayarları ayrı uygulanıyor.
- Hedefli PlayMode 5/5, EditMode 1/1 ve .NET Release 82/82. Döngü sınırı, duraklama, yeniden başlatma ve ana menü Music davranışı doğrulandı. [8D kabul ve lisans kaydı](ReviewEvidence/Stage8D/README.md)

## 8C ve 8D · Kullanıcı dinlemesi sonrası

- Festival Arenası, Walk ve Sprint dosyaları korundu. 16 efekt için gerçek CC0 Foley, darbe rezonansları, yaylı fırlatma, bronz uyarı ve sürekli hücum hazırlığı katmanları uygulandı.
- Ana menü aynı müziği daha düşük ses seviyesinde tek kaynakla çalıyor. [Yeni dinleme incelemesi](ReviewEvidence/Stage8D/ListeningReview.md) PR #33 üzerinde bekliyor.

## 12 Aralık 2026 · Aşama 8D · Ana menü ses çıkışı

- Musab yenilenen efektleri, yürüyüş/koşu seslerini ve Gameplay müziğini kabul etti. MainMenu kamerasına eksik AudioListener eklendi. Festival Arenası aynı AudioDirector kaynağından menü için %16 ve Gameplay için %24 temel kazançla çalıyor.
- Eksik dinleyici hedefli testte yeniden üretildi. Düzeltmeden sonra efektler kapalıyken menü çıkışında ses örnekleri ölçüldü ve ilgili PlayMode kontrolleri 4/4 geçti. Yeni Windows sürümü kullanıcı dinlemesini bekliyor.

## 12 Aralık 2026 · 8C ve 8D kabulü ve ekip devri

- Musab son Windows sürümünde Şef ve Lokmacı efektlerini, yemek, yürüme/koşma, Gameplay ve ana menü müziğini, pause/resume/restart ve menüye dönüşü kabul etti. 8C ve 8D teknik ve işitsel olarak COMPLETED. [Son dinleme ve testler](ReviewEvidence/Stage8D/ListeningReview.md) · [PR #33](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/33).
- [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) Hüseyin’e devrediliyor. Sıradaki iş normal Gameplay’de 8E bütünleşik kabul. F3 canlı AI paneli 9A kapsamındadır. [Güncel devir raporu](STAGE8_HANDOFF.md).

## Aşama 8E · Bütünleşik kabul

- Şef ve Lokmacı animasyonları, 20 ses olayı, Festival Arenası, üç ses ayarı ve tur geçişleri normal oyun sahnelerinde doğrulandı. Saldırı fazları ve tekil dinleyici/Animator/müzik kaynağı testleri genişletildi. EditMode 42/42 geçti. İlk PlayMode koşusundaki tek Şef test düzeneği hatası giderildi ve hedefli tekrar 5/5 geçti. Dört AI dosyası SHA-256 kontrolünden geçti. [8E kabul raporu](ReviewEvidence/Stage8E/README.md)

## Aşama 9A · AI nihai doğrulama ve F3

- Gameplay HUD'a varsayılan kapalı, salt okunur F3 paneli eklendi. 48 gerçek saldırı sonucu tekil öğrenme güncellemeleriyle kaydedildi. İki kişisel başlangıç profili aynı rotalarda karşılaştırıldı.
- .NET Release 82/82 ve EditMode 31/31. İlk PlayMode koşusunda 30 başarılı, 1 test düzeneği zaman aşımı ve 2 koşullu atlama vardı. Zaman aşımı hedefli F3 tekrarında giderildi. Dört AI dosyası SHA-256 kontrolünden geçti. [9A kanıtları](ReviewEvidence/Stage9A/README.md)

## Aşama 9B · Menü ve pause nihai kabulü

- Windows x64 kabul derlemesinde Çıkış ve uygulama yeniden açılışında üç ses ayarı doğrulandı. Hedefli Unity PlayMode 12/12 geçti ve dört AI dosyasının SHA-256 değeri eşleşti. Fiziksel ESC ile duraklatma menüsünün açılması 13 Aralık 2026 [9B kabul raporu](ReviewEvidence/Stage9B/README.md) · [Issue #37](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/37)

## Aşama 9C · Nihai regresyon

- Gameplay test tahtası kapatıldı. Yetenek testleri hedefi kendi koşularında açıyor. Şef önizleme testinde ses dinleyicisi kurulum sırası düzeltildi. .NET 82/82, EditMode 61/61 ve Python 15/15. PlayMode ilk koşuda 89/90, son hedefli tekrarda 2/2 geçti. İki koşu 90 ayrı testi doğruladı.
- Windows Player'da sıfır etkin test hedefi, üç gerçek AI saldırısı, beş tekil öğrenme güncellemesi ve yerel kayıt doğrulandı. Dört AI dosyası SHA-256 eşleşti. [9C kabul raporu](ReviewEvidence/Stage9C/README.md) · [Issue #39](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/39)

## Aşama 9D · Windows x64 yayın paketi

- Unity 6000.3.29f1 ile 63.805.259 baytlık Windows x64 Release ZIP'i hazırlandı. Çıkarılan 188 dosya hash kontrolünden geçti. Kullanıcı çevrimdışı Gameplay, fiziksel F3 ve ESC/Devam Et ile sesleri doğruladı. PresentMon ortalama 553,89 FPS ölçtü. Çıkış iki EXE sürecini normal kapattı. İzole profilde 0 → 5 öğrenme ve yeni süreçte 5 güncellemenin geri yüklenmesi doğrulandı. Üç kişisel AI kaydı ve 21 kullanıcı ayarı korundu. [9D kabul raporu](ReviewEvidence/Stage9D/README.md) · [Issue #41](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/41)


## 15 Aralık 2026 · 9D sonrası kayıt eşitlemesi ve 9E hazırlığı

- PR #42 `d0a219d` ile birleşti, Issue #41 kapandı. Ayrı EXE oturumunda 5 öğrenme güncellemesi ve normal çıkış doğrulandı. 485 shader uyarısı kabul raporunda sınıflandırıldı. Mevcut ZIP ve test kanıtları korunur.
- 9E Issue #43 açıldı. README, ortak sıra, güncel teslim kontrol noktası ve yayın taslağı düzenlendi. Oyun kodu veya ZIP değiştirilmedi; bu dokümantasyon çalışmasında Unity testleri yeniden çalıştırılmadı. Yayın güvenliği, proje sahibi onayı ve public bağlantı doğrulaması açık. [Güncel durum](RELEASE_STATUS.md) · [Yayın taslağı](ReviewEvidence/Stage9E/README.md)

## 15 Aralık 2026 · 9E yerel yayın adayı

- Güncel dosyalardaki kişisel meta veriler anonimleştirildi. Git geçmişi korundu. Unity Windows x64 Release, masaüstü ZIP bütünlüğü ve 2560×1600 kenarlıksız temiz açılış doğrulandı. [Paket, lisans ve doğrulama kaydı](ReviewEvidence/Stage9E/README.md#yerel-yayın-adayı--15-aralık-2026).

## 16 Aralık 2026 · 9E yayın kabulü ve 9F oynanış videosu

- GitHub herkese açık. Musab itch.io üzerinden Windows oyununu indirip başarıyla çalıştırdı. 9E kullanıcı kabulü kaydedildi. [Oyun](https://musabemiroztop.itch.io/dont-feed-the-beast) · [9E kabul kaydı](ReviewEvidence/Stage9E/README.md#yayın-ve-kullanıcı-kabulü)
- 4:29 oynanış videosu yayımlandı. README’ye oyun ve video bağlantıları eklendi. LinkedIn, 9G nihai depo temizliği ve iki bireysel Ekampüs teslimi bekliyor. [Video](https://www.youtube.com/watch?v=x4AwnhSWK3w) · [Güncel teslim durumu](RELEASE_STATUS.md)

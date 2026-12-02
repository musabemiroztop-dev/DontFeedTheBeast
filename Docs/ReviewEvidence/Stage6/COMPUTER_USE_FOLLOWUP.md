# Aşama 0–6 · Computer Use takip listesi

**Durum:** Aşağıdaki etkileşimli kontroller **NOT RUN**. Kullanıcının League of Legends oturumundan bağımsız bir GUI oturumu doğrulanmadığından bu kontroller ertelendi. Başsız veya salt okunur doğrulamalar için [test sonuçları](TEST_RESULTS.md) ve [AI kabul matrisi](AI_ACCEPTANCE_MATRIX.md) geçerlidir. Otomatik bir testin sonucu, aşağıda istenen görsel ya da etkileşimli kanıtın yerine geçmez.

Kontrolleri kullanıcı aktif oyununu bitirdikten sonra veya önceden doğrulanmış izole bir masaüstünde yapın. Profil kontrollerinde ayrı test dizini kullanın. Gerçek kişisel kayıtları yeniden adlandırma, bozma veya silme işlemi yapmayın. Kanıt dosyasıyla birlikte commit SHA, Unity sürümü ve kontrol tarihini kaydedin.

## 1. Editor açılışı, derleme ve Console — MAJOR

- **Neden ve GDD:** Ders GDD v1.0 §13, §16.1 ve §17.3 için Unity projesinin açılması, derlenmesi ve çalıştırılabilmesi gerekir. Önceki %46 açılış sorunu etkileşimli oturumda tekrar edebilir.
- **Yer:** İzole çalışma kopyası, `ProjectSettings/ProjectVersion.txt` ve `Gameplay.unity`. Unity Hub, Editor ilerleme penceresi ve Console. `Isometric Camera`, `Player`, `GameClock`, `Lokmaci Director`.
- **İşlem ve tuşlar:** Unity 6000.3.29f1 ile projeyi açın. İçe aktarma ve derleme bitince sahneyi açın. Console için Windows üzerinde **Ctrl+Shift+C** veya **Window → General → Console**, ardından araç çubuğundaki **Play**.
- **Beklenen ve hata işaretleri:** Editor aşamayı tamamlar ve Console derleme veya runtime hatası üretmez. %46'da kalma, kilit/lisans diyaloğu, pembe materyal veya eksik script hata işaretidir.
- **Kanıt ve tamamlanma:** Açık Gameplay ve Console sayaçlarını gösteren ekran görüntüsü. Başarısızsa ilk hata ve ilgili Editor log zaman aralığı. Editor açılış, ilk Play ve Play'den çıkış boyunca engel oluşturmadığında tamamlanır.

## 2. Gameplay sahnesi ve bağlantılar — MAJOR

- **Neden ve GDD:** §4.1, §5 ve §13 çalışma zamanı bileşenlerinin tek oyuncu ve izometrik arenaya bağlı olmasını gerektirir.
- **Yer:** `Assets/_Game/Scenes/Gameplay.unity`, `Assets/_Game/Prefabs/Player.prefab`, `ProjectSettings/EditorBuildSettings.asset`. Project, Hierarchy, Inspector ve Build Profiles. `Player`, `GameClock`, `Gameplay HUD`, `Festival Food Spawns`, `Lokmaci Director`.
- **İşlem ve tuşlar:** Project'ten Gameplay'e çift tıklayın. Hierarchy'de nesneleri seçerek Inspector bağlantılarını, Build Profiles → Scene List'te Gameplay girişini kontrol edin. Ek tuş gerekmez.
- **Beklenen ve hata işaretleri:** Tek oyuncu ve kamera, doğru saat/oyuncu/HUD bağlantıları ve etkin Gameplay sahne girişi. `Missing Script`, `Missing` referans, çoğaltılmış oyuncu veya yanlış sahne yolu hatadır.
- **Kanıt ve tamamlanma:** Hierarchy ve kritik Inspector referanslarının görüntüsü. Sahne bir temiz açılışta ve Build Profiles sahne listesinde doğrulandığında tamamlanır.

## 3. Açılış, duraklatma ve yeni tur — MAJOR

- **Neden ve GDD:** §5 ortak saati, §17.2 duraklatma kabulünü tanımlar. Aşama 3 açılışından sonra kamera ve kontrol geçişi okunabilir olmalı.
- **Yer:** Gameplay, Game View ve gerekirse Inspector. `IsometricFollowCamera`, `GameClock`, `PlayerStats`, `Gameplay HUD`, `FoodSpawnDirector`.
- **İşlem ve tuşlar:** **Play** ile ilk geniş kadrajı, yaklaşık 0,9 saniyelik tutuşu ve yaklaşık 3,6 saniyelik toplam geçişi izleyin. Açılışta **W** ve kısa **Space** deneyin. Mevcut test düzeneğinde `GameClock.Pause/Resume` ve `PlayerStats.ResetForRun` çağrılarını ayrı ayrı doğrulayın. **Esc** ile çalışan oyun içi panel bu aşamanın parçası değildir.
- **Beklenen ve hata işaretleri:** Açılışta oyuncu, maç süresi, açlık ve enerji sabit, HUD ve yiyecekler gizli. Açılış bitince normal takip ve HUD başlar. Reset sonrası açılış tekrarlanır. Önceki hareketin sızması, Space'in sonradan çalışması, açılışın atlanması veya zaman ölçeğinin sıfırda kalması hatadır.
- **Kanıt ve tamamlanma:** İlk Play ve yeniden başlatmayı, HUD'ın doğru anda açılmasını ve duraklatma dönüşünü gösteren kısa video. İki ayrı girişte aynı sonuç elde edildiğinde tamamlanır.

## 4. Hareket, yön, dört duvar ve kamera — MAJOR

- **Neden ve GDD:** §4.1, §5 ve §6 kamera göreli hareketi, sprinti ve ağır karakterde kullanılabilirliği tanımlar.
- **Yer:** Gameplay ve Game View. `PlayerMovement`, `CharacterController`, `IsometricFollowCamera`, `Boundary Walls` ve `Buffet Counters`.
- **İşlem ve tuşlar:** **W/A/S/D**, **W+D**, sol ve sağ **Shift**, **Space** kullanın. Dört duvara ve tezgâhlara doğrudan yürüyün. Dört köşeden geçin. Kamerayı özellikle güneybatı köşesinde takip edin.
- **Beklenen ve hata işaretleri:** WASD ekran eksenlerini izler, çapraz hareket hız kazandırmaz, sprint belirgin hızlanır, kaçınma duvardan geçirmez. Kamera açısı sabit ve oyuncu görünürdür. Obje içinden geçme, kadraj kaybı, ters yön veya çapraz hız sıçraması hatadır.
- **Kanıt ve tamamlanma:** Dört duvarın temasını ve güneybatı köşesinde gidiş-dönüşü gösteren video. Lateral ve çapraz hareket ile köşe takibi iki kilo örneğinde gözlendiğinde tamamlanır.

## 5. Kilo görünümü, HUD ve yetenek eşikleri — MAJOR

- **Neden ve GDD:** §6, §12.1 ve §17.2 başlangıç kaynaklarını, en az üç ayırt edilebilir formu ve anlaşılır yetenek durumlarını tanımlar.
- **Yer:** Gameplay, Game View ve Inspector. `Player → Replaceable Player Visual`, `PlayerWeightVisual`, `PlayerStats`, `PlayerAbilities`, `Gameplay HUD`.
- **İşlem ve tuşlar:** Play Mode'da görsel Inspector'ındaki önizleme ile 16, 26, 36, 60, 80, 320 ve 2.000 kg örneklerini açın. Hedef kilo alanına 39,99 / 40,00 ve 79,99 / 80,00 girin. Sonra 37 ve 77 çevresinde kilit durumunu kontrol edin. **Q/E/Space** ve **Sol Tık** ile enerji ve bekleme durumlarını okuyun. Game View'ı en az iki en-boy oranında sınayın.
- **Beklenen ve hata işaretleri:** 16–36 kg arasında da sürekli dolgunlaşma, 320 kg üstünde artış, sabit collider ve yer teması. Başlangıçta 60 kg/açlık 20/enerji 100/beş kalp. Gösterim 39,99 kg'da eşik ulaşıldı izlenimi vermez. 40/37 ve 80/77 eşik davranışı, skor/süre, enerji ve cooldown okunaklıdır.
- **Kanıt ve tamamlanma:** Hafif/orta/ağır ve 2.000 kg görünümü, her iki eşik ve ikinci en-boy oranından görüntüler. HUD ile gerçek durum her eşikte tutarlı ve oyuncu her formda seçilebilir olduğunda tamamlanır.

## 6. Yemek modeli, rastgele doğuş, toplama ve yaşam süresi — MAJOR

- **Neden ve GDD:** §4.1, §7 ve §17.2 P0 için yedi gerçek yemek, tek ödül, spawn/despawn ve gözle okunabilirlik gerektirir.
- **Yer:** Gameplay, Game View ve Inspector. `Festival Food Spawns`, `FoodSpawnDirector`, yedi Stage3 yemek prefabı ve `ExpiryMarker`.
- **İşlem ve tuşlar:** İki bağımsız Play girişinde yedi model ve konumu kaydedin. **W/A/S/D** ile seçili bir yemeği toplayın ve aynı noktaya tekrar dönün. Başka bir yemeğin son uyarısını ve kaybolmasını izleyin. Bekleme sırasında test düzeneğinden `GameClock.Pause/Resume` kullanın.
- **Beklenen ve hata işaretleri:** Ekmek, salata, mercimek çorbası, hamburger, pizza, Adana ve İskender belirgin. Yemekler erişilebilir zeminde ve birbirinden ayrı. Boş sabit spawn halkası görünmez. Temas yalnız bir skor/kaynak ödülü verir. Süre sonu işareti görünür ve pause'da sayaç durur.
- **Kanıt ve tamamlanma:** İki yerleşim görüntüsü ve toplama/uyarı/kaybolmayı gösteren kısa video. Yedi tür, iki farklı yerleşim ve tek ödül kanıtlandığında tamamlanır.
- **Otomatik kapsam:** `StageThreeFoodTests` ilk yedi konumda zemin ve engel açıklığına, ayrıca gerçek toplama ve tek ödüle bakar. Yürüyerek rotaya erişimi Game View'da doğrulayın. GDD §7.1'deki yeme animasyonu, ortak sıradaki Aşama 8 animasyon teslimine kaydedilmiştir.

## 7. Oyuncu yeteneklerinin gerçek Lokmacı etkisi — MAJOR

- **Neden ve GDD:** §5, §6 ve §17.2 ayırt edilebilir oyuncu eylemleri, gerçek hasar, tek uygulama ve sersemletme gerektirir.
- **Yer:** Gameplay ve Game View. `PlayerAbilities`, `PlayerDodge`, `LokmaciEnemy` ve HUD. Training Target ayrı karşılaştırma amacıyla kullanılabilir.
- **İşlem ve tuşlar:** Lokmacı menzil içindeyken **Sol Tık** ile Omuz Atışı, ≥40 kg'da **Q**, ≥80 kg'da **E** deneyin. **Space** ile uzaklaşın. Bir eylem tuşunu basılı tutun ve düşük enerjiyle yeniden deneyin.
- **Beklenen ve hata işaretleri:** Omuz Atışı öndeki hedefe düşük hasar/itme, Q hasar ve sersemletme, E alan hasarı/itme verir. Aktif A3 hazırlığı uygun Q ile kesilir. Tek tuş bir harcama/hasar oluşturur. Boş enerjiyle etki, basılı tutarak spam veya resume karesinde boşa yanan cooldown hatadır.
- **Kanıt ve tamamlanma:** HUD enerji ve hedef HP'si aynı kare dizisinde görünmeli. Üç yetenek etkisi, Q kesmesi, reddedilen kullanım ve tek harcama doğrulandığında tamamlanır.

## 8. A1, A2 ve A3 uyarıları ve sonuçları — CRITICAL

- **Neden ve GDD:** §3, §8, §9.3 ve §17.1 modelin seçtiği üç ayrı hasarlı saldırı, adil uyarı ve tek sonuç gerektirir.
- **Yer:** Gameplay ve Game View. `Lokmaci Director`, `LokmaciEnemy`, `LokmaciAttacks`, `DashAttack`, oyuncu kalpleri. `LokmaciTests` veya kabul düzeneği belirli aksiyonu tekrar üretmek için kullanılabilir.
- **İşlem ve tuşlar:** Her aksiyonda uyarıyı ve aktif vuruşu kaydedin. A1'de yanal **A/D**, A2'de **WASD** ile desen dışına çıkma, A3'te **Space** ve uygun kiloda **Q** ile karşı oyun deneyin. Ayrı kontrollü denemelerde hasarlı teması gözleyin.
- **Beklenen ve hata işaretleri:** A1 mermi uçuşu, A2 ayrı zemin ve patlama gösterimi, A3 hat uyarısı ve ayrı aktif hasar hitbox'ı. Uyarı geometriyle uyuşur. Kalp kaybı yalnız gerçek temasta olur, kaçış ve kesilme ayrıdır. Hücumun yalnız konum animasyonu olması veya görünür alan dışı hasar hatadır.
- **Kanıt ve tamamlanma:** Üç saldırının uyarı→aktif safha→sonuç videosu ve ilgili AttackID kaydı. Her birinde gerçek isabet ve en az bir kaçış veya kesilme durumu kaydedildiğinde tamamlanır.

## 9. Gerçek oynanıştan AI öğrenme kanıtı — CRITICAL

- **Neden ve GDD:** §9, §10.2 ve §17.1 canlı saldırılardan 54×3 model güncellemeleri ve ayrı değerlendirme koşusu gerektirir.
- **Yer:** Gameplay, Game View ve izole eğitim/değerlendirme kanıtları. `LokmaciDirector`, `QLearningPolicy`, `AttackCoordinator`, `AttackAttemptTracker`. `AIProfilePlayModeTests` ve [AI değerlendirme raporu](../../AI_Evaluation.md).
- **İşlem ve tuşlar:** Ayrı kişisel test profilleriyle eğitim ve eğitimden ayrılmış değerlendirme koşularını çalıştırın. Görsel örnekte **WASD/Space/Q** ile farklı savunma tepkileri üretin. Her fiziki saldırıyı AttackID ve model sayaçlarıyla eşleştirin.
- **Beklenen ve hata işaretleri:** Gerçek bir saldırı çözümünde ilgili Q değeri, ziyaret ve eğitim sayacı tanımlı kuralla değişir. Aynı AttackID ikinci kez güncellemez, teknik iptal eğitim olarak sayılmaz. Başlangıç profilleri ve değerlendirme koşuları ayrıdır. Sentetik veri tek başına canlı saldırı kanıtı olarak kullanılmaz.
- **Kanıt ve tamamlanma:** Video yanında önce/sonra Q/visit/training ve eşleşen AttackID kaydı. Her iki profil için ayrılmış değerlendirme ve kaydedilmiş gerçek oyun güncellemesi gösterildiğinde tamamlanır.

## 10. Profil geçişi, ölüm ve yeniden açılış — CRITICAL

- **Neden ve GDD:** §6, §10.1, §10.3 ve §17.1 kişisel profil ayrımını, salt okunur temel modeli ve tur sonu sürekliliğini tanımlar.
- **Yer:** Gameplay, Console ve izole test klasörü. `LokmaciDirector.SetProfile`, `AIProfileSession`, `QProfileRepository`. `pretrained_base`, `pretrained_personal`, `untrained_personal`.
- **İşlem ve tuşlar:** Test API'siyle iki yönde profil geçişi yapın. Bir turu ölümle bitirin, Play'i durdurup tekrar açın. Sayaç ve JSON kimliklerini karşılaştırın. **Play/Stop** ve oyunda **WASD/Space** yeterli. Menü gerektirmez.
- **Beklenen ve hata işaretleri:** Son geçerli vuruş kayda girer, pending saldırı tek kuralla kapanır, kişisel profiller birbirini ezmez, temel model dosyası değişmez. Yeniden açınca son geçerli kişisel değerler gelir. Bozuk kayıt senaryosu yalnız kontrollü test dizininde sınanır.
- **Kanıt ve tamamlanma:** Dizin yolu türü, profil kimlikleri, önce/sonra sayaçları ve yeniden açılış kaydı. Her yön ve ölüm sonrası yükleme doğrulandığında tamamlanır.

## 11. Unity Test Runner ve Console kayıtları — MAJOR

- **Neden ve GDD:** §14.2, §14.3 ve §17 kabul iddialarının tekrar edilebilir test kanıtını gerektirir. .NET ve Unity sonuçları ayrı tutulur.
- **Yer:** **Window → General → Test Runner**, Console, `Assets/_Game/Tests/EditMode` ve `Assets/_Game/Tests/PlayMode`. GUI penceresinde Unity test grupları.
- **İşlem ve tuşlar:** İzole oturumda önce **EditMode → Run All**, sonra **PlayMode → Run All**. Test bitince Console sayaçlarını ve ilk hata ayrıntısını açın. Ek tuş gerekmez.
- **Beklenen ve hata işaretleri:** Listelenen yürütme ile XML/log sayıları, Unity sürümü ve commit aynı koşuya ait. Başarısız, atlanan veya kilitlenen testler tek tek etiketlenir. Unity sonucu ayrı .NET koşusundan türetilmez.
- **Kanıt ve tamamlanma:** Her sekme ve Console sayaç ekranı ile ilgili XML/log yolu. İki Unity test grubunun gerçek sonuçları test belgesine işlendiğinde tamamlanır.

## 12. Kolezyum, tribün ve render görünümü — MINOR

- **Neden ve GDD:** §4.1 ve §17.2 oynanabilir, okunaklı arenayı gerektirir. Aşama 3 görsel kuralları tam çanağı, doğal seyirci hareketini ve güneybatı köşesinde güvenli kadrajı tanımlar.
- **Yer:** Gameplay, `FestivalColiseum.prefab` ve Game View. `FestivalColiseum`, `ColiseumCrowdMotion`, `IsometricFollowCamera` ve URP materyalleri.
- **İşlem ve tuşlar:** **Play** ile ilk geniş kadrajı izleyin. **WASD** ile güneybatı köşesine gidin. Aynı yakın bölümde seyirciyi iki ayrı anda, farklı seyirci grupları aynı karedeyken kaydedin.
- **Beklenen ve hata işaretleri:** Açılışta çok katlı tribünler görünür, normal oyunda oyuncu ve önemli nesneler seçilir. Seyirciler farklı fazlarda hareket eder ve ayaklar yerinde kalır. Pembe shader, hep birlikte sıçrama veya köşede görüşün kapanması hatadır.
- **Kanıt ve tamamlanma:** Açılış ve köşe kareleri, seyirci hareketini gösteren kısa klip. Mimari, hareket ve normal kadraj aynı Unity koşusunda gözlendiğinde tamamlanır.

## Başsız ve statik doğrulama eşlemesi

| Grup | Bağımsız kanıt |
| --- | --- |
| Unity altyapısı ve sahne bağlantıları | `ProjectSettingsTests`, `GameplaySceneTests`, `StageThreeSceneTests`, `RenderPipelineTests` ve Unity derleme logu |
| Açılış, hareket, HUD ve kilo | `ColiseumIntroductionTests`, `ColiseumVisibilityTests`, `GameplayTests`, `PlayerWeightVisualTests`, `GameplayHudTests` |
| Yemek | `StageThreeFoodTests`, `FoodSpawnSamplerTests`, `FoodLifetimeTests` |
| Üç saldırı ve öğrenme | `LokmaciTests`, `AttackLearningTests`, `AIProfilePlayModeTests` ve kabul koşusunun gerçek oyun çıktısı |
| Profil verisi ve izolasyon | `AIProfileTests`, `AIProfilePlayModeTests`, `AIProfileIsolationTests` |

Bu tablodaki isimler kanıtın nerede bulunacağını gösterir. Koşu durumu ve PASS/FAIL/BLOCKED/NOT RUN değerleri yalnız [TEST_RESULTS.md](TEST_RESULTS.md) ve [AI_ACCEPTANCE_MATRIX.md](AI_ACCEPTANCE_MATRIX.md) üzerinden okunmalıdır.

# Aşama 0–6 teknik denetimi

2 Aralık 2026 · Unity 6000.3.29f1 · Başlangıç main `cc3c65ce43e00acd637fadaa541240c151f905fe`

## Kapsam ve envanter

İzlenen kaynak, sahne, prefab, ScriptableObject, JSON, shader, materyal, paket, ayar, test, CI ve GDD dosyaları incelendi. Başlangıç çalışma dalında 701 izlenen dosya vardı. Bunun 314'ü `.meta`, 173'ü `.asset`, 74'ü `.cs`, 40'ı materyal, 11'i prefab, ikisi sahne, üçü assembly tanımı ve biri Input Actions dosyasıydı. Tam yollar yerel test kanıt kapsamındaki `tracked-file-inventory.txt` dosyasında. Başlangıçta 697 dosyalı main'de bulunmayan dört yol önceki AI-06 çalışmasına aitti. Yeni Unity test scriptinin `.meta` dosyası çalışma kopyasındaki importtan alındı.

| Denetim alanı | Uygulama ve sözleşme | Kanıt ve durum |
|---|---|---|
| 0 · Unity ve Git | `ProjectSettings/ProjectVersion.txt`, URP, Input System, Force Text, Gameplay etkin ve SampleScene devre dışı. Unity test assembly'leri ile .NET 10 çekirdek test projesi mevcut. | Kaynak çalışma ağacında 203 sahne/prefab/materyal/asset eşinde eksik `.meta` ve tanımlı 314 GUID'de çakışma görülmedi. EditMode ve başsız başlangıç güncel test kaydında. Windows player build ve canlı Console takipte. |
| 1A · Hareket ve kamera | `PlayerMovement`, `IsometricFollowCamera`. Kamera göreli WASD, çapraz normalizasyon, sprint, CharacterController, arena sınırları, açılış ve takip. | `GameplayTests`, `ColiseumIntroductionTests`, `ColiseumVisibilityTests`. Gerçek Game View algısı ve farklı çözünürlükler takipte. |
| 1B · Kaçınma ve saat | `GameClock`, `PlayerDodge`. Space, cooldown, intro ve pause girdi kapısı, sahne kapanışında timeScale ve tur sıfırlaması. | `GameplayTests` ve .NET `DodgeTimingTests`. Hareket sıfırlama regresyonu eklendi. |
| 2A · Kaynaklar | `PlayerResources`, `PlayerStatsBalance.asset`, `PlayerSpeed`. 60 kg, 20 açlık, 100 enerji, 5 kalp, 10 kg alt sınır, sonlu ağırlık için üst sınır uygulanmıyor, pozitif hız ve sıfır enerjide yürüyüş. | .NET kaynak ve hız testleri, Gameplay PlayMode kaynak testleri. Onaylı 0,08/0,50 kg/sn ayarı korunuyor. |
| 2B · Yetenekler ve HUD | `PlayerAbilities`, `PlayerAbilityEffects`, `GameplayHud`. Sol tık, Q 40/37, E 80/77, Space ve gerçek kaynaklar. | Gameplay yetenek, cooldown, hasar, UI, kilo ve sahne testleri. Resume karesi ve HUD eşik regresyonları eklendi. |
| 3 · Arena ve yemek | `FoodDefinition`, `FoodSpawnDirector`. Dört sınırla 40 × 34 m saha, yedi tür, sürekli koordinat, tek tüketim, uyarı, zaman ve reset. | `StageThreeSceneTests`, `StageThreeFoodTests`, .NET spawn/ömür testleri. Nadirlik ve düşman skoru eklendi. Görsel yeme animasyonu sonraki sunum aşamasına ait. |
| 4 · Q-Learning | `StateEncoder`, `QLearningPolicy`, `AttackCoordinator`, `AttackAttemptTracker`. 54 durum × 3 aksiyon, 162 hücre, maskeli epsilon-greedy, terminal devam değeri sıfır. | Saf C# matematik/maske testleri, A1/A2/A3 ve gerçek AttackID kaydı. Teknik iptal eğitim üretmez. |
| 5 · Lokmacı | `LokmaciDirector`, `LokmaciEnemy`, `LokmaciAttacks`, `DashAttack`. Mermi, gecikmeli bomba, hücum hitbox'ı, hasar, kesilme, yeniden doğma ve GameClock. | `LokmaciTests`. A3 alan, engel ve uzun kare regresyonları eklendi. Ayrıntılı görsel uyarılar takipte. |
| 6 · Profiller | `AIProfileSession`, `QProfileRepository`, `pretrained_base.json`. Sürümlü üç kimlik, kalıcılık, Q/ziyaret kayıtları ve ayrı değerlendirme. | [AI kabul matrisi](AI_ACCEPTANCE_MATRIX.md) · [Deney raporu](../../AI_Evaluation.md) |

## Doğrulanmış bulgular ve müdahaleler

| Kimlik | Önem | Kök neden ve düzeltme |
|---|---|---|
| AI-01 | BLOCKER | Önceki kabul kaydı sentetik saldırı ve oyuncu durumu üretiyordu. Gerçek Gameplay prefabı, Q seçimi ve Input System destekli ayrı rota deneyini ekledik. Ölçüm kapsamı ve kalan doğrulama [AI kabul matrisinde](AI_ACCEPTANCE_MATRIX.md). |
| AI-02 | CRITICAL | Profil yüklemeleri JSON kimliğini dosya amacıyla karşılaştırmıyordu. Ana kayıt, yedek ve paket base kimliği ayrı doğrulanır. Yabancı kayıt güvenilir yedeği ezemez. |
| AI-03 | CRITICAL | Sabit temp ve silme/taşıma işlemi ana kayıt için boşluk oluşturuyordu. Aynı klasörde benzersiz temp, kalıcı flush, doğrulama, atomik replace, güvenli yedek ve yazıcı kilidi eklendi. |
| AI-04 | MAJOR | Senkron `Died` olayı, ölümcül saldırının terminal Q güncellemesinden önce diske yazıyordu. Ölümcül temas checkpoint'i saldırı sonucu işlendiğinde yazılır. Dış ölümde açık saldırı teknik iptaldir. |
| AI-05 | MAJOR | Etkin politikayı başka kimliğe bağlamak kirli Q verisini ve açık saldırıyı yanlış profile taşıyabiliyordu. Eski kayıt, ayrı yükleme, teknik iptal ve yeni seçim bağlamı eklendi. Yazma hatasında geçiş olmaz. |
| AI-06 | MAJOR | Testte sahne etkinleştikten sonra Director kapatılınca gerçek dizin kullanılabiliyordu. Önceki iki yerel commit korundu. Test yolu kapanış bitene kadar tutulur ve normal Play oturumunda sıfırlanır. |
| EN-01/03 | MAJOR | A3 görsel şeridi ve hasar kutusu ayrışıyordu. Üç boyutlu tarama, öncelikli katı engel ve tek prefab geometrisi uyarıya, maske ve hasara bağlandı. |
| PL-01/02 | MINOR | Yeni turda önceki hareket kalıyordu ve resume karesi saldırıyı boşuna tüketebiliyordu. Tur reseti hareketi temizler. Yetenek kabulü aktif simülasyon karesini gerektirir. |
| UI-01 | MINOR | Yuvarlanan 39,99 kg veya enerji eşiği yanlış uygunluk izlenimi veriyordu. HUD yaklaşım değerini yukarı yuvarlamaz. |
| FD-01 / EN-02 | MINOR | Her tür katalogda sırayla dönüyor ve Lokmacı ölümü puan vermiyordu. İlk yedi tür görünür. Sonraki doğuşta tür başına 6/3/1 nadirlik ağırlığı, geçerli yenilgide 20 puan uygulanır. Bunlar başlangıç ayarlarıdır. |
| RF-01 | IMPROVEMENT | Önceki statik denetimde URP şablonundaki bazı isteğe bağlı debug/volume GUID'leri çözülememişti. Düzenli başsız Unity testleri ve Gameplay/prefab bağlantılarında bu nedenle bir kırılma doğrulanmadı. Canlı Frame Debugger kontrolü bekliyor. |

Sabit olmayan kare süresinde, eski yetenek ayarı testindeki knockback eşiği baseline'da başarısız oldu. Çok küçük nographics adımları test hedefinin CharacterController minimum mesafesinin altında kalabiliyor. Ölçüm penceresi için testin zamanı sabit adımla ilerletildi. Eşik, efekt ve hasar doğrulamaları korundu.

## GDD ve risk sınırları

Ders GDD v1.0 Bölüm 5–10 ile tam oyun GDD v1.2 Bölüm 6–13 ayrı okundu. Yedi yemek ve ek skor, kilo/yetenek eşikleri, üç model eylemi ve kişisel profil ayrımı ders P0 sözleşmesine göre incelendi. Tam oyunun dev yemekleri, çoklu düşman ve sonraki genişleme özellikleri aşama kapsamının dışında. A2 bombada katı örtü kuralı ders metninde kesin değil, farklı bir kural eklenmedi. İzole oyuncu yolu ve test bootstrap güvenli. Aynı domainde paralel PlayMode, bir profil için birden çok Director, bağımsız süreçte farklı profil örneklerinin birleşmesi ve gerçek güç kesintisinde disk/dosya sistemi davranışı ayrı sınırlar. Dosya kilidi yayınlamayı korur. Ayrı süreçlerdeki eğitimlerin birleştirilmesi garanti edilmez.

PR #23 uzak main'de birleşmiş. Issue #22 açık ve kayıtlı sahibi etkin. Uzak main için başarılı .NET CI güncel yerel düzeltmelerin doğrulaması yerine geçmez. [Testler](TEST_RESULTS.md) · [GUI takibi](COMPUTER_USE_FOLLOWUP.md) · [Aşama 7 hazırlığı](STAGE7_READINESS.md)

## Son canlı doğrulama

Temiz izole kopya Unity 6000.3.29f1 ile açıldı. Gameplay, ilk Play ve çıkış tamamlandı. Üç saldırının canlı isabet ve Q kayıtları, iki profilin ölüm checkpoint'i ve eğitimsiz profilin yeniden yüklenmesi gözlendi. Windows geliştirme build'i çalıştı ve izole profilde öğrenme kaydetti. Telegraphtan karşı oyuna görsel kanıt, hareket/kamera kapsamı, eğitimli yeniden yükleme ve GUI Test Runner bekliyor. [Canlı kanıt](Live/README.md) · [Kontrol listesi](COMPUTER_USE_FOLLOWUP.md)

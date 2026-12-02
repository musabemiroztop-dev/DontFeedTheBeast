# Aşama 0–6 · Son canlı doğrulama

2 Aralık 2026 · Unity 6000.3.29f1 · Grafik işleyen gerçek Editor Game View ve Windows x64 Development Player · Üretim kaynak revizyonu `4297733a43159518b5cbab8c06dc1961fb091f39`.

Geçici proje ve ürün kimliği kullanıldı. Sürekli WASD, dodge, Q ve yemeğe yönelme Unity Input System'in programlı klavye/gamepad girdisiyle yürütüldü. Computer Use, Editor ve Player pencerelerini, Build Profiles ile Test Runner'ı kontrol etti. Kilo ve konum başlangıçları ölçüm amacıyla ayarlandı. Yetenek mesafesi kontrollü kuruldu. A1/A2/A3 tekrarlarında ayrı bir test profiline Q değerleri yüklenip modelin kendi seçim kuralı ve gerçek oyun fiziği çalıştırıldı. Model eğitimi karşılaştırması önceki doğal deneylerden geliyor.

| Grup | Durum ve kanıt |
|---|---|
| 1 · Editor ve Console | PASS. Gameplay, ilk açılış, Play giriş ve çıkışı doğrulandı. Üretim kodunda yeni derleme veya runtime hatası bulunmadı. |
| 2 · Gameplay ve referanslar | PASS. 10 kök, 1 kamera, 0 eksik script. 38 Inspector nesne referansı, 0 eksik. Gameplay etkin, SampleScene kapalı. [Build Profiles ve Inspector](final-build-profiles.jpg) |
| 3 · Açılış, pause ve reset | PASS. Açılışta 0 zaman ölçeğinde basılı Space+W yer değiştirmedi. Reset temel kaynakları ve intro'yu geri getirdi. A2 pause ve resume aynı simülasyon anında 28,0408 sn ölçüldü. Önceki `ResumeCannotChargeAnAttackBeforeSimulationAdvances` ve `PausedInputEventDeliveredAfterResumeIsDiscarded` regresyonları ilk kareyi kapsıyor. |
| 4 · Hareket ve kamera | PASS. 16 kg'da 0,75 sn W ve W+D yaklaşık 4,75 m, sprint 5,73 m, 2.000 kg W 2,15 m. Dört yöndeki basılı girdi x=±19,40 ve z=±16,40 sınırlarında durdu. Paprika tezgâhına doğru ilerleme (3,19; 3,19)'da durdu, Honey ve Mint'te hareket tezgâh boyunca saptı. Dört köşe karelerinde oyuncu kadrajda. [Köşeler](corners.jpg) |
| 5 · Kilo ve HUD | PASS. 16, 26, 36, 60, 80, 320 ve 2.000 kg ayrı karelerde görüldü. Grounded true ve aynı capsule ölçüleri (0,550 / 2,150). Q 39,99'da kilitli, 40'ta açık, 37'de önceki açık durumu koruyor ve altında kapanıyor. E 79,99'da kilitli, 80'de açık, 77'de açık kalıp 76,99'da kapanıyor. HUD 16:9 ve 16:10. [Kilo](weight-gallery.jpg) · [16:10](final-hud-16x10.jpg) |
| 6 · Yemekler | PASS. Yedi farklı model ve iki rastgele yerleşim gözlendi. Oyuncu salataya 10,55 m ve çorbaya 5,52 m uzaktan sanal gamepad ile yürüdü. Ödüller +20/+40, ikinci ödül reddedildi. Adana uyarı/pause zamanı 31,5093 sn, aynı zamanda resume ve 35,5094 sn'de toplanmadan despawn. Canlı yeniden doğuş ile önceden geçen 6/3/1 ağırlık dağılım testi birlikte doğrulandı. [Yedi model](food-gallery.jpg) · [Yaşam döngüsü](food-lifecycle.jpg) |
| 7 · Oyuncu yetenekleri | PASS. Omuz Atışı, Belly Slam ve Shockwave Lokmacı HP'sini 8 → 7 → 4 → 2 düşürdü. Maliyetler 6/24/36, cooldown 1,2/5/9 sn, ikinci çağrılar reddedildi. Knockback büyüklükleri 2,5/0/5, Q stun 0,8 sn ve A3 kesilmesi. Enerji 0,47 iken Q HP/enerji/cooldown değiştirmedi. Basılı tutma ve resume ilk kare regresyonları mevcut PlayMode paketinde. |
| 8 · A1/A2/A3 saldırıları | PASS. Nişan, mermi, bomba uyarısı ve patlama, hücum şeridi ve aktif hitbox kareleri alındı. Üç gerçek hasar önceki canlı turda kaydedilmişti. Bu turda A1 yanal dodge, A2 yürüme ve A3 dodge `Missed` verdi. A3 Belly Slam `Interrupted` verdi. Her örnekte tek AttackID, sonuç, ziyaret ve eğitim güncellemesi. A3 katı engel ve uzun kare kontrolleri otomatik `LokmaciTests` kanıtında. [Saldırı kareleri](attacks.jpg) · [Telemetri](telemetry.txt) |
| 9 · Öğrenme | PASS. Önceki iki doğal profil turu ve ayrı 180 saldırılık deney korundu. Bu oturumun kaçış ve kesilme örnekleri aynı eylem/sonuç sözleşmesini doğruladı. |
| 10 · Profiller | PASS. Her iki kişisel dosyadan yeniden yükleme ve iki yönlü geçiş görüldü. Aktif A2 saldırısı geçişte aynı ID ile `TechnicalCancel` oldu. Önceki ölüm checkpoint'leri ayrı dosyalarda. Bozuk primary testi ayrı test dizininde yedekten 1 eğitim sayacını yükledi. Base SHA-256 değişmedi. |
| 11 · Test Runner ve Console | PASS. EditMode 57/57 GUI. PlayMode 67 geçti, 0 başarısız, 2 koşullu atlama. Ayrı kimlik ve öğrenme opt-in testleri önceki tam pakette geçti. [EditMode](final-editmode-gui.jpg) · [PlayMode](final-playmode-gui.jpg) |
| 12 · Kolezyum | PASS. Açılış, dört köşe ve güneybatı tribünü 16:9/16:10. Aynı kamera açısından farklı anlarda tribün hareketi görüldü. Shader her seyirci için ayrı faz kullanıyor. [Tribün](crowd.jpg) · [Windows açılışı](final-player-intro.jpg) |

## Windows Player

Hash'i önceki başarılı build ile eşleşen `Stage6.exe` doğru süreç penceresinde açıldı. Açılış ve çalışan HUD görüntüsü alındı. Materyaller normal, logda oyuna özgü runtime hatası görünmedi. 486 build uyarısının 485'i Inference Engine/Sentis shader satırlarına eşlendi, kalan birinin kaynağı kesinleşmedi. [Windows Gameplay](final-player-hud.jpg)

## Saldırı telemetrisinin yorumu

A1 `f3d29ce2`, A2 `5e205091`, A3 `35d32b50` kaçışları 800 → 801, ziyaret 0 → 1 ve ödül −3. A3 `201a8f07` kesmesi 800 → 801, ziyaret 0 → 1 ve ödül −4. A3 `b6622418` canlı hasarı +10 verdi. Teknik iptal satırında Q ve ziyaret alanları geçişten sonra seçili yeni politikaya aittir. Bu satır eski profile ikinci güncelleme kanıtı olarak kullanılmaz. `attacks.jpg` farklı kontrollü denemelerin karelerini bir araya getirir.

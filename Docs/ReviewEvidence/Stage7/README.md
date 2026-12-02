# Aşama 7 · Teknik inceleme

[Issue #25](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/25) · Unity 6000.3.29f1 · Başlangıç main `cad1957d063ef367482fcb37942c5f3ccff2626e`

## Sahne akışı ve kayıt

- Build sırası MainMenu → Gameplay. İki menü seçeneği kişisel profillerin gerçek sayaçlarını gösterir. Ön eğitimli kişisel kayıt henüz yoksa paketli temel model kullanılır.
- Duraklatma GameClock’u, fiziği ve sesi tutar. Girdi tuşa yeniden basılana kadar yürüyüşe, koşuya veya kaçınmaya sızmaz. Yeniden başlatma ve ana menüye dönüş, AI profili başarıyla kaydedildiğinde sahneyi değiştirir.
- Sonuç, HP sıfırlandığında ve aynı karedeki terminal AI güncellemesi tamamlandığında hesaplanır. Sayaçlar yemek toplama olayını, mevcut oyun skorunu, GameClock tur süresini ve kaynak değişimlerinde gözlenen en yüksek kiloyu kullanır. Yerel rekor iki profil için ortak ve kalıcıdır.
- Ana ses seviyesi AudioListener’a uygulanır. Efekt seviyesi var olan saldırı seslerine bağlanır. Müzik seviyesi kalıcıdır ve Aşama 8 ses kaynaklarınca kullanılabilir.

## Testler

| Ortam | Sonuç |
|---|---|
| .NET 10 | 82 geçti, 0 atlama |
| Unity EditMode | 57 geçti, 0 atlama |
| Unity PlayMode | 77 geçti, 0 başarısız, 1 atlama |
| Windows x64 Development | Derleme tamamlandı. Son artımlı derleme 0 hata, 0 uyarı. İlk derleme 0 hata, 485 uyarı. |
| Unity canlı Console | 0 hata, 0 uyarı |

9 yeni PlayMode testi, gerçek menü ve Gameplay sahnelerini yükler. Menü başlangıcı, profil sayaçları, profil yüklemesi, çift tıklama, kontroller, ses ayarlarının yeniden yüklenmesi, Editor çıkışı, Escape ve tur sonu kapsanır. İki yeni .NET testi tur sonuçları, tepe kilo, yemek sayısı, rekor ve eğitim artışını kapsar. Aşama 6 ölçümünü yeniden başlatan isteğe bağlı `EvidenceFromRealGameplayAttacksOnSeparateRoutes` deneyi atlandı. Profil yolu sabitleme testi geçti.

## Canlı kanıt

- [Unity ana menü, 16:9](01-main-16x9.png) · [Ses ayarları, 16:9](02-audio-16x9.png) · [Kontroller, 16:10](05-controls-16x10.png)
- [Düzeltilmiş Pause, 16:10](06-pause-16x10.png) · [Gerçek skorlu sonuç, 16:10](07-scored-results-16x10.png) · [Unity Console](editor-console-16x10.jpg)
- [Windows doğal ölüm](windows-natural-results.jpg) · [Ön eğitimli Windows sonucu](windows-pretrained-results.jpg) · [Windows profil sayaçları](windows-menu-two-profile-counters.jpg)

Game View’da fareyle profil seçimi ve sahne geçişleri, Input System’e verilen Escape ve W, Devam Et, Yeniden Başlat, Tekrar Oyna ve Ana Menüye Dön doğrulandı. Geçici kabul aracı oyuncuyu gerçek yemeğin temas konumuna taşıdı. Toplama sonrasında 10 skor ve bir yemek kaydedildi. Duraklatma aralığında süre 7,40 saniyede, eğitim sayısı 28’de kaldı. Sonuçta 61,8 kg tepe değer ve dört tur içi AI güncellemesi gösterildi. Doğal ölüm ayrı turlarda gözlendi. Canlı test, normal oyun kullanıcı verisinden ayrı uygulama kimliği kullandı.

Windows Player’ın kendi penceresinde başlangıç, iki profil, doğal ölüm, Tekrar Oyna, ana menüye dönüş ve Çıkış doğrulandı. Masaüstü aracından gönderilen Escape, Windows Player’da paneli açmadı. Bu nedenle Windows Player’daki fiziksel klavye ile Pause/Resume açık kabul maddesidir. Unity PlayMode ve gerçek Game View kontrolleri Input System üzerinden Escape davranışını doğruladı.

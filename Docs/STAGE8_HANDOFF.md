# Aşama 8 devir raporu

> **15 Aralık 2026 güncellemesi:** Bu belge 12 Aralık tarihli tarihsel devir anını korur. 8E ve 9A–9D daha sonra tamamlandı. Sıradaki aktif görev 9E yayın hazırlığıdır. Güncel commit, test ve kalan görevler için [RELEASE_STATUS.md](RELEASE_STATUS.md) esas alınır.

12 Aralık 2026 · Proje sahibi Musab Emir Öztop · Devralan Hüseyin (@huseyinkocakk)

Devir tabanı, onaylı PR #33 birleştirildikten sonra doğrulanan `main` SHA’sı [`39d177ba407cf7172501ac548fad1aa26f3b572b`](https://github.com/musabemiroztop-dev/DontFeedTheBeast/commit/39d177ba407cf7172501ac548fad1aa26f3b572b). İşe başlarken [güncel main](https://github.com/musabemiroztop-dev/DontFeedTheBeast/commits/main/), [ortak sıra](SHARED_TASK_QUEUE.md) ve [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) birlikte kontrol edilir.

**İlk iş 8E bütünleşik kabul.** Normal Gameplay’de Şef ve Lokmacı animasyonlarının gerçek oyun olaylarına, efektlere ve müziğe uyumunu kanıtla. Kabul edilmiş varlıkları koru. Bu devir sırasında 8E veya 9A başlatılmadı. GDD’nin 100 puanlık temel özellikleri geliştirildi. Nihai doğrulama, yayın ve teslim açık.

## Tamamlanan işler ve kanıtlar

| Aşama | Durum ve kapsam | Kayıt |
| --- | --- | --- |
| 0–6 | COMPLETED · Temel oyun, arena, hareket, yetenekler, Lokmacı A1–A3, Q-Learning ve profiller | [Ortak sıra ve önceki PR’lar](SHARED_TASK_QUEUE.md) · [AI değerlendirmesi](AI_Evaluation.md) · [Aşama 6 canlı kanıtı](ReviewEvidence/Stage6/Live/Final/README.md) |
| 7 | COMPLETED · Ana menü, pause, sonuç, yeniden başlatma ve menüye dönüş | [PR #26](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/26) · [Kabul](ReviewEvidence/Stage7/README.md) |
| 8A | COMPLETED · Şef, sürekli kilo deformasyonu, rig, animasyon ve Gameplay entegrasyonu | [PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30) · [Kabul](ReviewEvidence/Stage8A/README.md) |
| 8B | COMPLETED · Lokmacı, rig, sekiz animasyon ve oyun olayı entegrasyonu | [PR #31](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/31) · [Kabul](ReviewEvidence/Stage8B/README.md) |
| 8C | COMPLETED · Oyun olaylarına bağlı 20 efekt, teknik ve işitsel kabul | [PR #32](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/32) · [Kabul](ReviewEvidence/Stage8C/README.md) |
| 8D | COMPLETED · Festival Arenası, 16 efektin işitsel iyileştirmesi, MainMenu müzik çıkışı, teknik ve işitsel kabul | [PR #33](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/33) · [Onaylı revizyon](https://github.com/musabemiroztop-dev/DontFeedTheBeast/commit/638acb01d5a90e5de824ac61fc21330b3489ce71) · [Dinleme](ReviewEvidence/Stage8D/ListeningReview.md) |

Musab son Windows deneme sürümünü bizzat test etti. Şef efektleri, yemek, yürüme ve koşma, Lokmacı saldırıları, Gameplay ve ana menü müziği, pause, resume, restart ve ana menüye dönüş kabul edildi. MainMenu kamerasına eksik AudioListener eklendi. Tek müzik kaynağı menüde %16, Gameplay’de %24 temel kazanç kullanır. Müzik/Efekt/Genel ayarları korundu.

8C ilk kabulünde Unity EditMode 4/4, PlayMode 18/18, .NET 82/82 ve Python 7/7 geçti. İşitsel revizyonda Unity EditMode 1/1 ve PlayMode 9/9 geçti. Son menü düzeltmesinde Unity PlayMode 4/4, efektler kapalıyken menü çıkış sinyali ve Windows x64 derlemesi doğrulandı. Son revizyonun [Project CI](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/48981541866) işleri başarılı. Bu devirde testler ve derleme tekrarlanmadı.

## Kaynaklar ve korunacak sistemler

- [Unity kaynakları](../Assets/_Game), [Gameplay ve MainMenu](../Assets/_Game/Scenes), [prefablar](../Assets/_Game/Prefabs), [karakter FBX, animasyon, materyal ve dokuları](../Assets/_Game/Art/Characters), [Şef Blender](../ArtSource/Characters/Chef/Chef.blend), [Lokmacı Blender](../ArtSource/Characters/Lokmaci/Lokmaci.blend).
- [Ses varlıkları](../Assets/_Game/Audio), [Festival Arenası WAV](../Assets/_Game/Audio/Resources/Stage8D/FestivalArena.wav), [8C üretim betikleri](../ArtSource/Audio/Stage8C), [8D üretim betiği](../ArtSource/Audio/Stage8D), [ses kaynakları ve lisanslar](ReviewEvidence/Stage8C/Credits.md), [müzik kabulü](ReviewEvidence/Stage8D/README.md), [onaylı görsel referanslar](VisualReferences/Stage8_Final).
- [Q-Learning ve oyun kaynakları](../Assets/_Game/Scripts), [paketli önceden eğitilmiş profil](../Assets/_Game/Resources/AI/pretrained_base.json), [Unity testleri](../Assets/_Game/Tests), [repo testleri](../Tests), [geliştirme günlüğü](DEVELOPMENT_LOG.md).
- Şef ve Lokmacı model kimliği, animasyonları, hasar, hitbox ve saldırı zamanlaması, Q seçimi ve AttackID başına tek öğrenme güncellemesi korunur. Kişisel AI kayıtları, deneme build’leri, geçici dosyalar ve Unity Library yerel kalır.

Dört eski çalışma kopyasındaki Unity serileştirme farkları yerel yamalarla yedeklendi. Devir tabanındaki proje varlıkları GitHub'da doğrulandı.

## Kalan zorunlu işler

1. **8E · Bütünleşik kabul.** Normal Gameplay’de Şef ve Lokmacı animasyonlarının gerçek olaylar, efektler ve müzikle eşleşmesini doğrula. Önceki onayları koru.
2. **9A · AI nihai doğrulaması ve F3 paneli.** 60 puanlık kriter için A1 mermi, A2 gecikmeli bomba, A3 hazırlık ve hücum, Q-Learning ile gerçek seçim, 54 durum ve 162 Q değeri, gerçek sonuçtan öğrenme, AttackID başına tek güncelleme, eğitimsiz/eğitimli profil karşılaştırması, yeniden açılışta kalıcılık ve gerçek Gameplay performansını doğrula. [AI değerlendirmesi](AI_Evaluation.md) ve [Aşama 6 kanıtı](ReviewEvidence/Stage6/Live/Final/README.md) başlangıç kaynağıdır. Önceki sınırlı deney 108 eğitim ve 72 değerlendirme saldırısı içeriyordu. Ortalama ödül eğitimsizde 2,778, eğitimlide 3,500 idi. Güncel sürümde yeniden doğrula.
   - F3 ile açılıp kapanan salt okunur panel aktif profili, mevcut durumu, seçilen saldırıyı, seçim nedenini ve keşif/sömürü durumunu, A1/A2/A3 Q değerlerini, son sonucu, gerçek ödül/cezayı, önceki/sonraki Q değerini, toplam eğitim ve isabet/kaçırma sayaçlarını ve son saldırı geçmişini gösterir.
   - Sunumda gerçek bir mermi kaçırma ve bomba isabeti gibi sonuçların ödüle ve Q değişimine nasıl yansıdığını göster. Mevcut algoritma korunur. Sahte veri, zorunlu seçim ve önceden hazırlanmış öğrenme animasyonu kapsam dışıdır.
3. **9B · Menü ve pause.** Windows’ta fiziksel klavyeyle ESC, resume, restart, menüye dönüş, sonuç ekranı, ses ayarları ve AI profil seçimini doğrula.
4. **9C · Nihai testler.** .NET Release, Unity EditMode/PlayMode, ilgili Python, GitHub CI ve gerçek Gameplay. AI kayıt bütünlüğü, performans ve kararlılık ölçülür. **Bilinen sorun:** Normal Gameplay’de görünen test hedef tahtasını kaldır veya devre dışı bırak. Test prefabını ve mevcut altyapıyı koru.
5. **9D · Windows x64.** Dağıtım derlemesini çevrimdışı ve temiz başlangıçta çalıştır. Gerçek oynanış ve performansı kontrol et. Geliştirme araçları ve test nesneleri dağıtıma girmez. F3 paneli sunum için erişilebilir kalır.
6. **9E · GitHub ve itch.io.** README’ye oyun, kontroller, mekanikler, AI öğrenmesi, eğitim sonuçları, gerçek görüntüler, ekip, kaynak/lisanslar ve test sonuçlarını ekle. itch.io sayfası ve indirilebilir oyun hazırlanır. Kamuya açmadan önce kişisel veri, anahtar ve lisans kontrolüyle kullanıcı onayı alınır.
7. **9F · Video ve LinkedIn.** 2–5 dakikalık gerçek oyun videosunda oyuncu, üç Lokmacı saldırısı, canlı AI, animasyon ve ses/müzik gösterilir. LinkedIn ve video bağlantıları README’ye eklenir.
8. **9G · Nihai teslim.** Puanlama için PASS / FAIL / BLOCKED tablosu, GitHub, itch.io, video ve LinkedIn bağlantılarıyla Ekampüsün bireysel teslim gereklilikleri doğrulanır.

### Vakit kalırsa

Lokmacı saldırılarından kaçış kolaylığını değerlendir. A1 fırlatma ve A2 hazırlama/fırlatma animasyonları, mermi/bomba görselleri ve patlama VFX’i isteğe bağlıdır. Zorunlu işler önceliklidir.

Her aşamanın sonunda hedefli doğrulama, commit, push ve kısa kanıt kaydı oluştur. Güncel main’den ilgili iş dalını aç ve [ekip protokolünü](TEAM_WORKFLOW.md) izle.
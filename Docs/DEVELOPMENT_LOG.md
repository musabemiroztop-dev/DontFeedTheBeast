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

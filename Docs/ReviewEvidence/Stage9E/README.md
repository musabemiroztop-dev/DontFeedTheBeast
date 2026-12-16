# 9E · Yayın hazırlığı

15 Aralık 2026 · [Issue #43](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43) · Durum: COMPLETED.

README güncellendi; gerçek Şef, Lokmacı ve F3 ekran görüntüleri mevcut kanıt dosyalarından kullanıldı. Güncel teknik durum, testler ve kaynak bağlantıları kaydedildi. İlk dokümantasyon PR'ı mevcut varlıkları ve 9D ZIP'ini korudu. Yerel 9E adayının doğrulaması aşağıdadır.

## itch.io sayfası için taslak

**Başlık:** DON'T FEED THE BEAST

**Kısa açıklama:** Yemek topla, kilonu yönet ve her turda öğrenen Lokmacı'ya karşı Büyük Açık Büfe arenasında hayatta kal.

**Açıklama:** Bursa Teknik Üniversitesi Oyun Programlama dersi için geliştirilmiş izometrik 3D arena oyunu. Şef ile yedi çeşit yemek topla, enerji ve açlığı dengede tut, kilo bazlı yeteneklerini kullan. Lokmacı üç farklı saldırısını Q-Learning ile seçer ve gerçek sonuçlardan öğrenir. Eğitimsiz ya da ön eğitimli profili seç; F3 ile canlı kararları ve öğrenme güncellemelerini gözlemle. Özgün karakterler, animasyonlar, oyun olaylarına bağlı sesler ve Festival Arenası müziği içerir.

**Platform:** Windows x64. **Paket etiketi:** v1.0 ders dağıtımı. Unity proje ayarındaki bundleVersion 0.1.0'dır; kabul edilmiş ZIP yeniden üretilmeden bu farklılık açıkça belirtilir.

**Kurulum:** ZIP'in tamamını çıkar, EXE'yi çalıştır. Unity veya internet gerekmez. WASD hareket, Shift sprint, Space kaçınma, sol tık Omuz Atışı, Q Belly Slam, E Shockwave, ESC pause, F3 AI paneli.

**Donanım:** Windows x64, Direct3D uyumlu GPU. Windows 11 / i7-13620H / RTX 4060 Laptop GPU ile doğrulanmış; minimum donanım eşiği ölçülmemiştir.

**Görseller:** [Şef](../Stage8A/chef-500kg.png), [Lokmacı](../Stage8B/a3-charge.png), [F3](../Stage9A/f3-learning.png). Bunlar gerçek Gameplay kareleridir.

**Yükleme:** Yerel 9E adayı `DontFeedTheBeast-Windows-x64-v1.0.zip`, 63.971.813 bayt. SHA-256 ve açılış doğrulaması aşağıdadır.

**Fiyat/görünürlük:** Ders teslimine uygun ücretsiz erişilebilir dağıtım önerisi; proje sahibinin yayın kararı ve onayı gerekir. Bu metin, aşağıdaki yayın kabulünden önce hazırlanmış taslaktır.

## Yayın öncesi kontrol

Güncel teknik kabul commit'inin recursive Git ağacında 1.303 blob yolu incelendi; .env, özel anahtar uzantıları, kişisel AI JSON adları ve Unity UserSettings/Library/Temp/Logs gibi bilinen hassas yol kalıplarına rastlanmadı. Bu yalnız dosya adı kontrolüdür; içerik, Git geçmişi, ikili varlıklar ve yerel ZIP için kapsamlı yayın güvenliği onayı değildir. Kaynak lisans notları [SFX](../Stage8C/Credits.md) ve [müzik](../Stage8D/Credits.md) içinde bulunuyor. Genel kaynak kodu lisansı ve tüm üçüncü taraf varlıkların dağıtım uygunluğu proje sahibiyle teyit edilmeli. Yeni bir lisans tek taraflı atanmadı.

İlk taslağın denetim maddeleri aşağıdaki yayın adayı ve yeniden doğrulama kayıtlarında ele alındı. 9F ve 9G henüz başlamadı.

## Yerel yayın adayı · 15 Aralık 2026

- Unity 6000.3.29f1 ile Windows x64 Release üretildi. Kaynak `2813fd2f7ce1726b7f296915d3a57f696e5e71d9`. İki FBX'te yalnız gömülü yerel kullanıcı alanı eşit bayt uzunluğuyla anonimleştirildi. Kod, geometri, rig ve animasyon verileri korunuyor.
- `DontFeedTheBeast-Windows-x64-v1.0.zip`, 63.971.813 bayt, 207 dosya. SHA-256 `99C15086786B24F154BAC630DA4D4B53A5C924D0F99C1E754556D70D7DEEE882`. Arşiv bütünlüğü ve dosya hash'leri doğrulandı. Kişisel AI verileri, yerel proje ayarları ve geliştirme çıktıları paket dışında kaldı.
- Arşivden çıkarılan EXE, kayıtlı ekran tercihleri geçici olarak ayrıldığında ve çözünürlük argümanı verilmeden 2560×1600 kenarlıksız açıldı. Windows Player yanıt verdi. Kişisel AI dosyaları ve ses ayarları eşleşti. Önceki ekran tercihleri geri yüklendi.
- Anthousai ve HonorHunter Foley kaynakları CC0 1.0. Özgün müzik ve karakter kredileri, ilgili Unity paket bildirimleri ve tam sürümle eşleşen [Unity Windows Mono yayın bildirimleri](https://unity.com/releases/editor/whats-new/6000.3.29f1#third-party-notices) ZIP içinde `ThirdPartyNotices` altında bulunur.
- 42 test raporunun XML'i doğrulandı. Yerel kullanıcı adları, bilgisayar adı alanları ve bir GDD dosyasındaki yazar meta verisi anonimleştirildi. Teknik proje yolları tutuldu. Korunan Git geçmişinde önceki yerel kimlik alanları ve kişisel e-posta adresleri hâlâ erişilebilir. Kamuya açık GitHub onayı açık. itch.io yayını yapılmadı.

## Yayın adayı yeniden doğrulaması

- Windows ZIP yeniden derleme yapılmadan doğrulandı. 207 dosyanın CRC kontrolü ve SHA-256 eşleşti. Normal Player sahneleri ve sürümle eşleşen Unity Windows Mono bildirimleri arşivde. Kişisel AI dosyaları, PDB, yerel proje ayarları ve derleme logları arşiv dışında.
- Anthousai ve HonorHunter kayıtlarının CC0 lisansı [elma](https://freesound.org/people/Anthousai/sounds/398756/) ve [domates](https://freesound.org/people/HonorHunter/sounds/271666/) kaynaklarından doğrulandı. ZIP ilgili Unity paket lisanslarını ve 6000.3.29f1 Windows Mono bildirimlerini içeriyor. Resmî bildirim Mono, DirectML ve Direct3D 12 bileşenlerini de kapsıyor.
- Güncel değişikliklerde 42 test raporu ayrıştırıldı. İki FBX byte karşılaştırmasında farklar anonimleştirme alanlarıyla sınırlı. Zararsız teknik yollar korundu.
- Yeniden doğrulama sırasında GitHub yayını ekip onayını bekliyordu. Daha sonra alınan onay ve kullanıcı kabulü aşağıda kayıtlıdır.

## Yayın ve kullanıcı kabulü

- GitHub deposu ortak onayla herkese açıldı ve oturum açmadan erişim doğrulandı. [Ortak onay](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43#issuecomment-7746058692)
- Musab, yayımlanan Windows x64 oyununu itch.io üzerinden indirdiğini ve başarıyla çalıştırdığını bildirdi. 9E kullanıcı kabulü tamamlandı. Bağımsız oturum açmadan sayfa erişimi HTTP 200 döndürdü. [itch.io oyun sayfası](https://musabemiroztop.itch.io/dont-feed-the-beast)
- 9F kapsamında 4:29 uzunluğundaki video yayımlandı. YouTube oynatılabilirlik kontrolü oturum açmadan geçti. LinkedIn paylaşımı bekliyor. [Oynanış videosu](https://www.youtube.com/watch?v=x4AwnhSWK3w)

# 9E · Yayın hazırlığı

15 Aralık 2026 · [Issue #43](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43) · Durum: IN_PROGRESS.

README güncellendi; gerçek Şef, Lokmacı ve F3 ekran görüntüleri mevcut kanıt dosyalarından kullanıldı. Güncel teknik durum, testler ve kaynak bağlantıları kaydedildi. Bu dokümantasyon çalışması Unity kodunu, varlıkları veya doğrulanmış ZIP'i değiştirmez.

## itch.io sayfası için taslak

**Başlık:** DON'T FEED THE BEAST

**Kısa açıklama:** Yemek topla, kilonu yönet ve her turda öğrenen Lokmacı'ya karşı Büyük Açık Büfe arenasında hayatta kal.

**Açıklama:** Bursa Teknik Üniversitesi Oyun Programlama dersi için geliştirilmiş izometrik 3D arena oyunu. Şef ile yedi çeşit yemek topla, enerji ve açlığı dengede tut, kilo bazlı yeteneklerini kullan. Lokmacı üç farklı saldırısını Q-Learning ile seçer ve gerçek sonuçlardan öğrenir. Eğitimsiz ya da ön eğitimli profili seç; F3 ile canlı kararları ve öğrenme güncellemelerini gözlemle. Özgün karakterler, animasyonlar, oyun olaylarına bağlı sesler ve Festival Arenası müziği içerir.

**Platform:** Windows x64. **Paket etiketi:** v1.0 ders dağıtımı. Unity proje ayarındaki bundleVersion 0.1.0'dır; kabul edilmiş ZIP yeniden üretilmeden bu farklılık açıkça belirtilir.

**Kurulum:** ZIP'in tamamını çıkar, EXE'yi çalıştır. Unity veya internet gerekmez. WASD hareket, Shift sprint, Space kaçınma, sol tık Omuz Atışı, Q Belly Slam, E Shockwave, ESC pause, F3 AI paneli.

**Donanım:** Windows x64, Direct3D uyumlu GPU. Windows 11 / i7-13620H / RTX 4060 Laptop GPU ile doğrulanmış; minimum donanım eşiği ölçülmemiştir.

**Görseller:** [Şef](../Stage8A/chef-500kg.png), [Lokmacı](../Stage8B/a3-charge.png), [F3](../Stage9A/f3-learning.png). Bunlar gerçek Gameplay kareleridir.

**Yükleme:** Mevcut `DontFeedTheBeast-Windows-x64-v1.0.zip`, 63.805.259 bayt. [Kabul ve SHA-256](../Stage9D/README.md).

**Fiyat/görünürlük:** Ders teslimine uygun ücretsiz erişilebilir dağıtım önerisi; proje sahibinin yayın kararı ve onayı gerekir. Bu taslak henüz oluşturulmuş bir itch.io sayfası değildir.

## Yayın öncesi kontrol

Güncel teknik kabul commit'inin recursive Git ağacında 1.303 blob yolu incelendi; .env, özel anahtar uzantıları, kişisel AI JSON adları ve Unity UserSettings/Library/Temp/Logs gibi bilinen hassas yol kalıplarına rastlanmadı. Bu yalnız dosya adı kontrolüdür; içerik, Git geçmişi, ikili varlıklar ve yerel ZIP için kapsamlı yayın güvenliği onayı değildir. Kaynak lisans notları [SFX](../Stage8C/Credits.md) ve [müzik](../Stage8D/Credits.md) içinde bulunuyor. Genel kaynak kodu lisansı ve tüm üçüncü taraf varlıkların dağıtım uygunluğu proje sahibiyle teyit edilmeli. Yeni bir lisans tek taraflı atanmadı.

Kalan: yerelde ZIP SHA-256, repo ve geçmişin hassas veri/anahtar incelemesi, üçüncü taraf varlık lisans doğrulaması, Musab'ın kamuya açma onayı, gerçek public GitHub/itch.io erişimi ve indirme kontrolü. Bu hazırlık PR'ı yayın izni değildir. 9F ve 9G henüz başlamadı.

# DON'T FEED THE BEAST

Bursa Teknik Üniversitesi BLM0364 Oyun Programlama dersi için geliştirilen, tek oyunculu 3D izometrik hayatta kalma oyunu. Büyük Açık Büfe arenasında Şef'i yönet, yemek topla, kaynaklarını dengede tut ve oynadıkça saldırı seçimini güncelleyen Lokmacı'dan kaçın. Kilo değişimi karakterin görünümünü, hareketini ve yeteneklerini etkiler.

**[Windows x64 oyunu indir (itch.io)](https://musabemiroztop.itch.io/dont-feed-the-beast)** · **[Oynanış videosunu izle (YouTube, 4:29)](https://www.youtube.com/watch?v=x4AwnhSWK3w)**

**Ders sürümü** Windows x64 yayında. [Güncel teslim durumu](Docs/RELEASE_STATUS.md)

## Oyun içi görüntüler

Aşağıdaki kareler gerçek Unity Gameplay testlerinden alınmıştır; konsept görseller değildir.

![Şef ve festival arenası](Docs/ReviewEvidence/Stage8A/chef-500kg.png)

![Lokmacı hücum sırasında](Docs/ReviewEvidence/Stage8B/a3-charge.png)

![Canlı AI öğrenme paneli](Docs/ReviewEvidence/Stage9A/f3-learning.png)

## İndirme ve çalıştırma

`DontFeedTheBeast-Windows-x64-v1.0.zip` (63.971.813 bayt, 207 dosya) itch.io üzerinden indirilebilir. [Oyunu indir](https://musabemiroztop.itch.io/dont-feed-the-beast) · [Paket doğrulaması ve SHA-256](Docs/ReviewEvidence/Stage9E/README.md#yerel-yayın-adayı--15-aralık-2026)

ZIP'in tamamını bir klasöre çıkarın ve oyun EXE'sini çalıştırın. EXE'yi Data klasörü ve diğer çalışma dosyalarından ayırmayın. Unity Editor veya internet bağlantısı gerekmez. 9E paketi temiz ekran tercihleriyle kenarlıksız tam ekranda açıldı. Fiziksel ESC/F3, çevrimdışı oynanış, normal çıkış ve ayrı EXE oturumunda AI kaydının yüklenmesi 9D paketinde doğrulandı.

## Kontroller

| Tuş | İşlev |
| --- | --- |
| WASD | Hareket |
| Shift | Sprint |
| Space | Yönlü kaçınma |
| Sol tık | Omuz Atışı |
| Q | Belly Slam (40 kg'da açılır) |
| E | Shockwave (80 kg'da açılır) |
| ESC | Duraklatma / devam |
| F3 | Salt okunur canlı AI paneli |

Yemekler temasla toplanır. Açlık, enerji, kilo, kalpler ve skor HUD'da izlenir. Tur 0 HP'de sona erer; yeniden başlatma AI öğrenmesini silmez.

## Lokmacı ve öğrenme sistemi

Lokmacı'nın üç ayrı oyun aksiyonu C# tabular Q-Learning politikasıyla seçilir: A1 yiyecek mermisi, A2 gecikmeli alan saldırısı, A3 hazırlık ve aktif hücum. Uyarılar, animasyonlar, sesler ve oyun içi sonuçlar mevcut saldırı akışına bağlıdır. Model 54 durum, üç eylem ve 162 Q değeri kullanır. Epsilon-greedy seçimden sonra gerçek oyun sonucuna göre güncelleme yapar; her AttackID yalnız bir kez öğrenmeye dönüşür.

Ana menüde eğitimsiz veya 108 güncellemelik ön eğitimli başlangıç profili seçilebilir. Kişisel kayıtlar birbirinden ayrıdır ve yerelde saklanır. F3 paneli profil, durum, Q değerleri, seçim nedeni, epsilon, gerçek ödül ve son saldırı geçmişini gösterir.

| 9A eşleştirilmiş Gameplay ölçümü | Eğitimsiz | Ön eğitimli |
| --- | ---: | ---: |
| İsabet | 10/24 | 12/24 |
| Ortalama ödül | 2,42 | 3,50 |
| Öğrenme sayacı | 0 → 24 | 108 → 132 |

48 benzersiz AttackID'nin her biri bir Q güncellemesi üretti. Küçük örneklem genel performans üstünlüğünü kanıtlamaz. Önceki deneyler, yöntem ve ham sonuçlar: [AI değerlendirmesi](Docs/AI_Evaluation.md), [9A kabulü](Docs/ReviewEvidence/Stage9A/README.md).

## Teknik kabul

Şefin 10 ve Lokmacı'nın 8 animasyonu, 20 ses olayı, Festival Arenası müziği, ses ayarları, menü, pause ve sonuç ekranı tamamlandı. 9C regresyonunda .NET 82/82, Unity EditMode 61/61, Python 15/15 ve iki koşuda 90 ayrı PlayMode kontrolü doğrulandı. İlk tam PlayMode koşusundaki test düzeneği hatası düzeltildi; hedefli tekrar 2/2 geçti. Toplam 248 farklı test, atlanan test yok.

9D dağıtım derlemesi 0 hata ve 485 incelenmiş shader uyarısıyla tamamlandı. Windows x64 koşusunda dağıtımı engelleyen hata görülmedi. Aynı ZIP ile izole profilde 0 → 5 öğrenme ve ayrı EXE oturumunda 5 güncellemenin korunması doğrulandı.

**Test edilen donanım:** Windows 11, Intel i7-13620H, RTX 4060 Laptop GPU, 16 GB RAM (9C); 9D, 1280×720 pencereli Direct3D 12 koşusunda 11,99 saniyede 553,89 FPS ortalama, 1,587 ms medyan, 3,605 ms P95. Bu kısa ölçüm tüm cihazlara genellenemez. Resmî minimum donanım gereksinimleri farklı cihazlarda ölçülmedi. Windows x64 ve Direct3D uyumlu grafik sürücüsü önerilir.

- [Bütünleşik animasyon/ses kabulü](Docs/ReviewEvidence/Stage8E/README.md)
- [Menü ve pause kabulü](Docs/ReviewEvidence/Stage9B/README.md)
- [Nihai regresyon](Docs/ReviewEvidence/Stage9C/README.md)
- [Windows dağıtım kabulü ve hash](Docs/ReviewEvidence/Stage9D/README.md)

## Kaynak koddan çalıştırma

1. Herkese açık depoyu klonlayın.
2. Unity Hub ile Unity 6000.3.29f1 sürümünü kurun ve proje kökünü açın. Proje URP kullanır.
3. MainMenu sahnesinden Play Mode başlatın.
4. .NET 10 SDK ile `dotnet test Tests/Repository.Tests/Repository.Tests.csproj --configuration Release` çalıştırılabilir. Unity EditMode ve PlayMode testleri Unity Test Runner'da ayrı yürütülür.

GitHub Actions .NET ve Python gait analiz testlerini çalıştırır; yerel Unity testleri ayrıca raporlanır.

## Ekip ve kaynaklar

- Musab Emir Öztop — [musabemiroztop-dev](https://github.com/musabemiroztop-dev): proje sahipliği, Şef ortak üretimi, menü/entegrasyon, ses ve müzik çalışmaları.
- Hüseyin Koçak — [huseyinkocakk](https://github.com/huseyinkocakk): Q-Learning ve düşman sistemleri, Şef ortak üretimi, Lokmacı, bütünleşik kabul, F3 ve dağıtım doğrulaması.

Katkılar PR ve commit geçmişinde ayrıntılı kayıtlıdır. Unity/C#, Blender ve Python kullanılmıştır. Karakterler proje kapsamında üretilmiştir. Ses ve müzik kaynakları: [SFX ve CC0 Foley kredileri](Docs/ReviewEvidence/Stage8C/Credits.md), [özgün müzik kredileri](Docs/ReviewEvidence/Stage8D/Credits.md). Kaynak kod için ayrıca genel bir açık kaynak lisansı ilan edilmiş değildir; kamuya açık erişim otomatik yeniden kullanım izni anlamına gelmez.

## Geliştirmede yapay zekâ kullanımı

Ekip, geliştirme ve doğrulama çalışmalarında Codex desteğinden yararlandı. Lokmacı’nın saldırı seçimi ve öğrenmesi yukarıda açıklanan oyun içi C# Q-Learning sistemiyle çalışır.

## Proje belgeleri ve ekip paylaşımı

[Ders GDD](Docs/Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md) · [Teknik kabul ve dağıtım](Docs/RELEASE_STATUS.md) · [Teknik geliştirme geçmişi](Docs/DEVELOPMENT_LOG.md) · [LinkedIn ekip paylaşımı](https://lnkd.in/p/gR_8HkBD)

# Aşama 9D · Windows x64 yayın paketi

[Issue #41](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/41) · Kaynak `1dec5b5570e829568ad813e815dcc2d92709f66a` · Unity 6000.3.29f1

- Paket `DontFeedTheBeast-Windows-x64-v1.0.zip`, 63.805.259 bayt ve 188 dosya. SHA-256 `0F54C900E4CF469BFFA02D2690C12333A136934B5A76388B6AF0CA6CB872F9AF`. Ayrı dizine çıkarılan tüm dosyalar derleme çıktısıyla SHA-256 eşleşti.
- Unity Windows x64 derlemesi `BuildOptions.None`, 0 hata ve 485 uyarıyla tamamlandı. Unity, bazı shader varyantları ve diğer derleme girdileri için uyarı verdi. Player başlangıcı MainMenu, etkin test hedefi 0. Burst teşhis klasörü, özel AI kayıtları ve ölçüm betikleri paketin dışında. Paketli ön eğitim MainMenu'de 108 güncelleme ile açıldı.
- Unity Editor kapalıyken çıkarılan EXE, MainMenu'de eğitimsiz ve ön eğitimli profilleri gösterdi. Normal arena, Şef ile Lokmacı, saldırı uyarısı, sonuç ekranı ve Tekrar Oyna gözlemlendi. Eğitimsiz profil 0'dan başladı. İlk sonuç ekranında +5, sonraki turlarda yerel JSON'da 32 güncelleme gözlemlendi.
- Kullanıcı internet bağlantısını keserek Gameplay, fiziksel F3, fiziksel ESC, Devam Et, müzik ve efektleri doğruladı. Otomasyonla gönderilen F3 ve ESC girişleri bu koşuda oyuna ulaşmadı. Çevrimdışı ve fiziksel giriş sonucu kullanıcı gözlemidir. Windows Player logunda kritik hata bulunmadı.
- Tekrar Oyna üzerinden yerel öğrenme korundu. Menüdeki Çıkış düğmesi ve EXE kapatıldıktan sonra yeni süreçte yeniden yükleme bu pakette henüz doğrulanmadı. Fiziksel ESC otomasyon oturumunu durdurdu. Süre sınırı sonunda test kapatıldı. Üç kişisel AI kaydı SHA-256 ile, 21 kullanıcı ayarı değer ve tür karşılaştırmasıyla doğrulanarak geri yerleştirildi.

## Derleme uyarıları

| Logdaki shader uyarısı | Adet |
| --- | ---: |
| Sentis ConvGeneric, desteklenmeyen TRANSPOSE_OUTPUT varyant birleşimi | 460 |
| Diğer Sentis shader'ları, işaretli ve işaretsiz değer türü uyuşmazlığı | 15 |
| Diğer Sentis shader'ları, tamsayı bölme veya mod performansı | 9 |
| Sentis ScatterND, döngü değişkeni adı çakışması | 1 |
| Toplam | 485 |

BuildReport toplamıyla 485 shader uyarısı birebir eşleşir. Log ayrıca 11 URP Terrain shader uyumluluk satırı ve 24 platform veya fallback açıklaması içerir. Bunlar ayrı tanısal satırlardır. Oyun içi Q-Learning C# politikası ve yerel profil kaydı Sentis shader'larını çağırmaz. Derleme başarılı ve hata sayısı 0. Doğrulanan Windows x64 koşusunda eksik dosya veya dağıtımı engelleyen bir hata görülmedi. Ayrı süreçte Çıkış ve kayıt yükleme kabulü açık.

## Yayın EXE performansı

Intel Core i7-13620H, RTX 4060 Laptop GPU, Windows 11, Direct3D 12. Pencereli 1280×720 başlangıç ayarı. PresentMon 2.6.1, gerçek Gameplay'de ana swap chain için 11,990 sn boyunca 6.641 sunum kaydetti. SyncInterval 0. Ölçüm sunumlar arasındaki süreyi kullanır.

| Ortalama FPS | Medyan | P95 |
| ---: | ---: | ---: |
| 553,89 | 1,587 ms | 3,605 ms |

[PresentMon konsol belgeleri](https://github.com/GameTechDev/PresentMon/blob/main/README-ConsoleApplication.md). ZIP ve yerel ölçüm çıktıları kaynak deposunun dışında tutulur. 9C'nin 248 testi bu aşamada tekrarlanmadı.

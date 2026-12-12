# Aşama 9B · Menü ve pause nihai kabulü

[Issue #37](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/37) · Unity 6000.3.29f1 · Kaynak `22203604e06443d061d7b76d1e0bb9b22110d16d`

Windows x64 kabul derlemesi başarıyla üretildi. Yerel kullanıcı ayarlarını ve AI dosyalarını korumak için kabul derlemesi `DontFeedTheBeast-Stage9B-2220360` uygulama adını kullandı. EXE SHA-256 `F06DFA52EE526DF882A71502F7868A98FC019F9E9696E4CC6EEA00E964F9F1DF`.

| Kontrol | Gözlem |
| --- | --- |
| Ana menü ve AI profilleri | Oyna, eğitimsiz ve ön eğitimli seçim ile Gameplay geçişi Unity PlayMode'da geçti. Windows menüsünde iki profil ve 0/108 başlangıç güncellemesi görüldü. Oyna düğmesi gerçek Windows Player'da arenayı açtı. |
| Çıkış ve ses kalıcılığı | Windows Player'da Çıkış uygulamayı kapattı. Tekrar açılan uygulamada Genel %42, Müzik %57, Efekt %71 olarak yüklendi. |
| Simülasyon, Resume ve Restart | Simüle ESC ile süre, oyuncu konumu, kaynaklar ve Lokmacı saldırı hazırlığı durdu. Resume, restart, sonuç ekranı ve menüye dönüş geçti. |
| F3 ve ses bileşenleri | Pause ve profil geçişi, restart'ta kapalı başlama, ana menüde panelin kaldırılması ile tek AudioListener ve tek döngülü müzik kaynağı doğrulandı. |
| AI kayıt güvenliği | Geçici profil dizinine yazma test edildi. Üç kişisel AI dosyası ile paketli temel profilin SHA-256 değerleri 4/4 eşleşti. |
| Windows Player ve fiziksel ESC | 13 Aralık 2026'da kullanıcı Windows kabul derlemesinde fiziksel ESC'ye basınca duraklatma menüsünün açıldığını doğruladı. Bu sonuç kullanıcı gözlemidir. Simüle ESC ve simülasyonun durması ayrı PlayMode kontrolleridir. |

Hedefli Unity PlayMode 12/12 başarılı, 0 başarısız ve 0 atlanan. [Test listesi](playmode-results.tsv) gerçek Unity NUnit XML çıktısından çıkarıldı. İşlevsel kaynak kodu değişmedi. Unity'nin derleme sırasında yenilediği yerel URP serileştirme farkları teslimin dışında tutuldu.

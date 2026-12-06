# Şef Revizyon 5E · Kontrollü adım uyumu

[Revizyon 5D ölçümü ve üretim planı](../Revision5D/README.md) · [Onaylı sanat referansı](../../../VisualReferences/Stage8_Final/References/01_Chef_Final_APPROVED.png)

## Kabul kapısı

Düz yürüyüşte her kilo için destek penceresi kaymasının p95 hedefi ≤ 5 cm, tepe hedefi ≤ 10 cm. Dönüş ve duruşta görünür ayak sürüklenmesi, ters diz veya belirgin taban penetrasyonu kabul edilmez. Aynı rotalar 60, 500, 1.000 ve 2.000 kg’da üç kez çalıştırılır. Her ayak üç örnekten kısa destek pencerelerini ve 50 ms üzerindeki örnekleme boşluklarını ayrı raporlar.

Blender’daki mevcut Walk klibinin 33 karesi tabandan ölçüldü. Unity’de içe aktarılmış kemik adlarıyla ayrı taban ölçümü yapıldı. `Foot.L` döngünün ilk yarısında, `Foot.R` ikinci yarısında destek veriyor. Analiz bu fazları ve bağımsız kapsül/zemin sinyallerini kullanıyor. Yükseklik ihlalleri raporlanıyor ve geçerli destek penceresi orta yerinden kesilmiyor.

## Aynı rotada temel ve aday

Unity 6000.3.29f1, D3D11, RTX 5070 Laptop GPU, Ryzen 9 8945HX ve 32 GB RAM. Mevcut Gameplay sahnesi iki varyantta aynı oyuncu, kamera, giriş rotası ve sürelerle açıldı. Şef prefabı test sırasında bağlandı. Dört kiloda üçer tekrar alındı. Rota hızlanma, düz yürüyüş, yavaşlama, düşük hız, sağ ve sol 90° dönüş, frenleme ve Walk–Idle geçişini içeriyor. PNG ve GIF kayıtları ayrı bir çalıştırmada alındı.

| Kilo | Düz p95, temel → aday | Düz tepe, temel → aday |
| ---: | ---: | ---: |
| 60 | 3.617,5 → 0,0 mm | 3.618,9 → 0,0 mm |
| 500 | 1.934,6 → 0,6 mm | 1.935,6 → 0,7 mm |
| 1.000 | 1.743,1 → 0,2 mm | 1.751,2 → 0,3 mm |
| 2.000 | 1.648,2 → 0,5 mm | 1.650,9 → 0,9 mm |

Temelde klipten doğrulanmış destek fazı, adayda oluşturulan yürüyüşün bütün destek fazı ölçüldü. Özet, iki ayağın her ayrı destek penceresinde dünya XZ düzlemindeki en büyük taban uzaklığını birleştiriyor. Bu temelde 201, adayda 346 geçerli pencere var. Sırasıyla 8 ve 13 kısa pencere ayrıldı. Raporlanan hareket fazları içinde 50 ms üzeri boşluk veya zemin sinyali eksik destek satırı görülmedi. Ham kök yaw verileri her varyantın 12 rotasında sağa +90° ve sola −90° dönüşü doğruluyor. 5D ölçümü ayrı koşullarla alındığı için eşleştirilmiş tabloda kendi temel koşusu kullanılıyor.

İlk klip bazlı ankrajda erişim ve penetrasyon sorunu görüldü. Son aday hıza göre adım mesafesi ve kadans, her ayak için dünya ankrajı, diz yönü ve uzuv erişim sınırlı iki kemikli IK kullanıyor. İkinci düzeltme görsel kalçaya sınırlı yatay hareket ve duruş için yere basan ayakların korunmasını ekledi. Düz yürüyüş eşikleri dört kiloda sağlandı. Tam durmuş Idle örneklerinde tabanın yatay yer değiştirmesi, CSV çözünürlüğünde 0 mm.

**Üretim entegrasyonu bekliyor.** 2.000 kg sola dönüşte 90,1 mm tepe yatay kayma ve 94,3 mm’ye varan destek ayağı yüksekliği ölçüldü. Dönüşte bacak erişim sınırına takılan hedef için ayrı görsel pivot adımı ve ardından ağır pozlarda kıyafet taraması gerekiyor. Mevcut Animator klipleri Idle ve Walk. Run/Sprint, Dodge, üç saldırı, hasar, ölüm ve yemek tepkisi ile oyun olaylarına kalıcı bağlantıları henüz tamamlanmadı. Aday yalnız testte etkin. Gameplay sahnesine kalıcı bağlantı yapılmadı.

## Gerçek görsel kanıt

- [Onaylı çizim ve korunan 5A model karşılaştırması](../Revision5/concept-r4-r5.png) · [On kilo ve dört açı](../Revision5/weight-angle-matrix.png) · [60 kg dört açı ve ağır kumaş yakın planları](../Revision5/README.md) · [500/1.000/2.000 kg aynı ölçek](../Revision5/heavy-same-scale.png).
- [60 kg Gameplay hareket kaydı](gameplay-walk-60kg.gif) · [500 kg Gameplay hareket kaydı](gameplay-walk-500kg.gif) · [Gerçek Gameplay kamerası, 60 kg](gameplay-60kg.png) · [2.000 kg sola dönüş](gameplay-2000kg-turn.png). GIF’ler gerçek Gameplay kamerasından 100 ms arayla alınan 49 karenin oyuncu merkezli kırpımıdır.
- [Faz bazında önce/sonra ölçümleri](gait-windows.csv) · [Temel ham veri](matched_baseline-frames.csv.gz) · [Aday ham veri](settle_ik-frames.csv.gz) · [Analiz betiği](analyze_gait.py). Gzip dosyalarını açtıktan sonra betiğe sırasıyla temel CSV, aday CSV ve çıktı klasörü verilir.

## Doğrulama ve performans kapsamı

- .NET Release 82/82, Python gait regresyonu 7/7, Unity EditMode 60/60, izole Şef PlayMode 1/1, temel ve son aday Gameplay PlayMode koşuları ayrı ayrı 1/1. Son adayın ayrı GIF kayıt koşusu da 1/1.
- Blender 5.3.0’da 10, 2.200 ve 5.000 kg dahil 13 örnekte ceket genişliği sonlu ve artan kaldı. 10/2.000/2.200/5.000 kg genişliği sırasıyla 0,553/2,488/2,522/2,738 m. Model 53.288 üçgen ve 16 kemik. Korunan 5A kliplerindeki 820 karelik kumaş taraması yeni IK pozlarını kapsamıyor.
- [Editor kare süresi örnekleri](sampled-frame-times.csv) test döngüsünü ölçüyor. Kamera bütün karelerde render edilmediği için bu örneklerden oyun FPS’i veya GPU maliyeti çıkarılamıyor. Animator, IK CPU ve GC için ayrıştırılmış Player ölçümleri açık. IK bölümü Profiler’da `Chef.FootPlacement` işaretiyle ayrılabilir.
- Windows x64 Player derlendi ve D3D11’de 7,5 saniyelik açılış kontrolünü geçti. Bu derlemede Gameplay’e kalıcı bağlanmamış IK’nun Player performansı ölçülmedi. Fiziksel Escape/Pause doğrulaması açık.

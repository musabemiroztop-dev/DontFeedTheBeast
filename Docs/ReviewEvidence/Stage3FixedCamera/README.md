# Aşama 3 sabit açılı kamera

- [Merkez ve dört duvar](merkez-duvarlar.jpg)
- [Köşeler, dört kilo ve geçiş noktaları](koseler-kilolar.jpg)
- [Güneybatı köşesinde kadraj seçenekleri](kose-secenekleri.jpg)
- [HUD ile canlı Game View karşılaştırması](canli-game-view.jpg)

Kareler Unity 6000.3.29f1 Play Mode'da aynı Gameplay kamerasından 960 × 540 olarak alındı. Önceki karelerin kaynak ağacı `a29c0176` ile eşleşiyor. Karşılaştırmalarda oyuncu konumları ve kilo aynı, yemek konumları ise rastgele. Kareler kamera çıktısını gösterdiği için ekran üstü HUD'u içermez.

Yeni takip merkezde 50° eğim, 45° yatay yön ve 17 m kullanıyor. Kamera sınırda saha içinde kalıyor, gerektiğinde yükselerek hedefin görüntüdeki büyüklüğünü koruyor. Kadraj oyuncuyu takip ederken eğim ve yatay yön sabit. Geniş açı açılışında önceki panoramik geçiş kullanılıyor.

Güneybatıda salt konum sınırlaması şefi ekran dışında bıraktı. Kadraj kaydırması şefi görünür yaptı fakat ilk denemede merkezde yaklaşık 17 m olan kamera derinliği köşede 10 m'ye indi. Dikey telafiyle aynı köşe 15,3 m oldu. Kenardaki kompozisyon, kameranın güvenli konumu nedeniyle merkeze göre daha üstten görünebilir. Tribün ve seyirci renderer'ları etkin kalır.

Unity EditMode 25/25, proje PlayMode 44/44 ve yerel .NET Release 47/47 geçti. Görsel yakalama için ayrı bir PlayMode kontrolü de geçti. Otomatik kontroller dört duvar ve dört köşede dört kilo, açılış, kamera yakın düzlemi, sabit açı, yaklaşma ve sprintle geri dönme sırasında ardışık kamera adımları, dodge ve yemekleri kapsıyor.

Etkileşimli Unity Game View turunda açılış, dört kenar ve köşe, ana kapı, dört kilo ve yürüyüş/sprint tekrar incelendi. Önce/sonra kareleri HUD dahil kaydedildi. Canlı Console 0 hata ve 0 uyarı gösterdi.

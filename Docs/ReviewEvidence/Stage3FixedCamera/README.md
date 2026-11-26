# Aşama 3 sabit yükseklikli kamera

Açılış panoramasından sonra kamera 50° eğim ve 45° yatay yönle şefi takip eder. Merkezde takip mesafesi 17 m'dir. Kamera yatay sınırlarla ve yumuşatılmış perspektif kaydırmasıyla şefi kadrajda tutar. Game View turunda merkez, duvar ve köşelerde kamera yüksekliği yaklaşık 14,12 m ölçüldü.

## Son sürümün Game View kayıtları

- [Merkez ve dört köşede iki kamera seçeneği](sabit-yukseklik-koseler.jpg)
- [Dört duvarda sabit yükseklik](sabit-yukseklik-duvarlar.jpg)
- [Güneybatıya yürüyüş ve sprintle dönüş](sabit-yukseklik-hareket.jpg)

Karşılaştırmalarda sol sütun PR'ın önceki yükselen kamerasını, sağ sütun son sabit yükseklikli kamerayı gösterir. Güneybatıda önceki kamera 21,03 m, son kamera 14,12 m yüksekliğe ulaştı. Kayıtlar HUD'u içerir. Yemek yerleşimi her açılışta yeniden örneklenir.

Game View turunda açılış, dört duvar, dört köşe ve ana kapı kontrol edildi. Güneybatı 60, 80, 320 ve 2.000 kg ile incelendi. Şef kontrol edilen kadrajlarda görünür kaldı. Yürüyüş ve sprintte tribünlerin aniden kaybolması, kamera kırpılması veya titreme gözlenmedi. Canlı Console 0 hata ve 0 uyarı gösterdi.

Unity 6000.3.29f1 EditMode 25/25, PlayMode 44/44 ve yerel .NET Release 47/47 geçti. PlayMode kontrolleri dört kiloda kamera açısını, yüksekliğini, yakın düzlem sınırlarını ve şefin kadrajda kaldığını doğrular.

## Önceki prototipin kayıtları

- [Merkez ve dört duvar](merkez-duvarlar.jpg)
- [Köşeler, dört kilo ve geçiş noktaları](koseler-kilolar.jpg)
- [Güneybatı köşesinde kadraj seçenekleri](kose-secenekleri.jpg)
- [HUD ile Game View karşılaştırması](canli-game-view.jpg)

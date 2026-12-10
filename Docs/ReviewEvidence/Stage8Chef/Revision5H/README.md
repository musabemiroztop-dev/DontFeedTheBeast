# Şef Revizyon 5H

Başlangıç commit'i `8ae8383`. Unity 6000.3.29f1, D3D11 ve gerçek Gameplay sahnesi. Test, `ChefPreview` örneğini oyuncunun `CharacterController` bileşenine bağlar ve rota boyunca Lokmacı ile yemek üretimini kapatır. Her hareket koşusunda 60, 500, 1.000 ve 2.000 kg için üçer tekrar var.

## Destek kaybı

[Teşhis betiği](support_loss.py), 1.000 kg sola dönüşte ilk erişim ihlalinin ve 2.000 kg sprintte ilk fiziksel destek ihlalinin 250 ms öncesiyle sonrasını çıkarır. Kök hızı ve açısal hız ardışık karelerden hesaplanır. Kalça ve hedef ayrı dünya koordinatlarında kaydedilir. Erişim bütçesi, bacağın mevcut uzunluğu ve kökün doğrusal ve açısal hızının kısa süre sabit kaldığı varsayımıyla hesaplanır. İniş zamanı sütunu, pivot sayacından veya normal hareketin faz sonundan tahmin edilir. Gözlenen temas, bake edilmiş tabanın geçerli zemin rayına 30 mm veya daha yakın bulunduğu örnektir.

[5G ham veri](../Revision5G/cloth-arm-matched-frames.csv.gz) 1.000 kg sola dönüşte üç tekrarda da sağ ayakta erişim düzeltmesi gösteriyor. Taban yükseklik sınırında kalıyor, ancak IK hedefinin yatayda kaymasına izin veren mevcut 5F telafisi devreye giriyor. 2.000 kg sprintte sağ ayağın erişim sınırı, taban 30 mm'yi aşmadan önce doluyor. Ayağın destek etiketi etkin kaldığından bu bir destek ihlali. Teşhis CSV'sindeki `sprint_without_claimed_stance` sütunu, iki ayağın destek iddiası taşımadığı ve fiziksel temas bulunmadığı Sprint karelerini ayrı işaretler.

Önceki sağ dönüşün de kaydedildiği [±250 ms teşhiste](support-loss-cloth.csv), 1.000 kg ilk tekrarında sağ ayağın erişim payı **33934** numaralı karede −0,67 mm oldu. Kök yaklaşık 3,03 m/sn gidiyordu ve o karede açısal hız sıfırdı. Geçerli sağ taban yüksekliği −0,39 mm iken sol taban 121,03 mm havadaydı. Sol ayağın fiziksel teması 23,70 ms oyun süresi sonra görüldü. Bu, erişim sorununun sola dönüş komutundan önce, önceki basışta başladığını gösteriyor. Üç tekrar da bu sırayı gösterdi. Teşhis koşusunda 1.000 ve 2.000 kg bacakları 5G ile aynı IK yolunu çalıştırdı. Kıyafet adayının diz telafisi bu ağırlıklarda sıfırdı.

2.000 kg ilk sprint tekrarında sağ ayağın hedefi yaklaşık 73,6 ms gerçek süre önce erişim dışına çıktı. **51106** numaralı karede kök hızı 3,62 m/sn, sağ ayağın erişim açığı 35,55 mm ve taban yüksekliği 30,50 mm idi. Sol taban 87,38 mm havadaydı. Sol iniş tahmini olaydan 21,09 ms oyun süresi sonra, gözlenen temas 42,41 ms sonra. Animator zaten Sprint'teydi ve geçişte değildi. Diğer iki tekrarda erişim sınırı fiziksel eşikten yaklaşık 79 ms önce aşıldı.

[İlk canlı kayıt](support-loss-before.csv) · [Hareket adayının teşhisi](support-loss-candidate.csv) · [Tam per-kare teşhis](diagnostics-cloth.csv.gz) · [Adayın tam teşhisi](diagnostics-candidate.csv.gz)

## Hareket adayı

Mevcut iki kemikli çözücüyle, pivot süresi destek bacağının öngörülen erişim bütçesine göre kısaltıldı. İniş onayı zamanlayıcının bitmesine ek olarak çözülmüş ayak bileğinin hedefe uzaklığına bağlandı. Bake edilmiş taban ölçümü bağımsız kaldı. Adayın dönüş testi 12 rotada geçti. 1.000 kg sola dönüş fazının tamamındaki tepe kayması 599,98 mm'den 454,14 mm'ye indi. 2.000 kg sprintte destek ayağı yüksekliği 85,83 mm'den 132,56 mm'ye ve yatay kayma 60,53 mm'den 117,14 mm'ye çıktı. Adayın destek yönetimi taslak dala alınmadı. [Faz karşılaştırması](movement-candidate.csv) · [Önceki kabul pencereleri](movement-candidate.windows.csv) · [Aday test raporu](movement-candidate.xml)

90° ve 180° komutlarında ayakların daha erken adım atabilmesi için girişten sonraki anlık yön hızının ötesinde bir öngörü gerekiyor. Ölçümler bu kısa kök hareketinde mevcut adayların yetersiz kaldığını gösteriyor. Mevcut oyun hızında tüm çözüm seçeneklerinin fiziksel olarak imkânsız olduğu doğrulanmadı.

Ham Gameplay kareleri [başlangıç](movement-baseline-frames.csv.gz), [öngörülü pivot](movement-candidate-frames.csv.gz) ve [kıyafet denemesi](movement-cloth-frames.csv.gz) olarak arşivlendi. Tüm komut fazları `movement_report.py` ile tekrar karşılaştırılabilir.

## Kıyafet ölçümü

[BVH ayrıntı betiği](cloth_depth.py), açık kumaş yüzeylerinin kesiştiği üçgen çiftlerini, Blender nötr pozundaki bölgelerini ve karşı yüzeye en uzak kesişen üçgen köşesini kaydeder. Açık yüzeylerde işaretli gerçek iç hacim tanımlı olmadığı için uzaklık, penetrasyonu karşılaştırmak için kullanılan yerel bir göstergedir. Poz başına faz, kilo, kare ve oyun zamanı kaydedildi.

Hafif formdaki diz yönü telafisi ile içe dönen kola daha fazla açıklık veren aday birlikte denendi. 60 kg önlük–pantolon eşleşmesinde kesişimli pozlar 26/104'ten 29/104'e, en büyük yerel iç uzaklık 43,56 mm'den 45,18 mm'ye çıktı. Önlüğün kalça altındaki iki yanı etkileniyor. Kol–karın kesişimi 1.000 kg'da 98/104 olarak kaldı, 2.000 kg'da 99/104'ten 98/103'e indi. 500 kg'da 99/104'ten 100/104'e çıktı. 60 kg 35/104 kaldı. Adayın yeni telafileri korunmadı. 5G kol pozu düzeltmesi, sekiz eylem klibi, rig ve model kaynağı aynı kaldı. [Başlangıç BVH](cloth-depth-baseline.csv) · [Aday BVH](cloth-depth-cloth.csv) · [Aday hareket sonuçları](movement-cloth.csv)

## Köşe kamera testi

Test coroutine'i `yield return null` sonrasında, önceki karenin `LateUpdate` konumunu okuyor. Eski sınır hesabı yeni karenin `deltaTime` değerini kullanıyordu. Test, kamera konum farkını o hareketin gerçekleştiği karenin süresiyle karşılaştıracak şekilde güncellendi. 14 m/sn hareket sınırı ve 20 mm tolerans aynı kaldı.

Köşe kamera testi üç bağımsız hedefli süreçte ve tam PlayMode koşusunda geçti. Gameplay kamera kodu ve sahne dosyası değişmedi.

## Regresyon

| Kontrol | Geçen | Kalan | Atlanan |
| --- | ---: | ---: | ---: |
| .NET Release | 82 | 0 | 0 |
| Python 5C ve 5H | 10 | 0 | 0 |
| Unity EditMode | 60 | 0 | 0 |
| Unity PlayMode | 81 | 0 | 2 |
| Unity hedefli köşe kamera testi | 3 | 0 | 0 |

.NET koşusunda NuGet denetim uç noktasına erişilemediği için `NU1900` uyarısı görüldü. PlayMode'da varsayılan AI kayıt yolunu kullanan ayrı denetim ve `DFTB_STAGE6_LEARNING_EVIDENCE` gerektiren öğrenme deneyi koşullu atlandı.

Gerçek Gameplay kamerasının ayrı görüntü koşusu dört kiloda birer rota ile geçti. Kayıt sırasında 100 ms oyun süresi hedefiyle alınan kareler, hareket ölçümünün üç tekrarlı serisinden ayrı. Kişisel AI dizinindeki üç SHA-256 değeri regresyon öncesi ve sonrası eşleşti. [Unity sonuçları](unity-test-results.csv) · [Dört kilo Gameplay görüntüsü](gameplay.jpg) · [60 kg GIF](gameplay-60kg.gif) · [2.000 kg GIF](gameplay-2000kg.gif)

## Üretim doğrulaması

Kalıcı Gameplay bağlantısı, yeni Windows x64 Player, gerçek donanımda FPS ve kare süresi, Animator/IK CPU ve GC Alloc/frame ölçümü hareket ve kıyafet kabulünü bekliyor. Fiziksel Escape/Pause kabulü, üretim adayı hazır olduğunda fiziksel klavyeyle yapılacak.

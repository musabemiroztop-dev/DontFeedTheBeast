# Şef Revizyon 5L

Başlangıç commit'i `ffc6c9c`. Ölçümler Unity 6000.3.29f1 ve D3D11 ile gerçek Gameplay sahnesinde, testin oyuncu kapsülüne taktığı ChefPreview ile alındı. Hareket ve kıyafet adayları ayrı ayrı 60, 500, 1.000 ve 2.000 kg'da üçer kez çalıştırıldı. Eşleştirilmiş rotada hızlanma, yavaşlama, sağa ve sola 90° dönüş, 180° yön değiştirme, sprint ve duruş var. Örnekler aynı girdi dizisini izliyor. Kare süreleri ve kıyafet örnekleme anları koşular arasında değişebiliyor.

## 5K bulgularıyla bağlantı

| 5K adayı | İyileşmenin görüldüğü koşul | 5L'de sınanan değişiklik |
| --- | --- | --- |
| Sprint klibi | 60 kg'da minimum diz açısı 51,4° → 80,1°. Tepe destek yüksekliği 60 ve 1.000 kg'da 30 mm'yi aştı. | Aynı deney klibinde ayak desteği süresi, her bacağın ölçülen yatay erişimi ve kök hızıyla belirlendi. |
| Frenleme | 500 kg yatay kayması 52,3 → 38,0 mm. Aynı kiloda iki taban 26,8 ms yükseldi. | Geçiş sırasında son basış tutuldu. Çözülen iki ayak bileği zemin bandına girene kadar frenleme yerleşimi devam etti. Kabul ölçütü için taban geometrisi ayrıca bake edildi. |
| Özel dönüş klibi | 500 kg sola dönüş 169,9 → 12,9 mm. 60 kg aynı dönüş 261,8 → 636,5 mm. | Klip yeniden kullanılmadı. Dönüş adımının iniş süresi ve hedefi, kök hareketi ile destek bacağının kalan erişimine göre hesaplandı. |
| Önlük geometrisi | 60 kg'da sabit ve poza bağlı sürüş 11/104 → 4–5/104 kesişimli poz. 180° dönüşte kesişim derinleşti. | Karşı biçim, düz yürüyüşte kararlı yön ve ileri hız ölçüldüğünde kademeli olarak açıldı. Pivot sırasında ve sprintte ağırlığı düşürüldü. |
| Omuz ve dirsek | 1.000 kg 98/104 → 75/104, 2.000 kg 99/104 → 27/103. 500 kg 100/104 kaldı. | Ek omuz ve dirsek düzeltmesi 500–1.000 kg arasında kademeli açıldı. Çıkışta Animator geçişiyle sönümlendi. |

## Hareket

| Kilo | Sprint tepe yatay kayma | Sprint tepe destek yüksekliği | Sprint ve çıkış diz açısı | Frenlemede en uzun çift taban yükselişi | Tekli 90°/180° dönüşlerde tepe kayma |
| --- | ---: | ---: | ---: | ---: | ---: |
| 60 kg | 0,88 mm | 22,51 mm | 79,0–167,4° | 34,13 ms | 497,16 mm |
| 500 kg | 116,36 mm | 20,92 mm | 84,0–167,4° | 0 ms | 540,29 mm |
| 1.000 kg | 1,83 mm | 5,06 mm | 98,5–139,3° | 0 ms | 462,59 mm |
| 2.000 kg | 3,23 mm | 8,72 mm | 95,1–144,8° | 0 ms | 624,86 mm |

Hareket adayı dört kiloda da sprintin 30 mm yükseklik ve 75–170° diz aralığını karşıladı. 500 kg sprinti 100 mm yatay sınırını aştı. 60 kg frenlemede iki tabanın 30 mm üstünde kaldığı en uzun ölçülen pencere, korunan sürümde aynı rotanın 8,59 ms sonucuna karşı 34,13 ms oldu. Dönüşlerde doğrulanmış karşı destek sayacı geçti ve tepe destek yüksekliği 30 mm altında kaldı. Her kiloda en az bir dönüş 100 mm yatay sınırını aştı. Ardışık hızlı dönüşler de dahil edildiğinde en büyük yatay kayma 1.000 kg'da 810,09 mm oldu. Test Runner'ın rota testi geçti. Yatay kabul ve frenleme durumu CSV üzerinden ayrıca değerlendirildi. [Tüm fazların hareket verisi](movement-motion.csv) · [Kararlı yürüyüş ve geçiş pencereleri](movement-motion.windows.csv) · [Fiziksel iniş verisi](landing-motion.csv) · [Diz ölçümleri](motion-bvh.csv)

Tam sprint ve dönüş raporunda yatay kayma, zemin ışını ile eşleşen işaretli basış boyunca dünya koordinatlarının ilerlemesidir. Düşey kabul, bake edilmiş tabanın zemin mesafesinden ayrı hesaplanır. Çift taban yükseliş süresi ardışık örneklerin ilk ve son zaman damgası arasındaki süredir. Sprint dışındaki pencere bu değerlendirmede uçuş fazı olarak sayılmadı.

500 kg sprintte medyan kayma 7,56 → 1,96 mm düşerken P95 42,92 → 83,85 mm, tepe 45,57 → 116,36 mm oldu. Kısa basışların tipik sonucu iyileşti. Daha uzun kayan basışlar kabulü belirledi. Adayın kararlı yürüyüş tepe değeri dört kiloda en fazla 0,46 mm olarak kaldı. Kararlı yürüyüşteki bu sonuç sprint girişindeki veya dönüşteki kaymayı dışarıda bırakan ayrı ölçümdür.

- 500 kg sprint, üçüncü tekrar, kare 149944–150022. Kök 42,7 ms'de 177,7 mm ilerledi. Sağ bilek ve taban 116,4 mm yer değiştirdi. Altı ölçümün dördünde IK erişim sınırı işaretlendi. Ayağın ölçülen boşluğu bu pencerenin ortasında 15,51 mm'ye yükseldi.
- 2.000 kg ters dönüş, ilk tekrar, kare 63974–64114. Kök yaklaşık 78,7° döndü. Sol bilek 292,6 mm, ölçülen taban noktası 624,9 mm yer değiştirdi. Bu örnekler erişim sınırı işaretlenmeden ve aynı destek etiketiyle gerçekleşti. Dönüşte çözümün tabana verdiği yatay hedef ve dönmekte olan taban geometrisi ayrıca açık kalıyor. [Ham hareket kareleri](motion-frames.csv.gz)

## Kıyafet

60 kg önlük–pantolon kesişimi 5L referans görüntü koşusunda 15/99, kıyafet adayında 8/99 poz. Düz yürüyüşte örneklenen en büyük yerel derinlik 24,42 → 11,34 mm oldu. Ters dönüşte 5K'nın 25,35 mm ölçümü ile 5L adayının 15,02 mm ölçümü farklı karelere ait. 5L'nin eş fazlı referansında 10,21 mm görüldü. Aday sprintte 40,28 mm'ye ulaştı. Bu kayıtlar ters dönüş kesişiminin giderildiğini doğrulamıyor. [Korunan sürümün derinlik kaydı](reference-apron-depth.csv) · [Adayın derinlik kaydı](cloth-apron-depth.csv)

| Kilo | Kol–karın kesişimli poz, 5L referans → aday | Kesişen üçgen çiftleri |
| --- | ---: | ---: |
| 60 kg | 31/99 → 32/99 | 985 → 961 |
| 500 kg | 100/104 → 98/103 | 6.066 → 5.949 |
| 1.000 kg | 98/104 → 79/104 | 4.453 → 2.227 |
| 2.000 kg | 98/103 → 27/104 | 5.241 → 1.577 |

500 kg ve altı yeni kol sürüşünün dışında. Bu iki kilodaki küçük farklar, ayrı koşuların örnekleme zamanlarındaki değişimi de gösteriyor. 1.000 ve 2.000 kg aday karelerinde açık omuz ve dirsek pozu yakın planda görülebiliyor. Kesişim devam ettiği için kıyafet adayı inceleme kanıtı olarak arşivlendi. [Korunan sürümün BVH taraması](reference-bvh.csv) · [Adayın BVH taraması](cloth-bvh.csv)

## Musab için görsel inceleme

1. Referans konsepti Unity'deki 60 ve 2.000 kg formuyla karşılaştır. [Konsept ve model](concept-and-model.jpg)
2. Dört kiloda düz yürüyüş, sprint, dönüş ve duruşa gerçek Gameplay kamerasından bak. GIF'lerde seçili rota fazları 0,1 saniye aralıkla örneklendi. [Normal kamera](gameplay.jpg) · [60 kg GIF](gameplay-60kg.gif) · [2.000 kg GIF](gameplay-2000kg.gif)
3. Idle, Walk ve sekiz eylem animasyonunu seçili karelerden karşılaştır. [Animasyon kareleri](actions.jpg) · [Animasyon GIF'leri](../Revision5F/animations)
4. 60 kg önlüğü ile 1.000 ve 2.000 kg kol–karın bölgelerini incele. BVH paneli belirtilen her fazın en derin örneklerinden çıkarılan gerçek kesişen üçgenleri gösteriyor. Kol paneli derinlik yerine üçgen çiftlerinin tepe sayısını kullanıyor. [Normal kamerada kıyafet karşılaştırması](gameplay-cloth.jpg) · [Unity kamerası yakın planları](cloth-closeups.jpg) · [Kesişen üçgenler](bvh-closeups.png)

| Önem | İnceleme bulgusu |
| --- | --- |
| Oynanışı etkileyen kritik sorun | Test edilen rotalarda hareketi veya rotanın tamamlanmasını engelleyen bir hata gözlenmedi. Şef'in kalıcı Gameplay montajı için teknik kabul bekliyor. |
| Normal Gameplay kamerasında önem taşıyan görsel sorun | Özellikle hızlı yön değişimi ve frenlemede ayak basışının kök hareketinden ayrılması. Yüksek açılı kamera etkiyi hafifletiyor. Hareket eşikleri açık. |
| En iyi yakın planda veya teknik taramada görülen kusur | Önlük altı ve pantolon kesişimleri ile ağır formlarda kol–karın kesişimleri. Yakın plan örnekleri ve BVH paneli normal oyun kamerasını tamamlar. |

Musab'ın karar noktası mevcut görsel kusurlarla ilerleme onayıdır. Böyle bir karar verilecekse hangi kusur ve ağırlıkların kabul edildiği, 100 mm yatay ve 30 mm düşey eşikleri hakkında ayrı karar olup olmadığı yazılı olarak belirtilmelidir.

## Teslim durumu

100 mm yatay ve 30 mm düşey eşikleri korundu. 5L hareket ve kıyafet adayları yerel deney arşivinde. Üretim dosyaları başlangıçtaki Git blob'larına döndü. Önceki Idle, Walk ve eylem klipleri ile `ApronStrideClearance` korundu. Teknik kabul ve Musab'ın incelemesi açık. Kalıcı Gameplay entegrasyonu, Windows x64 Player, FPS, frame time, Animator/IK CPU, GC Alloc/frame ve fiziksel Escape/Pause kontrolleri onay sonrası aşamada bekliyor.

Korunan sürümün yeniden ölçümünde dört kilo arasındaki en büyük kararlı düz yürüyüş P95 değeri 0,69 mm, tepe 1,64 mm. Tam duruş pencerelerinin tepe kayması en fazla 0,01 mm. [Korunan hareket verisi](movement-retained.windows.csv)

## Testler

- .NET Release 82/82, Python 15/15 ve Unity EditMode 60/60 geçti. .NET koşusunda NuGet güvenlik danışma kaynağına erişim için NU1900 uyarısı kaydedildi. [TRX](dotnet-release.trx) · [EditMode XML](edit-unity.xml)
- Tam Unity PlayMode 82 geçti, 0 başarısız, 2 koşullu atlama. Bir test ayrı denetim projesinin varsayılan AI kayıt yoluna yazıyor. Diğer test `DFTB_STAGE6_LEARNING_EVIDENCE` ile açıkça etkinleştirilen eğitim deneyi. Gameplay rota ve köşe kamera testleri geçti. [PlayMode XML](play-unity.xml)
- Hareket ve kıyafet adayları birer rota testini 12 rotayla tamamladı. Kamera referansı dört kilo için birer rota içeriyor. Asenkron kamera kaydı 166 normal ve 12 yakın plan PNG verdi. [Koşu tablosu](test-results.csv)
- Hedefli Şef grubu 4/4 geçti. Idle, Walk ve sekiz eylemin 520 Unity pozu tarandı. Önlük–ceket, önlük–pantolon ve önlük–diz için 0 kesişim, kol–karın için 416 kesişimli poz ölçüldü. Bu test klipleri ve mevcut olay bağlantılarını sınadı. Kalıcı oyuncu entegrasyonu sonrasındaki doğrulama bekliyor. [Hedefli XML](actions-unity.xml) · [520 pozun BVH kaydı](action-clips-bvh.csv)
- Kişisel üç AI dosyasının ve paketlenmiş `pretrained_base.json` dosyasının SHA-256 değerleri koşular öncesi ve sonrası eşleşti.
- Klip görüntüsü alan Editor koşusu `SENTIS_ANALYTICS_ENABLED` sembolünü yerel ayarlara ekledi. Yalnız bu oturumda eklenen sembol geri alındı. Materyal, URP ve ProjectSettings değişikliklerinin Git farkı başlangıç örneğiyle SHA-256 düzeyinde eşleşti.

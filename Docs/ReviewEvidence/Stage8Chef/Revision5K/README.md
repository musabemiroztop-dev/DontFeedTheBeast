# Şef Revizyon 5K

Başlangıç `b1225c5`. Unity 6000.3.29f1 ve D3D11. ChefPreview testte gerçek Gameplay oyuncu kapsülüne takıldı. Lokmacı ve yemek üretimi rota karşılaştırması sırasında durduruldu. Sprint, frenleme, pivot, önlük geometrisi, diz tabanlı önlük sürüşü ve ağır kol salınımı ayrı adaylar olarak çalıştırıldı.

## Hareket

5J'nin en fazla 79 ms'lik kısa sprint desteği kullanıldı. Yeni sprint klibinde eski Spine, Head ve kol eğrileri birebir kopyalandı. Alt gövdeye ayrı basış ve salınım anahtarları verildi. Klip pelvis yüksekliğini 0–0,58 sn aralığında değiştiriyor. İlk ve ikinci basış karşı bacakla aynalanıyor. Yeni sprint denemesi ek düşey IK baskısı uygulamadı. Mevcut iki kemikli çözücü ve fiziksel temas ölçümü kullanıldı.

Taban kalibrasyonu sonrasında Sprint klibinin yerel pelvis hareket aralığı 52,0 → 108,9 mm, frenleme kliplerinin aralığı 84,2 mm oldu. Bunlar klip anahtarlarına ait yerel değerler. Gerçek zemin mesafesi ve adım uzunluğu, bake edilmiş taban ve dünya kökü üzerinden ayrı kaydedildi. [Yazılmış klip eğrilerinin aralıkları](authored-pelvis.csv)

Frenleme denemesi Sprint girdisi bırakıldığında mevcut sprint fazına göre sağ veya sol geçiş klibini seçti. İlk basış, geriye ağırlık alan gövde ve 240 ms sonunda yürüyüşe veya duruşa dönüş ayrı anahtarlandı. Dönüş denemesi, ölçülen kök yön değişiminde sağ/sol ve 90°/180° kliplerini seçti. Alt gövde, gövde karşı dönüşü ve ayak hazırlığı kliplerde tanımlı. Oyun dönüşü, hız ve CharacterController davranışı aynı.

**Diz kıstası.** Sprint ve frenleme için her kiloda **75–170° iç açı** başlangıçtaki görsel denetim aralığı olarak kullanıldı. 5I'nin korunan sprint pozları yaklaşık 86–167° idi. Alt sınır bu hareket payından daha düşük ve 5J'de görülen 51° derin bükülmeyi dışarıda tutuyor. Üst sınır, ölçülen 167° uzamaya birkaç derece pay bırakıyor. Aralık sanatsal/teknik değerlendirme için. Basış, iniş, doğal ayak salınımı, gövde uyumu ve fiziksel temas kayıtları ayrıca değerlendirildi. Yer teması eşikleri 100 mm yatay ve 30 mm düşey olarak korundu.

| Yeni Sprint klibi ve kısa destek | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
| --- | ---: | ---: | ---: | ---: |
| Sprint tepe kayması (mm) | 23,06 | 3,13 | 14,15 | 2,52 |
| Sprint pozitif destek yüksekliği (mm) | 59,02 | 27,39 | 48,89 | 12,15 |
| Sprint ve çıkış diz açısı aralığı | 80,1–167,4° | 74,2–167,4° | 81,7–167,4° | 98,2–167,4° |
| İnişte kök–taban mesafesi (m, üç rota medyanlarının aralığı) | 0,31–0,33 | 0,42–0,43 | 0,49–0,49 | 0,54–0,54 |
| Aynı ayağın ardışık basış mesafesi (m, üç rota medyanlarının aralığı) | 1,37–1,49 | 1,10–1,17 | 1,13–1,15 | 0,87–0,88 |

Yeni alt gövde 60 kg'da önceki 51,4° minimum açıya göre daha açık bir diz pozu verdi. 60 ve 1.000 kg tabanı 30 mm'yi aştı ve 500 kg diz açısı kabul aralığının altında kaldı. Özel klip 12 rotada gözlendi. Unity'nin mevcut genel rota testi geçti, ancak bu test özel sprint kabul eşiklerinin tümünü uygulamıyor. Rota CSV'sindeki fiziksel ölçümlerle aday başarısız olarak değerlendirildi. [Hareket karşılaştırması](movement-sprint.csv) · [Diz ve kıyafet taraması](sprint-bvh.csv) · [İniş ve uçuş kaydı](landing-sprint.csv)

Bağımsız frenleme klibi 500 kg'da yatay frenleme kaymasını 52,3 → 38,0 mm indirdi. Aynı kiloda taban yüksekliği 70,8 → 72,2 mm oldu ve doğrulanmış desteğin olmadığı çift ayak yükselişi 26,8 ms'ye ulaştı. 60 kg frenleme 63,8 mm'ye ulaştı. Klip tasarımı tek başına fiziksel destek zamanını düzeltmedi. Sıradaki frenleme çözümü animasyonun bitişini önceden belirlenmiş klip süresine ek olarak gerçek taban inişiyle eşlemeli. [Frenleme karşılaştırması](movement-brake.csv) · [Temas ve inişler](landing-brake.csv)

Özel dönüş ve ters yön klipleri 500 kg sola dönüşü 169,9 → 12,9 mm'ye düşürdü. 60 kg aynı fazda 261,8 → 636,5 mm'ye çıktı ve sağa dönüşte 768,7 mm ölçüldü. 1.000 ve 2.000 kg sola dönüş tepe kayması 384,7 ve 458,4 mm. Pivot örneklerinde karşı destek kaybı gözlenmedi ve pozitif destek yüksekliği 30 mm'yi aşmadı. Yatay sınır aşıldığı için klipler üretim kontrolcüsüne bağlanmadı. [Dönüş karşılaştırması](movement-pivot.csv) · [Ayak inişleri](landing-pivot.csv)

Kliplerin birbirinden bağımsız Editor önizlemeleri dört kiloda işlenmiş pozları gösteriyor. Hareket kabulü, önizleme GIF'lerinden bağımsız olarak Gameplay CSV'leriyle değerlendirildi. [Sprint](Sprint5K.gif) · [Sol fren](Brake5KLeft.gif) · [Sağ fren](Brake5KRight.gif) · [Sol 90°](Turn5KLeft.gif) · [Sağ 90°](Turn5KRight.gif) · [Sol 180°](Reverse5KLeft.gif) · [Sağ 180°](Reverse5KRight.gif)

## Kıyafet

175 etek vertex'inin tamamı Hips grubuna bağlı. Yalnız bir vertex ayrıca yaklaşık %3 Spine ağırlığı taşıyor. Doğrudan diz, kaval veya uyluk ağırlığı bulunmadığından mevcut kesişim diz ağırlığının etek yüzeyini çekmesiyle açıklanmıyor. Yandaki açıklığa ek olarak alt eteğin orta ve yan bölgelerinde `ApronKneeGuard` karşı biçimi oluşturuldu. Önce 5J ile aynı poz/weight penceresinde sabit oran, ardından çözümlenmiş dizin öne gelişine bağlı sürüş ayrı ölçüldü. Yeni forma bel üstündeki vertex'ler dahil edilmedi. [Blender bölgeleri ve skin weight incelemesi](apron-skin-weights.csv)

Sabit ağırlıklı Shape Key, Unity'ye içe aktarıldıktan sonra 60 kg kesişim sayısını 11/104 → 5/104 poza indirdi. Dört kalan poz yürüyüşte, biri 180° geri dönüşte. Geri dönüşte iki alt yan bölge birlikte kesişti. Yerel iç yüzey derinliği 5J'deki 25,35 mm'den 29,73 mm'ye çıktı. Poz sayısındaki düşüş tek başına kabul için yeterli görülmedi. [Gerçek Unity pozlarının BVH sonucu](apron_fixed-bvh.csv) · [Kalan bölgeler ve derinlik](apron-fixed-depth.csv)

Diz öne gelme miktarıyla sürülen aynı Shape Key, 4/104 poza indi, ancak geri dönüşte derinlik 33,96 mm oldu. Sabit adayın en derin karesinde Animator Idle geçişindeyken kök 5,72 m/sn gidiyordu. Bu nedenle ayrı üçüncü koşuda Shape Key'in ağırlığı, Animator Idle'a uğrasa da kapsülün ölçülen yatay hareketi sürdüğü müddetçe korundu. [Diz sürüşü BVH](apron_knee-bvh.csv) · [Diz sürüşü derinliği](apron-knee-depth.csv)

Hıza bağlı sürüşte 60 kg kesişim sayısı 5/104, geri dönüşte en büyük önlük iç yüzey derinliği 38,21 mm oldu. Üç sürüşte de 60 kg bel bağı ölçümü 52,99 mm civarında kaldı ve örneklerde önlük–ceket kesişimi görülmedi. Geri dönüşteki derinleşme nedeniyle karşı biçim arşivlendi ve 5J Blender/FBX dosyaları doğrulanmış kopyalarından geri alındı. [Hıza bağlı sürüş BVH](apron_travel-bvh.csv) · [İncelenen bölgeler ve derinlik](apron-travel-depth.csv)

Ağır kol denemesi 5G'nin mevcut omuz düzeltmesi üzerine, elin gövdeye göre ön konumu ve formun kilosuna göre hesaplanan açıklığı paylaştırdı. Omuz ve dirsek farklı oranlarda döndürüldü. Kesişim sayımında örneklenen ilk rotada bir karelik fark bulunan 2.000 kg grubu kendi paydasıyla gösteriliyor. 500 kg'da kesişen üçgen çifti sayısı düştü fakat aynı sayıda poz çakıştı. 60 kg'daki önlük–diz kesişimi de 11 → 12 oldu. Bu sonuçlarla kol adayı arşivlendi. [5J pozlarının aynı BVH tarayıcısıyla yeniden ölçümü](baseline-bvh.csv) · [Kol adayı](arms-bvh.csv)

| Kilo | Kol–karın kesişimli poz | Kesişen üçgen çiftleri |
| --- | ---: | ---: |
| 500 kg | 100/104 → 100/104 | 6.051 → 4.242 |
| 1.000 kg | 98/104 → 75/104 | 4.470 → 2.198 |
| 2.000 kg | 99/104 → 27/103 | 5.300 → 1.773 |

## Ölçümü yeniden çalıştırma

`python landing_report.py landing-check.csv ../Revision5J/apron-frames.csv.gz sprint-frames.csv.gz`

Rotalar dört ağırlıkta üçer kez çalıştırıldı. Ham kareler her iki ayağın dünya koordinatlarını, kök hareketini, oyun ve Unity zamanını, Animator durumunu, taban boşluğunu, zemin ve kapsül temasını içerir. İniş, taban ±30 mm içindeyken ve aynı örnekte zeminle kapsül teması varken tespit edilir. Sprint uçuş adayı için iki taban da 30 mm'nin üzerinde olmalı, sprint fazı devam etmeli ve iki ayağın da destek etiketi kapalı olmalıdır. Frenlemedeki çift ayak yükselme süresi ilk ve son ölçüm arasında geçen zamandır. Kesintisiz gerçek sürenin örnekleme çözünürlüğü ile sınırlı tahminidir. Kıyafet taraması ilk rotadaki örneklenmiş, bake edilmiş Unity pozlarında çalışır. Çift sayısı kesişim derinliğinden ayrıdır ve BVH taramasında örneklemeye bağlıdır.

`movement-*.csv` tüm kumanda fazını ölçer. Zemin ışını bulunan işaretli destek, taban bandı dışına çıksa da yatay ölçümde tutulur ve yükseklik ayrı raporlanır. `movement-*.windows.csv` geçişleri, ilk 250 ms dönüşü ve kararlı yürüyüşü ayıran önceki analizle karşılaştırmayı sağlar. Sağ dönüşte 60 kg için dar analizde dahi 77 destek örneğinin 40'ı erişim sınırına girdi ve tepe kayma 223,0 mm oldu. Üretilen adım pozu karşı taban temasını korusa da kök dönüşü sırasında gereken yatay erişimi sağlamadı. [Sağ dönüş fazları ve erişim ölçümü](movement-pivot.windows.csv)

## Kabul sınırı

Kalıcı Gameplay bağlantısı, gerçek Windows x64 Player, FPS ve frame-time, Animator/IK CPU, GC Alloc/frame ve fiziksel Escape/Pause doğrulaması yalnız hareket ve kıyafet kabulü sağlandıktan sonra yapılır.

5K hareket ve kıyafet adayları kabul eşiklerinin tamamını karşılamadı. Yeni klipler, deney kontrolcüsü, destek sürücüsü ve kıyafet geometrisi commit kapsamından çıkarıldı. 5J varlıklarının Git blob kimlikleriyle eşleştiği doğrulandı. Aşama 8 teknik kabulü açık ve Şef önizlemesi test dışında Gameplay'e kalıcı olarak bağlanmadı. Windows x64 Player bu revizyon için üretilmedi. FPS, frame-time, Animator ve IK CPU maliyeti, GC Alloc/frame ve fiziksel Escape/Pause ölçülmedi.

Korunan sürümün dört kiloda üçer rotasında kararlı düz yürüyüş P95 en fazla 0,58 mm, tepe 0,92 mm. Tam duruş pencerelerinde örneklenen yatay kayma 0,00 mm. [Korunan sürümün 5J ile karşılaştırması](movement-retained.windows.csv)

## Test kanıtları

- .NET Release 82 geçti, 0 başarısız. İlk kısıtlı süreçte testhost bağlanamadı. Masaüstü izinleriyle alınan geçerli sonuçta NuGet güvenlik danışma kaynağı için NU1900 uyarısı vardı. [TRX](dotnet-release.trx)
- Python 15 geçti, 0 başarısız. 5K testi, sprint sonrası Animator hâlâ Sprint olarak görünürken çift taban yükselişinin frenleme fazına ait olduğunu doğrular.
- Yedi adayın her biri bir Unity PlayMode rota testini tamamladı. Her koşuda dört kilo × üç tekrar var. Bu işlevsel test başarısı adayın fiziksel eşikleri sağladığı anlamına gelmez. [NUnit koşu özeti](unity-test-results.csv)
- Korunan 5J sürümünde Unity EditMode 60 geçti, 0 başarısız. Unity PlayMode 82 geçti, 0 başarısız, 2 koşullu atlama. İki atlama varsayılan AI kayıt yoluna yazan denetim testi ile `DFTB_STAGE6_LEARNING_EVIDENCE` gerektiren ayrı eğitim deneyiydi. Gerçek Gameplay rota testi ve köşe kamera testi geçti. İlk kısıtlı EditMode girişimi Unity'nin yerel HTTP dinleyicisinde çöktü. XML sonuçları masaüstü izinleriyle çalıştırılan testlere ait. [EditMode XML](edit-unity.xml) · [PlayMode XML](play-unity.xml)
- Hedefli Chef PlayMode grubu 4/4 geçti. Korunan 10 animasyon için Unity'nin içe aktardığı 520 poz yeniden tarandı. Önlük–ceket, önlük–pantolon ve önlük–diz ayrımlarının her birinde 0 kesişim kaydedildi. Kol–karın kesişimi 416 pozda devam ediyor. Bu örnekleme klip pozlarını kapsıyor. Ayrı Gameplay BVH taraması oynanış rotasındaki pozları ölçüyor. [520 pozun BVH kayıtları](action-clips-bvh.csv) · [Animasyon test XML'i](actions-unity.xml)
- Dört kiloda birer gerçek kamera rotası kaydedildi. Görüntü koşusu 1/1 geçti ve asenkron yakalama 166 PNG üretti. GIF'ler seçili fazlardan alınan görüntüleri içeriyor. [Gameplay karşılaştırması](gameplay.jpg) · [60 kg](gameplay-60kg.gif) · [2.000 kg](gameplay-2000kg.gif) · [Görüntülü koşu XML'i](gallery-unity.xml)
- Üç kişisel AI profil dosyasının koşular öncesi ve sonrası SHA-256 değerleri eşleşti. Paketlenmiş `pretrained_base.json` dosyasında Git farkı yoktu.

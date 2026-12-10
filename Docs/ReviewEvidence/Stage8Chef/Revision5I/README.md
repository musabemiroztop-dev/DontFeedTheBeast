# Şef Revizyon 5I

Başlangıç `dc5b4a8`. Unity 6000.3.29f1, D3D11. `ChefPreview`, testte gerçek Gameplay sahnesindeki oyuncu kapsülüne eklenir. Hareket, hız, kamera ve çarpışma bileşenleri çalışır. Tekrarlanabilir rota için yemek üretimi ve Lokmacı kapatılır.

## Fiziksel erişim

[Erişim tablosu](reach-budget.csv), dört kiloda yürüyüş, hız değişimi, iki dönüş, ters yön, sprint ve frenleme sırasında kaydedilen dünya koordinatlarından hesaplandı. Bacak uzunluğu uyluk ve kavalın toplamı. Düz zeminde tek yana kullanılabilir yatay erişim `sqrt(reach² − hipHeight²)`. İki yana toplam erişim, en elverişli başlama ve bitiş pozlarıyla hesaplanan iyimser bir üst sınır. Adım frekansı, aynı yükseklikte kaymadan art arda basmak için kök hızının bu üst sınıra bölünmesiyle bulunan alt sınır. Gerçek diz bükülmesi ve yanal mesafe bu payı azaltabilir.

| Sprint | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
| --- | ---: | ---: | ---: | ---: |
| Bacak uzunluğu (m) | 0,664 | 0,664 | 0,664 | 0,664 |
| Tek yana medyan yatay erişim (m) | 0,258 | 0,253 | 0,251 | 0,238 |
| Medyan kök hızı (m/sn) | 5,66 | 4,16 | 3,79 | 3,62 |
| 95 ms’de gereken kök ilerlemesi (m) | 0,538 | 0,395 | 0,360 | 0,344 |
| İyimser alt frekans (adım/sn) | 10,99 | 8,21 | 7,53 | 7,60 |
| Medyanlardan hesaplanan en uzun destek (ms) | 91 | 122 | 133 | 131 |
| Karşı ayağın medyan kalan salınımı (ms) | 103 | 91 | 105 | 106 |

60 kg sprintte mevcut medyan kalça yüksekliğinde 95 ms’lik referans salınım boyunca kök 538 mm gidiyor. Optimal basışta bile ölçülen erişim çapı 516 mm. Hem 95 ms’yi hem bu pozu koruyarak kesintisiz ve kaymasız destek mümkün görünmüyor. Bu sınır, incelenen poz ve süreye ait. Farklı bir sprint pozunda daha düşük kalça, geçerli bir kısa uçuş fazı veya başka bir adım zamanlaması erişilebilirliği değiştirebilir. Dönüşte kökün ötelemesine ek olarak yanal kalça hareketi ölçüldü. CSV'deki en kötü yön toplamı, iki vektörü aynı yönde varsayan muhafazakâr bir üst tahmin.

2.000 kg sprintte 1.847 destek örneğinin 757’sinde hedef erişim dışındaydı. Aynı fazda yükselmiş destek etiketli 276 kare ve destek iddiası bulunmayan 15 uçuş adayı kaydedildi. İkinci grup yalnız fiziksel taban yakınlığının yokluğunu gösterir. Görsel olarak kabul edilmiş doğal uçuş sayılmaz.

Sola dönüşte 95 ms sabit hız ve açısal hız varsayımıyla öteleme ile dönüşün vektörel toplamı 60, 500, 1.000 ve 2.000 kg için sırasıyla en fazla 0,883, 0,452, 0,608 ve 0,563 m. Bu projeksiyon, gelecekteki tuş girdisini veya erişilebilir bir diz pozunu garanti etmiyor. [Hesabı yeniden çalıştırma betiği](reach_budget.py) ve [ham per-kare kayıt](reach-frames.csv.gz).

## Adım planlayıcı

Planlayıcı, yalnız testin o anki klavye yönünü ve ölçülen kök hızını okudu. 10 ms aralıklarla sabit hedefin kalça erişiminden çıkacağı zamanı tahmin etti. Karşı ayak için salınım süresini destek bütçesine göre 45–115 ms aralığında seçti. İniş hedefi, öngörülen kalça konumu ve o yükseklikteki erişim dairesi içinden seçildi. Var olan iki kemikli IK hedefi çözdü. Yeni destek, fiziksel zemin rayı ve bake edilmiş taban ölçümü birlikte onaylandıktan sonra verildi. Düz yürüyüşün olağan yolu 5F karşılaştırmasıydı. Gelecek klavye olayları planlayıcıya verilmedi.

İlk prototip dört kiloda üçer rotayı tamamladı. 1.000 kg sprintte yatay tepe 122,9 → 9,0 mm ve taban yüksekliği 132,4 → 20,3 mm. 2.000 kg sprintte kayma 57,2 → 16,7 mm, taban 82,1 → 33,1 mm. Aynı planlayıcı 60 kg sola dönüşte 38 karşı desteksiz pivot örneği ve 388,2 mm destek yüksekliği üretti. 60 kg tam duruş tepe kayması 168,54 mm oldu. Rota testi başarısız. [Eşleştirilmiş faz CSV'si](movement.csv) · [Düz yürüyüş ve duruş pencereleri](movement.windows.csv) · [Başlangıç kareleri](baseline-frames.csv.gz) · [Aday kareleri](planner-frames.csv.gz) · [Aday XML](planner-unity.xml)

| Düz yürüyüş P95 / tepe (mm) | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
| --- | ---: | ---: | ---: | ---: |
| 5F temeli | 0,01 / 0,01 | 0,53 / 0,70 | 0,01 / 0,11 | 0,01 / 2,00 |
| İlk planlayıcı | 0,01 / 0,01 | 0,01 / 0,52 | 0,33 / 1,46 | 0,34 / 0,41 |

İlk adayın 1.000 kg sprint sonrası duruş örneklerinde minimum diz iç açısı 102,7° → 68,6° oldu. Bu değer ve üç tekrarın temas sonuçları nedeniyle doğal ve erişilebilir poz koşulu onaylanmadı.

İkinci prototip, planlayıcıyı ölçülen Sprint etkinliği ve onu izleyen frenleme ile sınırladı. Dönüşlerde mevcut destek yolu korunduğu için rota testinin mevcut dönüş kontrolleri geçti. Ayrı sprint ölçümü 60 kg'da 314,5 mm yatay kayma ve 238,3 mm taban yüksekliği, 2.000 kg'da 116,5 mm ve 132,6 mm verdi. Bu aday da hareket eşiklerini geçemedi. İki prototipin entegrasyon kodu taslak daldan çıkarıldı. [Sprint ve frenleme karşılaştırması](movement-sprint.csv) · [Sprint adayı ham kareleri](planner-sprint-frames.csv.gz) · [Rota XML'i](planner-sprint-unity.xml)

Sonraki görsel mimari için iki kemikli çözücü ve oyun kapsülü korunabilir. Görsel pelvisin dönüşü, bakış ve kontrol yönünü anında kopyalamak yerine ölçülmüş destek devrine bağlanabilir. Sprintte kısa, belirgin uçuş ile hızlı basışa izin veren ayrı bir alt gövde pozu, 60 kg için ölçülen 91 ms destek bütçesine uyacak şekilde denenebilir. Bu yaklaşım, tüm rig için fiziksel imkânsızlık iddiası yerine ölçülmüş poz ve zaman sınırını hedefler. [Başlangıç diz açıları](knees-baseline.csv) · [İlk aday diz açıları](knees-planner.csv)

## Kıyafet

Kıyafet düzeltmeleri, aynı dört Gameplay poz dosyası ve örnekleme noktaları üzerinde ayrı ayrı uygulandı. Blender BVH taraması, 5G kol düzeltmesiyle bake edilmiş tabanı başlangıç aldı. Yeni konumlar bake sonrasında hesaplandığı için sonuçlar animasyonla çalışan Unity corrective shape key kabulü olarak kullanılmıyor.

- **Önlük yan açıklığı.** Kalçanın altında ağırlığa göre sönen yerel bir yan ve ileri açıklık denendi. 60 kg önlük–pantolon kesişimi 25/104 pozdan 11/104’e, üçgen çiftleri toplamı 1.141’den 572’ye, en büyük yerel iç yüzey uzaklığı 42,87 mm’den 24,59 mm’ye indi.
- **Kol düzeltmesi.** Hafif formu hedefleyen ilk prob, kol–karın kesişimini 35/104 pozdan 25/104’e indirdi. Daha geniş, ağırlığa bağlı prob ağır formlarda da denendi. 2.000 kg’da kesişimli poz 99/104 olarak kaldı ve derinlik göstergesi 217,42 mm’den 223,26 mm’ye çıktı.
- **Skin weight ve corrective shape key.** Skin weight aktarımı, önlüğün dizle birlikte sürüklenmesini azaltabilir. Bel bağına yakın ağırlıkları değiştirmek üst bağlantıyı da etkileyebilir. Yerel yan açıklığı, bel bağlantısına dokunmadan corrective shape key olarak denenebilecek aday. Üretim için skin weight aktarımı ve Unity shape key entegrasyonu açık.

[Faz, bölge ve derinlik karşılaştırması](cloth-paired.csv). Açık mesh yüzeylerindeki yerel işaretli mesafe kesin hacim penetrasyonu olarak yorumlanmamalı.

## Üretim kabulü ve performans

Hareket ve kıyafet eşikleri açık. Kalıcı Gameplay bağlantısı, on animasyonun üretim akışında doğrulanması, Windows x64 derlemesi, donanım FPS ve kare süresi, Animator ve IK CPU, GC Alloc/frame ve fiziksel Escape/Pause kontrolü bu kabulün ardından yapılabilir. Editor ölçüm sıklığı Player performansı olarak kullanılmadı.

## Regresyon

Deneme kodları çıkarıldıktan sonra .NET Release 82/82, Python 11/11 ve Unity EditMode 60/60 geçti. Tam Unity PlayMode 81 başarılı, 0 başarısız ve 2 koşullu atlama ile tamamlandı. Atlananlar AI için ayrı denetim dizini ve öğrenme kanıtı değişkeni gerektiriyor. 5H köşe kamera testi tam koşuda geçti. .NET paket denetimi NuGet uç noktasına erişemediği için `NU1900` bildirdi.

Kamera görselleri, korunan 5F hareket sistemiyle ayrı bir canlı koşudan alındı. Görüntü koşusunda 60 kg sağ dönüşte kontrolün istediği dörtten az, üç geçerli destek örneği toplandı. Görüntü koşusunun XML'i başarısız. Kameranın senkron görüntü okuması kapalı 12 rotalık temel koşu geçti. Üç kişisel AI dosyasının SHA-256 değerleri testlerden önce ve sonra eşleşti. [Test tablosu](unity-test-results.csv) · [Görüntü koşusu XML'i](gallery-unity.xml) · [Gameplay görüntüleri](gameplay.jpg) · [60 kg GIF](gameplay-60kg.gif) · [2.000 kg GIF](gameplay-2000kg.gif)

## Ölçümü yeniden üretme

Unity Test Runner'da `ChefGameplayGaitTests.RecordsTheImportedChefOverRealGameplayMovement` testini `DFTB_CHEF_GAIT_VARIANT=pivot_ik`, `DFTB_CHEF_GAIT_RENDER=0`, `DFTB_CHEF_GAIT_DIAG=1`, `DFTB_CHEF_GAIT_DIAG_ALL=1` ve `DFTB_CHEF_GAIT_OUTPUT` hedefi ile çalıştır. BVH için `DFTB_CHEF_POSE_OUTPUT` ile ilk tekrarın dört poz dosyasını al.

```text
python -B reach_budget.py reach-frames.csv.gz reach-budget.csv
blender -b Chef.blend --python-exit-code 1 --python cloth_probes.py -- cloth-paired.csv pivot_ik-60.chefpose pivot_ik-500.chefpose pivot_ik-1000.chefpose pivot_ik-2000.chefpose
```

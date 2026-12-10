# Şef Revizyon 5G · Destek devri ölçümleri

Başlangıç `bd2cc54039c969dcb36095af13af9a3d6920deaf`. Şef test örneği, Unity 6000.3.29f1 ve D3D11 ile gerçek `Gameplay.unity` sahnesinde oyuncu kapsülünü kullandı. Lokmacı ve yemekler, tekrarlanabilir rotada devre dışı bırakıldı. 60, 500, 1.000 ve 2.000 kg rotalarının her biri üç kez çalıştırıldı.

## Ölçüm yöntemi

Ana test `ChefGameplayGaitTests.RecordsTheImportedChefOverRealGameplayMovement`. Kayıtta kök dünya koordinatları ve yönü, iki ayağın dünya koordinatları, gerçek zaman damgaları, zemine atılan ray ve bake edilen taban yüksekliği bulunuyor. Ayak düzlemden ayrıldığında ölçüm satırı tutuluyor. IK'nin destek etiketi, fiziksel basış kararı için tek başına yeterli sayılmıyor. Karşı tabanın geçerli zemin rayı ve zemine 30 mm veya daha yakın ölçülmesi gerekiyor.

[5F ham temel ölçümü](../Revision5F/handoff-pivot_ik-frames.csv.gz) ile 5G adayları iki yöntemle karşılaştırıldı. Revizyon 5E'nin mevcut analiz betiği, düz yürüyüşü ve turn başlangıcını önceki raporla aynı pencerelerde ölçer. Bu rapordaki [bağımsız analiz](compare_gait.py) ise Animator geçişleri dahil olmak üzere komut fazının tamamını kapsar. Her destek penceresinde ayağın ilk örneğe göre en uzak yatay noktası ölçülür. Yüksek taban örnekleri geçerli zemin rayı varsa yatay hesaba katılır. Bir örnekten oluşan pencereler ve fiziksel desteğin bulunmadığı kareler ayrıca sayılır. Örneğin 5F'deki 412,59 mm sola dönüş başlangıcı ile tüm sola dönüş fazının 608,43 mm değeri farklı zaman pencerelerine ait.

Oynanış pozları ilk tekrarda her 75 ms oyun süresinde skinned mesh üzerinden alındı. Blender BVH taraması, kaynak ve içe aktarılmış nötr yüzeyleri eşleyip önlük, pantolon, ceket, diz ve kol–karın kesişim çiftlerini sayar. Poz taraması donanım performans ölçümü değildir.

## Destek devri denemeleri

Üç aday da 12 rotayı tamamladı. Unity'nin tek rota testinin içindeki dönüş kontrolleri üç adayda da başarısız oldu. `ChefFootPlacement.cs` için 5F sürümü korundu.

1. **Öngörülü iniş.** Kök hızı ve yön değişimiyle iki zaman noktasında bacak erişimi hesaplandı. Ayağın çözülmüş pozunun geçerli iniş noktasına erişmesi beklendi. 1.000 kg sola dönüş başlangıcında tepe kayması 412,59 → 361,78 mm indi, ancak aynı dönüşte 47 pivot örneğinde karşı ayak desteği yoktu. [Ham CSV](candidate-1-frames.csv.gz) · [Faz ölçümleri](candidate-1-support.csv) · [5E ölçüm pencereleri](candidate-1-5e-windows.csv) · [Poz taraması](candidate-1-cloth.csv)
2. **Düşey diz ve kalça bükülmesi.** İlk adaya daha kısa adım süresi ve mevcut desteğin erişimine göre düşey kalça hareketi eklendi. 1.000 kg sprintte 30,72 mm yükseklik ve 60,45 mm yatay kayma, 500 kg sprint sonrası duruşta 0 mm yükseklik görüldü. 2.000 kg sprintte destek ayağı 387,64 mm yükseldi. 2.000 kg tam duruş penceresinde yatay kayma 1.025,93 mm'ye çıktı. [Ham CSV](candidate-2-frames.csv.gz) · [Faz ölçümleri](candidate-2-support.csv) · [5E ölçüm pencereleri](candidate-2-5e-windows.csv) · [Poz taraması](candidate-2-cloth.csv)
3. **Fiziksel desteğe göre adım önceliği.** Bir ayak geçerli destek sağlıyorsa erişilemeyen diğer ayak önce taşındı. 2.000 kg sola dönüşte işaretli destek ayağı 29,12 mm'de kaldı, ancak 160 pivot karesinde zeminde karşı destek yoktu. Bağımsız zemin ölçümü nedeniyle bu durum kabul hatası olarak kaldı. [Ham CSV](candidate-3-frames.csv.gz) · [Faz ölçümleri](candidate-3-support.csv) · [5E ölçüm pencereleri](candidate-3-5e-windows.csv) · [Poz taraması](candidate-3-cloth.csv)

Aktif destek bacağı, özellikle yön değişiminin başında kökün gerçek öteleme ve dönüş hızına göre tahmin edilenden daha erken erişim dışına çıktı. İlk adayda 60 kg sola dönüşün ilk örneğinde iki taban da zeminden yaklaşık 25 cm yukarıdaydı. Daha düşük kalça tek başına basışı korumadı. Bir sonraki hareket çalışması için gerekli kanıt, ilk destek kaybından *önceki* birkaç karede iki bacağın gerçek kalça–hedef mesafesi, kalan erişim süresi ve planlanan iniş zamanı.

### 5F ve ikinci adayın destek tabanı yüksekliği

| Faz | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
| --- | ---: | ---: | ---: | ---: |
| Sola dönüş, 5F → 5G (mm) | 0 → 233,2 | 0 → 129,6 | 0 → 190,5 | 0 → 154,8 |
| Sprint, 5F → 5G (mm) | 93,9 → 425,1 | 85,5 → 39,0 | 113,4 → 30,7 | 83,4 → 387,6 |
| Sprint sonrası duruş, 5F → 5G (mm) | 60,2 → 25,7 | 65,9 → 0 | 0 → 0 | 0 → 0 |

Düz yürüyüşte önceki 0,01–2,92 mm aralığına yakın sonuçlar görüldü. Üç adayın en büyük düz yürüyüş tepeleri sırasıyla 2,99, 3,16 ve 6,18 mm. Üçüncü adayda 2.000 kg düz yürüyüş tepesi 0,25 mm'den 6,18 mm'ye yükseldi. Duruş kayması her üç adayda da sıfıra yakın değerin üzerine çıktı.

## Kıyafet ve Gameplay kamerası

Ek kol açısı yalnız Walk ve Sprint sırasında uygulandı. Konsept, model, rig ve klip dosyaları aynı kaldı. Ayrı kamera koşusundaki 60 kg formunda önlük–pantolon kesişimi 85 pozun 26'sında, kol–karın kesişimi 26'sında görüldü. Önceki 5F taramasındaki 94 pozda sayılar 25 ve 89 idi. Sayılar ayrı koşulara aittir. Kamera koşusu 2.000 kg hızlı sağ dönüşte yeterli destek örneği toplayamadığı için rota testini geçemedi.

[Dört kilonun Gameplay kamerası](cloth-probe-gameplay.jpg) · [60 kg hareket kaydı](cloth-probe-gameplay-60kg.gif) · [2.000 kg hareket kaydı](cloth-probe-gameplay-2000kg.gif) · [Kamera koşusunun BVH sonuçları](cloth-probe-gallery-poses.csv)

Görseller gerçek Gameplay kamerasından. GIF'ler 100 ms oyun süresi hedefiyle örneklendi ve ayrı kamera koşusundan alındı.

Kamera okuması kapalı ikinci koşuda aynı kol değişikliği 12 rotayı tamamladı ve dönüş kontrolünün tek PlayMode testi geçti. Düz yürüyüş tepe kayması en fazla 2,69 mm, tam duruş tepe kayması en fazla 0,01 mm. Sprintte 1.000 kg destek ayağı 124,53 mm'ye çıktı. Hareket kabulü açık ve 5F IK kodu aynı.

| Kilo | 5F kol–karın kesişimli poz | 5G kol–karın kesişimli poz | 5F → 5G ortalama üçgen kesişim çifti / poz |
| --- | ---: | ---: | ---: |
| 60 kg | 89 / 94 | 31 / 103 | 38,6 → 9,3 |
| 500 kg | 97 / 97 | 99 / 104 | 74,5 → 58,1 |
| 1.000 kg | 97 / 98 | 97 / 103 | 80,8 → 42,8 |
| 2.000 kg | 98 / 98 | 99 / 104 | 83,5 → 51,3 |

Taramadaki kesişim yoğunluğu azaldı. 60 kg önlük–pantolon kesişimi 27/103 pozda devam etti. Dört ağırlık toplam 414 pozda önlük–ceket ve önlük–diz kesişimi saptanmadı. Sınırlı kol düzeltmesi taslak dalda kaldı. [Ham kareler](cloth-arm-matched-frames.csv.gz) · [Faz ölçümleri](cloth-arm-matched-support.csv) · [5E ölçüm pencereleri](cloth-arm-matched-5e-windows.csv) · [Kıyafet ölçümleri](cloth-arm-matched-poses.csv)

## Üretim ve Windows Player

Kalıcı Şef bağlantısı hareket ve kıyafet kabulünü bekliyor. Yeni Windows x64 Player ve üretim FPS, kare süresi medyanı/P95, Animator CPU, `Chef.FootPlacement` CPU ve GC Alloc/frame ölçümleri bu teslimde açık.

5F Windows günlükleri Input System'in başlatıldığını gösteriyor. Gameplay duraklatması `<Keyboard>/escape` ve `WasPressedThisFrame` üzerinden çalışıyor. Önceki kayıt, gönderilen girişin Player penceresine ulaştığını veya o anda pencere odağını doğrulamadığından araç denemesinin nedeni kesinleştirilemedi. Fiziksel tuş kabulü kullanıcı etkileşimi gerektiriyor.

## Regresyon

- .NET Release 82/82 geçti. Paket denetimi NuGet hizmet dizinine erişemediği için `NU1900` uyarısı verdi.
- Python analiz regresyonu 7/7 geçti. 5G destek karşılaştırma CSV'si iki arşivlenmiş ham dosyadan bayt düzeyinde yeniden üretildi.
- İlk yeni duraklatma testi 13,09° poz farkı yakaladı. Animator duraklatmada kaynak pozu yeniden örnekleyebildiği için son düzeltilmiş kol pozları duraklatma boyunca korundu.
- Son Unity EditMode koşusu 60 başarılı, 0 başarısız ve 0 atlanan testle bitti.
- Son tam Unity PlayMode koşusunda 80 başarılı, 1 başarısız ve 2 koşullu atlama vardı. Yeni duraklatma regresyonu geçti. `CameraKeepsItsAngleWhileApproachingAndLeavingTheNearCorner` testinde tek karede 0,05513 m kamera adımı ölçüldü. Sınır 0,03524 m idi. Aynı kamera testi hedefli tekrarda geçti ve hedefli PlayMode 4/4 tamamlandı. Kamera kodu ve sahne değişmedi.
- İki atlanan testten biri özel denetim projesinin varsayılan AI yoluna yazıyor. Diğeri `DFTB_STAGE6_LEARNING_EVIDENCE` ile açılan ayrı öğrenme deneyi. Kişisel AI dizinindeki üç dosyanın SHA-256 değerleri testten önce ve sonra eşleşti.

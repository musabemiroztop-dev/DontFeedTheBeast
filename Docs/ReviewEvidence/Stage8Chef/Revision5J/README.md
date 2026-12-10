# Şef Revizyon 5J

Başlangıç `14696c9`. Unity 6000.3.29f1 ve D3D11 kullanıldı. ChefPreview gerçek Gameplay oyuncusunun kapsülüne test sırasında eklendi. Tekrarlanabilir rota için Lokmacı ve yemek üretimi durduruldu. 60, 500, 1.000 ve 2.000 kg için başlangıç, sprint ve pelvis serilerinde üçer eşleştirilmiş rota var.

## Sprint ve pelvis

5I ölçümünde 60 kg sprintte bacak uzunluğu 664 mm, elverişli yatay çap 516 mm ve 95 ms kök ilerlemesi 538 mm idi. 5J sprint adayının desteği en fazla 79 ms sürdü. Aday, mevcut Sprint klibinin üzerine yalnız sprintte kısa basış ve uçuş döngüsü uyguladı. İniş noktasına ölçülen hızın yarım destek süresi kadar öncülük verildi. Görsel kalça, basış bölümünde 18–56 mm aralığında ek düşey telafi aldı. Sprint bittiğinde prosedürel faz korunarak mevcut Walk/Idle çözücüsüne dönüldü. Yürüyüş, kök, kapsül ve oyun hızı aynı kaldı.

| Sprint ölçütü | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
| --- | ---: | ---: | ---: | ---: |
| Başlangıç → aday yatay destek tepesi (mm) | 64,8 → 0,036 | 44,0 → 0,014 | 107,5 → 0,014 | 53,9 → 0,010 |
| Başlangıç → aday pozitif destek yüksekliği (mm) | 99,2 → 0 | 75,2 → 0 | 118,9 → 0 | 78,7 → 0 |
| Aday sprintte en uzun örneklenmiş uçuş (ms) | 8,9 | 43,1 | 60,1 | 61,4 |
| Aday sprintte en küçük diz açısı | 51,4° | 59,3° | 74,1° | 70,7° |

Daha kısa destek fiziksel bütçedeki 91 ms sınırına sığıyor. Kontrollü uçuşun kanıtı ayrıca kontrol edildi. Her iki taban 30 mm üzerinde, iki ayak destek iddiası dışında, iki ray geçerli ve Animator Sprint durumundayken kare uçuş adayı sayıldı. Destek iddiası taşıyan ayak ±30 mm dışındaysa hata olarak kaldı. İşaretli destek boyunca aday dört kiloda 100/30 mm sınırlarını sağladı. Buna rağmen 60 kg sprintten çıkışta iki taban Sprint dışına geçtikten sonra 26,8 ms boyunca havada kaldı ve diz 51,4°'ye kapandı. Bu sonuçlar doğal diz ve kontrollü frenleme kabulünü doğrulamıyor. Düşey telafi, kısa destek ve iniş öngörüsü bu deneyde aynı sprint döngüsünde çalıştığı için ayrı nedensel etkileri ölçülmedi.

Pelvis denemesinde yalnız görsel Hips yönü en fazla 24° geride bırakıldı. Ağırlık tek ayaktayken görsel dönüş geciktirildi ve taban yüksekliğiyle doğrulanan yeni destek görüldüğünde gecikme kapatıldı. Kökün kontrol ve saldırı yönleri aynı kaldı. 1.000 kg sola dönüş 607,9 → 583,2 mm, 60 kg sola dönüş 261,8 → 296,2 mm oldu. Her iki koşuda da ölçülen pivot karşı desteği korundu, ancak dönüşler 100 mm hedefini aştı. Her iki hareket denemesi de üretim dalından çıkarıldı. Sprint için sonraki aday, telafiyi büyütmek yerine ayrı bir alt gövde klibinde diz bükülmesi ve frenleme basışını birlikte tasarlamalı.

[5I ile 5J başlangıcı](movement-apron.csv) · [Sprint karşılaştırması](movement-sprint.csv) · [Pelvis karşılaştırması](movement-pelvis.csv) · [Uçuş ve destek sayımı](sprint-support.csv) · [Sprint diz ve poz taraması](sprint-pose-bvh.csv)

## Önlük ve kol

`ApronStrideClearance`, Blender'da belin altındaki etek bölgesine uygulanan yerel Shape Key. Üst önlük, bel bağı, kemik ağırlıkları ve mevcut kilo anahtarları korunuyor. [FBX üretim betiği](build_apron.py) orijinal FBX'in tüm nesne ve bağlantı kayıtlarına yeni şekli ekler ve eski kayıtların birebir kalmasını denetler. Unity'de Walk/Sprint ve geçiş ağırlığıyla etkinleşir. 60 kg altında tam, 60–140 kg arasında kademeli, 140 kg ve üstünde sıfır.

60 kg gerçek Unity Gameplay pozlarında 5I → 5J önlük–pantolon kesişimi **25/104 → 11/104**, üçgen çifti **1.141 → 616**, yerel derinlik **42,87 → 25,35 mm**. 5I karşılaştırması aynı rotadan ayrı bir kayıttır. Yeni değerler FBX Unity'de yeniden içe aktarıldıktan ve runtime Shape Key uygulandıktan sonraki bake'e ait. Dört kiloda Gameplay pozları tarandı. Ayrı on klip taraması 520 pozda 0 önlük–ceket, 0 önlük–pantolon ve 0 önlük–diz kesişimi verdi. Taban penetrasyonu en fazla 8,09 mm. Gameplay'de kalan önlük–pantolon kesişimleri nedeniyle kıyafet kabulü açık.

5G kol açısı korundu. Ağır formun iç kol bölgesine yönelik yerel corrective sculpt, aynı Unity pozlarının kopyasında ayrı bir BVH koşusunda ölçüldü. 2.000 kg'da 99/104 kesişimli poz değişmedi. 500 kg'da üçgen çifti 6.051 → 6.070 oldu. Bu kol düzeltmesi Blender/FBX'e eklenmedi. Bölgesel skin weight değişimi omuz birleşimini de etkileyebileceği için yalnız seçenek olarak değerlendirildi. Ağır formlarda gövdeye uyarlanmış kol hareketi hâlâ gerekli.

[Gerçek Gameplay BVH](apron-gameplay-bvh.csv) · [520 klip pozu](action-clips-bvh.csv) · [Ayrı kol denemesi](arm-sculpt-bvh.csv) · [Konsept ve Blender karşılaştırması](concept-and-apron.jpg)

## Kamera ve teslim

Senkron `ReadPixels` kaldırıldı. Unity, 640 × 360 render hedefini asenkron GPU okumayla kopyalıyor. PNG kodlama ve dosya yazımı rota sonuna alındı. URP'nin kamera render çağrısı hâlâ senkron. 5I görüntü koşusunda 60 kg sağ dönüşte yalnız üç geçerli destek örneği vardı. 5J görüntü koşusu aynı eşiklerle geçti ve 166 PNG üretti. Hem okuma yöntemi hem çözünürlük değiştiği için iyileşmenin tek bir nedene ait olduğu ölçülmedi. Ayrı ölçüm koşusu yine görüntü kapalı çalıştı. [Dört kilo Gameplay paneli](gameplay.jpg) · [60 kg GIF](gameplay-60kg.gif) · [2.000 kg GIF](gameplay-2000kg.gif)

[Başlangıç kareleri](apron-frames.csv.gz) · [Sprint kareleri](sprint-frames.csv.gz) · [Pelvis kareleri](pelvis-frames.csv.gz) · [Görüntü koşusu kareleri](gallery-frames.csv.gz)

Kalıcı Gameplay bağlantısı hareket ve kıyafet kabulünü bekliyor. Bu nedenle üretim Windows x64 Player derlemesi, ortalama FPS, kare süresi medyanı/P95, Animator ve IK CPU, kare başına GC ve fiziksel Escape/Pause ölçümü açık. Önizleme ve Editor ölçümleri bu donanım kabulünün yerine kullanılmadı.

## Regresyon

| Kontrol | Geçen | Başarısız | Atlanan |
| --- | ---: | ---: | ---: |
| .NET Release | 82 | 0 | 0 |
| Python analiz | 14 | 0 | 0 |
| Unity EditMode | 60 | 0 | 0 |
| Unity PlayMode | 82 | 0 | 2 |

PlayMode'da ayrı AI denetim klasörü ve öğrenme kanıtı isteyen iki test koşullu atlandı. Yeni önlük testi FBX üzerindeki ağırlığı 60 kg Walk, 100 kg Walk ve 500 kg Walk durumlarında sırasıyla 100, 50 ve 0 olarak doğruladı. Üç kişisel AI dosyası için önce/sonra SHA-256 değerleri eşleşti. .NET, NuGet güvenlik verisi uç noktasının erişilemediğini bildiren `NU1900` uyarısıyla tamamlandı. [Unity koşu tablosu](unity-test-results.csv)

# Şef Revizyon 5F · Üretim adayı

Başlangıç `f2fe567`. [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [Taslak PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

## Model ve animasyon

WIP sürümünde ağır kilo hedefi baş ve şapkanın tamamını yukarı taşıyordu. Blender kaynağında `WeightBulk` üst gövdeye kademeli düzeltme uygular. Alt önlük, bel bağı, tabanlar, 60 kg nötr model, 53.288 üçgen, 16 kemik ve 5A'nın diğer deformasyon hedefleri korundu. FBX'te yalnız değişen beş `WeightBulk` şeklinin vertex ve normal verileri güncellendi. Rig bağlantıları ve iki kaynak klibin animasyon verisi aynı kaldı. Unity ayakta duruş boyunu 13 kontrol noktasında ve 1.000.000 kg'da 1 mm toleransla doğruladı. Torso genişliği ve derinliği prefabın dünya eksenlerinde ölçüldü.

[Onaylı konseptle karşılaştırma](concept-and-model.png) · [Dört kilo ve dört açı, aynı ölçek](same-scale-model-views.png)

Unity üreticisi sekiz yeni `.anim` varlığı ve karşılık gelen Animator durumlarını kaydetti. Idle ve Walk modelin mevcut klipleri. Aşağıdaki kayıtlar Unity önizleme kamerasının 60 ve 2.000 kg'sındaki örnek pozlarıdır. Kayıtların zamanlaması kaynak klip sürelerine göre düzenlendi.

[Idle](animations/Idle.gif) · [Walk](animations/Walk.gif) · [Sprint](animations/Sprint.gif) · [Dodge](animations/Dodge.gif) · [Omuz atışı](animations/ShoulderBash.gif) · [Belly Slam](animations/BellySlam.gif) · [Shockwave](animations/Shockwave.gif) · [Hasar](animations/Hit.gif) · [Ölüm](animations/Death.gif) · [Yemek](animations/Eat.gif)

## Kumaş ve poz

Yeni Unity pozları bake edilip Blender yüzeylerine nötr koordinatlarla eşlendi. Eşleme üç mesh'te 0,001 mm'nin altında hata verdi. On klip × dört kilo × 13 kare, toplam 520 klip pozu tarandı. Ölümde 7 ve omuz atışında 4 karede önlük eteği ceketle kesişti. Taranan klip pozlarında önlük eteği ve pantolon kesişmesi bulunmadı. Kol–karın kesişmeleri ve bazı eylem pozlarında zemine giren tabanlar açık. Ölümde en düşük taban zemin altında 273 mm görüldü. Eylem pozları izole sahnede kaynak klipte ölçüldü. Doğrudan Windows Player sonucu olarak kullanılmaz.

[Klip pozları ve bölgeler](action-cloth.csv)

Klip üreticisi son denemede dört kilonun bake edilen tabanlarından düşey kalça telafisi üretti. 520 yeni örnekte en derin taban penetrasyonu 273,28 mm'den 8,09 mm'ye indi. Kök hareketi ve kemik rotasyonları aynı kaldı. Ölümde 7, omuz atışında 3 etek–ceket kesişimi ve kol–karın bulguları sürüyor. EditMode 60/60, taban düzeltmesi sonrası hedefli PlayMode 5/5, .NET Release 82/82, Python 7/7. [Yeni pose taraması](grounded-action-cloth.csv)

9 Aralık klip iterasyonunda ölüm ve omuz atışının gövde eğimleri azaltıldı. Son 520 örnekte önlük eteği ve ceket, pantolon veya diz bölgeleri arasında çakışma saptanmadı. En derin taban penetrasyonu 8,09 mm'de kaldı. Kol–karın çakışmaları bu taramada devam etti. Örnek zamanları sabitlenen Animator durumunun süresi yerine kaynak klip süresinden alındı ve 520 zaman damgasının tamamı sonlu. Hedefli PlayMode 5/5 geçti. [Son klip taraması](action-cloth-pose-adjustment.csv)

## Pivot ölçümleri

1.000 kg yön değiştirme kaydında kök hızı sıfıra yaklaşırken `Settle`, salınımdaki ayağı erken yere basmış duruma alıyordu. Aktif salınım artık inişini bitiriyor. Yeni pivotu gerçek taban yüksekliğiyle destek doğrulandıktan sonra başlatma, ulaşılabilir temas hedefi ve yalnız dönüş çevresine uygulanan destek düzlemi sınırları kullanılıyor. Hareket, rotalar ve pozlar kaydedilmiş Gameplay sahnesinde test prefabı ile üretildi. Sahne dosyası değişmedi.

| 5E ve rafine 5F | 60 kg | 500 kg | 1.000 kg | 2.000 kg |
|---|---:|---:|---:|---:|
| 5E düz p95 / tepe (mm) | 0,0 / 0,0 | 0,6 / 0,7 | 0,2 / 0,3 | 0,5 / 0,9 |
| 5F daha erken pivot düz p95 / tepe (mm) | 0,01 / 0,01 | 0,23 / 0,27 | 0,13 / 1,32 | 1,80 / 3,30 |

WIP dönüş tepesinde 86,2 mm destek yüksekliği ölçüldü. İlk iniş düzeltmesi 30 mm sınırını geçti fakat düz tepe 23,4 mm'ye ve bazı dönüşlerde yatay kayma 727,8 mm'ye çıktı. Daha erken pivot denemesi düz yürüyüşü iyileştirdi. 2.000 kg'da dört 90° dönüş tekrarında 55,0–59,9 mm destek yüksekliği kaldı. Tam durmuş Idle en büyük 0,01 mm. Aşağıdaki karşılaştırma dosyaları pivot kapalı 5E temeli ile bu 5F adayının aynı D3D11 rotadaki 12'şer koşusudur. Eski 5E kabul kaydı ayrı tutulur.

[Düz yürüyüş, hızlanma, frenleme, iki dönüş, 180°, sprint ve ani duruş pencereleri](refined-gait-windows.csv) · [Tekrar ve faz bazında yükseklik/karşı destek](refined-pivot-support.csv) · [Temel ham CSV](pivot_baseline-frames.csv.gz) · [Rafine aday ham CSV](refined-pivot_ik-frames.csv.gz)

[60 kg yürüyüş](pivot_ik-60-walk.png) · [2.000 kg sola dönüş](pivot_ik-2000-turn_left.png) · [2.000 kg ters yön](pivot_ik-2000-reverse_back.png)

[5E ve rafine 5F düz yürüyüş karşılaştırması](refined-gait-comparison.png)

### Kamera kaydı olmadan eşleştirilen takip koşusu

Kamera PNG okuması çıkarılınca `pivot_baseline` ve `pivot_ik` 12'şer rotayı tamamladı. Düz yürüyüş p95/tepe 60 kg'da 0,01/0,01 mm, 500 kg'da 0,59/0,82 mm, 1.000 kg'da 0,13/0,24 mm ve 2.000 kg'da 0,42/0,54 mm. Tam durmuş Idle tepe 0,01 mm'ydi. Bu koşunun eski kontrolü yalnız Animator'ın Walk veya Sprint olarak raporlandığı kareleri sayıyordu. Ham eşleştirmede 500 kg ters dönüş sırasında Animator Idle geçişindeyken karşı ayağın 30 mm'yi aştığı 10 pivot örneği bulundu. Dolayısıyla bu XML başarısı gerçek karşı ayak desteği için yeterli kabul sayılmadı.

[Eşleştirilmiş pencere ölçümleri](recovery-gait-windows.csv) · [Faz ve tekrar desteği](recovery-pivot-support.csv) · [Temel ham veri](recovery-pivot_baseline-frames.csv.gz) · [Aday ham veri](recovery-pivot_ik-frames.csv.gz)

Aktif pivotun karşı ayak ankrajı kısa Animator Idle geçişinde de korununca artırılan PlayMode kontrolü 12/12 rotada geçti. Düz yürüyüş p95/tepe, 60/500/1.000/2.000 kg için sırasıyla 0,01/0,01, 0,80/2,92, 0,11/0,24 ve 0,07/0,25 mm. Tam duruşta 0 mm. Dönüş ve ters yön fazlarında 30 mm destek yüksekliği aşılmadı ve taranan pivot karelerinde karşı destek kaybı yoktu. Yatay dönüş kayması hâlâ kabulü engelliyor. En belirgin örnek 1.000 kg sola dönüşte 412,6 mm. Ham kayıtta bu pencerede ayak kemeri erişim düzeltmesi boyunca yana sürükleniyor. Sprint ve sprint duruşunda destek yüksekliği sırasıyla 113,4 ve 65,9 mm'ye ulaştı. [Güçlendirilmiş kontrolün ham verisi](handoff-pivot_ik-frames.csv.gz) · [Ayak kayması özeti](handoff-gait-windows.csv) · [Faz bazlı temas](handoff-support.csv)

Rafine adayın 387 yeni Gameplay pozunda 2.000 kg önlük eteğinde örneklenen ceket/pantolon çakışması görülmedi. 60 kg'da 25 pantolon kesişimi kaydedildi. Kol–karın ve taban–zemin bulguları ayrıca CSV'de bulunuyor. [IK poz taraması](pivot-cloth.csv)

### Dönüşte kalça telafisi denemesi

Dönüşte görsel kalçanın yatay telafisini 140 mm'den 240 mm'ye çıkaran aday aynı dört ağırlıkta üçer D3D11 rotası tamamladı. Destek yüksekliği kontrolü geçti ve düz yürüyüş tepe kayması 2,92 mm'den 1,15 mm'ye indi. 1.000 kg sola dönüş tepe kayması 412,59 mm'den 387,33 mm'ye inerken 2.000 kg sola dönüşte 191,28 mm'den 376,88 mm'ye çıktı. 60 kg sprintten boşta duruşa geçişin iki ayağı kapsayan tepe yer değiştirmesi 435,04 mm'den 557,62 mm'ye çıktı. Bu karışık sonuç nedeniyle 240 mm adayını üretim dalına almadık.

[Mevcut çözüm ve sprint pencereleri](handoff-gait-windows-with-sprint.csv) · [240 mm adayının ölçüm özeti](pelvis-probe-gait-windows.csv) · [Adayın faz bazlı yer teması](pelvis-probe-support.csv) · [Adayın ham verisi](pelvis-probe-frames.csv.gz)

`sprint_stop_blend` her iki ayağın geçiş hareketini içerir. Bu pencerenin yatay yer değiştirmesi ile `summarize_pivots.py` çıktısındaki yalnızca destek ayağına ait taban yüksekliği farklı ölçümlerdir.

### Sprintte destek düzlemi denemesi

Mevcut dönüş düzeltmesini sprintte de etkinleştiren ayrı aday 12 rotanın tamamında dönüş kontrolünü geçti. Sprintte destek tabanı 113,41 mm yüksekliğe çıkmak yerine düzlemde kaldı. Bunun karşılığında sprintin yatay tepe kayması 91,56 mm'den 330,57 mm'ye yükseldi. Sprint sonrası duruşta destek tabanı tepe yüksekliği 65,91 mm'den 58,04 mm'ye indi, ancak iki ayağın ölçüldüğü geçiş penceresinin tepe yer değiştirmesi 449,47 mm'den 553,34 mm'ye çıktı. Aday dalda tutulmadı.

[Sprint adayı ölçüm özeti](sprint-guard-gait-windows.csv) · [Faz bazlı destek](sprint-guard-support.csv) · [Ham kare verisi](sprint-guard-frames.csv.gz)

Destek ayağını zemin düzlemine zorlamak erişim sorunu çözülmeden kaymayı yatay eksene taşıdı. Sonraki teknik adım, kökün ölçülen hareketinden basışın ne zaman erişim dışına çıkacağını hesaplayıp diğer ayağın gerçekten zemine basmasıyla desteği daha erken devretmek. Sprintten çıkışta bu devir tamamlanırken Animator geçişinden bağımsız olarak tabanı kontrol etmek gerekiyor.

Kalıcı Gameplay bağlantısı, teknik kabulden sonra yapılacak. Bu aşamada sahne düzenlemesi veya üretim performans sonucu yok.

## Windows x64

Unity 6000.3.29f1 ile normal ve ayrı ürün adına sahip doğrulama derlemeleri tamamlandı. RTX 4060 Laptop GPU üzerinde D3D11 ile açılış, ana menü, gerçek Gameplay, turun bitişi, yeniden başlatma ve ana menüye dönüş gözlendi. İzole oyun oturumunda Windows araç girdisiyle gönderilen Escape iki denemede duraklatma menüsünü açmadı. Fiziksel klavye, duraklatma ve devam kabulü açık. Aynı akışın Editor PlayMode testi geçti. Kişisel AI dizinindeki 3 dosyanın SHA-256 değerleri eşleşti.

Kalıcı Şef entegrasyonu bu Player'da bulunmadığı için üretim ortalama FPS, frame-time medyanı/p95, Animator CPU, `Chef.FootPlacement` CPU ve GC Alloc/frame ölçülmedi. Editor örnekleme aralıkları donanım FPS'i olarak kullanılmadı.

## Ölçümü yeniden çalıştırma

Unity 6000.3.29f1, **Window → General → Test Runner → PlayMode**. `ChefGameplayGaitTests` için Editor'ı `DFTB_CHEF_GAIT_VARIANT=pivot_baseline` veya `pivot_ik`, `DFTB_CHEF_GAIT_OUTPUT=<csv-klasörü>` ve zaman ölçümünde `DFTB_CHEF_GAIT_RENDER=0` ile ayrı başlat. Kamera kanıtı için PNG kaydı ayrı koşuda açık kalabilir. `DFTB_CHEF_POSE_OUTPUT=<poz-klasörü>` ile pivot rotasının ilk tekrarını ve `ChefActionPoseTests` klip örneklerini kaydet.

```text
python summarize_pivots.py pivot-support.csv pivot_baseline-frames.csv pivot_ik-frames.csv
blender -b ArtSource/Characters/Chef/Chef.blend --python-exit-code 1 --python Docs/ReviewEvidence/Stage8Chef/Revision5F/analyze_pose_cloth.py -- pose-cloth.csv actions.chefpose pivot_ik-2000.chefpose
```

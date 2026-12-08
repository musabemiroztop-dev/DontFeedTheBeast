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

Kalıcı Gameplay bağlantısı, teknik kabulden sonra yapılacak. Bu aşamada sahne düzenlemesi veya üretim performans sonucu yok.

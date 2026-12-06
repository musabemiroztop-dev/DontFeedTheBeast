# Şef Revizyon 5A · Önlük yan bağlantısı

Başlangıç: `82896ce06356fde6a018490efaf9551a8106cae1` · [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

## Model

Blender 5.3.0'da `Chef Uniform` içindeki önlük ve bel bağının ayrı mesh adaları olduğu doğrulandı. Ağır kilo hedeflerinde üst yan kenarın bel bağına göre ayrışması, nötr pozda da ölçülebildi. Önlüğün üst üç sırasındaki yan vertex'lerin `WeightGain`, `WeightBulk` ve `WeightSway` deltaları, nötr pozda en yakın bel bağı üçgeninin hareketine kademeli biçimde uyarlandı. `Basis`, `WeightLoss`, topoloji, kemik ağırlıkları ve Idle/Walk anahtarları korundu. Bu yüzden 60 kg yüzü, şapkası, düğmeleri ve kumaş şekli aynı kaldı.

Karakterde 53.288 üçgen, altı mesh ve tek 16 kemikli rig bulunuyor. FBX içindeki üç hedefin vertex ve normal dizileri güncellendi. Revizyon 4'ün Idle/Walk animasyon verisi, kemik bağlantıları, 17 materyal adı ve metre ölçeği doğrulama sırasında birebir eşleşti.

| Kilo | Önceki yan kenar mesafesi | Düzeltilmiş yan kenar mesafesi |
|---:|---:|---:|
| 500 kg | 104,02 mm | 52,84 mm |
| 1.000 kg | 123,55 mm | 52,81 mm |
| 2.000 kg | 139,73 mm | 52,79 mm |

Bu mesafeler poz fazlarına göre uygulanan blendshape karışımında, en dış dikiş örneklerinin bel bağı yüzeyine maksimum uzaklığıdır. Nötr 60 kg ölçümü 52,91 mm'dir. Ölçü fiziksel dikiş boşluğuyla birebir aynı değildir. İkinci taramada 20, 40, 60, 80, 120, 220, 320, 500, 1.000 ve 2.000 kg için değerlendirilmiş Idle/Walk mesh'inde toplam 820 karede önlük eteği ile ceket veya pantolon yüzeyleri arasında BVH üçgen çakışması görülmedi. Tarama üst bağlantıda kumaş katmanlarının kasıtlı temasını kapsamıyor.

## Görsel kanıt

- 60 kg [ön](60-front.png), [yan](60-side.png), [arka](60-back.png), [üç çeyrek](60-character.png) ve [onaylı çizim / R4 / R5A](concept-r4-r5.png).
- 500–2.000 kg [ortak ortografik ölçek](heavy-same-scale.png), [ağır kıyafet](heavy-cloth.png), [2.000 kg bel yakın planı](apron-waist-closeup.png) ve [yürüyüş pozları](apron-walk-frames.png). Panolar gerçek Blender render'larından derlendi.
- [Ayak temas pozları](walk-foot-contact.png) yerinde oynatılan animasyonun görsel kontrolüdür.
- [On kilo ve dört açı](weight-angle-matrix.png).
- Unity'nin izole Şef sahnesinde 16:9 perspektif ile çekilen [60 kg](unity-game-view.png) ve [2.000 kg](unity-heavy-framing.png) görüntüleri aynı merkez kamera kadrajını kullanır. Kamera 50° pitch, 45° yaw, 17 m mesafe ve 54° dikey görüş açısıyla kuruldu. Arena ve HUD önizleme sahnesinde yer almıyor.

## Doğrulama

Unity 6000.3.29f1 hedefli Şef testleri EditMode 3/3 ve PlayMode 1/1 geçti. Başarısız ve atlanan test yok. Unity EditMode testi on kilo noktasında mesh sınırlarını ve eşiklere soldan yaklaşımı kontrol etti. Blender taraması ağır formlarda 60 mm üst kenar mesafesi sınırını ve örneklenen etekte kesişim olmadığını doğruladı. [Blender doğrulama betiği](validate_chef.py) · [Ölçüm verisi](geometry-validation.csv)

Blender taraması depo kökünden şu komutla çalışır.

```text
blender -b ArtSource/Characters/Chef/Chef.blend --python-exit-code 1 --python Docs/ReviewEvidence/Stage8Chef/Revision5/validate_chef.py
```

## Ayak kayması

Blender Walk klibi 24 FPS kaynak hızında örneklendi. Yere en yakın taban noktaları 6 mm temas bandıyla izlendi ve düz yürüyüşte köke, ilgili `PlayerSpeed.AtWeight` hızı uygulandı. Bu çevrimdışı simülasyonda en büyük yatay destek ayağı yer değiştirmesi 60 kg'da 4,784 m, 500 kg'da 2,786 m, 1.000 kg'da 2,569 m ve 2.000 kg'da 2,595 m oldu. Ölçüm temas bandına duyarlıdır. Gerçek oyun girdisi, hızlanma ve yön değişimi bu ölçümün dışında. Sonuç, mevcut klibin oyun hızıyla adım uyumunun halen açık olduğunu gösteriyor.

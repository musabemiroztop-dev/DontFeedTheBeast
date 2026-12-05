# Şef görsel düzeltmesi · İkinci inceleme

Görsel kabul bekleniyor. Bu revizyonda ölçüt [onaylı ikinci Şef konsepti](../../../VisualReferences/Stage8_Final/References/01_Chef_Final_APPROVED.png). İlk teslimle aynı rig, Idle/Walk klipleri ve Unity önizleme varlıkları kullanılıyor.

## Görseller

| İnceleme | Kanıt |
| --- | --- |
| Onaylı 60 kg konsepti, ilk 3B model ve revizyon | [Yan yana karşılaştırma](concept-before-after.png) |
| 60 kg tam görünüm | [Ön](60-front.png) · [Yan](60-side.png) · [Arka](60-back.png) · [Üç çeyrek](60-character.png) |
| Yüz, şapka ve üniforma | [Yüz ve şapka](detail-head.png) · [Omuz, düğme ve önlük](detail-cloth.png) |
| Kilo kontrol noktaları | [20–500 kg](weights-20-500.png) · [1.000 ve 2.000 kg](weights-1000-2000.png) |
| Idle ve Walk | [20, 60, 500 ve 2.000 kg animasyon kareleri](idle-walk-weights.png) · [60 kg Walk GIF](walk-60kg.gif) |
| Unity 6000.3.29f1 | [İzole Game View](unity-game-view.png) · [İzometrik kamera](unity-isometric.png) |

## Görsel değişiklikler

- Ceket omuzları daraltıldı. Kol ve manşet kesitleri dirsek ile bileğe daha yumuşak bağlanıyor. Pantolonun diz kıvrımları ve paça geçişleri düzenlendi. Büyük ayakkabı formu korundu.
- Şapkanın tepesi daraltıldı. Ön kumaş hacimleri ve bant yüksekliği yeniden modellendi. Göz, kaş, burun ve bıyık korunarak burun, göz çevresi ve yanak hacimlerinin birleşimi yumuşatıldı.
- Kırmızı ceket, keten, pantolon ve deri için daha mat Blender ve URP yüzeyleri kullanıldı. Altı düğme korundu. Önlük eteği için hafif ve ağır formlarda ayrı düzeltme uygulandı. Bu düzeltme aynı modelin WeightLoss/WeightGain şekillerinde çalışıyor.
- Aşırı kiloda karın ve bel daha belirgin, yanaklar daha dolgun. GameStats, hareket, çarpışma ve kilo eğrisi bu revizyonun dışında kaldı.

## Doğrulama ve açık inceleme

### Blender ölçümleri

Aynı rig üzerindeki üniforma meshinin Idle başlangıcında ölçülen sınırları aşağıdadır. Kemik adları, ebeveynleri, dinlenme matrisleri ve Idle/Walk anahtar eğrileri ilk teslimle eşleşti. Ağırlık toplamları 1,0’dan en fazla 3 × 10⁻⁸ saptı. Model 16 kemik ve 48.424 üçgen içeriyor.

| Kilo | Üniforma genişliği (m) | Üniforma derinliği (m) |
| ---: | ---: | ---: |
| 20 | 0,7085 | 0,7568 |
| 40 | 0,7975 | 0,7626 |
| 60 | 0,8782 | 0,8451 |
| 80 | 0,9611 | 0,9530 |
| 120 | 1,0946 | 1,1018 |
| 220 | 1,2844 | 1,3132 |
| 320 | 1,3935 | 1,4348 |
| 500 | 1,5115 | 1,5664 |
| 1.000 | 1,6601 | 1,7320 |
| 2.000 | 1,7615 | 1,8449 |

39,99 → 40 kg ve 79,99 → 80 kg aralıklarında en büyük sınır farkı sırasıyla 0,034 mm ve 0,047 mm oldu. On kilonun tamamında Idle ve Walk döngülerinde en alttaki taban noktası zemin seviyesinden 3,3–17,3 mm yukarıda ölçüldü. Önceki örnekte önlüğü delen diz, [20 kg Walk kontrol karesinde](20-walk-apron.png) önlüğün arkasında kaldı.

### Unity sonuçları

- Unity 6000.3.29f1 Editor derleme ve FBX/URP içe aktarımı tamamlandı. 60 kg modelin şapka dahil ölçülen boyu 2,543 m.
- EditMode 2/2 geçti. On ağırlık, 40 ve 80 kg eşikleri, sabit taban yüksekliği, geçerli rig ve kliplerden kilo eğrilerinin ayıklanması kontrol edildi.
- PlayMode 1/1 geçti. Gerçek Idle → Walk geçişinin ardından 20, 60, 500, 1.000 ve 2.000 kg örneklerinde iki klip içindeki kemik hareketi ve kilo morph’unun korunması doğrulandı. İzole test beklenmeyen Console mesajı üretmedi.
- İlk PlayMode koşusu bir aktarım regresyonu yakaladı. FBX klibindeki sabit kilo eğrileri Idle’a girerken deformasyonu sıfırlıyordu. Şef FBX’ine özgü içe aktarma kuralı yalnızca WeightGain ve WeightLoss animasyon eğrilerini kaldırıyor. Blend shape’ler ve iskelet eğrileri içe aktarılmaya devam ediyor. [Unity animasyon içe aktarma API’si](https://docs.unity3d.com/ja/6000.0/ScriptReference/AssetPostprocessor.OnPostprocessAnimation.html)

Ayrı Game View yakalama oturumunda Unity Editor Search indekslemesi bir ArgumentOutOfRangeException kaydetti. Kare kaydedildi. Bu kayıt PlayMode testiyle ayrı raporlandı.

### Görsel incelemede açık kalanlar

Önlük ve kol geçişleri farklı kilolarda seçilmiş pozlarla incelendi. Bütün açılarda sürekli mesh kesişim taraması yapılmadı. Walk yerinde oynuyor ve destek ayağı zemin üzerinde ilerliyor. Gerçek oyuncu hızı ve kamera ile adım kayması ayrıca değerlendirilmeli. Şapka katlarının birleşimi ve yüz parçalarının yakın plan geçişleri, konseptle birebir uyum açısından görsel incelemeye açık. Donanım FPS profili bu görsel revizyona dahil değildi.

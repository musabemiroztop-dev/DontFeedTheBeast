# Aşama 8 · Şef ilk görsel kabulü

[Güncel Revizyon 5E ölçümleri](Revision5E/README.md) · [Revizyon 5D](Revision5D/README.md) · [Revizyon 5A görselleri](Revision5/README.md) · [Revizyon 4](Revision4/README.md) · [Revizyon 3](Revision3/README.md) · [Revizyon 2](Revision2/README.md)

Bu teslim, onaylanan ikinci Şef tasarımını 60 kg nötr model, tek rig, Idle/Walk ve izole Unity önizlemesi olarak sunar. Sanat yönü [onaylı FINAL v3 çizimine](../../VisualReferences/Stage8_Final/References/01_Chef_Final_APPROVED.png) dayanır.

## Görsel kanıt

- Blender 5.3.0, 60 kg [üç çeyrek](60-character.png), [ön](60-front.png), [yan](60-side.png) ve [arka](60-back.png).
- Blender 20, 40, 60, 80, 120, 220, 320 ve 500 kg [kilo kontrol panosu](weights-20-500.png).
- Unity URP [canlı izometrik Game View](unity-game-view.png), [sahne kamerası](unity-isometric.png) ve [Idle/Walk örnek kareleri](unity-idle-walk.png). Her klip dört ayrı pozda örneklendi.

## Kaynak ve önizleme

- Blender kaynağı [Chef.blend](../../../ArtSource/Characters/Chef/Chef.blend). Düzenlenebilir model, 16 kemikli rig, iki shape key, stüdyo kamerası ve Idle/Walk action’ları içerir.
- Unity [Chef.fbx](../../../Assets/_Game/Art/Characters/Chef/Chef.fbx), URP materyal varlığı ve Generic Animator Controller ile içe aktarılır. [ChefPreview.prefab](../../../Assets/_Game/Prefabs/Characters/ChefPreview.prefab) yalnızca [ChefArtPreview.unity](../../../Assets/_Game/Scenes/Tests/ChefArtPreview.unity) sahnesinde kullanılır.
- Sahnede başlangıç Idle’dır. Inspector’da Chef Weight Visual üzerinden ağırlık ayarlanabilir. Play Mode sırasında Animator penceresindeki Walk parametresi döngüyü açar.
- Unity tarafında mevcut kilo eğrisi 60 kg’da nötr kalır. Ayrı kilo prefabları yerine aynı iskelet üzerindeki bütün meshler WeightLoss ve WeightGain ile birlikte değişir.

## Çalıştırılan kontroller

| Ortam | Sonuç |
| --- | --- |
| Blender | 6 skinli mesh, 16 kemik, 44.616 üçgen, meshler toplamında 23 materyal yuvası. Maksimum vertex ağırlık toplamı hatası 3 × 10⁻⁸. |
| Blender Walk | 33 karede en düşük destek tabanı zeminden yaklaşık 1 cm yukarıda ölçüldü. Sahne zeminindeki bu küçük açıklık ve hareket halinde ayak kayması görsel kabulden sonra ayarlanabilir. |
| Unity 6000.3.29f1 | Model içe aktarımı, Editor script derlemesi, Generic avatar, URP materyalleri ve 2,50 m şapka dahil model boyu doğrulandı. |
| Unity EditMode | 2/2. FBX rig ve klipleri, blend shape sürekliliği ve ölçülen taban yüksekliğinin kilo değişiminde korunması. |
| Unity PlayMode | 1/1. İzole sahnede Idle → Walk geçişi, uyluk kemiğinin değişmesi, animasyon devam ederken 220 kg deformasyonu ve beklenmeyen Console mesajı kontrolü. |
| .NET / Windows Player | Bu izole görsel teslim için yeniden çalıştırılmadı. |

Unity’de 60 kg nötr mesh sınırları 1,360 × 2,504 × 0,839 m ölçüldü. Genişlik 20 kg’da 1,215 m, 500 kg’da 1,690 m ve 1000 kg’da 1,767 m. 40 kg eşiğinin iki yanı test edildi. Ağırlık örnekleri ve Unity kamera kareleri aynı kaynak asset’ten alındı.

## Görsel kabulde açık noktalar

Şapka kıvrımları, yüz parçalarının geçişleri ve omuz gölgeleri ikinci bir sanat düzeltmesi alabilir. Durağan kilo kontrolleri ve örnek Walk kareleri incelendi. Yüksek kiloda bütün Walk karelerinin kıyafet kesişimi ve oyun hızıyla eşleştirilmiş adım kayması sonraki çalışma kapsamındadır. Game View yakalaması sırasında Unity Editor Search indekslemesi bir ArgumentOutOfRangeException kaydetti. Hedefli PlayMode sahnesi beklenmeyen Console mesajı üretmedi. Gerçek oynanış donanımında FPS veya GPU profili alınmadı. Run bu kontrolde yer almıyor. Gameplay, MainMenu, yayın ve diğer Aşama 8 varlıkları proje sahibinin ilk Şef görsel kabulünü bekliyor.

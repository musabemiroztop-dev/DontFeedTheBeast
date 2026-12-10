# Aşama 8B · Lokmacı

Şef entegrasyonu PR #30 ile ana dala alındı. 8B, `7752fa0` üzerinden `feature/stage-8b-lokmaci` dalında geliştirildi. [Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [Onaylı Lokmacı referansı](../../VisualReferences/Stage8_Final/References/03_Lokmaci_Hybrid_APPROVED.png)

## Model ve oyun bağlantısı

- Blender kaynağı mor gövde, turkuaz omuz ve kulaklar, krem karın, altın boynuzlar, kırmızı arena kuşağı, turuncu tepelik ve kuyruk içeriyor. Tek model ve 10 kemikli rig, sekiz Blender eylemiyle FBX'e aktarıldı. [Blender kaynağı](../../../ArtSource/Characters/Lokmaci/Lokmaci.blend) · [Üretim betiği](../../../ArtSource/Characters/Lokmaci/build_lokmaci.py)
- Mevcut düşman prefabı normal Gameplay'de Animator'lı modeli yüklüyor. Geçici düşman görseli pasif. Idle ve Walk ölçülen düşman hareketini izliyor. Q-Learning'in seçtiği A1 tek kol fırlatmayı, A2 iki kollu bomba hazırlığını, A3 hazırlık ve aktif hücumu tetikliyor. Hit ve Death mevcut hasar akışını dinliyor.
- Ölümde hasar alabilen düşman anında kaldırılıyor. Collider içermeyen ölüm görseli kısa süre daha oynuyor ve tur sıfırlanınca temizleniyor. Hazırlık, hasar kutuları, AttackID, ödül ve yeniden doğma zamanları oyun mantığında kalıyor. 54 durum ve 162 Q değeri sözleşmesi mevcut modelde korunuyor.

## Kabul

Unity 6000.3.29f1 EditMode **1/1** geçti. Hedefli PlayMode'da **26 geçti, 0 başarısız, 1 koşullu atlama**. Atlanan test isteğe bağlı `DFTB_STAGE6_LEARNING_EVIDENCE` koşusuydu. A1/A2/A3, saldırı sonucu başına tek öğrenme güncellemesi, Hit, Death, yeniden doğma, duraklatma, reset ve profil başlangıcı doğrulandı. Üç kişisel AI dosyası ve paketlenmiş temel profil SHA-256 kontrolünde **4/4** eşleşti. [EditMode](edit-unity.xml) · [PlayMode](play-unity.xml)

Normal Gameplay kamerasından üç saldırı kaydedildi. Model, ders teslimi için sade yüz hareketleri ve parçalı uzuv geçişleri kullanıyor. Test edilen akışlarda kritik oynanış sorunu görülmedi. İlk paket içe aktarımında URP'nin isteğe bağlı SurfaceCacheGI shader yolunda bir hata kayda geçti. Ayrı EditMode ve PlayMode loglarında hata tekrarlanmadı. [A1 fırlatma](a1-throw.png) · [A2 bomba uyarısı](a2-bomb.png) · [A3 aktif hücum](a3-charge.png)

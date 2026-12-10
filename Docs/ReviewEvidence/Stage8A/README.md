# Aşama 8A · Şefin Gameplay entegrasyonu

**Teknik kabul tamamlandı.** Kalıcı Şef bağlantısı ve ders sürümü kabulü taslak PR'da ekip incelemesine açık.

Musab, mevcut Şef'in kalıcı entegrasyonunu ve ders teslimi kozmetik standardını onayladı. 100 mm yatay ve 30 mm düşey IK eşikleri teknik kayıtlarda duruyor. Ekip, oynanışı engellemeyen ayak kayması, sprint, dönüş, frenleme ve kıyafet kusurlarını ders sürümü için kabul etti. [Issue #27 onayı](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581189628)

- `Player.prefab`, mevcut ChefPreview'u tek aktif görsel olarak iç içe prefab olarak kullanıyor. Eski placeholder görseli devre dışı. `ChefWeightVisual`, `ChefPlayerAnimation` ve 5F `ChefFootPlacement` çalışıyor. Animator root motion kapalı. Şef'in yerel düşey konumu kapsülün mevcut skin width değerine göre ayarlandı.
- `Gameplay.unity`, Şef animasyon sürücüsünü sahnenin mevcut `FoodSpawnDirector` örneğine bağlıyor. Eat, yemek ödülü kaydedildikten sonra yayımlanan olayı dinliyor. Oyuncu kaynakları, hasar, hareket, yetenekler ve AI mevcut bileşenlerin denetiminde.
- Görsel kilo başlangıcı 60 kg. Minimum 10 kg. 500 ve 2.000 kg uygulanan oyunda şekil değişimiyle temsil ediliyor. Oyuncu ve görsel kökün ölçeği sabit.

Unity 6000.3.29f1 hedefli EditMode **9/9** ve PlayMode **53/53** geçti. Başarısız ve atlanan test yok. Menüden her iki AI profiliyle tur açılışında tek aktif Şef doğrulandı. Kalıcı Şef üzerinde Idle, Walk, Sprint, Eat, Dodge, ShoulderBash, BellySlam, Shockwave, Hit ve Death durumları gerçek oyun olaylarıyla çalıştı. Ağır form hareketi, tek yemek ödülü, hasar, ölüm, duraklatma ve turu yeniden başlatma kontrolleri geçti. Üç kişisel AI kaydı ve paketlenmiş temel profil için SHA-256 eşleşti. [EditMode](integration-edit.xml) · [PlayMode](integration-play.xml)

Normal Gameplay kamerası kalıcı oyuncu prefabını üç kiloda gösteriyor. Görüntüler Unity Editor testinden alındı. [60 kg](chef-60kg.png) · [500 kg](chef-500kg.png) · [2.000 kg yürüyüş](chef-2000kg-walk.png)

Önceki karşılaştırma düzeneği için ayrı Gameplay gait testi **1/1** geçti. Yerel materyal, URP ve ProjectSettings farkları başlangıç kaydıyla eşleşti. [Gait testi](integration-gait.xml)

Fiziksel Windows Escape/Pause kontrolü ve ayrıntılı donanım profili nihai yayın doğrulamasında açık. [Taslak PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

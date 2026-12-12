# Aşama 8E · Bütünleşik kabul

Devir belgeleri PR #34 ile `81ff63f` üzerinden main'e birleşti. 8E testleri bu tabandaki normal Gameplay ve MainMenu sahnelerini kullanır. [Devir](../../STAGE8_HANDOFF.md) · [PR #34](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/34)

| Kontrol | Kanıt |
| --- | --- |
| Şefin 10 animasyonu | Kalıcı Player prefabında Idle, Walk, Sprint, Eat, Dodge, üç yetenek, Hit ve Death. Yemek ödülü tek sefer yazılır ve kilo görsele yansır. |
| Lokmacı'nın 8 animasyonu | Kalıcı düşman prefabında Idle, Walk, Throw, Bomb, ChargeReady, Charge, Hit, Death ve yeniden doğma. |
| Saldırı ve ses fazları | A1 fırlatma sesi mermi çıkışında, A2 patlama sesi uyarıdan sonra, A3 hücum sesi aktif hitbox sırasında. İsabet sonucu aynı AttackID'yi çözer ve eğitim sayacı bir kez artar. |
| 20 efekt ve müzik | Şef, Lokmacı, hareket, menü ve sonuç efektlerinin gerçek olayları. Festival Arenası döngü, kanal ayrımı ve pause/resume. Menüde SFX kapalıyken çıkış sinyali ölçümü. |
| Tur ve tekil bileşenler | Menüden açılış, restart ve menüye dönüş. Şef ve Lokmacı için tek model/Animator, ilgili sahnede tek AudioListener ve sahneler arasında tek döngülü müzik kaynağı. |
| AI kayıt güvenliği | Oyun ve test dizinleri ayrılır. Profil dosyaları ve paketli temel model test öncesi ve sonrası SHA-256 ile karşılaştırılır. |

8C ve 8D'nin Windows işitsel kabulü Musab'ın önceki dinlemesine dayanır. 8E otomatik olay ve AudioListener çıkış kontrollerini kullanır. Yeni kullanıcı dinlemesi veya Windows yayın derlemesi yapılmadı. [Korunan dinleme kaydı](../Stage8D/ListeningReview.md)

## Teknik sonuç

- Unity 6000.3.29f1 EditMode 42/42 geçti. Birleşik PlayMode koşusunda 34 geçti, 1 başarısız ve 2 koşullu atlama vardı. Başarısız Şef klip testi, daha önce ses sistemi açıldıktan sonra boş test sahnesinde yayımlanan Unity bilgilendirme mesajına takıldı. Klip testi bu mesaja bağlı kontrolden ayrıldı. Animator, klip, taban ve Unity hata kontrolleri sürüyor. Şef grubu ve öncesindeki AI checkpoint testi hedefli tekrarda 5/5 geçti. İki koşu birlikte 35 ayrı PlayMode kontrolünü doğruladı. [EditMode XML](edit-unity.xml) · [İlk PlayMode XML](play-unity.xml) · [Hedefli tekrar XML](chef-retest-unity.xml)
- Atlanan koşular, varsayılan kayıt yoluna yazan özel denetim ile açık etkinleştirme gerektiren Aşama 6 öğrenme deneyiydi. Üç kişisel AI dosyası ve paketli temel profil SHA-256 değerleri eşleşti. Normal turda kritik entegrasyon hatası gözlenmedi. Değişiklikler test ve kabul kayıtlarında.

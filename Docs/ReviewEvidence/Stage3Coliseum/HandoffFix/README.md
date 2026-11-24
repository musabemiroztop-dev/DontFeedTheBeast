# Aşama 3 devir düzeltmesi

- [Tribün karşılaştırması](tribun-once-sonra.jpg) aynı oyuncu konumlarını ve kiloları `594a1b6` ile düzeltilmiş sürümde, Gameplay kamerasının 960 × 540 çıktısında gösterir. Yemeklerin konumları her turda rastgele seçilir.
- [Game View turu](game-view-turu.jpg) Unity 6000.3.29f1'deki gerçek Gameplay görünümüdür. Açılış ve geçiş, dört duvar, dört köşe, ana kapı, güneybatıda 60/80/320/2.000 kg ve yemekler kaydedildi. Sabit örnekler için oyuncu Play Mode'da ilgili noktalara yerleştirildi. Yaklaşma ve geri çekilme karelerinde gerçek Input System yürüyüş ve sprint girdileri kullanıldı.

Eski sürümde batı ve güney duvarları ile kuzeybatı/güneydoğu köşelerinde iki, güneybatıda bir tribün grubunun teras ve seyirci render'ı birlikte kapandı. Düzeltmede kamera kenarlarda daha dik açıya geçerek oynanabilir alanın üzerinde kalıyor. Kadraja giren tribün ve seyirci bölümleri açık kaldı. Otomatik test, dört kilo örneğinin her birinde dokuz konumda kamera yakın düzlemini ve şefin kadrajını doğruladı.

Canlı turda yaklaşma ve geri çekilmede ciddi takılma görünmedi. Bu gözlem tek editör oturumuyla sınırlıdır. Unity Console 0 hata ve 0 uyarı gösterdi. İlk sürümde görülen zemin varlığı adı uyarısı aynı GUID ile yapılan yeniden içe aktarmada tekrarlanmadı.

Unity EditMode 25/25, proje PlayMode 43/43 ve yerel .NET Release 47/47 geçti. Karşılaştırma karelerini alan geçici PlayMode testi ayrıca geçti.

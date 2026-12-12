# Aşama 8C · Oyun ses efektleri

[Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [Ses kaynakları ve lisans](Credits.md)

| Alan | Sesler | Tetikleyici |
| --- | --- | --- |
| Şef | Yürüyüş, sprint | Kapsülün gerçek yatay hareketi, zemin teması ve hareket türü. Adımlar mesafe ve zamanla aralıklanır, hareket bittiğinde kanal durur. |
| Şef | Yeme, kaçınma, Omuz Atışı, Belly Slam, Shockwave | Kabul edilen yemek, kaçınma ve yetenek olayları. Ses Animator karışımından bağımsız olarak ilgili olayda istenir. |
| Şef | Hasar, ölüm | Sağlık azalışı ve ölüm olayı. Ölüm sesi sonuç geçişi sırasında tamamlanabilir. |
| Lokmacı | A1 fırlatma ve çarpma | Mermi fırlatma aşaması ve mevcut çarpışma sorgusunun oyuncu veya engel teması. |
| Lokmacı | A2 uyarı ve patlama | 1,60 sn hazırlık ve mevcut bomba patlama aşaması. |
| Lokmacı | A3 uyarı, hücum ve isabet | 0,85 sn hazırlık, aktif hücum ve kabul edilen oyuncu isabeti. |
| Lokmacı | Hasar, ölüm | Düşman canı düştüğünde veya sıfırlandığında. |
| Arayüz | Menü, duraklama, sonuç | Mevcut butonlar ve sonuç ekranı olayı. |

Dört kaynak tek bir kalıcı ses yöneticisinde tutulur. Sahne değişikliğinde oyun, adım ve uyarı kanalları temizlenir. Mevcut Genel ayarı AudioListener üzerinden, Efekt ayarı kanal kazancı üzerinden çalışır. Oyun ve uyarılar duraklamada donar. Menü ve sonuç sesleri duraklama sırasında oynayabilir. Saldırının uyarı kanalı iptalde veya saldırı başladığında kapatılır.

20 klip toplam 475.120 bayt. Çevrimdışı, özgün üretim betiği için Credits belgesine bakın. Hasar, hitbox ve AttackID kararları mevcut oyun kodunda kalır.


## Teknik doğrulama

- Unity 6000.3.29f1 PlayMode 18/18, atlama yok. Gerçek Gameplay'de Şef eylemleri, Lokmacı A1/A2/A3 evreleri ve seslerinin sırası, tek hasar ve AttackID başına tek öğrenme, arayüz, duraklatma/sürdürme, yeniden başlatma ve ana menüye dönüş kontrol edildi. Genel/Efekt sıfır, dört kaynak ve duraklamadan bağımsız arayüz kanalı ayrı test edildi.
- Unity hedefli EditMode 4/4. .NET Release 82/82. Python gait 7/7.
- İşitsel durum **COMPLETED**. Musab son Windows denemesinde Şef ve Lokmacı efektlerini, yemek, yürüme ve koşma seslerini kabul etti. [Son kullanıcı dinleme kaydı](../Stage8D/ListeningReview.md).
- Kişisel AI profillerinin, yedeklerinin ve kilit dosyalarının altı SHA-256 değeri testlerden önce ve sonra eşleşti. Paketli Q modeli değişiklik kapsamı dışında kaldı.

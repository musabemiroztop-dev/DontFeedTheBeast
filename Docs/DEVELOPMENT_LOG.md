# Geliştirme günlüğü

## 21 Kasım 2026 · Aşama 0

- Ders GDD v1.0 ilk oynanabilir sürümün kapsamını belirler. Tam oyun GDD v1.2 aynı projenin ilerideki tasarım referansıdır.
- Windows masaüstü hedefi için Unity 6.3 LTS ve Universal 3D şablonu seçildi. Kesin Editör sürümü `ProjectSettings/ProjectVersion.txt` üzerinden paylaşılır.
- GitHub’da özel repo ve başlangıç README commit’i oluşturuldu. Unity kurulumu ve ekip altyapısı ayrı `setup/unity-project` dalından incelenir. Teslimde repo herkese açılmalıdır.
- İkinci üyenin katılımı kendi GitHub hesabıyla daha sonra yapılır. Sahne entegrasyonu, ilgili Issue’nun o anki sahibine aittir.
- İlk Actions iş akışı lisans sırrı gerektirmeyen .NET testlerini çalıştırır. Varlık, sahne ve PlayMode kontrolleri Unity Test Runner’da doğrulanır. Barındırılan Unity CI lisansı sağlandığında ayrıca değerlendirilir.

- Hub'da oluşturulan proje Unity 6000.3.29f1 ile açıldı. `SampleScene` yüklendi. URP 17.3.0, yeni Input System, Force Text ve Visible Meta Files doğrulandı.
- Şablonun isteğe bağlı Unity AI Assistant paketi Package Manager ile çıkarıldı. Proje yerel olarak oluşturuldu.
- Yerel .NET 2/2, Unity EditMode 2/2 ve PlayMode 1/1 geçti. Unity testleri aynı kaynakların geçici, başsız test kopyasında çalıştırıldı.

## GitHub Issues için P0 sırası

| Sıra | Issue | Kabul ölçütü |
|---|---|---|
| 1 | Oyuncu hareketi, izometrik kamera ve oyun saati | Hareket, sprint, kaçınma ve kamera çalışır. Saat duraklatma testini geçer. |
| 2 | Oyuncu kaynakları, yetenekler ve HUD | Kilo, açlık, enerji, beş kalp ve yetenek eşikleri GDD’ye göre çalışır. HUD değişimleri gösterir. |
| 3 | Arena ve yedi yemek | Yedi doğru tanım, güvenli spawn/despawn ve aynı yemeğe tek ödül. |
| 4 | Q-Learning ve saldırı kaydı | 54 durum, üç eylem, 162 Q değeri, model seçimi ve AttackID başına tek sonuç. Saf C# testleri CI’da çalışır. |
| 5 | Lokmacı ve üç saldırı | A1 mermi, A2 alan bombası, A3 hasarlı hitbox. Üçünün de uyarısı, hasarı ve öğrenme bağlantısı PlayMode’da doğrulanır. |
| 6 | AI profilleri ve öğrenme kanıtı | Sıfır ve ön eğitimli girişler, ayrı kalıcı kayıtlar, korunmuş temel model ve gözlemlenebilir güncellemeler. |
| 7 | Ana menü, pause ve sonuç | İki AI girişi çalışır. Pause süreleri dondurur. Oyun sonu, skor, tekrar deneme ve menüye dönüş doğrulanır. |
| 8 | Animasyon, olay sesleri ve müzik | Oyuncu ve Lokmacı animasyonları, üç ayrı saldırı SFX’i, yeme/hasar/yetenek sesleri ve döngüsel BGM doğrulanır. |
| 9 | Teslim kontrolü ve yayın | Windows smoke testi, herkese açık repo ve build, 2–5 dk video, README’de iki ekran görüntüsü, LinkedIn ve iki ayrı Ekampüs gönderimi. |

P0 tamamlanıp testleri geçene kadar P1 ve tam oyun özellikleri bekler. Issue’lar bu tablodan açılabilir ve bağımlılıklar tamamlandıkça ekip üyeleri tarafından üstlenilir.

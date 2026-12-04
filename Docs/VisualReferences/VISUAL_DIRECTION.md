# DON'T FEED THE BEAST görsel yönü

[Stage8_Final](Stage8_Final/README_FIRST.md), Aşama 8 ve sonrası için **tek güncel ve yetkili sanat referansıdır**. [Sanat ve ses rehberi](Stage8_Final/ART_DIRECTION_AND_AUDIO_BIBLE.md) ve [arayüz ve performans eki](Stage8_Final/UI_PERFORMANCE_SUPPLEMENT.md) görsellerin kullanımını ve son revizyonları açıklar. Sıcak renkler, komik oranlar ve izometrik kameradan okunabilen siluetler stilize festival kimliğini kurar.

| Referans | Onay ve kullanım |
| --- | --- |
| [Şef](Stage8_Final/References/01_Chef_Final_APPROVED.png) | Kullanıcının iki seçenek arasından onayladığı ikinci konsept. Kırmızı kıyafet, beyaz şapka ve kilo arttıkça değişen siluet. |
| [Lokmacı](Stage8_Final/References/03_Lokmaci_Hybrid_APPROVED.png) | Onaylı hibrit. Metinsel son revizyonlar görsele göre önceliklidir. Güçlü omuzlar ve kollar, hibrit yüz, küçük kulaklar, baskın mor ve yanlarda turkuaz. Lokmacı oyun kamerasından Şef'ten ayırt edilebilmeli. |
| [Kolezyum](Stage8_Final/References/04_Coliseum_APPROVED.png) | Onaylı arena. Oynanabilir zeminin boyutu ve geçişleri oyun dengesine göre belirlenir. |
| [Animasyon ve VFX](Stage8_Final/References/05_Animation_VFX_APPROVED.png) | Onaylı sanat dili. Tehlike alanları, saldırı uyarıları ve isabet anları oyun kamerasından okunabilmeli. |
| [Yemek stili](Stage8_Final/References/06_Food_Style_ONLY_VALUES_INVALID.png) | **Yalnız görsel referans. Görseldeki sayılar geçersizdir.** Değerler [Ders GDD v1.0 §7.1](../Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md#71-gerçek-fooddefinition-veri-kümesi) ve [yemek değerleri tablosunda](Stage8_Final/FOOD_VALUES_GDD.csv) bulunur. Oyun içi değerler `FoodDefinition` üzerinden okunur. |
| [Menü ve HUD](Stage8_Final/References/07_UI_UX_Menu_HUD_APPROVED.png) | Onaylı menü ve HUD görünümü. Kaynaklar, sayaçlar ve yetenek durumları canlı oyun verilerini yansıtır. |

## Geçerli oyun kuralları

Mekanik değerleri, yetenek eşiklerini ve yemek listesini [Ders GDD v1.0](../Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md) belirler. [Tam Oyun GDD v1.2](../Dont_Feed_The_Beast_GDD_Tam_Oyun_v1_2_Gonderime_Hazir.md) gelecekteki genişleme için referanstır. Aşama kapsamını ve başlangıç koşullarını [ortak görev sırası](../SHARED_TASK_QUEUE.md) belirler.

Gövde oranları kilo değiştikçe ayarlanabilir, kesintisiz bir eğriyle güncellenir. 10–39, 40–79 ve 80+ kg üç belirgin genel formu tarif eder. Aynı aralıktaki 16, 26 ve 36 kg görünümleri de sırasıyla dolgunlaşır. 60, 80, 120, 220 ve 320 kg boyunca hacim artar. 500 ve 1.000 kg sonrasında büyüme azalan hızla sürer. Görsel oranlar oyuncu kökünden ve `CharacterController` boyutundan ayrı yönetilir. Ayakların zeminle teması, hareket, duvar çarpışmaları ve kamera kadrajı yüksek kilolarda da korunur.

HUD sol üstte kilo, açlık, enerji ve beş ayrı kalbi, sağ üstte skor ve hayatta kalma süresini gösterir. Alt sıradaki Sol Tık, Q, E ve Space kartları hazır, bekleme süresi, yetersiz enerji ve kilitli durumlarını ayırt eder. Kilitli kart gerekli kiloyu gösterir. Başlangıç 60 kg, 20 açlık, 100 enerji ve beş kalptir. Belly Slam 40 kg'da açılır ve 37 kg altına düşerse kapanır. Shockwave 80 kg'da açılır ve 77 kg altına düşerse kapanır. Kilo, açlık, enerji ve kalpler `PlayerStats` üzerinden, süre `GameClock` üzerinden okunur. Yazı ve durum göstergeleri farklı ekran çözünürlüklerinde okunaklı kalır.

Omuz Atışı için kısa, öne yönelen darbe izi, Belly Slam için göbek hizasında belirgin vuruş, Shockwave için merkezden dışarı açılan halka ve Kaçınma için kısa hareket izi kullanılır. Efektlerin biçimi ve süresi, etki alanını ve hareketi okunaklı tutar. Yedi P0 yiyeceği tanınabilir, sadeleştirilmiş 3B modellerdir. Yiyeceklerin göz, ağız, kol ve bacak gibi karakter özellikleri bulunmaz.

Önceki sekiz konsept, Aşama 2B, 3 ve 5'in tarihsel referansları olarak [Git geçmişinden](https://github.com/musabemiroztop-dev/DontFeedTheBeast/tree/e2a4b54e564e36d7b982056ea82901d29b672553/Docs/VisualReferences) erişilebilir.

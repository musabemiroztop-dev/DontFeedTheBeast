# DON'T FEED THE BEAST görsel yönü

Canlı ve sıcak renkler, komik oranlar ve izometrik kameradan okunabilen siluetler, stilize 3D çizgi film görünümünü kurar. Yemek yarışmasının neşesi oyuncunun kostümüne, HUD'a ve saldırı efektlerine yansır. Bu PNG'ler konsept görselidir. Oynanabilir varlıklar için ayrıca 3D model, malzeme ve gerektiğinde animasyon hazırlanır.

Mekanik değerler, yetenek eşikleri ve yemek listesi [Ders GDD v1.0](../Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md) üzerinden uygulanır. [Tam Oyun GDD v1.2](../Dont_Feed_The_Beast_GDD_Tam_Oyun_v1_2_Gonderime_Hazir.md) gelecekteki genişlemeyi, [ortak görev sırası](../SHARED_TASK_QUEUE.md) her çalışmanın aşamasını belirler.

## Aşama 2B · Oyuncu, HUD ve yetenek efektleri

| Referans | Uygulama |
| --- | --- |
| [01 · Oyuncu ana tasarımı](Asama_2B/01_Oyuncu_Ana_Tasarim.png) | Kırmızı kıyafetli, beyaz şapkalı şef oyuncunun ana siluetidir. İlk Unity prototipi bu silueti basit geometrilerle kurar. |
| [02 · Sürekli kilo değişimi](Asama_2B/02_Oyuncu_Surekli_Kilo_Degisimi.png) | Görseli gövde, göbek, kol ve bacak oranları için kullan. Ana kostümü 01'den al. |
| [03 · HUD konsepti](Asama_2B/03_HUD_Konsept.png) | Renkleri, bilgi sırasını ve ekran yerleşimini örnek al. Kaynak ve yetenek durumlarını oyunun canlı verilerinden göster. |
| [04 · Yetenek efektleri](Asama_2B/04_Yetenek_Efektleri.png) | Omuz Atışı için kısa, öne yönelen darbe izi, Belly Slam için göbek hizasında belirgin vuruş, Shockwave için merkezden dışarı açılan halka ve Kaçınma için kısa hareket izi kullan. Efektlerin şekli ve süresi, oyuncunun etki alanını ve hareketini okumayı kolaylaştırsın. |

Gövde oranları kilo değiştikçe ayarlanabilir, kesintisiz bir eğriyle güncellenir. 10–39, 40–79 ve 80+ kg üç belirgin genel formu tarif eder. Aynı aralıktaki 16, 26 ve 36 kg görünümleri de sırasıyla dolgunlaşır. 60, 80, 120, 220 ve 320 kg boyunca hacim artar. 500 ve 1.000 kg sonrasında büyüme azalan hızla sürer. Görsel oranlar oyuncu kökünden ve `CharacterController` boyutundan ayrı yönetilir. Ayakların zeminle teması, hareket, duvar çarpışmaları ve kamera kadrajı yüksek kilolarda da korunur.

HUD sol üstte kilo, açlık, enerji ve beş ayrı kalbi, sağ üstte skor ve hayatta kalma süresini gösterir. Alt sıradaki Sol Tık, Q, E ve Space kartları hazır, bekleme süresi, yetersiz enerji ve kilitli durumlarını ayırt eder. Kilitli kart gerekli kiloyu gösterir. Başlangıç 60 kg, 20 açlık, 100 enerji ve beş kalptir. Belly Slam 40 kg'da açılır ve 37 kg altına düşerse kapanır. Shockwave 80 kg'da açılır ve 77 kg altına düşerse kapanır. Kilo, açlık, enerji ve kalpler `PlayerStats` üzerinden, süre `GameClock` üzerinden okunur. Yazı ve durum göstergeleri farklı ekran çözünürlüklerinde okunaklı kalır.

## Aşama 3 · Arena ve yemekler

| Referans | Aşama 3'te kullanım |
| --- | --- |
| [05 · Gladyatör stadyumu](Asama_3/05_Arena_Gladyator_Stadyumu.png) | Dev kolezyum mimarisi, kat kat tribünler ve oyunu izleyen seyirciler. Oynanabilir zeminin boyutu ve geçişleri oyun dengesine göre belirlenir. |
| [06 · Yarışma atmosferi](Asama_3/06_Arena_Yarisma_Atmosferi.png) | Dev ekranlar, bayraklar, ışıklar ve yemek temalı yarışma dekoru. |
| [07 · Yemek modellerinin tarzı](Asama_3/07_Yemek_Modelleri_Tarz.png) | Gerçek yiyeceklerin tanınabilir, oyun için sadeleştirilmiş 3D modelleri. Yiyecekler göz, ağız, kol ve bacak gibi karakter özellikleri taşımaz. |

Aşama 2B mevcut test arenasını kullanır. Stadyum ve yedi yemek modeli Aşama 3 kapsamındadır. P0 listesi Ekmek, Salata, Mercimek Çorbası, Hamburger, Pizza, Adana Kebap ve İskender Kebap'tan oluşur.

## Aşama 5 · Lokmacı

[08 · Lokmacı konsepti](Asama_5/08_Lokmaci_Ayristirilmis_Konsept.png) ayrı bir düşman tasarımına başlangıç sağlar. Lokmacı oyun kamerasından yüzü, gövde oranları, silueti ve kostümüyle oyuncudan ayırt edilebilmeli. Aşama 5 öncesinde görünümü ve üç saldırının görsel uyarıları yeniden değerlendirilecek.

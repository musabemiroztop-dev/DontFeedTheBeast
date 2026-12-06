# Şef Revizyon 5D · Gameplay ayak kayması analizi

**En büyük kayma 60 kg düz yürüyüşte 4,54 m.** 1,35× kadans bu tepeyi 3,27 m’ye düşürdü, ancak medyan 2,48 m’den yalnız 2,42 m’ye indi. Dönüş girişinde en büyük kayma dört kiloda da yükseldi. Veriler, kadans artışının tek başına ayak basışını düzeltmediğini gösteriyor.

## Kaynak ve tekrar üretim

Analiz, 5C’de gerçek `Gameplay.unity` sahnesinde test sırasında bağlanan ChefPreview ile kaydedilen iki CSV’yi kullanır. 1× koşusu başsız Editor PlayMode, 1,35× koşusu grafik aygıtı olan Editor PlayMode penceresinde çalıştı. Her varyantta ağırlık başına bir koşu var. Unit test ve çıktı doğrulaması bu analiz sırasında tekrar yapıldı. Unity yeniden çalıştırılmadı.

| Girdi | Satır | SHA-256 |
|---|---:|---|
| `baseline-frames.csv` | 4.626 | `28966daed295153e2f939822426e24e7b92140adfa7041214dfc55375fde73b3` |
| `cadence_probe-frames.csv` | 3.506 | `525979f13806449a50087c671ace04a965fe56fe9aa43e65cf070624c37175b3` |
| 5C `gait-summary.csv` | 80 | `80a2a401acb0686029cff3382ae48b75a4c372bf8fafbb1cd053d3f889cd435d` |

Mevcut 5C özetleyicisi aynı SHA-256 değerini tekrar üretti ve 7/7 regresyon testi geçti. Ham CSV’ler `DFTB-Chef5C-TestRunner` ölçüm klasöründe. Aşağıdaki komut için Python 3 ve PNG üretiminde Matplotlib gerekir. `--csv-only` ile standart kütüphane yeterli.

```text
python -B Docs/ReviewEvidence/Stage8Chef/Revision5D/gait-analysis.py <baseline-frames.csv> <cadence_probe-frames.csv>
```

[Faz ve ayak bazında 192 satır](gait-comparison.csv) · [Analiz betiği](gait-analysis.py) · [Kilo karşılaştırması](weight-comparison.png) · [Fazlara göre p95](foot-slip-analysis.png)

## Yöntem ve sınırlar

- Hızlanma, `walk` komutunun ilk 350 ms’si. Düz yürüyüş kalan bölüm. Yavaşlama, mevcut hız ölçeği %65’e indirildikten sonraki ilk 350 ms. Düşük hızda yürüyüş kalan bölüm. 90° dönüş ölçüsü `turn` komutunun ilk 250 ms’sini kullanır. Örneklenen açı değişimi yaklaşık 82–90°. Duruşta Walk kalan kısmı ile Animator geçişi ayrı ölçülür. Faz sınırları her komutun ilk kaydedilen oyun saatine göre hesaplanır.
- Bir örnek için `controller_grounded`, `floor_hit` ve `contact` birlikte 1 olmalıdır. Birleşik bayrak ayrıca taban ile zemin arasındaki ±25 mm aralığına bağlıdır. İki bağımsız sinyal bütün 8.132 ayak satırında 1 iken, birleşik temas yalnız 3.238 ve 2.447 satırda 1’di. Diğer **2.447 satır** temasa katılmadı. Bu kural zemin yakınlığını ölçer. Ayak yükü verilmediği için yakın zeminde salınan bir ayağı kesin olarak ayıramaz.
- Pencere, aynı ayağın en az üç geçerli örneğinden oluşur. 50 ms üzerindeki gerçek zaman boşluğu, temas kaybı, faz sınırı veya animasyon durum sınıfı değişimi pencereyi keser. Normal tablolarda yalnız kararlı Walk alınır. Duruş blend’i ayrı tutulur. Kısa ve boş pencereler sıfır kayma olarak yazılmaz.
- Kayma, dünya XZ düzleminde taban işaretinin pencere başlangıcından en büyük uzaklığıdır. Medyan, p95 ve p99 pencere başına bu değerlerin doğrusal enterpolasyonudur. Sol ve sağ ayak önce ayrı işlenir ve sonra pencereler birleştirilir. Ayak kemiği XZ gezintisi ayrıca CSV’ye yazılır. Çoğu fazda yalnız 1–4 pencere var. Yüksek yüzdelikler bu koşuların betimleyici özeti.
- Pencere uçlarında tabanın dünya yer değiştirmesi üçe ayrılır. Ölçülen kök ötelemesi, ilk taban ofsetinin ölçülen yaw ile süpürülmesi ve eklem hareketinin kalanı. Son iki terimin kök ilerleme eksenine izdüşümü geri stroku gövde dönüşünden ayırır. Negatif geri strok ayağın kök yönünde ilerlediğini gösterir. İzdüşüm için en az 2 cm kök ilerlemesi aranır.
- Düz yürüyüşte tipik gerçek kayıt aralığı 1× için yaklaşık 8,5 ms, 1,35× için 10,3–11,1 ms. 60 kg kadans başlangıcındaki 129 ms boşluk pencereyi böldü. Render ve örnekleme farkı nedeniyle iki kayıt, kadansın tek değişken olduğu kontrollü bir deney sayılmaz. FPS ve donanım performansı ölçülmedi.

## Dört ağırlık

Tabloda 1× → 1,35×, metre. Yüzdelikler iki ayağın temas pencerelerinden hesaplandı.

| Kilo | Düz medyan | Düz p95 | Düz p99 | Düz en büyük | Medyan / tepe azalışı |
|---:|---:|---:|---:|---:|---:|
| 60 | 2,48 → 2,42 | 4,34 → 3,26 | 4,50 → 3,27 | 4,54 → 3,27 | %2,3 / %28,1 |
| 500 | 1,35 → 1,22 | 2,32 → 1,74 | 2,40 → 1,74 | 2,42 → 1,74 | %9,8 / %28,3 |
| 1.000 | 1,24 → 1,09 | 2,11 → 1,54 | 2,18 → 1,54 | 2,20 → 1,54 | %12,3 / %29,9 |
| 2.000 | 1,18 → 1,04 | 2,02 → 1,50 | 2,10 → 1,50 | 2,12 → 1,50 | %11,4 / %29,1 |

| Kilo | Hızlanma tepe | Yavaşlama tepe | Dönüş girişi tepe | Duruşta Walk tepe | Walk → Idle blend tepe |
|---:|---:|---:|---:|---:|---:|
| 60 | 0,98 → 0,82 | 1,25 → 1,12 | 1,15 → 1,24 | 0,53 → 0,27 | 0,124 → 0,120 |
| 500 | 0,55 → 0,60 | 0,63 → 0,56 | 1,01 → 1,09 | 0,15 → 0,10 | 0,073 → 0,088 |
| 1.000 | 0,49 → 0,53 | 0,56 → 0,50 | 1,05 → 1,11 | 0,12 → 0,06 | 0,069 → 0,075 |
| 2.000 | 0,47 → 0,53 | 0,53 → 0,46 | 1,08 → 1,12 | 0,11 → 0,02 | 0,074 → 0,084 |

## Kök neden

**Düz yürüyüş.** Animator kök delta hareketi her satırda 0 m. 1× koşusunda kök hızları yaklaşık 5,89 / 3,33 / 3,03 / 2,90 m/s. Her kiloda klip aynı hızda. Temas penceresi başına medyan yerel geri strok yaklaşık 0,17 m iken kök 2,65 / 1,52 / 1,41 / 1,35 m ilerliyor. Geri strok kök ilerlemesinin yalnız yaklaşık **%6,4 / %11,3 / %12,3 / %12,8’ini** karşılıyor. 1,35× denemede bu oran %8,6 / %15,1 / %16,7 / %17,2’ye çıkıyor. Aynı klip daha hızlı faz değiştiriyor, ancak taban hâlâ kökle birlikte sürükleniyor.

**Dönüş.** Testte karakter kökü hareket yönüne dönerken taban ofseti de aynı yaw ile dönüyor. Bu tek başına 1×’te medyan **0,14–0,30 m** yatay süpürme üretti. 1,35× koşusunda farklı klip fazlarında aynı ölçüm **0,32–0,45 m**. Bu değerler toplam kaymanın bağımsız metre katkısı olarak toplanamaz. Aynı pencere içinde öteleme, dönüş ve eklem vektörleri yönlerine göre birbirini azaltabilir veya artırabilir. Dönüş girişi tepesinin her kiloda artması, düzende daha hızlı bir Walk döngüsünün zemindeki ayağı kilitlemediğini gösteriyor.

**Yavaşlama ve duruş.** Hız ölçeği %65’e inerken test montajı hareket sürdükçe aynı Walk durumunu ve sabit 1× ya da 1,35× oranını kullanıyor. 1× yavaşlama pencerelerinde ayak, kök ötelemesinin yaklaşık %10–17’sini telafi etti. Kadans denemesinde yaklaşık %14–27’ye ulaştı. İlk yavaşlama bölümünde dört kiloda da tepe yaklaşık %11–13 düştü, fakat kayma sürdü. Walk → Idle blend’inde seçilen temas pencerelerinin medyan kök ötelemesi 0 m. Buna rağmen 0,07–0,12 m tepe taban gezintisi var. Bu bölümde kayma animasyon karışımından da geliyor.

## Revizyon 5E planı

1. Aynı grafik aygıtı, Update sırası, kamera ayarları ve rotayla 1× ve aday koşularını eşleştir. Dört kiloda her faz için tekrar al. Hızlanma ve dönüşü iki yönde kaydet. Kapsül ve zemin bayraklarına ek olarak klip fazında elle doğrulanmış sol/sağ destek aralıkları kullan. Gerçek zaman boşluklarını ve kabul için gereken pencere sayısını önceden belirle.
2. Mevcut Idle/Walk klipleriyle küçük bir görsel prototip kur. Doğrulanmış temasta tabanı dünya uzayındaki hedefe sabitle. Dönüş ve frenlemede hedefi koru. Swing, kayıp zemin ve bacak erişim sınırında hedefi kademeli bırak. Önce yalnız Şef görselinde, iki ayaklı IK çözümünü test et. Kapsül, hız, çarpışma ve Gameplay hareketi aynı kalır.
3. Aynı ölçümle dört kiloda düz yürüme, dönüş ve duruş için medyan, p95 ve p99’u karşılaştır. Ayak erişim sınırı, diz/kalça pozları, zemin penetrasyonu ve 2.000 kg kıyafet uyumunu görsel olarak kontrol et. Tek ayak düzeltmesi uzuvları fazla uzatıyorsa mevcut klibe hızla eşleşen adım uzunluğu ve kadans katmanını küçük bir ikinci deneme olarak ekle.
4. Mevcut kliplerle başlamak mümkün. Bu ölçüm yeni animasyon gerekliliğini kanıtlamıyor. Görsel düzeltme ve adım eşleme, hedef hızlarda bacak erişimi veya doğal dönüş/duruş kalitesini sağlayamazsa dönme, durma veya hızlı yürüyüş için ek klip üretimini değerlendir. Üretim entegrasyonu bu denemelerin kabulünden sonra yapılır.

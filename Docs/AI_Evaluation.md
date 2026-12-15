# Aşama 6 · AI Profilleri ve Öğrenme Kanıtı Raporu

## 2 Aralık 2026 · Unity Gameplay saldırıları

Unity 6000.3.29f1 başsız PlayMode koşusunda gerçek `Gameplay` sahnesi, `LokmaciEnemy` prefabı, `StateEncoder`, `QLearningPolicy` ve `AttackAttemptTracker` kullanıldı. Rotalar sanal Input System klavyesiyle yürütüldü. Tehlike işaretleri, çarpışma, hasar ve ödül, oyunun kendi saldırı bileşenlerinden geldi. Eğitim tohumu 10513, eğitim dışında tutulan değerlendirme tohumu 10949. İki değerlendirme grubu aynı rota programını ve seçim tohumunu kullandı, ikisi de çevrim içi öğrenmeye devam etti.

| Grup | İlk → son güncelleme | A1 / A2 / A3 | İsabet / kaçırma | Saldırı başına ortalama ödül |
|---|---:|---:|---:|---:|
| Eğitim | 0 → 108 | 17 / 45 / 46 | 46 / 62 | 2,537 |
| Ayrı rota, sıfırdan | 0 → 36 | 9 / 11 / 16 | 16 / 20 | 2,778 |
| Ayrı rota, eğitimli | 108 → 144 | 1 / 20 / 15 | 18 / 18 | 3,500 |

- 180 tekil AttackID, 180 ziyaret artışı ve 180 Q değeri değişimi kaydedildi. Dört canlı durum örneklendi. Eğitimde 72, her ayrı değerlendirme grubunda 24 kez 0,2 m üzeri hareket ölçüldü.
- Eğitimli model daha sık A2 seçti. Bu koşuda ayrı rotalarda ortalama ödül 0,722 ve isabet 2 arttı. Dört ziyaret edilen durum ve 36 saldırılık değerlendirme grubu, farklı oyunculara genelleme veya istatistiksel anlamlılık iddiası için yeterli değil.
- Başlangıç paketi, değerlendirmeden önce kaydedilen 108 güncellemeli anlık görüntüden üretildi. `schemaVersion=1`, `modelVersion=54x3-v1`, 162 Q değeri ve ziyaret toplamı 108. Önceden oluşturulmuş kişisel kayıtlar kendi öğrenmelerini sürdürür. Paket SHA-256 `A5FFA7FB3C6DBA14BBE7C4FD6283C7030373CEF80C23D3288EBDA83B7846311D`.
- Bu otomatik koşu gerçek oyun fiziğini ve saldırı sonuçlarını ölçer. İnsan oynanışı ve bağımsız görsel kabul sonraki kontrol için ayrıldı. [Saldırı başına ölçümler](ReviewEvidence/Stage6/REAL_GAMEPLAY_ATTACKS.csv) · [Test kaydı](ReviewEvidence/Stage6/TEST_RESULTS.md)

## PR #23 · Tarihsel sentetik karşılaştırma

Bu bölüm PR #23'ün birleşmiş ilk uygulamasını belgeler. Aşağıdaki model ve metrikler önceki sentetik simülasyona aittir. Ayrı Headless Gameplay sonuçları yukarıdadır. [PR #23](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/23)

### 1. Önceki sentetik `pretrained_base` özeti

- **Şema / Model:** `schemaVersion=1`, `modelVersion=54x3-v1`
- **Eğitim Güncellemesi (`trainingCount`):** 1500
- **Başlangıç Epsilon (`pretrained_base`):** 0.0800

### 2. Önceki sentetik değerlendirme

| Metrik | Sıfırdan (`untrained_personal`) | Önceden Eğitilmiş (`pretrained_personal`) |
|---|---:|---:|
| Başlangıç `trainingCount` | 0 | 1500 |
| Bitiş `trainingCount` | 300 | 1800 |
| Toplam Saldırı Denemesi | 300 | 300 |
| Ziyaret Edilen Benzersiz Durum | 51 / 54 | 51 / 54 |
| A1 (Mermi) Seçimi | 135 (45.0%) | 157 (52.3%) |
| A2 (Bomba) Seçimi | 101 (33.7%) | 96 (32.0%) |
| A3 (Hücum) Seçimi | 64 (21.3%) | 47 (15.7%) |
| İsabet (`Hit`, +10) | 151 (50.3%) | 165 (55.0%) |
| Yerinden Etme (`Displaced`, +1) | 28 | 23 |
| Kaçırma (`Missed`, -3) | 116 | 112 |
| Kesilme (`Interrupted`, -4) | 5 | 0 |
| Ortalama Ödül / Saldırı | 3.900 | 4.457 |

### 3. Önceki gözlem

- Her iki profil de aynı `QLearningPolicy` sınıfını ve aynı değerlendirme tohumunu (`seed=918273`) kullanır; öğrenme yalnızca eylem seçme dağılımını günceller, gizli hız/hasar artışı uygulamaz.
- Önceden eğitilmiş profil bağımsız değerlendirmede de çevrim içi güncellenmeye devam etmiştir (`trainingCount` artışı).
- `pretrained_base` salt okunur kalır; kişisel uyarlamalar `untrained_personal.json` ve `pretrained_personal.json` dosyalarına ayrılır.

### 4. PR #23 anındaki doğrulama

- **.NET Release build:** 0 hata, 0 uyarı.
- **.NET testleri:** 72/72 başarılı.
- **Unity EditMode:** Çalıştırılamadı.
- **Unity PlayMode:** Çalıştırılamadı.
- **Unity 6000.3.29f1:** Editor açılışı %46'da takıldığı için Test Runner'a ulaşılamadı.
- Bu AI eğitim değerlendirmesi **sentetik bir simülasyondur**; gerçek oyuncu telemetrisi kullanılmamıştır.

## 2 Aralık 2026 · Canlı Editor ve Windows Player ek ölçümü

İzole Unity 6000.3.29f1 Editor turlarında model A1, A2 ve A3'ün her birini seçti ve fiziksel temasla sonuçlandırdı. Eğitimsiz kişisel profil 0 → 5, ön eğitimli kişisel profil 108 → 113 oldu. On benzersiz AttackID için ödül +10, ziyaret artışı 1 ve eğitim sayacı artışı 1 olarak ölçüldü. İki profilin ölüm checkpoint'i ayrı yazıldı. Eğitimsiz profil Editor tekrarında 5'ten yüklendi ve ayrı Windows Player çalıştırmasından sonra 10'a ulaştı. Eğitimli dosya Windows koşusunda 113'te kaldı. On canlı örnek durağan hedefe isabet içeriyor. Farklı savunma rotaları ve model başarımı için önceki 180 saldırılık deney ayrı kanıt olarak tutuluyor. [Canlı saldırı CSV'si](ReviewEvidence/Stage6/Live/live-attacks.csv)

## Aşama 9A · Canlı karar ve profil karşılaştırması

F3, Gameplay'de varsayılan olarak kapalı gözlem panelini açar. Panel canlı duruma ait üç Q değerini ve son saldırı kararının ayrı durum numarasını gösterir. Seçim yolu, eşit Q değerleri, karar anındaki epsilon ve sonuçta yazılan Q değişimi mevcut AI olaylarından gelir. Öğrenme toplamı profile, isabet ve ıska sayaçları açık turun etkin profiline aittir.

Güncel iki profil karşılaştırması aynı başlangıç uzaklıklarını, ağırlıkları, rotaları ve tohumları kullanır. Lokmacı saldırıyı kendi politikasıyla seçer. Ölçüm otomatik oyuncu girdileri ve gerçek Gameplay çarpışmalarıyla yapılır. Yöntem ve sonuçlar [9A kabul raporunda](ReviewEvidence/Stage9A/README.md) yer alır.

48 doğal seçimde 48 benzersiz AttackID, 22 isabet ve 26 ıska kaydedildi. Eğitimsiz kişisel profil 0 → 24, ön eğitimli kişisel profil 108 → 132 oldu. Her sonuç ilgili hücreyi ve sayacı bir kez güncelledi. F3 doğrulaması paneli gerçek karar ve Q değişimiyle karşılaştırdı. [Ham saldırı kaydı](ReviewEvidence/Stage9A/stage9a-attacks.csv)


## 9C ve 9D · Nihai Windows doğrulaması

9C tüm test paketleri ve gerçek Windows Player kontrolünde üç saldırı seçildi; beş benzersiz AttackID beş Q güncellemesi üretti ve kayıt yeniden yüklendi. 9D yayın ZIP'inde fiziksel çevrimdışı oynanış kullanıcı tarafından gözlemlendi. Ayrı EXE oturumunda izole eğitimsiz profil 0 → 5 güncellemeye ulaştı; menüden normal çıkış sonrası yeni süreçte 5 güncelleme görüldü ve JSON hash'i değişmedi. Bunlar öğrenme/kalıcılık kanıtıdır, yeni bir performans karşılaştırması değildir. [9C](ReviewEvidence/Stage9C/README.md) · [9D](ReviewEvidence/Stage9D/README.md).

# Aşama 6 · AI Profilleri ve Öğrenme Kanıtı Raporu

Bu rapor, `StateEncoder` (54 durum), `QLearningPolicy` (162 Q-hücresi) ve `AttackCoordinator` / `AttackAttemptTracker` kullanılarak eğitim senaryosundan bağımsız bir değerlendirme senaryosunda üretilmiştir.

## 1. `pretrained_base` Özeti

- **Şema / Model:** `schemaVersion=1`, `modelVersion=54x3-v1`
- **Eğitim Güncellemesi (`trainingCount`):** 1500
- **Başlangıç Epsilon (`pretrained_base`):** 0.0800

## 2. Bağımsız Değerlendirme Karşılaştırması (Eğitimsiz vs Önceden Eğitilmiş)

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

## 3. Gözlem ve Doğrulama

- Her iki profil de aynı `QLearningPolicy` sınıfını ve aynı değerlendirme tohumunu (`seed=918273`) kullanır; öğrenme yalnızca eylem seçme dağılımını günceller, gizli hız/hasar artışı uygulamaz.
- Önceden eğitilmiş profil bağımsız değerlendirmede de çevrim içi güncellenmeye devam etmiştir (`trainingCount` artışı).
- `pretrained_base` salt okunur kalır; kişisel uyarlamalar `untrained_personal.json` ve `pretrained_personal.json` dosyalarına ayrılır.

## 4. Teslim Doğrulama Notu

- **.NET Release build:** 0 hata, 0 uyarı.
- **.NET testleri:** 72/72 başarılı.
- **Unity EditMode:** Çalıştırılamadı.
- **Unity PlayMode:** Çalıştırılamadı.
- **Unity 6000.3.29f1:** Editor açılışı %46'da takıldığı için Test Runner'a ulaşılamadı.
- Bu AI eğitim değerlendirmesi **sentetik bir simülasyondur**; gerçek oyuncu telemetrisi kullanılmamıştır.

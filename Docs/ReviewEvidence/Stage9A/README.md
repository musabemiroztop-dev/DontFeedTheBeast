# Aşama 9A · AI ve F3 kabulü

Başlangıç `24d56503c0ed8ea15b87cb8e72a0509ecab0bb15`, Unity 6000.3.29f1. Q-Learning 54 durumu, üç eylemi ve 162 Q hücresini kullanır. F3 paneli Gameplay'de varsayılan olarak kapalıdır. Canlı durumun Q satırı ile son kararın durumu ayrı gösterilir. Karar ve sonuç kayıtları mevcut seçim ve öğrenme çağrılarından alınır.

## Yöntem

Önceki canlı ölçüm, durağan oyuncuya isabetle öğrenmeyi ve ayrı Editor/Windows oturumlarında yerel saklamayı doğrulamıştı. [Aşama 6 canlı doğrulaması](../Stage6/Live/Final/README.md)

9A karşılaştırmasında iki yeni kişisel profil aynı Gameplay sahnesinde 24'er senaryoya girdi. Başlangıç uzaklığı ve yönü, ağırlıklar, hareket ve kaçınma girdileri aynı rotadan, seçim ise aynı başlangıç tohumundan geliyor. 6× simülasyon hızında Lokmacı kendi politikasından seçim yaptı. Ödül, isabet ve ıskalar gerçek oyun sonucundan kaydedildi. Bu kısa Editor deneyi oyuncu telemetrisi toplamadı. Yerel öğrenme ve JSON saklama ağ çağrısı kullanmadı. Fiziksel bağlantı kesme deneyi yapılmadı.

Tekrar için Editör PlayMode testinde `Stage9AMatchedGameplayProfilesLearnFromRealResults` ve `Stage9AF3ReportsRealDecisionAndLearningAcrossPauseAndProfileChange` testlerini çalıştırın. CSV ve F3 kareleri için Editör sürecine boş bir çıktı klasörünü `DFTB_STAGE9A_EVIDENCE` olarak verin. Testler ayrı geçici AI profil dizinleri açar.

## Eşleştirilmiş Gameplay sonuçları

| Başlangıç profili | A1 / A2 / A3 | İsabet / ıska | Ortalama ödül | Öğrenme |
| --- | --- | --- | --- | --- |
| Eğitimsiz kişisel | 4 / 9 / 11 | 10 / 14 | +2,42 | 0 → 24 |
| Ön eğitimli kişisel | 0 / 15 / 9 | 12 / 12 | +3,50 | 108 → 132 |

48 benzersiz AttackID'nin her birinde ziyaret ve öğrenme toplamı bir kez arttı ve ilgili Q hücresi değişti. Örneğin eğitimsiz A2, durum 26'da isabetle +10 alıp Q değerini 0'dan 1,50'ye taşıdı. Durum 11'deki ıska −3 verdi ve Q değeri 0'dan −0,45'e indi. Ön eğitimli profil bu 24 senaryoda iki isabet fazla elde etti. Bu örneklem genel performans üstünlüğü göstermez. A1, bu rotalarda eğitimsiz politikadan seçildi. [48 gerçek saldırı sonucu](stage9a-attacks.csv)

## Kabul kontrolleri

- .NET Release 82/82, Unity EditMode 31/31. İlk PlayMode koşusu 30 başarılı, 1 zaman aşımı ve 2 koşullu atlama verdi. F3 test düzeneği klavyeyi ilk kareden önce hazırlayacak, duraklatmada gerçek zaman kullanacak ve bekleme adımlarını ayrı doğrulayacak şekilde düzeltildi. Hedefli F3 tekrarı 1/1 geçti. İki koşu birlikte 31 ayrı PlayMode kontrolünü doğruladı.
- İki koşullu atlama, varsayılan kayıt yoluna yazan özel denetim ile 9A'dan bağımsız eski Aşama 6 deneyidir. Üç kişisel dosya ile paketli temel profilin SHA-256 değerleri 4/4 eşleşti. Profil geçişi, ölüm kaydı, yeniden yükleme ve sahne izolasyonu geçti.
- F3 testi gerçek seçim, üç canlı Q değeri, ödül ve Q geçişini doğruladı. Panel pause/resume sırasında çalıştı, profil değişince önceki geçmişi bıraktı, yeniden başlatmada kapalı geldi ve MainMenu'de yer almadı. 1280×720 kareler Unity PlayMode sırasında Gameplay kamerasından alındı.

![Gerçek saldırı seçimi sırasında F3](f3-decision.png)

![İsabetten sonra gerçek Q güncellemesi](f3-learning.png)

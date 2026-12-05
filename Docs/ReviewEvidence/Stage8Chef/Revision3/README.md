# Şef Revizyon 3 · Görsel inceleme

Ölçüt [onaylı ikinci Şef konsepti](../../../VisualReferences/Stage8_Final/References/01_Chef_Final_APPROVED.png). Teknik sonuçlar aşağıda kayıtlı. Görsel kabul proje sahibinde.

| Görsel | Kanıt |
| --- | --- |
| Onaylı 60 kg konsepti, Revizyon 2 ve Revizyon 3 | [Yan yana karşılaştırma](concept-r2-r3.png) |
| 60 kg dört yön | [Ön](60-front.png) · [Yan](60-side.png) · [Arka](60-back.png) · [Üç çeyrek](60-character.png) |
| Yüz, şapka ve kıyafet | [Yüz ve şapka](detail-head.png) · [Ceket, eller ve önlük](detail-cloth.png) |
| 20–2.000 kg | [20–500 kg](weights-20-500.png) · [1.000–2.000 kg](weights-1000-2000.png) · [120–2.000 kg yan profilleri](heavy-side-profiles.png) |
| Hareket | [20, 60, 220, 500 ve 2.000 kg adım kontrolü](walk-fit.png) · [60 kg Idle ve Walk kaydı](idle-walk-60kg.gif) · [500 kg Idle ve Walk kaydı](idle-walk-500kg.gif) |
| Unity | [Canlı izometrik Game View](unity-game-view.png) · [Sahne kamerası](unity-isometric.png) |

## Model ve kumaş

Ağır formu tarif eden gövde kesitleri yuvarlatıldı. Karınla beraber üst gövde, sırt, bel, kalça, üst bacak ve kollar büyüyor. Göğüs ve belin derinliği Revizyon 2’ye göre daha dengeli. Ceket, düğme, kenar ve önlük gövdeyle aynı kesit deformasyonunu takip ediyor. Önlüğün alt kısmına küçük kumaş dalgaları ve bacak için hareket boşluğu eklendi.

60 kg formunda göğüs ve eller biraz daha dolgun. Yaka, ceket ön kenarı ve altı düğme tekrar yerleştirildi. Şapkanın ön katları yumuşatıldı. Büyük gözler, kalkık kaşlar ve bıyık korunarak yanak geçişi inceltildi. Kafa ve şapka ağır formlarda aynı kimliği koruyor.

Idle/Walk iskelet klipleri değiştirilmeden, ağır kiloda karın ve kumaşa düşük genlikli hareket eklendi. Hareket fazı mevcut Animator’dan okunuyor ve durum geçişinde harmanlanıyor. Unity içe aktarma filtresi, temel kilo ve ek gövde hareketi kanallarını Animator eğrilerinden ayırıyor.

## Blender ölçümleri

| Kilo | Üniforma genişliği (m) | Üniforma derinliği (m) |
| ---: | ---: | ---: |
| 20 | 0,6996 | 0,7576 |
| 40 | 0,8287 | 0,7802 |
| 60 | 0,9136 | 0,8626 |
| 80 | 0,9873 | 0,9294 |
| 120 | 1,0891 | 1,0216 |
| 220 | 1,2339 | 1,1554 |
| 320 | 1,3171 | 1,2361 |
| 500 | 1,4071 | 1,3235 |
| 1.000 | 1,5205 | 1,4334 |
| 2.000 | 1,5978 | 1,5084 |

Model altı skinli mesh, 16 kemik ve **51.976 üçgen** içeriyor. Revizyon 2’de 48.424 üçgen vardı. En büyük vertex ağırlığı toplam sapması 0,000009. Rig ve Idle/Walk anahtarlarının imzası Revizyon 2 ile eşleşti. 39,99 → 40 ve 79,99 → 80 kg adımlarında ölçülen en büyük sınır farkları sırasıyla 0,052 ve 0,032 mm.

On kiloda Idle/Walk kareleri boyunca en alttaki taban noktası zeminden **0,3–14,3 mm** yukarıda ölçüldü. Revizyon 2’de aralık 3,3–17,3 mm idi. Yerinde Walk klibinde destek ayağı yerel uzayda yaklaşık **28,9 cm** geriye gidiyor. Bu, oyunun gerçek hareket hızıyla ayak kaymasının ölçümü değil.

## Unity 6000.3.29f1

- Editor derleme ve FBX içe aktarımı başarılı. 60 kg model şapka dahil 2,551 m.
- **EditMode 2/2.** Tek rig, üç morph kanalı, eşik sürekliliği, sabit referans tabanı ve klip eğrilerinden görsel kilo kanallarının ayrılması doğrulandı.
- **PlayMode 1/1.** Gerçek Idle → Walk geçişi ve 20, 60, 220, 500 ve 2.000 kg’da iki klip içindeki kemik hareketi, kilo deformasyonunun korunması ve yalnız ağır formlarda ikincil gövde hareketi doğrulandı. Hedefli test beklenmeyen Console mesajı üretmedi.

Ayrı Game View çekiminde Unity Editor Search indekslemesi bir ArgumentOutOfRangeException kaydetti. Görüntü kaydedildi.

## Açık görsel ve teknik kontroller

Ağır formun yan profilinde önlük eteği ve bel bağı bazı pozlarda hâlâ belirgin. Şapka katları, yaka ve yüz geçişlerinin çizime sadakati görsel incelemeye açık. Örnek pozlar üzerinden kıyafet kontrolü yapıldı. Her kamera açısında sürekli mesh kesişim taraması, gerçek oyuncu hızıyla ayak kayması ve donanım FPS profili açık. Gameplay, MainMenu, Animator denetleyicisi, prefab ve AI kayıtları değişmedi.

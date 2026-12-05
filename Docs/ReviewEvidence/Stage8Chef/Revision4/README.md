# Aşama 8 · Şef Revizyon 4

[Onaylı ikinci Şef çizimi](../../../VisualReferences/Stage8_Final/References/01_Chef_Final_APPROVED.png) · [Revizyon 3](../Revision3/README.md) · [Taslak PR #30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30)

Revizyon 4’te ağırlık arttıkça yuvarlak karınla birlikte göğüs, sırt, yan bel, kalça, kollar, üst ve alt bacaklar genişliyor. Gövde yüksekliği de artıyor ve baş ile şapka kendi formlarını koruyarak yukarı taşınıyor. Yeni şekil hedefi aynı rig üzerinde kesintisiz uygulanıyor. Oynanıştaki kilo, hız ve fizik hesapları önceki sistemi kullanıyor.

60 kg’da omuz, el ve bilek oranları, şapkanın kumaş lobları, ceket kenarları ve manşetleri düzenlendi. Beyaz ön panel ceket yüzeyinin bir parçası. Altı altın düğme, ceket yüzeyini şekil hedefleri boyunca izliyor. İnce bel bağı ve kavisli önlük eteğinin ayrı deformasyonu var. Etek, adım sırasında uyluğa boşluk bırakıyor.

## Görsel inceleme

| Kanıt | Dosyalar |
| --- | --- |
| Onaylı çizim, Revizyon 3 ve Revizyon 4 | [60 kg karşılaştırması](concept-r3-r4.png) |
| 60 kg dört açı | [Ön](60-front.png) · [Yan](60-side.png) · [Arka](60-back.png) · [Üç çeyrek](60-character.png) |
| 60 kg ayrıntılar | [Yüz ve şapka](detail-head.png) · [Ceket, manşet ve önlük](detail-cloth.png) |
| 20–500 kg | [Sekiz kilo, ortak kamera](weights-20-500.png) |
| 500, 1.000 ve 2.000 kg | [Aynı ortografik ölçekte ön ve yan](heavy-same-scale.png) · [1.000 ve 2.000 kg üç çeyrek](weights-1000-2000.png) |
| Ağır kıyafet ayrıntıları | [Ceket, önlük ve arka bel bağı](heavy-cloth.png) |
| Idle ve Walk | [60 kg animasyon](idle-walk-60kg.gif) · [500 kg animasyon](idle-walk-500kg.gif) · [Beş kiloda adım pozu](walk-fit.png) |
| Unity, izole Şef önizlemesi | [Canlı izometrik Game View](unity-game-view.png) · [Sahne kamerası](unity-isometric.png) |

GIF’lerin her biri mevcut Blender kliplerinden 12 Idle ve 16 Walk karesi içeriyor. Ağır ön/yan panosunun altı görüntüsü aynı ortografik kamera ölçeğini, zemin referansını ve piksel boyutunu kullanıyor.

## Kilo ve animasyon ölçümleri

Blender 5.3.0’da Idle ilk karesindeki ceket genişliği ve derinliği ile sağ üst bacağın 0,44–0,65 m yükseklik bandındaki yatay kesiti ölçüldü. Ölçüler metredir.

| kg | Ceket genişliği | Ceket derinliği | Üst bacak kesiti |
| ---: | ---: | ---: | ---: |
| 20 | 0,663 | 0,754 | 0,232 |
| 40 | 0,820 | 0,822 | 0,289 |
| 60 | 0,923 | 0,867 | 0,325 |
| 80 | 1,021 | 0,951 | 0,359 |
| 120 | 1,174 | 1,074 | 0,414 |
| 220 | 1,433 | 1,285 | 0,509 |
| 320 | 1,614 | 1,433 | 0,576 |
| 500 | 1,843 | 1,617 | 0,661 |
| 1.000 | 2,196 | 1,894 | 0,795 |
| 2.000 | 2,488 | 2,118 | 0,906 |

500–2.000 kg arasında genişlik %35,0, derinlik %31,0 ve ölçülen üst bacak kesiti %37,0 arttı. 40 ve 80 kg eşiklerinde 0,01 kg arayla alınan iki örnekten hesaplanan en büyük ceket boyutu değişimi 0,063 mm’nin altında kaldı.

Unity’de FBX’ten ölçülen tam model boyutları da büyümeyi gösteriyor. Değerler genişlik × yükseklik × derinlik sırasıyla 500 kg’da 2,167 × 2,744 × 1,688 m, 1.000 kg’da 2,492 × 2,864 × 1,964 m ve 2.000 kg’da 2,768 × 2,976 × 2,189 m.

| Kontrol | Sonuç |
| --- | --- |
| Blender model ve rig | 53.288 üçgen, 16 kemik. Kemik dinlenme dönüşümleri ve Idle/Walk anahtar eğrileri Revizyon 3 ile aynı. |
| Önlük kumaşı | 20, 60, 220, 500 ve 2.000 kg’da 49 Idle + 33 Walk karesi, toplam 410 örnek. Bel bağlantısının altındaki önlük eteğinde pantolon veya ceket ile yüzey kesişmesi saptanmadı. |
| Blender destek tabanı | On kiloda 820 Idle/Walk karesi. Her karede en alçak taban noktası zemin seviyesinin yaklaşık 0,01 mm üzerinde ölçüldü. |
| Unity 6000.3.29f1 | FBX içe aktarma, Editor derleme ve izole önizleme hazırlandı. |
| Unity EditMode | 2/2. İçe aktarılan rig ve klipler, kilo sürekliliği, ağır gövde ve uyluk boyutları, dinlenme tabanı. |
| Unity PlayMode | 1/1. Beş kiloda Idle/Walk geçişi, kilo morph’u ve WeightSway, iskelet hareketi ve örneklenen destek tabanı. |

## Açık noktalar

Walk incelemesi yerinde döngü ve izole Unity sahnesiyle yapıldı. Gerçek oynanış hızındaki ayak kayması ve üretim donanımındaki performans açık. Önlük taramasının kapsamı bel bağlantısının altı, ceket ve pantolon yüzeyleriyle sınırlı. 2.000 kg’da önlüğün yan kenarı üç çeyrek yakın planda gövdeden dışarı doğru açılıyor. Dökümün, yüz ifadesinin ve tüm siluetin görsel kabulü proje sahibine ait.

Unity Editor, Game View kaydı sırasında Search indekslemesinde bir `ArgumentOutOfRangeException` kaydetti. Görüntü kaydedildi ve ayrı hedefli PlayMode koşusu geçti.

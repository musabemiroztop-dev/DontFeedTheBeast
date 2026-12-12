# Aşama 8C ses kaynakları

Unity ses bankasındaki yirmi klip bu proje için özgün olarak sentezlendi. [Üretim betiği](../../../ArtSource/Audio/Stage8C/generate_sfx.py) filtrelenmiş gürültü katmanları ve kısa, sönümlü rezonanslarla WAV dosyalarını çevrimdışı üretir. Dış kayıt, örnek paket veya ücretli varlık kullanılmadı. Betik ve çıktılar proje kapsamında aynı repo koşullarıyla kullanılabilir.

İçerik 24 kHz, mono, 16-bit PCM. Yüksek enerjili saldırı, uyarı ve sonuç sesleri ayrı seviyelerde üretildi. Kısa ayak sesleri daha düşük seviyede bir kanala yönlendirilir.

Önceden sürümlenmiş Lokmacı'nın üç fırlatma örneği mevcut prefab referanslarında kaldı. Bunlar [orijinal Lokmacı authoring aracı](../../../Assets/_Game/Editor/LokmaciAuthoring.cs) tarafından projede prosedürel oluşturulmuş örneklerdir. Yeni bankadaki ilgili klipler bulunamazsa aynı fırlatma çağrısı bu örnekleri yedek olarak kullanır.

## Kullanıcı dinlemesi sonrası Foley katmanları

16 klibin ikinci sürümünü [refine_sfx.py](../../../ArtSource/Audio/Stage8C/refine_sfx.py) üretir. Girdiler düzenlenmiş mono PCM gövdelerdir. Aşağıdaki kaynakların herkese açık yüksek kaliteli Freesound önizlemeleri mono 24 kHz olarak çözülmüş, kesilmiş ve kısa giriş/çıkış rampaları uygulanmıştır.

| Kaynak | Lisans | Kullanım |
| --- | --- | --- |
| [Anthousai · apple - bite 01.wav](https://freesound.org/people/Anthousai/sounds/398756/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | AppleBite 1,160–1,445 sn, AppleChew 0,872–1,062 sn. Eat içinde çiğneme, gerçek ısırık ve sentez yutma katmanı. |
| [HonorHunter · Tomato squish;wet.wav](https://freesound.org/people/HonorHunter/sounds/271666/) | [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) | TomatoSplash 0,054–0,282 sn. A1 teması ve seçilmiş ıslak darbe katmanları. |

Kaynak önizleme SHA-256 değerleri sırasıyla `95a330ee74e126ed2578488fdc97869362620fbff17e3c04ab8b440ffffe975c` ve `8feb83dfab5fd71c7002fb8c7777a7e4c80d1e6b2b96a99ffc52e32a173101db`. [Ses tasarımı ve inceleme kaydı](../Stage8D/ListeningReview.md).

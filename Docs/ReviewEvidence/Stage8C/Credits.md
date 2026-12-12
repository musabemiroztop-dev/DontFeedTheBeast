# Aşama 8C ses kaynakları

Unity ses bankasındaki yirmi klip bu proje için özgün olarak sentezlendi. [Üretim betiği](../../../ArtSource/Audio/Stage8C/generate_sfx.py) filtrelenmiş gürültü katmanları ve kısa, sönümlü rezonanslarla WAV dosyalarını çevrimdışı üretir. Dış kayıt, örnek paket veya ücretli varlık kullanılmadı. Betik ve çıktılar proje kapsamında aynı repo koşullarıyla kullanılabilir.

İçerik 24 kHz, mono, 16-bit PCM. Yüksek enerjili saldırı, uyarı ve sonuç sesleri ayrı seviyelerde üretildi. Kısa ayak sesleri daha düşük seviyede bir kanala yönlendirilir.

Önceden sürümlenmiş Lokmacı'nın üç fırlatma örneği mevcut prefab referanslarında kaldı. Bunlar [orijinal Lokmacı authoring aracı](../../../Assets/_Game/Editor/LokmaciAuthoring.cs) tarafından projede prosedürel oluşturulmuş örneklerdir. Yeni bankadaki ilgili klipler bulunamazsa aynı fırlatma çağrısı bu örnekleri yedek olarak kullanır.

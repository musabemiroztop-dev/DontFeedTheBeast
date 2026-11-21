# DON'T FEED THE BEAST geliştirme talimatları

- Tek Unity projesi ve tek repo kullan. Ders GDD v1.0 P0 kapsamını, tam oyun GDD v1.2 gelecekteki genişlemeyi tanımlar. Yeni geliştirme için kullanıcının belirttiği aşama sınırına uy.
- Her işi uygun Issue’dan başlat. Güncel `main` üzerinden ayrı dal aç ve PR hazırla. Başlangıç README commit’inden sonra `main` dalına doğrudan geliştirme commit’i gönderme.
- Sabit görev dağılımı yok. Sahne veya prefab değişikliğinde o işin sahibini Issue’da belirt ve aynı varlığı eşzamanlı düzenlemeyi önle.
- Runtime kodunu `Assets/_Game/Scripts` altında modülüne yerleştir. Mümkün olduğunda sahneden bağımsız test edilebilen saf C# kaynaklarını aynı kodu paylaşarak .NET testlerine bağla. Bileşenleri ayrı prefab veya test sahnelerinde geliştir.
- Unity varlıklarını Unity tarafından üretilen `.meta` dosyalarıyla birlikte taşı ve commit et. Force Text ve Visible Meta Files kullan. `Packages` ve `ProjectSettings` içeriğini takip et. Geçici ve üretilen klasörleri Git dışında tut.
- Her özellik değişikliği ilgili testi ve gerçek çalıştırma kanıtını içermeli. Unity derlemesi ve EditMode/PlayMode sonuçlarını .NET CI sonuçlarından ayrı raporla.
- GDD kaynaklarını koru. Teslim takibini ve kararları `Docs/DEVELOPMENT_LOG.md` içine yaz. Kullanıcı hesabı, lisans anahtarı ve erişim bilgilerini koda veya commit’e ekleme.

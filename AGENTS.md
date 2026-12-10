# DON'T FEED THE BEAST geliştirme talimatları

- Tek Unity projesi ve tek repo kullan. Ders GDD v1.0 P0 kapsamını, tam oyun GDD v1.2 gelecekteki genişlemeyi tanımlar. Yeni geliştirme için kullanıcının belirttiği aşama sınırına uy.
- Her işi uygun Issue’dan başlat. Güncel `main` üzerinden ayrı dal aç ve PR hazırla. Başlangıç README commit’inden sonra `main` dalına doğrudan geliştirme commit’i gönderme.
- Sabit görev dağılımı yok. Sahne veya prefab değişikliğinde o işin sahibini Issue’da belirt ve aynı varlığı eşzamanlı düzenlemeyi önle.
- Runtime kodunu `Assets/_Game/Scripts` altında modülüne yerleştir. Mümkün olduğunda sahneden bağımsız test edilebilen saf C# kaynaklarını aynı kodu paylaşarak .NET testlerine bağla. Bileşenleri ayrı prefab veya test sahnelerinde geliştir.
- Unity varlıklarını Unity tarafından üretilen `.meta` dosyalarıyla birlikte taşı ve commit et. Force Text ve Visible Meta Files kullan. `Packages` ve `ProjectSettings` içeriğini takip et. Geçici ve üretilen klasörleri Git dışında tut.
- Her özellik değişikliği ilgili testi ve gerçek çalıştırma kanıtını içermeli. Unity derlemesi ve EditMode/PlayMode sonuçlarını .NET CI sonuçlarından ayrı raporla.
- GDD kaynaklarını koru. Teslim takibini ve kararları `Docs/DEVELOPMENT_LOG.md` içine yaz. Kullanıcı hesabı, lisans anahtarı ve erişim bilgilerini koda veya commit’e ekleme.

## Ortak sıra ve görev sahipliği

8A–8E ve 9A–9G ders teslimi işleri için `huseyinkocakk` Issue #27'deki genel yetkiyle sıradaki işi ve teknik kabulü geçen PR'ı yürütebilir. Rutin devir, geçiş ve merge için ayrı onay yorumu gerekmez. Test, CI, çakışma ve inceleme kontrolleri uygulanır. Kapsamlı tasarım değişiklikleri ve nihai yayın için ayrı onay gerekir. [Genel yetki](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581548290) · [Merge yetkisi](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581574668)

1. Her yeni oturum başında güncel `main` dalını, [ortak görev sırasını](Docs/SHARED_TASK_QUEUE.md) ve açık GitHub Issue/PR kayıtlarını kontrol et. Yeni geliştirmeye başlamadan önce yerel `main` dalını uzak `main` ile eşitle.
2. [Ortak görev sırası](Docs/SHARED_TASK_QUEUE.md) iki geliştirici ve tüm yapay zekâ oturumları için tek resmî sıradır. Güncel GitHub kodu, Issue/PR kayıtları ve ortak sıra dosyası eski sohbetlerdeki planlardan önceliklidir.
3. Görev sahipliği geçicidir. Müsait geliştirici sıradaki boş görevi üstlenebilir. Aynı anda yalnızca bir sıralı geliştirme işi aktif olur. Görev başkasının üzerindeyken veya PR'ı birleşme beklerken inceleme ve test yapılabilir.
4. Sıradaki görevi üstlenirken ilgili Issue'yu kontrol et, kendi GitHub hesabına ata ve aktif üstlenmeyi Issue'ya kaydet. Tek sahibi ve olası çakışmayı [ekip protokolüne](Docs/TEAM_WORKFLOW.md) göre doğrula. Eşzamanlı taleplerde yalnız Issue'da açıkça kararlaştırılmış sahip ilerleyebilir.
5. Her görev için eşitlenmiş `main` dalından ayrı bir feature branch aç. `main` dalına doğrudan geliştirme commit'i gönderme. İlgili testleri çalıştır, PR aç ve ekip incelemesini tamamla.
6. İlgili PR `main` dalına birleştirilene ve ortak sıra dosyası yeni durumu gösterene kadar sonraki geliştirme görevine geçme. Birleştirilecek PR'da tamamlanan satırı, Issue/PR bağlantılarını ve sonraki görevin durumunu güncelle.
7. Görev sırasını veya GDD kapsamını iki geliştiricinin onayıyla PR üzerinden değiştir. Başka geliştiricinin çalışmalarını, Unity varlıklarını ve yerel değişikliklerini koru. Mevcut bir işin düzeltilmesi gerekiyorsa ilgili Issue veya PR üzerinden anlaş.

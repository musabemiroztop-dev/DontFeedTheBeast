# İki kişilik ekip iş akışı

## Ders teslimi için genel yetki

Issue #27 kapsamındaki 8A–8E ve 9A–9G için Hüseyin, aşamaları sırayla yürütür. Rutin sahiplik ve aşama geçişleri ekip içinde koordine edilir. Çakışma ve engelleyici inceleme bulguları giderildikten, teknik kabul ve CI geçtikten sonra ayrı merge onayı gerekmez. GitHub'da PR, test ve katkı geçmişi korunur. Kapsamlı tasarım değişiklikleri ve nihai yayın için ayrı onay gerekir. [Genel yetki](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581548290) · [Merge yetkisi](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581574668)

## Projeyi ilk kez açma

1. Repo sahibi davet gönderdiğinde kendi GitHub hesabınızla kabul edin. Her üye kendi hesabını ve Git commit kimliğini kullanır.
2. Git’i yükleyin ve GitHub’a bağlanın. Bir terminalde `git clone https://github.com/musabemiroztop-dev/DontFeedTheBeast.git` çalıştırın. Ardından `cd DontFeedTheBeast` komutuyla repo köküne girin.
3. Unity Hub’da `ProjectSettings/ProjectVersion.txt` dosyasındaki tam Editör sürümünü kurun. Hub’da **Projects > Add > Add project from disk** ile klonladığınız klasörü seçin. İlk paket içe aktarımının bitmesini bekleyin.
4. Codex’te aynı klasörü açın. Issue bağlantısını, kabul kriterini ve değiştireceğiniz varlıkları verin. Örnek istek “Bu Issue için main’den dal aç, kabul kriterini uygula, ilgili testleri çalıştır ve PR hazırla.”

## Oturum başında Git eşitleme

1. `git status --short --branch` ve `git remote -v` ile dalı, çalışma ağacını ve `origin` adresini kontrol edin. Yerel değişiklikler varsa önce hangi işe ait olduklarını belirleyin ve mevcut dalda veya doğrulanmış bir yedekte koruyun. Temiz olmayan ya da kime ait olduğu belirsiz bir çalışma ağacında dal değiştirmeyin.
2. Temiz çalışma ağacında `git fetch origin`, `git switch main` ve `git pull --ff-only origin main` çalıştırın. `git rev-parse main origin/main` iki eşit SHA göstermeli. İleri sarma mümkün değilse yerel geçmişi koruyun ve uyuşmazlığı birlikte çözün.
3. Eşitlenen `main` üzerindeki [ortak görev sırasını](SHARED_TASK_QUEUE.md), açık Issue'ları ve PR'ları okuyun. Yeni iş, mevcut işi sürdürme, inceleme veya test kararını bu kayıtlara göre verin. Başka üyenin işi açıkken veya önceki işin PR'ı birleşmemişken sıra ilerlemez.
4. Tek sahiplik doğrulandıysa ayrı dalı güncel `main` üzerinden açın. Kendi devam eden işinize dönüyorsanız Issue'daki mevcut dalı kullanın ve `main` güncellemelerini o dalın çalışmasını koruyarak alın.

## Üstlenme ve eşzamanlı talepler

1. Sıradaki aday, bağımlılıkları birleşmiş ilk tamamlanmamış satırdır. Satır `READY` olmalı. Issue bağlantısını açın veya yoksa önce açık kayıtlarda aynı işi arayın. Bir Issue oluşturmanız gerekirse açtıktan sonra yeniden arayın. Yinelenen kayıt varsa ekip tek Issue üzerinde anlaşana kadar kodlamayı bekletin.
2. Issue'nun açık olduğunu, atanan kişi ve üstlenme kayıtlarını, bağlı açık PR'ları yeniden kontrol edin. Başka üye atanmışsa veya aktif üstlenme kaydı varsa yalnız inceleme ve test yapabilirsiniz. Sahiplik bu görevle sınırlıdır.
3. Boş Issue'da kendi hesabınızı atananlara ekleyin ve yorumda `IN_PROGRESS`, aşama, GitHub kullanıcı adı, kullanılacak dal ve dokunulacak sahne/prefab yollarını yazın. Atanmış kullanıcıların tamamını değiştiren bir işlemle başka bir atamayı kaldırmayın.
4. Dal açıp çalışmaya başlamadan önce Issue'yu GitHub'dan tekrar okuyun. Yalnız kendi hesabınız atanmış olmalı ve çakışan üstlenme kaydı bulunmamalı. İki talep, iki atama veya farklı sahip kayıtları görülürse iki taraf da geliştirmeyi durdurur ve çalışmalarını korur. İki geliştirici aynı Issue yorumları üzerinde geçici sahibi açıkça kararlaştırır. Atamalar anlaşmaya göre düzeltilir ve tek sahip yeniden doğrulanır. Sadece o kişi ilerler.
5. Devam eden bir işin sahibi değişirse iki geliştirici tek aktif sahibi koordine eder; 8A–9G genel yetkisi kapsamında rutin devir için ayrı karşılıklı onay yorumları gerekmez. Devir kaydı ilgili Issue'da güncellenir. Yeni sahibin hesabı, devraldığı dal/PR, son test durumu ve açık işler yazılır. Böylece devir aynı görevi ve mevcut çalışmayı korur.

## Görevin yaşam döngüsü

**READY → IN_PROGRESS → PR REVIEW → MERGED / COMPLETED → NEXT READY**

| Adım | Ekip kaydı |
|---|---|
| READY | Güncel `main` tablosu sıradaki satırı gösterir. Açık GitHub kayıtları satırın henüz üstlenilmediğini doğrular. |
| IN_PROGRESS | Issue ataması ve üstlenme yorumu canlı durumu gösterir. `main` tablosunda son birleştirmede yayımlanan durum görünür. Bir görev engellenirse sebebi Issue'ya yazılır ve sıra ilerlemez. |
| PR REVIEW | Issue yorumuna PR bağlantısı ve `PR REVIEW` yazılır. Görev bu sürede aktif kalır ve aynı geçici sahibin üzerindedir. Diğer geliştirici inceleyebilir ve test edebilir. |
| MERGED / COMPLETED | İlgili PR `main` dalına birleştirilir. PR'daki sıra dosyası güncellemesi tamamlanan satırı `COMPLETED` yapar, geçici sahipliği kaldırır ve Issue/PR ile test kanıtını kaydeder. Bağlı Issue'nun kapandığı doğrulanır. |
| NEXT READY | Birleştirilen sıra dosyasında yalnız sıradaki satır `READY` olur. Önkoşulu eksikse `BLOCKED` ve bekleme sebebi yazılır. Diğer geliştirici güncel `main` dalını çekerek devam eder. |

İşin tamamlanma kaydı ve sıradaki satır değişikliği aynı geliştirme PR'ında olmalıdır. PR adresi ilk açılıştan sonra satıra eklenebilir. GitHub Issue/PR kaydı ile `main` tablosu çelişirse yeni geliştirme bekler. Ekip kayıtları doğrular ve dosya düzeltmesini PR üzerinden geçirir. Sıra ve GDD kapsamı değişikliği için iki geliştiricinin onayı alınır.

## Gün sonu ve görev devri

- Aktif iş tamamlanmadıysa Issue'ya dalı, son doğrulanan commit'i, geçen ve bekleyen testleri, değişen Unity varlıklarını, engeli ve sonraki somut adımı yazın. Gün sonu kaydı sahipliği bırakmaz.
- Bitirirken `git status` ile kapsamı kontrol edin. İlgili `.meta` dosyalarını dahil edip commit ve push yapın. `main` hedefli PR'da kapsamı, Issue numarasını, gerçek test ve CI kanıtını, varsa görsel kanıtı ve entegrasyon adımını yazın. Issue kapanışı için PR açıklamasına `Closes #<Issue>` koyun.
- İnceleyen kişi birleştirmeden önce gerçek test sonuçlarını, CI'yı, açık inceleme itirazlarını, tamamlanan satırın kayıtlarını ve sıradaki tek satırın durumunu kontrol eder. Birleşmeden sonra PR'ın `main` üzerinde olduğunu ve Issue'nun kapandığını doğrular. Gerekirse doğrulanmış merge bağlantısını Issue'ya ekleyip kapatır.
- Yeni geliştirici işe başlarken yalnız güncel `main`, ortak sıra ve GitHub kayıtlarını kullanarak neyin bittiğini, hangi testlerin geçtiğini ve sırada ne olduğunu görebilmelidir.

## Unity’de aynı anda çalışmak

- `Assets/_Game/Scenes/Gameplay.unity` ve `MainMenu.unity` üzerinde kısa süreli, görev bazlı sahiplik kullanın. Her sahnede aynı anda tek düzenleyici olsun.
- Oyuncu, yemek, Lokmacı, arayüz ve ses bileşenlerini kendi prefab ve script varlıklarında geliştirin. Denemeleri ayrı test sahnelerinde yürütün. Ana sahneye entegrasyonu o anda sahneden sorumlu üye yapsın.
- Varlıkları taşırken Unity Project penceresini kullanın ve `.meta` dosyalarını koruyun. Sahne veya prefab çakışmasında iki tarafın değişikliğini gözden geçirip sonucu Unity’de tekrar açın.

## Test ve birleştirme

- .NET testleri GitHub Actions’ta ve yerelde `dotnet test Tests/Repository.Tests/Repository.Tests.csproj` ile çalışır. Unity Editor testleri lisanslı bir makinede Test Runner’dan ayrıca yürütülür.
- Özel kişisel repolarda GitHub Free dal korumasını uygulamaz. Koruma kullanılabilir olana kadar ekip `main` güncellemelerini PR üzerinden yürütür. Repo ders tesliminde herkese açıldığında PR ve mevcut CI kontrolünü zorunlu kılan koruma kuralı eklenir. Diğer üye erişim aldıktan sonra inceleme şartı etkinleştirilir.

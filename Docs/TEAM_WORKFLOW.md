# İki kişilik ekip iş akışı

## Projeyi ilk kez açma

1. Repo sahibi davet gönderdiğinde kendi GitHub hesabınızla kabul edin. Her üye kendi hesabını ve Git commit kimliğini kullanır.
2. Git’i yükleyin ve GitHub’a bağlanın. Bir terminalde `git clone https://github.com/musabemiroztop-dev/DontFeedTheBeast.git` çalıştırın. Ardından `cd DontFeedTheBeast` komutuyla repo köküne girin.
3. Unity Hub’da `ProjectSettings/ProjectVersion.txt` dosyasındaki tam Editör sürümünü kurun. Hub’da **Projects > Add > Add project from disk** ile klonladığınız klasörü seçin. İlk paket içe aktarımının bitmesini bekleyin.
4. Codex’te aynı klasörü açın. Issue bağlantısını, kabul kriterini ve değiştireceğiniz varlıkları verin. Örnek istek “Bu Issue için main’den dal aç, kabul kriterini uygula, ilgili testleri çalıştır ve PR hazırla.”

## Sıradaki işi üstlenme

1. Açık P0 Issue’ları öncelik sırasıyla inceleyin. Bağımlılığı tamamlanmış, boşta olan işi kendi hesabınıza atayın. Hangi sahne veya prefabı düzenleyeceğinizi Issue’da yazın.
2. Temiz bir çalışma ağacında `git switch main` ve `git pull --ff-only` çalıştırın. `git switch -c feat/kisa-gorev-adi` ile dalı açın.
3. İlgili testleri çalıştırın. `git status` ile değişenleri kontrol edin ve yeni Unity varlıklarının `.meta` dosyalarını da ekleyin. Commit sonrası `git push -u origin HEAD` ile dalı gönderin.
4. GitHub’da `main` hedefli PR açın. Kapsamı, Issue numarasını, gerçek test sonuçlarını, varsa görsel kanıtı ve entegrasyon adımını yazın. Diğer üye incelemeye hazır olduğunda gözden geçirsin. Açık yorumlar, ilgili testler ve CI durumunu birleştirmeden önce kontrol edin.

## Unity’de aynı anda çalışmak

- `Assets/_Game/Scenes/Gameplay.unity` ve `MainMenu.unity` üzerinde kısa süreli, görev bazlı sahiplik kullanın. Her sahnede aynı anda tek düzenleyici olsun.
- Oyuncu, yemek, Lokmacı, arayüz ve ses bileşenlerini kendi prefab ve script varlıklarında geliştirin. Denemeleri ayrı test sahnelerinde yürütün. Ana sahneye entegrasyonu o anda sahneden sorumlu üye yapsın.
- Varlıkları taşırken Unity Project penceresini kullanın ve `.meta` dosyalarını koruyun. Sahne veya prefab çakışmasında iki tarafın değişikliğini gözden geçirip sonucu Unity’de tekrar açın.

## Test ve birleştirme

- .NET testleri GitHub Actions’ta ve yerelde `dotnet test Tests/Repository.Tests/Repository.Tests.csproj` ile çalışır. Unity Editor testleri lisanslı bir makinede Test Runner’dan ayrıca yürütülür.
- Özel kişisel repolarda GitHub Free dal korumasını uygulamaz. Koruma kullanılabilir olana kadar ekip `main` güncellemelerini PR üzerinden yürütür. Repo ders tesliminde herkese açıldığında PR ve mevcut CI kontrolünü zorunlu kılan koruma kuralı eklenir. Diğer üye erişim aldıktan sonra inceleme şartı etkinleştirilir.

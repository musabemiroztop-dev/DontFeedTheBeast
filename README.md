# DON'T FEED THE BEAST

Bursa Teknik Üniversitesi BLM0364 Oyun Programlama dersi için geliştirilen 3D izometrik hayatta kalma oyunu. İlk teslim, Büyük Açık Büfe’nin merkez arenasını ve oyunlar arasında öğrenmesini koruyan Lokmacı’yı kapsayan `0.1 — Course Vertical Slice` sürümüdür. Ders tesliminden sonra aynı proje ve repo tam oyuna genişletilecek.

## Yerel kurulum

1. Ortak repoyu kendi GitHub hesabınızla klonlayın.
2. Unity Hub’da `ProjectSettings/ProjectVersion.txt` dosyasındaki Unity 6.3 LTS yamasını kurun ve projenin kök klasörünü açın. Proje Universal Render Pipeline kullanır.
3. Unity’den bağımsız testler için .NET 10 SDK ile kökte `dotnet test Tests/Repository.Tests/Repository.Tests.csproj` çalıştırın.
4. Unity EditMode ve PlayMode testlerini Editör’de **Window > General > Test Runner** üzerinden ayrı ayrı çalıştırın. PR’da çalıştırılan modları ve sonuçları belirtin.

## Geliştirme

- [Ekip iş akışı](Docs/TEAM_WORKFLOW.md)
- [Geliştirme günlüğü ve P0 görev listesi](Docs/DEVELOPMENT_LOG.md)
- [Ders GDD v1.0](Docs/Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md)
- [Tam oyun GDD v1.2](Docs/Dont_Feed_The_Beast_GDD_Tam_Oyun_v1_2_Gonderime_Hazir.md)

GitHub Actions, PR’larda ve `main` güncellemelerinde .NET testlerini çalıştırır. Unity testleri, lisanslı Editör erişimi olan bir makinede ayrı yürütülür. Ders tesliminde repo, Windows build’i ve 2–5 dakikalık video herkese açık olmalıdır.

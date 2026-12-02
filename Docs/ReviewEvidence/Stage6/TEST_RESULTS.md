# Aşama 0–6 · Test sonuçları

2 Aralık 2026 · Unity 6000.3.29f1 · Windows · Önceki denetimin sıralı, düşük öncelikli başsız koşuları. Canlı ve Windows sonuçları aşağıda.

| İş | Durum | Sonuç / konum |
|---|---|---|
| Başlangıç .NET Release | PASS | 72/72, `baseline-dotnet.trx` |
| Başlangıç Unity EditMode | PASS | 50/50, `baseline-EditMode.xml` |
| Başlangıç Unity PlayMode | FAIL | 57/58, yetenek ayarı testinde geri itme ölçümü. `baseline-PlayMode.xml` |
| AI-04 ve AI-05 kırmızı doğrulaması | FAIL | 1/3, eski kod terminal güncellemeyi ve eski profil checkpoint'ini yazmadı. `lifecycle-red.xml` |
| Son .NET Release build | PASS | Artımlı derleme kapalı, 0 hata ve 0 uyarı. |
| Son .NET Release test | PASS | 80/80, `final-dotnet.trx`. |
| Son Unity EditMode | PASS | 57/57, `final-EditMode.xml`. |
| Son Unity PlayMode | PASS | 69/69, gerçek saldırı deneyi dahil. `final-PlayMode.xml`. |
| Gerçek Gameplay deney çalıştırması | PASS | 108 eğitim ve 72 ayrı değerlendirme saldırısı. [CSV](REAL_GAMEPLAY_ATTACKS.csv) · [Ölçüm](../../AI_Evaluation.md) |
| Normal Play, domain reload kapalı | PASS | Eski test yolu girişte temizlendi. Sahte profil 1 → 2 olarak kaydedildi. Çıkışta test yolu temizlendi. Console 0 hata ve 0 uyarı. `normal-play.txt`. |
| Yeni paket modelle profil PlayMode | PASS | 8 geçti, 0 başarısız. İsteğe bağlı eğitim deneyi bu hedefli koşuda bilinçli olarak atlandı. `candidate-PlayMode.xml`. |
| Uzak main .NET CI | PASS | Baseline `cc3c65ce…` için [Project CI #34](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/46258391302) |
| Yeni yerel commit'lerin CI'sı | NOT RUN | GitHub sahiplik ve inceleme adımı bekliyor. |
| Windows dağıtım build'i | NOT RUN | Bu oturumda kaynak yükü sınırlandı. |
| Unity Game View, Inspector, elle giriş | NOT RUN | Kullanıcının aktif masaüstüne müdahale edilmedi. [Takip](COMPUTER_USE_FOLLOWUP.md) |

Yürütülen komut biçimleri aşağıda. Unity, önceden ayrılmış farklı ürün kimlikli proje kopyasına yönlendirildi.

```powershell
dotnet build Tests/Repository.Tests/Repository.Tests.csproj --configuration Release --no-restore --no-incremental
dotnet test Tests/Repository.Tests/Repository.Tests.csproj --configuration Release --no-build --no-restore
Unity.exe -batchmode -nographics -projectPath <izole> -runTests -testPlatform EditMode -testResults <xml> -logFile <log>
Unity.exe -batchmode -nographics -projectPath <izole> -runTests -testPlatform PlayMode -testResults <xml> -logFile <log>
```

Gerçek Gameplay deneyi için `DFTB_STAGE6_LEARNING_EVIDENCE` değeri taze bir mutlak kanıt dizinine verilir. Test sanal Input System klavyesini Unity süreci içinde kullanır. Unity dışına klavye veya fare komutu göndermez. Test Candidate dosyasını deney dizinine yazar. Paket asset'i otomatik olarak üzerine yazılmaz.

Ham yerel kanıt kökü `%TEMP%/DFTB-ai06-20261130/evidence/stage6-20261202`. İlgili `.xml`, `.trx` ve `.log` dosyaları önceki kanıtlardan ayrı tutuldu. Bu makinede başsız doğrulama açılışı tamamladı. Başka makinedeki %46 takılmasının kök nedeni bu oturumdan belirlenemedi.

Ara bütünleşme koşusu 67/69 sonuç verdi. HUD senaryosunun başlangıç kilosu Belly Slam histerezisini temizlemiyordu ve deney benzersiz eylem sayısı için Unity NUnit'in desteklemediği bir koleksiyon ifadesi kullanıyordu. Başlangıç koşulu ve sayım düzeltildi. Son PlayMode paketi iki testi de içeriyor. .NET için önceki artımlı derleme 72 test keşfetti. Son doğrulama artımlı derlemeyi kapatıp ek regresyonlarla birlikte 80 testi keşfetti.

## 2 Aralık 2026 · Canlı Unity ve Windows

| Kontrol | Durum | Kanıt |
|---|---|---|
| İzole, temiz Editor importu ve Gameplay | PASS | Unity 6000.3.29f1 açıldı ve Gameplay yüklendi. İlk Play giriş-çıkışında Console 0 hata ve 0 uyarı. |
| Windows x64 Development derleme | PASS | `Succeeded`, 0 hata, 486 uyarı, 217.202.691 bayt. Uyarılar ayrıca kaydedildi. |
| Windows Player çalışma zamanı | PASS | Başlangıç, oyun döngüsü, izole AI kaydı 5 → 10 ve kapanış doğrulandı. |
| Windows Player görseli | NOT RUN | Geçerli Player yakalaması elde edilmedi. |
| Test Runner GUI | NOT RUN | Console gözlendi. Test Runner sekmeleri bu oturumda tamamlanmadı. |

Üretim kaynak dosyaları değişmedi. Yukarıdaki .NET ve Unity paket sonuçları önceki doğrulanmış koşulardır. [Canlı oturum](Live/README.md)

## 2 Aralık 2026 · Kapanış için hedefli başsız koşular

Unity 6000.3.29f1 ve aynı üretim kaynakları, izole test kopyasında düşük öncelikle çalıştı.

| Koşu | Sonuç | Kanıt |
|---|---|---|
| Saldırı, yemek, HUD ve kolezyum PlayMode | 27/27 geçti | Lokmacı 12/12, yemek 5/5, HUD 3/3, açılış 5/5, görünürlük 2/2. `closure-gameplay.xml`, SHA-256 `2E2AD305024F153D1C54AB10EC4D0E4D56D6DCD4964BA18B3B01B924CC3235C6`. |
| Profil PlayMode | 7 geçti, 0 başarısız, 2 atlandı | Varsayılan yol regresyonu ayrılmış ürün kimliği şartı, öğrenme deneyi açık opt-in şartı nedeniyle atlandı. İkisi önceki paketlerde çalıştı. `closure-profiles.xml`, SHA-256 `FFED64042E33A9898374E36DA299871285A25F5639000443326354ED7CBFC577`. |

Ham XML ve log kökü `%TEMP%/DFTB-stage6-live-f1c66c58/evidence`. Önceki Windows build ve Player smoke sonuçları geçerli. Bu koşular canlı görüntü ve sürekli donanım girdisi kanıtı sağlamaz.

## 2 Aralık 2026 · Nihai canlı koşu

- Unity 6000.3.29f1 GUI EditMode 57/57. GUI PlayMode 67 geçti, 0 başarısız, 2 koşullu atlama. Varsayılan yol regresyonu özel ürün kimliği, öğrenme deneyi opt-in şartı nedeniyle atlandı. Önceki 69/69 başsız paket bu iki testi de çalıştırdı.
- .NET Release 80/80 önceki kapanış koşusunda geçti. Bu oturum üretim kaynaklarını değiştirmedi.
- Windows x64 Development Player açılışı ve HUD doğru pencerede doğrulandı. Önceki build hash'i aynı.
- PR #24'ün `4297733` revizyonu için .NET Project CI geçti. [GitHub koşusu](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/46928213741)

[Canlı kanıt tablosu](Live/Final/README.md) · [Son PlayMode ekranı](Live/Final/final-playmode-gui.jpg)

# Aşama 0–6 canlı oturum devri

## Son doğrulanan adım

2 Aralık 2026'da `codex/stage6-audit-fixes` üzerindeki `1b9c53f44806953797e3137a5453d20c220ddef0` Unity 6000.3.29f1 ile izole kopyada canlı açıldı. İlk/ikinci Play, 10 saldırı ölçümü, ölüm checkpoint'leri ve Windows Player çalışma zamanı kaydedildi. Son commit için bu belgenin Git geçmişine bak. Kanıt commit'i yalnız belge ve görsel içerir. [Canlı sonuçlar](Live/README.md) · [12 grup](COMPUTER_USE_FOLLOWUP.md)

- Unity Editor kopyası `%TEMP%/DFTB-stage6-live-f1c66c58/project`.
- Ham kanıtlar ve Windows Player `%TEMP%/DFTB-stage6-live-f1c66c58/evidence`.
- Son bütünleşme otomasyon kanıtı .NET 80/80, Unity EditMode 57/57 ve PlayMode 69/69. Son paket modelle hedefli Unity 8 geçti, deney opt-in olmadığı için 1 atlandı. Bu oturumda üretim kaynak kodu değişmedi.
- Windows x64 Development build 0 hata ve 486 uyarıyla başarılı. Player'da eğitimsiz profil 5 → 10 güncelleme kaydetti. Geçerli Player ekran görüntüsü elde edilmedi.

## Açık işler ve engeller

1. Bir sonraki canlı adımda, kullanıcı masaüstünü yeniden devredebiliyorsa açık test Editor'ünün doğru PID ve yolu doğrulanarak aynı Gameplay kopyasına dön. İlk öncelik üç saldırının uyarı ve aktif safha görüntüsü, kaçış/kesme ve eğitimli kişisel profilin yeniden yüklenmesi.
2. [Kontrol listesindeki](COMPUTER_USE_FOLLOWUP.md) kalan hareket, dört sınır ve tezgâh, kilo eşikleri, yiyecek, yetenek, farklı çözünürlük ve Test Runner GUI maddelerini tamamla. Yerel ölçüm yardımcısı `Assets/Editor/Stage6LiveProbe.cs` yalnız geçici kopyada. Programlı girdi sonuçlarını fiziksel girişten ayrı işaretle.
3. Build uyarılarını, özellikle Inference Engine/Sentis shader türevlerini, kaynak ve paket kapsamına göre incele. Runtime logu ile grafik kanıtını ayrı tut.
4. [Issue #22](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22) açık ve Hüseyin'de. [PR #23](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/23) önceki uygulama olarak birleşti. Bu yerel dal için sahiplik/devam kaydı, bağımsız ekip incelemesi, PR ve uzak CI bekliyor.

Gerçek profiller, ana proje ve üç stash korunmalı. Gereksiz tam tekrar çalıştırma. Geçici ölçüm aracını Git'e veya dağıtıma koyma. Aşama 7 `BLOCKED` ve kullanıcı açıkça izin verene kadar kapsam dışı.

## Kapanış oturumu

Proje sahibinin bildirdiği devir [Issue #22 yorumuna](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/22#issuecomment-7352092451) kaydedildi. Hüseyin'in Issue üzerindeki teyidi henüz yok. Atama değişmedi. [Taslak PR #24](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/24) main hedefli ve kabul kanıtlarını içeriyor.

Otomatik onay denetimi görünür Editor başlatmasını önceki masaüstü ve LoL kısıtlarına dayanarak reddetti. Düşük öncelikli başsız koşularla doğrulanabilen senaryolar [test tablosunda](TEST_RESULTS.md). Sonraki canlı adım, masaüstü devri doğrulandıktan sonra geçici Editor kopyasında eksik Game View ve Test Runner kontrolleri. Sahiplik teyidi, CI ve zorunlu canlı kanıtlar tamamlanınca PR kabulü yeniden değerlendirilir.

## Son oturum

Masaüstü açıkça devredildi ve izole Unity kopyasıyla Windows Player açıldı. Alt madde bazındaki son sonuçlar [nihai canlı kanıtta](Live/Final/README.md). Üretim kaynakları aynı. PR #24 ve Issue #22 mevcut. Ekip devri için Hüseyin'in Issue üzerinde teyidi bekleniyor. Aynı üretim koduna ait geçerli kanıtları tekrarlamadan, devir teyidinden sonra PR'ın güncel HEAD CI sonucunu yeniden kontrol et. Aşama 7 için ayrı kullanıcı talimatı gerekiyor.

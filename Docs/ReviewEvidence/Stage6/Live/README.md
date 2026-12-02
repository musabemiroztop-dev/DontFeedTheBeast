# Aşama 0–6 canlı kabul oturumu

- Tarih 2 Aralık 2026
- Kaynak `1b9c53f44806953797e3137a5453d20c220ddef0`
- Unity 6000.3.29f1, Windows, `Assets/_Game/Scenes/Gameplay.unity`
- Temiz geçici proje kopyası ve bu oturuma özel `DFTB_Audit_Only` ürün kimliği kullanıldı. Geçici Editor gözlem aracı profil değiştirme, saat kontrolü, AttackID ölçümü ve build için mevcut API'leri çağırdı. Araç kaynak dalına veya Player build'ine eklenmedi.
- Ham Editor ve Player kayıtları, geçici proje ve build: `%TEMP%/DFTB-stage6-live-f1c66c58/evidence`.

## İlk iki canlı tur

Editor içe aktarımı tamamladı, Gameplay açıldı ve Console ilk Play öncesinde ve ilk çıkışta 0 hata, 0 uyarı gösterdi. Sahne taramasında 10 kök, bir kamera, Player, GameClock ve Lokmacı Director bulundu. Eksik script sayısı 0. Gameplay etkin, SampleScene devre dışı. Bu tarama bütün Inspector referanslarını tek tek doğrulamıyor.

İlk canlı turda başlangıç 60 kg, açlık 20, enerji 100, sağlık 5. Açılışta ölçek ve tur saati sıfır. Sonra HUD ve yemekler göründü. GameClock Pause sırasında tur saati 4,79 sn ve açlık 22,39 değerinde sabit kaldı. Resume ve tur sıfırlamasından sonraki açılış gözlendi. İlk fiziksel tuş denemeleri kısa darbelerdi. WASD konum değişikliği için yeterli kanıt vermedi.

Yalnız oyun içindeki model seçimi ve fiziksel temasla oluşan [ilk on saldırı](live-attacks.csv) için iki profilde de AttackID, Q, ziyaret ve eğitim sayaçları kaydedildi. Eğitimsiz 0 → 5, ön eğitimli 108 → 113 oldu. Her iki profil A1, A2 ve A3 seçti. Örneklenen on saldırı isabetti ve her ID için bir ziyaret ile bir eğitim artışı görüldü. Bu iki tur, önceki karşılaştırma deneyine ek ölçümdür. Kaçma ve kesme etkisini ya da model üstünlüğünü bu on örnek göstermez.

İki tur da beş fiziksel isabetle ölümle bitti. İki ayrı kişisel dosya terminal adımı içeriyordu. İlk kişisel profil Play yeniden açıldığında 5 güncellemeyle yüklendi. [Kimlik, sayaç ve SHA-256](profile-checkpoints.txt)

İlk açılıştaki yakalama denemesi zaman aşımına uğradı. Tam Editor açılınca yakalama çalıştı. Geçici ölçüm aracında komut dosyası okunurken bir paylaşım hatası oluştu, komutu önce ayrı ada taşıyacak şekilde kopyada düzeltildi. Uygulama kaynak kodu değişmedi.

[Ekran görüntüsü · açılış](02-first-play.jpg) · [Gameplay ve HUD](03-gameplay-input.jpg) · [Lokmacı ve hasar](04-lokmaci.jpg) · [İlk Play çıkışı](05-play-exit.jpg)


## Windows x64 Development Player

`Gameplay.unity` tek etkin sahne olarak paketlendi. Unity Build Report `Succeeded`, 0 hata, 486 uyarı, 217.202.691 bayt bildirdi. Editor logunda 485 shader uyarısı görüldü. Örnekler Inference Engine/Sentis signed/unsigned, integer-modulus ve ConvGeneric türev uyarılarıydı. Tam uyarı envanteri ham Editor logunda.

`Stage6.exe` pencere modunda 1280 × 720 açıldı ve kendi penceresi oluştu. Player logu Unity 6000.3.29f1, D3D12, PhysX, Input System ve normal kapanışı kaydetti. Player çalışırken izole eğitimsiz profil 5 → 10 oldu. Ön eğitimli dosya 113'te kaldı. Bu kayıt Windows Player'da oyun döngüsü ve öğrenmenin çalıştığını doğruluyor. Pencere yakalama ön plandaki uygulamayı görüntülediği için geçerli Player ekran görüntüsü alınamadı. [Build ve Player kanıt özeti](windows-validation.txt)

## Windows build uyarılarının sınıflandırması

Build Report'taki 486 toplam uyarının 485'i Editor logunda shader uyarısı olarak eşlendi. Bunların 460'ı Inference Engine 2.6.1 içindeki `ConvGeneric.compute` varyantı, 25'i aynı paketin `Hidden/Sentis/*` shader'ları. Son 1 kayıt ham logda kesin olarak sınıflandırılamadı. Eşlenen uyarılar arasında proje shader'ı veya URP shader'ı görünmedi.

Aşama 6 Q-Learning kaynaklarında Inference Engine/Sentis çağrısı yok. Paket manifestinde Inference Engine doğrudan bağımlılık. Build ve çalışma zamanı geçti. Paket kaldırılmadı. Windows Player'ın doğru penceresinden grafik kabulü ayrı kontrol olarak açık.

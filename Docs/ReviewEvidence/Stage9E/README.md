# 9E · Windows dağıtımı ve yayın kabulü

## Yerel yayın adayı · 15 Aralık 2026

- Unity 6000.3.29f1 ile Windows x64 Release üretildi. Kaynak `2813fd2f7ce1726b7f296915d3a57f696e5e71d9`. İki FBX'te yalnız gömülü yerel kullanıcı alanı eşit bayt uzunluğuyla anonimleştirildi. Kod, geometri, rig ve animasyon verileri korunuyor.
- `DontFeedTheBeast-Windows-x64-v1.0.zip`, 63.971.813 bayt, 207 dosya. SHA-256 `99C15086786B24F154BAC630DA4D4B53A5C924D0F99C1E754556D70D7DEEE882`. Arşiv bütünlüğü ve dosya hash'leri doğrulandı. Kişisel AI verileri, yerel proje ayarları ve geliştirme çıktıları paket dışında kaldı.
- Arşivden çıkarılan EXE, kayıtlı ekran tercihleri geçici olarak ayrıldığında ve çözünürlük argümanı verilmeden 2560×1600 kenarlıksız açıldı. Windows Player yanıt verdi. Kişisel AI dosyaları ve ses ayarları eşleşti. Önceki ekran tercihleri geri yüklendi.
- Anthousai ve HonorHunter Foley kaynakları CC0 1.0. Özgün müzik ve karakter kredileri, ilgili Unity paket bildirimleri ve tam sürümle eşleşen [Unity Windows Mono yayın bildirimleri](https://unity.com/releases/editor/whats-new/6000.3.29f1#third-party-notices) ZIP içinde `ThirdPartyNotices` altında bulunur.
- 42 test raporunun XML'i doğrulandı. Yerel kullanıcı adları, bilgisayar adı alanları ve bir GDD dosyasındaki yazar meta verisi anonimleştirildi. Teknik proje yolları tutuldu. Korunan Git geçmişinde önceki yerel kimlik alanları ve kişisel e-posta adresleri hâlâ erişilebilir. Kamuya açma onayı ve itch.io kabulü aşağıda kayıtlıdır.

## Yayın adayı yeniden doğrulaması

- Windows ZIP yeniden derleme yapılmadan doğrulandı. 207 dosyanın CRC kontrolü ve SHA-256 eşleşti. Normal Player sahneleri ve sürümle eşleşen Unity Windows Mono bildirimleri arşivde. Kişisel AI dosyaları, PDB, yerel proje ayarları ve derleme logları arşiv dışında.
- Anthousai ve HonorHunter kayıtlarının CC0 lisansı [elma](https://freesound.org/people/Anthousai/sounds/398756/) ve [domates](https://freesound.org/people/HonorHunter/sounds/271666/) kaynaklarından doğrulandı. ZIP ilgili Unity paket lisanslarını ve 6000.3.29f1 Windows Mono bildirimlerini içeriyor. Resmî bildirim Mono, DirectML ve Direct3D 12 bileşenlerini de kapsıyor.
- Güncel değişikliklerde 42 test raporu ayrıştırıldı. İki FBX byte karşılaştırmasında farklar anonimleştirme alanlarıyla sınırlı. Zararsız teknik yollar korundu.
- Yeniden doğrulama sırasında GitHub yayını ekip onayını bekliyordu. Daha sonra alınan onay ve kullanıcı kabulü aşağıda kayıtlıdır.

## Yayın ve kullanıcı kabulü

- GitHub deposu ortak onayla herkese açıldı ve oturum açmadan erişim doğrulandı. [Ortak onay](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43#issuecomment-7746058692)
- Musab, yayımlanan Windows x64 oyununu itch.io üzerinden indirdiğini ve başarıyla çalıştırdığını bildirdi. 9E kullanıcı kabulü tamamlandı. Bağımsız oturum açmadan sayfa erişimi HTTP 200 döndürdü. [itch.io oyun sayfası](https://musabemiroztop.itch.io/dont-feed-the-beast)
- 9F kapsamında 4:29 uzunluğundaki video yayımlandı. YouTube oynatılabilirlik kontrolü oturum açmadan geçti. LinkedIn paylaşımı bekliyor. [Oynanış videosu](https://www.youtube.com/watch?v=x4AwnhSWK3w)

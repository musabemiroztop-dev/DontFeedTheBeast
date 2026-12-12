# 8C ve 8D · Kullanıcı dinlemesi sonrası düzeltme

Musab önceki Windows sürümünde Festival Arenası, yürüme ve koşma seslerini beğendi. Fiziksel Escape ile seslerin ve müziğin durduğunu, Devam Et, Yeniden Başlat ve Ana Menüye Dön akışlarını doğruladı. Bu değerlendirme önceki derlemeye aittir. Bu aşamada yeni efektlerin kullanıcı incelemesi henüz yapılmamıştı.

| Olay | Yeni ses yaklaşımı |
| --- | --- |
| Eat | Gerçek elma ısırığı, iki kısa çiğneme ve komik yutma. |
| Dodge · Shoulder Bash · Belly Slam | Kısa hareketli hava bandı · kuru ahşap darbesi · ağır elastik gövde vuruşu. |
| Shockwave · Şef Hit ve Death | Aralıklı rezonans halkaları · kısa pes formant · alçalan çizgi film kapanışı. |
| A1 fırlatma ve çarpma | Yay gerilimi ve geri salınım · kayıtlı domates teması. |
| A2 uyarı ve patlama | Art arda dört bronz vuruş · bas, granüler kırıntılar ve ıslak patlama katmanı. |
| A3 hazırlık, hücum ve isabet | Sürekli yükselen gerginlik · kalın hava geçişi · levha ve gövde çarpması. |
| Lokmacı Hit ve Death | Seramik çatırtı · alçalan, ıslak katmanlı kapanış. |

Festival Arenası, Walk ve Sprint WAV SHA-256 değerleri eşleşti. Menü düğmesi ve sonuç klipleri de korundu. Aynı Festival Arenası döngüsü ana menüde tek kaynakla %10,5 kanal kazancında başlar. Gameplay kazancı %24 ve davranışı korunur. Müzik ve Genel ayarları iki sahnede de çalışır. Kayıt ve üretim ayrıntıları [ses kaynakları](../Stage8C/Credits.md) belgesindedir.

A1 yaylı fırlatma/ıslak temas, A2 dört vuruşlu uyarı ve A3 sürekli yükseliş farklı zaman ve tını yapıları kullanır. Dosyalar 24 kHz mono PCM olarak ölçüldü. Bu ölçümleri proje sahibinin aşağıda kaydedilen Windows dinlemesi izledi.

## Teknik doğrulama

Unity 6000.3.29f1 hedefli PlayMode 9/9 ve EditMode 1/1. Gerçek A1–A3 olayları ile ses sırası, tek isabet ve tek AI öğrenme güncellemesi geçti. Menü ve Gameplay tek kaynak kullanıyor, ses ayarları ayrılıyor, pause ve resume döngü konumunu koruyor. Yeni Windows x64 derlemesi D3D11’de sekiz saniyelik açılış kontrolünü geçti. Altı kişisel AI dosyasının SHA-256 değerleri eşleşti. Önceki Windows derlemeleri korundu. Yeni seslerin dinleme kabulü bu teknik koşuların kapsamı dışındadır.

## Son Windows denemesi · 12 Aralık 2026

**8C ve 8D COMPLETED.** Musab Şef ve Lokmacı saldırı efektleri, yemek, yürüyüş ve koşu, Gameplay ve ana menü müziği, pause/resume/restart ve menüye dönüşü bizzat oynayarak kabul etti. MainMenu kamerasındaki eksik AudioListener, düzeltme öncesi testte yeniden üretildi. Menü kazancı %16’ya çıkarıldı. Gameplay %24 ve tek müzik kaynağı korundu. Unity PlayMode 4/4, efektler kapalıyken menü müzik sinyali, Windows x64 derlemesi ve Project CI geçti. [Onaylı commit](https://github.com/musabemiroztop-dev/DontFeedTheBeast/commit/638acb01d5a90e5de824ac61fc21330b3489ce71) · [Project CI](https://github.com/musabemiroztop-dev/DontFeedTheBeast/actions/runs/48981541866).

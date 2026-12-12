# 8C ve 8D · Kullanıcı dinlemesi sonrası düzeltme

Musab önceki Windows sürümünde Festival Arenası, yürüme ve koşma seslerini beğendi. Fiziksel Escape ile seslerin ve müziğin durduğunu, Devam Et, Yeniden Başlat ve Ana Menüye Dön akışlarını doğruladı. Bu değerlendirme önceki derlemeye aittir. Yeni efektlerin kullanıcı incelemesi açıktır.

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

A1 yaylı fırlatma/ıslak temas, A2 dört vuruşlu uyarı ve A3 sürekli yükseliş farklı zaman ve tını yapıları kullanır. Dosyalar 24 kHz mono PCM olarak ölçüldü. İşitsel kabul proje sahibinin yeni Windows derlemesini dinlemesini bekliyor.

## Teknik doğrulama

Unity 6000.3.29f1 hedefli PlayMode 9/9 ve EditMode 1/1. Gerçek A1–A3 olayları ile ses sırası, tek isabet ve tek AI öğrenme güncellemesi geçti. Menü ve Gameplay tek kaynak kullanıyor, ses ayarları ayrılıyor, pause ve resume döngü konumunu koruyor. Yeni Windows x64 derlemesi D3D11’de sekiz saniyelik açılış kontrolünü geçti. Altı kişisel AI dosyasının SHA-256 değerleri eşleşti. Önceki Windows derlemeleri korundu. Yeni seslerin dinleme kabulü bu teknik koşuların kapsamı dışındadır.

# Aşama 8D · Arka plan müziği

[Issue #27](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27) · [Kaynak ve lisans](Credits.md)

## Parça

**Festival Arenası** 120 BPM, 4/4 ve 32 ölçü. 64 saniyelik özgün parça, kamışlı çalgı benzeri melodiyi telli eşlik, bas, pirinç vurguları ve davul/tef katmanlarıyla taşır. A–B–C–A dönüşünde D minör, F majör ve kısa bir Doryen bölüm var.

24 kHz stereo PCM. Üretim betiği uzayan notaları ve oda yansımalarını döngü başına sarar. Her kanalda tam 1.536.000 örnek vardır. Son örnekten ilke fark sol kanalda 29, sağ kanalda 31 adet 16 bit PCM birimidir.

## Unity

Gameplay yüklenince mevcut AudioDirector içindeki beşinci AudioSource başlar. Dört 8C SFX kanalı aynı olaylarla çalışır. Müzik kazancı Music ayarının %24’ü ile sınırlıdır. Efekt ayarı SFX kanallarını, Genel AudioListener üzerinden ikisini kontrol eder. Music sıfırda kaynak konumunu korur. Pause aynı AudioListener ile müziği de tutar. Gameplay sahnesi kaldırılınca o tura ait müzik durur. Yeni tur aynı kaynağı baştan kullanır.

İşitsel inceleme için ayrı Windows x64 deneme derlemesi hazırlanır. Kulaklık veya hoparlörle kullanıcı dinlemesi, teknik döngü ve kanal testlerinden ayrı kaydedilir.

## Teknik doğrulama

Unity 6000.3.29f1 PlayMode 5/5, EditMode 1/1, .NET Release 82/82. PlayMode normal Gameplay'de başlama, döngü konumu, Music/SFX/Master ayrımı, ayar ekranının yeniden açılması, pause ve resume, gerçek tekrar ve menüye dönüş düğmelerini kapsadı. 8C dört SFX kanalı ve örnek olay yönlendirmesi geçti. EditMode stereo PCM ve döngüde ilk/son örnekleri kontrol etti. Son hedefli koşularda atlama veya başarısızlık yok.

## Kullanıcı dinlemesi sonrası

[Ayarlanan efektler ve ana menü müziği](ListeningReview.md). MainMenu aynı Festival Arenası kaynağını daha düşük kazançta çalar. Gameplay kaynağı ve klibi aynıdır.

## Nihai işitsel kabul · 12 Aralık 2026

**8D COMPLETED.** Musab final Windows deneme sürümünde Gameplay ve ana menü müziğini, pause/resume/restart ve ana menüye dönüşü kabul etti. [Son menü düzeltmesi ve dinleme kaydı](ListeningReview.md) · [Birleştirilen PR #33](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/33).

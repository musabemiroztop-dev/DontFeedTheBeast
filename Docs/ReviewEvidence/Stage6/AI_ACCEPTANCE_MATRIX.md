# Aşama 6 · AI kabul matrisi

| İş | Gereksinim ve dosya | Test veya kanıt | Durum / kalan engel |
|---|---|---|---|
| AI-06 | `AIProfileSession`, `PlayModeAIProfileIsolation`, `LokmaciDirector`. Yol aktivasyondan önce seçilir, Director onu saklar, geç kapanış aynı yolu kullanır. | İzolasyon, geç unload, normal → test, A → B ve re-enable. Editör PlayMode çıkışında global test yolu temizlenir. | Yerel doğrulama [test kaydında](TEST_RESULTS.md). Aynı domainde paralel test garantisi yok. Önceki kabul commit'leri uzak main'e gönderilmemiş. |
| AI-02 | `QProfileRepository`. Dosya amacı, gömülü profil kimliği, şema/model ve boyutlar. Base koruması. | `AIProfileTests` yabancı primary/backup/base testleri. | Yerel doğrulama [test kaydında](TEST_RESULTS.md). |
| AI-03 | `QProfileRepository`. Güvenli staging, flush, atomik replace, geçerli backup, tek yazıcı. | Bozuk primary, başarısız replace, eşzamanlı yazar ve geçici dosya testleri. | Windows test kapsamı [test kaydında](TEST_RESULTS.md). Gerçek diski doldurma, güç kesintisi ve diğer işletim sistemi dosya sistemleri denenmedi. |
| AI-04 | `LokmaciDirector.OnAttackResolved` terminal checkpoint. Saldırı dışı ölümde teknik iptal. | Gerçek Gameplay öldürücü saldırı, terminal Q/ziyaret/sayaç disk eşitliği, tek ölüm olayı. | [Test kaydı](TEST_RESULTS.md). |
| AI-05 | `LokmaciDirector.SetProfile`. Önceki profil kaydı, güvenli geçiş, teknik iptal ve bağımsız politika geçmişi. | İki yönlü geçiş, aktif AttackID iptali ve yazma hatası testi. | [Test kaydı](TEST_RESULTS.md). Menü bağlantısı Aşama 7 kapsamı. |
| EN-01/03 | `DashAttack`, `LokmaciEnemy.GetValidActions`. Aynı collider, gerçek süpürme, uyarı ve engel. | `LokmaciTests` gerçek A1/A2/A3, şerit, uzun kare, katı engel, kesilme, pause ve reset. | [Test kaydı](TEST_RESULTS.md). Ardışık Game View kareleri sonra. |
| AI-01 | Ders GDD §10.2, gerçek Unity saldırıları, ayrı rotalar, Q/ziyaret/sayı delili. | `AIProfilePlayModeTests.Learning`, [deney kapsamı](../../AI_Evaluation.md). | 108 eğitim ve ayrı 72 değerlendirme saldırısı doğrulandı. Model yerel pakette. İnsan oynanışı ve bağımsız kabul bekliyor. |
| Aşama 0–6 | Teknik bütünleşme, P0 kanıtı, GitHub incelemesi ve oynanış kabulü. | [Denetim](FULL_AUDIT_REPORT.md), [testler](TEST_RESULTS.md), [sonraki GUI kontrolleri](COMPUTER_USE_FOLLOWUP.md). | Resmî kabul bekliyor. |

Issue #22'nin sahipliği değişmedi. Aşama 7 geliştirmesi başlatılmadı.

## Canlı ek kanıt

AI-01 için iki gerçek Editor turunda on fiziksel isabet, benzersiz AttackID, önce/sonra Q, ziyaret ve eğitim sayacı kaydedildi. AI-04 için her profilin ölümcül son güncellemesi ayrı kişisel dosyasında bulundu. AI-05 için eğitimsizden eğitimliye geçiş görüldü. Ters geçiş ve aktif saldırı iptali önceki otomatik kanıtta bulunuyor. AI-06 için bu oturumun kayıtları benzersiz ürün dizinine yönlendi. EN-01/03 için üç canlı hasar sonucu var, telegraph, aktif safha ve karşı oyun görüntüleri bekliyor. AI-02 ve AI-03 için önceki otomatik regresyon kanıtı geçerli. [Canlı kanıtlar](Live/README.md)

## Nihai canlı ek kanıt

A1 yanal kaçış, A2 yürüme ve A3 dodge `Missed`. Belly Slam ile A3 `Interrupted`. Üç saldırı için telegraph ve aktif safha kareleri var. İzole kontrollü denemelerde her geçerli AttackID tek ziyaret ve eğitim artışı üretti. Aktif saldırı sırasında profil değişimi aynı AttackID'yi teknik iptalle kapattı. İki yön, iki kişisel kaydın yüklenmesi, önceki ölüm checkpoint'leri ve ayrı dizinde bozuk primary'den yedeğe dönüş gözlendi. Paket base SHA-256 aynı kaldı. [Kareler ve telemetri](Live/Final/README.md)

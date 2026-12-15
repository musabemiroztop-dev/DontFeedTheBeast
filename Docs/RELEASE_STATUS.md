# Güncel teslim kontrol noktası — 15 Aralık 2026

**9D COMPLETED; 9E IN_PROGRESS.** Teknik oyun ve Windows paketi hazırdır. Kamuya açık yayın, video, LinkedIn ve bireysel Ekampüs teslimi henüz doğrulanmadı.

- Son teknik kabul main: `d0a219d4d2dca94a919c5b056a767a60865e7385` ([PR #42](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/42)).
- 9E Windows paketinin kaynak commit'i `2813fd2f7ce1726b7f296915d3a57f696e5e71d9`. 9D'nin arşiv kaydı kendi kabul belgesinde korunuyor.
- [9E Issue #43](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43): tek aktif iş; Musab Emir Öztop. [Genel yetki](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581548290) ve [merge yetkisi](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/27#issuecomment-7581574668) geçerli; nihai yayın istisnası korunur.

| Aşama | Durum | PR / kanıt |
| --- | --- | --- |
| 0–7 | COMPLETED | [Ortak sıra](SHARED_TASK_QUEUE.md) |
| 8A Şef | COMPLETED | [#30](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/30) · [Kabul](ReviewEvidence/Stage8A/README.md) |
| 8B Lokmacı | COMPLETED | [#31](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/31) · [Kabul](ReviewEvidence/Stage8B/README.md) |
| 8C SFX | COMPLETED | [#32](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/32) · [Kabul](ReviewEvidence/Stage8C/README.md) |
| 8D Müzik | COMPLETED | [#33](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/33) · [Kabul](ReviewEvidence/Stage8D/README.md) |
| 8E Bütünleşik kabul | COMPLETED | [#35](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/35) · [Kabul](ReviewEvidence/Stage8E/README.md) |
| 9A AI/F3 | COMPLETED | [#36](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/36) · [Kabul](ReviewEvidence/Stage9A/README.md) |
| 9B Menü/pause | COMPLETED | [#38](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/38) · [Kabul](ReviewEvidence/Stage9B/README.md) |
| 9C Regresyon | COMPLETED | [#40](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/40) · [Kabul](ReviewEvidence/Stage9C/README.md) |
| 9D Windows | COMPLETED | [#42](https://github.com/musabemiroztop-dev/DontFeedTheBeast/pull/42) · [Kabul](ReviewEvidence/Stage9D/README.md) |
| 9E GitHub/oyun yayını | IN_PROGRESS | [#43](https://github.com/musabemiroztop-dev/DontFeedTheBeast/issues/43); yayın onayı ve dış erişim açık |
| 9F Video/LinkedIn | BLOCKED | 9E sonrası |
| 9G Nihai teslim | BLOCKED | 9E/9F ve bireysel teslim |

## Rubrik için teknik kanıt

| Kriter | Puan | Teknik kabul kaynağı |
| --- | ---: | --- |
| A1 | 20 | [9A](ReviewEvidence/Stage9A/README.md) |
| A2 | 20 | [9A](ReviewEvidence/Stage9A/README.md) |
| A3 | 20 | [9A](ReviewEvidence/Stage9A/README.md) |
| Ana menü | 5 | [9B](ReviewEvidence/Stage9B/README.md) |
| Pause | 10 | [9B](ReviewEvidence/Stage9B/README.md) |
| Olay sesleri | 10 | [8C](ReviewEvidence/Stage8C/README.md), [8E](ReviewEvidence/Stage8E/README.md) |
| Müzik | 5 | [8D](ReviewEvidence/Stage8D/README.md) |
| Animasyon | 10 | [8E](ReviewEvidence/Stage8E/README.md) |

Toplam rubrik 100 puandır; gerçek notu öğretim görevlisi belirler. Teknik kabul, kamuya açık teslim şartlarının tamamlandığı anlamına gelmez.

## Paket ve kanıt

- `DontFeedTheBeast-Windows-x64-v1.0.zip`: 63.971.813 bayt; 207 dosya.
- SHA-256: `99C15086786B24F154BAC630DA4D4B53A5C924D0F99C1E754556D70D7DEEE882`.
- [9D kabulü](ReviewEvidence/Stage9D/README.md): 0 derleme hatası, 485 sınıflandırılmış shader uyarısı, fiziksel çevrimdışı/F3/ESC kullanıcı kabulü, menüden çıkış ve ayrı EXE oturumunda 5 öğrenmenin geri yüklenmesi.
- [9C kabulü](ReviewEvidence/Stage9C/README.md): 248 farklı kontrol; PlayMode ilk 89/90 ve düzeltme sonrası hedefli 2/2. Tek son tam koşu iddiası yok.
- 9E paketinin SHA-256 değeri, arşiv içeriği ve çıkarılan EXE'nin 2560×1600 kenarlıksız temiz açılışı doğrulandı. ZIP yerelde tutuluyor. Dışarıdan indirme kontrolü yayın onayı bekliyor. [9E doğrulama](ReviewEvidence/Stage9E/README.md#yerel-yayın-adayı--15-aralık-2026).

## Yayın ve teslim kapıları

- [x] Teknik Windows paketi ve kabul kaydı.
- [x] README ve en az iki gerçek Gameplay görüntüsü.
- [x] Yerel 9E ZIP bütünlüğü, temiz açılış ve dağıtılan üçüncü taraf bildirimleri doğrulandı.
- [ ] Kamuya açık GitHub için geçmiş gizliliği. Geçmişte kalan kişisel e-posta ve yerel kimlik verileri nedeniyle bekliyor.
- [ ] Proje sahibinin ayrı nihai yayın onayı.
- [ ] Herkese açık GitHub ve itch.io/denk oyun indirme URL'si; oturum kapalıyken doğrulama.
- [ ] 2–5 dakikalık herkese açık gerçek Gameplay videosu.
- [ ] LinkedIn ekip gönderisi ve README bağlantılarının doğrulanması.
- [ ] Her iki ekip üyesinin Ekampüs'e GitHub ve LinkedIn URL'lerini ayrı ayrı göndermesi; son resmî ders duyurusu esas.

[9E yayın taslağı](ReviewEvidence/Stage9E/README.md) · [Ders GDD](Dont_Feed_The_Beast_BLM0364_Ders_Projesi_GDD_v1_0.md)

Kozmetik iyileştirmeler teslim sonrasına bırakılmıştır. Mevcut kabul edilmiş oyun kodu, varlıklar, testler ve kişisel veriler korunur. Yeni build ancak gerçek engel ortaya çıkarsa alınır.

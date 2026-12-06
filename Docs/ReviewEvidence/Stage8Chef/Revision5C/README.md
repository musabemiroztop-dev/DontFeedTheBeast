# Şef Revizyon 5C · Ölçüm altyapısı düzeltmesi

Bu klasör, Revizyon 5B'nin gerçek Gameplay kaydını yeniden yorumlamak için eklenen ölçüm mantığı ve sentetik regresyon testlerini içerir. 5A Blender/FBX modeli, rig, Shape Keys, Idle/Walk klipleri, Gameplay sahnesi ve AI kayıtları değiştirilmemiştir.

## Yapılan değişiklikler

- `../Revision5B/summarize_gait.py` temas pencerelerini yalnızca `anim_state == Walk`, `anim_transition == 0` ve `contact == 1` örneklerinden oluşturur.
- Idle, geçiş ve swing örnekleri pencereyi sonlandırır. Üç örnekten kısa parçalar ölçüm dışıdır.
- Örnekleme boşluğu `real_time_s` farkından hesaplanır. 50 ms üzerindeki boşluk pencereyi böler.
- Özet, pencere başına en büyük taban gezintisi, net taban yer değiştirmesi, kök yer değiştirmesi, temas süresi, stance içi örnekleme aralığı ve faz/ayak bazında gerçek zaman örnekleme aralığını ayrı raporlar.
- `test_summarize_gait.py` Idle/transition filtresi, swing ayrımı, uzun gerçek zaman boşluğu, dönüşte XZ vektörü ve kısa temas parçaları için sentetik testler içerir.

## Sentetik doğrulama

Yerel Python harness'inde aynı pencereleme ve metrik fonksiyonları altı senaryoyla kontrol edildi:

| Senaryo | Sonuç |
|---|---|
| Idle ve transition örneklerinin dışlanması | Geçti |
| Swing örneğinin stance penceresini kesmesi | Geçti |
| 50 ms üzeri gerçek zaman boşluğu | Geçti |
| Dönüşte XZ düzleminde kök/taban yer değiştirmesi | Geçti |
| Üç örnekten kısa temas parçasının reddi | Geçti |
| Özet CSV'sinde yalnız stance ölçümü ve gerçek zaman aralığı | Geçti |

**Sonuç: 6/6 sentetik test geçti.** Bu sonuç Unity EditMode/PlayMode veya GitHub Actions CI sonucu değildir.

## Ölçüm sınırları ve sonraki doğrulama

- Ham 5B kaydındaki `contact` bayrağı, `CharacterController.isGrounded` ve taban boşluğu için ±25 mm toleransla üretilmiştir. Yeni özetleyici animasyon geçişlerini filtrelese de bu kaynak temas bayrağının fiziksel doğruluğunu tek başına iyileştirmez.
- Bu nedenle `max_stance_excursion_m` hâlâ mevcut temas tahminine bağlıdır; gerçek stance fazı olarak kesin kabul edilmemelidir.
- Eski 5B CSV yeniden analizinde düz yürüyüş gerçek zaman örnekleme aralığı medyanı yaklaşık 8,6 ms, maksimumu yaklaşık 11,5 ms ölçülmüştür. Bu yalnızca eski kaydın örnekleme yoğunluğudur.
- Eski 1× düz yürüyüş kaydında filtrelenmiş en yüksek taban gezintileri 60 kg'da yaklaşık 4,52 m, 500 kg'da 2,44 m, 1.000 kg'da 2,21 m ve 2.000 kg'da 2,12 m'dir. Bunlar yeni koşu değil, eski CSV'nin yeni filtreyle yeniden hesaplanmış tanı değerleridir.
- Hız değişimi ve dönüşteki temas örnekleri ile yeni raporun tamamı, Unity 6000.3.29f1 PlayMode'da yeni gerçek Gameplay kaydı alınarak doğrulanmalıdır.
- Üretim Animator, FBX animasyon klipleri, PlayerMovement, Gameplay sahnesi veya prefab üzerinde adım uyumu düzeltmesi henüz yapılmamıştır. Gerçek temas yöntemi ve 1× temel ölçüm doğrulanmadan üretim davranışı değiştirilmemelidir.
- Donanım FPS ve Windows Player performansı ölçülmemiştir.

## Tekrar çalıştırma

Python 3 ile:

```text
python -m unittest discover -s Docs/ReviewEvidence/Stage8Chef/Revision5C -v
python Docs/ReviewEvidence/Stage8Chef/Revision5B/summarize_gait.py <çıktı.csv> <baseline-frames.csv> <cadence_probe-frames.csv>
```

Unity PlayMode kaydı için Revizyon 5B README'sindeki Unity 6000.3.29f1 test komutu ve izole çıktı dizini kullanılır. Yeni baseline ve kadans karşılaştırması ayrı oturumlarda alınmalıdır.

## Bağımsız temas sinyalleri · yeni PlayMode kaydı

`ChefGameplayGaitTests` CSV çıktısına şu iki ayrı alan eklendi:

- `controller_grounded`: oyuncu `CharacterController.isGrounded` değeri.
- `floor_hit`: taban işaretinin altından gerçek Floor collider'ına yapılan ışının geçerli, yukarı bakan yüzey kesişimi bulup bulmadığı.

Bir stance örneği artık Walk durumunda, geçiş dışında, `controller_grounded == 1`, `floor_hit == 1` ve birleşik `contact == 1` olduğunda kabul edilir. Eski CSV dosyalarıyla geriye dönük analiz için iki yeni alan yoksa eski kayıt biçimi kabul edilir.

Bu alanlar temas kararının hangi bileşenden geldiğini teşhis etmeye yardım eder; hâlâ gerçek kuvvet/ayak basıncı sensörü değildir. Yeni CSV alınmadan 5B verisine bu alanlar eklenmiş gibi davranılmamalıdır.

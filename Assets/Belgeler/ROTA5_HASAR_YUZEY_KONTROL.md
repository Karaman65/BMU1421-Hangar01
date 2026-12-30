# Rota5 hasar, imha ve yüzey efektleri — 23.10.2026

## Güncel varsayılan / Inspector
AA120 can; oyuncu mermisi12 hasar:10 gerçek isabet. Depo100 can; mermi çarpanı2/3:
8 hasar/isabet,13 gerçek isabet. enCokCan, hasar ve mermiHasarCarpani ayarlanabilir.
Dört depoda sadeceBomba=false: mermi imhası AÇIK. Sıkı föy modu için her deponun
Rota5MuhimmatDeposu > sadeceBomba alanını true yap. Önceki raporlardaki bomba-only
varsayılanı artık geçerli değildir. Bomba kapasitesi/ikmal/timer/puan değerleri değişmedi.

Depo MermiVur mevcut can/tek YokOldu olayını kullanır. Mevcut görev yöneticisi100 puanı
ve4 hedef sayacını yönetmeye devam eder. Tek projectile tekrar hasar uygulamaz;
ölü hedef hasar/puan/patlama tekrarlamaz. Mermi modu ile dört depo400 puanla görevi bitirir.
AA imhasında silah/radar/ses sensörü kapanır, koyu renkli enkaz kalır.
Depo imhasında görseller/collider kapanır. İki türde tek mevcut fire/smoke/debris/shock
VFX üreticisi yeniden kullanılır. Hedef patlamaları hasar veya bomba olayı üretmez.
Bomba hasar yolu BombaVur ile canlı depoyu anında öldürür; mevcut bomba VFX'i kullanılır,
ikinci hedef patlaması eklenmez. Uçuş/Euler/swept bomba hareketi değiştirilmedi.

## Yüzey efektleri
Rota5Yuzey: Toprak/Kaya/Metal/Su override. Terrain otomatik Toprak; AA/depo Metal;
diğer katı collider varsayılan Kaya. Pist Kaya olarak etiketlendi; layer/collider ayarı değişmedi.
Toprak: kahverengi parçacık/toz ve küçük iz. Kaya/beton: açık toz/parçacık ve küçük iz.
Metal: parlak kısa kıvılcım/flash. Su: açık mavi sıçrama. Normal darbeler büyük patlama üretmez.
Efekt actual hit.point + normal*0.025 konumunda, normale dönük.12 sabit havuz yuvası,
yuva başına iki ParticleSystem,1.2 saniyelik yaşam; eskiler temizlenip yeniden kullanılır.
Küçük darbede en çok16 parçacık,12 ses kaynağı; anlık yoğun ateş slot sayısını büyütmez.
Normal16 mermi/sn ateşte yaklaşık3 eşzamanlı kısa ses. Sesler özgün prosedürel noise+sine,
mesafeye bağlı3D attenuation. Dış ses dosyası veya kaynağı uydurulmadı.
Mevcut URP FireAdditive/SmokeAlpha kullanıldı; yalnız ImpactMark.mat yeni.

## Gerçek çalıştırılan kontroller
PASS: Unity6000.3.22f1 runtime/Editor derleme; Editor kurulumunun iki çalıştırılması.
PASS:9 AA isabeti sonrası12 can,10. isabette silah/sensör kapalı ve bir patlama.
PASS:12 depo isabeti sonrası4 can,13. isabette tek100 puan/tek hedef/tek patlama.
PASS: aynı projectile ve ölü hedef tekrarları ek hasar/patlama/puan üretmedi.
PASS: strict depo15 mermiye dayanıp hit marker üretmedi; gerçek bombayla anında imha oldu.
PASS: ayrı200HP çok-collider test deposu bombayla bir kez imha oldu. Eski test100 hasar
sonrası100HP bekliyordu; yeni anında-imha isteğine göre test beklentisi güncellendi.
PASS: dört depoya gerçek swept mermi çarpışmaları400 puan ve mission success üretti.
PASS: yüzey sınıfı/gerçek konum/normal;100 ardışık gerçek isabette en çok12 efekt, süre sonunda0.
PASS: gerçek Input System F tut/bırak; tracer genişliği/gerçek yol eşleşmesi ve200m ayarı korunur.
PASS: serbest MainMenu bölüm seçimi/Rota5 yükleme; mevcut bomba/ikmal/başarı/başarısızlık/restart regresyonları.
PASS: Play render görüntüleri açılıp incelendi: AA/depo patlaması, toprak/kaya/metal/su efektleri.
Testler kontrollü collider/mermi fixture'larıdır; insanla uçularak vurulmuş görev değildir.
NOT TESTED: manuel uçuş, uzak mesafede oyuncu görünürlük değerlendirmesi ve sesi dinleyerek dengeleme.
Su efekti test collider'ında çalıştı. Mevcut Sea yalnız görseldir, collider yok; okyanusa collider
eklenmedi (bomba/iniş fiziğini korumak için). Denizde gerçek gameplay sıçraması kurulmuş sayılmaz.
Doğrulama kopyasında aynı oyun paketleri var; opsiyonel AI Editor paketleri yok.

## Değişiklikler
Güncel: Rota5MuhimmatDeposu, Rota5DepoHasari (yalnız hasar iletimi), Rota5TopHasari,
Rota5OyuncuMermisi, Rota5KanatSilahlari (yalnız depo olayı iletimi), Rota5SilahGeriBildirim,
Rota5GorevKontrolu (yeni kurala göre bir test beklentisi), Rota5.unity.
Yeni: Rota5Yuzey, Rota5IsabetEfektleri, Rota5HasarYuzeyKontrolu (Editor-only test),
Editor/Rota5HasarYuzeyKurucu, ImpactMark.mat ve rapor/kanıtlar.
Rota2/Rota3/Rota4/FlightGame/MainMenu, Bomba.cs, PiP ve sarsıntı dosya hash'leri korundu.
Unity Assets > Refresh; Rota5'i yeniden aç. Kurulum kaydedildi.
H5 ZIP yalnız Assets/Packages/ProjectSettings; CRC ve kaynak/dosya SHA-256 doğrulanır.

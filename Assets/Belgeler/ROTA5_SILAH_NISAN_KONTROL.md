# Rota5 izler, yakınsama ve hasar bildirimi — 23.10.2026

## Neden / değişiklik
Eski tracer 0.055 m genişlik ve 5 m uzunlukta;780 m/s ile0.02 saniyede15.6 m atlıyordu.
Uzakta piksel altına düşen ince çizgiler ve kısa izler okunmayı zorlaştırıyordu.
Yeni URP Unlit sarı-turuncu HDR rengi; genişlik0.14 m, uzunluk12 m, görsel ömür0.8 s
Inspector ayarlı. Fiziksel ömür2 s kalır. Her çizgi yalnız gerçekten geçilmiş segmenti çizer;
çarpışmada uç noktası gerçek hit.point'te durur,0.04 s sonra silinir. Kamera kaynaklı hitscan yok.

Namlular aynı kanat konumlarında kaldı. Ayarlı200 m yakınsama noktası fizik kökünden ileriye
hesaplanır. Taşıyıcının nokta hızı hesaba katılarak toplam mermi hızı bu noktaya yöneltilir.
Nişangâh bu dünya noktasının kamera izdüşümünü izler.100 m'de iki kanadın izleri2.971 m ayrı,
200 m'de0.000 m ayrı ölçüldü. Nişangâh her mesafedeki iki mermiyi temsil edemez; yakın hedefte
kanat/paralaks farkı, hareketli hedefte uçuş süresi için oyuncu düzeltmesi gerekir.

Hasar alıcısı gerçekten uygulanan can kaybını döndürür. Yalnız pozitif hasar olayı0.2 s
isabet işareti ve2.5 s gerçek can göstergesi üretir. Ölü hedef/zemin/depo isabeti onay üretmez.
AA imhasında kısa duman ve darbe kıvılcımları; top ve sensörlerin durması korunur.
Depo canı/puan, bomba, PiP, menü, uçuş ve önceki sahneler değiştirilmedi.
Editor'da seçili silah yakınsama çizgileri; mermi gerçek isabet normalini Debug.DrawRay ile gösterir.

## Doğrulama
PASS: Unity6000.3.22f1 runtime/Editor derleme ve iki kez idempotent kurulum.
PASS: 18 odaklı Play kontrolü;100/200 m fiziksel atış/çizgi doğruluğu,
can120->96, gerçek hasar onayı, enkaza tekrar atışta sıfır onay,
TerrainCollider'ın hedefi kapatması, puan/bomba/depolar korunması.
PASS: mevcut F tut/bırak, dalış/dönüş, gerçek AA collider'ına hasar ve disable,
depo dokunulmazlığı, bomba/ikmal/görev/restart regresyonları.
PASS: gerçek Play render görüntüleri açılıp incelendi; izler, can göstergesi ve imha yazısı görüldü.
100/200 m ölçümleri kontrollü statik balistik hedef fixture'larıdır; insanla uçulmuş atış turu değildir.
Görsel testte uzaktaki izole alan kullanıldı; ufuk görünümü sahnenin normal uçuş bölgesini temsil etmez.
İlk denemedeki iki fixture hatası Rigidbody interpolation/transform senkronizasyonundan kaynaklandı;
test düzeneği düzeltildi, fizik kontrolleri ve render yeniden çalıştırıldı. Son failures=0.
NOT TESTED: insanla manuel nişan alma/oynanış hissi; farklı çözünürlük/donanımda değerlendirme.
Doğrulama kopyasında aynı oyun paketleri var; opsiyonel AI Editor paketleri yok.

## Dosyalar
Güncel: Rota5OyuncuMermisi.cs, Rota5KanatSilahlari.cs, Rota5TopHasari.cs,
Rota5.unity, Guns/PlayerBullet.prefab, Guns/Tracer.mat.
Yeni: Rota5SilahGeriBildirim.cs, Rota5SilahNisanKontrolu.cs (Editor-only),
Editor/Rota5SilahNisanKurucu.cs ve bu rapor/kanıtlar.
Unity Assets > Refresh; Rota5'i yeniden aç. Kurulum kaydedildi, menüyü çalıştırmak gerekmez.
İsteğe bağlı kurulum: Hangar 01 > Rota5 > Silah Nisan ve Isabet Geri Bildirimini Kur.
H5 ZIP yalnız Assets/Packages/ProjectSettings; CRC ve her dosyanın SHA-256 özeti doğrulanır.


## 23.10.2026 yeni hasar kuralı
Depolar varsayılan olarak13 mermiyle imha edilebilir ve normal100 puanı bir kez verir.
SadeceBomba seçeneği sıkı föy modunu geri getirir. AA10 isabet. Bomba anında imha eder.
Güncel testler/sınırlar: ROTA5_HASAR_YUZEY_KONTROL.md.

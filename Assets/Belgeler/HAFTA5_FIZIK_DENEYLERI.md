# Hafta5 — Sınır Hattı: fizik deneyleri

## Güncel görev uygulanabilirliği düzeltmesi — 20.10.2026

Önceki 1/4 başarısızlığı görev puanlama hatası değildi. Test pilotu hedef merkezini takip ederek,
yaklaşık30 m/s ve130 m AGL'deki yaklaşık154 m bomba önlemesini kuramıyor, ikinci hedef etrafında
dönüyordu. İlk düzeltme2/4'e ulaştı; ardından4 m altında sabit3° burun kaldıran iniş komutu
uçağı yüzdürüp pist sonuna taşıdı ve süre yetmedi. Ham eski kayıtlar tarihsel kanıttır.

### Yapılan sınırlı değişiklikler

- Dört depo iki düz hatta yerleştirildi: X/Z=(-260,435),(-260,715),(260,435),(260,715).
  Her hatta hedefler280 m aralıklı; Y zeminden3 m yukarıda merkezdir. Önceki zigzag kaldırıldı.
- Pistteki engel/görüş düzenini iyileştirmek için ilk top(45,0.502,390)'a taşındı ve girişe yönlendirildi.
  Üç top, algılama, saçılım, hasar ve ateş değerleri korundu; testte açık kaldılar.
- Editor-only pilot düz yaklaşma kurar ve yalnız gerçek bomba tahmini depoya isabet gösterdiğinde bırakır.
  İnişte hareketli süzülüş yolunun alçalma hızı kullanılır;5 m altında flare kilitlenir ve yaklaşık
  -0,8 m/s hedeflenir. Sabit3° yüzdürme kaldırıldı. Bu pilot oyuncu uçuş kontrolcüsü değildir.
- Motor/lift/drag, çarpışma, bomba fiziği, kapasite2, dört depo,180 s,+90 s ve ikmal koşulları değişmedi.
  Depo puanı100 olarak korundu. Testte puan/hedef yok etme veya ek süre çağrısıyla zafer üretilmedi.

### Gerçek Unity Play Mode uçuşları

| İlk süre s | Gerçek görev saati s | Depolar | İkmal | Can | Puan | Kalkış s | Sonuç |
|---|---|---|---|---|---|---|---|
| 180 | 239.086 | 4/4 | 1 | 100 | 400 | 4.911 | TÜM MÜHİMMAT DEPOLARI İMHA EDİLDİ |
| 150 | 150.000 | 2/4 | 0 | 100 | 200 | 4.887 | SÜRE DOLDU |

180 s başlangıçlı görev **gerçek uçuşla kazanıldı**. İlk bomba53,059 s, ikinci62,556 s;
gerçek pist teması164,648 s; ikmal169,168 s; üçüncü bomba224,546 s, dördüncü234,143 s.
Dört Euler/swept bomba isabeti239,086 s sonunda görevi bitirdi. Başlangıç180 s uzatılmadı;
üretim ikmalinin verdiği90 s ile toplam270 s bütçe oluştu,30,914 s kaldı.
İkmal anında hız0 ve Yerde=true;2 bomba geri geldi. İniş öncesi164,373 s örneğinde düşey hız
-0,805 m/s, ileri/toplam hız15,914 m/s; uçak zeminde frenleyip Z=51,293'te durdu. Can100 kaldı,
çakılma olmadı. Bu, gerçek temas ve üretim bekleme/ikmal koşullarıyla kontrollü iniş kanıtıdır.

150 s karşılaştırması aynı pilot ve haritada2/4 ve200 puanla süre aşımına uğradı; iniş/ikmale
yetişemedi. Daha zor ayarın başarısızlığı gizlenmedi; insan oyuncunun başarısızlığı varsayılmadı.

Denemeler Unity6000.3.22f1 Play Mode içinde input-only pilotla yapıldı, **insan oynanışı değildir**.
TimeScale4, fixedDeltaTime0,02 s. Uçak konumu/hızı/kuvveti, canı, hedef durumu ve görev saati uçuşta
enjekte edilmedi. Pilot gaz/pitch/A-D/fren girdileri ve gerçek Birak çağrısı kullandı. İlk sayaç
konfigürasyonu180/150 olarak deneme öncesinde seçildi. Test kopyası yalnız isteğe bağlı AI Editor
paketleri bakımından farklıdır; oyun paketleri aynıdır, asıl projenin paketleri değiştirilmedi.
Max kamera roll0,015°, max bank31,538°, pervane hareketi var. Q/E ve elle dalış/iniş testi NOT TESTED.
Bu rota düz uçuş bomba bırakma kullanır;45–70° tavsiye dalış penceresinde tam tur doğrulaması değildir.

52 ek kontrollü Play fixture PASS: iki askı, tek seferlik puan, gerçek bomba hasarı, ikmal sınırları,
başarı/timeout/can/çakılma ve gerçek Button/SceneManager restart. Bu fixture'lar konum/sensör
enjeksiyonu kullanır; yukarıdaki gerçek input-only rota uçuşlarından ayrı değerlendirilir.
Asıl Unity referanslarıyla runtime ve Editor derlemesi PASS; eksik sahne script/dependency yok.
Test sonrası180 s,0 puan,2 bomba,100 can,3 top, etkin dinamik uçuş sahne reload ile doğrulandı.
Unity'nin kayıtlı Edit Mode sahnesi aktarıldı; Play durumu ve pilot sahneye kaydedilmedi.
Editor Search indeksleyicisinde başlangıç IndexOutOfRangeException görüldü; oyun kodundan değildi,
testlerin çalışmasını engellemedi. Lisans el sıkışması uyarısından sonra entitlement çözüldü.

Kanıt: `Hafta5TestKaniti/Feasibility_flight.txt`, `Feasibility_flight.csv`,
`Feasibility_fixtures.txt`, `Feasibility_layout.txt`, `Feasibility_done.txt`.

## Önceki kayıtlar — tarihsel, güncel sonuç yerine kullanılmaz


## Güncel kapanış — Hurricane ve sayısal puan (20.10.2026)

Bu bölüm önceki kontrollü fixture kayıtlarından sonra eklendi. Güncel kaynaklar:
`Hafta5TestKaniti/Finalize_flight.txt`, `Finalize_flight.csv`, `Finalize_score-rack-play.txt`.

### Gerçek Play Mode rota denemeleri

Kaydedilmiş Rota5, özgün Hurricane görseli, mevcut dinamik Rigidbody kontrolcüsü ve aktif üç uçaksavar
kullanıldı. Otomatik pilot yalnız gaz/pitch/A-D kontrol girdilerini yazdı; uçak konumu, hız, kuvvet,
sağlık, collider, hedef durumu ve görev süresi uçuş sırasında elle değiştirilmedi. Başlangıç sayaç ayarı
iki deneme için 180/150 olarak ayarlandı; zaman ölçeği4, sabit fizik adımı0,02 s kaldı.
Manuel oyuncu testi değildir. Uçuşlar rastgele saçılım/physics adımları nedeniyle birebir deterministik değildir.

| İlk süre s | Gerçek görev saati s | Depolar | İkmal | Can | Puan | Kalkış s | Sonuç |
|---|---|---|---|---|---|---|---|
| 180 | 180.001 | 1/4 | 0 | 75 | 100 | 4.911 | SÜRE DOLDU |
| 150 | 150.001 | 1/4 | 0 | 100 | 100 | 4.887 | SÜRE DOLDU |

Her iki denemede ilk bomba gerçek uçuşta sol askıdan bırakılıp depoyu imha etti. Pilot ikinci hedefi
vurmak için uygun yaklaşmayı kuramadı, daire çizerek süreyi tüketti. **Bu pilot 180 veya150 saniyede
bitiremedi. İnsan oyuncu için imkânsız olduğu sonucu çıkarılamaz; kazanılabilirlik doğrulanmadı.**
İlk bırakma yaklaşık112,8 m AGL ile tavsiye penceresinin altındaydı; geçerli dalışlı tam tur sayılmaz.
İkmal yapılmadı. Tırmanış ve yaklaşık30 m/s seyir gerçekleşti; ölçülen azami kamera roll'ü0,011°,
azami yatış31,524°, üst irtifa137,995 m. Başlangıç pist temasları çakılma üretmedi; pervane döndü.
Manuel Q/E, tam iniş ve tam muharebe turu ayrıca doğrulanmış değildir.

### Puan düzeltmesi ve iki bomba doğrulaması

Föy toplam puanın kaydını ister, ancak depo başına sayısal puan belirtmez. `depoPuani=100`,
Rota4 ana hedef değerinden alınan **ayarlanabilir proje tercihi** olarak eklendi. Föydeki
“+10 XP/görev” sayfasal ödülü depo puanı kabul edilmedi. Depo yalnız ilk yok oluşunda puan verir;
ikmal ve tekrar hasar puan vermez. HUD ve sonuç ekranı gerçek `Puan` değerini gösterir; yeniden
başlatmada0 olur. Süre dolmasında kazanılan100 puan korundu.

Güncel 52 kontrollü Play kontrolü PASS: gerçek bomba sol/sağ askıda doğdu; dört depo
4×100=400 puanla bir kez tamamlandı; ikmal, sınır korumaları, sağlık/çakılma/süre kaybı ve gerçek
Button/SceneManager yeniden yüklemesi çalıştı. Bu fixture testleri konum/yer sensörü enjekte eder;
400 puanlık fixture bir tam uçuş ölçümü değildir.

Denemelerden sonra kayıtlı sahne yeniden yüklendi:180 s,0 puan,2 bomba,100 can,3 top ve etkin uçuş.
150 s veya test pilotu sahneye kaydedilmedi. Rota2/Rota3/Rota4/FlightGame, ortak uçuş kodu ve global
ayarların hash'leri korundu. Kaydedilen Rota5 değişikliği yalnız puan varsayılanı ve HUD yazısıdır.

## Önceki fizik ölçümleri — tarihsel ham veri

23080410029 · Ahmet Karaman · 20.10.2026 · Unity 6000.3.22f1 / Input System 1.20.0 / URP 17.3.0.
Kaynak: sağlanan `BMU1421_Hafta05_Sinir_Hatti_Foyu.txt`; SHA-256 `639cafd03ff7bd5081614e7f259a9a241e0772b2268287063d20ce1a2a85ad6e`.
Ham kanıtlar: `Hafta5TestKaniti/Final_measurements.txt` ve Phase2–5 raporları.

## Yöntem ve sınırlar

Ölçümler gerçek Unity Play Mode içinde kontrollü nesnelerle yürütüldü. Manuel oynanış yapılmadı.
Yalıtılmış doğrulama projesi aynı oyun varlıkları, Unity, URP ve Input System sürümlerini kullanır;
isteğe bağlı Unity AI Editor paketleri önceki import hatası nedeniyle bu kopyada çıkarılmıştır.
Asıl projenin paketleri değiştirilmedi; runtime/Editor ayrıca asıl proje referanslarıyla derlendi.
Testler sahneye kalıcı eklenmez. Uçak konumlandırması, enjekte edilen yer sensörü ve hızlar
fizik/olay deneyinin parçasıdır; insan uçuşu veya kendiliğinden tamamlanmış rota değildir.

## Akustik gecikme

Geçmiş konumlar 0,02 s aralıkla kaydedildi ve aralarında interpolasyon yapıldı.
Uzaklaşan kaynak için gerçek yayım konumuna göre gecikme `tau=d/(343+v)`;
konum hatası `v*tau`. Durağan kaynakta 343 m = 1 s doğrulandı.

| Anlık uzaklık m | Uzaklaşma hızı m/s | Hesaplanan gecikme s | Ölçülen gecikme s | Ölçülen konum hatası m |
|---|---|---|---|---|
| 343 | 0 | 1.000000 | 1.000000 | 0.000000 |
| 343 | 30 | 0.919571 | 0.919575 | 27.585940 |
| 343 | 60 | 0.851117 | 0.851118 | 51.066410 |
| 686 | 0 | 2.000000 | 2.000000 | 0.000000 |
| 686 | 30 | 1.839142 | 1.839143 | 55.173830 |
| 686 | 60 | 1.702233 | 1.702237 | 102.134800 |
| 1029 | 0 | 3.000000 | 3.000000 | 0.000000 |
| 1029 | 30 | 2.758713 | 2.758712 | 82.761720 |
| 1029 | 60 | 2.553350 | 2.553349 | 153.201200 |

Föyün yandan geçiş örneği: 600 m ve 85 m/s. Sabit mesafe yaklaşımı 1,749271 s / 148,688 m;
geçmiş yayım konumuna göre çözüm 1,805592 s / 153,4753 m. Ölçüm 1,805591 s / 153,4746 m.
Fark, ses yolunun hareket sırasında uzamasındandır; yanlış biçimde 149 m ölçüldü denmedi.
Gaz eşiği ve menzil kesmesi PASS. Manuel Gizmos gözlemi NOT TESTED.

## Mermi tünellemesi

Ölçülen tam adım **260 × 0,02 = 5,2000 m**. 4,8 m derinlikli hedef 0,2–5,0 m aralığına yerleştirildi.
Ayrık başlangıç/bitiş noktaları hedefin dışındaydı: isabet yok. Aynı adımın swept Raycast'i
isabet etti ve mevcut Saglik 100 → 75 oldu. Tek merminin çoklu collider üzerinden tekrar hasarı engellendi.
Bu bir kontrollü endpoint karşılaştırmasıdır; eski bozuk sürümle manuel tur oynandığı iddia edilmez.

## 30°, 50°, 80° bombalar

Föydeki örnek ölçeği: düz test zemini, 150 m AGL, 85 m/s bırakma hızı, yerçekimi ve 0,02 s adım.
85 m/s test başlangıç vektörüdür; Nu_D36 ile bu hıza uçulduğu veya Hurricane kullanıldığı anlamına gelmez.
Gerçek prefab FixedUpdate ile düştü; tahmin aynı yarı örtük Euler ve swept Raycast'i kullandı.

| Dalış | İleri menzil m | Tahmini temas s | Temasın fizik adımı s | Tahmin/isabet farkı m | HUD yeşil |
|---|---|---|---|---|---|
| 30° | 197.9805 | 2.6887 | 2.7000 | 0.000000 | False |
| 50° | 109.2480 | 1.9995 | 2.0000 | 0.000000 | True |
| 80° | 24.0898 | 1.6336 | 1.6400 | 0.000000 | False |

Son adım içindeki temas tahmini ile adım sonu saati en çok bir fizik adımı kadar farklıdır.
50° geçerli; 30° ve 80° geçersiz pencere olarak gösterildi. 45°/120 m ve 70°/260 m sınırları
mevcut Phase4 testleriyle ayrıca doğrulandı. Bırakma engellenmez; pencere tavsiyedir.
120 m altındaki oyuncu denemesi/konsol uyarısı ve dalıştan elle toparlanma NOT TESTED;
özgün Patlama'nın kendi uçağına parça tesiri mevcut ikamede uygulanmış değildir.

## Görev döngüsü ve süre

Kontrollü Play testi 4/4 depoyu dört gerçek bomba isabetiyle bitirdi.
Görev sayacı **17.360 s**, ölçülen duvar saati **6.342 s**,
ikmal **1**, kalan can **100**, atılan bomba **4**.
Sayaca test sırasında açıkça süre eklendi/ilerletildi; uçak konumu ve yer durumu test tarafından verildi;
bu senaryoda uçaksavarlar devre dışıydı. Bu sayı **gerçek tam uçuş tur süresi değildir**.
Bu önceki fixture kaydında sayısal puan yoktu; güncel puan uygulaması ve gerçek rota ölçümleri öndeki kapanış bölümündedir.

İkmal: boş yük, önceden havalanıp üsten >200 m ayrılma, pistte <18° yatış ve <=3 m/s ile 3 s bekleme;
2 bomba ve +90 s. En çok iki ikmal. Başlangıçta, pistte beklerken ve üçüncü kez ikmal engellendi.
Süre dolması, can sıfırı, çakılma ve başarılı görev sonrasında düğmeyle sahne yeniden yüklenerek
can/bombalar/depolar/zaman/uçuş fiziği ve düşmanların sıfırlanması doğrulandı.

**Önceki rapor anında 180/150 denemesi yapılmamıştı; güncel iki gerçek uçuş denemesi öndedir.** Kontrollü 17 saniyelik deney bu soruya yanıt olamaz.
Sahnede 180 s korundu. Öğrenci önce tam bir 180 s turu, sonra yalnız Play sırasında 150 s turu denemeli;
sonuç, ikmal sayısı, sağlık ve öznel gözlemini kaydetmeli. Test ayarını sahneye kaydetmemeli.

## Physics Profiler: 3 / 8 uçaksavar

Unity `Physics.Simulate` Recorder, aynı arazi ve arka plan, 20 fizik adımı ısınma + her koşulda
100 fizik adımı örnek. Gerçek silahlar/projeler kullanıldı; kontrollü sabit hedef, geçici sıfır saçılım,
kapalı akustik algılama. Test ateşi hedefte aşağıdaki gerçek hasarı oluşturdu.

| Ateş eden top | Sıfır olmayan örnek | Ortalama ms | Medyan ms | P95 ms | Hedefte hasar |
|---|---|---|---|---|---|
| 3 | 100 | 0.175322 | 0.173100 | 0.221000 | 225 |
| 8 | 100 | 0.203360 | 0.183900 | 0.315400 | 600 |

Tek kısa Editor örneklemi; GPU/FPS veya kararlı performans garantisi değildir. Transform tabanlı mermi
Raycast'leri script callback'lerinde çalışır; `Physics.Simulate` tüm sorgu/script maliyetini tek başına temsil etmez.
Varsayılan oyunda 3 top ve 6° bant dışı saçılım geri yüklendi; 8 top sahneye kaydedilmedi.

## Görüşü kare başına / 5 Hz kontrol etme

Aynı gerçek duvar/radar geometrisi, 60 Hz varsayımlı sentetik 10 saniyelik kontrol çizelgesi:
600 yerine 50 görüş sorgusu. Toplam ölçülen çağrı CPU süresi
0.5085 ms / 0.0425 ms. Duvarın belirmesine tepki
0.0000 s / 0.0833 s;
bayat görünürlük taşıyan kare sayısı 0 / 10.
Bu bir sorgu/sıklık mikrodeneyidir, gerçek oyunun 10 saniyelik FPS ölçümü değildir.
Oyuncu farkı hissediyor mu: **NOT TESTED**. Üretim radarları normal karelik kontrolde bırakıldı.

## Geri yükleme

PASS: test sonunda kaydedilmiş sahne yeniden açıldı: 180 s, 3 top, saçılım 6°, 2 bomba,
100 can, 4 sağlam depo, etkin uçuş. Profiler durumu eski değerine döndürüldü.
Bu önceki ölçümün hash kontrolü kendi işlem anına aittir. Güncel koruma kapsamı öndeki kapanış bölümündedir.

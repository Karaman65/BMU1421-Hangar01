# Hafta 5 son kontrol — güncel H5 teslimi

23080410029 · Ahmet Karaman · 20.10.2026 · Unity6000.3.22f1 / Input1.20.0 / URP17.3.0.
Sahne: `Assets/Generated/Rota5/Rota5.unity`.
**180 s başlangıçlı görev gerçek otomatik uçuşla kazanıldı. Tam föy uyumu veya insan oynanışı iddiası yoktur.**

| Gereksinim | Sonuç | Kanıt / kapsam |
|---|---|---|
| Runtime/Editor derleme ve sahne referansları | PASS | Asıl proje referanslarıyla derleme, Unity import/Play, güncel dependency listesi |
| Özgün Hurricane görünümü | PASS |12,2×9,8m,8.382 üçgen; ayrı pervane; kendi kamuflajı; öğretmenin modeli değil |
| Uçuş/zemin teması/kamera/pervane | PASS | İki gerçek input-only Play kalkışı yaklaşık4,9s; kamera roll0,011°; normal pist teması; pervane hareketi |
| İki kanat altı bomba askısı | PASS | Güncel fixture'da sol/sağdan gerçek Instantiate konumu; dört isabet/ikmal döngüsü |
| Radar engeli,343m/s ses,260m/s5,2m sweep | PASS | Önceki gerçek Editor/Play fizik deneyleri; kaynak değişmedi |
| Yarı örtük Euler / bomba tahmini / dalış HUD | PASS | Önceki30/50/80° gerçek fizik ve sınır testleri; kod değişmedi |
| 4 depo / patlama hasarı / tek seferlik puan | PASS | Kontrolde4/4 ve400; tekrar hasar puan vermez |
| Sayısal puan/HUD/debrief/reset | PASS | Depo100 proje ayarı; föy sabit değeri değil; 150 s süre kaybında200 korundu; restart0 |
|180s ve +90s/2 bomba ikmal | PASS | Güncel kontrollü fixture; boş yük/güvenli duruş/ayrılma ve en çok2 ikmal |
| Kazanma, süre/sağlık/çakılma kaybı, restart | PASS | 52 güncel kontrollü Play kontrolü; gerçek Button click ve SceneManager yüklemesi |
|180s tam uçuş görevi kazanma | PASS | Gerçek input-only Play:239,086 s,4/4,1 ikmal,100 can,400 puan; süre artışı yalnız gerçek ikmalden |
|150s tam uçuş görevi kazanma | FAIL | Ayrı gerçek karşılaştırma:150 s,2/4,0 ikmal,100 can,200 puan; süre doldu |
| Kontrollü iniş ve gerçek ikmal | PASS |164,648 s gerçek asfalt teması; frenleme ve169,168 s üretim ikmali; can100 |
| Manuel tam tur / doğrudan Q-E deneyi | NOT TESTED | İnsan pilot kullanılmadı |
|3/8 top ve karelik/5Hz karşılaştırması | PASS | Önceki ölçümler korundu; kısa Recorder ve sentetik gerçek raycast deneyinin sınırları raporda |
|5Hz oyuncu algısı | NOT TESTED | Öznel gözlem uydurulmadı |
| Öğretmenin özgün Hurricane ve hazır script paketi | FAIL | Kullanılan model ve sınıflar bağımsız ikameler; özgün provenance iddiası yok |
| Föy ile birebir katman/matris/MeshCollider ve Gizmos renkleri | FAIL | İşlevsel Default/Ignore Raycast/TerrainCollider eşdeğeri; global ayarlar değiştirilmedi; renkler farklı |
| Föy mermi impulse/dinamik varil ve düşük bırakma parça tesiri/uyarısı | FAIL | Mevcut ikame bunların tümünü uygulamıyor; ek başarı iddiası yok |
| Test ayarlarını geri yükleme / eski sahneleri koruma | PASS | Runtime180/0puan/2bomba/100can/3top; kaynak/ayar SHA kontrolleri |
| ZIP kapsamı/CRC/tüm dosya SHA-256 | PASS | Yalnız Assets/Packages/ProjectSettings; `.verification.json` ve `.zip.sha256` yan dosyaları |

## Gerçek rota sonuçları

| İlk süre s | Görev saati s | Depolar | İkmal | Can | Puan | Kalkış s | Sonuç |
|---|---|---|---|---|---|---|---|
| 180 | 239.086 | 4/4 | 1 | 100 | 400 | 4.911 | TÜM MÜHİMMAT DEPOLARI İMHA EDİLDİ |
| 150 | 150.000 | 2/4 | 0 | 100 | 200 | 4.887 | SÜRE DOLDU |

Silahlar, sağlık ve çakılma açık kaldı. Pilot yalnız kontrol girdisi yazdı; pozisyon, hız, hedef,
can ve görev saati uçuş sırasında zorlanmadı. Zaman ölçeği4 kullanıldı.180/150 başlangıç sayaçları
test konfigürasyonudur; üretim sahnesi180 olarak kaldı. Bunlar manuel uçuş değildir.180 s senaryosu
+90 s gerçek ikmalle kazanıldı;150 s daha zor karşılaştırma başarısız oldu.

## Paket ve kullanım

`C:\Users\acer\Desktop\Hangar01\Deliverables\BMU1421_23080410029_H5.zip`

Hurricane FBX/doku/URP malzemeleri, oyun/Editor scriptleri, mevcut sahneler ve belgeler içeride.
Özgün bpy üretim betiği `Belgeler/HurricaneKaynak/create_hurricane_iib.py.txt` altında.
Düzenlenebilir model aynı klasörde `Hurricane_Original.blend.bytes`: Blender'da açmak için arşivden
çıkardıktan sonra `.bytes` uzantısını kaldır. Unity böylece .blend'i yeniden dönüştürmeye çalışmaz.
Asıl düzenlenebilir dosya ayrıca Hangar01/output altında korunur.

Library/Temp/Logs/Obj, doğrulama projesi ve Assets Backups/_Recovery kopyaları arşive alınmaz.
ZIP yeniden açılır, CRC taranır, her dosya SHA-256 ile asıl projeye karşı doğrulanır. Önceki ZIP korunur.

Unity'de Assets > Refresh yapıp Rota5'i aç. Kurulum menüsünü yeniden çalıştırmak gerekmez.
W/S gaz, oklar pitch, A/D dönüş, Q/E roll, B bomba, Space fren.
Kalan kapsam: manuel oyuncu ve tavsiye dalış penceresinde tam tur gözlemi; özgün öğretmen varlıkları/birebir föy farkları.
İsteğe bağlı Unity AI Editor paketleri doğrulama kopyasında import sorunu nedeniyle yoktur;
asıl paketler değişmedi, oyun paketleri aynı, gerçek proje referanslarıyla derleme geçti.

## Bu düzeltmedeki dosyalar

- Assets/Scripts/Rota5SonUcusDeneyi.cs: yalnız Editor test pilotu yaklaşma ve inişi.
- Assets/Editor/Rota5TeslimSonDogrulama.cs: Rota5 düzenini Unity API ile kurma ve doğrulama.
- Assets/Editor/Rota5GorevKurucu.cs: aynı iki hatlı yerleşimi yeniden kurulumda koruma.
- Assets/Generated/Rota5/Rota5.unity: yalnız dört depo konumu ve ilk topun konum/yönü.
- Bu iki rapor ve Hafta5TestKaniti/Feasibility_* kayıtları.

Uçuş/bomba/görev runtime fiziği, süre, puan ve ikmal koşulları değiştirilmedi. Önceki sahneler,
ortak scriptler ve global ayarlar SHA-256 ile korundu. Unity Assets > Refresh ardından Rota5
sahnesini diskten yeniden aç; eski açık sahnenin üzerine Save yapma. Kurulum menüsü gerekmez.

Son gerçek ölçüm ayrıntıları HAFTA5_FIZIK_DENEYLERI.md başındadır; eski Finalize_* ham kayıtları
tarihsel başarısız denemelerdir. Güncel kanıt Feasibility_* dosyalarıdır.

## Bomba/VFX güncellemesi — 21.10.2026

Rota5'e özel2x görsel bomba,6 katman URP parçacık patlaması ve0,28 s render-only kamera sarsıntısı eklendi.
Fizik/hasar kodu değişmedi; sahne yeni görev VFX prefabına bağlandı.21 odaklı gerçek Play kontrolü ve52
görev regresyonu PASS. Play içi gerçek render görüntüleri görsel olarak incelendi; manuel uçuş yapılmadı.
Ayrıntılar/provenans: HAFTA5_VFX_KONTROL.md. Önceki föy eksikleri ve manuel test sınırları geçerlidir.
Yeni ZIP CRC/tüm dosya SHA-256 kontrolünden geçirildi; yalnız üç izinli kök dizin içerir.

## PiP ve ana kamera sarsıntısı — 21.10.2026

Yeni tek bomba inset'i,640×360 RT,%25 genişlik,V aç/kapat,2,5 s patlama bekleme ve fade/cleanup eklendi.
Ana sarsıntının uzak mesafede0'a düşmesi düzeltildi: asgari0,55 ve0,4 s; render sonunda tam geri yükleme.
23 odaklı gerçek Play ve52 görev regresyonu PASS; gerçek input-only uçuş sürerken iki bomba ve PiP
doğrulandı. Uzak gerçek isabet tek ana sarsıntı üretti; aynı kare render karşılaştırması görsel incelendi.
Manuel oynanış yapılmadı. Ayrıntılar: HAFTA5_BOMBA_KAMERASI.md, kanıtlar: Hafta5TestKaniti/PiP_*.
Eski0,28 s ana sarsıntı bilgisi önceki sürümündür; güncel ana0,4 s, inset0,28 s'dir. Önceki föy eksikleri sürer.

## Ana menü / bölüm ilerlemesi — 21.10.2026

MainMenu artık Build sahne0. Dört ana düğme, bölüm seçimi,1110 kilidi ve onaylı reset kuruldu.
Rota4Career yeni başarısız görevleri kredilendirmez; başarılı görev ödülü tek kez kaydedilir.
81 gerçek Play/UI kontrolü ve ayrı süreçte PlayerPrefs kalıcılık kontrolü PASS. Mevcut replay'ler,
menü dönüşleri ve yalnız uygun durumda Next çalıştı; gameplay yeniden kurulmadı.
Eski300 puan korundu; geçmiş başarı kaynağı kaydedilmediğinden doğrulanamaz. Manuel uçuş ve
Windows executable ÇIKIŞ deneyi yapılmadı. Ayrıntılar: ANA_MENU_KONTROL.md, Menu_* kanıtları.


## 23.10.2026 güncellemesi
Önceki 1110 seviye kilidi kaldırıldı; iki bölüm daima açık. Puan kayıtları korunur.
PiP V ile yeniden açılınca havadaki bombayı izler; durum etiketi eklendi.
Güncel test kapsamı ve görsel sınırlamalar: SERBEST_BOLUM_PIP_KONTROL.md.


## 23.10.2026 kanat silahları
F makineli tüfekler Rota5’e eklendi. 21 otomatik Play kontrolü ve mevcut görev regresyonları geçti.
Manuel uçuş/ses dinleme yapılmadı. Ayrıntı: ROTA5_KANAT_SILAHLARI.md.


## 23.10.2026 silah görünürlüğü ve nişan
200 m fiziksel yakınsama, parlak izler ve doğrulanmış hasar bildirimi eklendi.
100/200 m, arazi engelleme ve eski görev regresyonları PASS. Manuel uçuş testi yok.
Ayrıntı: ROTA5_SILAH_NISAN_KONTROL.md.


## 23.10.2026 yeni hasar kuralı
Depolar varsayılan olarak13 mermiyle imha edilebilir ve normal100 puanı bir kez verir.
SadeceBomba seçeneği sıkı föy modunu geri getirir. AA10 isabet. Bomba anında imha eder.
Güncel testler/sınırlar: ROTA5_HASAR_YUZEY_KONTROL.md.

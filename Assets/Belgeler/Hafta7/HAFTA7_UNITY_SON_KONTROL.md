# Son kullanıcı ayarı: tek bomba / tüm köprü

Köprü artık herhangi bir döşeme bölümü veya ayağına ilk bomba isabetinde tamamen çöker. İki bomba taşıma kapasitesi korunur. HUD0/1 ve1/1 gösterir. Yakındaki hasar12m yarıçapı korunur; köprüden uzak nehre isabet sayılmaz.
Unity6000.3.22f1 runtime/Editor derlemesi ve gerçek Play çarpışma testleri geçti:3 bölümün iki uç kenarı (6 nokta),6 ayak ve1 nehir ıskası; toplam13 senaryo. Her geçerli isabette tek yıkım,9 enkaz,doğruHUD ve yeniden yüklemede sıfırlanma doğrulandı. Kontrollü bomba başlangıçları kullanıldı; yeni manuel uçuş turu yapılmadı.
Aşağıdaki tam uçuş/iki-isabet kayıtları önceki ayarın tarihsel sonuçlarıdır. Eski Rota7Dogrulama açıkça iki-isabet uyumluluk ayarını sınar; güncel varsayılan test Rota7TekBombaDeneyi'dir.

# Hafta7 - Unity ve teslim son kontrolü

03.11.2026 | Ahmet Karaman /23080410029 | Unity6000.3.22f1
Kaynak: kullanıcının paylaştığı HAFTA07 GRİ KUTUDAN GECEYE metni.

## Uygulama ve koruma
PASS: H6 gri kutu haritası12x9,1kare200m; bridge span200x20x60m ve tepeler aynı.
PASS: Rota2/Rota3/Rota4/Rota5/FlightGame, H6 sahnesi, paylaşılan uçuş/bomba/ders scriptleri ve önceki GUID'ler SHA-256 ile korundu.
PASS: ayrı Assets/Generated/Rota7/Bolum3_Gece.unity ve yalnız Rota7'ye ait yeni malzeme/animasyon/shader.
PASS: temiz açılışta kokpitte bulunan eski/pasif Rota5 silah-geri-bildirim orphan kaydı yalnız Rota7 sahnesinden Unity API ile kaldırıldı; paylaşılan GUID değiştirilmedi.
PASS: iki kez Editor kurulumuyla aynı nesneler güncellenir; tek fener ve üç arş parçalı köprü.
Eski Gece Bolumunu Olustur menüsü mevcut sanat katmanını yeniden uygular; geriye döndürmez.

## Grafik ve animasyon
PASS: özgün UV'li kemerli köprü;256px döşenen taş doku; smoothness0.08. Su0.85.
PASS: hüzme66vertex/64triangle; UV V0 lambada,V1 uzakta. URP Blend One One,ZWriteOff,CullOff; Transparent çizim kuyruğu.
PASS:3 ışıldak7 derece/1200m. Hüzme ana eksen engeline kadar kısalır; gerçek görüş ayrıca Raycast ile engellenir.
PASS: ay rengi#9FB4D9,intensity0.22; yıldız/ay gece görünür, şafakta solar.
PASS:8s SmoothStep şafak;Color.Lerp veQuaternion.Slerp; güneş son değeri0.85.
PASS: sahneye özel URP Volume: Bloom0.15,Vignette0.12,FilmGrain0.045,postExposure0.15; kameraSMAAHigh.
PASS: fenerKarartma varsayılan;Yandi bool -> Dönüyor;ExitTime kapalı,.5s geçiş;8s döngü dört doğrusal anahtar0/120/240/360.
PASS: Animator kafa dönüşünü yapar, kod yalnız parametre/ışık durumunu değiştirir. Play'de gerçek dönüş ölçüldü.
PASS: köprü gözleri.45s aralıkla çöker;9 Rigidbody enkaz, World toz ve su sıçraması. Toz4-7s,2-6m/s,8-20m,burst30,Box60x4x12; büyüme ve alfa eğrileri.
PASS: gerçek AA mermisindeTrailRenderer.time0.22; hareket ve swept çarpışma korunur.
PASS: gerçek Play render'ları bridge-night,lighthouse-dawn,dust-splash açılıp görsel incelendi.
Sınır: kemer görseli özgündür; eski BoxCollider zarfı korunduğu için kemer altı uçuş geçidi değildir.
Hüzme hacimsel sis değil düşük maliyetli eklemeli mesh'tir; ana eksende kırpılır, yanal yüzeylerde tam hacimsel gölge üretmez.

## Oyun testleri
PASS: Unity referanslı runtime ve Editor derlemesi. Play testleri izole ValidationProject'te gerçekten yürütüldü.
PASS: mevcut gece/algı/occlusion/bulut/ses/AA/iki bomba/tekrarlı hasar/ikmal/zafer/kayıp/reset/menü regresyon kontrolleri.
Bu fixture'larda konum,saat ve yer teması kontrollü verilir; zafer süresi doğal uçuş ölçümü değildir.
PASS: Otomatik fizik pilotu doğal kuvvetlerle kalktı, iki gerçek bomba bıraktı, köprüyü yıktı ve pistte kazandı.
Son doğal pilot sonucu: 183.84s,köprü2/2,bırakılan2bomba,can3/3.
Bu testte girdiler kontrolcüye verildi; uçak ışınlanmadı, köprü hasarı/puan/zaman enjekte edilmedi.
TimeScale4 ve otomatik rota; insan oynanış hissi veya manuel dalış testi sayılmaz.
İlk deneme:70.31s/0isabet, dönüşte erken dalma ile çakılma. İkinci:270.00s/2isabet, otomasyon yaklaşma noktasını atladı ve pist dışında durdu. Bunlar oyun kazanımı diye yazılmadı.
NOT TESTED: insan oyuncuyla tam gece/dalış/şafak/iniş; hoparlörden ses ve kontrol hissi; standalone Windows build.
Play çalışma zamanı hata kaydı yok. Editor başlangıcında mevcut Unity Search indeksleme ArgumentOutOfRangeException görülür; temiz bir Editor Console oturumu iddia edilmez.
ValidationProject yalnız isteğe bağlı AI Editor paketlerini dışarıda tutar; teslimde asıl manifest/lock aynen korunur.

## GDD ve teslim
PASS: güncel GDD5sayfa;1,2,4,5,10 veEkA mevcut; bütün sayfalar PNG'ye işlenip görsel kontrol edildi.
NOT COMPLETED: gerçek kağıt haritası fotoğrafı,iki insan testi,gözlem satırları,0.2 insan yinelemesi veEkA fotoğrafları. Üretilmiş/uydurma gözlem yok.
PASS: ZIP dört kök girdisi Assets,Packages,ProjectSettings,GDD.pdf;Library/Temp/Logs/obj/cache/backup yok;CRC+SHA-256 doğrulanır.
PASS: ZIPten yeni klasöre açılan tam manifestli proje Unity CLI ile import/derleme/Rota7 Play3s/referans/shader/render doğrulamasından geçti.
İlk derin klasör açılışı AI inference paketi EPERM ile durdu; aynı arşiv kısa Hangar01/H7Open yolunda tam manifest ile başarıyla açıldı. Uzun Windows yollarından kaçının.
NOT TESTED: aynı arşivin Unity Hub arayüzünden elle açılması. CLI doğrulaması Hub işlemi diye sunulmaz.
Paket: Deliverables/BMU1421_23080410029_H6-7.zip.

## Unity'de
Assets > Refresh. Kaydedilmiş yeni sahneyi aç: Assets/Generated/Rota7/Bolum3_Gece.unity.
Alternatif: MainMenu > Play > BÖLÜM SEÇ >03 BULUT KORİDORU.
Yeniden görsel kurulum gerekiyorsa Hangar01 > Rota7 > Hafta7 Grafik ve Animasyonu Tamamla.
Kaydedilmemiş sahne değişiklikleri varsa araç devam etmek yerine hata verir; onları önce kaydet.

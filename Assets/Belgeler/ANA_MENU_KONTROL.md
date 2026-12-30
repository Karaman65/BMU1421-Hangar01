# Ana menü ve iki bölüm — 21.10.2026

## Uygulama

Başlangıç: Assets/Generated/MainMenu/MainMenu.unity. Build Settings etkin sahne0; mevcut sahne listesi
ve config nesneleri korunarak menü başa eklendi. Kurucu aktif Build Profile özel sahne listesi varsa onu
da aynı biçimde günceller. Editor'de açık Rota5'e Play basmak hâlâ Rota5'i çalıştırır; menüyü sınamak için
MainMenu sahnesini aç. Editor Play başlangıcı zorlanmadı.

Canlı3D havaalanı/Hurricane arka planı, mevcut vintage dört durumlu düğmeler, bölüm seçimi ve kontrol
sayfası. Harici görsel üretilmedi; özgün Hurricane görseli ve mevcut sanat varlıkları yeniden kullanıldı.
Menü3D modeli yalnız görseldir, uçuş/hasar/mission component'i içermez. Yeni dört matte URP materyali
HangarMenuKurucu tarafından oluşturulur; mevcut materyaller değiştirilmez.

- OYUNA BAŞLA: Rota4 / Çakıl Burnu; ilk bölüm daima açık.
- BÖLÜM SEÇ: Çakıl Burnu ve Sınır Hattı; ikinci bölüm1110 kariyer puanına kadar kilitli.
- KONTROLLER: gaz, pitch, A/D, Q/E, fren, Shift, otomatik keşif, B bomba, V kamera ve ikmal açıklaması.
- ÇIKIŞ: Application.Quit; Editor'de yok sayılır, derlenmiş oyunda kapanış isteğidir.
- Rota4 başarı/başarısızlık ve Rota5 sonuç ekranlarına yalnız küçük ANA MENÜ/SONRAKİ BÖLÜM footer'ları
  eklenir. Mevcut YENİ SORTIE replay bağlantıları/statistikler korunur. Sonraki yalnız Rota4 başarılı ve
 1110 kilidi açıksa görünür; Rota5 sonunda üçüncü bölüm düğmesi yoktur.
- Reset iki aşamalıdır: onay diyaloğu, vazgeç veya onay. Yalnız kariyer puanı/kilit/ödül fişi silinir.

## Kayıt ve ödül

Mevcut Rota4Career cüzdanı kullanıldı; yeni rakip puan sistemi yok. Hata: eski Settle başarısız görevi
de kredilendiriyordu. Yeni ödüller yalnız Finished&&!Failed için; tekrar callback'ler settled ve kayıtlı
sortieID ödül fişiyle engellenir. Eski PlayerPrefs puan/kilit anahtarları ve1110 eşiği korunur; Save çağrısı
puan ve ödül fişini saklar. Menü kilidi puanın1110'a ulaşmasına göre okunur.

**Eski kayıt sınırı:** var olan300 puan silinmedi. Eski sürüm ödüllerin başarılı/başarısız kaynağını
kaydetmediğinden bu300'ün geçmişi doğrulanamaz. Yeni başarısız görevler kesin olarak puan eklemez.
Tamamen temiz bir başarı kaydı istenirse menüdeki onaylı sıfırlama kullanılabilir; kullanıcı yerine
otomatik sıfırlama yapılmadı. Bu tarihsel kısım için yalnız başarılı geçmiş iddiası yapılmaz.

## Testler

PASS: asıl Unity6000.3.22f1 referanslarıyla runtime/Editor derleme. Doğrulama kopyası aynı oyun
paketlerini kullanır; isteğe bağlı AI Editor paketleri bu kopyada yoktur; asıl Packages değişmez.
PASS: 81 gerçek Play kontrolü. Başlangıç Build sahne0, düğme GraphicRaycaster + EventSystem
pointer-click, kontroller, kilitli/açık bölüm ve rota geçişleri, Rota4/Rota5 replay/main-menu,
uygun Next, modal reset/cancel, puan koruma, başarısız100 puanın kariyere girmemesi.
PASS: gerçek görev sonuç metotlarıyla üç başarılı370 puanlık fixture=1110; tekrarlı Changed/Settle
ödül üretmez. Bunlar kontrollü mission-method testleridir, gerçek uçuş/iniş turu değildir.
PASS: ikinci bağımsız Unity süreci Save edilmiş1110 ve açık bölümü diskten okudu. Testler ayrı
BMU1421.MenuTest.* anahtarlarında çalıştı; gerçek öğrenci puan/kilit/fiş anahtarları değişmedi.
PASS: mevcut responsive Rota5 çerçevesi, bomb camera, iki bomba/üç top, reset fizik durumları korundu.
PASS: kurulum iki kez çalıştı; tek menü, Rota4'te2 ve Rota5'te1 footer; eksik script yok.
PASS: menü, kilitli/açık bölüm ve sonuç/Next render'ları açılıp görsel incelendi (Menu_* kanıtları).
NOT TESTED: insanla tam uçuş, bağımsız Windows executable başlatıp ÇIKIŞ ile kapatma.
NOT VERIFIED: geçmişteki300 puanın başarılı görev kaynağı.

Rota2/Rota3/FlightGame byte hash'leri korundu. Rota4/Rota5 mevcut serialized satırlarında silme/değişme
yok: yalnız footer objeleri/child referansları eklendi; fizik, radar, VFX/PiP/HUD yerleşimi yeniden kurulmadı.

## Dosyalar / teslim

Yeni: HangarAnaMenu.cs, HangarGorevGezinme.cs, HangarMenuKontrolu.cs (Editor-only test),
Editor/HangarMenuKurucu.cs, Generated/MainMenu sahnesi ve dört materyal.
Güncel: Rota4Career.cs, iki sahneye footer ekleri, EditorBuildSettings, bu rapor ve test kanıtları.

Unity Assets > Refresh; Assets/Generated/MainMenu/MainMenu.unity sahnesini aç. Kurulum tamamlandı;
yeniden menü çalıştırmak gerekmez. İstenirse Hangar01 > Ana Menu ve Bolum Gecislerini Kur.
H5 ZIP yalnız Assets/Packages/ProjectSettings; MainMenu ve güncel responsive HUD dahil. CRC ve
dosya bazlı/ZIP SHA-256 doğrulanır. Önceki föy eksikleri bu menü göreviyle çözülmüş sayılmaz.


## 23.10.2026 güncellemesi
Önceki 1110 seviye kilidi kaldırıldı; iki bölüm daima açık. Puan kayıtları korunur.
PiP V ile yeniden açılınca havadaki bombayı izler; durum etiketi eklendi.
Güncel test kapsamı ve görsel sınırlamalar: SERBEST_BOLUM_PIP_KONTROL.md.

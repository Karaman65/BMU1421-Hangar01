# Hafta 4 Son Kontrol — İlk Sortie

Öğrenci: Ahmet Karaman / 23080410029. Rapor: 2026-10-17.
Sahne: Assets/Generated/Rota4/Rota4.unity. Unity 6000.3.22f1, Input System 1.20.0, URP 17.3.0.

**Durum:** İstenen oyun özellikleri uygulanmış ve aşağıdaki kapsamda test edilmiştir.
Ödevin bütün özgün föy maddeleri/lisans belgeleri kesin olarak tamamlandı iddiası yoktur.

## Gereksinim denetimi

PASS yalnız belirtilen test kapsamını ifade eder; otomatik pilot insan oyuncu değildir.

| Gereksinim | Durum | Kanıt / sınır |
|---|---|---|
| Rota4 runtime ve Editor derlemesi | PASS | Unity 6000.3.22f1 proje referanslarıyla derleme; bağımsız Unity import/Play derlemesi |
| Temiz fizik kalkışı | PASS | Otomatik pilot, yaklaşık 4.76 s; konum/hız zorlaması olmayan tam uçuş |
| Tırmanış ve alçalma | PASS | Gerçek Rigidbody uçuşunda düşey hız -3.77 / +4.58 m/s |
| Üç hedefin otomatik fotoğrafı | PASS | Tam fizik uçuşunda 3/3; ayrıca ayrı kontrollü gerçek trigger girişleri |
| Hedef başına 100, tekrar puan yok | PASS | Tekrarlı trigger girişleri Play Mode'da puan artırmadı |
| Dönüş aşaması | PASS | 3/3 sonrası aktif; üs/pist koşulları sağlanınca başarı |
| Yumuşak iniş ve başarı | PASS | 195.219 s tam uçuş, pist içinde duruş, 370 puan, çakılma yok |
| Sert iniş / çakılma | PASS | Gerçek Play fizik temas fixture'ı; kazanılmış 100 korunur, bonuslar 0 |
| Başlangıç yerde normal temas | PASS | İlk kalkışta ve kontrollü spawn testlerinde yanlış çakılma yok |
| 150 s başlangıç / ayarlanabilir sayaç | PASS | Kod başlangıcı 150; ölçülen rota nedeniyle sahnede 240 s |
| Süre aşımı ve SÜRE DOLDU | PASS | Kontrollü sayaç testi + gerçek Update ile kısa süre dolması |
| Son 10 s kırmızı | PASS | Play Mode HUD rengi kontrol edildi |
| Başarı puan dökümü | PASS | 300 keşif + 30 iniş + 40 hasarsız = 370; gerçek ekran görüntüsü |
| Başarısızlıkta puan/timer/fizik durur | PASS | Play Mode skor koruma, kontrol devre dışı, Rigidbody kinematic |
| Başarı/başarısızlık sonrası restart | PASS | Gerçek sahne reload; EventSystem pointer click ve GraphicRaycaster testleri |
| Puan/hedef/süre/fizik sıfırlama | PASS | Reload sonrası sayaç ve serialized başlangıç durumları kontrol edildi |
| Hurricane eşik/event | PASS | 400 başlangıç referansı; 1110 = 3×370; 370/740/1110 tekrarları, sonuncuda tek event |
| Animasyonlu +100 | PASS | Ayrı popup; fotoğraf eventine bağlı yükselme/ölçek/alfa animasyonu; Play eventleri çalıştı |
| Hedef işaretleri ve ekran dışı oklar | PASS | 3 hedef + üs için 4 ayrı yön oku; kamera projeksiyonu ve sahne bağlantıları |
| Radar, kamera, kokpit ve arazi korunması | PASS | Mevcut kod/bağlantılar korundu; spawn radar dışında; fizik uçuşu boyunca kamera/HUD çalıştı |
| On görsel kategori | PASS | ASSET-LISANS tablosu, ayrı hareketli parçalar, dört düğme durumu ve kıyı brifing görseli |
| İdempotent kurulum | PASS | Unity API kurulumu iki kez; tek career/HUD bileşeni, 3 trigger / 4 ok |
| Rota2/Rota3/FlightGame ve ortak scriptler | PASS | İş başı içerik hash'leriyle koruma denetimi; önceki Git değişiklikleri silinmedi |
| Sahne YAML elle düzenleme yok | PASS | Sahne yalnız Unity Editor API ile kaydedildi |
| İnsan oyuncuyla klavye/kamera hissi | NOT TESTED | Otomatik pilot ve fixture testleri yerine insan yorumu yazılmadı |
| İki cümlelik oyuncu gözlemi | NOT TESTED | DENGELEME_NOTU içinde iki açık bekleyen alan |
| Görsellerin özgün üretici/prompt/lisansı | NOT TESTED | Kullanıcı kaynakları var; özgün geçmiş ve hak belgesi yok |
| Özgün föyle eksiksiz madde eşleştirme | NOT TESTED | Bildirilen BMU1421_Hafta04_Ilk_Sortie_Foyu.txt yolu tekrar kontrol edildi, dosya bulunamadı |
| Ayrı teslim kuralları dosyası | NOT TESTED | Kullanıcı dosyanın mevcut olmadığını bildirdi; ek kural uydurulmadı |
| ZIP bütünlük / içerik kontrolü | PASS | 444 dosya; üç izinli kök; her dosya arşivden açılıp SHA-256 ile kaynakla karşılaştırıldı; sahne/asset/belge/ayarlar doğrulandı |

## Test yöntemi ve ölçüm

Gerçek Unity Editor Play Mode **çalıştırıldı**. Dördüncü tam fizik denemesi başarılı:
195.219 oyun saniyesi, 3/3, 370 puan. Zaman ölçeği 3 ile hızlandırılmıştır.
Uçuş sırasında test pilotu mevcut kontrolcünün girdilerini sürdü; uçak teleport
edilmedi ve hız/konum doğrudan zorlanmadı. Gerçek insan Play testi yapılmadı.

Ayrı senaryolar, uçağı test amacıyla trigger/zemin konumlarına yerleştiren kontrollü
fixture'lardır. Bunlar puan, timer, çarpışma, düğme ve reload doğrulamasıdır; rota
süresi veya oyuncu becerisi ölçümü değildir. Son Play turunda assertion hatası 0.
Kanıtlar: Assets/Belgeler/TestKaniti. Tam yardımcı loglar Rota4Checks/Week4Final
altındadır ve kişisel Editor/License logları teslim ZIP'ine konulmamıştır.

İzole test kopyasının ilk import'u com.unity.ai.inference paketinde EPERM hatasıyla
başarısız oldu. Yalnız bu kopyadan AI Assistant/Inference Editor paketleri çıkarıldı;
mevcut transitive Newtonsoft.Json 3.2.2 açık referans olarak korundu. Gerçek proje ve
teslim Packages dosyaları değişmedi. Input System/URP/oyun kodu sürümleri aynı.
Önceki import denemesinde UnityEditor.Search iç indeksleme hatası görüldü; oyun kodu
stack'i değildi. Son Play turunda oyun kodu istisnası veya derleme hatası görülmedi.

## Oluşturulan / değiştirilenler

Yeni: Rota4Career.cs, Rota4Week4HUD.cs, Rota4FinalSetup.cs,
Rota4FinalVerification.cs ve yalnız Editor testinde kullanılan Rota4PlayVerification.cs.
Yeni görsel: CoastalBriefing.png (sağlanan kaynak PNG'nin değişmeden import'u).
Yeni belgeler: DENGELEME_NOTU.md, ASSET-LISANS.md, HAFTA4_SON_KONTROL.md,
ROTA4_KULLANIM.md ve TestKaniti.

Güncellenen: SortieMission.cs (timer, bonuslar, başarısızlık), SortieHUD.cs (kalan süre,
renk ve puan dökümü), Rota4GameOverUI.cs (timeout başlığı), Rota4 sahnesi ve Rota4
Editor doğrulama araçlarının beklenen bonus hesapları. GercekciUcakKontrol,
Rota4UcakKontrol, Radar ve kamera kontrol kodları bu görevde değiştirilmedi.

## Teslim ve kullanım

Beklenen ZIP: C:/Users/acer/Desktop/Hangar01/Deliverables/BMU1421_23080410029_H4.zip
Kök dizinler yalnız Assets, Packages, ProjectSettings. Library/Temp/Logs/Obj,
yedekler, _Recovery, test çalışma kopyası ve kişisel kayıtlar dışarıda bırakılır.

Unity'de Assets > Refresh ardından Rota4 sahnesini yeniden açın. Normal kullanımda
kurulum gerekmez; ekleri tekrar bağlamak gerekirse:
Hangar 01 > Rota4 > Hafta 4 Eksiklerini Tamamla.

Kalan manuel işler: gerçek oyuncu denemesi ve iki gözlem cümlesi; özgün görsel
üretim/lisans belgeleri; diskte bulunamayan föyün tam maddeleriyle son akademik kontrol.
Öğrenci numarası biliniyor, geçici dosya adı kullanılmadı.
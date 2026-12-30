# Serbest bölüm erişimi ve bomba kamerası — 23.10.2026

PASS: iki bölüm sıfır kariyer puanıyla seçilebilir; OYUNA BAŞLA Rota4 açar.
1110 artık erişim koşulu değildir. Eski puanlar/ödül kayıtları silinmedi; başarılı Rota4
puan kaydı korundu. Eski eşik alanları kayıt/API uyumluluğu için kalır, erişimi sınırlamaz.
PASS: başarılı Rota4 sonrası Next sıfır puanda görünür. Menü kilit metni ve ilerleme çubukları kaldırıldı.

## Tanı / düzeltme
Mevcut PiP doğrudan girişte ve menüden girişte çalıştı; menü kaynaklı kaybolma yeniden üretilemedi.
Referanslar, kamera, RT, Canvas, prefab VFX Start olayı ve sahne filtresi geçerliydi.
Kesin bulunan sorun: V kapatınca takip referansı siliniyor, yeniden açmak havadaki bombayı
izlemeye dönmüyordu; kapalı durum da görünmüyordu. Son bırakılan bomba saklanıyor,
V yeniden açınca izleniyor; küçük AÇIK/KAPALI [V] etiketi eklendi. Eksik UI referansı artık hata bildirir.
Varsayılan açık; yeniden yüklemede sıfırlanır. Fizik, hasar, puan, ikmal ve VFX değiştirilmedi.

## Doğrulama
PASS: Unity 6000.3.22f1 runtime + Editor derleme (asıl Unity referansları ve doğrulama projesi).
PASS: 30 odaklı Play kontrolü. Sıfır puan, iki seçim, Start, Next görünürlüğü,
menü girişi, gerçek B/V klavye olayları, takip, ikinci bomba, gerçek swept impact,
2.5 saniye bekleme/fade/RT bırakma, restart ve menü dönüşü.
PASS: mevcut input-driven kalkış/iki bomba/PiP/ana sarsıntı testleri ve görev regresyonları.
Kontrollü yüksekten B/V fixture gerçek fizik kullanır; oyuncuyla uçulmuş yaklaşma değildir.
PASS: Camera.Render çağırmadan otomatik RT çıktıları 1353/3255/5156 farklı renk içerdi;
patlama ve duman PNG'leri görsel incelendi. Play sırasında alınan tam HUD kompoziti de incelendi.
NOT TESTED: insan tarafından canlı Game penceresinde uçuş, farklı donanım/standalone build.
Gözlem: yüksekten düşüş RT'sinin uzak arazi bölümünde şeritlenme var; patlama/duman
net görünüyor. Bu görevde arazi/renderer ayarları değiştirilmedi.
İlk testteki B hatası testin aynı karede iki InputSystem.Update çalıştırmasından kaynaklandı;
fixture motorun normal input döngüsünü kullanacak şekilde düzeltildi, gameplay input kodu değişmedi.
Doğrulama kopyası aynı oyun paketlerini kullanır; isteğe bağlı AI Editor paketleri orada yoktur.

## Dosyalar / kullanım
Değişen: HangarAnaMenu.cs, HangarGorevGezinme.cs, Rota4Career.cs,
Rota5BombaKamerasi.cs, Editor/HangarMenuKurucu.cs, Generated/MainMenu/MainMenu.unity.
Yeni: HangarErisimPipKontrolu.cs (yalnız Editor test kodu), bu rapor ve kanıtlar.
Rota2/Rota3/Rota4/Rota5/FlightGame sahne dosyaları byte olarak korundu.
Unity Assets > Refresh; Play'i yeniden başlat. Kurulum menüsü çalıştırmak gerekmez.
H5 ZIP sadece Assets/Packages/ProjectSettings, CRC ve her dosyanın SHA-256 kontrolüyle güncellenir.

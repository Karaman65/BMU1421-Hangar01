# Rota5 bomba ve patlama görselleri — 21.10.2026

Yalnız Rota5. Mevcut Bomba, BombaYuku, Rota5DepoHasari, uçuş/kamera/görev kodu ve eski prefablar değiştirilmedi.
Yeni bağımsız `Weapons/BombaVFX.prefab`, görev bombasının hasar ayarlarını korur. Sahnenin bomba referansı
ve kameraya eklenen tek Rota5PatlamaSarsintisi dışında sahne yeniden kurulmadı. İki Hurricane askısı korunur.
İncelemede sahne eski test bombasına bağlıydı; yeni prefab mevcut görev varyantındaki tek hasar bileşenini
kullanır, eski test hasarı ve küre gösterimi kapalıdır. Hasar iki kez uygulanmaz.

## Görsel ayarlar

- `Rota5BombaGorseli.gorselOlcegi=2`: yalnız Visual child ölçeği. Kök1; yeni collider/Rigidbody yok.
  Değer BombaVFX prefab Inspector'ından değiştirilebilir. Bırakma hızı/Euler/sweep/maske/hasar100/yarıçap12 değişmedi.
- `Rota5PatlamaGorseli`:6 tek seferlik Particle System; parlama, genişleyen ateş, koyu yükselen duman,
  yayılan toz, küçük balistik görsel parçacıklar, yüzey normaline hizalanmış şok halkası.
  Toplam üst sınır98 parçacık/patlama; sürekli emission, ışık, parçacık collider'ı veya fizik hasarı yok.
  Alfa/boyut eğrileriyle sönme; kök8,5 s sonra silinir. Duman dünya yukarısına yükselir.
- Üç URP/Particles/Unlit materyal; ateş additive, duman/halka alpha.256px procedural yumuşak doku ve halka,
  alpha korunur, trilinear/mipmap/uncompressed. Harici görsel/eklenti yok.
- Sarsıntı0,28 s; menzil180 m; azami konum0,085 m ve açı0,3°; düzgün zarf ve mesafe azalması.
  Sadece render begin/end arasında geçici poz; her render sonunda tam geri yüklenir. Takip kamerası
  bu sapmayı okumaz; Screen Space Overlay kokpit/HUD hareket etmez. OnDisable da pozu geri yükler.

## Doğrulama

PASS: Unity6000.3.22f1 asıl proje referanslarıyla runtime ve Editor derleme; doğrulama kopyasında
gerçek Unity import/Play. Kopyada isteğe bağlı AI Editor paketleri yok; asıl Packages değiştirilmedi.
PASS: Kurulum iki kez çalıştı; tek kamera bileşeni/prefab, eksik script/dependency yok.
PASS:21 odaklı gerçek Play kontrolü;2x mesh ile aynı Euler konum/hız, gerçek tahmin/isabet,
tek olay/100 hasar,6 URP katmanı, normal hizalama, sınırlandırılmış parçacık ömrü, temizlenme,
gerçek yakın patlama olayından sarsıntı, mesafe azalması, render sonrası sıfır poz kayması ve sabit HUD.
PASS:52 mevcut kontrollü Play görev regresyonu: iki askı, patlama hasarı/puan tekliği,4 depo,
ikmal sınırları, kazanma/kaybetme ve gerçek Button/SceneManager restart.
PASS: Önceki sahneler, ortak kod, eski bomba prefabları ve global ayarlar SHA-256 koruması.

**Görsel kontrol yapıldı:** RTX4050/D3D12 ile gerçek Play Mode'da Camera.Render'dan alınan düşen bomba,
flash/ateş/duman görüntüleri açılıp incelendi. Bunlar canlı parçacık sistemleridir; mockup değildir.
Manuel uçuş veya yeni tam görev turu yapılmadı. Kısa kamera sarsıntısı otomatik render/poz testinde
doğrulandı; insan tarafından oynarken hissi NOT TESTED. Editor Search indeksleme istisnası önceki
doğrulama kopyasında tekrar görüldü; oyun/derleme hatası değildi ve testleri engellemedi.

Kanıtlar: `Hafta5TestKaniti/VFX_*`. Önceki tam görev/180–150 s ölçümleri değişmedi; bu işte tekrar uçulmadı.
Üretim180 s,2 bomba,+90 s ikmal,3 top ve4 depo korunur. Eski föy eksikleri bu görsel görevde çözülmüş sayılmaz.

## Üretim / kaynak kaydı

SoftCloud.png, ShockRing.png ve üç materyal `Rota5VFXKurucu` ile Unity Texture2D/PerlinNoise/
EncodeToPNG kullanılarak21.10.2026'da prosedürel üretildi. AI görsel üreticisi veya harici lisanslı
texture kullanılmadı. Particle ayarları `Rota5PatlamaGorseli` kaynak kodunda; araç Blender değildir.
Dosyalar `Assets/Generated/Rota5/VFX/` ve yeni `Weapons/BombaVFX.prefab` içindedir.

## Kullanım / teslim

Unity Assets > Refresh; Rota5'i diskten yeniden aç. Eski açık kopyanın üzerine Save yapma.
Kurulum zaten kayıtlı; menü gerekmez. Gerektiğinde idempotent menü:
Hangar01 > Rota5 > Bomba Gorsellerini ve Patlamayi Kur.
H5 ZIP yalnız Assets/Packages/ProjectSettings içerir; CRC, dosya başına ve ZIP SHA-256 doğrulanır.

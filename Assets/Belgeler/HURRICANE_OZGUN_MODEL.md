# Özgün Hurricane Mk IIB esinli model

20.10.2026 · BMU1421 / 23080410029 · Blender 5.2.2 LTS / Unity 6000.3.22f1.

Bu model bu proje için bpy ile bağımsız üretilmiştir. Öğretmenin özgün Hurricane
dosyası değildir. Üçüncü taraf mesh, fotoğraf dokusu, bayrak, ulusal/askerî arma
veya tescilli kaplama kullanılmadı. Kamuflaj görseli sinüs alanlarından kodla
oluşturulan özgün bir PNG'dir. Özgün dosya bulunmuş gibi kaynak veya lisans geçmişi uydurulmadı.

- Kaynak betik: `Hangar01/blender/create_hurricane_iib.py`.
- Düzenlenebilir dosya: `Hangar01/output/Hurricane_Original.blend`.
- Unity modeli: `Assets/Models/Hurricane_Original/Hurricane_Original.fbx`.
- Özgün 1024² doku: aynı klasörde `Hurricane_Camo.png`; URP malzemeleri de bu klasörde.
- Ölçüler yaklaşık 12,2 m açıklık × 9,8 m uzunluk × 3,36 m yükseklik; 8.382 üçgen.
- Basitleştirilmiş tanınabilir silüet: tek alçak kanat, uzun kaporta, çerçeveli kabin,
  radyatör, kuyruk, üç pallı pervane, açık iniş takımı ve kanat altı askıları.
  Tarihsel imalat çizimi veya birebir restorasyon modeli olduğu iddia edilmez.

Görsel aile/silüet bağlamı için incelenen kaynaklar:
[RAF Museum Hurricane koleksiyonu](https://www.rafmuseum.org.uk/research/collections/hawker-hurricane-iic/),
[IWM Mk IIB katalog kaydı](https://www.iwm.org.uk/collections/item/object/205065054).
Bu sayfalardan mesh/doku/arma kopyalanmadı. IWM katalog sayfasının tam içeriğine erişim kısıtlıydı.

## Sahne bağlantısı

Yalnız Rota5 değişti. Eski `Nu_D36` kökü, Rigidbody, collider'lar, uçuş/sağlık/çakılma,
kamera, HUD, radar ve görev referansları korundu. Eski render bileşenleri ve eski görsel
pervane döndürücüsü bu sahnede kapatıldı; eski mesh ve nesneler silinmedi.
Yeni model `Nu_D36/HurricaneVisual` altında; `Rota5UcakReferansi.gorselKok` buna bağlıdır.
Eski collider'lar uçağın yaklaşık fizik temsili olarak kaldı; yeni silüete göre yeniden şekillendirilmedi.

`Pervane` ayrı mesh'tir. Dönme merkezi motor eksenindedir; Unity'de
`HurricanePropellerPivot` üzerindeki mevcut `PervaneDondur` scripti yerel +Z çevresinde döndürür.
`BombMount_L` ve `BombMount_R` ayrı Transform'lardır. Küçük `Rota5HurricaneGorseli`
bağlayıcısı ilk bombayı soldan, ikinciyi sağdan bırakır; ikmalde yeniden soldan başlar.
Bomba fiziği ve görev sınıfları değiştirilmedi.

Menü: **Hangar 01 > Rota5 > Ozgun Hurricane Gorselini Kur**.
Kurulum ikinci çalıştırmada ikinci model/animasyon/bağlayıcı oluşturmaz.

## Doğrulama

- Blender komut satırında gerçek .blend/FBX üretimi ve boyut/pivot kontrolleri PASS.
- Blender üç çeyrek ve üst görünüş render'ları görsel olarak incelendi.
- Unity import/URP doku-malzemeleri, +Z burun/+Y yukarı, metre ölçeği,
  yer minimumu, üç görsel mesh, iki askı, tek bağlayıcı ve eksik script kontrolleri PASS.
- Unity'nin kendi kamerasıyla Rota5 içinde alınan model önizlemesi görsel olarak incelendi.
- Uçuş/Rigidbody/collider/kamera/görev konfigürasyonu kurulum öncesi/sonrası değişmedi.
- Mevcut 48 kontrollü Phase5 Play Mode testi yeni modelle PASS; pervane dönmesi gözlendi.
  Bombalar, ikmal, dört depo, süre/sağlık/çakılma kaybı ve yeniden başlatma çalıştı.
- Manuel pilot uçuşu, tam muharebe turu veya yeni silüetle hassas iniş testi yapılmadı.
- Rota2/Rota3/Rota4/FlightGame ve mevcut script/prefab dosyaları hash ile korundu.

Kontrol raporları ve Unity önizlemesi `Rota5Checks/Hurricane/` altında,
Blender önizlemeleri `Hangar01/output/Hurricane_Original_*.png` altındadır.
Güncel H5 ZIP bu model, doku, malzemeler, scriptler ve kaynak kopyalarını içerir; bkz. HAFTA5_SON_KONTROL.md.

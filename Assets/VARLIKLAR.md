# VARLIKLAR — Bölüm 1–3 ve ortak varlıklar

Her asset bir satır: varlık, kaynak bağlantısı, lisans, değiştirdin mi, YZ ise araç ve istem (GDD §8).
Bilgiler oyundaki KÜNYE ekranıyla aynıdır (`Assets/Yayin/Resources/Yayin/Kunye.txt`).

| Varlık | Kaynak (adres) | Lisans | Değiştirdin mi? | YZ ise araç ve istem |
|---|---|---|---|---|
| Unity 6 oyun motoru (6000.3.22f1) | Unity Technologies | Unity Editor Yazılım Koşulları (Unity Personal) | Hayır | — |
| Universal Render Pipeline paketi (17.3.0) | Unity Technologies | Unity Companion License | Hayır | — |
| Input System paketi (1.20.0) | Unity Technologies | Unity Companion License | Hayır | — |
| Unity UI paketi (2.0.0) | Unity Technologies | Unity Companion License | Hayır | — |
| LegacyRuntime yazı tipi (bütün arayüz yazıları) | Unity Technologies, Unity ile gelen yerleşik yazı tipi | Unity ile birlikte dağıtılır | Hayır | — |
| Kokpit arayüz görselleri (10 görsel: kokpit çerçevesi, gösterge yüzü ve ibresi, gaz kolu, pusula şeridi, hedef işaretleri, düğme durumları, puan kâğıdı, kıyı arka planı) | [BMU1421 Hafta 4 föyü, örnek arayüz görselleri](https://api.davut.tech/public/courses/fall/BMU1421/hafta-04-mekanikler-donguler-ve-sistem-tasarim/4.Hafta/index.html) · Yapımcı: Dr. Öğr. Üyesi Davut Arı · Kayıt: `Belgeler/ASSET-LISANS.md` | Ders materyali; föyde ayrı lisans yazmıyor, yalnız ders kapsamında kullanıldı | Evet: arka plan temizlendi ve kırpıldı | Üretken görsel modeli; istemler föydeki Prompt 01–10 |
| Nu.D.36 uçak modeli (Bölüm 1) | Bu projede Blender betiğiyle üretildi (`blender/create_nu_d36.py`) | Kendi çalışmamız | — | — |
| Hurricane Mk IIB esinli uçak modeli ve kamuflaj dokusu | Bu projede Blender betiğiyle üretildi (`Belgeler/HURRICANE_OZGUN_MODEL.md`) | Kendi çalışmamız | — | — |

# VARLIKLAR — Bölüm 4 · Kurşun Dağları

## Şu anki durum

Sahnedeki bütün Bölüm 4 varlıkları şu an **proje içinde, kodla üretilmiş yer tutuculardır**
(`Assets/Bolum4/Editor/Bolum4Kurucu.cs`). Dışarıdan indirilmiş bir dosya yoktur, lisans sorunu da yoktur.
Föyün 01. adımı (10 puan) hazır asset indirmeyi istiyor: indirdiğin her modeli aşağıdaki tabloya ekle
ve ilgili prefab'ın `Model` çocuğunu onunla değiştir (bkz. "İndirilen modeli takmak").

| Varlık | Kaynak (adres) | Lisans | Değiştirdin mi? | YZ ise araç ve istem |
|---|---|---|---|---|
| Lokomotif ve 3 vagon (`Bolum4/Tren`) | Proje içi, `Bolum4Kurucu.Lokomotif/Vagon` | Kendi çalışmam | — | Yok |
| Ray hattı, travers, balast (`Bolum4/Modeller/RayHatti.asset`) | Proje içi, `Bolum4Kurucu.RayMesh` | Kendi çalışmam | — | Yok |
| Sarp dağlık arazi (`Bolum4/Arazi/KursunDaglari.asset`) ve çim/kaya/kar dokuları | Proje içi, Perlin gürültüsüyle üretildi | Kendi çalışmam | — | Yok |
| Viyadük, istasyonlar, üs pisti ve hangarlar | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Tank (`Bolum4/Prefablar/Tank.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Uçaksavar (`Bolum4/Prefablar/Ucaksavar.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Düşman uçağı (`Bolum4/Prefablar/DusmanUcak.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Duman dokusu, namlu parlaması | Proje içi, kodla üretildi | Kendi çalışmam | — | Yok |
| Oyuncu uçağı (Hurricane görseli, Nu_D36 fiziği) | Bölüm 3'ten; bkz. `Belgeler/HURRICANE_OZGUN_MODEL.md` | Kendi çalışmam | Hayır | Yok |
| Kokpit arayüz görselleri | Bölüm 1'den; bkz. `Belgeler/ASSET-LISANS.md` | O belgedeki kayda göre | Hayır | O belgede |

<!-- İndirdiğin asset'leri bu satırların altına ekle, örnek:
| Lokomotif | https://kenney.nl/assets/train-kit | CC0 | Evet: ölçek 15 m, renk | Yok |
| Tank | https://sketchfab.com/3d-models/... (yazar: ...) | CC BY 4.0 | Evet: arma kaldırıldı | Yok |
-->

Modellerde gerçek bir devletin arması, bayrağı ya da sembolü yok (GDD §17). Oyunda insan figürü yok (GDD §9.3).

## İndirilen modeli takmak

1. Modeli `Assets/Bolum4/Modeller/` içine sürükle; Inspector'da Scale Factor'ü lokomotif ~15 m olacak şekilde ayarla, **Apply**.
2. `Assets/Bolum4/Prefablar/Tank.prefab` gibi prefab'a çift tıkla (Prefab Mode).
3. `Model` çocuğunun altındaki küp parçaları sil, indirilen modeli `Model`'in altına sürükle.
   `Model` üzerindeki Box Collider'ı yeni boya göre büyüt. `Taret` ve `Namlu` adlı boş nesneleri modelin taretine/namlusuna taşı.
4. Kaydet: sahnedeki bütün kopyalar şablondan değişir.
5. Tren için `Bolum4/Tren/Lokomotif` ve `Vagon_1..3` altındaki parçaları aynı şekilde değiştir.
   Kurucu aracı tekrar çalıştırırsan (Hangar 01 > Bolum4) prefab'lar ve tren yeniden üretilir; model değiştirdikten sonra kurucuyu çalıştırma.

Kullanmadığın asset'leri zip'ten önce projeden sil.

# VARLIKLAR — Bölüm 5 · Kartal Geçidi

Bölüm 5 varlıkları da **proje içinde, kodla üretilmiş yer tutuculardır** (`Assets/Bolum5/Editor/Bolum5Kurucu.cs`); dışarıdan indirilmiş dosya yok.

| Varlık | Kaynak (adres) | Lisans | Değiştirdin mi? | YZ ise araç ve istem |
|---|---|---|---|---|
| Dağ geçidi ve koy arazisi (`Bolum5/Arazi/KartalGecidi.asset`), çim/kaya/kum/kar dokuları | Proje içi, Perlin gürültüsüyle üretildi | Kendi çalışmam | — | Yok |
| Deniz yüzeyi, Kartal Kayası (işaret noktası), kumsal palet izleri ve boş variller | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Çıkarma gemisi (`Bolum5/Prefablar/CikarmaGemisi.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Karaya çıkan tank (`Bolum5/Prefablar/KaraTank.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |
| Düşman uçağı (`Bolum5/Prefablar/DusmanUcak.prefab`) | Proje içi, Unity primitifleri | Kendi çalışmam | — | Yok |

Gemilerde ve tanklarda insan figürü yok: rampadan yalnız araç iner (GDD §9.3). Arma, bayrak ya da gerçek bir devletin sembolü yok (GDD §17).

# VARLIKLAR — Bölüm 6 · Kokpit

Bölüm 6, Kartal Koyu'nun kokpit katmanlı sahnesidir (`Assets/Bolum6`). Arazi, gemi, tank ve uçak Bölüm 5'teki gibi kodla üretilir.
Bütün sesler ve müzik de kodla üretilir (`Assets/Bolum6/Scripts/Bolum6Ses.cs`); dışarıdan ses dosyası yok.

| Varlık | Kaynak (adres) | Lisans | Değiştirdin mi? | YZ ise araç ve istem |
|---|---|---|---|---|
| Motor, avcı motoru, ateş, patlama, uyarı tonu | Proje içi, kodla sentezlendi (`Bolum6Ses`) | Kendi çalışmam | — | Yok |
| Dört katmanlı müzik (zemin, bas, davul, nefesli) ve vurgu motifi | Proje içi, kodla sentezlendi | Kendi çalışmam | — | Yok |
| Dost bakır üçgen, düşman gri altıgen işaretleri | Proje içi, kodla çizildi (`Bolum6Sekil`) | Kendi çalışmam | — | Yok |

Arayüzde ve menülerde insan yüzü ya da çizimi yok.

# VARLIKLAR — Bölüm 7 · Denge

Bölüm 7, Kartal Koyu'nun ölçüm ve denge katmanlı sahnesidir (`Assets/Bolum7`). Arazi, gemi, tank, uçak, ses ve müzik Bölüm 5 ve 6'daki gibi kodla üretilir; dışarıdan indirilmiş dosya yok.

| Varlık | Kaynak (adres) | Lisans | Değiştirdin mi? | YZ ise araç ve istem |
|---|---|---|---|---|
| Denge verisi (`Bolum7/Denge/Denge.asset`) | Proje içi, ScriptableObject | Kendi çalışmam | — | Yok |
| Vurulma haritası ve ısı haritası görüntüsü | Proje içi, oyunun kendi kara kutu kayıtlarından kodla çizilir (`Bolum7Analiz`) | Kendi çalışmam | — | Yok |
| Oyun testi belgeleri (`Bolum7/Denge/OyunTesti`) ve hata raporları | Proje içi | Kendi çalışmam | — | Yok |

Kara kutu kayıtlarında ad, e-posta ya da cihaz adı yok; her uçuş rastgele bir oturum koduyla yazılır.

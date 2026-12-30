# Rota5 bomba kamerası ve ana sarsıntı — 21.10.2026

## Tanı

Patlama olayı ana kameraya bağlıydı. Önceki180 m menzilinin dışında şiddet0 olduğundan uzaktaki
patlamalarda sarsıntı tamamen kesiliyordu. Yakında0,28 s /0,3° ve düşük zarf etkisi zor fark ediliyordu.
UcakTakipKamerasi LateUpdate sarsıntıyı ezmiyordu: offset URP beginCameraRendering'de uygulanıp end'de
geri alınıyor. URP17.3 kaynak sırası kamera verilerini bu callback'ten sonra hazırlıyor.

## Uygulama

- Rota5PatlamaSarsintisi: ana kamerada süre0,4 s, uzak asgari şiddet0,55; menzil180 m içinde düzgün
  biçimde1'e yükselir. Azami konum0,14 m, açı1,1°; iki sinüs bileşeni ve yumuşak zarf/sönme.
  Her gerçek Patladi olayından bir tetik. Her render sonunda tam poz geri yüklenir; HUD Overlay kalır.
- Rota5PatlamaGorseli yalnız yeni Birakildi bildirimini Start'ta yayınlar. BombaYuku hız/scene ataması
  önceden tamamlanır. Mevcut Carpisti/Patladi ve hasar akışına ikinci patlama eklenmez.
- Rota5BombaKamerasi: tek ayrı Camera ve ihtiyaçta oluşan640×360 ARGB32 RT. Ekran genişliği%25,
  sağ altta radar ile irtifa göstergesi arasındaki boşlukta. Başlık/kenarlık/altın bomba işareti;
  hiçbir UI raycast/input engeli yok. İki yakın atışta en yeni bomba yumuşakça öncelik alır.
- Aynı Bomba.TahminEt integrasyonu0,2 s arayla yalnız kadraj için okunur. Gerçek impact.point/normal
  alınınca kamera patlama alanına bakar; mevcut ateş/duman/toz/şok dalgası render edilir.
  İkincil sarsıntı0,28 s ve yalnız izlenen bombanın gerçek isabetinde bir kez. Ana sarsıntı bağımsızdır.
- Patlama2,5 s izlenir, pencere sönerek kapanır; camera disabled, RT Release/Destroy yapılır.
  V bağımsız InputAction ile aç/kapatır; bütün ayarlar Inspector'da. Duraklatma/yavaşlatma yok.
- İkincil kamera shadows/post/depth/color copy kapalı; AA/HDR kapalı, far650 m. Ek AudioListener yok.
  Ana kamera, uçuş, timer, collider, bomba integrasyonu, hasar, skor ve denge kodu değiştirilmedi.

## Doğrulama

Runtime ve Editor asıl Unity6000.3.22f1 referanslarıyla derlendi. Doğrulama kopyasında aynı oyun paketleri
ile gerçek Play Mode çalıştı; yalnız isteğe bağlı AI Editor paketleri kopyada yoktur. Asıl Packages değişmedi.
23 odaklı Play kontrolü PASS;52 mevcut görev/hasar/puan/ikmal/askı/restart kontrolü PASS.
Gerçek input-only kalkıştan sonra oyuncu yükündeki iki bomba atıldı; uçak ve görev saati PiP sırasında
ilerledi. Yalnız test pilotu gaz/pitch girdisi verdi; oyuncu konumu/kuvveti uçuşta değiştirilmedi.
Ek uzaktaki kontrollü bomba gerçek swept impact ile ana kamerayı bir kez tetikledi. Aynı Play karesinde
shake açık/kapalı world render'ları kaydedildi; render offset'i ölçüldü ve dönüş pozu/HUD sabitliği sınandı.
V tuşu gerçek Input System state olaylarıyla aç/kapatıldı;2,5 s hold/fade/RT cleanup ve reload reset sınandı.
Başsız Editor klavye testinde geçici IgnoreFocus/runInBackground/Editor input politikası kullanılıp finally
içinde geri yüklendi. Asıl projenin giriş veya odak ayarı değiştirilmedi; normal kullanımda Game odaklı olmalı.
Kurulum iki kez çalıştı; tek kamera/pencere, eksik script/dependency yok. Önceki sahneler SHA-256 ile korundu.

**Görsel kontrol:** gerçek Play render'ındaki düşen bomba, PiP ateş/duman ve uzak ana sarsıntı açık/kapalı
görüntüleri açılıp incelendi. PiP/HUD önizlemesi için batch Camera.Render sırasında geçici camera-space
UI ve sarsıntısız ana poz kullanıldı; gerçek oyunda HUD Overlay'dir. Uzak sarsıntının05/06 karşılaştırması
HUD'suz aynı kare world render'ıdır; gerçek isabetin yaklaşık0,271° etkisi ölçüldü ve görünür fark incelendi.
Manuel insan uçuşu veya yeni tam görev turu yapılmadı. Kaynaklar
Hafta5TestKaniti/PiP_* içindedir. Önceki180/150 görev ölçümleri ve föy eksikleri geçerlidir.

## Dosyalar ve kullanım

Yeni: Rota5BombaKamerasi.cs, Rota5BombaKameraKontrolu.cs (Editor-only test),
Editor/Rota5BombaKameraKurucu.cs. Güncel: Rota5PatlamaSarsintisi.cs, Rota5PatlamaGorseli.cs,
Rota5VFXKontrolu.cs (yeni menzil beklentisi), yalnız Rota5.unity ve rapor/kanıtlar.

Unity Assets > Refresh ardından Rota5'i diskten yeniden aç; eski açık kopyanın üzerine Save yapma.
Kurulum zaten kaydedildi; menü gerekmez. İstenirse Hangar01 > Rota5 > Bomba Kamerasi ve Sarsintiyi Kur.
V PiP aç/kapatır; ana sarsıntı PiP'den bağımsız çalışır. H5 ZIP yalnız Assets/Packages/ProjectSettings;
CRC ve tüm kaynak/ZIP dosya SHA-256 doğrulaması yapılır.

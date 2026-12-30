# Rota5 kanat makineli tüfekleri — 23.10.2026

F basılı: otomatik ateş; bırak: dur. Etkin kod/Input Actions içinde F çakışması bulunmadı.
İki namlu Hurricane kanatlarında local (±2.95,1.23,1.44); Inspector'da değiştirilebilir.
16 mermi/sn toplam, dönüşümlü kanatlar; 780 m/s + taşıyıcı uçak hızı, 12 hasar, 2 s ömür.
Mermi, mevcut Bomba.Tara tam segment raycast yardımcısını kullanır; bomba fiziği değişmedi.
0.02 s saf mermi adımı15.6 m. Triggers ve atıcı collider'ları atlanır; en yakın katı engel isabeti tüketir.
Yalnız Rota5TopHasari hasar alır:120 can;10 isabetle top/radar/ses dinleme devre dışı.
Enkaz collider'ı kalır. Depo ve Saglik/puan API'leri oyuncu mermisinden çağrılmaz.
Sınırsız makineli tüfek mühimmatı; bomba kapasitesi/ikmal değişmedi.

## Görsel/ses/HUD
İzli LineRenderer mermiler, kısa ParticleSystem namlu parlamaları, yüzeyde kıvılcım/toz,
merkez + nişangâh ve F - ATES ipucu. Mevcut URP FireAdditive materyali yeniden kullanıldı.
Hafif ses, çalışma anında deterministic noise+sine sönümünden üretildi; dış ses varlığı yok.
Kontroller sayfasına yalnız F satırı eklendi. B/V, PiP, sarsıntı ve eski HUD düzeni korunur.

## Doğrulama
PASS: Unity6000.3.22f1 runtime/Editor derleme; idempotent Editor kurulumu iki kez.
PASS: 21 otomatik Play kontrolü: F tut/bırak, iki namlu, güncel ileri yön,
dalış/dönüş açısında ateş, canlı parlamalar, tracer, ince collider swept isabeti,
kendi uçağını atlama, tek mermiden tek hasar, gerçek AA collider'ına on isabet,
AA disable, gerçek depo collider'ında sıfır hasar/puan, görev sonu/restart.
PASS: mevcut bomba/ikmal/görev/puan/restart regresyonları da geçti.
Testler kontrollü havada fizik/input fixture'larıdır; oyuncuyla uçulmuş görev değildir.
Play'den HUD/kanat görüntüsü alınıp incelendi; ateş parçacıkları ayrıca çalışma anında doğrulandı.
NOT TESTED: manuel uçuş/nişan alma hissi, sesi dinleyerek ton/şiddet değerlendirmesi.
Doğrulama kopyasında oyun paketleri aynı; opsiyonel AI Editor paketleri yoktur.
Rota5 mevcut serialized satırlarında silme yok; Rota2/Rota3/Rota4/FlightGame dosyaları değişmedi.

## Dosyalar / kullanım
Yeni: Rota5KanatSilahlari.cs, Rota5OyuncuMermisi.cs, Rota5TopHasari.cs,
Rota5KanatSilahKontrolu.cs (Editor-only test), Editor/Rota5KanatSilahKurucu.cs,
Generated/Rota5/Guns/PlayerBullet.prefab ve Tracer.mat.
Güncel: Rota5.unity ek bileşen/HUD/namlular; MainMenu.unity ve HangarMenuKurucu.cs yalnız kontrol metni.
Unity Assets > Refresh; Rota5 sahnesini yeniden aç. Kurulum zaten kayıtlı.
Gerekirse Hangar 01 > Rota5 > Kanat Makineli Tufeklerini Kur.
H5 ZIP CRC ve dosya bazlı SHA-256 ile doğrulanır.


## 23.10.2026 yeni hasar kuralı
Depolar varsayılan olarak13 mermiyle imha edilebilir ve normal100 puanı bir kez verir.
SadeceBomba seçeneği sıkı föy modunu geri getirir. AA10 isabet. Bomba anında imha eder.
Güncel testler/sınırlar: ROTA5_HASAR_YUZEY_KONTROL.md.

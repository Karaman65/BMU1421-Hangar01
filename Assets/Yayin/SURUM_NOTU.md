# NU.D.36 · Hangar 01 — Sürüm Notu

## 1.0.0 · 7 Aralık 2026 · ilk yayın

Platform: Windows 64 bit · klavye ve fare. Oyunu `NUD36.exe` ile açın; Unity gerekmez.

### Eklenenler

- **Yedi bölüm**, hepsi kapaktan (ana menü → BÖLÜM SEÇ) açılıyor:
  - 01 Çakıl Burnu: keşif, üç hedef, üsse dönüş
  - 02 Sınır Hattı: bombardıman, ikmal, Hurricane
  - 03 Bulut Koridoru: gece, ışıldaklar, köprü
  - 04 Kurşun Dağları: tren koruma, tank, uçaksavar
  - 05 Kartal Geçidi: geçit, koy, çıkarma gemileri
  - 06 Kokpit: Kartal Koyu; sesler, sarsıntı, duraklatma ve ayarlar
  - 07 Denge: Kartal Koyu; kara kutu, itibar, sürümlü kayıt
- **Kapakta sürüm numarası** (sağ alt köşe).
- **KÜNYE ekranı**: hazır varlıkların adı, yapımcısı ve lisansı, ayrıca projede üretilenler.
- **Esc ile kapağa dönüş**. Bölüm 1–5'te Esc doğrudan kapağa döner. Bölüm 6–7'de Esc duraklatma menüsünü açar; oradaki ANA MENÜ kapağa döner. Kapakta Esc açık paneli kapatır, ÇIKIŞ oyunu kapatır.

### Değişenler

- Bölüm 4: bomba sayısı 10, her düşman türünden 2 tane, her düşman tek bombayla düşer, yolculuk 1 dakika (denge kararı).
- Bölüm 5–7: düşman avcılar görüş konisi, görüş hattı ve sesle oyuncuyu fark ediyor; tanklar engellerin çevresinden yol buluyor.
- Bölüm 7: düşman avcıların ateş aralığı, isabeti ve sayısı ile Kartal Nişanı eşiği artık tek bir denge dosyasından okunuyor.

### Düzeltilenler

- Bölüm 4, 5 ve 7 sahneleri yeniden kurulduğunda derleme listesindeki kayıtları eski kalıyordu; derlenmiş oyunda bölüm açılmayabiliyordu (H-01, H-04).
- Bölüm 6: bomba isabetinde ekran sarsılmıyordu (H-02).
- Bölüm 5: uzaktaki düşman avcının durum yazısı üst panelin altında kalıyordu (H-03).
- Bölüm 6: sarsıntı ayarı 0 yapıldığında süren sarsıntı durmuyordu.
- Bölüm 7: F3 performans grafiği gaz kolunun ve bildirim yazısının üstüne biniyordu.

Hata raporlarının adımları ve doğrulamaları: `Assets/Bolum7/Denge/HATA_RAPORLARI.md`.

### Bilinen hatalar ve eksikler

- Bölüm 1'deki kokpit arayüz görsellerinin yapımcısı ve lisansı bilinmiyor (künyede yazılı). Bu bilgiler bulunmadan oyun herkese açık bir mağazada yayımlanmamalı.
- Nu.D.36 uçak modelinin (Bölüm 1) yapımcı ve lisans kaydı eksik.
- Bölüm 1–5'te Esc onay sormadan kapağa döner; o uçuştaki ilerleme kaydedilmez.
- Bölüm 7'nin denge değerleri henüz oyun testi verisiyle ayarlanmadı (`Assets/Bolum7/Denge/DENGE_NOTU.md`).
- Bölüm 4 açılırken bir kez yaklaşık yarım saniyelik takılma görüldü (iki derleme testinden birinde; sonraki açılışlarda yok).

### Etik sınır kararı

Oyunda insan göstermiyoruz, vurulan her şey araç ve malzemedir: oyun savaşın lojistiğini anlatır ve kimsenin acısını oyun malzemesi yapmak istemiyoruz.

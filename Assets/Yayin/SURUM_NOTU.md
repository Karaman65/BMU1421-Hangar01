# NU.D.36 · Hangar 01 — Sürüm Notu

## 1.0.1 · 31 Aralık 2026 · oyun testi derlemesi

3 kişilik oyun testi için. Platform: Windows 64 bit · klavye ve fare. Oyunu `NUD36.exe` ile açın; Unity gerekmez.

### Değişenler

- Bölüm 5–7: uçuş geçidin son bölümünde başlıyor; koya yaklaşık 10 saniyede çıkılıyor.
- Bölüm 5–7: ilk dalgadaki 4 gemi kıyıdan 600 m açıkta başlıyor. Sonraki gemiler eskisi gibi 1100 m açıkta beliriyor.
- Bölüm 5–7: bomba sayısı 10'dan 16'ya çıktı.
- Bölüm 5–7: düşman avcının ateş aralığı 0,3 → 0,45 → 1,0 sn, saçılması 1,4° → 1,8° → 4°, mermi hasarı 2 → 1 oldu. Avcılar gelmeye ve ateş etmeye devam ediyor ama daha seyrek, daha dağınık ve daha hafif vuruyor. Neden: 0,45'le kendi uçuşlarımda avcılar hâlâ çok çabuk vuruyordu. Bu değişiklikten önceki uçuşlar denge notunda "Sonra" verisi sayılmaz.
- Bölüm 6–7: DALIŞ / AGL / BOMBA kâğıdı ekranın sol ortasından sol kenara, görev kâğıdının altına alındı. Ekran dışındaki gemiyi gösteren ok ve hedef işareti kâğıdın üstüne binmiyor. Bölüm 1–5'te kâğıdın yeri aynı.
- Künye: Nu.D.36 uçak modeli (Bölüm 1) · bu projede Blender betiğiyle üretildi (blender/create_nu_d36.py) · kendi çalışmamız.
- Bölüm 6–7: görev sonu ekranı artık kendi bölümünün adını yazıyor (BÖLÜM 6 / KOKPİT, BÖLÜM 7 / DENGE); önceden ikisinde de BÖLÜM 5 / KARTAL GEÇİDİ yazıyordu.
- Künye: kokpit arayüzündeki 10 görselin kaydı tamamlandı.
  - Kaynak: BMU1421 Hafta 4 föyü, örnek arayüz görselleri
  - Yapımcı: Dr. Öğr. Üyesi Davut Arı (üretken görsel modeli, föydeki Prompt 01–10)
  - Lisans: ders materyali; föyde ayrı lisans yazmıyor, yalnız ders kapsamında kullanıldı
  - Değişiklik: arka plan temizlendi ve kırpıldı
- Bölüm 7, kayıt hatası düzeltildi: `kayit.json` ya da kara kutu dosyası o an başka bir programın elindeyse (ör. virüs taraması) görev sonunda sonuç ekranı açılmayabiliyor, izin verilen uçuş hiç kaydedilmeyebiliyordu. Artık yazma birkaç kez yeniden deneniyor; yine olmazsa oyun bellekteki değerle sürüyor. Kara kutunun yazılamayan satırları sonraki olayda ya da bölüm kapanırken yazılıyor.
- Bölüm 7, onam: ekran ve `OyunTesti/ONAM.md` yalnız kara kutu dosyası için söz veriyor; Unity motorunun kendi teknik istatistiğini ayrıca topladığını ve onda bilgisayar adı geçebileceğini söylüyor. Projede Unity'nin Engine Diagnostics ayarı kapatıldı.
- İLERLEMEYİ SIFIRLA artık Bölüm 7 itibarını, tamamlanan bölümleri ve oturum sayısını da sıfırlıyor. Olay kaydı tercihi kalıyor.

### Bilinen hatalar ve eksikler

- Denge henüz 3 kişilik testle doğrulanmadı.
- Kokpit arayüzündeki 10 görsel ders materyali ve yalnız ders kapsamında kullanıldı; oyun bu görsellerle herkese açık bir mağazada yayımlanmamalı.
- 1.0.0 bölümünde yazılı öteki maddeler geçerli: Bölüm 1–5'te Esc onay sormadan kapağa döner; Bölüm 4'ün ilk açılışında kısa bir takılma olabiliyor (duman testinde 0,8 sn, ikinci açılışta yok).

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

- Bölüm 1'deki kokpit arayüz görsellerinin yapımcı ve lisans kaydı eksik. (1.0.1'de tamamlandı: BMU1421 Hafta 4 föyü, ders materyali.)
- Nu.D.36 uçak modelinin (Bölüm 1) yapımcı ve lisans kaydı eksik. (1.0.1'de tamamlandı.)
- Bölüm 1–5'te Esc onay sormadan kapağa döner; o uçuştaki ilerleme kaydedilmez.
- Bölüm 7'nin denge değerleri henüz oyun testi verisiyle ayarlanmadı (`Assets/Bolum7/Denge/DENGE_NOTU.md`).
- Bölüm 4 açılırken bir kez yaklaşık yarım saniyelik takılma görüldü (iki derleme testinden birinde; sonraki açılışlarda yok).

### Etik sınır kararı

Oyunda insan göstermiyoruz, vurulan her şey araç ve malzemedir: oyun savaşın lojistiğini anlatır ve kimsenin acısını oyun malzemesi yapmak istemiyoruz.

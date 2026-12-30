# Rota4 / İlk Sortie

Unity 6000.3.22f1. Sahne: `Assets/Generated/Rota4/Rota4.unity`.

W/S gaz, Shift hızlı gaz, aşağı ok burun yukarı, yukarı ok burun aşağı,
A/D koordineli dönüş, Q/E manuel roll, Space fren. Game penceresine odaklanın.
Üç hedefin 60×180×60 metre hacmine girince otomatik fotoğraf çekilir; F gerekmez.
Her hedef 100 puan. Dönüşte piste inip 8 m/s altında 1.5 saniye beklemek +30;
hasarsız tamamlamak +40. Saglik bileşeni varsa hasar eventi bonusu kaldırır.
Mevcut Rota4'te ayrı mermi hasarı yoktur; çakılma zaten başarısızlıktır.

Başlangıçta 150 olan, rota denemesi sonrası 240 saniyeye ayarlanan süre Inspector'da SortieMission.sortieDuration üzerinden ayarlanır.
Son 10 saniye kırmızı. Süre dolması ve çakılma görevi dondurur. Fotoğraf puanları
korunur; iniş/hasarsız bonusu verilmez. YENİ SORTIE sahneyi yeniden yükler.

Sortie puanı yeniden başlatmada sıfırlanır. Rota4Career ayrı kariyer cüzdanına biten
sortinin puanını bir kez ekler; kaybedilen sortide sadece kazanılan fotoğraf
puanları eklenir. PlayerPrefs anahtarları BMU1421.Rota4.CareerPoints.v1 ve
BMU1421.Rota4.Hurricane.v1. Eşik 1110, Inspector aralığı 100–2000. Kilit olayı
bir kez yayınlanır; yeni uçak modeli eklenmez. Kariyer verisi yerel bilgisayardadır;
teslim ZIP'i kişisel kayıt taşımaz.

BRİFİNG paneli oyunu duraklatır; UÇUŞA DÖN devam ettirir. Başarı ve başarısızlık
ekranları dört durumlu düğme takımını kullanır.

Gerekirse yalnızca ekleri tekrar kuran idempotent menü:
Hangar 01 > Rota4 > Hafta 4 Eksiklerini Tamamla
Normal oynama için eski tam sahne oluşturma menüsünü çalıştırmayın.

Otomatik Play testi insan uçuş gözlemi yerine geçmez. HAFTA4_SON_KONTROL.md ve
DENGELEME_NOTU.md dosyalarındaki test sınırlarını okuyun.
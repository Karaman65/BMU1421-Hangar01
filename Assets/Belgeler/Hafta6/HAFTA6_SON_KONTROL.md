# Hafta6 hazırlık kontrolü -03.11.2026

Bu çalışma Hafta6 hazırlığıdır, bitmiş H6-7 teslimi değildir.
Kaynak:öğrencinin paylaştığı Hafta06 ders metni. Resmi PDF kit/şablon yok;
GDD ve kâğıt kiti bu metinden üretilmiş özgün öğrenci şablonlarıdır.

| Föy kontrolü | Durum |
|---|---|
| Isınma4 tur + rol değişimi4 tur | NOT TESTED - gerçek ikili gerekir |
| Gecikmiş duyulan kareyi görme | NOT TESTED |
| Tarayıcı gece kipini oynama | NOT TESTED - bağlantı verilmedi |
| Görev sayfası / başlangıç /3 can /2 bomba / şafak | PASS - taslak tasarım |
| Tek kural bir cümle ve sayı | PASS -3 bulut karesi |
| İki rota | PASS - harita/JSON geometrisi; insanla kazanılabilirlik NOT TESTED |
| Önceden test sorusu | PASS - formlarda evet/hayır sorusu |
| İlk gözlem en az6 satır | NOT TESTED - boş8 satırlık form var |
| Üç soru ve gerçek cevaplar | NOT TESTED |
| Gözleme dayalı tek değişiklik | NOT TESTED - kayıt alanları boş |
| 0.2 ikinci gerçek test | NOT TESTED - boş harita/form hazır |
| Bolum3_GriKutu sahnesi | PASS |
| 1 kare200m / renkler /3 adet1200m hüzme | PASS |
| Kâğıt-ekran süre farkı | NOT TESTED - gerçek kâğıt tur sayısı yok |
| Bölüm1-2 sayıları | PASS - scene-values.json ve kaynak kod/önceki ölçüm kayıtları |
| Bölüm3 tasarımı/Ek A | PARTIAL - tasarım hazır, gerçek fotoğraflar bekliyor |
| Değişiklik günlüğü | PARTIAL - hazırlık günlüğü var, gerçek0.1->0.2 gözlem yok |
| H7 gece/ışıldak AI/köprü hasarı/şafak/sonuç | NOT IMPLEMENTED - sonraki hafta |

## Çalıştırılan gerçek test
Unity6000.3.22f1 runtime/Editor derleme PASS. Kurulum iki kez çalıştı:tek GriKutu,
3 köprü spanı,3 ışın;120m tepe30m rayı kapattı,200m rayı kapatmadı.
Giriş değerleriyle mevcut Rigidbody kontrolcüsü uçuruldu; konum/hız teleportu yok.
Köprüye gidip üs üzerinden dönüş:87.12s, yol2392.59m;
görülen en yüksek hız31.43m/s. Yerden ayrılmış/Y>6m tanımlı kalkış5.12s.
4x zaman ölçeği; iniş ve manuel uçuş yapılmadı. Kişisel kâğıt testinin yerine geçmez.
Son görsel kontrolde rota çizgileri uçağın yüksekliğinden zemine indirildi; uçuş fiziği değişmedi.
Bu yalnız dekoratif çizgi değişimi için uçuş deneyi tekrar edilmedi.
ValidationProject aynı oyun paketlerini kullanır; opsiyonel AI Editor paketleri orada yoktur.
Unity Editor Search indeksleme istisnası vardı; oyun derleme/test kodu hatası değildi.

## Kullanım
Assets > Refresh, sonra Assets/Generated/Rota6/Bolum3_GriKutu.unity aç.
GriKutu root(3000,0,0); Grid50m. Kaynak tasarım Harita_v01.json'da.
W/Shift gaz, oklar pitch, A/D dönüş, Q/E roll; B/F/V bu gri kutuda pasif.
H6 paneli havalanınca süreyi başlatır, köprü yarıçapına girdikten sonra üsse dönüşte bitirir.
Bu bir gece görevi/kazanma/iniş sistemi değildir. Ölçümü ekrandan sıfırlayabilirsin.
Kurulum menüsü:Hangar01 > Rota6 > Kagit Haritasindan Gri Kutu Kur.
Menü JSON0.1 konumlarını uygular. Elle yaptığın0.2 değişikliğini korumak için önce
JSON'u güncelle veya sahnenin ayrıca kopyasını al. Kaydedilmemiş sahne varsa araç durur.
Önceki sahneler/kodlar/paketler korunur. İstenen Arazi için boş8.katman adlandırıldı;
eski nesnelerin katmanları ve fizik matrisleri değiştirilmedi. Unity TagManager biçimini2->3 güncelleyip boş rendering-layer satırlarını normalize etti; mevcut adlı eşlemeler aynı. MainMenu/Build sırası aynı.

## Öğrencinin yapacakları
1.Kiti yazdır; eşinle ısınmayı ve kendi gece haritanı oyna.
2.En az6 gerçek gözlem satırı+üç cevabı yaz; yalnız bir şeyi değiştir, ikinci kez oynat.
3.Kâğıt fotoğraflarını EkA'ya ekle. Gerçek kâğıt süresini15s/tur ile hesapla;
kendi Unity turunu ölçüp farkı yaz. Otomatik87.12s kaydını kişisel ölçüm diye sunma.
4.GDD taslağındaki BEKLİYOR alanlarını gerçek verilerle tamamla.
5.H7 mekaniklerinden sonra nihai BMU1421_23080410029_H6-7.zip hazırlanır.
Son tarih08.11.2026 Pazar23:59. Dönem projesi GDD17.11 ayrı teslimdir.


## 03.11.2026 Unity Bölüm3 tamamlaması
Gece,ışıldak,köprü imhası,şafak/üs dönüşü ve sonuç akışı ayrı Rota7/Bolum3_Gece sahnesinde uygulandı.
H6 gri kutusu korundu. Güncel test/sınırlar:../Hafta7/HAFTA7_UNITY_SON_KONTROL.md.
Gerçek kâğıt testleri/fotoğraflar hâlâ öğrenci tarafından tamamlanmalı.

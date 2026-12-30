# Postmortem · NU.D.36 · Hangar 01 (sürüm 1.0.0)

> **TASLAK.** Aşağıdaki maddeler projenin kayıtlarındaki kanıtlara dayanıyor (test sonuçları, hata raporları, belgeler).
> Kendi deneyiminle karşılaştır: katılmadığın maddeyi değiştir, kâğıt prototip ya da oyun testi gibi senin bildiğin kanıtları ekle.

## En çok değişen bölüm: Bölüm 5 · Kartal Geçidi

Hafta 10'da düşmanlar düz bir hatta uçuyor, tanklar kıyıdan dümdüz ilerliyordu. Hafta 11'de üç şey değişti:
- Avcılara beş durumlu bir karar yapısı verildi (devriye, tespit, takip, ateş, geri çekilme). Avcılar oyuncuyu görüş konisiyle, araya dağ girip girmediğine bakarak ve silah sesiyle fark ediyor.
- Tanklara engellerin çevresinden yol bulma eklendi.
- Düşman yerleşimi, ekranda yazan bir tohum sayısından üretilmeye başlandı.

**Neden değişti:** Düşmanlar oyuncuyu fark etmeden saldırıyordu ve her uçuş aynıydı.
**Neyi düzeltti:** Oyuncu artık dağın arkasına saklanarak avcıdan kaçabiliyor; aynı tohumla aynı uçuş yeniden kurulabiliyor. Bölüm 6 ve 7, bu bölümün üstüne yeni dünya kurmadan katman olarak eklendi.

## İyi giden üç şey

1. **Otomatik Play testleri gerilemeyi yakaladı.** Her bölüm, oyunu gerçekten oynatan bir testle denetlendi (Bölüm 4: 50, Bölüm 5: 48, Bölüm 6: 28, Bölüm 7: 21 kontrol). Her yeni bölümden sonra eski bölümlerin testleri yeniden çalıştırıldı. Bölüm 6'da bomba isabetinde ekranın sarsılmaması (H-02) ve derleme listesindeki eski sahne kimliği (H-04) bu testlerle bulundu.
2. **Kodla üretilen varlıklar lisans sorunu çıkarmadı.** Bölüm 4–7'deki arazi, araçlar, sesler ve müzik kodla üretildi; dışarıdan indirilmiş tek dosya yok. Künyede bu bölümler için soru işareti yok.
3. **Ortak kurucu iş kazandırdı.** Bölüm 5, 6 ve 7 aynı sahne kurucusundan, açılıp kapanan özelliklerle üretildi. Yeni bir bölüm, eski bölümü bozmadan bir haftada eklenebildi.

## Kötü giden üç şey

1. **Lisans kaydı geç tutuldu.** Bölüm 1'deki 10 kokpit görselinin yapımcısı ve lisansı bilinmiyor (`Belgeler/ASSET-LISANS.md`). Bu yüzden 1.0.0 sürümü herkese açık bir mağazaya çıkamaz; sürüm notunda bilinen sorun olarak yazılı.
2. **Bir hata erken "kapandı" sayıldı.** H-01 (derleme listesinde eski sahne kimliği) düzeltildi diye kapatıldı. Oysa doğrulayan test yalnız sahnenin yoldan açılıp açılmadığına bakıyordu, kimliğe bakmıyordu. Hata Bölüm 7'de H-04 olarak geri döndü.
3. **Denge kararları ölçümsüz verildi.** Bölüm 4'te bomba sayısı 2'den 10'a çıktı, düşmanlar türü başına 4'ten 2'ye indi, yolculuk 5 dakikadan 1 dakikaya kısaldı. Bu kararların hiçbiri bir oyun testi sayısına dayanmıyor. Bölüm 7'deki kara kutu bu ölçümü yapabilecek araç, ama veri henüz toplanmadı.

## Bir sonraki projede değiştireceğim bir şey

**Bir hatayı kapatmadan önce, hatanın kendisini doğrudan ölçen bir test yazacağım.** H-01'de "sahne açılıyor mu?" yerine "listedeki kimlik sahnenin kimliğiyle aynı mı?" diye sorulsaydı, hata ilk seferde gerçekten kapanırdı.

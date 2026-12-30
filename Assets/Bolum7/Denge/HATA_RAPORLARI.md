# Hata Raporları

Bu hatalar projenin otomatik Play testlerinde (gerileme testleri: `Bolum5Test`, `Bolum6Test`, `Bolum7Test`) bulundu,
adımlarıyla yazıldı, düzeltildi ve aynı testle doğrulandı.

---

## H-01 · Derleme listesinde Bölüm 4 ve 5 sahnelerinin kimliği (GUID) eski kalıyor

| | |
|---|---|
| **Adımlar** | 1) Editörde **Hangar 01 → Bolum5 → Kartal Gecidi Sahnesini Olustur**'u çalıştır. 2) Aynı menüyü bir kez daha çalıştır. 3) `ProjectSettings/EditorBuildSettings.asset` içinde Bölüm 5 satırının `guid` değerini `Assets/Bolum5/Bolum5_KartalGecidi.unity.meta` içindekiyle karşılaştır. |
| **Beklenen** | İki GUID aynı; derlenmiş oyunda ana menüden Bölüm 5 açılır. |
| **Gerçekleşen** | Listede eski GUID (`e4c835…`), sahnenin kendi GUID'i `7ce401…`. Kurucu sahneyi silip yeniden oluşturunca GUID değişiyor ama listedeki kayıt güncellenmiyordu. Bölüm 4'te de aynı (`88056f…` / `a0104a…`). Editörde fark edilmiyor (sahne yoldan bulunuyor), derlenmiş oyunda sahne listede bulunamayabilir. |
| **Sıklık** | Kurucu her yeniden çalıştığında |
| **Önem / öncelik** | Büyük / hemen (derlenmiş oyunda bölüm açılmayabilir) |
| **Düzeltme** | `Bolum4Kurucu` ve `Bolum5Kurucu` içindeki `SahneListesi()` artık aynı yoldaki eski kaydı silip güncel GUID ile yeniden yazıyor; liste bir kez elle düzeltildi. |
| **Doğrulama** | İlk doğrulama yetersizdi: "derleme listesinde" denetimi yalnızca sahnenin yoldan yüklenebildiğine bakıyordu, GUID'e bakmıyordu. Düzeltme tam değildi; ayrıntı **H-04**'te. Durum: **H-04 ile kapandı**. |

---

## H-02 · Bölüm 6'da bomba isabetinde ekran sarsılmıyor

| | |
|---|---|
| **Adımlar** | 1) Ana menüden **06 KOKPİT**'i aç. 2) Koya uç, bir çıkarma gemisine kilitlen. 3) **B** ile bombayı bırak, gemi batana kadar izle. |
| **Beklenen** | İsabet anında ekran kısa bir an sarsılır, 0,42 sn'de söner (föy: "Bomba isabet edince ekran kısa bir an sarsılıyor"). |
| **Gerçekleşen** | Patlama sesi ve vurgu motifi çalıyor, gemi batıyor; ekran hiç sarsılmıyor. Testte sarsıntı sayacı 0'da kaldı. Uçak vurulunca sarsıntı ise çalışıyordu. |
| **Sıklık** | Her seferinde |
| **Önem / öncelik** | Orta / hemen (föy maddesi) |
| **Neden** | `Bolum6Sarsinti`, görevin `Start`'ında `AddComponent` ile kameraya ekleniyor; `gorev` alanı eklemeden *sonra* atanıyor. Bileşen `OnEnable`'da patlama olayına abone olmak istediğinde `gorev` boştu, abonelik hiç kurulmadı. İkinci sorun: sönme 0,42 sn olduğundan yavaş bir karede sarsıntı görünmeden bitebiliyordu. |
| **Düzeltme** | `Abone()`: görev atandığı anda (Start ve her karede denetim) olaya abone olur. Genlik, sarsıntının başlangıcından geçen süreyle hesaplanıyor; takılan karede sönme en çok 1/30 sn ilerliyor. |
| **Doğrulama** | Bölüm 6 testi: "bomba isabetinde ekran sarsıldı (en büyük genlik 1,00) ve saniyenin kesrinde söndü" — 28/28. Durum: **kapandı**. |

---

## H-03 · Bölüm 5'te uzaktaki avcının durum yazısı üst panelin altında kalıyor

| | |
|---|---|
| **Adımlar** | 1) **05 KARTAL GEÇİDİ**'ni aç. 2) Koyun üstünde, gemilere doğru yüksekten bak; uzaktaki avcı ekranın üst ortasında kalsın. |
| **Beklenen** | "AVCI · DEVRİYE" yazısı okunur. |
| **Gerçekleşen** | Yazı yarı saydam üst panelin arkasına düşüyor, silik ve okunmuyor (ekran görüntüsü: `Bolum5Checks/03_filo.png`). |
| **Sıklık** | Avcı ekranın üst ortasındayken her seferinde |
| **Önem / öncelik** | Küçük / planla |
| **Düzeltme** | Panelin kapladığı bölgeye düşen durum yazıları gösterilmiyor (`Bolum5HUD.Etiketle`). |
| **Doğrulama** | Bölüm 5 gerileme testi 48/48. Durum: **kapandı**. |

---

## H-04 · H-01'in düzeltmesi yetmedi: yeni kurulan sahnenin kaydı yine eski GUID'i taşıyor

| | |
|---|---|
| **Adımlar** | 1) Editörde **Hangar 01 → Bolum7 → Denge Sahnesini Olustur**'u çalıştır. 2) Aynı menüyü bir kez daha çalıştır. 3) `ProjectSettings/EditorBuildSettings.asset` içinde Bölüm 7 satırının `guid` değerini `Assets/Bolum7/Bolum7_Denge.unity.meta` içindekiyle karşılaştır. |
| **Beklenen** | İki GUID aynı (H-01'in düzeltmesinden sonra böyle olmalıydı). |
| **Gerçekleşen** | Listede `f5bc3a…`, sahnenin `.meta` dosyasında ve varlık veritabanında `982aed…`. Listedeki GUID sahnenin ilk kurulduğu andan kalma; kurucu kaydı "değiştirdiği" hâlde değer güncellenmiyor. |
| **Sıklık** | Sahne her yeniden kurulduğunda |
| **Önem / öncelik** | Büyük / hemen (derlenmiş oyunda bölüm açılmayabilir) |
| **Nasıl bulundu** | Bölüm 7 testine, sahne kurucusu iki kez çalıştıktan sonra 4 sahnenin GUID'ini dört yerden (bellekteki liste, varlık veritabanı, `.meta` dosyası, diskteki liste) karşılaştıran bir denetim eklendi (`Bolum7Test.SahneGuidleri`). Denetim ilk çalışmada bu farkı yakaladı. |
| **Neden** | `new EditorBuildSettingsScene(yol, true)` aynı yoldaki eski sahnenin GUID'ini getiriyordu. Kayıt aynı yolla yeniden yazıldığı için liste değişmemiş sayılıyordu. |
| **Düzeltme** | `Bolum4Kurucu` ve `Bolum5Kurucu` içindeki `SahneListesi()`: sahne önce eşzamanlı olarak içe aktarılıyor, GUID varlık veritabanından açıkça alınıyor (`AssetPathToGUID`). Eski kayıt önce listeden çıkarılıyor, sonra yeni GUID ile aynı sıraya geri ekleniyor. |
| **Doğrulama** | Bölüm 7 testi 21/21: sahne kurucusu iki kez çalıştıktan sonra derleme listesindeki 4 sahnenin GUID'i .meta dosyalarıyla aynı. Bölüm 4 testi 50/50; Bölüm 4 sahnesi yeniden kurulduktan sonra liste ile `.meta` aynı. Durum: **kapandı**. |

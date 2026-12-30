# Dengeleme Notu — Hafta 4 / İlk Sortie

Öğrenci: Ahmet Karaman — 23080410029. Rapor tarihi: 2026-10-17.

## Gerçek test ve ölçüm yöntemi

Unity 6000.3.22f1 Editor executable, gerçek Play Mode, Rota4 sahnesinin izole
kopyası. Otomatik pilot, Rota4UcakKontrol'ün mevcut gaz/pitch/dönüş girdilerine
komut verdi. Tam rota denemesinde uçak konumu veya hızı zorla atanmadı: mevcut
Rigidbody kuvvetleri, lift, drag, yer teması ve gerçek hedef trigger'ları çalıştı.
Zaman ölçeği 3 ile hızlandırıldı; aşağıdaki süre **oyun içi süre**, insan oyuncunun
reaksiyon/oynama süresi veya duvar saati ölçümü değildir. Bu insan oynanış testi değildir.

Son başarılı deneme:
- Kalkış: yaklaşık 4.76 saniye.
- Üç ana hedef: 3/3; gerçek trigger temaslarıyla 300 puan.
- Tırmanış/alçalma düşey hız aralığı: -3.77 ile +4.58 m/s.
- En yüksek dünya Y irtifası: 124.63 m.
- Piste güvenli iniş, fren ve görev tamamlama: **195.219 saniye**.
- Son puan: **370 = 300 keşif + 30 iniş + 40 hasarsızlık**.
- Çakılma: hayır. Son duruş pist içinde, yaklaşık Z=199 m.
- Kanıt: TestKaniti/completed-flight.txt, play.txt, flight-success.png.

Önceki denemeler gizlenmedi: ilk iki otomatik yaklaşım engel çarpmasıyla bitti
(173.96 ve 181.00 s; 300 puan); üçüncü denemede güvenli yer teması oldu fakat
uçak pist sonundan yaklaşık 8 m ileride durdu, görev tamamlanmadı. Dördüncü
denemede yalnız test pilotunun yaklaşımı düzeltildi. Gerçek uçuş kontrolcüsü
bu görevde değiştirilmedi.

## Süre dengesi

Başlangıç geri sayımı 150 saniyeydi. Ölçülen başarılı rota 195.219 saniye sürdüğü
 için mevcut Rota4 sahnesinde **240 saniye** kullanılır (yaklaşık 44.8 s pay).
SortieMission sınıfının başlangıç değeri 150 olarak kalır; sahne yapılandırması
240'tır ve Inspector'dan ayarlanabilir. İnsan pilotla yeniden değerlendirilmelidir.
Son 10 saniye kırmızı, süre bitince SÜRE DOLDU ve yeniden başlatma çalışır.

## Kilit eşiği deneyi

Mevcut ders PuanCuzdani kodundaki ilk eşik: **400**. Bu korunan dosya değiştirilmedi.
Rota4'e özel Rota4Career eşiği: **1110 = 3 × ölçülen 370**; Inspector Range 100–2000.
UcakAcildi eventi yalnızca eşik ilk kez geçildiğinde yayınlanır; yeni model üretilmez.

Gerçek Play Mode'da ayrı kontrollü trigger/üs testleri, gerçek sahne yeniden
 yüklemeleriyle üç kez çalıştırıldı:

| Bitirilen sortie | Sortie puanı | Birikimli puan | Yeni unlock eventi |
|---|---:|---:|---:|
| 1 | 370 | 370 | 0 |
| 2 | 370 | 740 | 0 |
| 3 | 370 | 1110 | 1 |

Bu tekrar testleri hızlandırılmış fizik fixture'larıdır: uçak trigger/üs konumuna
test için yerleştirildi. Fixture süresi (yaklaşık 2 s) rota süresi değildir ve
dengeleme için kullanılmadı. Yukarıdaki 195.219 s ölçümü ayrı tam fizik uçuşundan gelir.

Yeni sortie görev puanını sıfırlar; kariyer PlayerPrefs'te kalır. Başarısız sortie
yalnız önceden kazanılan fotoğraf puanını cüzdana ekler; iniş/hasarsız bonusu yoktur.
Bu nedenle 1110 puan yaklaşık üç kusursuz sortie eder, her oyuncu için zorunlu
olarak tam üç sortie anlamına gelmez. Test sonunda eski PlayerPrefs geri yüklendi.

## Oyuncu gözlemi — iki cümle, doldurulmadı

BEKLEMEDE: Kontrol rahatlığı ve iniş zorluğuna ilişkin birinci oyuncu cümlesi gerçek manuel Play testinden sonra yazılacaktır.
BEKLEMEDE: Süre baskısı ve Hurricane eşiğine ilişkin ikinci oyuncu cümlesi gerçek manuel Play testinden sonra yazılacaktır.

Subjektif gözlem veya insan oyuncu ölçümü uydurulmadı.
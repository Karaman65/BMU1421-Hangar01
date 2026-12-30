# Etik Sınır Denetimi · sürüm 1.0.0 · 7 Aralık 2026

Üç kural (GDD §9.3, §17):
1. Oyunda insan görünmez.
2. Gerçek bir devletin bayrağı, arması ya da siyasi sembolü yoktur.
3. Sivil hedef yoktur.

**Sonuç: GEÇTİ.** Taramada 26 eşleşme çıktı; hepsi elle incelendi ve hiçbiri ihlal değil. Görsellerin içi de gözle kontrol edildi.

## 1 · Otomatik tarama

Araç: **Hangar 01 → Yayin → Etik Sinir Denetimi** (`Assets/Yayin/Editor/YayinEtikDenetim.cs`).

Ne tarandı:
- derlemeye giren 8 sahne (kapak ve 7 bölüm);
- projedeki 25 prefab, toplam 3722 nesne.

Her nesnede şunlara bakıldı:
- adı, mesh'i, malzemesi, dokusu, sprite'ı ve ekrandaki yazısı;
- insansı (humanoid) iskelet taşıyıp taşımadığı.

Aranan kelimeler ve tam liste: `Kanit/etik_denetim_tarama.txt`.

| Kural | Eşleşme | İnceleme |
|---|---|---|
| İnsan figürü | 21 | Bölüm 3–7'de deniz fenerinin tepesi (`Fener/Head`) ve ışıldak başlıkları (`Isildak_n/SearchlightHead`): "head" kelimesi insan başı değil, fener ve ışıldak başlığı. Kapakta KONTROLLER panelinin başlığı "PİLOT EL KİTABI": bir figür değil, yazı. **İnsansı iskelet: 0.** |
| Bayrak, arma, sembol | 5 | Bölüm 3–7'de gece gökyüzü (`StarSky`): yıldızlar, sembol değil. |
| Sivil hedef | 0 | — |

## 2 · Gözle kontrol

Bir isim taraması bir resmin içinde ne olduğunu göremez. Bu yüzden şunlara tek tek bakıldı:
- dışarıdan gelen 10 kokpit görseli (`Generated/Rota4/Experience/SourceArt`): kokpit çerçevesi, göstergeler, gaz kolu, pusula, hedef işaretleri, düğmeler, puan kâğıdı, kıyı arka planı;
- derlenmiş oyunda her bölümün ekran görüntüsü.

- Görsellerde insan, arma ya da ulusal sembol yok.
- **Kıyı arka planı** (Bölüm 1 brifingi): havaalanında kırmızı-beyaz bantlı, uca doğru incelen bir **rüzgâr tulumu** var. Havaalanlarında rüzgâr yönünü gösteren bir işarettir, bayrak değildir. Görsel küçük (380×213) olduğu için uzaktan bayrağa benzeyebilir. Lisansı da bilinmediğinden ilk değiştirilecek görsel budur.
- Uçaklarda (Hurricane esinli model, düşman uçakları) ulusal arma ya da rozet yok. Dost ve düşman işaretleri kurgusal: bakır üçgen ve gri altıgen.
- Gemilerde ve tanklarda insan figürü yok; rampadan yalnız araç iner.

## 3 · Kurala gömülü kararlar

- Vurulan her şey araç ve malzemedir: tren, tank, uçaksavar, uçak, çıkarma gemisi.
- Dünya kurgudur (Kurşun Dağları, Kartal Geçidi, Kartal Koyu); gerçek bir ülke, cephe ya da savaş adı geçmez.
- Sayılar denge değeridir, tarihsel veri değildir.
- Bölüm 7'nin olay kaydı oyuncuya sorulduktan sonra başlar. Ad, e-posta ya da cihaz adı yazılmaz; her uçuş rastgele bir oturum koduyla kaydedilir.

## Sürüm notundaki karar

> Oyunda insan göstermiyoruz, vurulan her şey araç ve malzemedir: oyun savaşın lojistiğini anlatır ve kimsenin acısını oyun malzemesi yapmak istemiyoruz.

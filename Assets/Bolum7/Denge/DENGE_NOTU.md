# Denge Notu · Bölüm 7 (Kartal Koyu)

Bu not iki bölümden oluşuyor:

1. **Ölçülenler:** otomatik testte gerçekten ölçülen sayılar (performans, havuz).
2. **Oyun testinden sonra doldurulacaklar:** itibar eşiği ve avcı saldırganlığı kararları. Bu kararlar gerçek oyuncu verisi ister. Sayılar 3 kişilik oyun testinden ve Kara Kutu Raporu'ndan gelecek; boş alanlar bu yüzden bilerek boş bırakıldı.

Denge değerleri koddan ayrı, tek bir dosyada duruyor: `Assets/Bolum7/Denge/Denge.asset`. Inspector'da değiştirilip kaydedilir; sahneyi yeniden kurmak bu dosyadaki değerleri ezmez.

---

## 1 · Ölçülenler

### En kalabalık anın profili

Ölçülen an: koyda 4 gemi, karada 4 tank, 2 avcı. Oyuncu 6 saniye boyunca gerçek atış hızıyla (saniyede 16 mermi) sürekli ateş ediyor. 1477 kare ölçüldü.

| Ölçüm | Değer | Bütçe |
|---|---|---|
| Kare süresi, ortalama | 3,98 ms | 16,6 ms (60 kare/sn) |
| Kare süresi, %95'lik | 4,86 ms | 16,6 ms → **altında** |
| En kötü tek kare | 105,69 ms | Tek seferlik sıçrama (profil kaydı başlarken); %95'lik değeri etkilemiyor |
| En pahalı iş | Betikler (Update), kare başına 0,48 ms | |
| Sonrakiler | LateUpdate 0,13 ms · fizik 0,03 ms · FixedUpdate 0,02 ms · parçacıklar 0,02 ms · çöp toplama 0,01 ms | |
| Bellek ayırma (GC) | Kare başına yaklaşık 156 KB | Aşağıdaki "İzlenecek" maddesine bakın |

**Profil dosyası:** Otomatik test, en kalabalık anın profilini `profil_kartal_koyu.raw` dosyasına kaydediyor. Unity'de **Window → Analysis → Profiler → Load** ile açılır. Dosya yaklaşık 110 MB olduğu için projeye konmadı. Editörde **Hangar 01 → Bolum7 → Otomatik Play Kontrolu** her çalıştığında proje klasöründeki `Bolum7Checks/` altına yeniden yazılıyor. Ölçümün metin özeti, o anın ekran görüntüsü ve örnek bir kara kutu kaydı `Olcumler/` klasöründe duruyor.

**Ölçüm koşulu:** Otomatik test, Unity Editor batch modu, öğrencinin bilgisayarı. Batch modda ekrana çizim ölçülmüyor; çizim çağrısı bu yüzden 0 görünüyor. Çizim maliyeti için oyunu Editor'de Play ile açın, **F3**'e basın ya da Profiler'ı açıp en kalabalık anda bir kayıt alın.

### Nesne havuzu

Bölüm 7'de oyuncu mermileri, düşman mermileri ve patlamalar bir havuzdan alınıyor; her atışta yeni nesne yaratılmıyor. En kalabalık anda ölçülenler:

| Nesne | Önceden hazır | Kullanım | Yeni yaratılan |
|---|---|---|---|
| Oyuncu mermisi | 48 | 96 atış | **0** |
| Düşman mermisi | 48 | 26 atış | **0** |
| Patlama | 8 | 1 | **0** |

Bir mermi 2 saniye yaşıyor ve oyuncu saniyede 16 mermi atıyor. Aynı anda en çok yaklaşık 32 oyuncu mermisi havada olduğu için 48 yeterli. Atış hızı artırılırsa havuz kendiliğinden büyür; oyun bozulmaz.

### İzlenecek

- **Bellek ayırma (kare başına yaklaşık 156 KB):** Kare bütçesini aşmıyor; çöp toplama kare başına 0,01 ms. Bunun büyük kısmı büyük olasılıkla her kare yeniden yazılan HUD metinlerinden geliyor; bu tahmin henüz doğrulanmadı. Profiler'daki **GC Alloc** sütunu kaynağı gösterir. Daha yavaş bir bilgisayarda takılma görülürse ilk bakılacak yer burası.

---

## 2 · Oyun testinden sonra doldurulacaklar

**Veri nereden alınır:**
- Oyun içinde **Esc → KARA KUTU** (harita, ısı haritası, sayılar), ya da
- Editörde **Hangar 01 → Bolum7 → Kara Kutu Raporu** (`KaraKutuRaporu.md`, `IsiHaritasi.png`, `VurulmaNoktalari.png`),
- `OyunTesti/GozlemFormu_P01..P03.md` (gözlem notları).

**Test bilgileri:**

| | |
|---|---|
| Test tarihi | 31 Aralık 2026 |
| Oyuncu sayısı | 3 (P-01 Bölüm 4, P-02 Bölüm 5, P-03 Bölüm 3) |
| Toplam oturum (Kara Kutu Raporu) | Yok: üçü de Bölüm 7 dışında oynadı, kara kutu kaydı oluşmadı |
| Bitirme oranı | |
| Kazanma oranı | 3 oyuncudan 2’si kazandı |
| Zorluk (1–5) | 3 · 3 · 5 |

### 2.1 · Kartal Nişanı itibar eşiği (madde 6)

İtibar hesabı: `durdurulan gemi × 25 + düşürülen avcı × 15 − karaya çıkan tank × 10 + zafer 100`.

| | |
|---|---|
| Eski değer | `nisanEsigi = 600` |
| Veri: itibar (ortalama · medyan · en düşük · en yüksek) | |
| Veri: kaç oyuncu eşiğe ulaştı? | |
| Gözlem formlarından ilgili not | |
| **Yeni değer** | |
| Neden | (örnek: "Medyan itibar X; eşik bunun Y katı olunca oyuncuların yaklaşık yarısı nişana ulaşıyor") |

### 2.2 · Avcı saldırganlığı (madde 7)

| Ayar | Eski değer | Yeni değer |
|---|---|---|
| `avciAtisAraligi` (iki atış arası, sn) | 0,3 | 0,3 → 0,45 → **1,0** |
| `avciSacilma` (derece) | 1,4 | 1,4 → 1,8 → **4** |
| `avciHasar` | 2 | 2 → **1** |
| `ayniAndaAvci` | 2 | 2 (değişmedi) |
| `toplamAvci` | 4 | 4 (değişmedi) |
| `avciGorusAcisi` (derece) | 50 | 50 (değişmedi) |

| | |
|---|---|
| Veri: oturum başına vurulma | 9,0 (1 uçuşta 9 vurulma) |
| Veri: avcıdan gelen vurulma oranı | %100 (9 vurulmanın 9'u) |
| Veri: ısı haritasında vurulmaların yoğunlaştığı yer | Kartal Koyu'nun orta hattı, kıyıya yakın taraf; geçitte %0 |
| Gözlem formlarından ilgili not | |
| Neden | Avcılar oyuncuyu çok çabuk vuruyordu. İkinci değişikliğin nedeni: 0,45'le kendi uçuşlarımda avcılar hâlâ çok çabuk vuruyordu. |

Veri satırları **1 uçuşa** dayanıyor: sürüm 1.0.0, eski avcı değerleri, `oturum_da653f.csv`. Kaynak: `Once/KaraKutuRaporu.md`, `Once/IsiHaritasi.png`. Tek uçuş olduğu için sayılar yalnız o uçuşu anlatır.

### 2.3 · Değişiklikten sonra doğrulama

Değişiklikten sonra aynı ölçümleri yeniden alın (en az bir oturum) ve buraya yazın:

| | Önce | Sonra |
|---|---|---|
| Oturum başına vurulma | 9,0 | |
| İtibar medyanı | 150 | |
| Eşiğe ulaşan oyuncu | | |

"Önce" sütunu aynı rapordan, **1 uçuştan** geliyor. Rapor oyuncuları ayırmadığı için "Eşiğe ulaşan oyuncu" boş bırakıldı.

"Sonra" sütununa yalnız ikinci avcı değişikliğinden (ateş aralığı 1,0 sn, saçılma 4°, hasar 1; 31 Aralık 2026) sonraki uçuşlar girer. Bu değişiklikten önceki uçuşlar, 0,45 sn ile uçulanlar da dahil, "Sonra" verisi sayılmaz.

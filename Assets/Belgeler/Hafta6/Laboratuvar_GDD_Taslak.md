# Hangar01 laboratuvar GDD taslağı0.1

Hangar 01 Laboratuvar GDD

Hafta6 - Kâğıttan Ekrana | Taslak0.1 | 03.11.2026

Öğrenci | Ahmet Karaman - 23080410029
Durum | Uygulama taslağı hazır; eşli kâğıt testleri ve fotoğraflar bekleniyor.
Kaynak | Paylaşılan Hafta6 ders metni + mevcut Unity sahneleri/kodu + H6 otomatik uçuş kaydı.
1. Künye ve tek cümle

Windows için Unity6000.3.22f1 / URP17.3.0 / Input System1.20.0 ile geliştirilmiş tek oyunculu uçuş-aksiyon: kurgusal bir kıyı cephesinde keşif ve malzeme hedeflerini tamamla; Bölüm3 taslağında üç bulut karesini yüksek irtifada kullanarak ışıldaktan saklan.

2. Çekirdek döngü

Kısa döngü: gaz ver, yönel, tehdidi gözle, yaklaş ve geri bildirim al. Bölüm1:3 keşif sütunundan geç, üsse dön ve güvenli in. Bölüm2:4 depoyu bomba veya güncel isteğe bağlı mermi hasarıyla imha et; bomba bitince piste dönüp ikmal et.

3. Deneyim hedefi

Oyuncu tehdidi okuyarak rota seçsin; belirsiz ceza yerine riskini anlasın. Kâğıt test sorusu: “Oyuncu ışıkta kaldığını fark edince kendi kararıyla rotasını değiştiriyor mu?” Henüz insan test sonucu yok.

Mekanikler ve kaynaklar

4. Mevcut Bölüm1-2 kuralları

Öğe | Gerçek proje değeri / niteliği
Kontroller | W/S gaz; Yukarı burun aşağı; Aşağı burun yukarı; A/D koordineli dönüş; Q/E roll; Space fren; Shift hızlı gaz. Rota5:F ateş, B bomba, V PiP.
Bölüm1 süresi / puan | Kaydedilmiş SortieMission:240 s;3x100 keşif +30 iniş +40 hasarsız = en çok370. Bu, eski150 s başlangıç isteğinin güncel sahne karşılığıdır.
Bölüm2 | 180 s;2 bomba;4 depo; depo başına100 puan. İkmal +90 s, en çok2 kez; boş yük, piste dönüş, <=3 m/s,3 s bekleme.
Can / mermi | Oyuncu100 can. AA260 m/s,25 hasar. Oyuncu780 m/s + taşıyıcı hız;12 hasar;16 mermi/sn; yakınsama200 m.
Hedef dayanımı | AA120 can:10 isabet. Depo100 can, mermi çarpanı2/3:13 isabet; sadeceBomba ile kapatılabilir. Bomba anında imha eder.
Algı ve bırakma | AA konisi yarım35 derece; sahnede120/180 m menzil değerleri. Ses1500 m,343 m/s gecikme. Dalış önerisi45-70 derece,120-260 m AGL.
Sayılar sahne/kod incelemesidir; insan oyuncunun ölçümü değildir. Lift/itiş eski sahne değerleri Awake geçişiyle güncellenebildiğinden yalnız dosyadaki sayıyı canlı değer diye sunmuyoruz.

6. İlerleme ve ekonomi

MainMenu’de iki bölüm serbesttir. Kariyer puanı kaydı korunur;1110 puan artık erişim kilidi değildir. Bomba-only mod öğretmen deneyi için açıktır; güncel varsayılan mermiyle depo imhasına izin verir.

Bölüm3: bulut koridoru

5. Dünya ve bölüm akışı

Taslak0.1 haritası12x9 kare,2400x1800 m. Pist B2-D2; nehir F-H sütunları; köprü F6-H6. Işıldaklar E5 (45 derece), I6 (270), G8 (180); uçaksavarlar D7/J5; ses dinleyici I3; tepeler D4/E6/I8.

Mavi örtülü rota: C2-C5-E7-G6-C2. Açık rota: C2-E3-G6-C2. Bunlar tasarım güzergâhlarıdır; kâğıtta kazanılabilir oldukları henüz insanla doğrulanmadı.

Tek kural

“Üç bulut karesinde Yüksek irtifadaki uçak ışıldak tarafından görülemez.” Bulut kareleri E7, F7, G7. Bu, Bölüm3 kâğıt tasarım kuralıdır; H6 gri kutusunda çalışan gizlenme mekaniği değildir.

Gece görevi - planlanan kurallar

3 can,2 bomba; köprü2 isabetle çöker. Gece uçaksavar yalnız ışıkta görür. Öncü işaret aynı hamleyi ileri taşır; bilgi yoksa45 derece tarama.12. turdan sonra şafak;18. tur sonuna dek köprü çöküp üsse Alçak dönülmeli. Gece ikmali süre eklemez.

H6 kapsamı

GriKutu kökü(3000,0,0). Köprü parçaları200x20x60 m, merkezY25 m. Tepeler200x120x200 m; hüzmeler8x8x1200 m. Gri zemin/tepe, sarı köprü, kırmızı tehdit, mavi pist/rota, yeşil ikmal. Gece ve ışıldak AI’si H7’ye kalır.

Arayüz, teknik ve kaynak

7. Arayüz ve ses

Bölüm1-2 mevcut vintage kokpit: pusula, hız/irtifa, gaz, görev sayacı ve tehdit uyarısı. Rota5 PiP bomba/patlamayı gösterir. Silah nişangâhı200 m’ye göre izdüşürülür; daha yakında iki kanat izi ayrıdır. H6 yalnız süre/yol/hız ve ölçüm sıfırlama paneli kullanır.

8. Teknik ve lisans kaydı

Bileşen | Gerçek kaynak / durum
Uçuş ve görev | Mevcut Rigidbody kontrolcü; ayrı Rota6 ölçüm bileşeni. Rota5 kopyası; eski görev/kamera dışı sistemler yalnız yeni sahnede pasif.
Hurricane görseli | Projede bpy ile bağımsız üretilmiş Hurricane-esinli model. Öğretmenin özgün varlığı değildir. Kaynaklar Assets/Belgeler/HurricaneKaynak.
Kokpit görselleri | Week04References kaynaklarından önceki haftalarda alınmış. Tam lisans/generatör geçmişi bilinmeyen kayıtlar ASSET-LISANS.md içinde işaretli; burada lisans onayı uydurulmaz.
H6 varlıkları | Unity primitive ve düz URP materyalleri; bu çalışma için özgün yerleşim. Kâğıt kitinin ve şablonun resmi dosya olduğu iddia edilmez.
Ölçü / kod ayrımı

Sahne YAML’ı elle düzenlenmedi; Editor aracı CopyAsset ve sahne API’lerini kullanır. Ölçü1 birim=1 m; Grid Snap50 m. Arazi katmanı yalnız yeni sahnede kullanılır; eski sahneler korunur.

Kapsam, ölçüm ve Ek A

9. Kapsam ve takvim

03.11:H6 taslak harita/gri kutu/şablon.08.11 23:59’dan önce: gerçek eşli0.1 oturumu, tek değişiklik,0.2 oturumu; fotoğraflar ve GDD’yi tamamlama. H7 kapsamı:gece, ışıldak, köprü çökmesi, şafak/kazanma-kaybetme. İki hafta tek teslimdir; bugünkü paket final H6-7 değildir.

10. Riskler, sınırlar ve günlük

03.11 /0.1:metindeki ölçülerden özgün yerleşim kuruldu. Kâğıttan Unity’ye sapma: detaylı Hurricane uçak görseli korunurken çevre primitive; renkler/ölçüler eşlenir. Gerçek kâğıt gözlemine dayanan değişiklik henüz yapılmadı. Risk:kağıttaki45 derecelik hamle ile sürekli dönüş aynı süreyi vermez; iki yolu eşine oynatmadan denge iddiasında bulunulamaz.

Çalıştırılan test / eksik karşılaştırma

Otomatik Play pilotu:köprü ziyareti ve üs üzerinden dönüş 87.12 s; yol 2392.59 m; testte en yüksek hız 31.43 m/s. Kalkış ölçütü (yerden ayrılmış veY>6 m) 5.12 s.4x zaman ölçeği; kuvvet/girdiyle uçuldu, teleport yok. İniş yapılmadı; bu insan testi değildir.

Kâğıt tur sayısı: BEKLİYOR. Kâğıt süresi=tur x15 s. Ekran-kâğıt farkı: BEKLİYOR.87.12/15 hesabı, gerçek kâğıt oyunu sonucu sayılmaz.

Ek A - gerçek kanıtlar

Harita ve görev sayfası: Kâğıt Kiti sayfa1-2. Gerçek fotoğraf0.1: BEKLİYOR.Gözlem0.1/en az6 satır: BEKLİYOR. Tek değişiklik/gerekçe: BEKLİYOR.Harita0.2 + ikinci gözlem/fotoğraf: BEKLİYOR. İki oyuncunun gerçek sözleri yazılmadı.

Kişisel gözlemler tamamlanmadan bu taslak nihai laboratuvar GDD’si diye teslim edilmemelidir.


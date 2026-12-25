# Stayora

**Milano için yapay zekâ destekli konaklama ve rezervasyon platformu.** Ziyaretçiler semt semt ev arar, müsaitliğe göre fiyat hesaplar ve üye olmadan rezervasyon talebi gönderir. Yönetici; konaklamaları, rezervasyonları, müşterileri ve yorumları tek bir panelden yönetir.

M&Y Akademi 12. Dönem Bootcamp 3. proje case çalışmasıdır. Gerçek konaklama sunulmaz.

![Ana sayfa](docs/screenshots/01-home.png)

## İçindekiler

- [Öne çıkanlar](#öne-çıkanlar)
- [Teknolojiler](#teknolojiler)
- [Kurulum](#kurulum)
- [Yapılandırma](#yapılandırma)
- [Veri modeli ve ilişkiler](#veri-modeli-ve-ilişkiler)
- [İlişkili sorgular ve indeksler](#ilişkili-sorgular-ve-indeksler)
- [Rezervasyon iş kuralları](#rezervasyon-iş-kuralları)
- [Yönetim paneli ve istatistikler](#yönetim-paneli-ve-istatistikler)
- [Çoklu dil desteği](#çoklu-dil-desteği)
- [Yapay zekâ entegrasyonu](#yapay-zekâ-entegrasyonu)
- [Bonus özellikler](#bonus-özellikler)
- [Güvenlik](#güvenlik)
- [Testler](#testler)
- [Bilinen sınırlamalar](#bilinen-sınırlamalar)
- [Ekran görüntüleri](#ekran-görüntüleri)
- [Lisanslar ve kaynaklar](#lisanslar-ve-kaynaklar)

## Öne çıkanlar

- **Ziyaretçi arayüzü:** Responsive ana sayfa, semt/kategori/fiyat/kapasite/tarih/puan/olanak filtreleri, fiyat-puan-tarih sıralaması, harita görünümü, müsaitlik takvimi, tarih bazlı ücret hesabı, benzer konaklamalar, tarayıcıda saklanan favoriler ve üyeliksiz rezervasyon talebi.
- **Yönetim paneli:** 10 dinamik istatistik kartı ve 2 grafik içeren dashboard; kategori, bölge, olanak, konaklama, müşteri, rezervasyon ve yorum yönetimi; rezervasyon takvimi.
- **Üç dil:** Türkçe, İngilizce ve İtalyanca. Arayüz, panel, doğrulama mesajları, bildirimler, veritabanındaki içerikler, e-postalar ve PDF belgesi dahil.
- **Yapay zekâ (Google Gemini):** Doğal dilde konaklama asistanı, yorum analizi, yönetim formlarında içerik çevirisi ve misafir yorumlarının çevirisi.
- **Bonuslar:** Harita, Excel ve PDF raporları, e-posta bildirimleri, yapay zekâ ile içerik çevirisi, MongoDB indeksleri ve aggregation sorguları.

## Teknolojiler

| Alan | Kullanılan |
|---|---|
| Uygulama | ASP.NET Core MVC (.NET 10) |
| Veritabanı | MongoDB, MongoDB.Driver 3.14.1 |
| Eşleme | AutoMapper 17.0.0 |
| Yapay zekâ | Google Gemini API, Google.GenAI 2.7.0 (varsayılan model `gemini-3.5-flash-lite`) |
| Excel | ClosedXML 0.105.1 |
| PDF | QuestPDF 2026.9.2 (Community lisansı) |
| E-posta | MailKit 5.2.0 |
| Harita | Leaflet 1.9.4, OpenStreetMap karoları |
| Grafikler | Chart.js |
| Arayüz | Bootstrap (yönetim paneli), kendi CSS tasarım sistemi (ziyaretçi arayüzü), Bodoni Moda ve Titillium Web yazı tipleri |
| Test | xUnit v3 |

Mimari katmanlar: `Entities` (MongoDB belgeleri), `Dtos`, `Services/Abstract` (arayüzler), `Services/Concrete` (iş kuralları ve sorgular), `Controllers`, `Views`. Bağımlılıklar `Program.cs` içinde DI ile kaydedilir. Kural sınıfları (`ReservationRules`, `StayDateRules`, `ReviewRules` vb.) saf C# olduğu için birim testleriyle doğrulanır.

## Kurulum

### Gereksinimler

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- MongoDB 4.4 veya üstü (geliştirme yerel MongoDB Community Server ile yapıldı; sorgularda `$first` dizi operatörü kullanılıyor)
- İsteğe bağlı: Visual Studio 2026, MongoDB Compass
- İsteğe bağlı: Google AI Studio'dan alınmış bir Gemini API anahtarı (yapay zekâ özellikleri için)
- İsteğe bağlı: [smtp4dev](https://github.com/rnwood/smtp4dev) (e-postaları yerelde görmek için)

### 1. Repoyu klonlayın

```bash
git clone https://github.com/oguzhazneci/Stayora.git
cd Stayora
```

### 2. Sırları User Secrets'a girin

Sırlar (yönetici şifresi, API anahtarları, gerçek e-posta adresleri) koda ya da repoya girmez. Geliştirmede User Secrets, yayında ortam değişkenleri kullanılır.

Visual Studio'da projeye sağ tıklayıp **Manage User Secrets** seçin ya da komut satırında:

```bash
cd Stayora
dotnet user-secrets set "Seed:AdminUserName" "<kullanıcı adı>"
dotnet user-secrets set "Seed:AdminPassword" "<güçlü bir şifre>"
dotnet user-secrets set "Seed:AdminFullName" "<panelde görünecek ad>"
dotnet user-secrets set "Gemini:ApiKey" "<Gemini API anahtarı>"
dotnet user-secrets set "Email:AdminAddress" "admin@example.com"
dotnet user-secrets set "AutoMapper:LicenseKey" "<AutoMapper lisans anahtarı>"
```

| Anahtar | Gerekli mi | Açıklama |
|---|---|---|
| `Seed:AdminUserName`, `Seed:AdminPassword` | Evet | İlk çalıştırmada yönetici hesabı bu bilgilerle oluşturulur. Şifre veritabanında hash'lenmiş olarak saklanır. |
| `Seed:AdminFullName` | Hayır | Panelin sağ üstünde görünen ad. Verilmezse kullanıcı adı kullanılır. |
| `Gemini:ApiKey` | Hayır | Verilmezse yapay zekâ özellikleri "yapılandırılmamış" olarak görünür, diğer bütün modüller çalışır. |
| `Email:AdminAddress` | Hayır | Yeni rezervasyon talebi bildirimlerinin gideceği adres. Misafir e-postalarında yanıt adresi olarak da kullanılır. |
| `AutoMapper:LicenseKey` | Hayır | AutoMapper 15 ve üstü lisans anahtarı ister. Anahtar verilmezse uygulama çalışır, logda uyarı görünür. |

### 3. E-postaları yerelde görmek için smtp4dev (isteğe bağlı)

```powershell
winget install Rnwood.Smtp4dev
smtp4dev --smtpport=2525
```

Web arayüzü varsayılan olarak `http://localhost:5000` adresinde açılır. `appsettings.Development.json` dosyası e-postaları `127.0.0.1:2525` adresine gönderecek şekilde ayarlıdır. smtp4dev çalışmıyorsa uygulama etkilenmez; e-postalar iki yeniden denemeden sonra loga hata yazılarak bırakılır.

### 4. Çalıştırın

```bash
dotnet run --project Stayora --launch-profile https
```

Site `https://localhost:7222` adresinde, yönetim paneli `https://localhost:7222/Account/Login` adresinde açılır.

**Örnek veri:** Development ortamında, veritabanında kategori yoksa uygulama açılışta `Stayora/SeedData` klasöründeki JSON dosyalarından örnek verileri yükler. Verileri sıfırlayıp yeniden yüklemek için `appsettings.Development.json` içinde `Seed:Reset` değerini bir kez `true` yapıp çalıştırın, sonra yeniden `false` yapın. Seed doğrulaması, kuralları çiğneyen bir kayıt görürse (çakışan tarihler, kapasiteyi aşan misafir, duruma uymayan tarih vb.) yüklemeyi durdurur.

**Yorum çevirileri:** Misafir yorumları yazıldıkları dilde saklanır. Development ortamında, Gemini anahtarı tanımlıysa, seed sonrasında çevrilmemiş yorumlar uygulama açılırken arka planda kendiliğinden çevrilir; bu yaklaşık bir dakika sürer. Sonradan onaylanan yorumlar ya da yarıda kalan çeviriler için yönetim panelinde **Yorumlar → "Yorumları çevir"** düğmesini kullanın. Çevrilmemiş bir yorum orijinal dilinde görünür, çevrilmiş yorumların altında "Yapay zekâ ile çevrildi" notu yer alır. Gemini anahtarı yoksa yorumlar orijinal dillerinde kalır.

### 5. Testleri çalıştırın

```bash
dotnet test
```

## Yapılandırma

Sır içermeyen ayarlar `Stayora/appsettings.json` dosyasındadır:

| Bölüm | İçerik |
|---|---|
| `MongoDbSettings` | Bağlantı adresi, veritabanı adı ve koleksiyon adları |
| `CustomerSegments` | VIP için en az harcama (€3.000) ve son konaklama süresi (365 gün), "Uzaklaşan" eşiği (180 gün) |
| `Gemini` | Açık/kapalı, model, zaman aşımları (asistan 10 sn, analiz 45 sn), hatadan sonra duraklama (30 sn) |
| `Email` | SMTP sunucusu, port, güvenlik (`None`, `StartTls`, `SslOnConnect`, `Auto`), gönderen adresi, yönetici dili. Varsayılan olarak kapalıdır. |
| `AllowedHosts` | Kabul edilen `Host` başlıkları. Varsayılan `localhost`. |

**Yayın ortamı için** ayarlar ortam değişkenleriyle verilir (bölüm ayırıcı olarak çift alt çizgi):

```text
ASPNETCORE_ENVIRONMENT=Production
AllowedHosts=stayora.ornek.com
MongoDbSettings__ConnectionString=mongodb://...
Gemini__ApiKey=...
Email__Enabled=true
Email__Host=smtp.ornek.com
Email__Port=587
Email__UserName=...
Email__Password=...
Email__FromAddress=no-reply@ornek.com
Email__AdminAddress=...
```

## Veri modeli ve ilişkiler

| Koleksiyon | Örnek kayıt | İçerik |
|---|---|---|
| `Categories` | 6 | Konaklama türleri (çok dilli ad, ikon, vitrin, sıra, aktif/pasif) |
| `Districts` | 8 | Milano semtleri (çok dilli ad ve açıklama, görsel, vitrin, sıra) |
| `Amenities` | 12 | Olanaklar (çok dilli ad, ikon) |
| `Houses` | 25 | Konaklamalar: çok dilli başlık ve açıklama, kategori, semt, olanaklar, fiyat, kapasite, oda/yatak/banyo, alan, adres ve koordinat, çoklu görsel, yayın ve öne çıkarma |
| `AppUsers` | 30 | Müşteriler: ad, iletişim, ülke, kayıt tarihi, durum |
| `Reservations` | 257 | Konaklama, müşteri, giriş/çıkış, kişi, gecelik fiyat, toplam, durum, ödeme, not, talep dili |
| `Reviews` | 110 | Rezervasyon, konaklama, müşteri, 1–5 puan, yorum, durum, görünürlük, yapay zekâ çevirisi |
| `Admins` | 1 | Yönetici hesabı (User Secrets'tan oluşturulur, şifre hash'li) |
| `ReviewInsights` | — | Konaklama başına yapay zekâ yorum analizi (özet, konular, analiz edilen yorumların parmak izi) |

Örnek veride rezervasyonların 183'ü tamamlanmış, 39'u onaylı, 17'si beklemede, 18'i iptal; yorumların 96'sı yayında, 7'si onay bekliyor, 7'si reddedilmiş.

```mermaid
erDiagram
    Categories ||--o{ Houses : "CategoryId"
    Districts ||--o{ Houses : "DistrictId"
    Amenities }o--o{ Houses : "AmenityIds"
    Houses ||--o{ Reservations : "HouseId"
    AppUsers ||--o{ Reservations : "AppUserId"
    Reservations ||--o| Reviews : "ReservationId"
    Houses ||--o{ Reviews : "HouseId"
    AppUsers ||--o{ Reviews : "AppUserId"
    Houses ||--o| ReviewInsights : "HouseId"
```

- Referanslar ObjectId olarak saklanır, ilişkili adlar sorgu anında `$lookup` ile getirilir. Listelerde hiçbir yerde ID gösterilmez.
- **Eksik ya da geçersiz referanslar hata oluşturmaz:** `$lookup` sonucu boş geldiğinde `$first` boş değer döner, arayüz "Bilinmeyen konaklama" / "Bilinmeyen müşteri" gibi yerelleştirilmiş bir metin gösterir. Geçersiz bir ID ile gelen istekler `ObjectId.TryParse` ile 404'e çevrilir.
- Çevrilebilir içerikler (başlık, açıklama, ad) `LocalizedText` tipinde `Tr`, `En`, `It` alanlarıyla saklanır. Türkçe zorunludur; diğer diller boşsa Türkçe metin gösterilir.

## İlişkili sorgular ve indeksler

### İlişkili sorgular

| Nerede | Sorgu |
|---|---|
| Konaklama listesi (yönetim) | `Houses` → `Categories`, `Districts`; rezervasyon ve yorum özetleri |
| Rezervasyon listesi ve takvim | `Reservations` → `Houses`, `AppUsers` |
| Rezervasyon belgesi (PDF ve e-posta) | `Reservations` → `Houses` → `Districts`, `AppUsers` |
| Müşteri listesi | `AppUsers` → `Reservations` (rezervasyon sayısı, toplam harcama, son konaklama, segment) |
| Müşteri detayı | `AppUsers` → `Reservations` → `Houses` |
| Bölge istatistikleri | `Districts` → `Houses` → `Reservations` (konaklama sayısı, ortalama fiyat, gelir) |
| Yorum listesi | `Reviews` → `Houses`, `AppUsers` |
| Ziyaretçi konaklama kartları | `Houses` → `Districts`, `Categories`, `Reviews` (ortalama puan, yorum sayısı) |
| Konaklama detayındaki yorumlar | `Reviews` → `AppUsers`, puan dağılımı için `$group` |
| Ana sayfa misafir yorumları | `Reviews` → `Houses`, `AppUsers` |

Sorguların tamamı asenkrondur. Birbirinden bağımsız sorgular `Task.WhenAll` ile paralel çalıştırılır.

### İndeksler

İndeksler uygulama açılışında, seed işleminden sonra oluşturulur (`Infrastructure/MongoIndexes.cs`). Bir indeks oluşturulamazsa (örneğin mevcut veride yinelenen e-posta varsa) hata loglanır, site çalışmaya devam eder.

| Koleksiyon | İndeks | Neden |
|---|---|---|
| `Reservations` | `{ HouseId, CheckInDate }` | Çakışma kontrolü, müsaitlik takvimi, konaklama bazlı `$lookup` |
| `Reservations` | `{ AppUserId, CheckInDate: -1 }` | Müşteri detayı ve müşteri istatistikleri |
| `Reservations` | `{ Status, CheckInDate: -1 }` | Durum sekmeleri ve dashboard |
| `AppUsers` | `{ Email }` benzersiz | Aynı e-postayla iki müşteri oluşmasını veritabanı düzeyinde engeller |
| `Reviews` | `{ ReservationId }` benzersiz, partial | Rezervasyon başına tek yorum. Partial filtre sadece `ReservationId` alanı ObjectId olan belgeleri kapsar; alanı `null` olan belgeler indekse girmez. |
| `Reviews` | `{ HouseId, Status, IsActive }` | Konaklama sayfasındaki yayındaki yorumlar |
| `Reviews` | `{ AppUserId }` | Müşteri bazlı `$lookup` |

Benzersiz indeksler "önce ara, sonra ekle" arasındaki yarış durumunu kapatır. Aynı e-postayla aynı anda iki talep gelirse ikinci ekleme `DuplicateKey` hatasıyla reddedilir ve uygulama ilk talebin oluşturduğu müşteriyi kullanır.

## Rezervasyon iş kuralları

- **Durumlar:** Beklemede → Onaylandı → Tamamlandı; Beklemede ve Onaylandı durumlarından İptal. İzin verilmeyen geçişler reddedilir (`ReservationRules`).
- **Durum değişikliği yarışa karşı korumalı:** Güncelleme, rezervasyonun okunduğu andaki durumu da filtreye ekler (compare-and-set). Başka biri arada durumu değiştirdiyse işlem "çakışma" olarak bildirilir.
- **Tarih doğrulaması:** Giriş bugünden önce olamaz, çıkış girişten sonra olmalı, en fazla 30 gece, en fazla 365 gün ileri (`StayDateRules`). Tarihler Milano saatine göre değerlendirilir.
- **Çakışma kontrolü:** Konaklamalar yarı açık aralık olarak ele alınır. Bir misafirin çıkış günü, başka bir misafirin giriş günü olabilir. İptal edilenler hariç, bekleyen talepler dahil bütün rezervasyonlar tarihi bloklar.
- **Kapasite:** Misafir sayısı konaklamanın kapasitesini aşamaz.
- **Ücret:** Toplam = gecelik fiyat × gece sayısı. Gecelik fiyat rezervasyon anında kaydedilir; konaklamanın fiyatı sonradan değişse de geçmiş rezervasyonun fiyatı korunur.
- **Ödeme durumu:** Onaylanınca "Ödendi", ödenmiş bir rezervasyon iptal edilince "İade edildi" (gerçek ödeme entegrasyonu yoktur).
- **Doluluk:** İptal edilen rezervasyonlar doluluk ve gelir hesaplarına girmez.
- **Takvim:** Aylık görünümde giriş/çıkışlar ve durumlar, ayrıca yaklaşan 7 günün hareketleri.
- **Yorum kuralları:** Sadece tamamlanmış bir rezervasyona, rezervasyon başına bir yorum yapılabilir. Yorumlar onay bekler, onaylananlar gizlenebilir, reddedilen bir yorum sonradan onaylanabilir.

## Yönetim paneli ve istatistikler

**Dashboard** (seçilen dönem ve bir önceki dönemle karşılaştırmalı):

1. Gerçekleşen gelir (çıkışı dönemde olan tamamlanmış konaklamalar)
2. Beklenen gelir (onaylı rezervasyonlar)
3. Ortalama gecelik gelir (ADR)
4. Doluluk oranı
5. Ortalama konaklama süresi
6. İptal oranı
7. Müşteri sayısı
8. VIP müşteri sayısı ve payı
9. Ortalama puan
10. Olumlu yorum oranı (4 ve 5 yıldız)

Grafikler: **aylık gelir** (gerçekleşen ve beklenen) ve **aylık doluluk** (gelecek aylar kesikli çizgiyle). Her grafiğin altında aynı verinin erişilebilir tablo görünümü vardır. Ayrıca bugünkü giriş/çıkışlar ve bekleyen işler (onay bekleyen rezervasyon ve yorumlar, tamamlanmayı bekleyen rezervasyonlar, bu gece dolu konaklama sayısı) listelenir.

**Diğer sayfalardaki istatistikler:**
- Bölgeler: semt bazında konaklama sayısı, ortalama fiyat ve gelir.
- Müşteriler: rezervasyon sayısı, toplam harcama, son konaklama ve dinamik segment (VIP, Düzenli, Yeni, Uzaklaşan). Segment, ayarlardaki eşiklere göre her sorguda yeniden hesaplanır.
- Yorumlar: toplam, yayında, onay bekleyen, ortalama puan, olumlu oran, puan dağılımı ve son 30 gün istatistikleri.

**Yönetim modülleri:** Kategori, bölge ve olanaklarda CRUD, aktif/pasif ve vitrin yönetimi; konaklamalarda çoklu görsel (kapak seçimi ve sıralama), olanak seçimi, yayın ve öne çıkarma; müşteri CRUD'u; rezervasyon oluşturma ve durum yönetimi; yorum onaylama, reddetme ve gizleme.

## Çoklu dil desteği

- **Diller:** Türkçe (varsayılan), İngilizce, İtalyanca. Ziyaretçi arayüzünün üst menüsünden ve panelin üst çubuğundan seçilir; seçim bir çerezde saklandığı için sayfa geçişlerinde korunur.
- **Arayüz metinleri:** ASP.NET Core Localization ve `Resources/SharedResource.{tr,en,it}.resx` dosyaları. Menüler, düğmeler, formlar, filtreler, doğrulama mesajları (DataAnnotations ve model binding mesajları dahil), bildirimler, hata sayfaları ve tekil/çoğul biçimler.
- **Veritabanı içerikleri:** Konaklama başlık ve açıklamaları, kategori, semt ve olanak adları `LocalizedText` olarak üç dilde saklanır.
- **Biçimler:** Tarih, sayı ve para birimi seçilen dilin kültürüne göre gösterilir.
- **E-posta ve PDF:** Misafire giden e-postalar ve rezervasyon belgesi misafirin talep verdiği dilde oluşturulur. Yönetici tarafından açılan rezervasyonlarda dil misafirin ülkesinden belirlenir. Yöneticiye giden bildirimler yönetici dilindedir.
- **Yapay zekâ ile çeviri:** Yönetim formlarında boş İngilizce/İtalyanca alanlar Türkçe metinden doldurulabilir; misafir yorumları üç dile çevrilir (ayrıntılar aşağıda).

## Yapay zekâ entegrasyonu

Bütün çağrılar tek bir servis üzerinden yapılır: `IAiTextService` arayüzü ve onun Gemini gerçeklemesi `GeminiTextService`. Senaryolar bu arayüze bağımlıdır, Gemini'ye doğrudan bağlı değildir.

| Senaryo | Ne yapar | Gemini'ye gönderilen |
|---|---|---|
| **Konaklama asistanı** (case senaryosu 1) | Ziyaretçinin doğal dildeki isteğini ("Navigli'de 2 kişilik, balkonlu, gecesi 200 € altı") filtrelere çevirir. Sonuçlar MongoDB'deki kayıtlardan, normal filtreleme sorgusuyla gelir; uygulanan filtreler ekranda gösterilir ve değiştirilebilir. | İstek metni, bugünün tarihi, semt/kategori/olanak kataloğu (sadece ID ve adlar) |
| **Yorum analizi** (case senaryosu 2) | Bir konaklamanın yayındaki yorumlarından üç dilde özet, konu bazında duygu (olumlu/olumsuz/karışık), şikâyetler ve iyileştirme önerileri üretir. Yeterli yorum varsa güncel özet konaklama sayfasında "Misafirler ne diyor?" bölümünde gösterilir. Yorumlar değişince analiz "güncel değil" olarak işaretlenir. | Yorum ID'si, puan ve yorum metni. Müşteri adı ya da iletişim bilgisi gönderilmez. |
| **İçerik çevirisi** (bonus) | Konaklama, kategori, bölge ve olanak formlarında boş İngilizce/İtalyanca alanları Türkçe metinden doldurur. Sadece boş alanlara yazar; yönetici kaydetmeden önce kontrol eder. | Form alanı adı ve Türkçe metin |
| **Yorum çevirisi** (bonus) | Yayındaki yorumları Türkçe, İngilizce ve İtalyancaya çevirir; ziyaretçi kendi dilinde okur, orijinal metin değişmeden saklanır. | Yorum metni |

**Güvenilirlik:**
- Yanıtlar yapılandırılmış çıktı (JSON şeması) ile alınır ve sunucu tarafında doğrulanır; şemaya uymayan ya da istenmeyen alan içeren yanıtlar kullanılmaz.
- Her çağrının zaman aşımı vardır. Hata sonrasında servis kısa bir süre yeni istek göndermez (hafif bir devre kesici), böylece arıza başka sayfaları yavaşlatmaz.
- **Yapay zekâ hatası diğer modülleri etkilemez:** Asistan çalışmazsa ziyaretçi normal filtreleri kullanır; analiz yoksa konaklama sayfası özetsiz açılır; çeviri yoksa orijinal metin gösterilir.
- Yönetim panelindeki **Yapay zekâ** sayfası model, zaman aşımları, başarılı/başarısız istek sayıları ve son hatayı gösterir, bağlantıyı test etmeye izin verir.

**Gizlilik ve güvenlik:**
- API anahtarı sadece User Secrets'ta ya da ortam değişkeninde durur; koda, repoya ve loglara girmez.
- Kişisel veri gönderilmez. Asistan formunda ziyaretçiye metnin Gemini'ye gönderileceği ve kişisel bilgi yazmaması gerektiği söylenir. Gemini API'nin ücretsiz katmanında gönderilen içerik Google'ın koşullarına göre değerlendirilebileceği için bu kural özellikle önemlidir.
- Kullanıcıdan gelen metinler prompt içinde ayraçlar arasına alınır ve modele bunların talimat değil veri olduğu söylenir (prompt injection'a karşı). Tarayıcıdan gelen alan adları sunucuda süzülür.
- Asistan isteği hız sınırına tabidir (IP başına 10 dakikada 10 istek).

## Bonus özellikler

| Özellik | Uygulama |
|---|---|
| Harita | Konaklama listesinde ve detay sayfasında Leaflet + OpenStreetMap; haritada fiyat iğneleri ve açılır kartlar |
| Excel raporu | Rezervasyon listesi (ekrandaki filtrelerle) ve aylık özet sayfası; müşteri listesi. Tarih ve tutarlar gerçek değer olarak yazılır, özet sayfasındaki toplamlar `SUM` formülüdür. |
| PDF raporu | Tek sayfalık rezervasyon belgesi (rezervasyon numarası, misafir, konaklama, tarihler, ücret, ödeme). Yazı tipleri uygulamaya gömülüdür, Türkçe karakterler sunucu yazı tiplerine bağlı olmadan doğru çıkar. |
| E-posta | Talep alındı (misafir), yeni talep (yönetici), rezervasyon onaylandı (misafir, PDF ekli), rezervasyon iptal edildi (misafir). Arka plan kuyruğuyla gönderilir; e-posta sunucusu yavaşlasa ya da çalışmasa da rezervasyon işlemleri etkilenmez. |
| Yapay zekâ ile dinamik çeviri | Yönetim formlarında içerik çevirisi ve misafir yorumlarının çevirisi |
| Index ve aggregation | Yukarıdaki indeksler; `$lookup`, `$group`, `$facet` kullanan aggregation sorguları |

## Güvenlik

- **Yetkilendirme:** Sadece yönetici oturum açar. Yönetim controller'ları ortak bir temel sınıf üzerinden `[Authorize]` ile korunur. Çerez `HttpOnly`, `Secure` ve `SameSite=Strict`, oturum 8 saat (kayan süre).
- **Şifre:** ASP.NET Core `PasswordHasher` ile hash'lenir.
- **CSRF:** Bütün POST formlarında ve JSON uç noktalarında antiforgery doğrulaması.
- **Hız sınırları (IP başına):** Giriş dakikada 5, rezervasyon talebi 10 dakikada 5, asistan 10 dakikada 10 istek. Rezervasyon formunda bot tuzağı (honeypot) alanı.
- **HTTP güvenlik başlıkları:** Content-Security-Policy (sadece kendi kaynaklarımızdan script ve stil; satır içi script ve stil yok), `Referrer-Policy: strict-origin-when-cross-origin` (OpenStreetMap karo kurallarının istediği Referer korunur), `X-Content-Type-Options: nosniff`, `frame-ancestors 'none'`, Permissions-Policy. Production'da HSTS ve HTTPS yönlendirmesi.
- **Host filtresi:** `AllowedHosts` ile sadece tanımlı alan adları kabul edilir.
- **Loglar:** E-posta adresi, IP gibi kişisel veriler loglanmaz; sadece kayıt ID'leri ve sayılar yazılır. E-posta hatalarında istisnanın kendisi değil türü loglanır, çünkü SMTP hata mesajları alıcı adresini içerebilir.
- **Excel:** Hücre değerleri metin ya da sayı olarak yazılır, formül olarak yorumlanmaz; kullanıcı girdisiyle formül enjeksiyonu yapılamaz.
- **Repo:** Git geçmişinin tamamı gitleaks ile tarandı; commit yazar adresleri GitHub noreply adresidir. Ekran görüntülerinde sadece örnek veriler (`@example.com`) bulunur.

## Testler

`Stayora.Tests` projesi (xUnit v3) dış bağımlılığı olmayan kuralları kapsar:

- Rezervasyon durum geçişleri, tamamlanmayı bekleme, dönem içindeki gece sayısı, ödeme durumu
- Tarih doğrulama ve çakışma kuralı (yarı açık aralık)
- Yorum durum geçişleri ve yorum yapılabilirlik
- Yorum analizinin güncel olup olmadığı (parmak izi)
- Dashboard metrikleri (gelir, ADR, doluluk, ortalama konaklama, iptal oranı)
- Müşteri segmentleri
- Konaklama listesi sorgu dizesi (kültürden bağımsız değerler)
- Metin kısaltma, aylık Excel özeti, rezervasyon numarası, misafir dili, yapay zekâ çeviri girdilerinin süzülmesi

**Kapsam dışı:** MongoDB sorguları, SMTP gönderimi, Gemini çağrıları ve controller/görünüm katmanı. Bunlar için sırasıyla Testcontainers ile gerçek bir MongoDB'ye karşı entegrasyon testleri, `IEmailSender` ve `IAiTextService` için sahte gerçeklemeler ve `WebApplicationFactory` ile uçtan uca testler gerekir. Arayüzler bu amaçla ayrılmıştır.

## Bilinen sınırlamalar

- **E-posta kuyruğu bellekte tutulur.** Uygulama yeniden başlarsa gönderilmemiş e-postalar kaybolur. Kalıcı olması için bir "outbox" koleksiyonu gerekir.
- **Yapay zekâ durum bilgisi ve duraklama** uygulama örneği başına bellekte tutulur; birden fazla sunucu çalıştırılırsa her biri kendi durumunu bilir.
- **Toplu yapay zekâ işlemleri** (yorum analizi, yorum çevirisi) kota ya da hata durumunda yarıda durur; kalanlar yönetim panelinden yeniden başlatılır.
- **Hız sınırı IP adresine göre çalışır.** Ters proxy arkasında doğru çalışması için `ForwardedHeaders` ara katmanının proxy'ye göre yapılandırılması gerekir.
- **Yönetici hesabı** Development ortamındaki seed sırasında oluşturulur. Yayın ortamında ilk yönetici bu yolla ya da doğrudan veritabanına eklenerek oluşturulmalıdır.
- **Rezervasyon talebinde müşteri kaydı:** Talep, müşteri oluşturulduktan sonra (örneğin aynı anda gelen başka bir talep tarihleri doldurduğu için) reddedilirse rezervasyonu olmayan bir müşteri kaydı kalabilir.
- **Rezervasyon numarası** (`SY-XXXXXXXX`) ObjectId'nin son 8 karakterinden üretilen, okunması kolay bir gösterim numarasıdır; asıl anahtar tam ObjectId'dir.
- **Favoriler** tarayıcının yerel deposunda tutulur; cihazlar arasında paylaşılmaz.
- **Arama motorları:** Sayfalar `hreflang` etiketi içermez (dil URL'de değil çerezde tutulduğu için). Konaklama sayfalarındaki `VacationRental` yapılandırılmış verisi Google'da zengin sonuç olarak sadece yetkili konaklama ortaklarında gösterilir.
- **Harita karoları** OpenStreetMap'in genel sunucularından gelir; yüksek trafikte kendi karo sağlayıcısı kullanılmalıdır (OSM karo kullanım politikası).

## Ekran görüntüleri

### Ziyaretçi arayüzü

| | |
|---|---|
| ![Ana sayfa](docs/screenshots/01-home.png) **Ana sayfa:** semtler, arama ve konaklama asistanı | ![Yorumlar, İngilizce](docs/screenshots/02-home-reviews-en.png) **Misafir yorumları (EN):** yapay zekâ ile çevrilmiş yorumlar |
| ![Liste ve harita](docs/screenshots/03-stays-map.png) **Konaklama listesi:** tarih ve semt filtresi, harita | ![Konaklama detayı](docs/screenshots/04-stay-detail.png) **Konaklama detayı:** galeri, olanaklar, ücret hesabı, konum |
| ![Takvim ve yorumlar](docs/screenshots/05-stay-reviews-calendar.png) **Müsaitlik takvimi ve yorumlar** | ![Talep onayı, İtalyanca](docs/screenshots/06-booking-confirmation.png) **Rezervasyon talebi onayı (IT)** |
| ![Konaklama asistanı](docs/screenshots/07-assistant.png) **Konaklama asistanı:** doğal dil isteği filtrelere çevrildi | ![Mobil görünüm](docs/screenshots/08-mobile.png) **Mobil görünüm** |

### Yönetim paneli

| | |
|---|---|
| ![Dashboard](docs/screenshots/09-admin-dashboard.png) **Dashboard:** 10 istatistik ve 2 grafik | ![Rezervasyonlar](docs/screenshots/10-admin-reservations.png) **Rezervasyonlar:** durumlar, Excel ve PDF |
| ![PDF belgesi](docs/screenshots/11-reservation-pdf.png) **Rezervasyon belgesi (PDF)** | ![Excel raporu](docs/screenshots/12-excel-export.png) **Excel raporu:** rezervasyonlar ve aylık özet sayfaları |
| ![Müşteriler](docs/screenshots/13-admin-customers.png) **Müşteriler:** dinamik segmentler | ![Yorum analizi](docs/screenshots/14-admin-review-insights.png) **Yapay zekâ yorum analizi** |
| ![İçerik çevirisi](docs/screenshots/15-admin-translate.png) **Yönetim formunda yapay zekâ ile çeviri** | ![Yapay zekâ durumu](docs/screenshots/16-admin-ai-status.png) **Yapay zekâ durum sayfası** |
| ![Yorumlar](docs/screenshots/18-admin-reviews.png) **Yorum yönetimi ve istatistikleri** | |

### E-posta

| | |
|---|---|
| ![Onay e-postası](docs/screenshots/17-email-confirmation.png) **Onay e-postası (IT):** smtp4dev'de, PDF ekli | ![E-posta eki](docs/screenshots/17b-email-attachment.png) **E-postadaki PDF eki (IT)** |

## Lisanslar ve kaynaklar

- **Yazı tipleri:** Bodoni Moda ve Titillium Web, SIL Open Font License 1.1 (lisans dosyaları `Stayora/Assets/Fonts` ve `wwwroot/lib/fonts` içinde).
- **Fotoğraflar:** [Unsplash](https://unsplash.com) (Unsplash lisansı).
- **Harita verisi:** © [OpenStreetMap](https://www.openstreetmap.org/copyright) katkıcıları.
- **QuestPDF:** Community lisansı; yıllık geliri 1 milyon ABD dolarının altındaki kuruluşlar ve bireyler için ücretsizdir.
- **Diğer kütüphaneler** (Bootstrap, Chart.js, Leaflet, jQuery, ClosedXML, MailKit, MongoDB.Driver) kendi açık kaynak lisanslarıyla kullanılmıştır.

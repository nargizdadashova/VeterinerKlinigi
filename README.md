# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci No / Ad Soyad:** Rukiye Yiğit / b241210038
- **Öğrenci No / Ad Soyad:** Nargiz Dadashova /  b241210566
- **Ders Grubu:** 1A
- **GitHub:** https://github.com/nargizdadashova/VeterinerKlinigi

## Proje Hakkında
veteriner kliniği randevu ve hasta takip sistemi.

## Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    KULLANICI ||--o{ EVCIL_HAYVAN : "sahiptir"
    KULLANICI ||--o| HEKIM : "giriş hesabıdır"
    EVCIL_HAYVAN ||--o{ ASI_KAYDI : "aşı kaydı"
    EVCIL_HAYVAN ||--o{ RANDEVU : "randevusu"
    HEKIM ||--o{ RANDEVU : "verir"
    HIZMET ||--o{ RANDEVU : "için alınır"
    HEKIM ||--o{ HEKIM_HIZMET : "verebilir"
    HIZMET ||--o{ HEKIM_HIZMET : "verilir"
    HEKIM ||--o{ HEKIM_MUSAITLIK : "müsaitlik saati"

    KULLANICI { string Id PK
        string AdSoyad
        string Eposta }
    EVCIL_HAYVAN { int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        decimal Kilo }
    ASI_KAYDI { int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapilmaTarihi
        date SonrakiDozTarihi }
    HEKIM { int Id PK
        string KullaniciId FK
        string AdSoyad
        string Uzmanliklar }
    HIZMET { int Id PK
        string Ad
        int SureDakika
        decimal Ucret }
    HEKIM_HIZMET { int HekimId FK
        int HizmetId FK }
    HEKIM_MUSAITLIK { int Id PK
        int HekimId FK
        int Gun
        time BaslangicSaati
        time BitisSaati }
    RANDEVU { int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int HekimId FK
        datetime BaslangicZamani
        int SureDakika
        decimal Ucret
        int Durum
        string MuayeneNotu }
    KLINIK { int Id PK
        string Ad
        string Adres
        time AcilisSaati
        time KapanisSaati }
```

# VeterinerKlinigi — ASP.NET Core MVC, REST API ve MCP Entegrasyonlu Klinik Yönetim Sistemi

**VeterinerKlinigi**, veteriner kliniklerinin randevu planlama, hekim ve hizmet yönetimi, evcil hayvan/aşı takibi ile muayene notu süreçlerini tek çatı altında toplayan; **ASP.NET Core MVC** arayüzü, **JWT tabanlı REST API** uçları ve **Model Context Protocol (MCP)** araçları sunan bir web uygulamasıdır.

---

## İçindekiler

1. [Proje Tanıtımı ve Mimari](#proje-tanıtımı-ve-mimari)
2. [Veritabanı Modeli ve ER Diyagramı](#veritabanı-modeli-ve-er-diyagramı)
3. [Ekran Görüntüleri ve Rol Bazlı Akışlar](#ekran-görüntüleri-ve-rol-bazlı-akışlar)
4. [REST API Uçları ve Örnek İstek/Cevap](#rest-api-uçları-ve-örnek-i̇stekcevap)
5. [MCP Araçları ve İstemci Çağrıları](#mcp-araçları-ve-i̇stemci-çağrıları)
6. [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)

---

## Proje Tanıtımı ve Mimari

Uygulama; **ASP.NET Core Identity** tabanlı rol ayrımı (`Admin`, `Hekim`, `Uye`) ile hem tarayıcı tabanlı MVC sayfalarını hem de harici istemcilerin tüketeceği REST ve MCP katmanlarını aynı veri modeli (`UygulamaDbContext`) üzerinde birleştirir.

* **Katmanlı Yapı**
  * **MVC Katmanı (`Controllers/` & `Views/`):** Hizmet kataloğu, hekim yönetimi, müsaitlik tanımlama, evcil hayvan/aşı kayıtları, randevu alma, onay/red ve muayene notu girişi.
  * **Servis Katmanı (`Models/Servisler/`):** `IRandevuServisi` / `RandevuServisi` (çakışma ve müsaitlik doğrulamaları, durum geçişleri) ve `AsiServisi`.
  * **REST API Katmanı (`Controllers/Api/`):** Kimlik doğrulama/jeton (`JetonApiController`), hayvanlar, hekimler, randevular ve raporlar için JSON uçları.
  * **MCP Katmanı (`Models/Mcp/VeterinerAracları.cs`):** Yapay zeka ve MCP istemcilerinin (`MCP Inspector` vb.) klinik verilerini sorgulayıp randevu oluşturabilmesini sağlayan araçlar.
* **Temel Roller**
  * **Admin:** Hekim ekleme/düzenleme/silme, hizmet ve müsaitlik yönetimi, tüm randevuları onaylama/reddetme.
  * **Hekim:** Kendisine atanan randevuları görüntüleme, `Muayene Notu Gir` akışıyla süreci tamamlama.
  * **Üye:** Evcil hayvan kaydetme, aşı geçmişini inceleme, hizmet ve uygun saatlere göre randevu oluşturma.

---

## Veritabanı Modeli ve ER Diyagramı

Projenin ilişkisel modeli **Entity Framework Core** (`UygulamaDbContext` ve `Migrations/`) üzerinden yönetilir. Kullanıcı/kimlik tabloları ASP.NET Core Identity yapısıyla ilişkilendirilir; klinik çekirdeğinde `Klinik`, `Kullanici`, `Hekim`, `Hizmet`, `HekimHizmet`, `HekimMusaitlik`, `EvcilHayvan`, `AsiKaydi` ve `Randevu` varlıkları bulunur.

```mermaid
erDiagram
    KLINIK ||--o{ HEKIM : "bünyesinde barındırır"
    KULLANICI ||--o| HEKIM : "profil (opsiyonel)"
    KULLANICI ||--o{ EVCIL_HAYVAN : "sahibi"
    HEKIM ||--o{ HEKIM_HIZMET : "sunar"
    HIZMET ||--o{ HEKIM_HIZMET : "ilişkilendirilir"
    HEKIM ||--o{ HEKIM_MUSAITLIK : "çalışma saatleri"
    EVCIL_HAYVAN ||--o{ ASI_KAYDI : "aşı geçmişi"
    EVCIL_HAYVAN ||--o{ RANDEVU : "muayene konusu"
    HIZMET ||--o{ RANDEVU : "randevu hizmeti"
    HEKIM ||--o{ RANDEVU : "atanan hekim"

    KLINIK {
        int Id PK
        string Ad
        string Adres
        string Telefon
    }

    KULLANICI {
        string Id PK
        string AdSoyad
        string Email
    }

    HEKIM {
        int Id PK
        int KlinikId FK
        string KullaniciId FK
        string AdSoyad
        string UzmanlikAlanlari
        string Eposta
    }

    HIZMET {
        int Id PK
        string Ad
        int SureDakika
        decimal Ucret
    }

    HEKIM_HIZMET {
        int HekimId PK,FK
        int HizmetId PK,FK
    }

    HEKIM_MUSAITLIK {
        int Id PK
        int HekimId FK
        int Gun
        time BaslangicSaati
        time BitisSaati
    }

    EVCIL_HAYVAN {
        int Id PK
        string SahipId FK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        decimal KiloKg
    }

    ASI_KAYDI {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date UygulamaTarihi
        date SonrakiTarih
    }

    RANDEVU {
        int Id PK
        int EvcilHayvanId FK
        int HizmetId FK
        int HekimId FK
        datetime TarihSaat
        int Durum
        string MuayeneNotu
    }
```

---

## Ekran Görüntüleri ve Rol Bazlı Akışlar

### 1. Yönetici — Hekim Listesi ve Ekleme (`admin_hekimekle.png`)
Admin oturumunda (`123456789@SAKARYA.EDU.TR`) kayıtlı hekimler (`Ali Koc`, `Mahmut Akif`, `Murat Sezgin`), uzmanlık alanları, e-posta adresleri ve verdikleri hizmetlerle listelenir. Üstte **Yeni Hekim Ekle** butonu; satır bazında **Düzenle**, **Detay**, **Sil** ve **Müsaitlik** aksiyonları yer alır.

![Yönetici Hekim Yönetimi](./VeterinerKlinigi/VeterinerKlinigi/images/admin_hekimekle.png)

### 2. Yönetici — Randevu Yönetimi (`admin_randevuyonetimi.png`)
Kliniğin tüm randevuları tarih/saat, hayvan (sahibi), hizmet, hekim, süre/ücret ve durum (`Bekliyor`, `Onaylandı`, `Reddedildi`, `Tamamlandı`) sütunlarıyla sunulur. Bekleyen kayıtlar için **Onayla** ve **Reddet** butonları, tamamlanan kayıtlarda ise muayene özeti görünür.

![Yönetici Randevu Yönetimi](./VeterinerKlinigi/VeterinerKlinigi/images/admin_randevuyonetimi.png)

### 3. Hekim — Randevu Yönetimi ve Muayene Notu (`hekim_randevuyonetimi.png`)
Hekim hesabıyla (`DRMURAT@SAKARYA.EDU.TR`) giriş yapıldığında yalnızca ilgili hekime ait randevular listelenir. Onaylanmış randevular için **Muayene Notu Gir** aksiyonu açılır; tamamlanmış kayıtlarda girilen not görüntülenir.

![Hekim Randevu Yönetimi](./VeterinerKlinigi/VeterinerKlinigi/images/hekim_randevuyonetimi.png)

### 4. Üye — Hayvanlarım (`uye_hayvanlarim.png`)
Üye hesabında (`AYSEE@SAKARYA.EDU.TR`) **Yeni Hayvan Ekle** butonu ve sahip olunan hayvanların tablosu (`Max` — `Kopek`, `labrador`, `04.12.2026`, `7.00 kg`) yer alır. Her kayıt için **Düzenle**, **Detay**, **Sil** ve **Aşılar** işlemleri bulunur.

![Üye Hayvanlarım Ekranı](./VeterinerKlinigi/VeterinerKlinigi/images/uye_hayvanlarim.png)

### 5. MCP Inspector — Evcil Hayvan Sorgusu (`Hayvanlar_mvc.png`)
`MCP Inspector v1.0.9` üzerinden bağlı `VeterinerKlinigi` sunucusunda `hayvanlarim` aracı çalıştırılmış ve `"Bubble - Kus - 3.00 kg"` sonucu (`Tool Result: Success`) alınmıştır.

![MCP Inspector Hayvanlarım Çağrısı](./VeterinerKlinigi/VeterinerKlinigi/images/Hayvanlar_mvc.png)

### 6. MCP Inspector — Hizmet Listeleme (`hizmetleri_listele_mvc.png`)
`Streamable HTTP` (`https://localhost:7225/mcp`) bağlantısı üzerinden `hizmetleri_listele` aracı çağrılmış; kliniğin hizmet ID'leri, süreleri ve ücretleri (`Acil Müdahele`, `Aşı`, `Diş Temizliği`, `Kısırlaştırma`, `Muayene`, `Tıraş ve Bakım`) başarıyla döndürülmüştür.

![MCP Inspector Hizmetleri Listele Çağrısı](./VeterinerKlinigi/VeterinerKlinigi/images/hizmetleri_listele_mvc.png)

---

## REST API Uçları ve Örnek İstek/Cevap

API kontrolcüleri `Controllers/Api/` altında konumlanır:

| Kontrolcü | Sorumluluk | Örnek Uçlar |
| :--- | :--- | :--- |
| `JetonApiController` | Kimlik doğrulama ve JWT üretimi | `POST /api/jeton/...` |
| `HayvanlarApiController` | Evcil hayvan kayıtlarının sorgulanması | `GET /api/hayvanlar/...` |
| `HekimlerApiController` | Hekim ve hizmet eşleşmelerinin listelenmesi | `GET /api/hekimler/...` |
| `RandevularApiController` | Randevu sorgulama ve durum işlemleri | `GET / POST /api/randevular/...` |
| `RaporlarApiController` | Klinik özet ve rapor verileri | `GET /api/raporlar/...` |

### Örnek İstek ve Cevap (JWT Yetkili Randevu Sorgusu)

**İstek:**

```http
GET /api/randevular HTTP/1.1
Host: localhost:7225
Authorization: Bearer <JWT_TOKEN>
Accept: application/json
```

**Örnek Cevap (`200 OK`):**

```json
[
  {
    "id": 12,
    "tarihSaat": "2026-12-24T10:34:00",
    "hayvanAd": "Bubble",
    "sahipAd": "nd",
    "hizmetAd": "Acil Müdahele",
    "hekimAd": "Ali Koc",
    "sureDakika": 40,
    "ucret": 500.00,
    "durum": "Bekliyor"
  }
]


```


---
![Hekimler](./VeterinerKlinigi/VeterinerKlinigi/images/hekimlerapi.png)
## MCP Araçları ve İstemci Çağrıları

`Models/Mcp/VeterinerAracları.cs` sınıfı üzerinden yayınlanan başlıca MCP araçları ve ekran görüntülerinde doğrulanan kullanım senaryoları:

* `hizmetleri_listele`: Klinikteki hizmetleri (`id`, `ad`, `süre`, `ücret`) listeler (`hizmetleri_listele_mvc.png` ile doğrulandı).
* `hayvanlarim`: Giriş yapan kullanıcının kayıtlı evcil hayvanlarını döner (`Hayvanlar_mvc.png` ile doğrulandı).
* `uygun_saatler`: Belirtilen tarihte, seçilen hizmeti verebilen hekimlerin boş saatlerini listeler.
* `asi_takvimi`: Evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını getirir.
* `randevu_olustur`: Çakışma ve uygunluk kontrolü yaparak `Bekliyor` durumunda randevu oluşturur.

---

## Kurulum ve Çalıştırma

1. Depoyu klonlayın ve `VeterinerKlinigi.slnx` çözümünü Visual Studio 2022/2026 veya .NET CLI ile açın.
2. `appsettings.json` içindeki bağlantı dizesini PostgreSQL ortamınıza göre güncelleyin.
3. Veritabanı geçişlerini uygulayın:
   ```bash
   dotnet ef database update --project VeterinerKlinigi/VeterinerKlinigi/VeterinerKlinigi.csproj
   ```
4. Uygulamayı başlatın:
   ```bash
   dotnet run --project VeterinerKlinigi/VeterinerKlinigi/VeterinerKlinigi.csproj
   ```
5. MCP araçlarını test etmek için **MCP Inspector** üzerinde `https://localhost:7225/mcp` adresine `Streamable HTTP` ile bağlanın.


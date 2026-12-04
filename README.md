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


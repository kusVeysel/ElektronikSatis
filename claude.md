## Proje Bilgileri

### 1. Temel Bilgiler ve Mimari Yaklaşım
- **Teknolojiler:** C#, ASP.NET Core (MVC + Web API), Entity Framework Core, JWT (JSON Web Token), Swagger / OpenAPI, Toastr
- **Veritabanı Sunucusu:** SQL Server (`.\SQLEXPRESS`)
- **Veritabanı Adı:** `ElektronikDB` (İlişkisel veritabanı tasarımı)
- **Kodlama Standardı:** SOLID prensiplerine uygun, temiz, modüler ve bakımı kolay katmanlı yapı

---

### 2. Veritabanı Yapısı (`ElektronikDB` - İlişkisel Tablolar ve Sütunlar)
Kod yazımına geçmeden önce Entity Framework Core **Migration** kullanılarak `.\SQLEXPRESS` üzerinde `ElektronikDB` oluşturulacaktır.

- **Roller (`Roller`)**
  - `Id` (PK, int)
  - `RolAd` (nvarchar(50)) — *Örn: Admin, Yonetici*
  - `AktifMi` (bool)

- **Yöneticiler (`Yoneticiler`)**
  - `Id` (PK, int)
  - `RolId` (FK -> `Roller.Id`, int)
  - `Ad` (nvarchar(100))
  - `Soyad` (nvarchar(100))
  - `Email` (nvarchar(150), unique)
  - `SifreHash` (nvarchar(max))
  - `AktifMi` (bool)
  - `OlusturulmaTarihi` (datetime)

- **Adminler (`Adminler`)**
  - `Id` (PK, int)
  - `RolId` (FK -> `Roller.Id`, int)
  - `Ad` (nvarchar(100))
  - `Soyad` (nvarchar(100))
  - `KullaniciAdi` (nvarchar(100), unique)
  - `SifreHash` (nvarchar(max))
  - `AktifMi` (bool)
  - `SonGirisTarihi` (datetime, nullable)

- **Kategoriler (`Kategoriler`)**
  - `Id` (PK, int)
  - `KategoriAd` (nvarchar(100))
  - `Aciklama` (nvarchar(250), nullable)
  - `AktifMi` (bool)

- **Ürünler (`Urunler`)**
  - `Id` (PK, int)
  - `KategoriId` (FK -> `Kategoriler.Id`, int)
  - `UrunAd` (nvarchar(150))
  - `Marka` (nvarchar(100))
  - `Model` (nvarchar(100), nullable)
  - `Fiyat` (float)
  - `StokAdedi` (int)
  - `Aciklama` (nvarchar(max), nullable)
  - `GorselUrl` (nvarchar(300), nullable)
  - `AktifMi` (bool)
  - `EklenmeTarihi` (datetime)

- **Müşteriler (`Musteriler`)**
  - `Id` (PK, int)
  - `Ad` (nvarchar(100))
  - `Soyad` (nvarchar(100))
  - `Email` (nvarchar(150), unique)
  - `Telefon` (nvarchar(20))
  - `Adres` (nvarchar(300))
  - `AktifMi` (bool)

- **Siparişler (`Siparisler`)**
  - `Id` (PK, int)
  - `MusteriId` (FK -> `Musteriler.Id`, int)
  - `SiparisKodu` (nvarchar(50), unique)
  - `SiparisTarihi` (datetime)
  - `ToplamTutar` (float)
  - `SiparisDurumu` (nvarchar(50)) — *Örn: Beklemede, Hazirlaniyor, Kargoda, Tamamlandi, Iptal*
  - `DuzenleyenYoneticiId` (FK -> `Yoneticiler.Id`, int, nullable)
  - `GuncellenmeTarihi` (datetime, nullable)

- **Sipariş Detayları (`SiparisDetaylari`)**
  - `Id` (PK, int)
  - `SiparisId` (FK -> `Siparisler.Id`, int)
  - `UrunId` (FK -> `Urunler.Id`, int)
  - `Adet` (int)
  - `BirimFiyat` (float)
  - `AraToplam` (float)

---

### 3. Uygulama ve Geliştirme Adımları
1. **Proje Oluşturma:** ASP.NET Core MVC ve Web API yapısını içeren çözümü/projeyi SOLID prensiplerine uygun katmanlarla oluştur.
2. **Veritabanı ve Migration:** İlişkisel tabloları ve foreign key ilişkilerini tanımla; kod yazımına geçmeden önce EF Core **Migration** ile `.\SQLEXPRESS` üzerinde `ElektronikDB` veritabanını oluştur.
3. **MVC Arayüzü:** Modern, şık bir menü yapısına sahip ve tüm ekran boyutlarında uyumlu (**responsive**) çalışan arayüz tasarla.
4. **Toastr Bildirimleri:** Aktif/pasif yapma, uyarı, hata, başarı ve tüm durum bildirimlerini **Toastr** ile kullanıcıya göster.
5. **Swagger Entegrasyonu:** API uç noktalarını incelemek ve test etmek için **Swagger** yapılandırmasını projeye ekle.
6. **Web API ve JWT Kimlik Doğrulama:** API katmanını yaz ve **JWT** güvenlik yapısını kur.
7. **Yönetici Paneli ve Sipariş Yönetimi:**
   - JWT ile korunan yönetici girişinde token üretimi için **Ad (`isim`), Soyad (`soyisim`), Şifre (`sifre`) ve `AktifMi`** alanlarını doğrula.
   - Yetkili yöneticinin gelen siparişleri listelemesini, detaylarını görmesini ve sipariş durumunu/bilgilerini düzenlemesini sağla.
   - Yapılan her işlem sonrasında kullanıcıya **Toastr** ile bilgilendirme mesajı gönder.
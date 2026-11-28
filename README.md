<div align="center">

# ⚡ Voltix — Elektronik Satış Platformu

**ASP.NET Core MVC + Web API · Entity Framework Core · JWT · Swagger · Toastr**

Katmanlı mimari ve SOLID prensipleriyle geliştirilmiş; mağaza vitrini, kısa ömürlü JWT ile korunan yönetim paneli,
REST API, gece/gündüz modu ve canlı token sayacı içeren uçtan uca bir e-ticaret uygulaması.

![.NET](https://img.shields.io/badge/.NET-11-0891B2?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-11-0891B2)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Express-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT%20(5%20dk)-000000?logo=jsonwebtokens)
![Swagger](https://img.shields.io/badge/API-Swagger-85EA2D?logo=swagger&logoColor=black)
![Bootstrap](https://img.shields.io/badge/UI-Bootstrap%205.3-0891B2?logo=bootstrap&logoColor=white)
![Claude](https://img.shields.io/badge/AI-Claude-D97757?logo=anthropic&logoColor=white)
![Gemini](https://img.shields.io/badge/AI-Gemini-4285F4?logo=googlegemini&logoColor=white)

<img src="docs/screenshots/panel-dashboard.png" alt="Yönetim paneli" width="900" />

</div>

---

## 📌 İçindekiler
1. [Özellikler](#-özellikler)
2. [Kullanılan Teknolojiler ve Araçlar](#-kullanılan-teknolojiler-ve-araçlar)
3. [Hızlı Başlangıç](#-hızlı-başlangıç)
4. [Demo Hesaplar](#-demo-hesaplar)
5. [Kimlik Doğrulama ve Token Mantığı](#-kimlik-doğrulama-ve-token-mantığı)
6. [Toastr Bildirim Sistemi](#-toastr-bildirim-sistemi)
7. [Tema: Turkuaz Palet ve Gece Modu](#-tema-turkuaz-palet-ve-gece-modu)
8. [Ürün Görselleri](#-ürün-görselleri)
9. [Mimari](#-mimari)
10. [Dosya Rehberi](#-dosya-rehberi)
11. [Veritabanı](#-veritabanı)
12. [İş Kuralları](#-iş-kuralları)
13. [API Uç Noktaları](#-api-uç-noktaları)
14. [Ekran Görüntüleri](#-ekran-görüntüleri)
15. [Güvenlik](#-güvenlik)
16. [Sorun Giderme](#-sorun-giderme)

---

## ✨ Özellikler

### 🛒 Mağaza (ziyaretçi)
- Responsive vitrin: hero alanı, kategoriler, çok satanlar, yeni gelenler
- Kategori / marka filtresi, arama, sıralama, sayfalama
- Her ürün için stüdyo tarzı görsel (25 özel SVG çizim)
- Session tabanlı **sepet**, canlı stok kontrolü, ücretsiz kargo ilerleme çubuğu
- Ödeme → sipariş oluşturma (müşteri e-postaya göre eşleşir / oluşturulur)
- Sipariş kodu + e-posta ile **sipariş takibi** (adım adım durum çizelgesi)
- Kısa sayfalarda bile en altta duran footer, ekrana girerken animasyonla beliren kartlar (IntersectionObserver)

### 🧑‍💼 Yönetim paneli
- **Yönetici girişi:** Ad (`isim`), Soyad (`soyisim`), Şifre (`sifre`) ve `AktifMi` kontrolü. Ayrıca kullanıcı adıyla **Admin** girişi
- **İki katmanlı yetki:** giriş paneli açar; kaydetme, silme, aktif/pasif gibi işlemler için **5 dakikalık JWT** alınır ([ayrıntılar](#-kimlik-doğrulama-ve-token-mantığı))
- **Dashboard:** ciro, bekleyen sipariş, kritik stok kartları; Chart.js ile 14 günlük satış ve durum dağılımı
- **Siparişler:** durum sekmeleri, arama, tarih filtresi, listeden hızlı durum değişimi (AJAX), detayda durum + kalem adedi düzenleme
- **Ürünler:** CRUD, görsel yükleme (önizlemeli), aktif/pasif anahtarı
- **Kategoriler, müşteriler, yöneticiler** (yöneticiler yalnızca Admin)
- **Token & Oturum sayfası:** canlı sayaç, JWT anatomisi, claim tablosu, yetki haritası, canlı API denemesi
- Her işlemden sonra **Toastr** bildirimi, şık onay pencereleri
- **Gece / gündüz modu**, turkuaz–cyan–mavi tema

### 🔌 Web API
- RESTful uç noktalar, standart `ApiCevap` zarfı, anlamlı durum kodları (`200/201/400/401/403/404/422`)
- **Swagger UI** + Bearer "Authorize" desteği, XML yorumlarından açıklamalar

---

## 🧰 Kullanılan Teknolojiler ve Araçlar

| Alan | Teknoloji / Araç |
|---|---|
| **Backend** | .NET 11, ASP.NET Core MVC, ASP.NET Core Web API |
| **Veri erişimi** | Entity Framework Core 11 (Code-First, Fluent API, Migrations), Generic Repository + Unit of Work |
| **Veritabanı** | SQL Server Express |
| **Kimlik doğrulama** | JWT (HS256, 5 dk), Cookie Authentication, PBKDF2-SHA256 şifre hashleme |
| **API dokümantasyonu** | Swagger / OpenAPI (Swashbuckle) |
| **Arayüz** | Razor Views, Bootstrap 5.3, Bootstrap Icons, jQuery, Toastr, Chart.js |
| **Araçlar** | Visual Studio / VS Code, Git, Python (ürün SVG görsel üreticisi), Mermaid (diyagramlar) |
| **Yapay zekâ asistanları** | **Claude** (Anthropic) ve **Gemini** (Google): kod geliştirme, hata ayıklama ve dokümantasyon sürecinde yardımcı olarak kullanılmıştır |

---

## 🚀 Hızlı Başlangıç

**Gereksinimler:** .NET 11 SDK · SQL Server Express (`.\SQLEXPRESS`)

```bash
git clone <repo-url>
cd ElektronikSatis

# Çalıştır: açılışta migration uygulanır ve demo verileri eklenir
dotnet run --project src/ElektronikSatis.Web --launch-profile http
```

| Adres | Açıklama |
|---|---|
| http://localhost:5091 | Mağaza |
| http://localhost:5091/Panel | Yönetim paneli |
| http://localhost:5091/Panel/Token | Token & Oturum sayfası |
| http://localhost:5091/swagger | API dokümantasyonu |

<details>
<summary>Migration'ı elle yönetmek</summary>

```bash
dotnet tool install --global dotnet-ef
dotnet ef database update -p src/ElektronikSatis.DataAccess -s src/ElektronikSatis.Web

# Yeni migration
dotnet ef migrations add <Ad> -p src/ElektronikSatis.DataAccess -s src/ElektronikSatis.Web

# Veritabanını sıfırlamak (demo verisi bir sonraki açılışta yeniden eklenir)
dotnet ef database drop -f -p src/ElektronikSatis.DataAccess -s src/ElektronikSatis.Web
```
</details>

---

## 🔑 Demo Hesaplar

| Tür | Giriş bilgisi | Şifre | Not |
|---|---|---|---|
| Yönetici | Ad: `Ahmet` · Soyad: `Yılmaz` | `Yonetici123!` | Aktif |
| Yönetici | Ad: `Zeynep` · Soyad: `Kaya` | `Yonetici123!` | Aktif |
| Yönetici | Ad: `Mehmet` · Soyad: `Demir` | `Yonetici123!` | **Pasif** → giriş reddedilir |
| Admin | Kullanıcı adı: `admin` | `Admin123!` | Yöneticileri de yönetebilir |

>[!INFO]
> Panele girdikten sonra işlem yapmak için üst bardaki **Token al** butonuna basın.

---

## 🔐 Kimlik Doğrulama ve Token Mantığı

### Neden iki katman?
JWT sunucuda saklanmaz. Bu yüzden **çıkış yapılsa bile süresi dolana kadar geçerlidir** ve çalınırsa o süre boyunca kullanılabilir.
Riski azaltmak için token ömrü çok kısa tutulur (**5 dk**). Kullanıcının her 5 dakikada bir sayfadan atılmaması için de *görüntüleme* ile *işlem yapma* ayrılmıştır.

| Katman | Ne sağlar? | Nasıl alınır? | Ömür | Saklandığı yer |
|---|---|---|---|---|
| **Oturum** | Panel sayfalarını **görüntüleme** | Giriş formu | 8 saat (kaydırmalı) | `ElektronikSatis.Oturum` cookie (HttpOnly, şifreli) |
| **Token (JWT)** | Kaydet / sil / aktif-pasif / durum değiştir gibi **işlemler** | Üst bardaki **Token al** butonu | 5 dk (`Jwt:SureDakika`) | `ElektronikSatis.Token` cookie (HttpOnly) |
| **API token** | `/api/*` uç noktaları | `POST /api/auth/...` | 5 dk | İstemci saklar, `Authorization: Bearer` ile gönderir |

### Akış

```mermaid
sequenceDiagram
    actor K as Kullanıcı
    participant P as Panel (MVC)
    participant F as TokenGerekliFilter
    participant A as AuthService
    K->>P: Giriş (isim, soyisim, sifre)
    P->>A: Şifre (PBKDF2) + AktifMi kontrolü
    A-->>P: Başarılı
    P-->>K: Oturum cookie'si · "Hoş geldiniz" toast · token YOK
    K->>P: "Token al"
    P->>A: Hesap hâlâ aktif mi? → JWT üret (HS256, 5 dk)
    P-->>K: Token cookie'si · sayaç 05:00'ten başlar
    K->>P: İşlem (ör. aktif/pasif)
    P->>F: İmza · süre · issuer · audience · aynı kullanıcı mı?
    alt Token geçerli
        F-->>K: İşlem yapılır → başarı toast
    else Token yok / süresi dolmuş / geçersiz
        F-->>K: 401 + hata toast (sayfadan atılmaz)
    end
```

### Token yokken veya süresi dolduğunda ne olur?

| Durum | AJAX işlemi (aktif/pasif, sil, hızlı durum) | Normal form (ürün kaydet, sipariş kaydet) | Sayfa görüntüleme |
|---|---|---|---|
| Token hiç alınmadı | `401` + *"Bu işlem için token gerekli…"* | Aynı sayfaya döner + hata toast | ✅ Serbest |
| Süresi doldu | `401` + *"Token süresi doldu! İşlem yapılmadı…"* | Aynı sayfaya döner + hata toast | ✅ Serbest |
| İmza bozuk / kurcalanmış | `401` + *"Token geçersiz…"* | Aynı sayfaya döner + hata toast | ✅ Serbest |
| Başka kullanıcının token'ı | `401` + *"Token başka bir kullanıcıya ait…"* | Aynı sayfaya döner + hata toast | ✅ Serbest |
| Oturum (8 saat) bitti | `401` → giriş sayfasına yönlendirme | Giriş sayfası | Giriş sayfası |

>[!WARNING]
> Süresi dolmuş token ile gönderilen normal formlarda girilen veriler kaybolur. Uzun formlardan önce sayaca göz atın.

- Süre dolduğu an üst bardaki gösterge kırmızıya döner ve bir kez *"Token süresi doldu"* hatası gösterilir.
- **Token al / Yenile** sayacı sıfırlar (05:00), işlemler kaldığı yerden devam eder. Şifre tekrar sorulmaz, ancak hesabın hâlâ aktif olduğu veritabanından kontrol edilir. Pasif yapılmış bir kullanıcı token alamaz ve oturumu kapatılır.
- Doğrulamada `ClockSkew = 0` kullanılır: 5 dakika tam 5 dakikadır, ek tolerans yoktur.

### Token içeriği (claim'ler)

| Claim | Örnek | Açıklama |
|---|---|---|
| `sub`, `nameidentifier` | `1` | Kullanıcı Id'si |
| `name`, `givenname`, `surname` | `Ahmet Yılmaz` | Ad soyad |
| `role` | `Yonetici` / `Admin` | `[Authorize(Roles = …)]` buna bakar |
| `kullanici_turu` | `Yonetici` / `Admin` | Uygulamaya özel; token–oturum eşleşmesinde kullanılır |
| `emailaddress` | `ahmet.yilmaz@…` | Yalnızca yöneticilerde |
| `jti` | GUID | Her token'a özel kimlik |
| `nbf`, `exp` | Unix zamanı | Geçerlilik aralığı |
| `iss`, `aud` | `ElektronikSatis`, `ElektronikSatis.Panel` | Doğrulanır |

Token **şifreli değil, imzalıdır**: içeriğini herkes okuyabilir, bu yüzden içinde şifre veya hash bulunmaz.

### Ayarlar (`appsettings.json`)

```json
"Jwt": {
  "Issuer": "ElektronikSatis",
  "Audience": "ElektronikSatis.Panel",
  "SecretKey": "DEGISTIRIN-...-En-Az-32-Karakter!",
  "SureDakika": 5
}
```

| Ayar | Etkisi |
|---|---|
| `SureDakika` | Token ömrü. Panel sayacı ve "Toplam" süre bu değerden otomatik hesaplanır |
| `SecretKey` | HMAC-SHA256 imza anahtarı, **en az 32 byte** (kısaysa uygulama açılmaz). Bu anahtarı bilen istediği rolde token üretebilir; üretimde ortam değişkeni / User Secrets ile verin |
| `Issuer` / `Audience` | Token'ı kimin, hangi uygulama için ürettiğini belirtir; doğrulamada eşleşmezse 401 |

Oturum süresi (8 saat) `Infrastructure/WebServiceExtensions.cs` içindeki `AddCookie` ayarındadır.

### Swagger ile token kullanımı
1. `POST /api/auth/yonetici-giris` → **Try it out** → `{"isim":"Ahmet","soyisim":"Yılmaz","sifre":"Yonetici123!"}` → **Execute**
2. Cevaptaki `veri.token` değerini kopyalayın
3. Sağ üstteki **Authorize** → değeri yapıştırın (`Bearer ` öneki yazmadan) → **Authorize**
4. Kontrol: `GET /api/dashboard/ben` → 200 ve adınız görünmeli
5. 5 dakika sonra 401 alırsınız → 1. adımı tekrarlayın

| Kod | Anlamı |
|---|---|
| `401 Unauthorized` | Kim olduğunu bilmiyorum: token yok, geçersiz veya süresi dolmuş |
| `403 Forbidden` | Kim olduğunu biliyorum ama rolün yetmiyor (ör. Yönetici → `/api/yoneticiler`) |
| `422 Unprocessable Entity` | İş kuralı ihlali (ör. pasif hesap, kilitli sipariş) |

### Yetki haritası

| Bölüm | Token'sız | Yönetici | Admin |
|---|---|---|---|
| Siparişler | Sipariş verme, takip | Listeleme, detay, durum, kalem düzenleme | Yönetici ile aynı |
| Ürünler / Kategoriler | Aktif olanları görme | Tam yönetim | Yönetici ile aynı |
| Müşteriler, Dashboard | 401 | Tam erişim | Yönetici ile aynı |
| Yöneticiler | 401 | **403** | Tam yönetim |

---

## 🔔 Toastr Bildirim Sistemi

Uygulamadaki **her** kullanıcı geri bildirimi Toastr ile gösterilir. Bildirimler üç yoldan gelir:

```mermaid
flowchart LR
    S["Servis → Sonuc (Basari/Bilgi/Uyari/Hata)"] --> C{Controller}
    C -- "Form / sayfa (PRG)" --> T["this.Bildir(sonuc) → TempData['Bildirimler']"] --> V["_Scriptler.cshtml → ES.bildir(...)"]
    C -- AJAX --> J["this.BildirimJson(sonuc) → {basarili, tur, mesaj}"] --> JS["site.js → ES.sonucBildir(c)"]
    JS2["Yalnızca istemci (token sayacı, tema)"] --> B["ES.bildir(tur, mesaj, baslik)"]
```

| Yol | Kullanım | Örnek |
|---|---|---|
| **TempData (PRG)** | Form gönderip yönlendirme sonrası | `this.Basari("Ürün eklendi.")`, `this.Bildir(sonuc)` |
| **AJAX JSON** | Aktif/pasif, silme, hızlı durum, token al | `return this.BildirimJson(sonuc, new { aktif = ... });` |
| **İstemci** | Sunucuya gitmeyen olaylar | `ES.bildir("error", "Token süresi doldu", "Token")` |
| **Sayfa yenileme sonrası** | Mesajın yenilemeden sonra da görünmesi | `ES.sonrakiSayfadaBildir(...)` (sessionStorage) |

**Tür eşleşmesi:**

| `Sonuc.Tur` | Toastr | Renk | API cevabı |
|---|---|---|---|
| `Basari` | `success` | Yeşil | `200` / `201` |
| `Bilgi` | `info` | Koyu turkuaz | `200` |
| `Uyari` | `warning` | Turuncu | `422` |
| `Hata` | `error` | Kırmızı | `400` (`Bulunamadi` ise `404`) |

**Ayarlar** (`wwwroot/js/site.js` → `toastr.options`):

| Ayar | Değer | Açıklama |
|---|---|---|
| `positionClass` | `toast-top-right` | Sağ üst; menünün altında kalacak şekilde CSS ile 84 px aşağıda (mobilde tam genişlik) |
| `timeOut` / `extendedTimeOut` | 4000 / 1500 ms | Görünme süresi / üzerine gelince ek süre |
| `progressBar` | `true` | Kalan süre çubuğu |
| `closeButton` | `true` | Kapatma düğmesi |
| `newestOnTop` | `true` | Yeni bildirim üstte |
| `preventDuplicates` | `true` | Aynı mesaj üst üste gösterilmez |

Görünüm (köşe yuvarlaklığı, gölge, renkler) `wwwroot/css/site.css` içindeki **Toastr** bölümündedir.

---

## 🎨 Tema: Turkuaz Palet ve Gece Modu

- Tüm renkler `site.css` başındaki **CSS değişkenlerinden** gelir (`--es-primary`, `--es-surface`, `--es-ok-bg` …). Paleti değiştirmek için yalnızca `:root` bloğunu düzenlemek yeterlidir.
- Gece modu Bootstrap 5.3'ün `data-bs-theme="dark"` özelliği ile çalışır; aynı değişkenler `[data-bs-theme="dark"]` bloğunda yeniden tanımlanır.
- Seçim `localStorage` (`es-tema`) içinde saklanır. Seçim yoksa işletim sisteminin teması izlenir.
- Tema, `_Kaynaklar.cshtml` içindeki küçük bir betikle **sayfa çizilmeden önce** uygulanır; bu yüzden yüklenirken beyaz parlama olmaz.
- Tema değiştiğinde `es:tema` olayı tetiklenir; Dashboard grafikleri bu olayı dinleyip renklerini günceller.

---

## 🖼 Ürün Görselleri

- Demo ürünlerinin görselleri `wwwroot/img/urunler/*.svg` altındadır. Telif sorunu olmaması için gerçek fotoğraf yerine **her ürüne özel çizimler** kullanılır (telefon, laptop, tablet, kulaklık, saat, konsol, TV, aksesuar şablonları; marka renkleriyle).
- Görseller yeniden üretilebilir: `python tools/urun-gorselleri/uret.py`
- Ürün adı → dosya eşleşmesi `Business/Seed/UrunGorselleri.cs` içindedir. Yeni kurulumda tohumlama sırasında, mevcut veritabanında ise açılışta **görseli boş olan** demo ürünlerine otomatik atanır (yüklenen görsellere dokunulmaz).
- Panelden yüklenen görseller `wwwroot/uploads/` altına rastgele adla kaydedilir (jpg/png/webp, en fazla 2 MB) ve git'e eklenmez.

---

## 🏗 Mimari

```
ElektronikSatis.slnx
├── src
│   ├── ElektronikSatis.Entities     → Varlıklar (POCO), arayüzler, sabitler (bağımlılık yok)
│   ├── ElektronikSatis.DataAccess   → DbContext, Fluent API, Generic Repository, Unit of Work, Migrations
│   ├── ElektronikSatis.Business     → Servisler, DTO'lar, Sonuc<T>, JWT & PBKDF2, seed verisi
│   └── ElektronikSatis.Web          → MVC (Mağaza + Panel Area), Web API, Swagger, arayüz
├── tools/urun-gorselleri            → Ürün SVG üreticisi
└── docs/screenshots                 → README görselleri
```

```mermaid
flowchart LR
    UI[MVC Views<br/>Mağaza + Panel] --> MVC[MVC Controllers]
    Client[Swagger / Harici İstemci] --> API[API Controllers]
    MVC --> S[Business Servisleri]
    API --> S
    S --> UOW[Unit of Work / Repository]
    UOW --> DB[(SQL Server<br/>ElektronikDB)]
```

Bağımlılık yönü: `Web → Business → DataAccess → Entities`. Üst katman alttakine yalnızca arayüzler üzerinden bağlıdır.

| Prensip | Uygulama |
|---|---|
| **S**ingle Responsibility | Her servis tek alanı yönetir (`SiparisService`, `UrunService`…); hashleme, token, sepet, görsel yükleme ayrı sınıflarda |
| **O**pen / Closed | `ApplyConfigurationsFromAssembly`: yeni tablo yapılandırması mevcut kodu değiştirmeden eklenir |
| **L**iskov | Tüm varlıklar `BaseEntity` / `IEntity` sözleşmesine uyar, generic repository ile çalışır |
| **I**nterface Segregation | Küçük, odaklı arayüzler (`IAuthService`, `ISiparisService`, `ITokenService`…) |
| **D**ependency Inversion | Katmanlar soyutlamalara bağlı; tüm bağımlılıklar DI ile enjekte edilir |

Diğer: **PRG deseni** + TempData ile Toastr, exception yerine `Sonuc<T>` ile iş kuralı dönüşü, `Select` projeksiyonuyla N+1'siz sorgular, `AsNoTracking`, transaction + retry stratejisi.

---

## 📁 Dosya Rehberi

<details open>
<summary><b>Kök dizin</b></summary>

| Dosya / Klasör | Ne işe yarar? |
|---|---|
| `ElektronikSatis.slnx` | Çözüm dosyası; dört projeyi bir arada açar |
| `README.md` | Bu doküman |
| `calude.md` | Projenin ilk gereksinim / şartname dosyası |
| `.gitignore` | `bin/`, `obj/`, kullanıcı yüklemeleri (`wwwroot/uploads/`) gibi dosyaları dışarıda tutar |
| `docs/screenshots/` | README'deki ekran görüntüleri |
| `tools/urun-gorselleri/uret.py` | 25 demo ürün görselini (SVG) üreten betik |
</details>

<details>
<summary><b>ElektronikSatis.Entities</b>: veri modeli</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Abstract/IEntity.cs` | Her varlığın `Id` sözleşmesi |
| `Abstract/BaseEntity.cs` | `IEntity`'yi uygulayan ortak taban sınıf |
| `Abstract/IAktifPasif.cs` | `AktifMi` alanı olan varlıklar için ortak arayüz (aktif/pasif işlemleri tek tip) |
| `Concrete/Rol.cs` | Roller tablosu (Admin, Yonetici) |
| `Concrete/Yonetici.cs` | Yöneticiler: ad, soyad, e-posta, şifre hash, `AktifMi` |
| `Concrete/Admin.cs` | Adminler: kullanıcı adı ile giriş |
| `Concrete/Kategori.cs` | Ürün kategorileri |
| `Concrete/Urun.cs` | Ürünler: fiyat, stok, marka, model, `GorselUrl` |
| `Concrete/Musteri.cs` | Müşteriler |
| `Concrete/Siparis.cs` | Siparişler: kod, durum, toplam, son düzenleyen yönetici |
| `Concrete/SiparisDetay.cs` | Sipariş kalemleri: ürün, adet, birim fiyat |
| `Enums/SiparisDurumlari.cs` | Beklemede / Hazırlanıyor / Kargoda / Tamamlandı / İptal sabitleri ve görünen adları |
| `Enums/RolAdlari.cs` | Rol adı sabitleri (`[Authorize(Roles = ...)]` için) |
</details>

<details>
<summary><b>ElektronikSatis.DataAccess</b>: veritabanı erişimi</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Context/ElektronikDbContext.cs` | EF Core `DbContext`; tüm tablolar ve yapılandırmaların otomatik yüklenmesi |
| `Configurations/KimlikConfigurations.cs` | Rol / Yönetici / Admin tablo ayarları, benzersiz indeksler, rollerin `HasData` ile tohumlanması |
| `Configurations/KatalogConfigurations.cs` | Kategori / Ürün / Müşteri / Sipariş / Detay tablo ayarları, ilişkiler, silme davranışları |
| `Abstract/IRepository.cs`, `Concrete/EfRepository.cs` | Generic repository: sorgu, ekleme, silme |
| `Abstract/IUnitOfWork.cs`, `Concrete/UnitOfWork.cs` | Tüm repository'leri tek işlemde toplar; `SaveChanges` ve retry uyumlu transaction (`ExecuteInTransactionAsync`) |
| `Migrations/*IlkOlusturma.cs` | İlk migration: tüm tabloları oluşturur |
| `ServiceCollectionExtensions.cs` | `AddDataAccess()`: bağlantı cümlesi, `EnableRetryOnFailure`, DI kayıtları |
</details>

<details>
<summary><b>ElektronikSatis.Business</b>: iş kuralları</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Abstract/IServisler.cs` | Tüm servis arayüzleri (`IAuthService`, `IUrunService`, `ISiparisService`…) |
| `Concrete/AuthService.cs` | Yönetici / Admin girişi (PBKDF2 + `AktifMi`), **token yenileme** (`TokenYenileAsync`) |
| `Concrete/SiparisService.cs` | Sipariş listeleme, oluşturma, durum ve kalem güncelleme; stok düşme / iade, kilit kuralları, benzersiz kod `ES-yyMMdd-XXXXX` |
| `Concrete/UrunService.cs` | Ürün CRUD, filtre / sıralama / sayfalama, aktif/pasif, siparişte kullanılan ürünün silinmesini engelleme |
| `Concrete/KategoriService.cs` | Kategori CRUD; ürünü olan kategori silinemez |
| `Concrete/MusteriService.cs` | Müşteri listeleme / güncelleme / aktif-pasif |
| `Concrete/YoneticiService.cs` | Yönetici hesapları (Admin); kişi kendi hesabını pasif yapamaz |
| `Concrete/DashboardService.cs` | İstatistikler, 14 günlük satış, durum dağılımı, kritik stok |
| `Dtos/*.cs` | Katmanlar arası veri taşıyan sınıflar (giriş, ürün, sipariş, yönetim) |
| `Results/Sonuc.cs` | `Sonuc` / `Sonuc<T>` / `SayfaliListe<T>`: başarı, tür (Toastr rengi) ve mesaj taşır |
| `Security/SifreHasher.cs` | PBKDF2-SHA256 (100.000 iterasyon) hash + sabit zamanlı doğrulama |
| `Security/JwtTokenService.cs` | JWT üretimi (claim'ler, HS256, süre), `JwtAyarlari`, özel claim adları |
| `Seed/VeriTohumlayici.cs` | Boş veritabanına demo verisi (admin, 3 yönetici, 8 kategori, 25 ürün, 8 müşteri, 24 sipariş) |
| `Seed/UrunGorselleri.cs` | Demo ürün adı → SVG görsel eşleşmesi |
| `ServiceCollectionExtensions.cs` | `AddBusiness()`: servis ve JWT ayarı DI kayıtları |
</details>

<details>
<summary><b>ElektronikSatis.Web</b>: altyapı ve başlangıç</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Program.cs` | Uygulama girişi: servis kayıtları, açılışta migration + tohumlama, ara katman (middleware) sırası, rotalar |
| `appsettings.json` | Bağlantı cümlesi, **JWT ayarları**, loglama |
| `Properties/launchSettings.json` | Çalıştırma profilleri (`http` → 5091, `https` → 7082) |
| `Infrastructure/WebServiceExtensions.cs` | MVC, session (sepet), Türkçe kültür, **kimlik doğrulama şemaları** (oturum cookie + JWT Bearer + akıllı yönlendirme), Swagger + Bearer tanımı |
| `Infrastructure/PanelOturum.cs` | **Token mantığının merkezi:** oturum açma/kapama, token cookie yazma/okuma (`JwtCookie`), `TokenGerekliFilter`, `[TokenGerekmez]` |
| `Infrastructure/Yardimcilar.cs` | Toastr yardımcıları (`Bildir`, `Basari`, `Hata`, `BildirimJson`…), kullanıcı claim yardımcıları, para / tarih biçimleme, kategori ikon/renkleri |
| `Models/ViewModels.cs` | Sayfa modelleri (ana sayfa, mağaza, sepet, giriş, token sayfası…) |
| `Services/SepetService.cs` | Session tabanlı sepet |
| `Services/GorselYukleyici.cs` | Ürün görseli yükleme: uzantı, 2 MB sınırı, rastgele ad |
</details>

<details>
<summary><b>ElektronikSatis.Web</b>: controller'lar</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Controllers/HomeController.cs` | Ana sayfa, hata sayfası |
| `Controllers/MagazaController.cs` | Ürün listesi (filtre / arama / sıralama), ürün detayı |
| `Controllers/SepetController.cs` | Sepete ekle / güncelle / sil, ödeme, sipariş tamamlama |
| `Controllers/SiparisTakipController.cs` | Kod + e-posta ile sipariş takibi |
| `Areas/Panel/Controllers/PanelControllerBase.cs` | Panelin tabanı: `[Authorize]` (oturum), antiforgery, **TokenGerekliFilter** |
| `Areas/Panel/Controllers/HesapController.cs` | Giriş (oturum açar, token vermez), çıkış, erişim engellendi |
| `Areas/Panel/Controllers/TokenController.cs` | Token & Oturum sayfası, **Token al** (`POST /Panel/Token/Al`), canlı API denemesi |
| `Areas/Panel/Controllers/DashboardController.cs` | İstatistik ekranı |
| `Areas/Panel/Controllers/SiparislerController.cs` | Sipariş listesi, detay, hızlı durum değişimi |
| `Areas/Panel/Controllers/UrunlerController.cs` | Ürün CRUD, görsel yükleme, aktif/pasif |
| `Areas/Panel/Controllers/YonetimControllers.cs` | Kategoriler, Müşteriler, Yöneticiler (yalnızca Admin) |
| `Controllers/Api/ApiControllerBase.cs` | `Sonuc` → HTTP durum kodu çevirisi, `ApiCevap` zarfı |
| `Controllers/Api/AuthApiController.cs` | `/api/auth/*`: token üretimi |
| `Controllers/Api/SiparislerApiController.cs` | `/api/siparisler/*` |
| `Controllers/Api/KatalogApiControllers.cs` | `/api/urunler`, `/api/kategoriler`, `/api/musteriler` |
| `Controllers/Api/YonetimApiControllers.cs` | `/api/yoneticiler` (Admin), `/api/dashboard` |

> API sınıfları `…ApiController` adını taşır. Böylece panelin aynı adlı controller'larıyla adres üretiminde çakışma olmaz; URL'ler `[Route]` ile sabittir.
</details>

<details>
<summary><b>ElektronikSatis.Web</b>: görünümler ve istemci</summary>

| Dosya | Ne işe yarar? |
|---|---|
| `Views/Shared/_Kaynaklar.cshtml` | Ortak `<head>`: font, Bootstrap, ikonlar, Toastr CSS, **tema ön-yükleme betiği** |
| `Views/Shared/_Scriptler.cshtml` | jQuery, Bootstrap, Toastr, `site.js` + TempData bildirimlerinin gösterimi |
| `Views/Shared/_Layout.cshtml` | Mağaza düzeni: menü, sepet, tema düğmesi, footer |
| `Views/Shared/_UrunKart.cshtml` | Ürün kartı |
| `Views/Shared/_UrunGorsel.cshtml` | Ürün görseli; görsel yoksa kategoriye göre ikonlu yedek |
| `Views/Shared/_Sayfalama.cshtml` | Sayfalama bileşeni |
| `Views/Home`, `Magaza`, `Sepet`, `SiparisTakip` | Mağaza sayfaları |
| `Areas/Panel/Views/Shared/_PanelLayout.cshtml` | Panel düzeni: kenar menü, **token göstergesi**, tema düğmesi, kullanıcı menüsü |
| `Areas/Panel/Views/Hesap/Giris.cshtml` | Yönetici / Admin giriş ekranı |
| `Areas/Panel/Views/Token/Index.cshtml` | Token & Oturum sayfası |
| `Areas/Panel/Views/…` | Dashboard, Siparişler, Ürünler, Kategoriler, Müşteriler, Yöneticiler |
| `wwwroot/css/site.css` | Tasarım sistemi: renk değişkenleri, **gece modu**, butonlar, kartlar, Toastr görünümü, mağaza stilleri, animasyonlar |
| `wwwroot/css/panel.css` | Panel stilleri: kenar menü, üst bar, tablolar, **token göstergesi** |
| `wwwroot/js/site.js` | Toastr ayarları, antiforgery'li AJAX (`ES.post`), sepet, aktif/pasif, silme onayı, **token sayacı**, **tema değiştirme**, görünür olunca animasyon |
| `wwwroot/img/urunler/` | Demo ürün görselleri (SVG) |
| `wwwroot/favicon.svg` | Site simgesi |
</details>

---

## 🗄 Veritabanı

`ElektronikDB` (`.\SQLEXPRESS`), EF Core **Code-First Migration** ile oluşturulur. Uygulama açılırken bekleyen migration'lar otomatik uygulanır.

```mermaid
erDiagram
    Roller ||--o{ Yoneticiler : "RolId"
    Roller ||--o{ Adminler : "RolId"
    Kategoriler ||--o{ Urunler : "KategoriId"
    Musteriler ||--o{ Siparisler : "MusteriId"
    Yoneticiler |o--o{ Siparisler : "DuzenleyenYoneticiId"
    Siparisler ||--|{ SiparisDetaylari : "SiparisId"
    Urunler ||--o{ SiparisDetaylari : "UrunId"
```

Benzersiz indeksler: `Yoneticiler.Email`, `Adminler.KullaniciAdi`, `Musteriler.Email`, `Siparisler.SiparisKodu`, `Roller.RolAd`.

---

## 📋 İş Kuralları

| Kural | Açıklama |
|---|---|
| Stok | Sipariş verilince stoktan düşer, kalem adedi değişince fark uygulanır, **iptalde iade edilir** |
| Kilitler | `Kargoda` siparişin kalemleri değiştirilemez; `Tamamlandı` / `İptal` siparişler tamamen kilitlidir |
| Değişiklik yok | Hiçbir şey değişmeden kaydetmek uyarı (`422`) döner |
| Silme | Siparişte geçen ürün ve ürünü olan kategori silinemez; pasif yapılması önerilir |
| Pasif kayıtlar | Pasif ürün mağazada görünmez; pasif müşteri sipariş veremez; pasif yönetici giriş yapamaz ve token alamaz |
| Son düzenleyen | Siparişi düzenleyen yönetici ve tarih kaydedilir (Admin düzenlemelerinde boş kalır) |

---

## 🔌 API Uç Noktaları

| Metot | Yol | Yetki | Açıklama |
|---|---|---|---|
| POST | `/api/auth/yonetici-giris` | Herkes | `{ isim, soyisim, sifre }` → JWT |
| POST | `/api/auth/admin-giris` | Herkes | `{ kullaniciAdi, sifre }` → JWT |
| GET | `/api/siparisler` | Yönetici/Admin | Filtreli + sayfalı sipariş listesi |
| GET | `/api/siparisler/{id}` | Yönetici/Admin | Sipariş detayı |
| PUT | `/api/siparisler/{id}` | Yönetici/Admin | Durum + kalem adetleri |
| PATCH | `/api/siparisler/{id}/durum` | Yönetici/Admin | Yalnızca durum |
| POST | `/api/siparisler` | Herkes | Yeni sipariş |
| GET | `/api/siparisler/takip?kod=&email=` | Herkes | Sipariş takibi |
| GET/POST/PUT/PATCH/DELETE | `/api/urunler`, `/api/kategoriler` | Okuma herkes, yazma Yönetici/Admin | Katalog yönetimi |
| GET/PUT/PATCH | `/api/musteriler` | Yönetici/Admin | Müşteri yönetimi |
| GET/POST/PUT/PATCH | `/api/yoneticiler` | **Admin** | Yönetici hesapları |
| GET | `/api/dashboard`, `/api/dashboard/ben` | Yönetici/Admin | İstatistikler / token sahibi |

Tüm cevaplar aynı zarfla döner:

```json
{ "basarili": true, "mesaj": "Sipariş durumu 'Kargoda' olarak güncellendi.", "veri": { } }
```

<details>
<summary>Örnek: token alıp siparişi kargoya vermek</summary>

```bash
curl -X POST http://localhost:5091/api/auth/yonetici-giris \
  -H "Content-Type: application/json" \
  -d '{"isim":"Ahmet","soyisim":"Yılmaz","sifre":"Yonetici123!"}'

curl -X PATCH http://localhost:5091/api/siparisler/1/durum \
  -H "Authorization: Bearer <TOKEN>" -H "Content-Type: application/json" \
  -d '{"siparisDurumu":"Kargoda"}'
```
</details>

---

## 📸 Ekran Görüntüleri

| Mağaza | Ürün listesi |
|---|---|
| ![](docs/screenshots/magaza-anasayfa.png) | ![](docs/screenshots/magaza-urunler.png) |
| **Ürün detayı** | **Panel girişi** |
| ![](docs/screenshots/magaza-urun-detay.png) | ![](docs/screenshots/panel-giris.png) |
| **Siparişler** | **Sipariş detayı / düzenleme** |
| ![](docs/screenshots/panel-siparisler.png) | ![](docs/screenshots/panel-siparis-detay.png) |
| **Ürün yönetimi** | **Swagger** |
| ![](docs/screenshots/panel-urunler.png) | ![](docs/screenshots/swagger.png) |
| **Kategoriler** | **Token & Oturum (JWT anatomisi, canlı sayaç)** |
| ![](docs/screenshots/panel-kategoriler.png) | ![](docs/screenshots/panel-token.png) |
| **Gece modu · Panel** | **Gece modu · Mağaza** |
| ![](docs/screenshots/panel-dashboard-gece.png) | ![](docs/screenshots/magaza-anasayfa-gece.png) |

<p align="center">
  <img src="docs/screenshots/mobil-anasayfa.png" width="260" alt="Mobil mağaza" />
  &nbsp;&nbsp;
  <img src="docs/screenshots/mobil-siparisler.png" width="260" alt="Mobil panel" />
</p>

---

## 🔒 Güvenlik

- Şifreler **PBKDF2-SHA256** (100.000 iterasyon, rastgele salt) ile hashlenir; karşılaştırma sabit zamanlıdır.
- Panel **oturumu** (8 saat) ile işlem **token'ı** (JWT, 5 dk) ayrıdır. `TokenGerekliFilter` her değiştirici istekte JWT'nin imzasını, süresini, issuer/audience'ını ve **oturumdaki kullanıcıya ait olduğunu** doğrular.
- Token ve oturum **HttpOnly + SameSite=Strict** cookie'lerde tutulur (JavaScript okuyamaz). Token sayfası imzayı maskeler ve tarayıcıya hiç göndermez.
- API yalnızca `Authorization: Bearer` header'ını kabul eder. Cookie'ler `/api` isteklerinde okunmaz, bu yüzden API CSRF'e kapalıdır.
- Tüm MVC POST işlemlerinde **antiforgery** doğrulaması yapılır (AJAX'ta `RequestVerificationToken` header'ı).
- Rol tabanlı yetkilendirme (`Admin`, `Yonetici`); yönetici kendi hesabını pasif yapamaz.
- Görsel yüklemede uzantı ve boyut (2 MB) kontrolü, rastgele dosya adı.
- Üretimde `Jwt:SecretKey` **mutlaka** değiştirilmeli ve kaynak koddan çıkarılmalıdır (User Secrets / ortam değişkeni).

---

## 🛠 Sorun Giderme

| Belirti | Çözüm |
|---|---|
| Panelde bir işlem "token gerekli" hatası veriyor | Üst bardaki **Token al** butonuna basın; sayaç 05:00'ten başlar |
| İşlemler bir süre sonra "token süresi doldu" diyor | Normal: token 5 dk geçerlidir. **Yenile** ile yeni token alın (süreyi `Jwt:SureDakika` ile değiştirebilirsiniz) |
| Swagger'da 401 | Token'ın süresi dolmuş olabilir; yeniden giriş yapıp **Authorize**'a yeni token'ı girin |
| Swagger'da 403 | Rol yetmiyor; `/api/yoneticiler` için Admin token'ı gerekir |
| Uygulama açılırken SQL bağlantı hatası | SQL Server Express servisinin çalıştığını ve `appsettings.json` içindeki `.\SQLEXPRESS` adının doğru olduğunu kontrol edin |
| "Jwt:SecretKey en az 32 byte olmalıdır" | `SecretKey` değerini uzatın |
| Demo verilerini sıfırlamak | `dotnet ef database drop -f …` (bkz. [Hızlı Başlangıç](#-hızlı-başlangıç)); bir sonraki açılışta yeniden oluşur |
| Port 5091 dolu | Çalışan eski örneği kapatın veya `launchSettings.json` içindeki portu değiştirin |

---

**Veysel KUŞ**
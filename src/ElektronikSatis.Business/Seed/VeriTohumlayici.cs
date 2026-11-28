using ElektronikSatis.Business.Security;
using ElektronikSatis.DataAccess.Context;
using ElektronikSatis.Entities.Concrete;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ElektronikSatis.Business.Seed;

/// <summary>
/// Veritabanı boşsa demo verilerini (admin, yöneticiler, kategoriler, ürünler, müşteriler, siparişler) ekler.
/// Roller migration ile (HasData) oluşturulur.
/// </summary>
public class VeriTohumlayici(ElektronikDbContext db, ISifreHasher hasher, ILogger<VeriTohumlayici> logger)
{
    public async Task TohumlaAsync(CancellationToken ct = default)
    {
        if (await db.Adminler.AnyAsync(ct) || await db.Urunler.AnyAsync(ct))
        {
            await EksikGorselleriTamamlaAsync(ct);
            return;
        }

        logger.LogInformation("Demo verileri ekleniyor...");
        var adminRol = await db.Roller.FirstAsync(r => r.RolAd == RolAdlari.Admin, ct);
        var yoneticiRol = await db.Roller.FirstAsync(r => r.RolAd == RolAdlari.Yonetici, ct);

        db.Adminler.Add(new Admin
        {
            RolId = adminRol.Id, Ad = "Sistem", Soyad = "Admin", KullaniciAdi = "admin",
            SifreHash = hasher.Hashle("Admin123!"), AktifMi = true
        });

        var yoneticiler = new List<Yonetici>
        {
            new() { RolId = yoneticiRol.Id, Ad = "Ahmet", Soyad = "Yılmaz", Email = "ahmet.yilmaz@elektronik.com", SifreHash = hasher.Hashle("Yonetici123!"), AktifMi = true, OlusturulmaTarihi = DateTime.Now.AddMonths(-6) },
            new() { RolId = yoneticiRol.Id, Ad = "Zeynep", Soyad = "Kaya", Email = "zeynep.kaya@elektronik.com", SifreHash = hasher.Hashle("Yonetici123!"), AktifMi = true, OlusturulmaTarihi = DateTime.Now.AddMonths(-3) },
            new() { RolId = yoneticiRol.Id, Ad = "Mehmet", Soyad = "Demir", Email = "mehmet.demir@elektronik.com", SifreHash = hasher.Hashle("Yonetici123!"), AktifMi = false, OlusturulmaTarihi = DateTime.Now.AddMonths(-8) }
        };
        db.Yoneticiler.AddRange(yoneticiler);

        var k = new Dictionary<string, Kategori>
        {
            ["tel"] = new() { KategoriAd = "Akıllı Telefonlar", Aciklama = "En yeni amiral gemisi ve orta segment telefonlar" },
            ["pc"] = new() { KategoriAd = "Dizüstü Bilgisayarlar", Aciklama = "İş, oyun ve günlük kullanım için laptoplar" },
            ["tab"] = new() { KategoriAd = "Tabletler", Aciklama = "Üretkenlik ve eğlence için tabletler" },
            ["ses"] = new() { KategoriAd = "Kulaklık & Ses", Aciklama = "Kablosuz kulaklıklar, hoparlörler ve ses sistemleri" },
            ["saat"] = new() { KategoriAd = "Akıllı Saatler", Aciklama = "Sağlık ve fitness takibi yapan giyilebilirler" },
            ["oyun"] = new() { KategoriAd = "Oyun & Konsol", Aciklama = "Konsollar, oyun aksesuarları ve ekipmanları" },
            ["tv"] = new() { KategoriAd = "Televizyon & Monitör", Aciklama = "4K / OLED televizyonlar ve monitörler" },
            ["aks"] = new() { KategoriAd = "Aksesuarlar", Aciklama = "Şarj cihazları, kablolar ve depolama ürünleri" }
        };
        db.Kategoriler.AddRange(k.Values);

        Urun U(string kat, string ad, string marka, string model, double fiyat, int stok, string aciklama, int gunOnce) => new()
        {
            Kategori = k[kat], UrunAd = ad, Marka = marka, Model = model, Fiyat = fiyat, StokAdedi = stok,
            Aciklama = aciklama, AktifMi = true, EklenmeTarihi = DateTime.Now.AddDays(-gunOnce),
            GorselUrl = UrunGorselleri.Bul(ad)
        };

        var urunler = new List<Urun>
        {
            U("tel", "iPhone 16 Pro 256 GB", "Apple", "A3293", 84_999, 18, "A18 Pro çip, 6.3\" Super Retina XDR ekran, titanyum kasa ve 48 MP Fusion kamera sistemi.", 40),
            U("tel", "Galaxy S25 Ultra 512 GB", "Samsung", "SM-S938B", 79_999, 12, "Snapdragon 8 Elite, 200 MP kamera, entegre S Pen ve Galaxy AI özellikleri.", 35),
            U("tel", "Pixel 9 Pro 128 GB", "Google", "GP4BC", 54_999, 4, "Tensor G4 işlemci, 7 yıl güncelleme desteği ve gelişmiş yapay zekâ fotoğrafçılığı.", 28),
            U("tel", "Xiaomi 15 256 GB", "Xiaomi", "24129PN74G", 39_999, 25, "Leica optikli kamera, 90 W hızlı şarj ve kompakt tasarım.", 12),
            U("pc", "MacBook Air 13\" M3", "Apple", "MRXN3TU/A", 49_999, 9, "M3 çip, 16 GB birleşik bellek, 18 saate kadar pil ömrü ve fansız sessiz tasarım.", 60),
            U("pc", "ThinkPad X1 Carbon Gen 12", "Lenovo", "21KC", 89_999, 3, "Intel Core Ultra 7, 32 GB RAM, 14\" 2.8K OLED ekran, iş sınıfı dayanıklılık.", 45),
            U("pc", "ROG Strix G16", "ASUS", "G614JV", 64_999, 7, "Intel Core i9, RTX 4060, 165 Hz ekran ile yüksek performanslı oyun bilgisayarı.", 20),
            U("pc", "XPS 14", "Dell", "9440", 72_499, 5, "InfinityEdge OLED ekran, Core Ultra işlemci ve CNC alüminyum gövde.", 15),
            U("tab", "iPad Air 11\" M2", "Apple", "MUWD3TU/A", 27_999, 14, "M2 çip, Liquid Retina ekran ve Apple Pencil Pro desteği.", 50),
            U("tab", "Galaxy Tab S10+", "Samsung", "SM-X820", 42_999, 6, "12.4\" Dynamic AMOLED 2X ekran, kutudan S Pen ve IP68 dayanıklılık.", 18),
            U("ses", "AirPods Pro 2 (USB-C)", "Apple", "MTJV3TU/A", 9_499, 40, "Aktif gürültü engelleme, uyarlanabilir ses ve kişiselleştirilmiş uzamsal ses.", 70),
            U("ses", "WH-1000XM5", "Sony", "WH1000XM5B", 12_999, 2, "Sektör lideri gürültü engelleme, 30 saat pil ve çok noktalı bağlantı.", 55),
            U("ses", "Charge 5 Bluetooth Hoparlör", "JBL", "JBLCHARGE5", 5_299, 30, "IP67 su geçirmezlik, 20 saat çalma süresi ve PartyBoost desteği.", 30),
            U("ses", "QuietComfort Ultra Earbuds", "Bose", "882826", 10_999, 11, "Immersive Audio, CustomTune teknolojisi ve üstün konfor.", 10),
            U("saat", "Apple Watch Series 10", "Apple", "MWWE3", 17_999, 16, "En ince Apple Watch, geniş ekran, uyku apnesi bildirimi.", 25),
            U("saat", "Galaxy Watch 7", "Samsung", "SM-L310", 9_999, 21, "BioActive sensör, enerji skoru ve gelişmiş uyku koçu.", 22),
            U("saat", "Fenix 8 AMOLED", "Garmin", "010-02904", 34_999, 1, "Dayanıklı multisport GPS saat, dahili el feneri ve 16 güne kadar pil.", 8),
            U("oyun", "PlayStation 5 Slim", "Sony", "CFI-2016", 24_999, 10, "Ultra yüksek hızlı SSD, DualSense kablosuz kontrolcü ve 4K oyun deneyimi.", 90),
            U("oyun", "Xbox Series X", "Microsoft", "RRT-00010", 22_999, 4, "12 teraflop işlem gücü, 1 TB SSD ve Game Pass uyumluluğu.", 80),
            U("oyun", "Nintendo Switch OLED", "Nintendo", "HEG-001", 13_499, 13, "7\" OLED ekran, geliştirilmiş hoparlörler ve 64 GB dahili hafıza.", 65),
            U("tv", "OLED evo C4 55\"", "LG", "OLED55C46LA", 64_999, 5, "α9 Gen7 AI işlemci, 144 Hz, Dolby Vision ve webOS.", 33),
            U("tv", "Odyssey G7 32\" Monitör", "Samsung", "LS32BG700", 18_499, 8, "4K UHD, 144 Hz, 1 ms tepki süresi ve HDR400.", 26),
            U("aks", "MagSafe Şarj Aleti 25 W", "Apple", "MX6X3", 1_899, 60, "Qi2 uyumlu manyetik hızlı kablosuz şarj.", 14),
            U("aks", "Samsung T7 Shield 2 TB SSD", "Samsung", "MU-PE2T0S", 6_499, 22, "1.050 MB/s aktarım hızı, IP65 toz ve su dayanıklılığı.", 5),
            U("aks", "Anker 737 Powerbank 24.000 mAh", "Anker", "A1289", 4_299, 0, "140 W çift yönlü hızlı şarj, akıllı dijital ekran.", 3)
        };
        db.Urunler.AddRange(urunler);

        var musteriler = new List<Musteri>
        {
            new() { Ad = "Ayşe", Soyad = "Çelik", Email = "ayse.celik@example.com", Telefon = "0532 111 22 33", Adres = "Kadıköy, İstanbul" },
            new() { Ad = "Burak", Soyad = "Şahin", Email = "burak.sahin@example.com", Telefon = "0533 222 33 44", Adres = "Çankaya, Ankara" },
            new() { Ad = "Can", Soyad = "Öztürk", Email = "can.ozturk@example.com", Telefon = "0534 333 44 55", Adres = "Karşıyaka, İzmir" },
            new() { Ad = "Deniz", Soyad = "Arslan", Email = "deniz.arslan@example.com", Telefon = "0535 444 55 66", Adres = "Nilüfer, Bursa" },
            new() { Ad = "Elif", Soyad = "Aydın", Email = "elif.aydin@example.com", Telefon = "0536 555 66 77", Adres = "Muratpaşa, Antalya" },
            new() { Ad = "Furkan", Soyad = "Koç", Email = "furkan.koc@example.com", Telefon = "0537 666 77 88", Adres = "Selçuklu, Konya" },
            new() { Ad = "Gizem", Soyad = "Kurt", Email = "gizem.kurt@example.com", Telefon = "0538 777 88 99", Adres = "Atakum, Samsun" },
            new() { Ad = "Hakan", Soyad = "Polat", Email = "hakan.polat@example.com", Telefon = "0539 888 99 00", Adres = "Tepebaşı, Eskişehir", AktifMi = false }
        };
        db.Musteriler.AddRange(musteriler);

        await db.SaveChangesAsync(ct);

        // Son 14 güne yayılmış demo siparişleri
        var rastgele = new Random(42);
        string[] durumlar =
        [
            SiparisDurumlari.Beklemede, SiparisDurumlari.Beklemede, SiparisDurumlari.Beklemede,
            SiparisDurumlari.Hazirlaniyor, SiparisDurumlari.Hazirlaniyor, SiparisDurumlari.Kargoda,
            SiparisDurumlari.Tamamlandi, SiparisDurumlari.Tamamlandi, SiparisDurumlari.Tamamlandi, SiparisDurumlari.Iptal
        ];
        var satistaki = urunler.Where(u => u.StokAdedi > 0).ToList();
        var aktifMusteriler = musteriler.Where(m => m.AktifMi).ToList();

        for (var i = 0; i < 24; i++)
        {
            var tarih = DateTime.Today.AddDays(-rastgele.Next(0, 14)).AddHours(rastgele.Next(9, 23)).AddMinutes(rastgele.Next(60));
            var durum = durumlar[rastgele.Next(durumlar.Length)];
            var duzenleyen = durum == SiparisDurumlari.Beklemede ? null : yoneticiler[rastgele.Next(2)];

            var siparis = new Siparis
            {
                MusteriId = aktifMusteriler[rastgele.Next(aktifMusteriler.Count)].Id,
                SiparisKodu = $"ES-{tarih:yyMMdd}-{1000 + i}",
                SiparisTarihi = tarih,
                SiparisDurumu = durum,
                DuzenleyenYoneticiId = duzenleyen?.Id,
                GuncellenmeTarihi = duzenleyen is null ? null : tarih.AddHours(rastgele.Next(1, 30))
            };

            foreach (var urun in satistaki.OrderBy(_ => rastgele.Next()).Take(rastgele.Next(1, 4)))
            {
                var adet = rastgele.Next(1, 3);
                siparis.SiparisDetaylari.Add(new SiparisDetay
                {
                    UrunId = urun.Id, Adet = adet, BirimFiyat = urun.Fiyat, AraToplam = urun.Fiyat * adet
                });
            }
            siparis.ToplamTutar = siparis.SiparisDetaylari.Sum(d => d.AraToplam);
            db.Siparisler.Add(siparis);
        }

        await db.SaveChangesAsync(ct);
        logger.LogInformation("Demo verileri eklendi.");
    }

    /// <summary>Mevcut veritabanında görseli olmayan demo ürünlerine görsel atar (kullanıcının yüklediği görsellere dokunmaz).</summary>
    private async Task EksikGorselleriTamamlaAsync(CancellationToken ct)
    {
        var adlar = UrunGorselleri.UrunAdinaGore.Keys.ToList();
        var eksikler = await db.Urunler.Where(u => u.GorselUrl == null && adlar.Contains(u.UrunAd)).ToListAsync(ct);
        if (eksikler.Count == 0) return;

        foreach (var u in eksikler) u.GorselUrl = UrunGorselleri.Bul(u.UrunAd);
        await db.SaveChangesAsync(ct);
        logger.LogInformation("{Adet} demo ürününe görsel atandı.", eksikler.Count);
    }
}

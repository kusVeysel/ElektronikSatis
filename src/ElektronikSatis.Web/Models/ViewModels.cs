using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;

namespace ElektronikSatis.Web.Models;

// ---------------------------------------------------------------- Mağaza

public record AnaSayfaVm(IReadOnlyList<UrunListeDto> OneCikanlar, IReadOnlyList<UrunListeDto> YeniGelenler, IReadOnlyList<KategoriDto> Kategoriler);

public record MagazaVm(
    SayfaliListe<UrunListeDto> Urunler,
    IReadOnlyList<KategoriDto> Kategoriler,
    IReadOnlyList<string> Markalar,
    UrunFiltreDto Filtre);

public record UrunSayfasiVm(UrunDetayDto Urun, IReadOnlyList<UrunListeDto> Benzerler, int SepettekiAdet);

public record SepetSatirVm(UrunDetayDto Urun, int Adet)
{
    public double AraToplam => Urun.Fiyat * Adet;
    public bool StokYetersiz => Adet > Urun.StokAdedi;
}

public class SepetVm
{
    public const double UcretsizKargoLimiti = 2_000;
    public const double KargoUcreti = 89.90;

    public List<SepetSatirVm> Satirlar { get; init; } = [];
    public double AraToplam => Satirlar.Sum(s => s.AraToplam);
    public double Kargo => Satirlar.Count == 0 || AraToplam >= UcretsizKargoLimiti ? 0 : KargoUcreti;
    public int ToplamAdet => Satirlar.Sum(s => s.Adet);
    public bool BosMu => Satirlar.Count == 0;
    public bool StokSorunuVar => Satirlar.Any(s => s.StokYetersiz);
}

public class OdemeVm
{
    public MusteriKaydetDto Musteri { get; set; } = new();
    public SepetVm Sepet { get; set; } = new();
}

public class SiparisTakipVm
{
    public string? Kod { get; set; }
    public string? Email { get; set; }
    public SiparisTakipDto? Sonuc { get; set; }
}

// ---------------------------------------------------------------- Panel

public class GirisVm
{
    public YoneticiGirisDto Yonetici { get; set; } = new();
    public AdminGirisDto Admin { get; set; } = new();
    public string? ReturnUrl { get; set; }
    /// <summary>"yonetici" veya "admin" — hangi sekmenin açık olacağı.</summary>
    public string AktifSekme { get; set; } = "yonetici";
}

public record SiparisListeVm(SayfaliListe<SiparisListeDto> Siparisler, SiparisFiltreDto Filtre, IReadOnlyDictionary<string, int> DurumSayilari);

public record UrunListeVm(SayfaliListe<UrunListeDto> Urunler, UrunFiltreDto Filtre, IReadOnlyList<KategoriDto> Kategoriler);

public class UrunFormVm
{
    public int? Id { get; set; }
    public UrunKaydetDto Urun { get; set; } = new();
    public IFormFile? Gorsel { get; set; }
    public IReadOnlyList<KategoriDto> Kategoriler { get; set; } = [];
    public bool YeniMi => Id is null;
}

public class MusteriFormVm
{
    public int Id { get; set; }
    public MusteriKaydetDto Musteri { get; set; } = new();
}

public record TokenClaimVm(string TamAd, string KisaAd, string Deger, string Aciklama);

public record TokenSayfasiVm(
    string HeaderB64,
    string PayloadB64,
    string ImzaMaskeli,
    string HeaderJson,
    string PayloadJson,
    IReadOnlyList<TokenClaimVm> Claimler,
    DateTime Baslangic,
    DateTime Bitis,
    string Algoritma,
    int ToplamUzunluk);

public record HataVm(int Kod, string Baslik, string Aciklama);

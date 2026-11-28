using System.ComponentModel.DataAnnotations;

namespace ElektronikSatis.Business.Dtos;

// ---------------- Kategori ----------------

public record KategoriDto(int Id, string KategoriAd, string? Aciklama, bool AktifMi, int UrunSayisi);

public class KategoriKaydetDto
{
    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Kategori adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Kategori Adı")]
    public string KategoriAd { get; set; } = string.Empty;

    [StringLength(250, ErrorMessage = "Açıklama en fazla 250 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; } = true;
}

// ---------------- Ürün ----------------

public record UrunListeDto(
    int Id,
    string UrunAd,
    string Marka,
    string? Model,
    double Fiyat,
    int StokAdedi,
    string? GorselUrl,
    bool AktifMi,
    int KategoriId,
    string KategoriAd,
    DateTime EklenmeTarihi);

public record UrunDetayDto(
    int Id,
    string UrunAd,
    string Marka,
    string? Model,
    double Fiyat,
    int StokAdedi,
    string? Aciklama,
    string? GorselUrl,
    bool AktifMi,
    int KategoriId,
    string KategoriAd,
    DateTime EklenmeTarihi);

public class UrunKaydetDto
{
    [Required(ErrorMessage = "Kategori seçiniz.")]
    [Range(1, int.MaxValue, ErrorMessage = "Kategori seçiniz.")]
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    [Required(ErrorMessage = "Ürün adı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "Ürün Adı")]
    public string UrunAd { get; set; } = string.Empty;

    [Required(ErrorMessage = "Marka zorunludur.")]
    [StringLength(100)]
    public string Marka { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Model { get; set; }

    [Range(0.01, 10_000_000, ErrorMessage = "Fiyat 0'dan büyük olmalıdır.")]
    public double Fiyat { get; set; }

    [Range(0, 1_000_000, ErrorMessage = "Stok adedi negatif olamaz.")]
    [Display(Name = "Stok Adedi")]
    public int StokAdedi { get; set; }

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [StringLength(300)]
    [Display(Name = "Görsel URL")]
    public string? GorselUrl { get; set; }

    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; } = true;
}

public class UrunFiltreDto
{
    public string? Arama { get; set; }
    public int? KategoriId { get; set; }
    public bool? AktifMi { get; set; }
    public string? Marka { get; set; }
    /// <summary>yeni | fiyat-artan | fiyat-azalan | ad</summary>
    public string? Siralama { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 12;
}

// ---------------- Müşteri ----------------

public record MusteriDto(
    int Id,
    string Ad,
    string Soyad,
    string Email,
    string Telefon,
    string Adres,
    bool AktifMi,
    int SiparisSayisi,
    double ToplamHarcama);

public class MusteriKaydetDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100)]
    public string Soyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [StringLength(150)]
    [Display(Name = "E-posta")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    [Phone(ErrorMessage = "Geçerli bir telefon giriniz.")]
    [StringLength(20)]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres zorunludur.")]
    [StringLength(300)]
    public string Adres { get; set; } = string.Empty;
}

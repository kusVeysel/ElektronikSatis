using System.ComponentModel.DataAnnotations;

namespace ElektronikSatis.Business.Dtos;

public record YoneticiDto(
    int Id,
    string Ad,
    string Soyad,
    string Email,
    bool AktifMi,
    DateTime OlusturulmaTarihi,
    string RolAd,
    int DuzenledigiSiparisSayisi);

public class YoneticiKaydetDto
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

    /// <summary>Yeni kayıtta zorunlu; güncellemede boş bırakılırsa mevcut şifre korunur.</summary>
    [StringLength(64, MinimumLength = 6, ErrorMessage = "Şifre en az 6 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string? Sifre { get; set; }

    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; } = true;
}

public record DurumSayisiDto(string Durum, int Adet);

public record GunlukSatisDto(DateTime Gun, double Tutar, int SiparisSayisi);

public record DashboardDto(
    int ToplamSiparis,
    int BekleyenSiparis,
    double ToplamCiro,
    double BuAyCiro,
    int AktifUrun,
    int KritikStokUrun,
    int MusteriSayisi,
    IReadOnlyList<DurumSayisiDto> DurumDagilimi,
    IReadOnlyList<GunlukSatisDto> SonGunler,
    IReadOnlyList<SiparisListeDto> SonSiparisler,
    IReadOnlyList<UrunListeDto> KritikStoklar);

using System.ComponentModel.DataAnnotations;

namespace ElektronikSatis.Business.Dtos;

public record SiparisListeDto(
    int Id,
    string SiparisKodu,
    DateTime SiparisTarihi,
    double ToplamTutar,
    string SiparisDurumu,
    int MusteriId,
    string MusteriAdSoyad,
    string MusteriEmail,
    int UrunAdedi,
    DateTime? GuncellenmeTarihi);

public record SiparisKalemDto(
    int Id,
    int UrunId,
    string UrunAd,
    string Marka,
    string? GorselUrl,
    string? KategoriAd,
    int Adet,
    double BirimFiyat,
    double AraToplam);

public record SiparisDetayDto(
    int Id,
    string SiparisKodu,
    DateTime SiparisTarihi,
    double ToplamTutar,
    string SiparisDurumu,
    DateTime? GuncellenmeTarihi,
    string? DuzenleyenYonetici,
    MusteriDto Musteri,
    IReadOnlyList<SiparisKalemDto> Kalemler)
{
    /// <summary>Tamamlanan veya iptal edilen siparişler değiştirilemez.</summary>
    public bool KapaliMi => SiparisDurumu is Entities.Enums.SiparisDurumlari.Tamamlandi or Entities.Enums.SiparisDurumlari.Iptal;

    /// <summary>Kalemler yalnızca kargoya verilmeden önce düzenlenebilir.</summary>
    public bool KalemDuzenlenebilirMi => SiparisDurumu is Entities.Enums.SiparisDurumlari.Beklemede or Entities.Enums.SiparisDurumlari.Hazirlaniyor;
}

public class SiparisFiltreDto
{
    public string? Arama { get; set; }
    public string? Durum { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
    public int Sayfa { get; set; } = 1;
    public int SayfaBoyutu { get; set; } = 10;
}

public class SiparisDurumGuncelleDto
{
    [Required(ErrorMessage = "Sipariş durumu zorunludur.")]
    [Display(Name = "Sipariş Durumu")]
    public string SiparisDurumu { get; set; } = string.Empty;
}

/// <summary>Yöneticinin sipariş durumunu ve kalem adetlerini birlikte düzenlemesi için.</summary>
public class SiparisGuncelleDto
{
    [Required(ErrorMessage = "Sipariş durumu zorunludur.")]
    [Display(Name = "Sipariş Durumu")]
    public string SiparisDurumu { get; set; } = string.Empty;

    /// <summary>Adet 0 gönderilen kalem siparişten çıkarılır.</summary>
    public List<SiparisKalemGuncelleDto> Kalemler { get; set; } = [];
}

public class SiparisKalemGuncelleDto
{
    public int DetayId { get; set; }

    [Range(0, 1000, ErrorMessage = "Adet 0 ile 1000 arasında olmalıdır.")]
    public int Adet { get; set; }
}

/// <summary>Mağaza tarafında (veya API ile) yeni sipariş oluşturma.</summary>
public class SiparisOlusturDto
{
    [Required]
    public MusteriKaydetDto Musteri { get; set; } = new();

    [MinLength(1, ErrorMessage = "Sepet boş olamaz.")]
    public List<SepetKalemDto> Kalemler { get; set; } = [];
}

public class SepetKalemDto
{
    [Range(1, int.MaxValue)]
    public int UrunId { get; set; }

    [Range(1, 100, ErrorMessage = "Adet 1 ile 100 arasında olmalıdır.")]
    public int Adet { get; set; }
}

public record SiparisTakipDto(string SiparisKodu, DateTime SiparisTarihi, string SiparisDurumu, double ToplamTutar, IReadOnlyList<SiparisKalemDto> Kalemler);

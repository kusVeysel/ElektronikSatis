using System.ComponentModel.DataAnnotations;

namespace ElektronikSatis.Business.Dtos;

/// <summary>
/// Yönetici girişi. JSON'da <c>isim</c>, <c>soyisim</c>, <c>sifre</c> olarak gönderilir.
/// </summary>
public class YoneticiGirisDto
{
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad")]
    public string Isim { get; set; } = string.Empty;

    [Required(ErrorMessage = "Soyad zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Soyad")]
    public string Soyisim { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = string.Empty;
}

public class AdminGirisDto
{
    [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Kullanıcı Adı")]
    public string KullaniciAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Şifre zorunludur.")]
    [DataType(DataType.Password)]
    [Display(Name = "Şifre")]
    public string Sifre { get; set; } = string.Empty;
}

public record TokenDto(string Token, DateTime BitisTarihi, string AdSoyad, string Rol);

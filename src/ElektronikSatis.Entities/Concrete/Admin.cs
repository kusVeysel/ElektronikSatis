using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Admin : BaseEntity, IAktifPasif
{
    public int RolId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string KullaniciAdi { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime? SonGirisTarihi { get; set; }

    public Rol? Rol { get; set; }
}

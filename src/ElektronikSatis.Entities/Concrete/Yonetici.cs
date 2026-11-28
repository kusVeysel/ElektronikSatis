using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Yonetici : BaseEntity, IAktifPasif
{
    public int RolId { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SifreHash { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;
    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

    public Rol? Rol { get; set; }
    public ICollection<Siparis> DuzenledigiSiparisler { get; set; } = new List<Siparis>();
}

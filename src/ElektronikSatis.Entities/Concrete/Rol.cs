using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Rol : BaseEntity, IAktifPasif
{
    public string RolAd { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    public ICollection<Yonetici> Yoneticiler { get; set; } = new List<Yonetici>();
    public ICollection<Admin> Adminler { get; set; } = new List<Admin>();
}

using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Musteri : BaseEntity, IAktifPasif
{
    public string Ad { get; set; } = string.Empty;
    public string Soyad { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefon { get; set; } = string.Empty;
    public string Adres { get; set; } = string.Empty;
    public bool AktifMi { get; set; } = true;

    public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();
}

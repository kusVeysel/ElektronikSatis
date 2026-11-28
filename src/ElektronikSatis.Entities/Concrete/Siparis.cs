using ElektronikSatis.Entities.Abstract;
using ElektronikSatis.Entities.Enums;

namespace ElektronikSatis.Entities.Concrete;

public class Siparis : BaseEntity
{
    public int MusteriId { get; set; }
    public string SiparisKodu { get; set; } = string.Empty;
    public DateTime SiparisTarihi { get; set; } = DateTime.Now;
    public double ToplamTutar { get; set; }
    public string SiparisDurumu { get; set; } = SiparisDurumlari.Beklemede;
    public int? DuzenleyenYoneticiId { get; set; }
    public DateTime? GuncellenmeTarihi { get; set; }

    public Musteri? Musteri { get; set; }
    public Yonetici? DuzenleyenYonetici { get; set; }
    public ICollection<SiparisDetay> SiparisDetaylari { get; set; } = new List<SiparisDetay>();
}

using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class SiparisDetay : BaseEntity
{
    public int SiparisId { get; set; }
    public int UrunId { get; set; }
    public int Adet { get; set; }
    public double BirimFiyat { get; set; }
    public double AraToplam { get; set; }

    public Siparis? Siparis { get; set; }
    public Urun? Urun { get; set; }
}

using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Urun : BaseEntity, IAktifPasif
{
    public int KategoriId { get; set; }
    public string UrunAd { get; set; } = string.Empty;
    public string Marka { get; set; } = string.Empty;
    public string? Model { get; set; }
    public double Fiyat { get; set; }
    public int StokAdedi { get; set; }
    public string? Aciklama { get; set; }
    public string? GorselUrl { get; set; }
    public bool AktifMi { get; set; } = true;
    public DateTime EklenmeTarihi { get; set; } = DateTime.Now;

    public Kategori? Kategori { get; set; }
    public ICollection<SiparisDetay> SiparisDetaylari { get; set; } = new List<SiparisDetay>();
}

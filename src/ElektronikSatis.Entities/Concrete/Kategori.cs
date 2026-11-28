using ElektronikSatis.Entities.Abstract;

namespace ElektronikSatis.Entities.Concrete;

public class Kategori : BaseEntity, IAktifPasif
{
    public string KategoriAd { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public bool AktifMi { get; set; } = true;

    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();
}

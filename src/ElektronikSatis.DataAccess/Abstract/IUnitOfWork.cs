using ElektronikSatis.Entities.Concrete;

namespace ElektronikSatis.DataAccess.Abstract;

/// <summary>
/// Repository'leri tek bir DbContext / transaction altında toplayan Unit of Work.
/// </summary>
public interface IUnitOfWork
{
    IRepository<Rol> Roller { get; }
    IRepository<Yonetici> Yoneticiler { get; }
    IRepository<Admin> Adminler { get; }
    IRepository<Kategori> Kategoriler { get; }
    IRepository<Urun> Urunler { get; }
    IRepository<Musteri> Musteriler { get; }
    IRepository<Siparis> Siparisler { get; }
    IRepository<SiparisDetay> SiparisDetaylari { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);

    /// <summary>Verilen işlemi tek bir veritabanı transaction'ı içinde çalıştırır ve kaydeder.</summary>
    Task ExecuteInTransactionAsync(Func<Task> islem, CancellationToken ct = default);
}

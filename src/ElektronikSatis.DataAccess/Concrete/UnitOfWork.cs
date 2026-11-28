using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.DataAccess.Context;
using ElektronikSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.DataAccess.Concrete;

public class UnitOfWork(ElektronikDbContext context) : IUnitOfWork
{
    private IRepository<Rol>? _roller;
    private IRepository<Yonetici>? _yoneticiler;
    private IRepository<Admin>? _adminler;
    private IRepository<Kategori>? _kategoriler;
    private IRepository<Urun>? _urunler;
    private IRepository<Musteri>? _musteriler;
    private IRepository<Siparis>? _siparisler;
    private IRepository<SiparisDetay>? _siparisDetaylari;

    public IRepository<Rol> Roller => _roller ??= new EfRepository<Rol>(context);
    public IRepository<Yonetici> Yoneticiler => _yoneticiler ??= new EfRepository<Yonetici>(context);
    public IRepository<Admin> Adminler => _adminler ??= new EfRepository<Admin>(context);
    public IRepository<Kategori> Kategoriler => _kategoriler ??= new EfRepository<Kategori>(context);
    public IRepository<Urun> Urunler => _urunler ??= new EfRepository<Urun>(context);
    public IRepository<Musteri> Musteriler => _musteriler ??= new EfRepository<Musteri>(context);
    public IRepository<Siparis> Siparisler => _siparisler ??= new EfRepository<Siparis>(context);
    public IRepository<SiparisDetay> SiparisDetaylari => _siparisDetaylari ??= new EfRepository<SiparisDetay>(context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);

    public async Task ExecuteInTransactionAsync(Func<Task> islem, CancellationToken ct = default)
    {
        // EnableRetryOnFailure ile uyumlu olması için execution strategy kullanılır.
        var strateji = context.Database.CreateExecutionStrategy();
        await strateji.ExecuteAsync(async () =>
        {
            await using var tx = await context.Database.BeginTransactionAsync(ct);
            await islem();
            await context.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        });
    }
}

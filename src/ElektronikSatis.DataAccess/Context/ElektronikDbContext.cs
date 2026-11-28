using ElektronikSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.DataAccess.Context;

public class ElektronikDbContext(DbContextOptions<ElektronikDbContext> options) : DbContext(options)
{
    public DbSet<Rol> Roller => Set<Rol>();
    public DbSet<Yonetici> Yoneticiler => Set<Yonetici>();
    public DbSet<Admin> Adminler => Set<Admin>();
    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Musteri> Musteriler => Set<Musteri>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisDetay> SiparisDetaylari => Set<SiparisDetay>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Tüm IEntityTypeConfiguration<T> sınıflarını otomatik uygular (Open/Closed prensibi).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ElektronikDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

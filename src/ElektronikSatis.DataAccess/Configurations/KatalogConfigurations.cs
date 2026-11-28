using ElektronikSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElektronikSatis.DataAccess.Configurations;

public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("Kategoriler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.KategoriAd).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Aciklama).HasMaxLength(250);
    }
}

public class UrunConfiguration : IEntityTypeConfiguration<Urun>
{
    public void Configure(EntityTypeBuilder<Urun> builder)
    {
        builder.ToTable("Urunler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.UrunAd).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Marka).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Model).HasMaxLength(100);
        builder.Property(x => x.Fiyat).HasColumnType("float");
        builder.Property(x => x.GorselUrl).HasMaxLength(300);
        builder.Property(x => x.EklenmeTarihi).HasColumnType("datetime");

        builder.HasOne(x => x.Kategori)
               .WithMany(k => k.Urunler)
               .HasForeignKey(x => x.KategoriId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class MusteriConfiguration : IEntityTypeConfiguration<Musteri>
{
    public void Configure(EntityTypeBuilder<Musteri> builder)
    {
        builder.ToTable("Musteriler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Soyad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.Telefon).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Adres).HasMaxLength(300).IsRequired();
    }
}

public class SiparisConfiguration : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("Siparisler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SiparisKodu).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.SiparisKodu).IsUnique();
        builder.Property(x => x.SiparisTarihi).HasColumnType("datetime");
        builder.Property(x => x.GuncellenmeTarihi).HasColumnType("datetime");
        builder.Property(x => x.ToplamTutar).HasColumnType("float");
        builder.Property(x => x.SiparisDurumu).HasMaxLength(50).IsRequired();

        builder.HasOne(x => x.Musteri)
               .WithMany(m => m.Siparisler)
               .HasForeignKey(x => x.MusteriId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.DuzenleyenYonetici)
               .WithMany(y => y.DuzenledigiSiparisler)
               .HasForeignKey(x => x.DuzenleyenYoneticiId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);
    }
}

public class SiparisDetayConfiguration : IEntityTypeConfiguration<SiparisDetay>
{
    public void Configure(EntityTypeBuilder<SiparisDetay> builder)
    {
        builder.ToTable("SiparisDetaylari");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.BirimFiyat).HasColumnType("float");
        builder.Property(x => x.AraToplam).HasColumnType("float");

        builder.HasOne(x => x.Siparis)
               .WithMany(s => s.SiparisDetaylari)
               .HasForeignKey(x => x.SiparisId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Urun)
               .WithMany(u => u.SiparisDetaylari)
               .HasForeignKey(x => x.UrunId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

using ElektronikSatis.Entities.Concrete;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElektronikSatis.DataAccess.Configurations;

public class RolConfiguration : IEntityTypeConfiguration<Rol>
{
    public void Configure(EntityTypeBuilder<Rol> builder)
    {
        builder.ToTable("Roller");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RolAd).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.RolAd).IsUnique();

        builder.HasData(
            new Rol { Id = 1, RolAd = RolAdlari.Admin, AktifMi = true },
            new Rol { Id = 2, RolAd = RolAdlari.Yonetici, AktifMi = true });
    }
}

public class YoneticiConfiguration : IEntityTypeConfiguration<Yonetici>
{
    public void Configure(EntityTypeBuilder<Yonetici> builder)
    {
        builder.ToTable("Yoneticiler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Soyad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150).IsRequired();
        builder.HasIndex(x => x.Email).IsUnique();
        builder.Property(x => x.SifreHash).IsRequired();
        builder.Property(x => x.OlusturulmaTarihi).HasColumnType("datetime");

        builder.HasOne(x => x.Rol)
               .WithMany(r => r.Yoneticiler)
               .HasForeignKey(x => x.RolId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class AdminConfiguration : IEntityTypeConfiguration<Admin>
{
    public void Configure(EntityTypeBuilder<Admin> builder)
    {
        builder.ToTable("Adminler");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Ad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Soyad).HasMaxLength(100).IsRequired();
        builder.Property(x => x.KullaniciAdi).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => x.KullaniciAdi).IsUnique();
        builder.Property(x => x.SifreHash).IsRequired();
        builder.Property(x => x.SonGirisTarihi).HasColumnType("datetime");

        builder.HasOne(x => x.Rol)
               .WithMany(r => r.Adminler)
               .HasForeignKey(x => x.RolId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

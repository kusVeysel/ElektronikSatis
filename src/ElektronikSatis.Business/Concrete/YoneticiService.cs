using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Business.Security;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Concrete;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class YoneticiService(IUnitOfWork uow, ISifreHasher hasher) : IYoneticiService
{
    private IQueryable<YoneticiDto> Projekte(IQueryable<Yonetici> sorgu) =>
        sorgu.Select(y => new YoneticiDto(
            y.Id, y.Ad, y.Soyad, y.Email, y.AktifMi, y.OlusturulmaTarihi,
            y.Rol!.RolAd, y.DuzenledigiSiparisler.Count));

    public async Task<IReadOnlyList<YoneticiDto>> ListeleAsync(CancellationToken ct = default) =>
        await Projekte(uow.Yoneticiler.Query().OrderByDescending(y => y.AktifMi).ThenBy(y => y.Ad)).ToListAsync(ct);

    public async Task<Sonuc<YoneticiDto>> GetirAsync(int id, CancellationToken ct = default)
    {
        var dto = await Projekte(uow.Yoneticiler.Query().Where(y => y.Id == id)).FirstOrDefaultAsync(ct);
        return dto is null ? Sonuc<YoneticiDto>.BulunamadiHatasi("Yönetici") : Sonuc<YoneticiDto>.Basari(dto);
    }

    public async Task<Sonuc<YoneticiDto>> EkleAsync(YoneticiKaydetDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Sifre))
            return Sonuc<YoneticiDto>.Uyari("Yeni yönetici için şifre zorunludur.");

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await uow.Yoneticiler.AnyAsync(y => y.Email == email, ct))
            return Sonuc<YoneticiDto>.Uyari("Bu e-posta adresiyle kayıtlı bir yönetici zaten var.");

        var rol = await uow.Roller.FirstOrDefaultAsync(r => r.RolAd == RolAdlari.Yonetici, ct);
        if (rol is null) return Sonuc<YoneticiDto>.Hata("'Yonetici' rolü tanımlı değil.");

        var yonetici = new Yonetici
        {
            RolId = rol.Id,
            Ad = dto.Ad.Trim(),
            Soyad = dto.Soyad.Trim(),
            Email = email,
            SifreHash = hasher.Hashle(dto.Sifre),
            AktifMi = dto.AktifMi,
            OlusturulmaTarihi = DateTime.Now
        };
        await uow.Yoneticiler.AddAsync(yonetici, ct);
        await uow.SaveChangesAsync(ct);

        var sonuc = await GetirAsync(yonetici.Id, ct);
        return Sonuc<YoneticiDto>.Basari(sonuc.Veri!, $"{yonetici.Ad} {yonetici.Soyad} yönetici olarak eklendi.");
    }

    public async Task<Sonuc<YoneticiDto>> GuncelleAsync(int id, YoneticiKaydetDto dto, CancellationToken ct = default)
    {
        var yonetici = await uow.Yoneticiler.GetByIdAsync(id, ct);
        if (yonetici is null) return Sonuc<YoneticiDto>.BulunamadiHatasi("Yönetici");

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await uow.Yoneticiler.AnyAsync(y => y.Email == email && y.Id != id, ct))
            return Sonuc<YoneticiDto>.Uyari("Bu e-posta adresi başka bir yöneticiye ait.");

        yonetici.Ad = dto.Ad.Trim();
        yonetici.Soyad = dto.Soyad.Trim();
        yonetici.Email = email;
        yonetici.AktifMi = dto.AktifMi;
        if (!string.IsNullOrWhiteSpace(dto.Sifre))
            yonetici.SifreHash = hasher.Hashle(dto.Sifre);

        await uow.SaveChangesAsync(ct);
        var sonuc = await GetirAsync(id, ct);
        return Sonuc<YoneticiDto>.Basari(sonuc.Veri!, $"{yonetici.Ad} {yonetici.Soyad} güncellendi.");
    }

    public async Task<Sonuc<bool>> AktiflikDegistirAsync(int id, int? islemiYapanYoneticiId, CancellationToken ct = default)
    {
        if (id == islemiYapanYoneticiId)
            return Sonuc<bool>.Uyari("Kendi hesabınızı pasif yapamazsınız.");

        var yonetici = await uow.Yoneticiler.GetByIdAsync(id, ct);
        if (yonetici is null) return Sonuc<bool>.BulunamadiHatasi("Yönetici");

        yonetici.AktifMi = !yonetici.AktifMi;
        await uow.SaveChangesAsync(ct);
        return Sonuc<bool>.Basari(yonetici.AktifMi,
            $"{yonetici.Ad} {yonetici.Soyad} {(yonetici.AktifMi ? "aktif" : "pasif")} yapıldı.");
    }
}

using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class KategoriService(IUnitOfWork uow) : IKategoriService
{
    public async Task<IReadOnlyList<KategoriDto>> ListeleAsync(bool sadeceAktif = false, CancellationToken ct = default)
    {
        var sorgu = uow.Kategoriler.Query();
        if (sadeceAktif) sorgu = sorgu.Where(k => k.AktifMi);

        return await sorgu
            .OrderBy(k => k.KategoriAd)
            .Select(k => new KategoriDto(k.Id, k.KategoriAd, k.Aciklama, k.AktifMi,
                k.Urunler.Count(u => !sadeceAktif || u.AktifMi)))
            .ToListAsync(ct);
    }

    public async Task<Sonuc<KategoriDto>> GetirAsync(int id, CancellationToken ct = default)
    {
        var dto = await uow.Kategoriler.Query()
            .Where(k => k.Id == id)
            .Select(k => new KategoriDto(k.Id, k.KategoriAd, k.Aciklama, k.AktifMi, k.Urunler.Count))
            .FirstOrDefaultAsync(ct);

        return dto is null ? Sonuc<KategoriDto>.BulunamadiHatasi("Kategori") : Sonuc<KategoriDto>.Basari(dto);
    }

    public async Task<Sonuc<KategoriDto>> EkleAsync(KategoriKaydetDto dto, CancellationToken ct = default)
    {
        var ad = dto.KategoriAd.Trim();
        if (await uow.Kategoriler.AnyAsync(k => k.KategoriAd == ad, ct))
            return Sonuc<KategoriDto>.Uyari($"'{ad}' adında bir kategori zaten mevcut.");

        var kategori = new Kategori { KategoriAd = ad, Aciklama = dto.Aciklama?.Trim(), AktifMi = dto.AktifMi };
        await uow.Kategoriler.AddAsync(kategori, ct);
        await uow.SaveChangesAsync(ct);

        return Sonuc<KategoriDto>.Basari(
            new KategoriDto(kategori.Id, kategori.KategoriAd, kategori.Aciklama, kategori.AktifMi, 0),
            $"'{kategori.KategoriAd}' kategorisi eklendi.");
    }

    public async Task<Sonuc<KategoriDto>> GuncelleAsync(int id, KategoriKaydetDto dto, CancellationToken ct = default)
    {
        var kategori = await uow.Kategoriler.GetByIdAsync(id, ct);
        if (kategori is null) return Sonuc<KategoriDto>.BulunamadiHatasi("Kategori");

        var ad = dto.KategoriAd.Trim();
        if (await uow.Kategoriler.AnyAsync(k => k.KategoriAd == ad && k.Id != id, ct))
            return Sonuc<KategoriDto>.Uyari($"'{ad}' adında başka bir kategori mevcut.");

        kategori.KategoriAd = ad;
        kategori.Aciklama = dto.Aciklama?.Trim();
        kategori.AktifMi = dto.AktifMi;
        await uow.SaveChangesAsync(ct);

        var urunSayisi = await uow.Urunler.CountAsync(u => u.KategoriId == id, ct);
        return Sonuc<KategoriDto>.Basari(
            new KategoriDto(kategori.Id, kategori.KategoriAd, kategori.Aciklama, kategori.AktifMi, urunSayisi),
            $"'{kategori.KategoriAd}' kategorisi güncellendi.");
    }

    public async Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default)
    {
        var kategori = await uow.Kategoriler.GetByIdAsync(id, ct);
        if (kategori is null) return Sonuc<bool>.BulunamadiHatasi("Kategori");

        kategori.AktifMi = !kategori.AktifMi;
        await uow.SaveChangesAsync(ct);

        return Sonuc<bool>.Basari(kategori.AktifMi,
            $"'{kategori.KategoriAd}' kategorisi {(kategori.AktifMi ? "aktif" : "pasif")} yapıldı.");
    }

    public async Task<Sonuc> SilAsync(int id, CancellationToken ct = default)
    {
        var kategori = await uow.Kategoriler.GetByIdAsync(id, ct);
        if (kategori is null) return Sonuc.BulunamadiHatasi("Kategori");

        if (await uow.Urunler.AnyAsync(u => u.KategoriId == id, ct))
            return Sonuc.Uyari("Bu kategoriye bağlı ürünler var. Silmek yerine pasif yapabilirsiniz.");

        uow.Kategoriler.Remove(kategori);
        await uow.SaveChangesAsync(ct);
        return Sonuc.Basari($"'{kategori.KategoriAd}' kategorisi silindi.");
    }
}

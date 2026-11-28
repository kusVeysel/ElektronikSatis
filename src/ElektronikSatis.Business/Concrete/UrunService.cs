using System.Linq.Expressions;
using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class UrunService(IUnitOfWork uow) : IUrunService
{
    internal static readonly Expression<Func<Urun, UrunListeDto>> ListeProjeksiyonu = u => new UrunListeDto(
        u.Id, u.UrunAd, u.Marka, u.Model, u.Fiyat, u.StokAdedi, u.GorselUrl, u.AktifMi,
        u.KategoriId, u.Kategori!.KategoriAd, u.EklenmeTarihi);

    private static readonly Expression<Func<Urun, UrunDetayDto>> DetayProjeksiyonu = u => new UrunDetayDto(
        u.Id, u.UrunAd, u.Marka, u.Model, u.Fiyat, u.StokAdedi, u.Aciklama, u.GorselUrl, u.AktifMi,
        u.KategoriId, u.Kategori!.KategoriAd, u.EklenmeTarihi);

    public async Task<SayfaliListe<UrunListeDto>> ListeleAsync(UrunFiltreDto filtre, CancellationToken ct = default)
    {
        var sorgu = uow.Urunler.Query();

        if (!string.IsNullOrWhiteSpace(filtre.Arama))
        {
            var arama = filtre.Arama.Trim();
            sorgu = sorgu.Where(u => u.UrunAd.Contains(arama) || u.Marka.Contains(arama) ||
                                     (u.Model != null && u.Model.Contains(arama)));
        }
        if (filtre.KategoriId is > 0) sorgu = sorgu.Where(u => u.KategoriId == filtre.KategoriId);
        if (filtre.AktifMi.HasValue)
        {
            sorgu = filtre.AktifMi.Value
                ? sorgu.Where(u => u.AktifMi && u.Kategori!.AktifMi)
                : sorgu.Where(u => !u.AktifMi);
        }
        if (!string.IsNullOrWhiteSpace(filtre.Marka)) sorgu = sorgu.Where(u => u.Marka == filtre.Marka);

        sorgu = filtre.Siralama switch
        {
            "fiyat-artan" => sorgu.OrderBy(u => u.Fiyat),
            "fiyat-azalan" => sorgu.OrderByDescending(u => u.Fiyat),
            "ad" => sorgu.OrderBy(u => u.UrunAd),
            "stok" => sorgu.OrderBy(u => u.StokAdedi),
            _ => sorgu.OrderByDescending(u => u.EklenmeTarihi).ThenByDescending(u => u.Id)
        };

        var sayfaBoyutu = Math.Clamp(filtre.SayfaBoyutu, 1, 100);
        var toplam = await sorgu.CountAsync(ct);
        var sayfa = Math.Clamp(filtre.Sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)sayfaBoyutu)));

        var kayitlar = await sorgu
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(ListeProjeksiyonu)
            .ToListAsync(ct);

        return new SayfaliListe<UrunListeDto>
        {
            Kayitlar = kayitlar, ToplamKayit = toplam, Sayfa = sayfa, SayfaBoyutu = sayfaBoyutu
        };
    }

    public async Task<IReadOnlyList<UrunListeDto>> OneCikanlarAsync(int adet, CancellationToken ct = default)
    {
        // En çok satan aktif ürünler; satış yoksa en yeniler.
        return await uow.Urunler.Query()
            .Where(u => u.AktifMi && u.Kategori!.AktifMi && u.StokAdedi > 0)
            .OrderByDescending(u => u.SiparisDetaylari.Sum(d => (int?)d.Adet) ?? 0)
            .ThenByDescending(u => u.EklenmeTarihi)
            .Take(adet)
            .Select(ListeProjeksiyonu)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<string>> MarkalarAsync(CancellationToken ct = default) =>
        await uow.Urunler.Query()
            .Where(u => u.AktifMi)
            .Select(u => u.Marka)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync(ct);

    public async Task<Sonuc<UrunDetayDto>> GetirAsync(int id, bool sadeceAktif = false, CancellationToken ct = default)
    {
        var sorgu = uow.Urunler.Query().Where(u => u.Id == id);
        if (sadeceAktif) sorgu = sorgu.Where(u => u.AktifMi && u.Kategori!.AktifMi);

        var dto = await sorgu.Select(DetayProjeksiyonu).FirstOrDefaultAsync(ct);
        return dto is null ? Sonuc<UrunDetayDto>.BulunamadiHatasi("Ürün") : Sonuc<UrunDetayDto>.Basari(dto);
    }

    public async Task<Sonuc<UrunDetayDto>> EkleAsync(UrunKaydetDto dto, CancellationToken ct = default)
    {
        if (!await uow.Kategoriler.AnyAsync(k => k.Id == dto.KategoriId, ct))
            return Sonuc<UrunDetayDto>.Uyari("Seçilen kategori bulunamadı.");

        var urun = new Urun { EklenmeTarihi = DateTime.Now };
        Esle(dto, urun);
        await uow.Urunler.AddAsync(urun, ct);
        await uow.SaveChangesAsync(ct);

        var sonuc = await GetirAsync(urun.Id, ct: ct);
        return Sonuc<UrunDetayDto>.Basari(sonuc.Veri!, $"'{urun.UrunAd}' ürünü eklendi.");
    }

    public async Task<Sonuc<UrunDetayDto>> GuncelleAsync(int id, UrunKaydetDto dto, CancellationToken ct = default)
    {
        var urun = await uow.Urunler.GetByIdAsync(id, ct);
        if (urun is null) return Sonuc<UrunDetayDto>.BulunamadiHatasi("Ürün");

        if (!await uow.Kategoriler.AnyAsync(k => k.Id == dto.KategoriId, ct))
            return Sonuc<UrunDetayDto>.Uyari("Seçilen kategori bulunamadı.");

        Esle(dto, urun);
        await uow.SaveChangesAsync(ct);

        var sonuc = await GetirAsync(id, ct: ct);
        return Sonuc<UrunDetayDto>.Basari(sonuc.Veri!, $"'{urun.UrunAd}' ürünü güncellendi.");
    }

    public async Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default)
    {
        var urun = await uow.Urunler.GetByIdAsync(id, ct);
        if (urun is null) return Sonuc<bool>.BulunamadiHatasi("Ürün");

        urun.AktifMi = !urun.AktifMi;
        await uow.SaveChangesAsync(ct);
        return Sonuc<bool>.Basari(urun.AktifMi,
            $"'{urun.UrunAd}' ürünü {(urun.AktifMi ? "aktif" : "pasif")} yapıldı.");
    }

    public async Task<Sonuc> SilAsync(int id, CancellationToken ct = default)
    {
        var urun = await uow.Urunler.GetByIdAsync(id, ct);
        if (urun is null) return Sonuc.BulunamadiHatasi("Ürün");

        if (await uow.SiparisDetaylari.AnyAsync(d => d.UrunId == id, ct))
            return Sonuc.Uyari("Bu ürün siparişlerde kullanıldığı için silinemez. Pasif yapabilirsiniz.");

        uow.Urunler.Remove(urun);
        await uow.SaveChangesAsync(ct);
        return Sonuc.Basari($"'{urun.UrunAd}' ürünü silindi.");
    }

    private static void Esle(UrunKaydetDto dto, Urun urun)
    {
        urun.KategoriId = dto.KategoriId;
        urun.UrunAd = dto.UrunAd.Trim();
        urun.Marka = dto.Marka.Trim();
        urun.Model = string.IsNullOrWhiteSpace(dto.Model) ? null : dto.Model.Trim();
        urun.Fiyat = Math.Round(dto.Fiyat, 2);
        urun.StokAdedi = dto.StokAdedi;
        urun.Aciklama = string.IsNullOrWhiteSpace(dto.Aciklama) ? null : dto.Aciklama.Trim();
        urun.GorselUrl = string.IsNullOrWhiteSpace(dto.GorselUrl) ? null : dto.GorselUrl.Trim();
        urun.AktifMi = dto.AktifMi;
    }
}

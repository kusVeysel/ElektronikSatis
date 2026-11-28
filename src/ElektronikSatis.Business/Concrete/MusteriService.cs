using System.Linq.Expressions;
using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Concrete;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class MusteriService(IUnitOfWork uow) : IMusteriService
{
    internal static readonly Expression<Func<Musteri, MusteriDto>> Projeksiyon = m => new MusteriDto(
        m.Id, m.Ad, m.Soyad, m.Email, m.Telefon, m.Adres, m.AktifMi,
        m.Siparisler.Count,
        m.Siparisler.Where(s => s.SiparisDurumu != SiparisDurumlari.Iptal).Sum(s => (double?)s.ToplamTutar) ?? 0);

    public async Task<IReadOnlyList<MusteriDto>> ListeleAsync(string? arama = null, CancellationToken ct = default)
    {
        var sorgu = uow.Musteriler.Query();
        if (!string.IsNullOrWhiteSpace(arama))
        {
            var a = arama.Trim();
            sorgu = sorgu.Where(m => m.Ad.Contains(a) || m.Soyad.Contains(a) || m.Email.Contains(a) || m.Telefon.Contains(a));
        }

        return await sorgu.OrderBy(m => m.Ad).ThenBy(m => m.Soyad).Select(Projeksiyon).ToListAsync(ct);
    }

    public async Task<Sonuc<MusteriDto>> GetirAsync(int id, CancellationToken ct = default)
    {
        var dto = await uow.Musteriler.Query().Where(m => m.Id == id).Select(Projeksiyon).FirstOrDefaultAsync(ct);
        return dto is null ? Sonuc<MusteriDto>.BulunamadiHatasi("Müşteri") : Sonuc<MusteriDto>.Basari(dto);
    }

    public async Task<Sonuc<MusteriDto>> GuncelleAsync(int id, MusteriKaydetDto dto, CancellationToken ct = default)
    {
        var musteri = await uow.Musteriler.GetByIdAsync(id, ct);
        if (musteri is null) return Sonuc<MusteriDto>.BulunamadiHatasi("Müşteri");

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await uow.Musteriler.AnyAsync(m => m.Email == email && m.Id != id, ct))
            return Sonuc<MusteriDto>.Uyari("Bu e-posta adresi başka bir müşteriye ait.");

        musteri.Ad = dto.Ad.Trim();
        musteri.Soyad = dto.Soyad.Trim();
        musteri.Email = email;
        musteri.Telefon = dto.Telefon.Trim();
        musteri.Adres = dto.Adres.Trim();
        await uow.SaveChangesAsync(ct);

        var sonuc = await GetirAsync(id, ct);
        return Sonuc<MusteriDto>.Basari(sonuc.Veri!, $"{musteri.Ad} {musteri.Soyad} bilgileri güncellendi.");
    }

    public async Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default)
    {
        var musteri = await uow.Musteriler.GetByIdAsync(id, ct);
        if (musteri is null) return Sonuc<bool>.BulunamadiHatasi("Müşteri");

        musteri.AktifMi = !musteri.AktifMi;
        await uow.SaveChangesAsync(ct);
        return Sonuc<bool>.Basari(musteri.AktifMi,
            $"{musteri.Ad} {musteri.Soyad} {(musteri.AktifMi ? "aktif" : "pasif")} yapıldı.");
    }
}

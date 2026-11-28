using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class DashboardService(IUnitOfWork uow, ISiparisService siparisService) : IDashboardService
{
    private const int KritikStokEsigi = 5;
    private const int GrafikGunSayisi = 14;

    public async Task<DashboardDto> GetirAsync(CancellationToken ct = default)
    {
        var siparisler = uow.Siparisler.Query();
        var gecerli = siparisler.Where(s => s.SiparisDurumu != SiparisDurumlari.Iptal);
        var ayBasi = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        var grafikBaslangic = DateTime.Today.AddDays(-(GrafikGunSayisi - 1));

        var toplamSiparis = await siparisler.CountAsync(ct);
        var bekleyen = await siparisler.CountAsync(s => s.SiparisDurumu == SiparisDurumlari.Beklemede, ct);
        var toplamCiro = await gecerli.SumAsync(s => (double?)s.ToplamTutar, ct) ?? 0;
        var buAyCiro = await gecerli.Where(s => s.SiparisTarihi >= ayBasi).SumAsync(s => (double?)s.ToplamTutar, ct) ?? 0;
        var aktifUrun = await uow.Urunler.CountAsync(u => u.AktifMi, ct);
        var kritikStokSayisi = await uow.Urunler.CountAsync(u => u.AktifMi && u.StokAdedi <= KritikStokEsigi, ct);
        var musteriSayisi = await uow.Musteriler.CountAsync(ct: ct);

        var durumlar = await siparisler
            .GroupBy(s => s.SiparisDurumu)
            .Select(g => new { g.Key, Adet = g.Count() })
            .ToListAsync(ct);
        var durumDagilimi = SiparisDurumlari.Tumu
            .Select(d => new DurumSayisiDto(d, durumlar.FirstOrDefault(x => x.Key == d)?.Adet ?? 0))
            .ToList();

        var gunluk = await gecerli
            .Where(s => s.SiparisTarihi >= grafikBaslangic)
            .GroupBy(s => s.SiparisTarihi.Date)
            .Select(g => new { Gun = g.Key, Tutar = g.Sum(x => x.ToplamTutar), Adet = g.Count() })
            .ToListAsync(ct);
        var sonGunler = Enumerable.Range(0, GrafikGunSayisi)
            .Select(i => grafikBaslangic.AddDays(i))
            .Select(gun =>
            {
                var g = gunluk.FirstOrDefault(x => x.Gun == gun);
                return new GunlukSatisDto(gun, Math.Round(g?.Tutar ?? 0, 2), g?.Adet ?? 0);
            })
            .ToList();

        var sonSiparisler = await siparisService.ListeleAsync(new SiparisFiltreDto { SayfaBoyutu = 6 }, ct);

        var kritikStoklar = await uow.Urunler.Query()
            .Where(u => u.AktifMi && u.StokAdedi <= KritikStokEsigi)
            .OrderBy(u => u.StokAdedi)
            .Take(6)
            .Select(UrunService.ListeProjeksiyonu)
            .ToListAsync(ct);

        return new DashboardDto(toplamSiparis, bekleyen, toplamCiro, buAyCiro, aktifUrun, kritikStokSayisi,
            musteriSayisi, durumDagilimi, sonGunler, sonSiparisler.Kayitlar, kritikStoklar);
    }
}

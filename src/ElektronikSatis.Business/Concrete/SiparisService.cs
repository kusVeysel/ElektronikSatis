using System.Security.Cryptography;
using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Concrete;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class SiparisService(IUnitOfWork uow) : ISiparisService
{
    private const string KodKarakterleri = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    // ---------------------------------------------------------------- Listeleme

    public async Task<SayfaliListe<SiparisListeDto>> ListeleAsync(SiparisFiltreDto filtre, CancellationToken ct = default)
    {
        var sorgu = uow.Siparisler.Query();

        if (!string.IsNullOrWhiteSpace(filtre.Arama))
        {
            var a = filtre.Arama.Trim();
            sorgu = sorgu.Where(s => s.SiparisKodu.Contains(a) ||
                                     (s.Musteri!.Ad + " " + s.Musteri.Soyad).Contains(a) ||
                                     s.Musteri.Email.Contains(a));
        }
        if (SiparisDurumlari.GecerliMi(filtre.Durum)) sorgu = sorgu.Where(s => s.SiparisDurumu == filtre.Durum);
        if (filtre.Baslangic.HasValue) sorgu = sorgu.Where(s => s.SiparisTarihi >= filtre.Baslangic.Value.Date);
        if (filtre.Bitis.HasValue) sorgu = sorgu.Where(s => s.SiparisTarihi < filtre.Bitis.Value.Date.AddDays(1));

        var sayfaBoyutu = Math.Clamp(filtre.SayfaBoyutu, 1, 100);
        var toplam = await sorgu.CountAsync(ct);
        var sayfa = Math.Clamp(filtre.Sayfa, 1, Math.Max(1, (int)Math.Ceiling(toplam / (double)sayfaBoyutu)));

        var kayitlar = await sorgu
            .OrderByDescending(s => s.SiparisTarihi)
            .Skip((sayfa - 1) * sayfaBoyutu)
            .Take(sayfaBoyutu)
            .Select(s => new SiparisListeDto(
                s.Id, s.SiparisKodu, s.SiparisTarihi, s.ToplamTutar, s.SiparisDurumu,
                s.MusteriId, s.Musteri!.Ad + " " + s.Musteri.Soyad, s.Musteri.Email,
                s.SiparisDetaylari.Sum(d => (int?)d.Adet) ?? 0, s.GuncellenmeTarihi))
            .ToListAsync(ct);

        return new SayfaliListe<SiparisListeDto>
        {
            Kayitlar = kayitlar, ToplamKayit = toplam, Sayfa = sayfa, SayfaBoyutu = sayfaBoyutu
        };
    }

    public async Task<Sonuc<SiparisDetayDto>> GetirAsync(int id, CancellationToken ct = default)
    {
        var siparis = await uow.Siparisler.Query()
            .Include(s => s.Musteri)
            .Include(s => s.DuzenleyenYonetici)
            .Include(s => s.SiparisDetaylari).ThenInclude(d => d.Urun).ThenInclude(u => u!.Kategori)
            .AsSplitQuery()
            .FirstOrDefaultAsync(s => s.Id == id, ct);

        if (siparis is null) return Sonuc<SiparisDetayDto>.BulunamadiHatasi("Sipariş");

        var musteri = await uow.Musteriler.Query()
            .Where(m => m.Id == siparis.MusteriId)
            .Select(MusteriService.Projeksiyon)
            .FirstAsync(ct);

        return Sonuc<SiparisDetayDto>.Basari(DetayaDonustur(siparis, musteri));
    }

    // ---------------------------------------------------------------- Yönetici düzenlemeleri

    public Task<Sonuc<SiparisDetayDto>> DurumGuncelleAsync(int id, string yeniDurum, int? yoneticiId, CancellationToken ct = default) =>
        GuncelleAsync(id, new SiparisGuncelleDto { SiparisDurumu = yeniDurum }, yoneticiId, ct);

    public async Task<Sonuc<SiparisDetayDto>> GuncelleAsync(int id, SiparisGuncelleDto dto, int? yoneticiId, CancellationToken ct = default)
    {
        if (!SiparisDurumlari.GecerliMi(dto.SiparisDurumu))
            return Sonuc<SiparisDetayDto>.Hata($"Geçersiz sipariş durumu: '{dto.SiparisDurumu}'.");

        var siparis = await uow.Siparisler.Query(takip: true)
            .Include(s => s.SiparisDetaylari).ThenInclude(d => d.Urun)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        if (siparis is null) return Sonuc<SiparisDetayDto>.BulunamadiHatasi("Sipariş");

        var eskiDurum = siparis.SiparisDurumu;
        if (eskiDurum is SiparisDurumlari.Tamamlandi or SiparisDurumlari.Iptal)
            return Sonuc<SiparisDetayDto>.Uyari(
                $"{SiparisDurumlari.GorunenAd(eskiDurum)} durumundaki sipariş düzenlenemez.");

        // Gerçekten değişen kalemler
        var degisiklikler = dto.Kalemler
            .Select(k => (Istek: k, Detay: siparis.SiparisDetaylari.FirstOrDefault(d => d.Id == k.DetayId)))
            .Where(x => x.Detay is not null && x.Detay.Adet != x.Istek.Adet)
            .ToList();

        if (degisiklikler.Count > 0 && eskiDurum is not (SiparisDurumlari.Beklemede or SiparisDurumlari.Hazirlaniyor))
            return Sonuc<SiparisDetayDto>.Uyari("Kargoya verilmiş siparişin ürünleri değiştirilemez.");

        if (degisiklikler.Count == 0 && dto.SiparisDurumu == eskiDurum)
            return Sonuc<SiparisDetayDto>.Uyari("Herhangi bir değişiklik yapılmadı.");

        // Kalem adetlerini güncelle ve stok farkını yansıt
        foreach (var (istek, detay) in degisiklikler)
        {
            var urun = detay!.Urun!;
            var fark = istek.Adet - detay.Adet;
            if (fark > 0 && urun.StokAdedi < fark)
                return Sonuc<SiparisDetayDto>.Uyari($"'{urun.UrunAd}' için yeterli stok yok (stok: {urun.StokAdedi}).");

            urun.StokAdedi -= fark;
            if (istek.Adet == 0)
            {
                siparis.SiparisDetaylari.Remove(detay);
                uow.SiparisDetaylari.Remove(detay);
            }
            else
            {
                detay.Adet = istek.Adet;
                detay.AraToplam = Math.Round(detay.BirimFiyat * detay.Adet, 2);
            }
        }

        if (siparis.SiparisDetaylari.Count == 0)
            return Sonuc<SiparisDetayDto>.Uyari("Siparişte en az bir ürün kalmalıdır. Siparişi iptal edebilirsiniz.");

        // İptal edilen siparişin stokları iade edilir
        if (dto.SiparisDurumu == SiparisDurumlari.Iptal)
            foreach (var d in siparis.SiparisDetaylari)
                d.Urun!.StokAdedi += d.Adet;

        siparis.SiparisDurumu = dto.SiparisDurumu;
        siparis.ToplamTutar = Math.Round(siparis.SiparisDetaylari.Sum(d => d.AraToplam), 2);
        siparis.GuncellenmeTarihi = DateTime.Now;
        if (yoneticiId.HasValue && await uow.Yoneticiler.AnyAsync(y => y.Id == yoneticiId, ct))
            siparis.DuzenleyenYoneticiId = yoneticiId;

        await uow.SaveChangesAsync(ct);

        var mesaj = eskiDurum != dto.SiparisDurumu
            ? $"#{siparis.SiparisKodu} siparişi '{SiparisDurumlari.GorunenAd(dto.SiparisDurumu)}' durumuna alındı."
            : $"#{siparis.SiparisKodu} siparişi güncellendi.";

        var guncel = await GetirAsync(id, ct);
        return Sonuc<SiparisDetayDto>.Basari(guncel.Veri!, mesaj);
    }

    // ---------------------------------------------------------------- Mağaza

    public async Task<Sonuc<SiparisDetayDto>> OlusturAsync(SiparisOlusturDto dto, CancellationToken ct = default)
    {
        var kalemler = dto.Kalemler
            .Where(k => k.Adet > 0)
            .GroupBy(k => k.UrunId)
            .Select(g => new { UrunId = g.Key, Adet = g.Sum(x => x.Adet) })
            .ToList();
        if (kalemler.Count == 0) return Sonuc<SiparisDetayDto>.Uyari("Sepetiniz boş.");

        var urunIdleri = kalemler.Select(k => k.UrunId).ToList();
        var urunler = await uow.Urunler.Query(takip: true)
            .Include(u => u.Kategori)
            .Where(u => urunIdleri.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, ct);

        foreach (var k in kalemler)
        {
            if (!urunler.TryGetValue(k.UrunId, out var urun) || !urun.AktifMi || urun.Kategori is { AktifMi: false })
                return Sonuc<SiparisDetayDto>.Uyari("Sepetinizdeki bir ürün artık satışta değil.");
            if (urun.StokAdedi < k.Adet)
                return Sonuc<SiparisDetayDto>.Uyari($"'{urun.UrunAd}' için yeterli stok yok (kalan: {urun.StokAdedi}).");
        }

        var email = dto.Musteri.Email.Trim().ToLowerInvariant();
        var musteri = await uow.Musteriler.FirstOrDefaultAsync(m => m.Email == email, ct);
        if (musteri is { AktifMi: false })
            return Sonuc<SiparisDetayDto>.Uyari("Bu e-posta ile kayıtlı müşteri hesabı pasif durumda.");

        if (musteri is null)
        {
            musteri = new Musteri { Email = email, AktifMi = true };
            await uow.Musteriler.AddAsync(musteri, ct);
        }
        musteri.Ad = dto.Musteri.Ad.Trim();
        musteri.Soyad = dto.Musteri.Soyad.Trim();
        musteri.Telefon = dto.Musteri.Telefon.Trim();
        musteri.Adres = dto.Musteri.Adres.Trim();

        var siparis = new Siparis
        {
            Musteri = musteri,
            SiparisKodu = await BenzersizKodUretAsync(ct),
            SiparisTarihi = DateTime.Now,
            SiparisDurumu = SiparisDurumlari.Beklemede
        };

        foreach (var k in kalemler)
        {
            var urun = urunler[k.UrunId];
            urun.StokAdedi -= k.Adet;
            siparis.SiparisDetaylari.Add(new SiparisDetay
            {
                UrunId = urun.Id,
                Adet = k.Adet,
                BirimFiyat = urun.Fiyat,
                AraToplam = Math.Round(urun.Fiyat * k.Adet, 2)
            });
        }
        siparis.ToplamTutar = Math.Round(siparis.SiparisDetaylari.Sum(d => d.AraToplam), 2);

        await uow.ExecuteInTransactionAsync(() => uow.Siparisler.AddAsync(siparis, ct), ct);

        var olusan = await GetirAsync(siparis.Id, ct);
        return Sonuc<SiparisDetayDto>.Basari(olusan.Veri!, $"Siparişiniz alındı! Sipariş kodunuz: {siparis.SiparisKodu}");
    }

    public async Task<Sonuc<SiparisTakipDto>> TakipAsync(string siparisKodu, string email, CancellationToken ct = default)
    {
        var kod = siparisKodu.Trim().TrimStart('#').ToUpperInvariant();
        var mail = email.Trim().ToLowerInvariant();

        var siparis = await uow.Siparisler.Query()
            .Include(s => s.SiparisDetaylari).ThenInclude(d => d.Urun)
            .FirstOrDefaultAsync(s => s.SiparisKodu == kod && s.Musteri!.Email == mail, ct);

        if (siparis is null)
            return Sonuc<SiparisTakipDto>.Uyari("Bu bilgilere ait bir sipariş bulunamadı.");

        return Sonuc<SiparisTakipDto>.Basari(new SiparisTakipDto(
            siparis.SiparisKodu, siparis.SiparisTarihi, siparis.SiparisDurumu, siparis.ToplamTutar,
            KalemleriDonustur(siparis)), "Sipariş bulundu.");
    }

    // ---------------------------------------------------------------- Yardımcılar

    private async Task<string> BenzersizKodUretAsync(CancellationToken ct)
    {
        while (true)
        {
            var ek = RandomNumberGenerator.GetString(KodKarakterleri, 5);
            var kod = $"ES-{DateTime.Now:yyMMdd}-{ek}";
            if (!await uow.Siparisler.AnyAsync(s => s.SiparisKodu == kod, ct)) return kod;
        }
    }

    private static List<SiparisKalemDto> KalemleriDonustur(Siparis s) =>
        s.SiparisDetaylari
            .OrderBy(d => d.Id)
            .Select(d => new SiparisKalemDto(d.Id, d.UrunId, d.Urun?.UrunAd ?? "-", d.Urun?.Marka ?? "-",
                d.Urun?.GorselUrl, d.Urun?.Kategori?.KategoriAd, d.Adet, d.BirimFiyat, d.AraToplam))
            .ToList();

    private static SiparisDetayDto DetayaDonustur(Siparis s, MusteriDto musteri) => new(
        s.Id, s.SiparisKodu, s.SiparisTarihi, s.ToplamTutar, s.SiparisDurumu, s.GuncellenmeTarihi,
        s.DuzenleyenYonetici is null ? null : $"{s.DuzenleyenYonetici.Ad} {s.DuzenleyenYonetici.Soyad}",
        musteri, KalemleriDonustur(s));
}

using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Business.Security;
using ElektronikSatis.DataAccess.Abstract;
using ElektronikSatis.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace ElektronikSatis.Business.Concrete;

public class AuthService(IUnitOfWork uow, ISifreHasher hasher, ITokenService tokenService) : IAuthService
{
    private const string GecersizGiris = "Ad, soyad veya şifre hatalı.";

    /// <summary>
    /// Yönetici girişi: Ad (isim), Soyad (soyisim), Şifre (sifre) ve AktifMi alanları doğrulanır.
    /// </summary>
    public async Task<Sonuc<TokenDto>> YoneticiGirisAsync(YoneticiGirisDto dto, CancellationToken ct = default)
    {
        var isim = dto.Isim.Trim();
        var soyisim = dto.Soyisim.Trim();

        // Aynı ad-soyada sahip birden fazla yönetici olabilir; şifresi eşleşen bulunur.
        var adaylar = await uow.Yoneticiler.Query()
            .Include(y => y.Rol)
            .Where(y => y.Ad == isim && y.Soyad == soyisim)
            .ToListAsync(ct);

        var yonetici = adaylar.FirstOrDefault(y => hasher.Dogrula(dto.Sifre, y.SifreHash));
        if (yonetici is null)
            return Sonuc<TokenDto>.Hata(GecersizGiris);

        if (!yonetici.AktifMi)
            return Sonuc<TokenDto>.Uyari("Hesabınız pasif durumdadır. Lütfen sistem yöneticisi ile iletişime geçin.");

        if (yonetici.Rol is { AktifMi: false })
            return Sonuc<TokenDto>.Uyari("Hesabınıza tanımlı rol pasif durumdadır.");

        var token = tokenService.TokenUret(new TokenKullanici(
            yonetici.Id, yonetici.Ad, yonetici.Soyad,
            yonetici.Rol?.RolAd ?? RolAdlari.Yonetici, "Yonetici", yonetici.Email));

        return Sonuc<TokenDto>.Basari(token, $"Hoş geldiniz, {yonetici.Ad} {yonetici.Soyad}!");
    }

    public async Task<Sonuc<TokenDto>> AdminGirisAsync(AdminGirisDto dto, CancellationToken ct = default)
    {
        var kullaniciAdi = dto.KullaniciAdi.Trim();
        var admin = await uow.Adminler.Query(takip: true)
            .Include(a => a.Rol)
            .FirstOrDefaultAsync(a => a.KullaniciAdi == kullaniciAdi, ct);

        if (admin is null || !hasher.Dogrula(dto.Sifre, admin.SifreHash))
            return Sonuc<TokenDto>.Hata("Kullanıcı adı veya şifre hatalı.");

        if (!admin.AktifMi)
            return Sonuc<TokenDto>.Uyari("Admin hesabı pasif durumdadır.");

        admin.SonGirisTarihi = DateTime.Now;
        await uow.SaveChangesAsync(ct);

        var token = tokenService.TokenUret(new TokenKullanici(
            admin.Id, admin.Ad, admin.Soyad,
            admin.Rol?.RolAd ?? RolAdlari.Admin, "Admin", null));

        return Sonuc<TokenDto>.Basari(token, $"Hoş geldiniz, {admin.Ad} {admin.Soyad}!");
    }

    public async Task<Sonuc<TokenDto>> TokenYenileAsync(int kullaniciId, string kullaniciTuru, CancellationToken ct = default)
    {
        TokenKullanici? kullanici = null;

        if (kullaniciTuru == "Yonetici")
        {
            var y = await uow.Yoneticiler.Query().Include(x => x.Rol).FirstOrDefaultAsync(x => x.Id == kullaniciId, ct);
            if (y is null || !y.AktifMi || y.Rol is { AktifMi: false })
                return Sonuc<TokenDto>.Uyari("Hesabınız pasif yapılmış; yeni token verilemez.");
            kullanici = new TokenKullanici(y.Id, y.Ad, y.Soyad, y.Rol?.RolAd ?? RolAdlari.Yonetici, "Yonetici", y.Email);
        }
        else if (kullaniciTuru == "Admin")
        {
            var a = await uow.Adminler.Query().Include(x => x.Rol).FirstOrDefaultAsync(x => x.Id == kullaniciId, ct);
            if (a is null || !a.AktifMi)
                return Sonuc<TokenDto>.Uyari("Admin hesabı pasif; yeni token verilemez.");
            kullanici = new TokenKullanici(a.Id, a.Ad, a.Soyad, a.Rol?.RolAd ?? RolAdlari.Admin, "Admin", null);
        }

        if (kullanici is null)
            return Sonuc<TokenDto>.Hata("Geçersiz oturum.");

        var token = tokenService.TokenUret(kullanici);
        var dakika = Math.Round((token.BitisTarihi.ToUniversalTime() - DateTime.UtcNow).TotalMinutes);
        return Sonuc<TokenDto>.Basari(token, $"Yeni token alındı. {dakika} dakika boyunca işlem yapabilirsiniz.");
    }
}

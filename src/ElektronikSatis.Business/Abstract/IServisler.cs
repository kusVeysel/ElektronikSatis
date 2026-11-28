using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;

namespace ElektronikSatis.Business.Abstract;

// Interface Segregation: her servis yalnızca kendi sorumluluğunu tanımlar.

public interface IAuthService
{
    Task<Sonuc<TokenDto>> YoneticiGirisAsync(YoneticiGirisDto dto, CancellationToken ct = default);
    Task<Sonuc<TokenDto>> AdminGirisAsync(AdminGirisDto dto, CancellationToken ct = default);

    /// <summary>Oturumu açık kullanıcıya şifre sormadan yeni token üretir (hesap hâlâ aktif olmalı).</summary>
    Task<Sonuc<TokenDto>> TokenYenileAsync(int kullaniciId, string kullaniciTuru, CancellationToken ct = default);
}

public interface IKategoriService
{
    Task<IReadOnlyList<KategoriDto>> ListeleAsync(bool sadeceAktif = false, CancellationToken ct = default);
    Task<Sonuc<KategoriDto>> GetirAsync(int id, CancellationToken ct = default);
    Task<Sonuc<KategoriDto>> EkleAsync(KategoriKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<KategoriDto>> GuncelleAsync(int id, KategoriKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default);
    Task<Sonuc> SilAsync(int id, CancellationToken ct = default);
}

public interface IUrunService
{
    Task<SayfaliListe<UrunListeDto>> ListeleAsync(UrunFiltreDto filtre, CancellationToken ct = default);
    Task<IReadOnlyList<UrunListeDto>> OneCikanlarAsync(int adet, CancellationToken ct = default);
    Task<IReadOnlyList<string>> MarkalarAsync(CancellationToken ct = default);
    Task<Sonuc<UrunDetayDto>> GetirAsync(int id, bool sadeceAktif = false, CancellationToken ct = default);
    Task<Sonuc<UrunDetayDto>> EkleAsync(UrunKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<UrunDetayDto>> GuncelleAsync(int id, UrunKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default);
    Task<Sonuc> SilAsync(int id, CancellationToken ct = default);
}

public interface IMusteriService
{
    Task<IReadOnlyList<MusteriDto>> ListeleAsync(string? arama = null, CancellationToken ct = default);
    Task<Sonuc<MusteriDto>> GetirAsync(int id, CancellationToken ct = default);
    Task<Sonuc<MusteriDto>> GuncelleAsync(int id, MusteriKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<bool>> AktiflikDegistirAsync(int id, CancellationToken ct = default);
}

public interface ISiparisService
{
    Task<SayfaliListe<SiparisListeDto>> ListeleAsync(SiparisFiltreDto filtre, CancellationToken ct = default);
    Task<Sonuc<SiparisDetayDto>> GetirAsync(int id, CancellationToken ct = default);
    Task<Sonuc<SiparisDetayDto>> DurumGuncelleAsync(int id, string yeniDurum, int? yoneticiId, CancellationToken ct = default);
    Task<Sonuc<SiparisDetayDto>> GuncelleAsync(int id, SiparisGuncelleDto dto, int? yoneticiId, CancellationToken ct = default);
    Task<Sonuc<SiparisDetayDto>> OlusturAsync(SiparisOlusturDto dto, CancellationToken ct = default);
    Task<Sonuc<SiparisTakipDto>> TakipAsync(string siparisKodu, string email, CancellationToken ct = default);
}

public interface IYoneticiService
{
    Task<IReadOnlyList<YoneticiDto>> ListeleAsync(CancellationToken ct = default);
    Task<Sonuc<YoneticiDto>> GetirAsync(int id, CancellationToken ct = default);
    Task<Sonuc<YoneticiDto>> EkleAsync(YoneticiKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<YoneticiDto>> GuncelleAsync(int id, YoneticiKaydetDto dto, CancellationToken ct = default);
    Task<Sonuc<bool>> AktiflikDegistirAsync(int id, int? islemiYapanYoneticiId, CancellationToken ct = default);
}

public interface IDashboardService
{
    Task<DashboardDto> GetirAsync(CancellationToken ct = default);
}

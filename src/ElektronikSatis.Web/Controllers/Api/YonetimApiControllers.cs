using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Entities.Enums;
using ElektronikSatis.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers.Api;

/// <summary>Yönetici hesapları (yalnızca Admin).</summary>
[Route("api/yoneticiler")]
[Authorize(Roles = RolAdlari.Admin)]
[Tags("Yoneticiler")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class YoneticilerApiController(IYoneticiService yoneticiService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele(CancellationToken ct) => Ok(await yoneticiService.ListeleAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id, CancellationToken ct) => SonucDon(await yoneticiService.GetirAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] YoneticiKaydetDto dto, CancellationToken ct)
    {
        var sonuc = await yoneticiService.EkleAsync(dto, ct);
        return SonucDon(sonuc, v => CreatedAtAction(nameof(Getir), new { id = v.Id }, new ApiCevap(true, sonuc.Mesaj, v)));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, [FromBody] YoneticiKaydetDto dto, CancellationToken ct) =>
        SonucDon(await yoneticiService.GuncelleAsync(id, dto, ct));

    [HttpPatch("{id:int}/aktiflik")]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct) =>
        SonucDon(await yoneticiService.AktiflikDegistirAsync(id, User.YoneticiId(), ct));
}

/// <summary>Yönetim paneli istatistikleri.</summary>
[Route("api/dashboard")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[Tags("Dashboard")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class DashboardApiController(IDashboardService dashboardService) : ApiControllerBase
{
    /// <summary>Özet istatistikler, durum dağılımı ve son 14 günün satışları.</summary>
    [HttpGet]
    [ProducesResponseType<DashboardDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Getir(CancellationToken ct) => Ok(await dashboardService.GetirAsync(ct));

    /// <summary>Token'daki kullanıcı bilgileri.</summary>
    [HttpGet("ben")]
    public IActionResult Ben() => Ok(new
    {
        id = User.KullaniciId(),
        adSoyad = User.AdSoyad(),
        rol = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
        kullaniciTuru = User.FindFirst(Business.Security.OzelClaimler.KullaniciTuru)?.Value
    });
}

using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers.Api;

/// <summary>JWT token üretimi.</summary>
[Route("api/auth")]
[AllowAnonymous]
[Tags("Auth")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class AuthApiController(IAuthService authService) : ApiControllerBase
{
    /// <summary>Yönetici girişi — Ad (isim), Soyad (soyisim), Şifre (sifre) ve AktifMi doğrulanır.</summary>
    /// <remarks>
    /// Örnek istek:
    ///
    ///     POST /api/auth/yonetici-giris
    ///     { "isim": "Ahmet", "soyisim": "Yılmaz", "sifre": "Yonetici123!" }
    ///
    /// </remarks>
    /// <response code="200">Token üretildi.</response>
    /// <response code="400">Ad, soyad veya şifre hatalı.</response>
    /// <response code="422">Hesap pasif.</response>
    [HttpPost("yonetici-giris")]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> YoneticiGiris([FromBody] YoneticiGirisDto dto, CancellationToken ct) =>
        SonucDon(await authService.YoneticiGirisAsync(dto, ct));

    /// <summary>Admin girişi — kullanıcı adı ve şifre ile.</summary>
    /// <remarks>Örnek: <c>{ "kullaniciAdi": "admin", "sifre": "Admin123!" }</c></remarks>
    [HttpPost("admin-giris")]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AdminGiris([FromBody] AdminGirisDto dto, CancellationToken ct) =>
        SonucDon(await authService.AdminGirisAsync(dto, ct));
}

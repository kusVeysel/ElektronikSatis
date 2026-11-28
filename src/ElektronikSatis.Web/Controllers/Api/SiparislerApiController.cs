using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Entities.Enums;
using ElektronikSatis.Web.Infrastructure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers.Api;

/// <summary>Sipariş yönetimi (JWT korumalı).</summary>
[Route("api/siparisler")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[Tags("Siparisler")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class SiparislerApiController(ISiparisService siparisService) : ApiControllerBase
{
    /// <summary>Gelen siparişleri filtreleyerek ve sayfalayarak listeler.</summary>
    /// <param name="filtre">Arama (kod / müşteri), durum, tarih aralığı ve sayfa bilgisi.</param>
    /// <param name="ct">İptal belirteci.</param>
    [HttpGet]
    [ProducesResponseType<SayfaliListe<SiparisListeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] SiparisFiltreDto filtre, CancellationToken ct) =>
        Ok(await siparisService.ListeleAsync(filtre, ct));

    /// <summary>Sipariş durumlarının listesi.</summary>
    [HttpGet("durumlar")]
    [AllowAnonymous]
    public IActionResult Durumlar() =>
        Ok(SiparisDurumlari.Tumu.Select(d => new { deger = d, ad = SiparisDurumlari.GorunenAd(d) }));

    /// <summary>Siparişin müşteri ve ürün detaylarını getirir.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Getir(int id, CancellationToken ct) =>
        SonucDon(await siparisService.GetirAsync(id, ct));

    /// <summary>Sipariş durumunu ve kalem adetlerini günceller.</summary>
    /// <remarks>Kalemlerde <c>adet: 0</c> gönderilen ürün siparişten çıkarılır. Stoklar otomatik güncellenir.</remarks>
    [HttpPut("{id:int}")]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Guncelle(int id, [FromBody] SiparisGuncelleDto dto, CancellationToken ct) =>
        SonucDon(await siparisService.GuncelleAsync(id, dto, User.YoneticiId(), ct));

    /// <summary>Yalnızca sipariş durumunu günceller.</summary>
    /// <remarks>Geçerli değerler: Beklemede, Hazirlaniyor, Kargoda, Tamamlandi, Iptal</remarks>
    [HttpPatch("{id:int}/durum")]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DurumGuncelle(int id, [FromBody] SiparisDurumGuncelleDto dto, CancellationToken ct) =>
        SonucDon(await siparisService.DurumGuncelleAsync(id, dto.SiparisDurumu, User.YoneticiId(), ct));

    /// <summary>Yeni sipariş oluşturur (mağaza / harici istemciler için, herkese açık).</summary>
    [HttpPost]
    [AllowAnonymous]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiCevap>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Olustur([FromBody] SiparisOlusturDto dto, CancellationToken ct)
    {
        var sonuc = await siparisService.OlusturAsync(dto, ct);
        return SonucDon(sonuc, veri => CreatedAtAction(nameof(Getir), new { id = veri.Id }, new ApiCevap(true, sonuc.Mesaj, veri)));
    }

    /// <summary>Sipariş kodu ve e-posta ile sipariş takibi (herkese açık).</summary>
    [HttpGet("takip")]
    [AllowAnonymous]
    public async Task<IActionResult> Takip([FromQuery] string kod, [FromQuery] string email, CancellationToken ct) =>
        SonucDon(await siparisService.TakipAsync(kod, email, ct));
}

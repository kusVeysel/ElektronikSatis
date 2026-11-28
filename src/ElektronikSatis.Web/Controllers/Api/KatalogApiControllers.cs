using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers.Api;

/// <summary>Ürün kataloğu.</summary>
[Route("api/urunler")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[Tags("Urunler")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class UrunlerApiController(IUrunService urunService) : ApiControllerBase
{
    /// <summary>Ürünleri listeler (herkese açık). Ziyaretçiler yalnızca aktif ürünleri görür.</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType<SayfaliListe<UrunListeDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] UrunFiltreDto filtre, CancellationToken ct)
    {
        if (User.Identity?.IsAuthenticated != true) filtre.AktifMi = true;
        return Ok(await urunService.ListeleAsync(filtre, ct));
    }

    /// <summary>Ürün detayı (herkese açık).</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Getir(int id, CancellationToken ct) =>
        SonucDon(await urunService.GetirAsync(id, sadeceAktif: User.Identity?.IsAuthenticated != true, ct));

    /// <summary>Yeni ürün ekler.</summary>
    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] UrunKaydetDto dto, CancellationToken ct)
    {
        var sonuc = await urunService.EkleAsync(dto, ct);
        return SonucDon(sonuc, v => CreatedAtAction(nameof(Getir), new { id = v.Id }, new ApiCevap(true, sonuc.Mesaj, v)));
    }

    /// <summary>Ürünü günceller.</summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, [FromBody] UrunKaydetDto dto, CancellationToken ct) =>
        SonucDon(await urunService.GuncelleAsync(id, dto, ct));

    /// <summary>Ürünü aktif / pasif yapar.</summary>
    [HttpPatch("{id:int}/aktiflik")]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct) =>
        SonucDon(await urunService.AktiflikDegistirAsync(id, ct));

    /// <summary>Ürünü siler (siparişlerde kullanılmamışsa).</summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id, CancellationToken ct) =>
        SonucDon(await urunService.SilAsync(id, ct));
}

/// <summary>Kategori yönetimi.</summary>
[Route("api/kategoriler")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[Tags("Kategoriler")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class KategorilerApiController(IKategoriService kategoriService) : ApiControllerBase
{
    /// <summary>Kategorileri listeler (herkese açık).</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Listele(CancellationToken ct) =>
        Ok(await kategoriService.ListeleAsync(sadeceAktif: User.Identity?.IsAuthenticated != true, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id, CancellationToken ct) => SonucDon(await kategoriService.GetirAsync(id, ct));

    [HttpPost]
    public async Task<IActionResult> Ekle([FromBody] KategoriKaydetDto dto, CancellationToken ct)
    {
        var sonuc = await kategoriService.EkleAsync(dto, ct);
        return SonucDon(sonuc, v => CreatedAtAction(nameof(Getir), new { id = v.Id }, new ApiCevap(true, sonuc.Mesaj, v)));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, [FromBody] KategoriKaydetDto dto, CancellationToken ct) =>
        SonucDon(await kategoriService.GuncelleAsync(id, dto, ct));

    [HttpPatch("{id:int}/aktiflik")]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct) =>
        SonucDon(await kategoriService.AktiflikDegistirAsync(id, ct));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Sil(int id, CancellationToken ct) => SonucDon(await kategoriService.SilAsync(id, ct));
}

/// <summary>Müşteri yönetimi.</summary>
[Route("api/musteriler")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[Tags("Musteriler")] // Swagger grubu; sınıf adı Api ekli ki MVC paneli ile adres üretimi çakışmasın
public class MusterilerApiController(IMusteriService musteriService) : ApiControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] string? arama, CancellationToken ct) =>
        Ok(await musteriService.ListeleAsync(arama, ct));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Getir(int id, CancellationToken ct) => SonucDon(await musteriService.GetirAsync(id, ct));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Guncelle(int id, [FromBody] MusteriKaydetDto dto, CancellationToken ct) =>
        SonucDon(await musteriService.GuncelleAsync(id, dto, ct));

    [HttpPatch("{id:int}/aktiflik")]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct) =>
        SonucDon(await musteriService.AktiflikDegistirAsync(id, ct));
}

using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Entities.Enums;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

public class KategorilerController(IKategoriService kategoriService) : PanelControllerBase
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await kategoriService.ListeleAsync(ct: ct));

    /// <summary>Modal form: id yoksa ekler, varsa günceller.</summary>
    [HttpPost]
    public async Task<IActionResult> Kaydet(int? id, KategoriKaydetDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.Hata(ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Form geçersiz.");
            return RedirectToAction(nameof(Index));
        }

        var sonuc = id is > 0
            ? await kategoriService.GuncelleAsync(id.Value, dto, ct)
            : await kategoriService.EkleAsync(dto, ct);
        this.Bildir(sonuc);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct)
    {
        var sonuc = await kategoriService.AktiflikDegistirAsync(id, ct);
        return this.BildirimJson(sonuc, new { aktif = sonuc.Veri });
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id, CancellationToken ct) =>
        this.BildirimJson(await kategoriService.SilAsync(id, ct));
}

public class MusterilerController(IMusteriService musteriService) : PanelControllerBase
{
    public async Task<IActionResult> Index(string? arama, CancellationToken ct)
    {
        ViewData["Arama"] = arama;
        return View(await musteriService.ListeleAsync(arama, ct));
    }

    [HttpPost]
    public async Task<IActionResult> Kaydet(int id, MusteriKaydetDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.Hata(ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Form geçersiz.");
            return RedirectToAction(nameof(Index));
        }
        this.Bildir(await musteriService.GuncelleAsync(id, dto, ct));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct)
    {
        var sonuc = await musteriService.AktiflikDegistirAsync(id, ct);
        return this.BildirimJson(sonuc, new { aktif = sonuc.Veri });
    }
}

[Authorize(Roles = RolAdlari.Admin)]
public class YoneticilerController(IYoneticiService yoneticiService) : PanelControllerBase
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await yoneticiService.ListeleAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Kaydet(int? id, YoneticiKaydetDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.Hata(ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Form geçersiz.");
            return RedirectToAction(nameof(Index));
        }

        var sonuc = id is > 0
            ? await yoneticiService.GuncelleAsync(id.Value, dto, ct)
            : await yoneticiService.EkleAsync(dto, ct);
        this.Bildir(sonuc);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct)
    {
        var sonuc = await yoneticiService.AktiflikDegistirAsync(id, User.YoneticiId(), ct);
        return this.BildirimJson(sonuc, new { aktif = sonuc.Veri });
    }
}

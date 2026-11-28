using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using ElektronikSatis.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

public class UrunlerController(IUrunService urunService, IKategoriService kategoriService, IGorselYukleyici gorselYukleyici)
    : PanelControllerBase
{
    public async Task<IActionResult> Index([FromQuery] UrunFiltreDto filtre, CancellationToken ct)
    {
        filtre.SayfaBoyutu = 10;
        var urunler = await urunService.ListeleAsync(filtre, ct);
        return View(new UrunListeVm(urunler, filtre, await kategoriService.ListeleAsync(ct: ct)));
    }

    [HttpGet]
    public async Task<IActionResult> Ekle(CancellationToken ct) =>
        View("Form", new UrunFormVm { Kategoriler = await kategoriService.ListeleAsync(ct: ct) });

    [HttpPost]
    public async Task<IActionResult> Ekle(UrunFormVm vm, CancellationToken ct)
    {
        if (!await GorseliIsleAsync(vm, ct) || !ModelState.IsValid)
            return await FormuTekrarGoster(vm, ct);

        var sonuc = await urunService.EkleAsync(vm.Urun, ct);
        this.Bildir(sonuc);
        return sonuc.Basarili ? RedirectToAction(nameof(Index)) : await FormuTekrarGoster(vm, ct, bildirimVar: true);
    }

    [HttpGet]
    public async Task<IActionResult> Duzenle(int id, CancellationToken ct)
    {
        var sonuc = await urunService.GetirAsync(id, ct: ct);
        if (!sonuc.Basarili)
        {
            this.Bildir(sonuc);
            return RedirectToAction(nameof(Index));
        }

        var u = sonuc.Veri!;
        return View("Form", new UrunFormVm
        {
            Id = id,
            Kategoriler = await kategoriService.ListeleAsync(ct: ct),
            Urun = new UrunKaydetDto
            {
                KategoriId = u.KategoriId, UrunAd = u.UrunAd, Marka = u.Marka, Model = u.Model, Fiyat = u.Fiyat,
                StokAdedi = u.StokAdedi, Aciklama = u.Aciklama, GorselUrl = u.GorselUrl, AktifMi = u.AktifMi
            }
        });
    }

    [HttpPost]
    public async Task<IActionResult> Duzenle(int id, UrunFormVm vm, CancellationToken ct)
    {
        vm.Id = id;
        if (!await GorseliIsleAsync(vm, ct) || !ModelState.IsValid)
            return await FormuTekrarGoster(vm, ct);

        var sonuc = await urunService.GuncelleAsync(id, vm.Urun, ct);
        this.Bildir(sonuc);
        return sonuc.Basarili ? RedirectToAction(nameof(Index)) : await FormuTekrarGoster(vm, ct, bildirimVar: true);
    }

    [HttpPost]
    public async Task<IActionResult> AktiflikDegistir(int id, CancellationToken ct)
    {
        var sonuc = await urunService.AktiflikDegistirAsync(id, ct);
        return this.BildirimJson(sonuc, new { aktif = sonuc.Veri });
    }

    [HttpPost]
    public async Task<IActionResult> Sil(int id, CancellationToken ct) =>
        this.BildirimJson(await urunService.SilAsync(id, ct));

    private async Task<bool> GorseliIsleAsync(UrunFormVm vm, CancellationToken ct)
    {
        if (vm.Gorsel is null) return true;

        var sonuc = await gorselYukleyici.YukleAsync(vm.Gorsel, ct);
        if (!sonuc.Basarili)
        {
            this.Bildir(sonuc);
            return false;
        }
        vm.Urun.GorselUrl = sonuc.Veri;
        ModelState.Remove("Urun.GorselUrl");
        return true;
    }

    private async Task<IActionResult> FormuTekrarGoster(UrunFormVm vm, CancellationToken ct, bool bildirimVar = false)
    {
        if (!bildirimVar && !ModelState.IsValid)
            this.Hata("Lütfen formdaki hataları düzeltin.");
        vm.Kategoriler = await kategoriService.ListeleAsync(ct: ct);
        return View("Form", vm);
    }
}

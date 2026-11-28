using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using ElektronikSatis.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers;

public class MagazaController(IUrunService urunService, IKategoriService kategoriService, ISepetService sepet) : Controller
{
    public async Task<IActionResult> Index([FromQuery] UrunFiltreDto filtre, CancellationToken ct)
    {
        filtre.AktifMi = true; // Ziyaretçi yalnızca satıştaki ürünleri görür
        filtre.SayfaBoyutu = 12;

        var urunler = await urunService.ListeleAsync(filtre, ct);
        var kategoriler = await kategoriService.ListeleAsync(sadeceAktif: true, ct);
        var markalar = await urunService.MarkalarAsync(ct);
        return View(new MagazaVm(urunler, kategoriler, markalar, filtre));
    }

    public async Task<IActionResult> Urun(int id, CancellationToken ct)
    {
        var sonuc = await urunService.GetirAsync(id, sadeceAktif: true, ct);
        if (!sonuc.Basarili)
        {
            this.Uyari("Ürün bulunamadı veya artık satışta değil.");
            return RedirectToAction(nameof(Index));
        }

        var urun = sonuc.Veri!;
        var benzerler = await urunService.ListeleAsync(
            new UrunFiltreDto { KategoriId = urun.KategoriId, AktifMi = true, SayfaBoyutu = 5 }, ct);
        var sepettekiAdet = sepet.Kalemler().FirstOrDefault(k => k.UrunId == id)?.Adet ?? 0;

        return View(new UrunSayfasiVm(urun, benzerler.Kayitlar.Where(u => u.Id != id).Take(4).ToList(), sepettekiAdet));
    }
}

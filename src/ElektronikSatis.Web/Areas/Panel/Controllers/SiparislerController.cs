using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Entities.Enums;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

public class SiparislerController(ISiparisService siparisService, IDashboardService dashboardService) : PanelControllerBase
{
    public async Task<IActionResult> Index([FromQuery] SiparisFiltreDto filtre, CancellationToken ct)
    {
        filtre.SayfaBoyutu = 10;
        var siparisler = await siparisService.ListeleAsync(filtre, ct);
        var ozet = await dashboardService.GetirAsync(ct);
        var sayilar = ozet.DurumDagilimi.ToDictionary(d => d.Durum, d => d.Adet);
        return View(new SiparisListeVm(siparisler, filtre, sayilar));
    }

    public async Task<IActionResult> Detay(int id, CancellationToken ct)
    {
        var sonuc = await siparisService.GetirAsync(id, ct);
        if (!sonuc.Basarili)
        {
            this.Bildir(sonuc);
            return RedirectToAction(nameof(Index));
        }
        return View(sonuc.Veri);
    }

    /// <summary>Detay sayfasındaki form: durum + kalem adetleri.</summary>
    [HttpPost]
    public async Task<IActionResult> Guncelle(int id, SiparisGuncelleDto dto, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            this.Hata("Form bilgileri geçersiz. Lütfen kontrol edin.");
            return RedirectToAction(nameof(Detay), new { id });
        }

        var sonuc = await siparisService.GuncelleAsync(id, dto, User.YoneticiId(), ct);
        this.Bildir(sonuc);
        return RedirectToAction(nameof(Detay), new { id });
    }

    /// <summary>Listeden hızlı durum değişikliği (AJAX).</summary>
    [HttpPost]
    public async Task<IActionResult> DurumGuncelle(int id, string durum, CancellationToken ct)
    {
        var sonuc = await siparisService.DurumGuncelleAsync(id, durum, User.YoneticiId(), ct);
        return this.BildirimJson(sonuc, sonuc.Basarili
            ? new
            {
                durum = sonuc.Veri!.SiparisDurumu,
                durumAd = SiparisDurumlari.GorunenAd(sonuc.Veri.SiparisDurumu),
                rozet = Format.DurumRozeti(sonuc.Veri.SiparisDurumu),
                ikon = Format.DurumIkonu(sonuc.Veri.SiparisDurumu),
                toplam = Format.Para(sonuc.Veri.ToplamTutar)
            }
            : null);
    }
}

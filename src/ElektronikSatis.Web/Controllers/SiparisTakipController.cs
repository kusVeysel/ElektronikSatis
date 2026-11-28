using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers;

public class SiparisTakipController(ISiparisService siparisService) : Controller
{
    public async Task<IActionResult> Index(string? kod, string? email, CancellationToken ct)
    {
        var vm = new SiparisTakipVm { Kod = kod, Email = email };
        if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(email))
            return View(vm);

        var sonuc = await siparisService.TakipAsync(kod, email, ct);
        if (sonuc.Basarili) vm.Sonuc = sonuc.Veri;
        else this.TempData.Bildir("warning", sonuc.Mesaj);

        return View(vm);
    }
}

using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers;

public class HomeController(IUrunService urunService, IKategoriService kategoriService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var oneCikanlar = await urunService.OneCikanlarAsync(8, ct);
        var yeniler = await urunService.ListeleAsync(new UrunFiltreDto { AktifMi = true, SayfaBoyutu = 4, Siralama = "yeni" }, ct);
        var kategoriler = await kategoriService.ListeleAsync(sadeceAktif: true, ct);
        return View(new AnaSayfaVm(oneCikanlar, yeniler.Kayitlar, kategoriler));
    }

    [Route("Home/Hata")]
    public IActionResult Hata(int? kod)
    {
        var vm = kod switch
        {
            404 => new HataVm(404, "Sayfa bulunamadı", "Aradığınız sayfa taşınmış veya hiç var olmamış olabilir."),
            403 => new HataVm(403, "Erişim engellendi", "Bu sayfayı görüntüleme yetkiniz yok."),
            _ => new HataVm(kod ?? 500, "Bir şeyler ters gitti", "Beklenmeyen bir hata oluştu. Lütfen daha sonra tekrar deneyin.")
        };
        Response.StatusCode = vm.Kod;
        return View(vm);
    }
}

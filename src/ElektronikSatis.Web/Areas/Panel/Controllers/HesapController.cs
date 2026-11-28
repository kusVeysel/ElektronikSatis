using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

[AllowAnonymous]
[TokenGerekmez]
public class HesapController(IAuthService authService) : PanelControllerBase
{
    [HttpGet]
    public IActionResult Giris(string? returnUrl)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Dashboard");
        return View(new GirisVm { ReturnUrl = returnUrl });
    }

    [HttpPost]
    public async Task<IActionResult> YoneticiGiris([Bind(Prefix = "Yonetici")] YoneticiGirisDto dto, string? returnUrl, CancellationToken ct)
    {
        var vm = new GirisVm { Yonetici = dto, ReturnUrl = returnUrl, AktifSekme = "yonetici" };
        if (!ModelState.IsValid)
        {
            this.Uyari("Lütfen ad, soyad ve şifre alanlarını doldurun.");
            return View(nameof(Giris), vm);
        }

        return await GirisSonucu(await authService.YoneticiGirisAsync(dto, ct), vm);
    }

    [HttpPost]
    public async Task<IActionResult> AdminGiris([Bind(Prefix = "Admin")] AdminGirisDto dto, string? returnUrl, CancellationToken ct)
    {
        var vm = new GirisVm { Admin = dto, ReturnUrl = returnUrl, AktifSekme = "admin" };
        if (!ModelState.IsValid)
        {
            this.Uyari("Lütfen kullanıcı adı ve şifre alanlarını doldurun.");
            return View(nameof(Giris), vm);
        }

        return await GirisSonucu(await authService.AdminGirisAsync(dto, ct), vm);
    }

    [HttpPost]
    public async Task<IActionResult> Cikis()
    {
        await PanelOturum.OturumKapatAsync(HttpContext);
        this.Bilgi("Oturumunuz güvenli şekilde kapatıldı.");
        return RedirectToAction(nameof(Giris));
    }

    [HttpGet]
    public IActionResult ErisimEngellendi()
    {
        this.Hata("Bu sayfaya erişim yetkiniz bulunmuyor.");
        return RedirectToAction("Index", "Dashboard");
    }

    private async Task<IActionResult> GirisSonucu(Sonuc<TokenDto> sonuc, GirisVm vm)
    {
        if (!sonuc.Basarili)
        {
            this.Bildir(sonuc);
            return View(nameof(Giris), vm);
        }

        // Giriş yalnızca oturum açar; işlem yapmak için token panelden ayrıca alınır.
        await PanelOturum.OturumAcAsync(HttpContext, sonuc.Veri!);
        Response.Cookies.Delete(JwtCookie.Ad); // önceki oturumdan kalan token varsa temizle
        this.Bildir(sonuc);
        this.Bilgi("Görüntüleme serbest. Kaydetme, silme, aktif/pasif gibi işlemler için üst menüden \"Token al\" butonuna basın.");

        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
            return LocalRedirect(vm.ReturnUrl);
        return RedirectToAction("Index", "Dashboard");
    }
}

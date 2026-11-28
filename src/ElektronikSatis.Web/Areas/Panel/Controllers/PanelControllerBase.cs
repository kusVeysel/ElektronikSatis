using ElektronikSatis.Entities.Enums;
using Microsoft.AspNetCore.Authorization;
using ElektronikSatis.Web.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

/// <summary>
/// Yönetim paneli controller'larının tabanı:
/// sayfaları görmek için oturum (giriş) yeterlidir; değiştirici her işlem (POST) için ayrıca
/// geçerli bir JWT gerekir (TokenGerekliFilter). Tüm POST'larda CSRF (antiforgery) doğrulaması yapılır.
/// </summary>
[Area("Panel")]
[Authorize(Roles = RolAdlari.AdminVeYonetici)]
[AutoValidateAntiforgeryToken]
[TypeFilter(typeof(TokenGerekliFilter))]
public abstract class PanelControllerBase : Controller;

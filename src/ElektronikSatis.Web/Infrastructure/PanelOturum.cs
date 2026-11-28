using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Security;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ElektronikSatis.Web.Infrastructure;

/// <summary>
/// Panelde iki katmanlı kimlik:
/// <list type="bullet">
/// <item><b>Oturum</b> (cookie, 8 saat): giriş yapıldığını gösterir, sayfaları görüntülemeye yeter.</item>
/// <item><b>Token</b> (JWT, kısa ömürlü): "Token al" ile alınır; kaydetme, silme, aktif/pasif gibi her
/// değiştirici işlem (POST) için zorunludur. Süresi dolunca kullanıcı atılmaz, işlem Toastr hatasıyla reddedilir.</item>
/// </list>
/// </summary>
public static class PanelOturum
{
    public const string Sema = "PanelOturum";
    public const string CookieAdi = "ElektronikSatis.Oturum";
    public const string AkilliSema = "Akilli";

    /// <summary>Giriş başarılı olunca oturum cookie'si açılır (token VERİLMEZ).</summary>
    public static Task OturumAcAsync(HttpContext http, TokenDto girisToken)
    {
        // Kullanıcı bilgileri (Id, ad, rol, tür) giriş servisinin ürettiği claim'lerden alınır
        var haric = new HashSet<string> { "jti", "nbf", "exp", "iat", "iss", "aud", "sub" };
        var claimler = new JwtSecurityTokenHandler().ReadJwtToken(girisToken.Token).Claims
            .Where(c => !haric.Contains(c.Type))
            .Select(c => new Claim(c.Type, c.Value));

        var kimlik = new ClaimsIdentity(claimler, Sema, ClaimTypes.Name, ClaimTypes.Role);
        return http.SignInAsync(Sema, new ClaimsPrincipal(kimlik));
    }

    public static async Task OturumKapatAsync(HttpContext http)
    {
        http.Response.Cookies.Delete(JwtCookie.Ad);
        await http.SignOutAsync(Sema);
    }
}

public static class JwtCookie
{
    public const string Ad = "ElektronikSatis.Token";

    public static void Yaz(HttpResponse response, TokenDto token, bool https) =>
        // HttpOnly: JavaScript okuyamaz (XSS koruması). Süresi dolan token silinmez ki
        // Token sayfasında "süresi dolmuş token" incelenebilsin; zaten sunucu tarafından reddedilir.
        response.Cookies.Append(Ad, token.Token, new CookieOptions
        {
            HttpOnly = true,
            Secure = https,
            SameSite = SameSiteMode.Strict,
            IsEssential = true
        });

    /// <summary>Cookie'deki token'ın durumu (imza doğrulaması yapmaz; sadece arayüz göstergesi içindir).</summary>
    public static TokenDurumu Durum(HttpRequest request)
    {
        if (!request.Cookies.TryGetValue(Ad, out var deger) || string.IsNullOrWhiteSpace(deger))
            return new TokenDurumu(false, 0, null);
        try
        {
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(deger);
            var kalan = (long)Math.Max(0, Math.Floor((jwt.ValidTo - DateTime.UtcNow).TotalSeconds));
            return new TokenDurumu(true, kalan, jwt);
        }
        catch (ArgumentException)
        {
            return new TokenDurumu(false, 0, null);
        }
    }
}

public record TokenDurumu(bool Var, long KalanSaniye, JwtSecurityToken? Jwt)
{
    public bool Gecerli => Var && KalanSaniye > 0;
}

/// <summary>Bu action/controller token istemez (giriş, çıkış, token alma, token demo).</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class TokenGerekmezAttribute : Attribute;

/// <summary>
/// Paneldeki tüm değiştirici isteklerde (GET dışı) geçerli bir JWT arar.
/// Token yok / süresi dolmuş / kurcalanmış / başka kullanıcıya ait ise işlem yapılmaz ve Toastr hatası döner.
/// </summary>
public sealed class TokenGerekliFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        var muaf = HttpMethods.IsGet(http.Request.Method) || HttpMethods.IsHead(http.Request.Method) ||
                   context.ActionDescriptor.EndpointMetadata.OfType<TokenGerekmezAttribute>().Any();
        if (muaf)
        {
            await next();
            return;
        }

        var sonuc = await http.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);
        string? hata = null;

        if (!sonuc.Succeeded)
        {
            var durum = JwtCookie.Durum(http.Request);
            hata = !http.Request.Cookies.ContainsKey(JwtCookie.Ad)
                ? "Bu işlem için token gerekli. Üst menüdeki \"Token al\" butonuna basın."
                : durum is { Var: true, Gecerli: false }
                    ? "Token süresi doldu! İşlem yapılmadı. \"Token al\" ile yeni token alıp tekrar deneyin."
                    : "Token geçersiz (imza doğrulanamadı). \"Token al\" ile yeni token alın.";
        }
        else
        {
            // Token, oturumu açık kullanıcıya mı ait?
            var t = sonuc.Principal!;
            var o = http.User;
            if (t.FindFirstValue(ClaimTypes.NameIdentifier) != o.FindFirstValue(ClaimTypes.NameIdentifier) ||
                t.FindFirstValue(OzelClaimler.KullaniciTuru) != o.FindFirstValue(OzelClaimler.KullaniciTuru))
                hata = "Token başka bir kullanıcıya ait. Yeni token alın.";
        }

        if (hata is null)
        {
            await next();
            return;
        }

        if (http.Request.IsAjaxIstegi())
        {
            context.Result = new JsonResult(new { basarili = false, tur = "error", baslik = "Token", mesaj = hata, tokenGerekli = true })
            { StatusCode = StatusCodes.Status401Unauthorized };
            return;
        }

        // Normal form gönderimi: geldiği sayfaya geri dön, Toastr ile hatayı göster
        if (context.Controller is Controller c) c.Hata(hata);
        var geri = http.Request.Headers.Referer.ToString();
        context.Result = !string.IsNullOrEmpty(geri) && Uri.TryCreate(geri, UriKind.Absolute, out var u) && u.Host == http.Request.Host.Host
            ? new RedirectResult(u.PathAndQuery)
            : new RedirectResult(http.Request.Path);
    }
}

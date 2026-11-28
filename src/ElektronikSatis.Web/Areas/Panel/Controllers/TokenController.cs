using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Security;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Areas.Panel.Controllers;

/// <summary>
/// Oturumdaki JWT'nin içeriğini gösteren ve token mantığını canlı olarak deneyen eğitim sayfası.
/// Güvenlik: Token'ın imza kısmı hiçbir zaman tarayıcıya gönderilmez (HttpOnly korumasını bozmamak için).
/// </summary>
public class TokenController(IHttpClientFactory httpClientFactory, IAuthService authService) : PanelControllerBase
{
    private static readonly JsonSerializerOptions Girintili = new() { WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    private static readonly Dictionary<string, string> ClaimAciklamalari = new()
    {
        ["sub"] = "Subject — token'ın sahibi olan kullanıcının Id'si",
        ["jti"] = "JWT Id — her token'a özel benzersiz kimlik",
        ["nameidentifier"] = "Kullanıcı Id'si (ASP.NET Core standart claim'i)",
        ["name"] = "Ad Soyad — panelde gösterilen isim",
        ["givenname"] = "Ad",
        ["surname"] = "Soyad",
        ["role"] = "Rol — [Authorize(Roles = ...)] kontrolleri bu değere bakar",
        ["kullanici_turu"] = "Uygulamaya özel claim: Yönetici mi, Admin mi?",
        ["emailaddress"] = "E-posta",
        ["nbf"] = "Not Before — bu zamandan önce token geçersizdir",
        ["exp"] = "Expiration — token'ın son geçerlilik zamanı",
        ["iat"] = "Issued At — üretildiği zaman",
        ["iss"] = "Issuer — token'ı üreten sistem (doğrulanır)",
        ["aud"] = "Audience — token'ın hangi uygulama için üretildiği (doğrulanır)"
    };

    /// <summary>
    /// Oturumu açık kullanıcıya yeni bir JWT verir. 5 dakikalık sayım bu an başlar.
    /// Şifre tekrar sorulmaz; hesabın hâlâ aktif olduğu veritabanından kontrol edilir.
    /// </summary>
    [HttpPost]
    [TokenGerekmez]
    public async Task<IActionResult> Al(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
            return Unauthorized();

        var sonuc = await authService.TokenYenileAsync(id, User.FindFirstValue(OzelClaimler.KullaniciTuru) ?? "", ct);
        if (!sonuc.Basarili)
        {
            // Hesap pasif yapıldıysa oturum da kapatılır
            await PanelOturum.OturumKapatAsync(HttpContext);
            return this.BildirimJson(sonuc, new { cikisYapildi = true });
        }

        JwtCookie.Yaz(Response, sonuc.Veri!, Request.IsHttps);
        var kalan = (long)Math.Floor((sonuc.Veri!.BitisTarihi - DateTime.UtcNow).TotalSeconds);
        return this.BildirimJson(sonuc, new { kalanSaniye = kalan });
    }

    public IActionResult Index()
    {
        var durum = JwtCookie.Durum(Request);
        if (durum.Jwt is null)
            return View((TokenSayfasiVm?)null);

        var token = Request.Cookies[JwtCookie.Ad]!;
        var jwt = durum.Jwt;
        var parcalar = token.Split('.');

        string Zaman(object? deger) =>
            long.TryParse(deger?.ToString(), out var unix)
                ? DateTimeOffset.FromUnixTimeSeconds(unix).ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss")
                : "";

        var claimler = jwt.Payload.Select(kv =>
        {
            var kisaAd = kv.Key.Split('/').Last();
            var deger = kv.Value?.ToString() ?? "";
            if (kisaAd is "nbf" or "exp" or "iat") deger = $"{deger}  ({Zaman(kv.Value)})";
            return new TokenClaimVm(kv.Key, kisaAd, deger, ClaimAciklamalari.GetValueOrDefault(kisaAd, ""));
        }).ToList();

        var vm = new TokenSayfasiVm(
            HeaderB64: parcalar[0],
            PayloadB64: parcalar[1],
            ImzaMaskeli: parcalar[2][..6] + "•••••••••••• (güvenlik için gizlendi)",
            HeaderJson: JsonSerializer.Serialize(JsonNode.Parse(Base64UrlCoz(parcalar[0])), Girintili),
            PayloadJson: JsonSerializer.Serialize(JsonNode.Parse(Base64UrlCoz(parcalar[1])), Girintili),
            Claimler: claimler,
            Baslangic: jwt.ValidFrom.ToLocalTime(),
            Bitis: jwt.ValidTo.ToLocalTime(),
            Algoritma: jwt.Header.Alg,
            ToplamUzunluk: token.Length);

        return View(vm);
    }

    /// <summary>
    /// Sunucu, kendi API'sine (/api/dashboard/ben) seçilen senaryodaki token ile istek atar ve sonucu döner.
    /// </summary>
    [HttpPost]
    [TokenGerekmez] // Süresi dolmuş token ile de denenebilsin (sonuç 401 olarak gösterilir)
    public async Task<IActionResult> Dene(string senaryo, CancellationToken ct)
    {
        if (!Request.Cookies.TryGetValue(JwtCookie.Ad, out var token))
            return Json(new { hata = "Henüz token almadınız. Önce \"Token al\" butonuna basın." });
        var suresiDolmus = !JwtCookie.Durum(Request).Gecerli;

        var parcalar = token.Split('.');
        string? gonderilecek;
        string aciklama;

        switch (senaryo)
        {
            case "gecerli":
                gonderilecek = token;
                aciklama = suresiDolmus
                    ? "İmza doğru ama token'ın süresi dolmuş (exp geçmiş) → 401. \"Token al\" ile yenileyin."
                    : "İmza, süre, issuer ve audience doğrulandı → istek kabul edildi ve claim'ler okundu.";
                break;
            case "tokensiz":
                gonderilecek = null;
                aciklama = "Authorization header'ı yok → kimlik doğrulanamadı, 401 Unauthorized.";
                break;
            case "kurcalanmis":
                // Saldırgan gibi davran: başka bir kullanıcıya (Id 999) Admin rolüyle bürün, orijinal imzayı koru.
                // Id her zaman değiştiği için içerik orijinalinden kesinlikle farklı olur (Admin oturumunda bile).
                var payload = JsonNode.Parse(Base64UrlCoz(parcalar[1]))!.AsObject();
                payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] = "Admin";
                payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] = "999";
                payload["sub"] = "999";
                gonderilecek = $"{parcalar[0]}.{Base64UrlKodla(payload.ToJsonString())}.{parcalar[2]}";
                aciklama = "Kullanıcı Id'si 999 ve rol 'Admin' yapıldı ama imza artık içerikle uyuşmuyor → sahte token reddedildi.";
                break;
            case "imzasiz":
                gonderilecek = $"{parcalar[0]}.{parcalar[1]}.";
                aciklama = "İmza kısmı silindi → sunucu imzasız token kabul etmez, 401.";
                break;
            default:
                return BadRequest();
        }

        var istemci = httpClientFactory.CreateClient();
        var istek = new HttpRequestMessage(HttpMethod.Get, $"{Request.Scheme}://{Request.Host}/api/dashboard/ben");
        if (gonderilecek is not null)
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", gonderilecek);

        var sure = System.Diagnostics.Stopwatch.StartNew();
        using var cevap = await istemci.SendAsync(istek, ct);
        var govde = await cevap.Content.ReadAsStringAsync(ct);
        sure.Stop();

        string? guzelGovde = null;
        if (!string.IsNullOrWhiteSpace(govde))
        {
            try { guzelGovde = JsonSerializer.Serialize(JsonNode.Parse(govde), Girintili); }
            catch (JsonException) { guzelGovde = govde; }
        }

        // Açıklama beklentiye değil, gerçek sonuca dayansın
        var beklenenBasari = senaryo == "gecerli" && !suresiDolmus;
        if (cevap.IsSuccessStatusCode != beklenenBasari)
            aciklama = $"Beklenmeyen sonuç: {(int)cevap.StatusCode} döndü. Token doğrulama yapılandırmasını kontrol edin!";

        return Json(new
        {
            durumKodu = (int)cevap.StatusCode,
            durumAdi = cevap.StatusCode.ToString(),
            basarili = cevap.IsSuccessStatusCode,
            sureMs = sure.ElapsedMilliseconds,
            // Görüntü için: imza her zaman maskelenir
            authorizationHeader = gonderilecek is null ? "(gönderilmedi)" : "Bearer " + Maskele(gonderilecek),
            wwwAuthenticate = cevap.Headers.WwwAuthenticate.ToString(),
            govde = guzelGovde,
            aciklama
        });
    }

    private static string Maskele(string token)
    {
        var p = token.Split('.');
        var imza = p.Length > 2 && p[2].Length > 0 ? p[2][..Math.Min(6, p[2].Length)] + "•••" : "(boş)";
        return $"{Kisalt(p[0])}.{Kisalt(p[1])}.{imza}";
    }

    private static string Kisalt(string s) => s.Length <= 14 ? s : s[..14] + "…";

    private static string Base64UrlCoz(string s)
    {
        s = s.Replace('-', '+').Replace('_', '/');
        s = s.PadRight(s.Length + (4 - s.Length % 4) % 4, '=');
        return Encoding.UTF8.GetString(Convert.FromBase64String(s));
    }

    private static string Base64UrlKodla(string s) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(s)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}

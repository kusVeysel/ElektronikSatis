using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Business.Security;
using ElektronikSatis.Entities.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace ElektronikSatis.Web.Infrastructure;

/// <summary>Arayüzde gösterilecek Toastr bildirimi.</summary>
public record Bildirim(string Tur, string Mesaj, string? Baslik = null);

/// <summary>
/// Controller'lardan Toastr bildirimi göndermeyi kolaylaştırır.
/// Bildirimler TempData ile bir sonraki sayfaya (PRG deseni) taşınır.
/// </summary>
public static class BildirimExtensions
{
    public const string TempDataAnahtari = "Bildirimler";

    public static string ToastrTuru(this SonucTuru tur) => tur switch
    {
        SonucTuru.Basari => "success",
        SonucTuru.Bilgi => "info",
        SonucTuru.Uyari => "warning",
        _ => "error"
    };

    public static void Bildir(this ITempDataDictionary tempData, string tur, string mesaj, string? baslik = null)
    {
        var liste = tempData.Peek(TempDataAnahtari) is string json
            ? JsonSerializer.Deserialize<List<Bildirim>>(json) ?? []
            : [];
        liste.Add(new Bildirim(tur, mesaj, baslik));
        tempData[TempDataAnahtari] = JsonSerializer.Serialize(liste);
    }

    public static void Bildir(this Controller c, Sonuc sonuc) => c.TempData.Bildir(sonuc.Tur.ToastrTuru(), sonuc.Mesaj);
    public static void Basari(this Controller c, string mesaj) => c.TempData.Bildir("success", mesaj);
    public static void Uyari(this Controller c, string mesaj) => c.TempData.Bildir("warning", mesaj);
    public static void Hata(this Controller c, string mesaj) => c.TempData.Bildir("error", mesaj);
    public static void Bilgi(this Controller c, string mesaj) => c.TempData.Bildir("info", mesaj);

    public static IReadOnlyList<Bildirim> BildirimleriAl(this ITempDataDictionary tempData) =>
        tempData[TempDataAnahtari] is string json
            ? JsonSerializer.Deserialize<List<Bildirim>>(json) ?? []
            : [];

    /// <summary>AJAX çağrıları için Toastr uyumlu JSON cevabı.</summary>
    public static JsonResult BildirimJson(this Controller c, Sonuc sonuc, object? veri = null) =>
        c.Json(new { basarili = sonuc.Basarili, tur = sonuc.Tur.ToastrTuru(), mesaj = sonuc.Mesaj, veri });
}

public static class KullaniciExtensions
{
    public static int? KullaniciId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public static bool YoneticiMi(this ClaimsPrincipal user) =>
        user.FindFirstValue(OzelClaimler.KullaniciTuru) == "Yonetici";

    /// <summary>Sipariş düzenleyen olarak kaydedilecek yönetici Id'si (Admin girişlerinde null).</summary>
    public static int? YoneticiId(this ClaimsPrincipal user) => user.YoneticiMi() ? user.KullaniciId() : null;

    public static string AdSoyad(this ClaimsPrincipal user) => user.Identity?.Name ?? "Kullanıcı";

    public static string BasHarfler(this ClaimsPrincipal user)
    {
        var ad = user.FindFirstValue(ClaimTypes.GivenName) ?? "";
        var soyad = user.FindFirstValue(ClaimTypes.Surname) ?? "";
        return $"{ad.FirstOrDefault()}{soyad.FirstOrDefault()}".ToUpper(new CultureInfo("tr-TR"));
    }
}

/// <summary>Görünümlerde kullanılan biçimlendirme yardımcıları.</summary>
public static class Format
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static string Para(double tutar) => tutar.ToString("C2", Tr);
    public static string ParaKisa(double tutar) => tutar.ToString("C0", Tr);
    public static string Sayi(double sayi) => sayi.ToString("N0", Tr);
    public static string Tarih(DateTime t) => t.ToString("dd MMM yyyy", Tr);
    public static string TarihSaat(DateTime t) => t.ToString("dd MMM yyyy HH:mm", Tr);
    public static string TarihSaat(DateTime? t) => t.HasValue ? TarihSaat(t.Value) : "-";

    public static string DurumRozeti(string durum) => durum switch
    {
        SiparisDurumlari.Beklemede => "durum-beklemede",
        SiparisDurumlari.Hazirlaniyor => "durum-hazirlaniyor",
        SiparisDurumlari.Kargoda => "durum-kargoda",
        SiparisDurumlari.Tamamlandi => "durum-tamamlandi",
        SiparisDurumlari.Iptal => "durum-iptal",
        _ => "durum-beklemede"
    };

    public static string DurumIkonu(string durum) => durum switch
    {
        SiparisDurumlari.Beklemede => "bi-hourglass-split",
        SiparisDurumlari.Hazirlaniyor => "bi-box-seam",
        SiparisDurumlari.Kargoda => "bi-truck",
        SiparisDurumlari.Tamamlandi => "bi-check2-circle",
        SiparisDurumlari.Iptal => "bi-x-circle",
        _ => "bi-circle"
    };

    /// <summary>Görseli olmayan ürünler için kategoriye göre ikon ve renk teması.</summary>
    public static (string Ikon, string Tema) KategoriGorunumu(string? kategoriAd)
    {
        var k = (kategoriAd ?? "").ToLower(Tr);
        if (k.Contains("telefon")) return ("bi-phone", "tema-mavi");
        if (k.Contains("bilgisayar") || k.Contains("laptop")) return ("bi-laptop", "tema-mor");
        if (k.Contains("tablet")) return ("bi-tablet", "tema-camgobegi");
        if (k.Contains("kulak") || k.Contains("ses")) return ("bi-headphones", "tema-pembe");
        if (k.Contains("saat")) return ("bi-smartwatch", "tema-yesil");
        if (k.Contains("oyun") || k.Contains("konsol")) return ("bi-controller", "tema-turuncu");
        if (k.Contains("tv") || k.Contains("televizyon") || k.Contains("monitör")) return ("bi-tv", "tema-lacivert");
        return ("bi-plug", "tema-gri");
    }
}

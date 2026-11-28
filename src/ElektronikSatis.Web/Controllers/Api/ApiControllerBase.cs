using ElektronikSatis.Business.Results;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers.Api;

/// <summary>
/// Tüm API controller'larının ortak tabanı. Servis <see cref="Sonuc"/> nesnelerini HTTP durum kodlarına eşler.
/// </summary>
[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult SonucDon(Sonuc sonuc)
    {
        var govde = new ApiCevap(sonuc.Basarili, sonuc.Mesaj, null);
        if (sonuc.Basarili) return Ok(govde);
        if (sonuc.Bulunamadi) return NotFound(govde);
        return sonuc.Tur == SonucTuru.Uyari ? UnprocessableEntity(govde) : BadRequest(govde);
    }

    protected IActionResult SonucDon<T>(Sonuc<T> sonuc, Func<T, IActionResult>? basarili = null)
    {
        if (sonuc.Basarili)
            return basarili?.Invoke(sonuc.Veri!) ?? Ok(new ApiCevap(true, sonuc.Mesaj, sonuc.Veri));
        var govde = new ApiCevap(false, sonuc.Mesaj, null);
        if (sonuc.Bulunamadi) return NotFound(govde);
        return sonuc.Tur == SonucTuru.Uyari ? UnprocessableEntity(govde) : BadRequest(govde);
    }
}

/// <summary>Standart API cevap zarfı.</summary>
/// <param name="Basarili">İşlem başarılı mı?</param>
/// <param name="Mesaj">Kullanıcıya gösterilebilecek mesaj.</param>
/// <param name="Veri">İşlem sonucu dönen veri.</param>
public record ApiCevap(bool Basarili, string Mesaj, object? Veri);

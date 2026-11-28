using ElektronikSatis.Business.Results;

namespace ElektronikSatis.Web.Services;

public interface IGorselYukleyici
{
    Task<Sonuc<string>> YukleAsync(IFormFile dosya, CancellationToken ct = default);
}

/// <summary>Ürün görsellerini wwwroot/uploads/urunler klasörüne kaydeder.</summary>
public sealed class GorselYukleyici(IWebHostEnvironment env) : IGorselYukleyici
{
    private const long AzamiBoyut = 2 * 1024 * 1024; // 2 MB
    private static readonly string[] IzinliUzantilar = [".jpg", ".jpeg", ".png", ".webp"];

    public async Task<Sonuc<string>> YukleAsync(IFormFile dosya, CancellationToken ct = default)
    {
        if (dosya.Length == 0) return Sonuc<string>.Uyari("Yüklenen dosya boş.");
        if (dosya.Length > AzamiBoyut) return Sonuc<string>.Uyari("Görsel en fazla 2 MB olabilir.");

        var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
        if (!IzinliUzantilar.Contains(uzanti))
            return Sonuc<string>.Uyari("Yalnızca JPG, PNG veya WEBP görseller yüklenebilir.");

        var klasor = Path.Combine(env.WebRootPath, "uploads", "urunler");
        Directory.CreateDirectory(klasor);

        var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
        await using (var akis = File.Create(Path.Combine(klasor, dosyaAdi)))
            await dosya.CopyToAsync(akis, ct);

        return Sonuc<string>.Basari($"/uploads/urunler/{dosyaAdi}", "Görsel yüklendi.");
    }
}

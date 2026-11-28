using System.Text.Json;
using ElektronikSatis.Business.Dtos;

namespace ElektronikSatis.Web.Services;

public interface ISepetService
{
    IReadOnlyList<SepetKalemDto> Kalemler();
    int ToplamAdet();
    void Ekle(int urunId, int adet);
    void AdetBelirle(int urunId, int adet);
    void Cikar(int urunId);
    void Temizle();
}

/// <summary>Sepeti kullanıcının oturumunda (session) JSON olarak saklar.</summary>
public sealed class SessionSepetService(IHttpContextAccessor accessor) : ISepetService
{
    private const string Anahtar = "Sepet";
    public const int UrunBasinaAzami = 10;

    private ISession Oturum => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("Oturum bulunamadı.");

    public IReadOnlyList<SepetKalemDto> Kalemler() => Oku();

    public int ToplamAdet() => Oku().Sum(k => k.Adet);

    public void Ekle(int urunId, int adet)
    {
        var liste = Oku();
        var kalem = liste.FirstOrDefault(k => k.UrunId == urunId);
        if (kalem is null) liste.Add(new SepetKalemDto { UrunId = urunId, Adet = Math.Clamp(adet, 1, UrunBasinaAzami) });
        else kalem.Adet = Math.Clamp(kalem.Adet + adet, 1, UrunBasinaAzami);
        Yaz(liste);
    }

    public void AdetBelirle(int urunId, int adet)
    {
        var liste = Oku();
        var kalem = liste.FirstOrDefault(k => k.UrunId == urunId);
        if (kalem is null) return;
        if (adet <= 0) liste.Remove(kalem);
        else kalem.Adet = Math.Min(adet, UrunBasinaAzami);
        Yaz(liste);
    }

    public void Cikar(int urunId)
    {
        var liste = Oku();
        liste.RemoveAll(k => k.UrunId == urunId);
        Yaz(liste);
    }

    public void Temizle() => Oturum.Remove(Anahtar);

    private List<SepetKalemDto> Oku()
    {
        var json = Oturum.GetString(Anahtar);
        return string.IsNullOrEmpty(json) ? [] : JsonSerializer.Deserialize<List<SepetKalemDto>>(json) ?? [];
    }

    private void Yaz(List<SepetKalemDto> liste) => Oturum.SetString(Anahtar, JsonSerializer.Serialize(liste));
}

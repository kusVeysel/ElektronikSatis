namespace ElektronikSatis.Business.Results;

/// <summary>Bildirim türü — arayüzde Toastr tipine birebir eşlenir.</summary>
public enum SonucTuru
{
    Basari,
    Bilgi,
    Uyari,
    Hata
}

/// <summary>
/// Servis katmanından dönen standart sonuç nesnesi.
/// Exception fırlatmak yerine iş kuralı ihlallerini anlamlı mesajlarla taşır.
/// </summary>
public class Sonuc
{
    public bool Basarili { get; init; }
    public string Mesaj { get; init; } = string.Empty;
    public SonucTuru Tur { get; init; }

    /// <summary>İstenen kaydın bulunamadığını belirtir (API'de 404'e eşlenir).</summary>
    public bool Bulunamadi { get; init; }

    public static Sonuc Basari(string mesaj) => new() { Basarili = true, Mesaj = mesaj, Tur = SonucTuru.Basari };
    public static Sonuc Bilgi(string mesaj) => new() { Basarili = true, Mesaj = mesaj, Tur = SonucTuru.Bilgi };
    public static Sonuc Uyari(string mesaj) => new() { Basarili = false, Mesaj = mesaj, Tur = SonucTuru.Uyari };
    public static Sonuc Hata(string mesaj) => new() { Basarili = false, Mesaj = mesaj, Tur = SonucTuru.Hata };
    public static Sonuc BulunamadiHatasi(string varlik) =>
        new() { Basarili = false, Mesaj = $"{varlik} bulunamadı.", Tur = SonucTuru.Hata, Bulunamadi = true };
}

public class Sonuc<T> : Sonuc
{
    public T? Veri { get; init; }

    public static Sonuc<T> Basari(T veri, string mesaj = "İşlem başarılı.") =>
        new() { Basarili = true, Mesaj = mesaj, Tur = SonucTuru.Basari, Veri = veri };

    public static new Sonuc<T> Uyari(string mesaj) => new() { Basarili = false, Mesaj = mesaj, Tur = SonucTuru.Uyari };
    public static new Sonuc<T> Hata(string mesaj) => new() { Basarili = false, Mesaj = mesaj, Tur = SonucTuru.Hata };
    public static new Sonuc<T> BulunamadiHatasi(string varlik) =>
        new() { Basarili = false, Mesaj = $"{varlik} bulunamadı.", Tur = SonucTuru.Hata, Bulunamadi = true };
}

/// <summary>Sayfalı liste sonucu.</summary>
public class SayfaliListe<T>
{
    public IReadOnlyList<T> Kayitlar { get; init; } = [];
    public int ToplamKayit { get; init; }
    public int Sayfa { get; init; }
    public int SayfaBoyutu { get; init; }
    public int ToplamSayfa => SayfaBoyutu == 0 ? 0 : (int)Math.Ceiling(ToplamKayit / (double)SayfaBoyutu);
    public bool OncekiVar => Sayfa > 1;
    public bool SonrakiVar => Sayfa < ToplamSayfa;
}

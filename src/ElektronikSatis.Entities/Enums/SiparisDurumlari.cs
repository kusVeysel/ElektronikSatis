namespace ElektronikSatis.Entities.Enums;

/// <summary>Sipariş durumları (veritabanında nvarchar olarak saklanır).</summary>
public static class SiparisDurumlari
{
    public const string Beklemede = "Beklemede";
    public const string Hazirlaniyor = "Hazirlaniyor";
    public const string Kargoda = "Kargoda";
    public const string Tamamlandi = "Tamamlandi";
    public const string Iptal = "Iptal";

    public static readonly IReadOnlyList<string> Tumu =
        [Beklemede, Hazirlaniyor, Kargoda, Tamamlandi, Iptal];

    public static bool GecerliMi(string? durum) => durum is not null && Tumu.Contains(durum);

    public static string GorunenAd(string durum) => durum switch
    {
        Beklemede => "Beklemede",
        Hazirlaniyor => "Hazırlanıyor",
        Kargoda => "Kargoda",
        Tamamlandi => "Tamamlandı",
        Iptal => "İptal",
        _ => durum
    };
}

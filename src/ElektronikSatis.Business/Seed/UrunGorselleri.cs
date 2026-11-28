namespace ElektronikSatis.Business.Seed;

/// <summary>
/// Demo ürünlerinin görsel eşleşmeleri (wwwroot/img/urunler/*.svg).
/// Görseller tools/urun-gorselleri/uret.py ile üretilir.
/// </summary>
public static class UrunGorselleri
{
    private const string Klasor = "/img/urunler/";

    public static readonly IReadOnlyDictionary<string, string> UrunAdinaGore = new Dictionary<string, string>
    {
        ["iPhone 16 Pro 256 GB"] = "iphone-16-pro",
        ["Galaxy S25 Ultra 512 GB"] = "galaxy-s25-ultra",
        ["Pixel 9 Pro 128 GB"] = "pixel-9-pro",
        ["Xiaomi 15 256 GB"] = "xiaomi-15",
        ["MacBook Air 13\" M3"] = "macbook-air-m3",
        ["ThinkPad X1 Carbon Gen 12"] = "thinkpad-x1-carbon",
        ["ROG Strix G16"] = "rog-strix-g16",
        ["XPS 14"] = "dell-xps-14",
        ["iPad Air 11\" M2"] = "ipad-air-m2",
        ["Galaxy Tab S10+"] = "galaxy-tab-s10-plus",
        ["AirPods Pro 2 (USB-C)"] = "airpods-pro-2",
        ["WH-1000XM5"] = "sony-wh-1000xm5",
        ["Charge 5 Bluetooth Hoparlör"] = "jbl-charge-5",
        ["QuietComfort Ultra Earbuds"] = "bose-qc-ultra-earbuds",
        ["Apple Watch Series 10"] = "apple-watch-series-10",
        ["Galaxy Watch 7"] = "galaxy-watch-7",
        ["Fenix 8 AMOLED"] = "garmin-fenix-8",
        ["PlayStation 5 Slim"] = "playstation-5-slim",
        ["Xbox Series X"] = "xbox-series-x",
        ["Nintendo Switch OLED"] = "nintendo-switch-oled",
        ["OLED evo C4 55\""] = "lg-oled-c4-55",
        ["Odyssey G7 32\" Monitör"] = "odyssey-g7-32",
        ["MagSafe Şarj Aleti 25 W"] = "magsafe-sarj-25w",
        ["Samsung T7 Shield 2 TB SSD"] = "samsung-t7-shield-2tb",
        ["Anker 737 Powerbank 24.000 mAh"] = "anker-737-powerbank"
    }.ToDictionary(kv => kv.Key, kv => Klasor + kv.Value + ".svg");

    public static string? Bul(string urunAd) => UrunAdinaGore.GetValueOrDefault(urunAd);
}

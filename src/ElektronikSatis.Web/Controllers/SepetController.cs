using ElektronikSatis.Business.Abstract;
using ElektronikSatis.Business.Dtos;
using ElektronikSatis.Business.Results;
using ElektronikSatis.Web.Infrastructure;
using ElektronikSatis.Web.Models;
using ElektronikSatis.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace ElektronikSatis.Web.Controllers;

[AutoValidateAntiforgeryToken]
public class SepetController(ISepetService sepet, IUrunService urunService, ISiparisService siparisService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await SepetiOlusturAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Ekle(int urunId, int adet = 1, CancellationToken ct = default)
    {
        var urun = await urunService.GetirAsync(urunId, sadeceAktif: true, ct);
        if (!urun.Basarili)
            return this.BildirimJson(Sonuc.Uyari("Ürün satışta değil."));

        var mevcut = sepet.Kalemler().FirstOrDefault(k => k.UrunId == urunId)?.Adet ?? 0;
        if (urun.Veri!.StokAdedi <= 0)
            return this.BildirimJson(Sonuc.Uyari($"'{urun.Veri.UrunAd}' stokta kalmadı."));
        if (mevcut + adet > urun.Veri.StokAdedi)
            return this.BildirimJson(Sonuc.Uyari($"Stokta yalnızca {urun.Veri.StokAdedi} adet '{urun.Veri.UrunAd}' var."));
        if (mevcut + adet > SessionSepetService.UrunBasinaAzami)
            return this.BildirimJson(Sonuc.Uyari($"Bir üründen en fazla {SessionSepetService.UrunBasinaAzami} adet alabilirsiniz."));

        sepet.Ekle(urunId, adet);
        return this.BildirimJson(Sonuc.Basari($"'{urun.Veri.UrunAd}' sepete eklendi."), new { sepetAdet = sepet.ToplamAdet() });
    }

    [HttpPost]
    public async Task<IActionResult> Guncelle(int urunId, int adet, CancellationToken ct)
    {
        var urun = await urunService.GetirAsync(urunId, sadeceAktif: true, ct);
        if (urun.Basarili && adet > urun.Veri!.StokAdedi)
        {
            this.Uyari($"Stokta yalnızca {urun.Veri.StokAdedi} adet '{urun.Veri.UrunAd}' var.");
            adet = urun.Veri.StokAdedi;
        }
        else if (adet > SessionSepetService.UrunBasinaAzami)
        {
            this.Uyari($"Bir üründen en fazla {SessionSepetService.UrunBasinaAzami} adet alabilirsiniz.");
        }
        else
        {
            this.Bilgi(adet <= 0 ? "Ürün sepetten çıkarıldı." : "Sepet güncellendi.");
        }

        sepet.AdetBelirle(urunId, adet);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Sil(int urunId)
    {
        sepet.Cikar(urunId);
        this.Bilgi("Ürün sepetten çıkarıldı.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public IActionResult Temizle()
    {
        sepet.Temizle();
        this.Bilgi("Sepetiniz boşaltıldı.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Odeme(CancellationToken ct)
    {
        var vm = new OdemeVm { Sepet = await SepetiOlusturAsync(ct) };
        if (vm.Sepet.BosMu)
        {
            this.Uyari("Ödeme adımına geçmek için sepetinize ürün ekleyin.");
            return RedirectToAction(nameof(Index));
        }
        if (vm.Sepet.StokSorunuVar)
        {
            this.Uyari("Sepetinizdeki bazı ürünlerin stoğu yetersiz. Lütfen adetleri güncelleyin.");
            return RedirectToAction(nameof(Index));
        }
        return View(vm);
    }

    [HttpPost]
    public async Task<IActionResult> Odeme(OdemeVm vm, CancellationToken ct)
    {
        vm.Sepet = await SepetiOlusturAsync(ct);
        if (vm.Sepet.BosMu)
        {
            this.Uyari("Sepetiniz boş.");
            return RedirectToAction(nameof(Index));
        }
        if (!ModelState.IsValid)
        {
            this.Hata("Lütfen teslimat bilgilerini eksiksiz doldurun.");
            return View(vm);
        }

        var sonuc = await siparisService.OlusturAsync(new SiparisOlusturDto
        {
            Musteri = vm.Musteri,
            Kalemler = sepet.Kalemler().ToList()
        }, ct);

        if (!sonuc.Basarili)
        {
            this.Bildir(sonuc);
            return View(vm);
        }

        sepet.Temizle();
        this.Bildir(sonuc);
        return RedirectToAction(nameof(Tamamlandi), new { kod = sonuc.Veri!.SiparisKodu, email = sonuc.Veri.Musteri.Email });
    }

    [HttpGet]
    public IActionResult Tamamlandi(string kod, string email)
    {
        ViewData["Kod"] = kod;
        ViewData["Email"] = email;
        return View();
    }

    private async Task<SepetVm> SepetiOlusturAsync(CancellationToken ct)
    {
        var satirlar = new List<SepetSatirVm>();
        foreach (var kalem in sepet.Kalemler())
        {
            var urun = await urunService.GetirAsync(kalem.UrunId, sadeceAktif: true, ct);
            if (urun.Basarili) satirlar.Add(new SepetSatirVm(urun.Veri!, kalem.Adet));
            else sepet.Cikar(kalem.UrunId); // Satıştan kalkan ürünleri sepetten temizle
        }
        return new SepetVm { Satirlar = satirlar };
    }
}

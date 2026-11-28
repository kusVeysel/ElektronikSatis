/* =====================================================================
   Voltix Elektronik — ortak istemci betikleri
   - Toastr yapılandırması ve bildirim yardımcıları
   - Antiforgery korumalı AJAX istekleri
   - Sepete ekle, aktif/pasif anahtarları, silme onayı, hızlı durum değişimi
   ===================================================================== */
(function ($) {
    "use strict";

    toastr.options = {
        closeButton: true,
        newestOnTop: true,
        progressBar: true,
        positionClass: "toast-top-right",
        preventDuplicates: true,
        timeOut: 4000,
        extendedTimeOut: 1500,
        showDuration: 200,
        hideDuration: 200
    };

    const basliklar = { success: "Başarılı", info: "Bilgi", warning: "Uyarı", error: "Hata" };

    const ES = {
        /** Toastr bildirimi gösterir. tur: success | info | warning | error */
        bildir(tur, mesaj, baslik) {
            const t = toastr[tur] ? tur : "info";
            toastr[t](mesaj, baslik || basliklar[t]);
        },

        /** Sunucudan dönen { basarili, tur, mesaj } cevabını bildirir. */
        sonucBildir(cevap) {
            if (cevap && cevap.mesaj) ES.bildir(cevap.tur || (cevap.basarili ? "success" : "error"), cevap.mesaj, cevap.baslik);
        },

        /** Sayfa yenilendikten sonra gösterilecek bildirim (sessionStorage). */
        sonrakiSayfadaBildir(tur, mesaj, baslik) {
            try { sessionStorage.setItem("es-bildirim", JSON.stringify({ tur, mesaj, baslik })); } catch (e) { /* yok say */ }
        },

        token() {
            return $('input[name="__RequestVerificationToken"]').first().val();
        },

        /** Antiforgery token'lı POST isteği. */
        post(url, veri) {
            return $.ajax({
                url,
                method: "POST",
                data: veri || {},
                headers: { RequestVerificationToken: ES.token() }
            }).fail(function (xhr) {
                const j = xhr.responseJSON;
                if (xhr.status === 401 && j && j.tokenGerekli) {
                    // Token yok / süresi dolmuş: sayfadan atılmaz, sadece işlem reddedilir
                    ES.bildir("error", j.mesaj, j.baslik || "Token");
                    $("[data-token-kutu]").addClass("titret");
                    setTimeout(() => $("[data-token-kutu]").removeClass("titret"), 700);
                }
                else if (xhr.status === 401) {
                    ES.bildir("warning", "Oturumunuz kapanmış. Giriş sayfasına yönlendiriliyorsunuz…");
                    setTimeout(() => location.href = "/Panel/Hesap/Giris?returnUrl=" + encodeURIComponent(location.pathname), 2000);
                }
                else if (xhr.status === 403) ES.bildir("error", "Bu işlem için yetkiniz yok.");
                else ES.bildir("error", "İşlem sırasında beklenmeyen bir hata oluştu.");
            });
        },

        /** Şık onay penceresi (Bootstrap modal). Promise<boolean> döner. */
        onayla({ baslik = "Emin misiniz?", mesaj = "", buton = "Onayla", tur = "danger", ikon = "bi-exclamation-triangle" } = {}) {
            return new Promise(function (resolve) {
                let $m = $("#esOnayModal");
                if (!$m.length) {
                    $m = $(`
<div class="modal fade" id="esOnayModal" tabindex="-1" aria-hidden="true">
  <div class="modal-dialog modal-dialog-centered modal-sm">
    <div class="modal-content onay-modal">
      <div class="modal-body text-center p-4">
        <div class="onay-ikon mb-3"><i class="bi"></i></div>
        <h5 class="fw-bold mb-2" data-baslik></h5>
        <p class="text-secondary small mb-4" data-mesaj></p>
        <div class="d-flex gap-2">
          <button type="button" class="btn btn-light flex-fill" data-bs-dismiss="modal">Vazgeç</button>
          <button type="button" class="btn flex-fill" data-onay></button>
        </div>
      </div>
    </div>
  </div>
</div>`).appendTo("body");
                }
                $m.find("[data-baslik]").text(baslik);
                $m.find("[data-mesaj]").text(mesaj);
                $m.find(".onay-ikon").attr("class", `onay-ikon mb-3 onay-${tur}`).find("i").attr("class", `bi ${ikon}`);
                const $btn = $m.find("[data-onay]").attr("class", `btn btn-${tur} flex-fill`).text(buton);

                const modal = bootstrap.Modal.getOrCreateInstance($m[0]);
                let sonuc = false;
                $btn.off("click").on("click", function () { sonuc = true; modal.hide(); });
                $m.off("hidden.bs.modal").on("hidden.bs.modal", function () { resolve(sonuc); });
                modal.show();
            });
        },

        sepetAdetGuncelle(adet) {
            const $r = $("[data-sepet-adet]");
            $r.text(adet).toggleClass("d-none", !adet);
            $r.removeClass("zipla");
            void $r[0]?.offsetWidth;
            $r.addClass("zipla");
        }
    };
    window.ES = ES;

    // ---------------------------------------------------------- Gece / gündüz modu
    ES.tema = {
        al: () => document.documentElement.getAttribute("data-bs-theme") === "dark" ? "dark" : "light",
        ayarla(t) {
            document.documentElement.setAttribute("data-bs-theme", t);
            try { localStorage.setItem("es-tema", t); } catch (e) { /* yok say */ }
            temaIkonu();
            $(document).trigger("es:tema", t);
        }
    };
    function temaIkonu() {
        const koyu = ES.tema.al() === "dark";
        $("[data-tema-degistir]").attr("title", koyu ? "Gündüz modu" : "Gece modu")
            .find("i").attr("class", koyu ? "bi bi-sun" : "bi bi-moon-stars");
        $('meta[name="theme-color"]').attr("content", koyu ? "#0a1622" : "#0891b2");
    }
    $(document).on("click", "[data-tema-degistir]", function () {
        document.documentElement.classList.add("tema-gecis");
        ES.tema.ayarla(ES.tema.al() === "dark" ? "light" : "dark");
        setTimeout(() => document.documentElement.classList.remove("tema-gecis"), 400);
    });
    // İşletim sistemi teması değişirse ve kullanıcı elle seçim yapmadıysa takip et
    try {
        matchMedia("(prefers-color-scheme: dark)").addEventListener("change", (e) => {
            let secim = null;
            try { secim = localStorage.getItem("es-tema"); } catch (x) { /* yok say */ }
            if (!secim) { document.documentElement.setAttribute("data-bs-theme", e.matches ? "dark" : "light"); temaIkonu(); $(document).trigger("es:tema"); }
        });
    } catch (e) { /* eski tarayıcı */ }

    // ---------------------------------------------------------- Token (JWT) sayacı — sadece panelde
    const $govde = $("body");
    if ($govde.is("[data-token-toplam]")) {
        const jwt = ES.jwt = {
            var: String($govde.data("token-var")) === "true",
            toplam: Number($govde.data("token-toplam")) * 1000,
            kalan0: Number($govde.data("token-kalan")) * 1000,
            t0: performance.now(),
            bildirildi: false
        };
        jwt.bildirildi = jwt.var && jwt.kalan0 <= 0; // sayfa açılırken zaten dolmuşsa tekrar uyarma
        const mmss = (ms) => { const s = Math.ceil(ms / 1000); return `${String(Math.floor(s / 60)).padStart(2, "0")}:${String(s % 60).padStart(2, "0")}`; };
        const durumlar = {
            yok: ["rozet-notr", "Token yok"], gecerli: ["rozet-basari", "Geçerli"],
            uyari: ["rozet-uyari", "Bitmek üzere"], doldu: ["rozet-tehlike", "Süresi doldu"]
        };

        jwt.kalan = () => jwt.var ? Math.max(0, jwt.kalan0 - (performance.now() - jwt.t0)) : 0;
        jwt.ciz = function () {
            const kalan = jwt.kalan();
            const durum = !jwt.var ? "yok" : kalan === 0 ? "doldu" : kalan < 60000 ? "uyari" : "gecerli";
            $("[data-token-sayac]").text(jwt.var ? mmss(kalan) : "--:--");
            $("[data-token-gecen]").text(jwt.var ? mmss(jwt.toplam - kalan) : "--:--");
            $("[data-token-bar]").css("width", (kalan / jwt.toplam * 100).toFixed(2) + "%");
            $("[data-token-kutu]").attr("data-durum", durum);
            $("[data-token-durum]").attr("class", "rozet-yumusak " + durumlar[durum][0]).text(durumlar[durum][1]);
            $("[data-token-al-metin]").text(durum === "gecerli" || durum === "uyari" ? "Yenile" : "Token al");
            if (durum === "doldu" && !jwt.bildirildi) {
                jwt.bildirildi = true;
                ES.bildir("error", "Token süresi doldu. Görüntüleme devam eder; işlem yapmak için yeni token alın.", "Token");
            }
        };
        setInterval(jwt.ciz, 1000);
        jwt.ciz();

        $(document).on("click", "[data-token-al]", function () {
            const $btn = $("[data-token-al]").prop("disabled", true).addClass("yukleniyor");
            ES.post("/Panel/Token/Al").done(function (c) {
                ES.sonucBildir(c);
                if (c.basarili) {
                    jwt.var = true;
                    jwt.kalan0 = c.veri.kalanSaniye * 1000;
                    jwt.t0 = performance.now();
                    jwt.bildirildi = false;
                    jwt.ciz();
                    $(document).trigger("es:token-alindi", c);
                } else if (c.veri && c.veri.cikisYapildi) {
                    setTimeout(() => location.href = "/Panel/Hesap/Giris", 2500);
                }
            }).always(() => $btn.prop("disabled", false).removeClass("yukleniyor"));
        });
    }

    // Yenilemeden önce bırakılan bildirim
    try {
        const b = sessionStorage.getItem("es-bildirim");
        if (b) { sessionStorage.removeItem("es-bildirim"); const o = JSON.parse(b); $(() => ES.bildir(o.tur, o.mesaj, o.baslik)); }
    } catch (e) { /* yok say */ }

    $(temaIkonu);

    // ---------------------------------------------------------- Sepete ekle
    $(document).on("click", "[data-sepete-ekle]", function (e) {
        e.preventDefault();
        const $b = $(this);
        const adet = parseInt($($b.data("adet-kaynak")).val() || $b.data("adet") || 1, 10);
        $b.prop("disabled", true).addClass("yukleniyor");
        ES.post("/Sepet/Ekle", { urunId: $b.data("sepete-ekle"), adet })
            .done(function (c) {
                ES.sonucBildir(c);
                if (c.basarili && c.veri) ES.sepetAdetGuncelle(c.veri.sepetAdet);
            })
            .always(function () { $b.prop("disabled", false).removeClass("yukleniyor"); });
    });

    // ---------------------------------------------------------- Aktif / pasif anahtarı
    $(document).on("change", "[data-aktiflik-url]", function () {
        const $s = $(this);
        const eski = !$s.prop("checked");
        $s.prop("disabled", true);
        ES.post($s.data("aktiflik-url"))
            .done(function (c) {
                ES.sonucBildir(c);
                if (c.basarili) {
                    const aktif = !!(c.veri && c.veri.aktif);
                    $s.prop("checked", aktif);
                    $s.closest("tr, .aktiflik-kapsayici").toggleClass("satir-pasif", !aktif)
                        .find("[data-aktiflik-etiket]").text(aktif ? "Aktif" : "Pasif");
                } else {
                    $s.prop("checked", eski);
                }
            })
            .fail(function () { $s.prop("checked", eski); })
            .always(function () { $s.prop("disabled", false); });
    });

    // ---------------------------------------------------------- Silme (AJAX + onay)
    $(document).on("click", "[data-sil-url]", async function (e) {
        e.preventDefault();
        const $b = $(this);
        const onay = await ES.onayla({
            baslik: "Silinsin mi?",
            mesaj: `"${$b.data("sil-ad")}" kalıcı olarak silinecek. Bu işlem geri alınamaz.`,
            buton: "Evet, sil",
            ikon: "bi-trash3"
        });
        if (!onay) return;
        ES.post($b.data("sil-url")).done(function (c) {
            ES.sonucBildir(c);
            if (c.basarili) $b.closest("tr, .col, [data-satir]").fadeOut(250, function () { $(this).remove(); });
        });
    });

    // ---------------------------------------------------------- Onaylı form gönderimi
    $(document).on("submit", "form[data-onay]", async function (e) {
        const form = this;
        if (form.dataset.onaylandi) return;
        e.preventDefault();
        const ok = await ES.onayla({
            baslik: form.dataset.onayBaslik || "Emin misiniz?",
            mesaj: form.dataset.onay,
            buton: form.dataset.onayButon || "Onayla",
            tur: form.dataset.onayTur || "primary",
            ikon: form.dataset.onayIkon || "bi-question-circle"
        });
        if (ok) { form.dataset.onaylandi = "1"; form.requestSubmit ? form.requestSubmit() : form.submit(); }
    });

    // ---------------------------------------------------------- Hızlı sipariş durumu
    $(document).on("click", "[data-durum-sec]", async function (e) {
        e.preventDefault();
        const $a = $(this);
        const $satir = $a.closest("[data-siparis-id]");
        const yeni = $a.data("durum-sec");
        if (yeni === "Iptal") {
            const ok = await ES.onayla({
                baslik: "Sipariş iptal edilsin mi?",
                mesaj: "İptal edilen siparişin stokları iade edilir ve sipariş tekrar düzenlenemez.",
                buton: "İptal et", ikon: "bi-x-octagon"
            });
            if (!ok) return;
        }
        ES.post("/Panel/Siparisler/DurumGuncelle", { id: $satir.data("siparis-id"), durum: yeni })
            .done(function (c) {
                ES.sonucBildir(c);
                if (c.basarili && c.veri) {
                    $satir.find("[data-durum-rozet]")
                        .attr("class", `durum-rozet ${c.veri.rozet}`)
                        .html(`<i class="bi ${c.veri.ikon}"></i> ${c.veri.durumAd}`);
                    if (c.veri.durum === "Tamamlandi" || c.veri.durum === "Iptal")
                        $satir.find("[data-durum-menu]").remove();
                }
            });
    });

    // ---------------------------------------------------------- Görsel önizleme
    $(document).on("change", "[data-gorsel-onizleme]", function () {
        const dosya = this.files && this.files[0];
        if (!dosya) return;
        const $hedef = $($(this).data("gorsel-onizleme"));
        const okuyucu = new FileReader();
        okuyucu.onload = (ev) => $hedef.html(`<img src="${ev.target.result}" alt="Önizleme" />`);
        okuyucu.readAsDataURL(dosya);
    });

    // ---------------------------------------------------------- Adet arttır / azalt
    $(document).on("click", "[data-adet-degistir]", function () {
        const $input = $(this).closest(".adet-secici").find("input");
        const min = parseInt($input.attr("min") || 1, 10);
        const max = parseInt($input.attr("max") || 99, 10);
        const yeni = Math.min(max, Math.max(min, (parseInt($input.val(), 10) || min) + parseInt($(this).data("adet-degistir"), 10)));
        $input.val(yeni).trigger("change");
    });

    // ---------------------------------------------------------- Görünür olunca animasyon (IntersectionObserver)
    // Kartlar, ürünler, tablolar vb. ekrana girdikçe sırayla (kademeli) belirir.
    const animasyonHedefleri = [
        { secici: ".hero, .giris-form", sinif: "gorun-yakinlas" },
        { secici: ".urun-kart, .kategori-kart, .stat-kart" },
        { secici: ".kart:not(.stat-kart), .bos-durum, .basari-ikon" },
        { secici: ".bolum-baslik, .ozellik-seridi .ozellik, .sepet-satir", sinif: "gorun-sol" },
        { secici: ".table-modern tbody tr" }
    ];

    ES.animasyonlariBaslat = function (kapsam) {
        const kok = kapsam || document;
        const hareketAzalt = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        if (hareketAzalt || !("IntersectionObserver" in window)) return;

        const gozlemci = ES._gozlemci || (ES._gozlemci = new IntersectionObserver(function (girdiler) {
            // Aynı anda görünen öğeleri sırayla (60 ms arayla) canlandır
            let sira = 0;
            girdiler.forEach(function (g) {
                if (!g.isIntersecting) return;
                const el = g.target;
                el.style.setProperty("--gecikme", Math.min(sira++ * 60, 480) + "ms");
                el.classList.add("gorundu");
                ES._gozlemci.unobserve(el);
                // Animasyon bittiğinde gecikmeyi temizle (hover vb. etkileşimler gecikmesiz olsun)
                const temizle = function (e) {
                    if (e && (e.target !== el || e.propertyName !== "transform")) return;
                    el.style.removeProperty("--gecikme");
                    el.classList.remove("gorun", "gorun-sol", "gorun-yakinlas", "gorundu");
                    el.removeEventListener("transitionend", temizle);
                };
                el.addEventListener("transitionend", temizle);
                setTimeout(temizle, 1600); // transitionend gelmezse yedek temizlik
            });
        }, { threshold: 0.08, rootMargin: "0px 0px -40px 0px" }));

        animasyonHedefleri.forEach(function (h) {
            kok.querySelectorAll(h.secici).forEach(function (el) {
                if (el.dataset.animasyon || el.closest(".modal, .dropdown-menu, #toast-container")) return;
                // İç içe animasyon olmasın: üstünde zaten canlanacak bir öğe varsa atla
                if (el.parentElement && el.parentElement.closest(".gorun")) return;
                el.dataset.animasyon = "1";
                el.classList.add("gorun");
                if (h.sinif) el.classList.add(h.sinif);
                gozlemci.observe(el);
            });
        });
    };

    $(function () { ES.animasyonlariBaslat(); });

    // Bootstrap tooltip'leri
    $(function () {
        document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach((el) => new bootstrap.Tooltip(el));
    });
})(jQuery);

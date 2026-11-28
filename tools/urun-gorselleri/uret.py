"""
Voltix demo ürün görsellerini üretir (stüdyo tarzı SVG çizimler).

    python tools/urun-gorselleri/uret.py

Çıktı: src/ElektronikSatis.Web/wwwroot/img/urunler/*.svg
Gerçek ürün fotoğrafları telif nedeniyle kullanılmaz; her ürün kategorisine ve marka rengine göre çizilir.
Dosya adları VeriTohumlayici içindeki UrunGorselleri sözlüğüyle eşleşir.
"""
from pathlib import Path

CIKTI = Path(__file__).resolve().parents[2] / "src" / "ElektronikSatis.Web" / "wwwroot" / "img" / "urunler"


# ----------------------------------------------------------------------------- ortak parçalar
def sahne(icerik: str, ton: str, ton2: str, id_: str) -> str:
    """600x600 stüdyo zemini + yumuşak zemin gölgesi."""
    return f'''<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 600 600" role="img">
<defs>
  <radialGradient id="bg{id_}" cx="30%" cy="22%" r="95%">
    <stop offset="0" stop-color="#ffffff"/><stop offset=".55" stop-color="{ton}"/><stop offset="1" stop-color="{ton2}"/>
  </radialGradient>
  <radialGradient id="golge{id_}" cx="50%" cy="50%" r="50%">
    <stop offset="0" stop-color="#0f172a" stop-opacity=".28"/><stop offset="1" stop-color="#0f172a" stop-opacity="0"/>
  </radialGradient>
  <linearGradient id="parla{id_}" x1="0" y1="0" x2="1" y2="1">
    <stop offset="0" stop-color="#fff" stop-opacity=".55"/><stop offset=".45" stop-color="#fff" stop-opacity="0"/>
  </linearGradient>
</defs>
<rect width="600" height="600" fill="url(#bg{id_})"/>
<ellipse cx="300" cy="528" rx="210" ry="26" fill="url(#golge{id_})"/>
{icerik}
</svg>
'''


def ekran_grad(id_: str, a: str, b: str) -> str:
    return f'''<defs><linearGradient id="ek{id_}" x1="0" y1="0" x2="1" y2="1">
<stop offset="0" stop-color="{a}"/><stop offset="1" stop-color="{b}"/></linearGradient></defs>'''


def duvar_kagidi(x, y, w, h, id_, rx):
    """Ekran içine dekoratif ışık lekeleri."""
    return f'''<clipPath id="kirp{id_}"><rect x="{x}" y="{y}" width="{w}" height="{h}" rx="{rx}"/></clipPath>
<g clip-path="url(#kirp{id_})">
  <rect x="{x}" y="{y}" width="{w}" height="{h}" fill="url(#ek{id_})"/>
  <circle cx="{x + w * .2}" cy="{y + h * .25}" r="{w * .55}" fill="#fff" opacity=".14"/>
  <circle cx="{x + w * .95}" cy="{y + h * .85}" r="{w * .6}" fill="#000" opacity=".16"/>
  <path d="M{x} {y + h * .62} Q {x + w * .5} {y + h * .45} {x + w} {y + h * .7} L {x + w} {y + h} L {x} {y + h} Z" fill="#fff" opacity=".10"/>
</g>'''


# ----------------------------------------------------------------------------- şablonlar
def telefon(id_, govde, cerceve, ek_a, ek_b, kamera="ucgen", koseler=40):
    lens = {
        "ucgen": [(318, 148), (352, 148), (335, 180)],
        "dikey": [(330, 145), (330, 180), (330, 215)],
        "ikili": [(322, 150), (354, 150)],
    }
    kamera_svg = ""
    if kamera == "bar":
        kamera_svg = f'<rect x="268" y="150" width="200" height="54" rx="27" fill="#1f2937"/><circle cx="300" cy="177" r="15" fill="#0b1220" stroke="#4b5563" stroke-width="4"/><circle cx="340" cy="177" r="15" fill="#0b1220" stroke="#4b5563" stroke-width="4"/><circle cx="380" cy="177" r="9" fill="#0b1220"/>'
    elif kamera == "kare":
        kamera_svg = f'<rect x="290" y="128" width="104" height="104" rx="30" fill="{cerceve}" opacity=".9"/>' + "".join(
            f'<circle cx="{cx}" cy="{cy}" r="17" fill="#0b1220" stroke="#6b7280" stroke-width="4"/><circle cx="{cx - 5}" cy="{cy - 5}" r="5" fill="#38bdf8" opacity=".55"/>'
            for cx, cy in [(318, 156), (366, 156), (318, 204), (366, 204)])
    else:
        noktalar = lens[kamera]
        kamera_svg = f'<rect x="292" y="122" width="92" height="{120 if kamera == "dikey" else 92}" rx="28" fill="{cerceve}" opacity=".85"/>' + "".join(
            f'<circle cx="{cx}" cy="{cy}" r="16" fill="#0b1220" stroke="#6b7280" stroke-width="4"/><circle cx="{cx - 5}" cy="{cy - 5}" r="5" fill="#38bdf8" opacity=".55"/>'
            for cx, cy in noktalar)
    return ekran_grad(id_, ek_a, ek_b) + f'''
<g transform="rotate(8 360 300)">
  <rect x="270" y="106" width="200" height="400" rx="{koseler}" fill="{cerceve}"/>
  <rect x="276" y="112" width="188" height="388" rx="{koseler - 5}" fill="{govde}"/>
  <rect x="276" y="112" width="188" height="388" rx="{koseler - 5}" fill="url(#parla{id_})"/>
  {kamera_svg}
</g>
<g transform="rotate(-7 240 300)">
  <rect x="150" y="92" width="206" height="412" rx="{koseler}" fill="{cerceve}"/>
  {duvar_kagidi(160, 102, 186, 392, id_, koseler - 8)}
  <rect x="222" y="116" width="62" height="18" rx="9" fill="#0b1220"/>
  <text x="253" y="200" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="40" font-weight="700" fill="#fff" opacity=".92">09:41</text>
  <rect x="150" y="92" width="206" height="412" rx="{koseler}" fill="url(#parla{id_})" opacity=".6"/>
</g>'''


def laptop(id_, govde, cerceve, ek_a, ek_b, rgb=False, nokta=None):
    ekstra = ""
    if rgb:
        ekstra += '<defs><linearGradient id="rgb" x1="0" x2="1"><stop offset="0" stop-color="#f43f5e"/><stop offset=".5" stop-color="#22d3ee"/><stop offset="1" stop-color="#84cc16"/></linearGradient></defs><rect x="96" y="431" width="408" height="5" rx="2.5" fill="url(#rgb)"/>'
    if nokta:
        ekstra += f'<circle cx="452" cy="398" r="5" fill="{nokta}"/>'
    return ekran_grad(id_, ek_a, ek_b) + f'''
<rect x="112" y="112" width="376" height="270" rx="18" fill="{cerceve}"/>
{duvar_kagidi(126, 126, 348, 236, id_, 6)}
<g opacity=".9">
  <rect x="150" y="160" width="130" height="86" rx="10" fill="#fff" opacity=".85"/>
  <rect x="164" y="176" width="70" height="10" rx="5" fill="#0f172a" opacity=".55"/>
  <rect x="164" y="196" width="100" height="8" rx="4" fill="#0f172a" opacity=".25"/>
  <rect x="164" y="212" width="86" height="8" rx="4" fill="#0f172a" opacity=".25"/>
  <rect x="300" y="196" width="148" height="130" rx="10" fill="#fff" opacity=".22"/>
  <path d="M312 300 L340 270 L366 288 L398 240 L436 262" stroke="#fff" stroke-width="6" fill="none" stroke-linecap="round" stroke-linejoin="round"/>
</g>
<rect x="296" y="116" width="8" height="8" rx="4" fill="#111827"/>
<path d="M70 382 H530 L510 428 Q506 440 492 440 H108 Q94 440 90 428 Z" fill="{govde}"/>
<path d="M70 382 H530 L526 392 H74 Z" fill="#000" opacity=".12"/>
<rect x="262" y="382" width="76" height="9" rx="4.5" fill="#000" opacity=".18"/>
<path d="M70 382 H530 L510 428 Q506 440 492 440 H108 Q94 440 90 428 Z" fill="url(#parla{id_})" opacity=".5"/>
{ekstra}'''


def tablet(id_, govde, cerceve, ek_a, ek_b, kalem="#e5e7eb"):
    return ekran_grad(id_, ek_a, ek_b) + f'''
<g transform="rotate(-6 300 300)">
  <rect x="140" y="80" width="320" height="440" rx="34" fill="{cerceve}"/>
  {duvar_kagidi(156, 96, 288, 408, id_, 22)}
  <g opacity=".95">
    <rect x="184" y="132" width="104" height="104" rx="22" fill="#fff" opacity=".85"/>
    <rect x="304" y="132" width="112" height="48" rx="14" fill="#fff" opacity=".3"/>
    <rect x="304" y="188" width="112" height="48" rx="14" fill="#fff" opacity=".3"/>
    <circle cx="236" cy="184" r="30" fill="none" stroke="{ek_b}" stroke-width="12"/>
  </g>
  <rect x="140" y="80" width="320" height="440" rx="34" fill="url(#parla{id_})" opacity=".5"/>
</g>
<g transform="rotate(18 470 330)">
  <rect x="462" y="150" width="18" height="330" rx="9" fill="{kalem}"/>
  <path d="M462 480 L471 512 L480 480 Z" fill="{kalem}"/><path d="M468 500 L471 512 L474 500 Z" fill="#374151"/>
  <rect x="462" y="150" width="18" height="330" rx="9" fill="url(#parla{id_})"/>
</g>'''


def kulaklik(id_, govde, yastik, vurgu):
    return f'''
<path d="M168 330 C150 130 450 130 432 330" stroke="{govde}" stroke-width="30" fill="none" stroke-linecap="round"/>
<path d="M176 320 C164 160 436 160 424 320" stroke="#fff" stroke-opacity=".12" stroke-width="8" fill="none"/>
<g>
  <rect x="112" y="296" width="118" height="190" rx="56" fill="{govde}"/>
  <rect x="200" y="314" width="44" height="154" rx="22" fill="{yastik}"/>
  <rect x="112" y="296" width="118" height="190" rx="56" fill="url(#parla{id_})"/>
</g>
<g>
  <rect x="370" y="296" width="118" height="190" rx="56" fill="{govde}"/>
  <rect x="356" y="314" width="44" height="154" rx="22" fill="{yastik}"/>
  <rect x="370" y="296" width="118" height="190" rx="56" fill="url(#parla{id_})"/>
  <circle cx="452" cy="330" r="6" fill="{vurgu}"/>
</g>'''


def kulakici(id_, kutu, kulaklik_rengi, led="#22c55e"):
    tomurcuk = lambda x, y, ayna: f'''<g transform="translate({x} {y}) scale({-1 if ayna else 1} 1)">
  <ellipse cx="0" cy="0" rx="34" ry="38" fill="{kulaklik_rengi}"/>
  <ellipse cx="-6" cy="-4" rx="14" ry="16" fill="#0f172a" opacity=".35"/>
  <rect x="14" y="10" width="20" height="92" rx="10" fill="{kulaklik_rengi}"/>
  <ellipse cx="-4" cy="-12" rx="22" ry="12" fill="#fff" opacity=".35"/>
</g>'''
    return f'''
<rect x="140" y="250" width="320" height="250" rx="96" fill="{kutu}"/>
<path d="M140 336 H460" stroke="#0f172a" stroke-opacity=".12" stroke-width="3"/>
<circle cx="300" cy="404" r="6" fill="{led}"/>
<rect x="140" y="250" width="320" height="250" rx="96" fill="url(#parla{id_})"/>
{tomurcuk(220, 170, False)}
{tomurcuk(382, 162, True)}'''


def hoparlor(id_, govde, uc, logo="#f97316"):
    return f'''
<g transform="rotate(-4 300 330)">
  <rect x="90" y="236" width="420" height="200" rx="100" fill="{govde}"/>
  <g opacity=".22">{''.join(f'<line x1="{x}" y1="250" x2="{x}" y2="422" stroke="#000" stroke-width="2"/>' for x in range(150, 460, 12))}</g>
  <ellipse cx="108" cy="336" rx="34" ry="96" fill="{uc}"/>
  <ellipse cx="492" cy="336" rx="34" ry="96" fill="{uc}"/>
  <ellipse cx="492" cy="336" rx="18" ry="56" fill="#000" opacity=".25"/>
  <rect x="262" y="318" width="76" height="36" rx="10" fill="{logo}"/>
  <rect x="90" y="236" width="420" height="200" rx="100" fill="url(#parla{id_})"/>
  <rect x="160" y="436" width="280" height="22" rx="11" fill="{uc}"/>
</g>'''


def saat_kare(id_, kasa, kordon, ek_a, ek_b):
    return ekran_grad(id_, ek_a, ek_b) + f'''
<rect x="226" y="60" width="148" height="190" rx="40" fill="{kordon}"/>
<rect x="226" y="350" width="148" height="200" rx="40" fill="{kordon}"/>
<rect x="190" y="160" width="220" height="270" rx="66" fill="{kasa}"/>
<rect x="204" y="174" width="192" height="242" rx="54" fill="#05070b"/>
<g fill="none" stroke-linecap="round" stroke-width="16" transform="rotate(-90 300 295)">
  <circle cx="300" cy="295" r="76" stroke="#3f0d18"/><circle cx="300" cy="295" r="76" stroke="#fa114f" stroke-dasharray="360 478"/>
  <circle cx="300" cy="295" r="56" stroke="#14320a"/><circle cx="300" cy="295" r="56" stroke="#a6ff00" stroke-dasharray="250 352"/>
  <circle cx="300" cy="295" r="36" stroke="#063238"/><circle cx="300" cy="295" r="36" stroke="#00d8ff" stroke-dasharray="180 226"/>
</g>
<rect x="408" y="232" width="16" height="56" rx="8" fill="{kasa}"/>
<rect x="190" y="160" width="220" height="270" rx="66" fill="url(#parla{id_})" opacity=".7"/>'''


def saat_yuvarlak(id_, kasa, kordon, ek_a, ek_b, cerceve_yazi=False):
    isaret = "".join(
        f'<rect x="297" y="{170}" width="6" height="16" rx="3" fill="#e5e7eb" transform="rotate({a} 300 300)"/>' for a in range(0, 360, 30)) if cerceve_yazi else ""
    return ekran_grad(id_, ek_a, ek_b) + f'''
<rect x="236" y="60" width="128" height="170" rx="30" fill="{kordon}"/>
<rect x="236" y="370" width="128" height="180" rx="30" fill="{kordon}"/>
<circle cx="300" cy="300" r="148" fill="{kasa}"/>
<circle cx="300" cy="300" r="128" fill="#0b0f14"/>
{isaret}
<circle cx="300" cy="300" r="{104 if cerceve_yazi else 118}" fill="url(#ek{id_})"/>
<circle cx="300" cy="300" r="{104 if cerceve_yazi else 118}" fill="#000" opacity=".35"/>
<text x="300" y="300" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="56" font-weight="700" fill="#fff">10:08</text>
<text x="300" y="340" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="22" fill="#fff" opacity=".75">♥ 72   ⚡ 86%</text>
<rect x="440" y="248" width="20" height="40" rx="8" fill="{kasa}"/><rect x="440" y="318" width="20" height="40" rx="8" fill="{kasa}"/>
<circle cx="300" cy="300" r="148" fill="url(#parla{id_})" opacity=".6"/>'''


def ps5(id_):
    return f'''
<path d="M228 92 Q300 76 372 92 L360 512 Q300 524 240 512 Z" fill="#111827"/>
<path d="M190 70 Q240 60 262 86 L250 520 Q214 530 178 512 Q160 300 190 70 Z" fill="#f8fafc"/>
<path d="M410 70 Q360 60 338 86 L350 520 Q386 530 422 512 Q440 300 410 70 Z" fill="#f8fafc"/>
<path d="M262 86 L250 520" stroke="#0ea5e9" stroke-width="3" opacity=".6"/><path d="M338 86 L350 520" stroke="#0ea5e9" stroke-width="3" opacity=".6"/>
<rect x="284" y="430" width="32" height="8" rx="4" fill="#38bdf8"/>
<path d="M190 70 Q240 60 262 86 L250 520 Q214 530 178 512 Q160 300 190 70 Z" fill="url(#parla{id_})"/>'''


def xbox(id_):
    return f'''
<rect x="190" y="84" width="220" height="430" rx="16" fill="#111315"/>
<rect x="190" y="84" width="220" height="40" rx="16" fill="#1a1d20"/>
<ellipse cx="300" cy="104" rx="96" ry="14" fill="#0b0d0e"/>
<g fill="#107c10">{''.join(f'<circle cx="{x}" cy="104" r="4.5"/>' for x in range(222, 380, 15))}</g>
<circle cx="226" cy="160" r="12" fill="none" stroke="#e5e7eb" stroke-width="3" opacity=".75"/>
<rect x="210" y="470" width="54" height="10" rx="5" fill="#2b2f33"/>
<rect x="190" y="84" width="220" height="430" rx="16" fill="url(#parla{id_})" opacity=".35"/>'''


def switch(id_, ek_a, ek_b):
    return ekran_grad(id_, ek_a, ek_b) + f'''
<rect x="60" y="190" width="96" height="236" rx="44" fill="#ff3c28"/>
<rect x="444" y="190" width="96" height="236" rx="44" fill="#0ab9e6"/>
<rect x="100" y="190" width="56" height="236" fill="#ff3c28"/><rect x="444" y="190" width="56" height="236" fill="#0ab9e6"/>
<rect x="150" y="190" width="300" height="236" rx="12" fill="#1f2937"/>
{duvar_kagidi(166, 204, 268, 208, id_, 6)}
<circle cx="108" cy="250" r="22" fill="#111827"/><circle cx="492" cy="350" r="22" fill="#111827"/>
<g fill="#111827"><circle cx="108" cy="330" r="9"/><circle cx="108" cy="370" r="9"/><circle cx="88" cy="350" r="9"/><circle cx="128" cy="350" r="9"/>
<circle cx="492" cy="230" r="9"/><circle cx="492" cy="270" r="9"/><circle cx="472" cy="250" r="9"/><circle cx="512" cy="250" r="9"/></g>
<rect x="60" y="190" width="480" height="236" rx="44" fill="url(#parla{id_})" opacity=".45"/>'''


def tv(id_, ek_a, ek_b):
    return ekran_grad(id_, ek_a, ek_b) + f'''
<rect x="48" y="120" width="504" height="300" rx="8" fill="#0b0d10"/>
{duvar_kagidi(54, 126, 492, 288, id_, 4)}
<path d="M54 360 L170 250 L250 320 L360 200 L546 380 L546 414 L54 414 Z" fill="#000" opacity=".28"/>
<circle cx="440" cy="190" r="34" fill="#fde68a" opacity=".85"/>
<path d="M210 436 H390 L410 470 H190 Z" fill="#374151"/>
<rect x="290" y="420" width="20" height="20" fill="#4b5563"/>
<rect x="48" y="120" width="504" height="300" rx="8" fill="url(#parla{id_})" opacity=".35"/>'''


def monitor_kavisli(id_, ek_a, ek_b):
    return ekran_grad(id_, ek_a, ek_b) + f'''
<path d="M60 140 Q300 104 540 140 L540 400 Q300 372 60 400 Z" fill="#111827"/>
<clipPath id="km{id_}"><path d="M72 152 Q300 118 528 152 L528 388 Q300 360 72 388 Z"/></clipPath>
<g clip-path="url(#km{id_})"><rect x="60" y="100" width="480" height="300" fill="url(#ek{id_})"/>
<path d="M60 330 L180 250 L260 300 L360 210 L540 330 L540 400 L60 400 Z" fill="#000" opacity=".3"/>
<circle cx="180" cy="190" r="70" fill="#fff" opacity=".12"/></g>
<path d="M250 396 Q300 388 350 396 L340 460 H260 Z" fill="#1f2937"/>
<path d="M190 470 Q300 446 410 470 L404 486 H196 Z" fill="#111827"/>
<path d="M60 140 Q300 104 540 140 L540 400 Q300 372 60 400 Z" fill="url(#parla{id_})" opacity=".3"/>'''


def magsafe(id_):
    return f'''
<path d="M300 380 C300 470 180 440 170 520" stroke="#f1f5f9" stroke-width="22" fill="none" stroke-linecap="round"/>
<path d="M300 380 C300 470 180 440 170 520" stroke="#cbd5e1" stroke-width="6" fill="none" stroke-linecap="round" opacity=".6"/>
<circle cx="300" cy="260" r="150" fill="#e2e8f0"/>
<circle cx="300" cy="260" r="138" fill="#f8fafc"/>
<circle cx="300" cy="260" r="92" fill="none" stroke="#cbd5e1" stroke-width="4"/>
<circle cx="300" cy="260" r="24" fill="none" stroke="#cbd5e1" stroke-width="4"/>
<rect x="296" y="128" width="8" height="26" rx="4" fill="#cbd5e1"/>
<circle cx="300" cy="260" r="150" fill="url(#parla{id_})"/>'''


def ssd(id_):
    return f'''
<g transform="rotate(-10 300 300)">
  <rect x="160" y="140" width="280" height="340" rx="40" fill="#2563eb"/>
  <rect x="180" y="160" width="240" height="300" rx="28" fill="#1d4ed8"/>
  <g fill="#1e40af" opacity=".9">{''.join(f'<rect x="{x}" y="{y}" width="20" height="20" rx="5"/>' for x in range(200, 400, 32) for y in range(184, 440, 32))}</g>
  <rect x="236" y="290" width="128" height="40" rx="10" fill="#0f172a" opacity=".55"/>
  <text x="300" y="318" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="22" font-weight="800" fill="#fff">T7</text>
  <rect x="278" y="466" width="44" height="16" rx="6" fill="#0f172a"/>
  <rect x="160" y="140" width="280" height="340" rx="40" fill="url(#parla{id_})"/>
</g>'''


def powerbank(id_):
    return f'''
<g transform="rotate(-8 300 300)">
  <rect x="190" y="110" width="220" height="390" rx="34" fill="#1f2937"/>
  <rect x="190" y="110" width="220" height="390" rx="34" fill="url(#parla{id_})" opacity=".5"/>
  <rect x="222" y="160" width="156" height="104" rx="14" fill="#020617"/>
  <text x="300" y="212" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="40" font-weight="800" fill="#22d3ee">86%</text>
  <text x="300" y="246" text-anchor="middle" font-family="Inter,Segoe UI,Arial" font-size="18" fill="#94a3b8">IN 140W</text>
  <rect x="236" y="96" width="34" height="18" rx="6" fill="#0f172a"/><rect x="284" y="96" width="34" height="18" rx="6" fill="#0f172a"/><rect x="332" y="96" width="34" height="18" rx="6" fill="#0f172a"/>
  <rect x="270" y="420" width="60" height="10" rx="5" fill="#374151"/>
</g>'''


# ----------------------------------------------------------------------------- ürün listesi
URUNLER = {
    "iphone-16-pro": (telefon, dict(govde="#c9b7a3", cerceve="#8f8172", ek_a="#22d3ee", ek_b="#2563eb", kamera="ucgen"), "#eef6fb", "#d7e9f3"),
    "galaxy-s25-ultra": (telefon, dict(govde="#5f6b78", cerceve="#3b434c", ek_a="#14b8a6", ek_b="#1e3a8a", kamera="dikey", koseler=22), "#eef5f8", "#d3e4ec"),
    "pixel-9-pro": (telefon, dict(govde="#efe9de", cerceve="#c9c1b3", ek_a="#fbbf24", ek_b="#ef4444", kamera="bar"), "#f8f4ec", "#ece2d2"),
    "xiaomi-15": (telefon, dict(govde="#3f7d64", cerceve="#2c5a48", ek_a="#10b981", ek_b="#0ea5e9", kamera="kare"), "#eef8f3", "#d4ebe0"),
    "macbook-air-m3": (laptop, dict(govde="#2e3a48", cerceve="#1e2630", ek_a="#06b6d4", ek_b="#1e40af"), "#eef4f9", "#d6e3ee"),
    "thinkpad-x1-carbon": (laptop, dict(govde="#26292e", cerceve="#17191c", ek_a="#334155", ek_b="#0ea5e9", nokta="#ef4444"), "#f1f4f7", "#d9e0e7"),
    "rog-strix-g16": (laptop, dict(govde="#2a2e36", cerceve="#16181d", ek_a="#f43f5e", ek_b="#f59e0b", rgb=True), "#f6f1f1", "#e6d9da"),
    "dell-xps-14": (laptop, dict(govde="#c7ccd4", cerceve="#1f2937", ek_a="#2dd4bf", ek_b="#2563eb"), "#f1f6f9", "#dbe6ee"),
    "ipad-air-m2": (tablet, dict(govde="#9bbbe0", cerceve="#6f93bd", ek_a="#2dd4bf", ek_b="#0284c7", kalem="#f8fafc"), "#eef6fc", "#d5e6f5"),
    "galaxy-tab-s10-plus": (tablet, dict(govde="#4b5563", cerceve="#374151", ek_a="#f472b6", ek_b="#2563eb", kalem="#9ca3af"), "#f3f4f8", "#dfe2ea"),
    "airpods-pro-2": (kulakici, dict(kutu="#f8fafc", kulaklik_rengi="#ffffff"), "#eef5fa", "#d8e6f0"),
    "sony-wh-1000xm5": (kulaklik, dict(govde="#2b2b30", yastik="#1a1a1e", vurgu="#d4a373"), "#f2f3f5", "#dcdfe4"),
    "jbl-charge-5": (hoparlor, dict(govde="#0e7490", uc="#164e63", logo="#f97316"), "#edf7f9", "#d0e8ee"),
    "bose-qc-ultra-earbuds": (kulakici, dict(kutu="#1f2937", kulaklik_rengi="#374151", led="#e5e7eb"), "#f1f3f6", "#d9dee6"),
    "apple-watch-series-10": (saat_kare, dict(kasa="#2b2f36", kordon="#0f766e", ek_a="#000", ek_b="#111"), "#eef7f6", "#d2e9e6"),
    "galaxy-watch-7": (saat_yuvarlak, dict(kasa="#c7ccd4", kordon="#e2e8f0", ek_a="#0ea5e9", ek_b="#1e3a8a"), "#f0f6fa", "#d9e6ef"),
    "garmin-fenix-8": (saat_yuvarlak, dict(kasa="#3a3f47", kordon="#111827", ek_a="#f97316", ek_b="#7c2d12", cerceve_yazi=True), "#f4f2ef", "#e2ddd6"),
    "playstation-5-slim": (lambda i: ps5(i), {}, "#eef4fa", "#d4e2f0"),
    "xbox-series-x": (lambda i: xbox(i), {}, "#eef5ef", "#d5e6d6"),
    "nintendo-switch-oled": (switch, dict(ek_a="#f43f5e", ek_b="#0ea5e9"), "#f7f2f4", "#e8dbe1"),
    "lg-oled-c4-55": (tv, dict(ek_a="#0ea5e9", ek_b="#7c3aed"), "#eef3f9", "#d6e0ec"),
    "odyssey-g7-32": (monitor_kavisli, dict(ek_a="#06b6d4", ek_b="#0f172a"), "#eef5f8", "#d3e3ea"),
    "magsafe-sarj-25w": (lambda i: magsafe(i), {}, "#eef5fa", "#d9e6f1"),
    "samsung-t7-shield-2tb": (lambda i: ssd(i), {}, "#eef3fb", "#d6e1f3"),
    "anker-737-powerbank": (lambda i: powerbank(i), {}, "#eff5f8", "#d6e4eb"),
}


def main():
    CIKTI.mkdir(parents=True, exist_ok=True)
    for i, (ad, (sablon, param, ton, ton2)) in enumerate(URUNLER.items()):
        id_ = f"u{i}"
        govde = sablon(id_, **param) if param else sablon(id_)
        (CIKTI / f"{ad}.svg").write_text(sahne(govde, ton, ton2, id_), encoding="utf-8")
    print(f"{len(URUNLER)} görsel üretildi: {CIKTI}")


if __name__ == "__main__":
    main()

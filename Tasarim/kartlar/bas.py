"""Parça (rol) kartlarını Kartlar/Parca-Kartlari.md'den basılacak PDF'e çevirir.

Çalıştır:  ~/.cache/clevio-vektor/bin/python -I Tasarim/kartlar/bas.py
Çıktı:     Kartlar/Basim/Parca-Kartlari.pdf (tek deste)
           Tasarim/kartlar/_build/*.html (ara dosya)

Yerleşim: A4 dikey, 2 x 2 A6 kart (105 x 148,5 mm), kesim yalnız ortadaki artı boyunca (sayfa
başına 2 kesim). Her sayfa bir mekaniğin 4 kartı; son iki sayfa yedekler. Sayfalar ön / arka
sırayla gelir: çift taraflı baskıda uzun kenardan çevir. Arka yüzler hep aynı olduğu
için ayna hizası sorun çıkarmaz.
"""
import base64
import html
import re
import subprocess
import sys
from pathlib import Path

KOK = Path(__file__).resolve().parents[2]          # Workshop_101
TAS = KOK / "Tasarim"
KAYNAK = KOK / "Kartlar" / "Parca-Kartlari.md"
CIKTI = KOK / "Kartlar" / "Basim"
BUILD = TAS / "kartlar" / "_build"
FONT = TAS / "kartlar" / "fonts"
ETIKET = TAS / "vektor" / "kart"
CHROME = "/Applications/Google Chrome.app/Contents/MacOS/Google Chrome"

# Mekanik renkleri (Tasarim/prompts/_stil.txt paletinden)
RENK = {1: "#3fcfae", 2: "#f2545b", 3: "#6f7fd8", 4: "#ffc93c",
        5: "#ff9248", 6: "#48b6e8", 7: "#a99bdc", 8: "#ef7fb0"}
MURDUM = "#2b2340"

# Kart sırası md'dekiyle aynı; her kartın etiket resmi
ETIKETLER = {
    1: ["rigidbody", "box_collider", "hareket2d", "layer", "sprite_renderer"],
    2: ["toplanabilir", "is_trigger", "skor", "canvas_text", "prefab"],
    3: ["tehlike", "transform", "prefab", "sprite_renderer", "is_trigger"],
    4: ["bitis", "unity_event", "panel_kazandin", "sahne_yukle", "box_collider"],
    5: ["uretici", "prefab", "rigidbody", "aralik_genislik", "transform"],
    6: ["hareketli_platform", "nokta_ab", "box_collider", "hiz", "hareket2d"],
    7: ["zamanlayici", "text_tmp", "panel_kaybettin", "unity_event", "sahne_yukle"],
    8: ["ses_cal", "audio_source", "donen", "kamera_takip", "yumusaklik"],
}

DESTE = {"zemin": "#fffdf6", "arka": "#fff4dc", "cerceve": "#ffc93c", "rol": "beyaz_rol"}


def oku():
    metin = KAYNAK.read_text(encoding="utf-8")
    satirlar = metin.splitlines()
    genel = re.search(r"^> \*(.+?)\*\s*$", metin, re.M).group(1)
    yonerge = re.search(r"^> Sıra: \*(.+?)\*", metin, re.M).group(1)

    kartlar, mek, ad_mek, yedek, kart = [], None, None, False, None
    alanlar = {"Nedir": "nedir", "Bu mekanikteki görevi": "gorev", "Nerede": "nerede",
               "Inspector'da": "inspector"}
    for s in satirlar:
        if s.startswith("## Yedek kartlar"):
            yedek = True
            continue
        h = re.match(r"^#{2,3} Mekanik (\d) · (.+)$", s)
        if h:
            mek, ad_mek = int(h.group(1)), h.group(2).strip()
            continue
        if s.startswith("---") and yedek and kartlar and kartlar[-1]["yedek"]:
            mek = None
        c = re.match(r"^\*\*(.+?)\*\*(?:\s*\*\((.+?)\)\*)?\s*$", s)
        if c and mek:
            kart = {"mek": mek, "mek_ad": ad_mek, "ad": c.group(1), "etiket": c.group(2),
                    "yedek": yedek}
            kartlar.append(kart)
            continue
        a = re.match(r"^(Nedir|Bu mekanikteki görevi|Nerede|Inspector'da): (.+)$", s)
        if a and kart:
            kart[alanlar[a.group(1)]] = a.group(2).strip()
    for k in kartlar:
        sira = [x for x in kartlar if x["mek"] == k["mek"]]
        k["no"] = sira.index(k) + 1
        k["resim"] = ETIKETLER[k["mek"]][k["no"] - 1]
        for alan in alanlar.values():
            if alan not in k:
                sys.exit(f"eksik alan {alan}: {k['ad']}")
    asil = [k for k in kartlar if not k["yedek"]]
    yed = [k for k in kartlar if k["yedek"]]
    assert len(asil) == 32 and len(yed) == 8, (len(asil), len(yed))
    return asil, yed, genel, yonerge


def e(s):
    return html.escape(s, quote=False)


def hap(s):
    """'(makul aralık 0,3-4)' ve '(Görev kartı 1)' parçalarını küçük hap etiketine çevirir."""
    s = e(s)
    s = re.sub(r"\(makul aralık ([^)]+)\)", r'<span class="hap aralik">makul aralık \1</span>', s)
    s = re.sub(r"\((Görev kartı [^)]+|Merkeze kartı[^)]*)\)", r'<span class="hap gorev">\1</span>', s)
    return s


def madde(s):
    """Inspector maddesi: ilk ': ' öncesi kalın."""
    if ": " in s:
        bas, son = s.split(": ", 1)
        return f'<b>{hap(bas)}</b><span class="iki">:</span> {hap(son)}'
    return f"<b>{hap(s)}</b>"


def isim(ad):
    m = re.match(r"^(.+?) \((.+)\)$", ad)
    if m:
        return f'{e(m.group(1))} <span class="alt">{e(m.group(2))}</span>'
    return e(ad)


def acik_mi(hexrenk):
    r, g, b = (int(hexrenk[i:i + 2], 16) / 255 for i in (1, 3, 5))
    lin = [c / 12.92 if c <= 0.03928 else ((c + 0.055) / 1.055) ** 2.4 for c in (r, g, b)]
    return 0.2126 * lin[0] + 0.7152 * lin[1] + 0.0722 * lin[2] > 0.3


def resim(ad):
    return f"../../vektor/kart/{ad}.svg"


def on_yuz(k, genel, yonerge):
    renk = RENK[k["mek"]]
    yazi = MURDUM if acik_mi(renk) else "#ffffff"
    d = DESTE
    etiket = f'<span class="hap tur">{e(k["etiket"])}</span>' if k["etiket"] else ""
    kod = f'{k["mek"]}.{k["no"]}' + (" · yedek" if k["yedek"] else "")
    maddeler = "".join(f"<li>{madde(x)}</li>" for x in k["inspector"].split(" · "))
    return f"""
<div class="hucre"><div class="kart on" style="--m:{renk};--my:{yazi};--z:{d['zemin']}">
  <div class="bas">
    <div><div class="ust">TAKIMIN · MEKANİK {k['mek']}</div><div class="mek">{e(k['mek_ad'])}</div></div>
    <div class="no">{k['mek']}</div>
  </div>
  <div class="sahne"><img src="{resim(k['resim'])}" alt=""></div>
  <div class="rol"><div class="ust koyu">ROLÜN</div>
    <div class="ad">{isim(k['ad'])} {etiket}</div></div>
  <dl class="bilgi">
    <dt>Nedir</dt><dd>{hap(k['nedir'])}</dd>
    <dt>Görevi</dt><dd>{hap(k['gorev'])}</dd>
    <dt>Nerede</dt><dd>{hap(k['nerede'])}</dd>
  </dl>
  <div class="insp"><div class="insp-bas"><span class="disli"></span>Inspector'da</div>
    <ul>{maddeler}</ul></div>
  <div class="alt-serit">
    <img class="rolcu" src="{resim(d['rol'])}" alt="">
    <div><div class="yon">{e(yonerge)}</div>
      <div class="genel">{e(genel)}</div></div>
  </div>
  <div class="imza"><span>Parçaları Bağla · OGAT Unity dersi</span><span>{e(kod)}</span></div>
</div></div>"""


def arka_yuz():
    d = DESTE
    cizgiler = "".join('<div class="cizgi"></div>' for _ in range(8))
    noktalar = "".join(f'<i style="background:{RENK[i]}">{i}</i>' for i in range(1, 9))
    return f"""
<div class="hucre"><div class="kart arka" style="--z:{d['arka']};--m:{d['cerceve']}">
  <div class="arka-ust">
    <img src="{resim('arka_yuz')}" alt="">
    <div><div class="baslik">Parçaları Bağla</div>
      <div class="altbaslik">OGAT Unity dersi</div></div>
  </div>
  <div class="not-bas">Notlarım</div>
  {cizgiler}
  <div class="sekiz">{noktalar}<span>8 mekanik, tek oyun</span></div>
  <div class="kucuk">Kart sende kalır. Değerleri, takıldığın yeri, aklına gelen fikri buraya yaz.</div>
</div></div>"""


def font_css():
    def b64(ad):
        return base64.b64encode((FONT / ad).read_bytes()).decode()
    css = f"""@font-face{{font-family:'Baloo 2';src:url(data:font/ttf;base64,{b64('Baloo2.wght.ttf')}) format('truetype');font-weight:400 800;}}\n"""
    for ad, w in (("Regular", 400), ("Medium", 500), ("SemiBold", 600), ("Bold", 700)):
        css += f"""@font-face{{font-family:'Lexend';src:url(data:font/ttf;base64,{b64(f'Lexend-{ad}.ttf')}) format('truetype');font-weight:{w};}}\n"""
    return css


STIL = r"""
@page{size:210mm 297mm;margin:0}
*{box-sizing:border-box;margin:0;padding:0}
html,body{width:210mm;font-family:'Lexend',sans-serif;color:#2b2340;-webkit-print-color-adjust:exact;print-color-adjust:exact}
.sayfa{width:210mm;height:297mm;position:relative;display:grid;grid-template-columns:105mm 105mm;grid-template-rows:148.5mm 148.5mm;page-break-after:always;overflow:hidden;background:#fff}
.sayfa:last-child{page-break-after:auto}
.kesim-d,.kesim-y{position:absolute;border:0 dashed #c9c3d6;z-index:2}
.kesim-d{left:105mm;top:0;bottom:0;border-left-width:.25mm}
.kesim-y{top:148.5mm;left:0;right:0;border-top-width:.25mm}
.hucre{width:105mm;height:148.5mm;padding:3.6mm;position:relative}
.kart{width:100%;height:100%;border-radius:5mm;background:var(--z);border:.7mm solid var(--m);overflow:hidden;display:flex;flex-direction:column;padding:3.2mm 3.6mm 2.4mm;font-size:var(--fs,6.9pt);line-height:1.32}
.bas{display:flex;align-items:center;justify-content:space-between;background:var(--m);color:var(--my);margin:-3.2mm -3.6mm 0;padding:2.4mm 3.6mm 2.2mm;border-bottom:.7mm solid rgba(43,35,64,.12)}
.ust{font-family:'Lexend';font-weight:600;font-size:5.3pt;letter-spacing:.09em;opacity:.85}
.ust.koyu{color:var(--m);filter:brightness(.72);opacity:1}
.mek{font-family:'Baloo 2';font-weight:800;font-size:12.5pt;line-height:1.02;margin-top:.3mm}
.no{width:9.4mm;height:9.4mm;border-radius:50%;background:#fff;color:#2b2340;font-family:'Baloo 2';font-weight:800;font-size:15pt;display:flex;align-items:center;justify-content:center;padding-top:.6mm;border:.6mm solid #2b2340;flex:none}
.sahne{flex:1 1 auto;min-height:22mm;margin:2.4mm 0 1.6mm;border-radius:4mm;position:relative;display:flex;align-items:center;justify-content:center;
  background:color-mix(in srgb,var(--m) 20%,var(--z));overflow:hidden}
.sahne::before,.sahne::after{content:'';position:absolute;border-radius:50%;background:color-mix(in srgb,var(--m) 34%,var(--z))}
.sahne::before{width:7mm;height:7mm;left:4mm;top:3mm}
.sahne::after{width:4mm;height:4mm;right:6mm;bottom:4mm}
.sahne img{position:relative;z-index:1;height:88%;max-width:86%;object-fit:contain}
.rol{margin-bottom:1.3mm}
.ad{font-family:'Baloo 2';font-weight:800;font-size:17pt;line-height:1;margin-top:.4mm;display:flex;align-items:baseline;flex-wrap:wrap;gap:0 1.6mm}
.ad .alt{font-weight:600;font-size:10pt;color:#6b6380}
.hap{display:inline-block;font-family:'Lexend';font-weight:600;font-size:.78em;line-height:1.25;padding:.15mm 1.3mm .2mm;border-radius:2mm;white-space:nowrap;vertical-align:.06em}
.hap.tur{font-size:6pt;background:#2b2340;color:#fff;align-self:center;padding:.3mm 1.6mm}
.hap.aralik{background:color-mix(in srgb,var(--m) 30%,#fff);color:#2b2340}
.hap.gorev{background:#2b234014;color:#4d4563;font-weight:500}
.bilgi{display:grid;grid-template-columns:11.5mm 1fr;gap:.9mm 1.4mm;margin-bottom:1.6mm}
.bilgi dt{font-weight:700;font-size:.86em;color:color-mix(in srgb,var(--m) 55%,#2b2340);padding-top:.1em}
.insp{background:#fff;border:.35mm dashed color-mix(in srgb,var(--m) 75%,#2b2340);border-radius:3mm;padding:1.4mm 2mm 1.5mm;margin-bottom:1.8mm}
.insp-bas{font-family:'Baloo 2';font-weight:800;font-size:9pt;line-height:1;display:flex;align-items:center;gap:1.2mm;margin-bottom:.8mm}
.disli{width:3mm;height:3mm;border-radius:50%;background:var(--m);border:.5mm solid #2b2340;box-shadow:0 0 0 .45mm #fff,0 0 0 .8mm #2b2340}
.insp ul{list-style:none}
.insp li{position:relative;padding-left:2.6mm;margin-top:.55mm}
.insp li::before{content:'';position:absolute;left:.3mm;top:.55em;width:1.3mm;height:1.3mm;border-radius:50%;background:var(--m);border:.25mm solid #2b2340}
.insp b{font-weight:600}
.alt-serit{display:flex;align-items:center;gap:2mm;margin-top:auto;padding-top:1.4mm;border-top:.3mm solid #2b23401f}
.rolcu{width:11mm;height:11mm;object-fit:contain;flex:none}
.yon{font-family:'Baloo 2';font-weight:800;font-size:8.6pt;line-height:1.08}
.genel{font-size:5.6pt;line-height:1.3;color:#4d4563;margin-top:.4mm}
.imza{display:flex;justify-content:space-between;font-size:5pt;color:#8a83a0;margin-top:1mm;letter-spacing:.02em}
/* arka */
.kart.arka{padding:5mm 6mm 4mm}
.arka-ust{display:flex;align-items:center;gap:3mm;margin-bottom:4mm}
.arka-ust img{width:27mm;height:33mm;object-fit:contain;flex:none}
.baslik{font-family:'Baloo 2';font-weight:800;font-size:19pt;line-height:1}
.altbaslik{font-size:7pt;color:#4d4563;margin:.6mm 0 2mm}
.not-bas{font-family:'Baloo 2';font-weight:800;font-size:11pt;margin-bottom:1mm}
.cizgi{height:7.6mm;border-bottom:.3mm dashed #2b234055}
.sekiz{margin-top:auto;display:flex;align-items:center;gap:1.1mm;margin-bottom:1.6mm}
.sekiz i{font-style:normal;width:5.4mm;height:5.4mm;border-radius:50%;border:.45mm solid #2b2340;display:flex;align-items:center;justify-content:center;font-family:'Baloo 2';font-weight:800;font-size:7.5pt;padding-top:.4mm}
.sekiz span{font-family:'Baloo 2';font-weight:700;font-size:8pt;margin-left:1.4mm}
.kucuk{font-size:5.6pt;color:#4d4563}
@media screen{body{background:#ddd}.sayfa{margin:0 auto 8mm;box-shadow:0 1mm 4mm #0003}}
"""

SIGDIR = r"""
<script>
document.fonts.ready.then(()=>{
  for (const k of document.querySelectorAll('.kart.on')) {
    let fs = 6.9;
    while (k.scrollHeight > k.clientHeight + 1 && fs > 5.6) {
      fs -= 0.1; k.style.setProperty('--fs', fs.toFixed(2) + 'pt');
    }
    if (k.scrollHeight > k.clientHeight + 1) console.log('TASTI ' + k.querySelector('.imza').innerText);
  }
  document.body.dataset.hazir = '1';
});
</script>"""


def sayfa(hucreler):
    return '<section class="sayfa"><i class="kesim-d"></i><i class="kesim-y"></i>' + "".join(hucreler) + "</section>"


def deste_html(asil, yed, genel, yonerge):
    gruplar = [asil[i:i + 4] for i in range(0, 32, 4)] + [yed[0:4], yed[4:8]]
    arka = [arka_yuz()] * 4
    govde = []
    for g in gruplar:
        govde.append(sayfa(on_yuz(k, genel, yonerge) for k in g))
        govde.append(sayfa(arka))
    return f"""<!DOCTYPE html><html lang="tr"><head><meta charset="utf-8">
<title>Parça kartları</title><style>{font_css()}{STIL}</style></head>
<body>{''.join(govde)}{SIGDIR}</body></html>"""


def chrome(*arg):
    subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars",
                    "--allow-file-access-from-files", "--virtual-time-budget=15000", *arg],
                   check=True, capture_output=True)


def main():
    asil, yed, genel, yonerge = oku()
    BUILD.mkdir(parents=True, exist_ok=True)
    CIKTI.mkdir(parents=True, exist_ok=True)
    h = BUILD / "kartlar.html"
    h.write_text(deste_html(asil, yed, genel, yonerge), encoding="utf-8")
    pdf = CIKTI / "Parca-Kartlari.pdf"
    chrome("--no-pdf-header-footer", f"--print-to-pdf={pdf}", h.as_uri())
    print("PDF", pdf)

if __name__ == "__main__":
    main()

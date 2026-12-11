"""Vektör ustalarından (vektor/*.svg) Unity sprite'larını üretir ve .meta ayarlarını günceller.

  ~/.cache/clevio-vektor/bin/python -I Tasarim/unity_teslim.py [--proje <Unity projesi>]

--proje verilmezse bu depo; denemeyi bir kopyada yapmak için kopyanın yolu.

Dünya ölçüleri eski piksel yer tutucularla aynı kalır (sahneler, collider'lar ve prefab'lar değişmez):
nesne sprite'ları 1 birim = 256 px, arka plan katmanları kendi PPU'larıyla. Döşenen katmanlar (zemin,
toprak, gökyüzü, dağlar, tepeler) aynalanarak dikişsiz yapılır; özgün çizim ortada, aynası iki yanda.
Oyuncu sayfası 15 kare, 4x4 ızgara; kare adları ve kimlikleri korunur, animasyonlar aynı kalır.

Kontrast (Efe, 11 Ara): arka plan katmanlarına (gökyüzü, ay, bulutlar, dağlar, tepeler) siyah örtü ve hafif
derinlik bulanıklığı pişirilir; oyuncunun arkasına krem bir çıkartma kenarı ve yumuşak bir parlama çizilir.
Sahnede ek nesne yok: katılımcı Hierarchy'de yalnız Oyuncu'yu görür, parlamaya tıklasa da Oyuncu seçilir.
"""
import io, re, sys
from pathlib import Path

import numpy as np
import resvg_py
from PIL import Image, ImageOps
from scipy import ndimage as ndi

ROOT = Path(__file__).resolve().parent.parent
VEK = ROOT / "Tasarim" / "vektor"
PROJE = Path(sys.argv[sys.argv.index("--proje") + 1]) if "--proje" in sys.argv else ROOT
SPR = PROJE / "Assets" / "_Atolye" / "Sprites"
ONIZLEME = ROOT / "Tasarim" / "onizleme"


def svg_text(key):
    return (VEK / f"{key}.svg").read_text()


def render(svg, w, h, view=None):
    """SVG'yi w×h piksele çizer; view=(x, y, vw, vh) verilirse yalnız o bölge."""
    if view is not None:
        x, y, vw, vh = view
        svg = re.sub(r"<svg([^>]*)>", lambda m: re.sub(r'(viewBox|width|height)="[^"]*"', "", m.group(0)).replace(
            "<svg", f'<svg viewBox="{x:.2f} {y:.2f} {vw:.2f} {vh:.2f}" width="{w}" height="{h}"', 1), svg, count=1)
        return Image.open(io.BytesIO(bytes(resvg_py.svg_to_bytes(svg_string=svg)))).convert("RGBA")
    return Image.open(io.BytesIO(bytes(resvg_py.svg_to_bytes(svg_string=svg, width=int(w), height=int(h))))).convert("RGBA")


def viewbox(svg):
    return [float(v) for v in re.search(r'viewBox="([^"]+)"', svg).group(1).split()]


def content_box(svg, probe=1600):
    """İçeriğin (alfa > 0) SVG birimlerindeki kutusu."""
    vb = viewbox(svg)
    sc = probe / vb[2]
    im = render(svg, probe, round(vb[3] * sc))
    a = np.array(im)[:, :, 3]
    ys, xs = np.nonzero(a > 8)
    pad = 2
    return ((xs.min() - pad) / sc, (ys.min() - pad) / sc, (xs.max() + 1 + pad) / sc, (ys.max() + 1 + pad) / sc)


def fit(svg, box, cw, ch, fill_w, fill_h, anchor="center"):
    """box içeriğini cw×ch tuvale, fill oranlarını aşmadan, oranı koruyarak yerleştirir."""
    x0, y0, x1, y1 = box
    bw, bh = x1 - x0, y1 - y0
    s = min(cw * fill_w / bw, ch * fill_h / bh)
    w, h = max(1, round(bw * s)), max(1, round(bh * s))
    art = render(svg, w, h, (x0, y0, bw, bh))
    canvas = Image.new("RGBA", (cw, ch), (0, 0, 0, 0))
    x = (cw - w) // 2
    y = {"center": (ch - h) // 2, "bottom": ch - h, "top": 0}[anchor]
    canvas.alpha_composite(art, (x, y))
    return canvas


def seamless(a):
    """[sol yarının aynası | özgün | sağ yarının aynası]: kenarlar ve tekrar dikişsiz, özgün çizim ortada."""
    w, h = a.size
    left = ImageOps.mirror(a.crop((0, 0, w // 2, h)))
    right = ImageOps.mirror(a.crop((w // 2, 0, w, h)))
    out = Image.new("RGBA", (left.width + w + right.width, h))
    out.paste(left, (0, 0)); out.paste(a, (left.width, 0)); out.paste(right, (left.width + w, 0))
    return out


def save(im, name):
    im.save(SPR / f"{name}.png", optimize=True)
    ONIZLEME.mkdir(exist_ok=True)
    print(f"{name}.png {im.size[0]}x{im.size[1]}")


def set_meta(name, ppu, mip, max_size=4096, rects=None):
    p = SPR / f"{name}.png.meta"
    t = p.read_text()
    t = re.sub(r"spritePixelsToUnits: [0-9.]+", f"spritePixelsToUnits: {ppu}", t)
    t = re.sub(r"(\n    )filterMode: \d", r"\1filterMode: 1", t)
    t = re.sub(r"enableMipMap: \d", f"enableMipMap: {1 if mip else 0}", t)
    t = re.sub(r"maxTextureSize: \d+", f"maxTextureSize: {max_size}", t)
    if rects:
        for sprite, (x, y, w, h) in rects.items():
            t = re.sub(rf"(name: {sprite}\n      rect:\n        serializedVersion: 2\n)        x: [-0-9.]+\n        y: [-0-9.]+\n        width: [0-9.]+\n        height: [0-9.]+",
                       rf"\g<1>        x: {x}\n        y: {y}\n        width: {w}\n        height: {h}", t)
    p.write_text(t)


CELL = 256

# ---------- kontrast ayarları ----------
ORTU = 0.35  # arka plana pişirilen siyah örtünün opaklığı (0 = örtü yok)
# derinlik bulanıklığı, dünya birimiyle (kamera 10 birim yüksek: 1080p'de 1 birim ~ 108 ekran pikseli)
BULANIK = {"Gokyuzu": 0.012, "Ay": 0.008, "Bulutlar": 0.035, "Daglar": 0.045, "Tepeler": 0.035}
OYUNCU_HUCRE = 384            # 256 px çizim + her yanda 64 px parlama payı; pivot ortada, dünya yeri aynı
KENAR_RENK = (255, 244, 214)  # çıkartma kenarı ve parlama: yıldızların kremi
KENAR_PX = 6                  # krem kenarın kalınlığı (doku pikseli; 256 px = 1 birim)
PARLAMA_SIGMA = (7, 18)       # bloom: dar ve parlak iç hale + geniş ve soluk dış hale (doku pikseli)
PARLAMA_GUC = (0.9, 0.5)      # iki halenin en parlak yerdeki opaklığı


def arka(im, name, ppu, kenar="nearest", isik_koru=False):
    """Arka plan katmanı: önce bulanıklık (önçarpımlı alfa, kenarda kirli hale olmasın), sonra siyah örtü.
    Örtü her katmana aynı oranla pişince sonuç, bütün arka planın üstüne tek bir yarı saydam siyah
    katman koymakla birebir aynıdır. isik_koru: gecenin ışıkları (yıldızlar, ay) örtüden korunur, karartılınca
    çamur rengine dönüyorlar."""
    a = np.asarray(im).astype(np.float32) / 255
    rgb, al = a[..., :3], a[..., 3:4]
    pm = np.concatenate([rgb * al, al], -1)
    sig = BULANIK[name] * ppu
    mode = ("nearest", "wrap") if kenar == "wrap" else kenar
    for c in range(4):
        pm[..., c] = ndi.gaussian_filter(pm[..., c], sig, mode=mode)
    al = pm[..., 3:4]
    rgb = np.where(al > 1e-4, pm[..., :3] / np.maximum(al, 1e-4), 0)
    ortu = np.full(al.shape, ORTU, np.float32)
    if isik_koru:
        lum = (rgb * np.array([0.2126, 0.7152, 0.0722], np.float32)).sum(-1, keepdims=True)
        t = np.clip((lum - 0.72) / (0.9 - 0.72), 0, 1)
        ortu *= 1 - t * t * (3 - 2 * t)
    rgb = rgb * (1 - ortu)
    out = np.concatenate([np.clip(rgb, 0, 1), np.clip(al, 0, 1)], -1)
    return Image.fromarray((out * 255 + 0.5).astype(np.uint8), "RGBA")


def parlama(cell, guc):
    """Oyuncu karesinin arkasına krem çıkartma kenarı ve yumuşak parlama (bloom yerine; Built-in RP'de
    post-processing yok)."""
    a = np.asarray(cell)[..., 3].astype(np.float32) / 255
    govde = a > 0.5
    kenar = ndi.gaussian_filter(ndi.binary_dilation(govde, iterations=KENAR_PX).astype(np.float32), 0.8)
    genis = ndi.binary_dilation(govde, iterations=KENAR_PX + 3).astype(np.float32)
    ic = np.clip(ndi.gaussian_filter(genis, PARLAMA_SIGMA[0]) * 1.6, 0, 1) * PARLAMA_GUC[0] * guc
    dis = np.clip(ndi.gaussian_filter(genis, PARLAMA_SIGMA[1]) * 1.4, 0, 1) * PARLAMA_GUC[1] * guc
    alfa = np.maximum(kenar, 1 - (1 - ic) * (1 - dis))
    lay = np.zeros(a.shape + (4,), np.uint8)
    lay[..., :3] = KENAR_RENK
    lay[..., 3] = (alfa * 255 + 0.5).astype(np.uint8)
    out = Image.fromarray(lay, "RGBA")
    out.alpha_composite(cell)
    return out

# ---------- nesneler (1 birim = 256 px) ----------
def objects():
    for key, name, (cw, ch), (fw, fh), anchor in [
        ("elma", "Elma", (CELL, CELL), (0.9, 0.92), "center"),
        ("diken", "Diken", (CELL, CELL), (0.97, 0.97), "center"),
        ("ay", "Ay", (CELL, CELL), (0.94, 0.94), "center"),
        ("bayrak", "Bayrak", (CELL, 2 * CELL), (0.98, 0.98), "bottom"),
        ("platform", "Platform", (3 * CELL, CELL), (1.0, 1.0), "top"),
    ]:
        svg = svg_text(key)
        im = fit(svg, content_box(svg), cw, ch, fw, fh, anchor)
        if name in BULANIK:
            im = arka(im, name, CELL, kenar="constant", isik_koru=True)
        save(im, name)
        set_meta(name, CELL, mip=True)


# ---------- oyuncu: 8 poz → 15 kare ----------
FRAMES = ["Bekle_0", "Bekle_1", "Bekle_2", "Bekle_3", "Bekle_4", "Bekle_5", "Bekle_6", "Bekle_7",
          "Kos_0", "Kos_1", "Kos_2", "Kos_3", "Zipla_0", "Dus_0", "Dus_1"]
# pozlar: 0 bekle · 1 nefes · 2 göz kırpma · 3 koşu A · 4 koşu B · 5 koşu C · 6 zıplama · 7 düşme
POSE_OF = [0, 0, 0, 1, 1, 0, 0, 2, 3, 4, 5, 4, 6, 7, 7]


def player():
    svg = svg_text("kahraman.pozlar")
    vb = viewbox(svg)
    probe = 2400
    sc = probe / vb[2]
    a = np.array(render(svg, probe, round(vb[3] * sc)))[:, :, 3] > 8
    lab, n = ndi.label(ndi.binary_dilation(a, iterations=3))
    H, W = a.shape
    boxes = {}
    for i, sl in enumerate(ndi.find_objects(lab), 1):
        if (lab[sl] == i).sum() < 200:
            continue
        cy, cx = (sl[0].start + sl[0].stop) / 2, (sl[1].start + sl[1].stop) / 2
        cell = int(cy // (H / 2)) * 4 + int(cx // (W / 4))
        b = boxes.get(cell)
        nb = (sl[1].start, sl[0].start, sl[1].stop, sl[0].stop)
        boxes[cell] = nb if b is None else (min(b[0], nb[0]), min(b[1], nb[1]), max(b[2], nb[2]), max(b[3], nb[3]))
    assert sorted(boxes) == list(range(8)), boxes
    # ortak ölçek: en geniş ve en uzun poz hücreye sığar
    maxw = max(b[2] - b[0] for b in boxes.values())
    maxh = max(b[3] - b[1] for b in boxes.values())
    s = min(CELL * 0.97 / maxw, CELL * 0.985 / maxh)  # probe px → hücre px
    poses = []
    for c in range(8):
        x0, y0, x1, y1 = boxes[c]
        w, h = round((x1 - x0) * s), round((y1 - y0) * s)
        art = render(svg, w, h, (x0 / sc, y0 / sc, (x1 - x0) / sc, (y1 - y0) / sc))
        # yatay hiza: gövdenin kütle merkezi hücre ortasına
        al = np.array(art)[:, :, 3].astype(float)
        mx = (al.sum(0) * np.arange(w)).sum() / al.sum()
        cell = Image.new("RGBA", (CELL, CELL), (0, 0, 0, 0))
        x = int(round(CELL / 2 - mx))
        x = max(0, min(CELL - w, x))
        cell.alpha_composite(art, (x, CELL - h))
        poses.append(cell)
    C, pay = OYUNCU_HUCRE, (OYUNCU_HUCRE - CELL) // 2
    sheet = Image.new("RGBA", (4 * C, 4 * C), (0, 0, 0, 0))
    rects = {}
    for i, (fname, pose) in enumerate(zip(FRAMES, POSE_OF)):
        col, row = i % 4, i // 4
        cell = Image.new("RGBA", (C, C), (0, 0, 0, 0))
        cell.alpha_composite(poses[pose], (pay, pay))
        # bekleme karelerinde parlama nefesle birlikte hafifçe kısılıp açılır
        guc = 0.85 + 0.15 * np.cos(2 * np.pi * i / 8) if fname.startswith("Bekle") else 1.0
        sheet.alpha_composite(parlama(cell, guc), (col * C, row * C))
        rects[f"Oyuncu_{fname}"] = (col * C, (3 - row) * C, C, C)
    save(sheet, "Oyuncu")
    set_meta("Oyuncu", CELL, mip=True, rects=rects)


# ---------- döşenen zemin ve arka plan ----------
def tiles():
    # Zemin: 1 birim yüksek şerit, çim üstü sprite'ın üstü (collider üstü) olur
    svg = svg_text("zemin")
    x0, y0, x1, y1 = content_box(svg)
    vb = viewbox(svg)
    inset = vb[2] * 0.004  # şerit tuvalin iki kenarına değiyor; kenar yumuşatması dikiş bırakmasın diye biraz içeriden
    x0, x1 = inset, vb[2] - inset
    bw, bh = x1 - x0, y1 - y0
    w = round(CELL * bw / bh)
    a = render(svg, w, CELL, (x0, y0, bw, bh))
    save(seamless(a), "Zemin"); set_meta("Zemin", CELL, mip=True)

    # Toprak: kare doku, iki eksende aynalanır → 8×8 birim
    svg = svg_text("toprak")
    t = render(svg, 512, 512)
    top = Image.new("RGBA", (1024, 1024))
    top.paste(t, (0, 0)); top.paste(ImageOps.mirror(t), (512, 0))
    top.paste(ImageOps.flip(t), (0, 512)); top.paste(ImageOps.flip(ImageOps.mirror(t)), (512, 512))
    save(top, "Toprak"); set_meta("Toprak", 128, mip=False)

    # Gökyüzü: 16×12 birimlik özgün ortada, 32×12 birim, PPU 96
    svg = svg_text("gokyuzu")
    save(arka(seamless(render(svg, 16 * 96, 12 * 96)), "Gokyuzu", 96, "wrap", isik_koru=True), "Gokyuzu"); set_meta("Gokyuzu", 96, mip=False)

    # Dağlar: 8 birimlik katmanın %80'i dağ (zirveler ~ +1,4), genişlik içeriğin oranından; PPU 96
    save(arka(seamless(layer("daglar", 8, 96, 0.80)), "Daglar", 96, "wrap"), "Daglar"); set_meta("Daglar", 96, mip=False)

    # Tepeler: 5 birimlik katmanın tamamı (tepe sırtı zeminin ~1,2 birim üstünde, ağaçlar en üstte); PPU 110 (4096 px sınırı)
    save(arka(seamless(layer("tepeler", 5, 110, 1.0)), "Tepeler", 110, "wrap"), "Tepeler"); set_meta("Tepeler", 110, mip=False)

    # Bulutlar: 16×3 birim, bulutlar küçük ve ortada, kenarlar boş (dikiş yok), PPU 128
    svg = svg_text("bulutlar")
    save(arka(fit(svg, content_box(svg), 16 * 128, 3 * 128, 0.7, 0.5, "center"), "Bulutlar", 128, "constant"), "Bulutlar")
    set_meta("Bulutlar", 128, mip=False)


def layer(key, units_h, ppu, fill):
    """Kenardan kenara katman: içerik katman yüksekliğinin fill oranına ölçeklenir, tabana oturur."""
    svg = svg_text(key)
    x0, y0, x1, y1 = edge_box(svg)
    H = units_h * ppu
    h = round(H * fill)
    w = round(h * (x1 - x0) / (y1 - y0))
    art = trim_sides(render(svg, w, h, (x0, y0, x1 - x0, y1 - y0)))
    w = art.width
    out = Image.new("RGBA", (w, H), (0, 0, 0, 0))
    out.alpha_composite(art, (0, H - h))
    return out


def trim_sides(art, pay=3):
    """Çizimin yan kenarındaki şeffaf payı ve dikey konturu atar: aynalanınca birleşimde yarık ve
    çift çizgi kalmasın. Alt bandın tamamen dolu olduğu ilk sütundan başlar, koyu kontur sütunlarını atlar."""
    a = np.asarray(art).astype(np.int32)
    h = a.shape[0]
    alfa = a[..., 3]
    koyu = (a[..., :3].sum(-1) < 220) & (alfa > 200)
    dolu = (alfa[int(h * 0.88):] > 250).all(0)
    kontur = koyu[int(h * 0.6):].mean(0) > 0.3

    def kenar(sira):
        for x in sira:
            if dolu[x] and not kontur[x]:
                return x
        raise SystemExit("katmanın alt bandı hiç dolmuyor")

    sol = kenar(range(a.shape[1])) + pay
    sag = kenar(range(a.shape[1] - 1, -1, -1)) - pay
    return art.crop((sol, 0, sag + 1, h))


def edge_box(svg):
    """Kenardan kenara katman: yatayda tuvalin tamamı, dikeyde içerik; alttaki kontur çizgisi kırpılır."""
    x0, y0, x1, y1 = content_box(svg)
    vb = viewbox(svg)
    trim = vb[2] / 90 * 1.15  # alttaki kontur (tuval genişliğinin ~1/90)
    inset = vb[2] * 0.004
    return (inset, y0, vb[2] - inset, y1 - trim)


if __name__ == "__main__":
    objects()
    player()
    tiles()

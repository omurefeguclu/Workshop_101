"""2x2 çıkartma sayfalarının SVG'sini (vektor/kart.mN.svg) tek tek çizimlere böler: vektor/kart/<ad>.svg.
Her şekil (path), ilk noktası hangi çıkartmanın kutusundaysa ona gider; viewBox çıkartmanın kutusudur."""
import io, re
from pathlib import Path
import numpy as np, resvg_py
from PIL import Image
from scipy import ndimage as ndi

VEK = Path(__file__).resolve().parent.parent / "vektor"
SAYFALAR = {
    "kart.m1": ["rigidbody", "box_collider", "hareket2d", "layer"],
    "kart.m2": ["toplanabilir", "is_trigger", "skor", "canvas_text"],
    "kart.m3": ["tehlike", "transform", "prefab", "sprite_renderer"],
    "kart.m4": ["bitis", "unity_event", "panel_kazandin", "sahne_yukle"],
    "kart.m5": ["uretici", "aralik_genislik", "hareketli_platform", "nokta_ab"],
    "kart.m6": ["hiz", "zamanlayici", "text_tmp", None],  # sağ alttaki panel kullanılmıyor (bulut dışarıda kaldı)
    "kart.m7": ["ses_cal", "audio_source", "donen", "kamera_takip"],
    "kart.m8": ["yumusaklik", "arka_yuz", "beyaz_rol", "yesil_rol"],
    "kart.kaybettin": ["panel_kaybettin"],
}
ORTA_DISLA = {"kart.m6"}

def bol(sayfa, adlar):
    svg = (VEK / f"{sayfa}.svg").read_text()
    vb = [float(v) for v in re.search(r'viewBox="([^"]+)"', svg).group(1).split()]
    probe = 1200; sc = probe / vb[2]
    im = Image.open(io.BytesIO(bytes(resvg_py.svg_to_bytes(svg_string=svg, width=probe, height=round(vb[3] * sc))))).convert("RGBA")
    a = np.array(im)[:, :, 3] > 8
    H, W = a.shape
    lab, _ = ndi.label(ndi.binary_dilation(a, iterations=2))
    kutular = {}
    for i, sl in enumerate(ndi.find_objects(lab), 1):
        cy, cx = (sl[0].start + sl[0].stop) / 2 / H, (sl[1].start + sl[1].stop) / 2 / W
        if sayfa in ORTA_DISLA and 0.36 < cx < 0.64 and 0.36 < cy < 0.64:
            continue
        q = 0 if len(adlar) == 1 else int(cy >= 0.5) * 2 + int(cx >= 0.5)
        b = (sl[1].start / sc, sl[0].start / sc, sl[1].stop / sc, sl[0].stop / sc)
        o = kutular.get(q)
        kutular[q] = b if o is None else (min(o[0], b[0]), min(o[1], b[1]), max(o[2], b[2]), max(o[3], b[3]))
    head = svg[:svg.index("<path")]
    paths = re.findall(r"<path[^>]*/>", svg)
    for q, ad in enumerate(adlar):
        if ad is None:
            continue
        x0, y0, x1, y1 = kutular[q]
        pad = 0.02 * max(x1 - x0, y1 - y0)
        x0, y0, x1, y1 = x0 - pad, y0 - pad, x1 + pad, y1 + pad
        keep = []
        for p in paths:
            m = re.search(r'd="M\s*([-0-9.]+)[ ,]([-0-9.]+)', p)
            tr = re.search(r'translate\(([-0-9.]+)[ ,]([-0-9.]+)\)', p)
            px, py = float(m.group(1)), float(m.group(2))
            if tr: px += float(tr.group(1)); py += float(tr.group(2))
            if x0 <= px <= x1 and y0 <= py <= y1:
                keep.append(p)
        h = re.sub(r"<svg[^>]*>", f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{x0:.1f} {y0:.1f} {x1-x0:.1f} {y1-y0:.1f}">', head)
        (VEK / "kart" / f"{ad}.svg").write_text(h + "\n".join(keep) + "\n</svg>\n")
        print(ad, len(keep), "şekil")

if __name__ == "__main__":
    for s, a in SAYFALAR.items():
        if (VEK / f"{s}.svg").exists():
            bol(s, a)

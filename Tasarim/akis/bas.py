"""Ders akışı belgesini (kolaylaştırıcı rehberi) PDF'e basar.

Çalıştır:  python3 -I Tasarim/akis/bas.py
Kaynak:    Tasarim/akis/akis.html (metin ve yerleşim; görseller gorsel/ ve ../vektor/kart/)
Çıktı:     Kolaylastirici/Parcalari-Bagla-Ders-Akisi.pdf
           Tasarim/akis/_akis.html (yazı aileleri gömülü ara dosya, git'e girmez)

A4 dikey, her <section class="sayfa"> bir sayfa. Sayfadan taşan içerik varsa betik sayfa numarasıyla
uyarır ve PDF'i yine basar.
"""
import re
import subprocess
import sys
from pathlib import Path

AKIS = Path(__file__).resolve().parent
KOK = AKIS.parents[1]
sys.path.insert(0, str(KOK / "Tasarim" / "kartlar"))
from bas import font_css, CHROME  # noqa: E402  (kartlarla aynı yazı aileleri)

CIKTI = KOK / "Kolaylastirici" / "Parcalari-Bagla-Ders-Akisi.pdf"

OLCUM = r"""
<script>
document.fonts.ready.then(()=>{
  const t=[...document.querySelectorAll('.sayfa')].map((s,i)=>s.scrollHeight>s.clientHeight+1?(i+1)+':'+(s.scrollHeight-s.clientHeight):null).filter(Boolean);
  document.body.dataset.tasan=t.join(',')||'yok';
});
</script>"""


def chrome(*arg):
    return subprocess.run([CHROME, "--headless=new", "--disable-gpu", "--hide-scrollbars",
                           "--allow-file-access-from-files", "--virtual-time-budget=15000", *arg],
                          check=True, capture_output=True, text=True).stdout


def main():
    kaynak = (AKIS / "akis.html").read_text(encoding="utf-8")
    ara = AKIS / "_akis.html"
    ara.write_text(kaynak.replace("/*FONTLAR*/", font_css()).replace("</body>", OLCUM + "</body>"), encoding="utf-8")
    dom = chrome("--dump-dom", ara.as_uri())
    tasan = re.search(r'data-tasan="([^"]*)"', dom)
    tasan = tasan.group(1) if tasan else "ölçülemedi"
    CIKTI.parent.mkdir(parents=True, exist_ok=True)
    chrome("--no-pdf-header-footer", f"--print-to-pdf={CIKTI}", ara.as_uri())
    print("PDF", CIKTI)
    print("taşan sayfa (sayfa:px):", tasan)


if __name__ == "__main__":
    main()

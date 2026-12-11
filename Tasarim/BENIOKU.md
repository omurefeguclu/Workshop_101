# Tasarım hattı (yapımcı için; katılımcı dokunmaz)

Oyunun görselleri ve parça kartlarının resimleri burada üretilir. Unity bu klasörü görmez (`Assets/` dışında); ZIP'e de girmez (`.gitattributes` → `export-ignore`). Hat clevio-mono'nunkiyle aynı: Codex CLI'nin görsel aracı düz renkli (chroma key) zeminde çizer, clevio-mono'nun vektör aracı (vtracer) SVG'ye çevirir, betikler SVG'den Unity sprite'ını ve kart PDF'ini yazar. Görsel kodla çizilmez; kod yalnız boyutlandırır, döşer, yerleştirir.

## Üslup

Tatlı, düz vektör çıkartma: koyu mürdüm kontur (`#2b2340`), cel gölge, iri parlak göz, şeftali yanak. Kahraman: yaprak filizli nane yeşili bir şeker damlası. Palet ve kurallar `prompts/_stil.txt`'de; her görselin isteği `prompts/<anahtar>.txt` (varsa ek not `<anahtar>.not.txt`).

## Akış

```bash
./gen.sh <anahtar> <macenta|yesil|mavi|sahne> [kaynak/kahraman.duz.source.png]   # kaynak/<anahtar>.duz.source.png
./vektor.sh <anahtar>                                                          # vektor/<anahtar>.svg + .onizleme.png + .olcum.json
~/.cache/clevio-vektor/bin/python -I unity_teslim.py                           # Assets/_Atolye/Sprites/*.png + .meta
~/.cache/clevio-vektor/bin/python -I kartlar/parcala.py                        # vektor/kart/*.svg (kart resimleri)
~/.cache/clevio-vektor/bin/python -I kartlar/bas.py                            # Kartlar/Basim/*.pdf
```

Gereken: `codex` (giriş yapılmış), clevio-mono'nun vektör ortamı (`~/.cache/clevio-vektor`, kurulumu clevio-mono `Asset_Pipeline/Vektör/Rehber - Vektör Hattı.md`), Google Chrome (PDF'i başsız Chrome basar). Yollar `KURAL`, `ARAC`, `CODEX` ortam değişkenleriyle değişir.

| Anahtar | Zemin | Referans | Nereye |
|---|---|---|---|
| kahraman | macenta | | karakterin ilk çizimi, bütün diğerlerine referans |
| kahraman.pozlar | macenta | kahraman | `Oyuncu.png` (8 poz → 15 kare, 4 × 4 sayfa) |
| elma, diken | macenta, yesil | | `Elma.png`, `Diken.png` |
| bayrak, platform, zemin, ay | macenta | kahraman | `Bayrak.png`, `Platform.png`, `Zemin.png`, `Ay.png` |
| tepeler | macenta | kahraman | `Tepeler.png` |
| bulutlar, daglar | yesil | kahraman | `Bulutlar.png`, `Daglar.png` |
| gokyuzu | sahne (`GRADYAN=1`) | | `Gokyuzu.png` |
| toprak | sahne | kahraman | `Toprak.png` |
| kart.m1 … kart.m8 | macenta | kahraman | 2 × 2 çıkartma sayfası, `parcala.py` dörde böler |
| kart.kaybettin | macenta | | `panel_kaybettin` kart resmi |

## Unity'ye teslim (`unity_teslim.py`)

- Dünya ölçüleri eski piksel yer tutucularla aynı: sahneler, collider'lar, prefab'lar ve animasyonlar değişmez. `.meta` dosyalarında yalnız boyut ayarları ve kare dikdörtgenleri değişir; GUID ve kare kimlikleri korunur.
- Nesneler 256 px = 1 birim; Bilinear, mipmap açık, en çok 4096.
- Döşenen katmanlar (Zemin, Toprak, Gokyuzu, Daglar, Tepeler) aynalanarak dikişsiz yapılır: özgün çizim ortada, aynası iki yanda. Zemin şeridi kenar yumuşatmasının dikiş çizgisi bırakmaması için her yandan %0,4 kırpılır. Daglar ve Tepeler'de çizimin yan kenarındaki şeffaf pay ve dikey kontur kırpılır (`trim_sides`): aynalanınca birleşimde yarık ya da çift çizgi kalmaz.
- **Kontrast (11 Ara):** arka plan katmanlarına (Gokyuzu, Ay, Bulutlar, Daglar, Tepeler) %35 siyah örtü ve dünya birimiyle verilen hafif derinlik bulanıklığı pişirilir (`ORTU`, `BULANIK`); her katmana aynı oranda pişen örtü, bütün arka planın üstüne tek yarı saydam siyah katman koymakla aynıdır. Yıldızlar ve ay örtüden korunur (karartılınca çamur rengine dönüyorlardı). Oyuncu karesi 384 px: ortada 256 px karakter, çevresinde krem çıkartma kenarı ve iki katmanlı parlama (bloom yerine; Built-in RP'de post-processing yok); bekleme karelerinde parlama nefesle hafifçe kısılır. Sahnede ek nesne yok, pivot ortada olduğu için dünya yeri aynı. Ayarlar betiğin başında.
- Denemeyi bir proje kopyasında yapmak için `--proje <kopya>`.
- `Araclar/PlaceholderArt.cs`'in `Run`'ı bu çizimlerin üstüne piksel hâllerini yazar: çalıştırma.

## Kartlar (`kartlar/`)

- Metnin tek kaynağı `Kartlar/Parca-Kartlari.md`; `bas.py` onu okur, kart resmi eşlemesi `bas.py` içindeki `ETIKETLER` tablosunda (yedekler dahil 40 kart).
- Yazı aileleri: Baloo 2 (başlık) ve Lexend (metin), ikisi de SIL OFL 1.1; dosyalar ve lisansları `kartlar/fonts/`.
- Mekanik renkleri: 1 nane, 2 mercan, 3 lavanta mavisi, 4 ayçiçeği, 5 turuncu, 6 gök mavisi, 7 leylak, 8 pembe.
- Ara HTML `kartlar/_build/`'e yazılır, git'e girmez.

## Ders akışı belgesi (`akis/`)

- Kolaylaştırıcı rehberi, 9 sayfa A4: `Kolaylastirici/Parcalari-Bagla-Ders-Akisi.pdf`. İçerik vault'taki oturum planından (akış v2.3) ve `Kartlar/`'dan; akış değişirse önce vault notu, sonra `akis/akis.html`.
- Bas: `python3 -I Tasarim/akis/bas.py`. Yazı aileleri ve Chrome yolu kartlarla ortak (`kartlar/bas.py`); betik taşan sayfayı numarasıyla söyler.
- Ekran görüntüleri `akis/gorsel/`: oyun kareleri Unity'de batch modda çekildi, kart görselleri kart PDF'lerinden kırpıldı.
- `Kolaylastirici/` ZIP'e girmez (`.gitattributes`).

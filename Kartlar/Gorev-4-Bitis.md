# Görev kartı 4: Bitiş

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Bitiş bloğu.**

**Hedef:** bayrağa değince ekrana **KAZANDIN** gelir; **R** ile baştan.

## Adımlar

1. **Prefabs → Bayrak**'ı sahneye sürükle; sağ uca, yere koy.
2. **Prefabs → Panel_Kazandin**'i Hierarchy'ye sürükle. Gri (kapalı) durur; öyle kalsın.
3. **Bayrak**'ı seç → **Add Component** → **Bitis**.
4. **Dokununca** listesinin altındaki **+**'ya bas.
5. Hierarchy'den **Panel_Kazandin**'i yeni satırın sol altındaki kutuya sürükle.
6. **No Function** → **GameObject** → **SetActive (bool)** → çıkan kutuyu işaretle.
7. **Play**: bayrağa koş. Kazanınca **R**.

## Takıldıysan

- **Panel oyunun başında açık, oyun donuk** → Panel_Kazandin'in Inspector'ında adının solundaki kutu boş olmalı.
- **Listede SetActive yok** → kutuya yanlış şey sürüklendi: Project'tekini değil, Hierarchy'deki Panel_Kazandin'i sürükle.
- **Hiçbir şey olmuyor** → Console'a bak; Dokununca listesi boş olabilir (adım 4–6).

Kısa yol: `Cevaplar/Adim-4`'ü aç, Bayrak'ın Inspector'ını kendininkiyle yan yana karşılaştır.

## Sayı dakikası (adımın sonunda)

Play'e bas, bayrağın yeriyle oyna: Scene'de W ile taşı, Inspector'da **Position X** ve **Y**'yi oku. Bloğunuz bir yer seçsin, Play'i durdurun; sözcünüz iki sayıyı söyler, perdedeki oyuna o sayılar girer.

**Zilde:** *"Bayrakta kazanan el kaldırsın. Bunu hangi satır kodla yaptınız?"*

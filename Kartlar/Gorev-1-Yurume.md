# Görev kartı 1 — Karakter yürüme

> Herkes kendi laptopunda. Yeşil söyler, dokunmaz. **Bu adımın sahibi: Karakter yürüme bloğu.**

**Hedef (ekranda ne görmelisin):** ok tuşlarıyla (ya da A/D) yürüyen, Boşluk'la zıplayan Oyuncu.

## Adımlar

1. Hierarchy'de **Oyuncu**'yu seç.
2. Inspector → **Add Component** → **Rigidbody 2D**. Altındaki **Constraints**'i aç, **Freeze Rotation Z**'yi işaretle.
3. **Add Component** → **Box Collider 2D**.
4. **Add Component** → **Hareket2D**. **Hiz 6**, **Ziplama Gucu 15** olduğunu gör; **Zemin Katmani** → **Zemin**.
5. **Play**'e bas: ok tuşlarıyla yürü, Boşluk'la zıpla.
6. Play açıkken **Hiz**'ı **20** yap, koş. Play'i durdur, Hiz'a tekrar bak.

## Takıldıysan

- **Düşüp ekrandan çıkıyor** → Oyuncu'da Box Collider 2D yok (adım 3).
- **Zıplamıyor** → Zemin Katmani boş (adım 4). Console'a bak: hangi adım olduğunu yazar.
- **Yan yatıp yuvarlanıyor** → Freeze Rotation Z işaretli değil (adım 2).

Cevap sahnesi: `Cevaplar/Adim-1`

**Zilde:** *"Yürüyen el kaldırsın. Play'deyken yazdığın hız nereye gitti?"*

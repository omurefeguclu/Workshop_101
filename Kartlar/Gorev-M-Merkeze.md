# Görev kartı M — Merkeze (yalnız 4–5 blokta)

> Herkes kendi laptopunda. **Her blok kendi mekaniğini oyunun merkezine koyar:** bir yapısal değişiklik + sayılarla oyna. 5. dakikada blok içinde birbirinizin oyununu oynayın, **sözcü** seçin (beyaz kart).

## Bloğuna göre bir öneri (ya da kendi fikrin)

| Blok | Yapısal değişiklik | Sayılar |
|---|---|---|
| **1 · Yürüme** | Oyuncu → Rigidbody 2D → **Gravity Scale** | 0,3 (ay) ya da 4 (ağır) · ya da Ziplama Gucu 0 + Hiz 9 (koşu oyunu) |
| **2 · Toplama** | Prefabs → Uretici'yi sahneye koy (yoksa), **Prefab**'ına Elma ver (elma yağsın) · Bayrak'ı kapat (Inspector'da adın solundaki kutu) · Skor → **Hedef Puan 10** → **Hedefe Ulasinca** **+** → Bayrak → **GameObject → SetActive (bool)** işaretli | Hedef Puan, Aralik |
| **3 · Tehlike** | 5 dikenlik parkur · **Prefabs → UI_Can**'ı sahneye · Diken'lerde **Can Dusur** işaretle · Prefabs → Panel_Kaybettin'i Hierarchy'ye (yoksa) · UI_Can → **Can → Bitince** **+** → Panel_Kaybettin → **SetActive (bool)** işaretli | Can 3, diken sayısı |
| **4 · Bitiş** | Bayrak → **Add Component → SahneYukle** → **Sahne Adi** `02-Bolum` · **Dokununca** **+** → Bayrak → **SahneYukle → Yukle ()** | — |
| **5 · Düşen engel** | Oyuncu'da **Ziplama Gucu 0**: kaçmak tek yol | **Aralik 0,3**, **Genislik 12** |

## Kapanış cümlesi (sözcü söyler)

*"Mekaniğimiz ___; merkeze koyunca oyun şöyle değişti: ___."*

Oyuna bir ad ver, post-it'e yaz.

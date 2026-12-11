# Görev kartı 5: Düşen engel

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Düşen engel bloğu.**

**Hedef:** gökten diken yağıyor.

## Adımlar

1. **Prefabs → Uretici**'yi sahneye sürükle. Kameranın üstünde durur; Scene'de turuncu çizgi üretim yeridir.
2. **Uretici → Prefab** alanına **Prefabs**'taki **Diken**'i sürükle.
3. **Aralik 1**, **Genislik 8** olduğunu gör. **Play**.
4. Play açıkken **Aralik**'ı **0,4** yap: ne değişti? Play'i durdur.

## Takıldıysan

- **Yağmıyor** → Prefab alanı boş (adım 2). Console'a bak.
- **Hep aynı yere düşüyor** → Genislik 0.
- **Dikenler havada asılı** → Diken prefab'ının Rigidbody 2D'si silinmiş; Prefabs → Diken'i seç, kontrol et.

Cevap sahnesi: `Cevaplar/Adim-5`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: **Aralik** (0,3-3) · **Genislik** (2-14) · Diken prefab'ında **Gravity Scale** (0,2-3). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Diken yağan el kaldırsın."*

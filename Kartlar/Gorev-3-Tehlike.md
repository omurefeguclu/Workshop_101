# Görev kartı 3: Tehlike

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Tehlike bloğu.**

**Hedef:** dikene değen Oyuncu başa döner.

## Adımlar

1. **Prefabs → Diken**'i sahneye **3 kez** sürükle; Oyuncu'nun yoluna, yere koy.
2. Üç Diken'i birlikte seç (Ctrl'e basılı tutup tıkla). Inspector'da **Tehlike** hazır duruyor.
3. Hierarchy'deki **Baslangic**'i **Tehlike → Baslangic Noktasi** alanına sürükle.
4. **Play**: dikene değ.

> Tehlike neden prefab'ta hazır? 5. kartta Uretici aynı Diken'i gökten yağdıracak; yağan dikenler de tehlikeli olsun diye.

## Takıldıysan

- **Işınlamıyor** → Baslangic Noktasi boş (adım 3). Console'a bak.
- **Oyuncu dikenin içinden geçiyor** → Oyuncu'da Box Collider 2D yok (Görev kartı 1).
- **Oyuncu doğar doğmaz yine başa dönüyor** → Baslangic dikenin üstünde; Baslangic'i ya da dikeni taşı.

Cevap sahnesi: `Cevaplar/Adim-3`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: kaç diken (2-6) ve nerede · Oyuncu nereden başlasın (**Baslangic** → **Position X**). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Dikenden başa dönen el kaldırsın."*

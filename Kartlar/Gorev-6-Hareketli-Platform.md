# Görev kartı 6: Hareketli platform

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Hareketli platform bloğu.**

**Hedef:** iki nokta arasında gidip gelen, üstüne binince seni de taşıyan platform.

## Adımlar

1. **Prefabs → Platform**, **NoktaA** ve **NoktaB**'yi sahneye sürükle.
2. NoktaA'yı ve NoktaB'yi platformun gideceği iki uca taşı (Scene'de sarı ve turuncu küreler).
3. **Platform**'u seç → **Add Component** → **HareketliPlatform**.
4. Hierarchy'den **NoktaA**'yı **A**'ya, **NoktaB**'yi **B**'ye sürükle. **Hiz 2**.
5. **Play**, üstüne zıpla.

## Takıldıysan

- **Platform gitmiyor** → A ya da B boş (adım 4). Console'a bak.
- **Platformun içinden düşüyorsun** → Platform'un Box Collider 2D'sinde Is Trigger kapalı olmalı.
- **Platform ekrandan çıkıyor** → NoktaA/NoktaB kameranın dışında; içeri taşı.

Cevap sahnesi: `Cevaplar/Adim-6`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: **Hiz** (1-6) · NoktaA ile NoktaB arası mesafe (3-8 birim). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Platformla giden el kaldırsın."*

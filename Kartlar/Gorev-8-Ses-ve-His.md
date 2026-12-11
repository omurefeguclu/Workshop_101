# Görev kartı 8: Ses ve his

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Ses ve his bloğu.**

**Hedef:** elma toplanınca ses, kazanınca ses, dönen dikenler, Oyuncu'yu takip eden kamera.

## Adımlar

1. **Project → Prefabs → Elma**'yı seç (2. kartta yaptığın prefab). **Toplanabilir → Ses** alanına **Audio → topla**'yı sürükle. Bütün elmalar birden değişir.
2. **Bayrak**'ı seç → **Add Component** → **SesCal** → **Klip** ← **Audio → kazan**. Audio Source kendiliğinden gelir.
3. Bayrak'ın **Bitis → Dokununca** listesinde **+** → kutuya Hierarchy'den **Bayrak**'ı sürükle → **SesCal → Cal ()**.
4. Sahnedeki Diken'leri birlikte seç → **Add Component** → **Donen** (**Hiz 180**).
5. **Main Camera**'yı seç → **Add Component** → **KameraTakip** → **Hedef** ← Hierarchy'den **Oyuncu**.
6. **Play**.

## Takıldıysan

- **Ses yok** → Klip boş (Console'a bak) ya da Game penceresinin üstünde **Mute Audio** açık.
- **Elmalardan yalnız biri ses çıkarıyor** → adım 1'i sahnedeki elmada değil Project'teki prefab'da yap. Elma prefab'ın yoksa (2. adım panelle kurulduysa) sahnedeki elmaları birlikte seçip yap.
- **Kamera kayboldu, ekran boş** → KameraTakip → Ofset'in Z'si −10 olmalı.

Cevap sahnesi: `Cevaplar/Adim-8`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: Diken → Donen → **Hiz** (-360 ile 720) · KameraTakip → **Yumusaklik** (0-0,5) · SesCal → **Ses Seviyesi** (0,2-1). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Hangisi oyunun hissini en çok değiştirdi?"*

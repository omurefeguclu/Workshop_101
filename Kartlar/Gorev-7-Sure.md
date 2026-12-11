# Görev kartı 7: Süre

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Süre bloğu.**

**Hedef:** üst ortada 30'dan geri sayan süre; bitince **KAYBETTİN**.

## Adımlar

1. **Prefabs → UI_Sure**'yi Hierarchy'ye sürükle.
2. **Prefabs → Panel_Kaybettin**'i Hierarchy'ye sürükle (kapalı kalır).
3. **UI_Sure**'yi seç → **Zamanlayici**: **Sure 30**.
4. **Bitince** listesinin altındaki **+** → Hierarchy'den **Panel_Kaybettin**'i kutuya sürükle.
5. **No Function** → **GameObject** → **SetActive (bool)** → kutuyu işaretle.
6. **Play**, bekle.

## Takıldıysan

- **Süre yazmıyor** → Zamanlayici'nin Metin alanı boş: UI_Sure'nin içindeki SureMetni'ni sürükle.
- **Süre bitiyor, hiçbir şey olmuyor** → Bitince satırı eksik (adım 4–5).
- **Süre hiç saymıyor** → Baslangicta Calis işaretli olmalı.

Cevap sahnesi: `Cevaplar/Adim-7`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: **Sure** (10-90). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Süre bitince ne oldu? Bitiş kartındaki hangi parçayı burada yine kullandınız?"*

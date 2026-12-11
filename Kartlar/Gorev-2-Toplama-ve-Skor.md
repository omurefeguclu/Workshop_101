# Görev kartı 2: Toplama ve skor

> Herkes kendi laptopunda, perdeyle birlikte kurar. **Bu adımın sahibi: Toplama ve skor bloğu.**

**Hedef:** Oyuncu değince yok olan elmalar, sağ üstte artan bir skor.

## Adımlar

1. Hierarchy'de **Elma**'yı seç → **Circle Collider 2D** → **Is Trigger**'ı işaretle.
2. **Add Component** → **Toplanabilir** (**Puan 1**).
3. Elma'yı Hierarchy'den **Project → Assets → _Atolye → Prefabs** klasörüne sürükle. Elma maviye döner: artık bir **prefab**.
4. Prefabs'taki **Elma**'yı sahneye **4 kez** sürükle, yollara dağıt.
5. **Prefabs → UI_Skor**'u Hierarchy'ye sürükle.
6. **UI_Skor**'u seç. Okunu açıp içindeki **SkorMetni**'ni **Skor → Metin** alanına sürükle.
7. **Play**: elmaları topla.

## Takıldıysan

- **Elma yok olmuyor, Oyuncu ona çarpıp duruyor** → Is Trigger kapalı (adım 1).
- **Skor yazmıyor** → Skor'un Metin alanı boş (adım 6).
- **Elmalar üst üste** → Scene'de seç, **W** tuşuyla oklarını çıkar, taşı.

Cevap sahnesi: `Cevaplar/Adim-2`

## Sayı dakikası (adımın sonunda)

Play'e bas, şu sayılarla oyna: Elma → **Puan** (1-10) · sahnede kaç elma (3-10) · SkorMetni → **Font Size** (36-96). Aralığın dışına çıkmak serbest. Bloğunuz birini seçsin, Play'i durdurun; sözcünüz sayıyı söyler, perdedeki oyuna o sayı girer.

**Zilde:** *"Skoru yazan el kaldırsın. Elmayı kaç kez yaptınız, kaç kez koydunuz?"*

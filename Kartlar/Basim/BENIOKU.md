# Parça kartlarının baskısı

Tek dosya, tek deste: `Parca-Kartlari.pdf`.

Dosya 20 sayfa = 10 yaprak, yaprak başına 4 kart (A6, 105 × 148,5 mm).

- **Yaprak 1-8:** mekanik 1-8; her yaprak bir mekaniğin 4 kartı (o takımın destesi).
- **Yaprak 9-10:** 8 yedek kart, her mekaniğe bir tane (blok 5 kişiyse). Gerekmiyorsa 17-20. sayfaları basma.
- **Gün 4 mekanikle oynanacaksa** yalnız o mekaniklerin yapraklarını bas: mekanik N'nin ön yüzü sayfa 2N-1, arkası 2N.

## Yazıcı ayarı

- A4, ölçek **%100 / gerçek boyut**; "sayfaya sığdır" kapalı.
- **Çift taraflı, uzun kenardan çevir.** Sayfalar ön, arka, ön, arka sırasıyla gelir. Bütün arka yüzler aynı olduğu için arka biraz kaysa da sorun olmaz.
- Tek taraflı basacaksan yalnız tek sayfaları bas (1, 3, 5, …); arka boş kalır, not yine yazılır.
- Kâğıt 160-200 g/m², mat. İnce kâğıtta arka yüz öne vurur.

## Kesim

Her yaprakta yalnız ortadaki kesikli artı: **yaprak başına iki kesim** (bir dikey, bir yatay). Kartın çevresinde 3,5 mm beyaz pay var; yazıcının kenar boşluğu kartı yemez, kesim birkaç milim kaysa da çerçeve bozulmaz. Giyotin ya da cetvel + maket bıçağı; 10 yaprak üst üste kesilmez, 3-4 yaprak birden.

## Metin değişirse

`Kartlar/Parca-Kartlari.md` düzenlenir, sonra PDF yeniden üretilir: `Tasarim/BENIOKU.md` → `kartlar/bas.py`.

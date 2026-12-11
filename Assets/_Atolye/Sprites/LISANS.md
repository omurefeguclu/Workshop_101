# Görseller ve sesler — lisans

`Sprites/` içindeki piksel çizimler (Oyuncu animasyon sayfası, Elma, Diken, Bayrak, Zemin, Toprak, Platform ve arka plan: Gokyuzu, Ay, Bulutlar, Daglar, Tepeler) ve `Audio/` içindeki sesler (topla, kazan, kaybet) bu atölye için kodla üretilmiş yer tutuculardır. **CC0:** dilediğin gibi kullan, değiştir, dağıt; kredi gerekmez.

## Kenney ile değiştirmek istersen

Kenney'in "Pixel Platformer" ya da "Platformer Pack Redux" paketleri de CC0'dır (kenney.nl; kredi gerekmez, yine de teşekkür). Değiştirmek için:

1. Yeni PNG'yi **aynı adla** bu klasöre koy (ör. `Oyuncu.png`'nin üstüne yaz). Sahneler ve prefab'lar resme adıyla bağlı olduğu için kendiliğinden güncellenir.
2. Inspector'da **Pixels Per Unit**'i resmin karesine göre ayarla (16×16 piksel → 16), **Filter Mode: Point**, **Compression: None**, **Mesh Type: Full Rect**.
3. Zemin, Toprak, Platform ve arka plan resimleri döşenerek (Tiled) çizilir: yatayda kendini tekrar eden bir şerit koy.
4. `Oyuncu.png` 16×16'lık 15 karelik bir şerittir (8 bekleme, 4 koşu, 1 zıplama, 2 düşme) ve `Animasyon/` altındaki klipler bu karelere adlarıyla bağlıdır. Değiştirirken aynı dizilimi ve Sprite Editor'daki kare adlarını (`Oyuncu_Bekle_0` …) koru.

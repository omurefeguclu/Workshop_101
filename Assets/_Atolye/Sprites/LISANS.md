# Görseller ve sesler: lisans

`Sprites/` içindeki çizimler (Oyuncu animasyon sayfası, Elma, Diken, Bayrak, Zemin, Toprak, Platform ve arka plan: Gokyuzu, Ay, Bulutlar, Daglar, Tepeler) bu atölye için üretildi: yapay zekâ görsel üretimiyle düz renkli zeminde çizildi, vektöre çevrildi, Unity'ye boyutlandırıldı. Arka plan katmanları oyuncu öne çıksın diye koyulaştırılıp hafifçe bulanıklaştırıldı; oyuncunun etrafındaki parlama resmin içinde. Üretim dosyaları ve komutlar repo kökündeki `Tasarim/` klasöründe. `Audio/` içindeki sesler (topla, kazan, kaybet) kodla üretilmiş yer tutuculardır. **CC0:** dilediğin gibi kullan, değiştir, dağıt; kredi gerekmez.

## Kendi resmini koymak istersen

1. Yeni PNG'yi **aynı adla** bu klasöre koy (ör. `Elma.png`'nin üstüne yaz). Sahneler ve prefab'lar resme adıyla bağlı olduğu için kendiliğinden güncellenir.
2. Inspector'da **Pixels Per Unit**'i resmin boyuna göre ayarla: bir Unity birimi (karakterin boyu kadar) kaç piksel tutuyorsa o. Buradaki resimler 256 piksel = 1 birim. Piksel çizim koyarsan **Filter Mode: Point**, **Compression: None**.
3. Zemin, Toprak, Platform ve arka plan resimleri döşenerek (Tiled) çizilir: yatayda kendini tekrar eden bir şerit koy.
4. `Oyuncu.png` 4 × 4'lük bir sayfadır (8 bekleme, 4 koşu, 1 zıplama, 2 düşme karesi; her kare 384 × 384: ortadaki 256 × 256 karakter, çevresi krem kenar ve parlama) ve `Animasyon/` altındaki klipler bu karelere adlarıyla bağlıdır. Değiştirirken Sprite Editor'daki kare adlarını (`Oyuncu_Bekle_0` …) koru.

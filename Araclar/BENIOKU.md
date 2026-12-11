# Araçlar (yapımcı için; katılımcı dokunmaz)

`Assets/` dışında durdukları için Unity bunları derlemez, Project penceresinde görünmez. Çalışan bir Editor'a Unity CLI ile gönderilir. Bunun için `com.unity.pipeline` paketi gerekir; paket katılımcıyı oturum açma penceresine düşürdüğü için `Packages/manifest.json`'dan çıkarıldı. Araçları koşturacaksan geçici olarak geri ekle (`"com.unity.pipeline": "0.8.0-exp.1"`), iş bitince yine çıkar:

```bash
unity command run_script --project-path . --timeout 300 -- --file Araclar/SceneBuilder.cs --entry SceneBuilder.Run --references '["Assembly-CSharp","Assembly-CSharp-Editor"]'
```

`--references` şart: Pipeline 0.8.0-exp.1, script'ler yeniden derlendikten sonra otomatik referans listesini eski hâlinde tutabiliyor ve `Workshop` namespace'ini bulamıyor.

| Dosya | Ne yapar |
|---|---|
| `PlaceholderArt.cs` | İlk sürümün piksel yer tutucularını üretir: `Sprites/`, `Animasyon/` (Oyuncu klipleri + `Oyuncu.controller`) ve `Audio/`; üstüne yazar. **Görseller artık `Tasarim/` hattından geliyor: `Run` yeni çizimlerin üstüne piksel hâllerini yazar; sesleri yeniden üretmek için bile çalıştırma.** Referanslara `Unity.2D.Sprite.Editor` ekle. `PlaceholderArt.Preview` aynı görselleri Assets dışına PNG olarak yazar (önizleme, import yok). |
| `SceneBuilder.cs` | Prefab'ları, `WorkshopConfig.asset`'i, `01-Baslangic`'i, `Cevaplar/Adim-1…8`, `Tam-Oyun` ve `02-Bolum`'ü baştan kurar; Build listesini yazar. Cevap sahneleri "elle" kurulur (düz AddComponent, görev kartlarının adımları), panel kodunu kullanmaz. **Sahnelerdeki elle yapılmış değişiklikleri siler.** Giriş: `SceneBuilder.Run`. |
| `PanelTests.cs` | PLAN §8 / vault Ek 4 panel testleri: her mekanik tek başına, ikinci tık değişiklik yapmıyor, Ctrl+Z, 5–8'in 15 alt kümesi, "bu adıma kadar" 1–8'in elle kurulan cevap sahnesiyle birebir karşılaştırması, yarım adım. Hiçbir sahneyi kaydetmez; `ALL PASSED` ya da hataları döner. Giriş: `PanelTests.Run` (`--timeout 600`, `--timeout_ms 590000`). |
| `PlayProbe.cs` | Play modunda: `State` (durum özeti), `Teleport` (oyuncuyu bir nesneye ışınla), `HoldKeys` (tuşları basılı tut; Pipeline'ın `simulate_key`'i oyuna ulaşmıyor), `StopTimer`, `EndTimerSoon`, `JumpTest(x, y, sağaBaşla, sağaBitir, süre)` + `JumpResult` (zamanlamalı zıplama; en yüksek nokta, iniş yeri, animasyon durumları). Referanslara `Unity.InputSystem` ekle. |

Konumlar `SceneBuilder.cs`'teki `FirstLevel()` / `SecondLevel()`'da; panelin koyduğu nesnelerin konumlarını `SceneBuilder.WriteConfig()` `FirstLevel()`'dan `WorkshopConfig.asset`'e yazar.

Dil kuralı (PLAN ilke 2): kod İngilizce; Inspector'da görünen class/alan/UnityEvent metot adları ve katılımcının okuduğu metinler Türkçe.

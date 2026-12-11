# Parçaları Bağla — Unity'ye ilk saat

OGAT Unity dersinin projesi. **Kod yazmayacaksın:** hazır parçaları (component) Inspector'da bağlayarak bir 2D oyunu canlandıracaksın.

## 3 adımda aç

1. **Unity Hub**'ı aç ve **Unity 6000.5.9f1**'i kur: [Hub'da aç](unityhub://6000.5.9f1/b57deb96f08d). Ek modül gerekmez.
2. Bu ZIP'i bir klasöre aç. Hub → **Add** → **Add project from disk** → bu klasörü seç. İlk açılış 2–5 dakika sürer.
3. Project penceresinde **Assets → _Atolye → Scenes → 01-Baslangic**'e çift tıkla.

Ekranda bir Oyuncu, bir elma, zemin ve platformlar var: her şey yerinde, hiçbir şey çalışmıyor. Görev kartlarıyla canlandıracağız.

## Görev kartları

| # | Kart | Bloğu |
|---|---|---|
| 1 | [Karakter yürüme](Kartlar/Gorev-1-Yurume.md) | çekirdek |
| 2 | [Toplama ve skor](Kartlar/Gorev-2-Toplama-ve-Skor.md) | çekirdek |
| 3 | [Tehlike](Kartlar/Gorev-3-Tehlike.md) | çekirdek |
| 4 | [Bitiş](Kartlar/Gorev-4-Bitis.md) | çekirdek |
| 5 | [Düşen engel](Kartlar/Gorev-5-Dusen-Engel.md) | eklenti |
| 6 | [Hareketli platform](Kartlar/Gorev-6-Hareketli-Platform.md) | eklenti |
| 7 | [Süre](Kartlar/Gorev-7-Sure.md) | eklenti |
| 8 | [Ses ve his](Kartlar/Gorev-8-Ses-ve-His.md) | eklenti |
| M | [Merkeze](Kartlar/Gorev-M-Merkeze.md) · [Bitmişler için](Kartlar/Gorev-M-Arti-Bitmisler.md) | |
| Ödev | [Panelle kurulanı sök, elle kur](Kartlar/Odev-Panelle-Kurulani-Sok-ve-Kur.md) | |

Parça kartlarının metni: [Kartlar/Parca-Kartlari.md](Kartlar/Parca-Kartlari.md).

## Sahneler

- `01-Baslangic` — herkes burada başlar (cansız sahne).
- `Cevaplar/Adim-1` … `Adim-8` — N. karta kadar bitmiş aynı sahne. Takılınca aç, Inspector'ı kendininkiyle karşılaştır, kendi sahnene dön.
- `Cevaplar/Tam-Oyun` — sekizi de kurulu, canlı oyun.
- `02-Bolum` — ikinci bölüm (Tam-Oyun ile aynı parçalar, başka dizilim).

## Kontroller

Ok tuşları ya da A/D: yürü · Boşluk, W ya da ↑: zıpla · R (Kazandın/Kaybettin ekranında): baştan.

## Sık sorulanlar

- **"Different Editor version" / sürüm uyarısı çıktı.** Başka bir Unity 6 sürümün varsa **Continue** de; genelde açılır. Sorun çıkarsa 6000.5.9f1'i kur.
- **"TMP Importer" penceresi çıktı.** **Import TMP Essentials**'a bas. (Çıkmamalı; proje bunlarla geliyor.)
- **Console'da sarı/kırmızı yazı var.** Oku: hangi görev kartının hangi adımının eksik olduğunu söyler.
- **Play'de değiştirdiğim sayı geri döndü.** Play açıkken yapılan değişiklik Play kapanınca silinir. Önce durdur, sonra değiştir.
- **Oyun donmuş gibi.** Kazandın/Kaybettin ekranı açıkken oyun durur; R'ye bas. Ekran oyunun başında açıksa panelin adının solundaki kutu işaretli kalmıştır.
- **Ses yok.** Game penceresinin üstünde **Mute Audio** kapalı olmalı.
- **Atölye menüsündeki Kurulum Paneli ne?** Dersin sonunda yardımcıların açtırdığı panel. Yardımcı söylemeden basma.

Eksik bir parça mı buldun? [ISTEK-KUTUSU.md](ISTEK-KUTUSU.md)'ye yaz.

---

Yapımcılar için: [PLAN.md](PLAN.md) (proje nasıl kuruldu, panel nasıl test edilir).

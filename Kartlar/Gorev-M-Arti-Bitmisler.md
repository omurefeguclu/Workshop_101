# Görev kartı M+ — Bitmişler için

> Kartını bitirdin, bloğunda herkes yürüyor mu? Yeşilsen önce komşu bloğa bak; sonra bunlardan birini dene.

## İki bloğun mekaniğini birleştir

- **Ay yerçekiminde diken yağmuru:** Rigidbody 2D → Gravity Scale 0,3 · Uretici Aralik 0,3.
- **30 saniyede 10 elma:** Uretici'nin Prefab'ı Elma · Skor → Hedef Puan 10 → Hedefe Ulasinca → Panel_Kazandin.SetActive · UI_Sure.
- **Asansörlü parkur:** iki Platform; birinin NoktaA/NoktaB'si alt alta (yukarı aşağı gider).
- **Zor mod:** Can Dusur açık dikenler + Aralik 0,4 + kamerayı yumuşat (KameraTakip → Yumusaklik 0,5).

## Kartlarda olmayan bir mekanik kur, üç parçayla

Sadece Add Component, alanlar ve UnityEvent. Örnek fikirler: dönen bir platform (Platform + Donen) · bir "kapı" (Bitis + SetActive ile bir duvarı kapat) · ikinci bölüme giden bayrak (SahneYukle).

Bulduğun ama olmayan parçayı `ISTEK-KUTUSU.md`'ye yaz: bir sonraki derste o parça repo'da olsun.

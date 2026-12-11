# Workshop_101 — OGAT "Parçaları Bağla" Unity projesi: yapım planı

> **Ne:** OGAT Unity dersi (80 dk, 16–32 kişi, amfi, kod yazdırılmaz) için katılımcılara dağıtılacak Unity projesi. Oturum planı ve pedagojik gerekçe vault'ta: `OmurEfeGuclu-Life/50-Research/OGAT-Unity-Dersi-Parcalari-Bagla.md` (v2). **Bu dosya yalnız yapımı anlatır:** ne kurulacak, hangi script hangi alanla, hangi prefab hangi değerle, panel nasıl çalışacak, hangi sırayla ve nasıl test edilecek. Oturum akışı değişirse önce vault, sonra burası güncellenir.
> **Durum:** v3, 11 Aralık 2026. Sprint 1 ve 2 kuruldu (Claude, Unity CLI ile): proje, 12 parça + yardımcılar, prefab'lar, `01-Baslangic`, `Cevaplar/Adim-1…8`, `Tam-Oyun`, `02-Bolum`, Hızlı Kurulum Paneli, kartlar, README. Görseller `Tasarim/` hattıyla yenilendi (§7), parça kartları basıma hazır (`Kartlar/Basim/`), Pipeline paketi çıktı. Panel testleri ve oynanış testi geçti. Plandan sapmalar, verilen kararlar ve kalanlar **§10**'da. Sırada Sprint 3 (iki laptop, kuru prova) ve yayın (§10.4). Hazırlık takvimi: oturumdan −14 gün repo + panel v1, −10 gün iki laptopta test, −7 gün duyuru.

## 0. İlkeler (kod yazarken hep açık dursun)

1. **Katılımcı kod görmez, kod yazmaz.** Her davranış bir component; her ayar Inspector'da; her bağlantı sürükle-bırak ya da UnityEvent. Bir script'in çalışması için katılımcının kodu açması gerekiyorsa tasarım hatalıdır.
2. **Bir script = bir iş.** `[Tooltip]` her alanda, `[Header]` yok (kart zaten kısa). **Dil kuralı (Efe, 19 Eki):** Inspector'da görünen her şey Türkçe: class adları (`Hareket2D`), serialize edilen alanlar (`hiz`, `ziplamaGucu`) ve UnityEvent listesinden seçilen public metotlar (`Yukle`, `Cal`, `Durdur`, `Dus`). Geri kalan kod İngilizce: namespace (`Workshop`, `Workshop.EditorTools`), metotlar, değişkenler, private alanlar, yorumlar, editor/panel kodu, `Araclar/`. Katılımcının okuduğu metinler Türkçe: tooltip'ler, Console uyarıları, UI yazıları, menüler, panel penceresi. Başlıktaki iki satır yorum parça kartı cümlesinin İngilizcesi; Türkçesi `Kartlar/Parca-Kartlari.md`'de.
3. **Hafif proje.** 2D, built-in render pipeline, URP yok, paket listesi en az; TMP Essentials import edilmiş hâlde repo'da; ilk açılış düşük laptopta ≤ 3 dk.
4. **Her şey idempotent.** Panelin kurulum fonksiyonları iki kez çalışınca ikinci çalışma hiçbir şey değiştirmez. Elle yarım kurulmuş adımı tamamlar.
5. **Elle kurulanla panelin kurduğu Inspector'da birebir aynı görünür.** Aynı component sırası, aynı değerler. Dersin son cümlesi buna dayanıyor.
6. **Adlar kilitli.** Sahnedeki nesne adları (`Oyuncu`, `Elma`, `Zemin`, `Baslangic`, `Main Camera`) ve prefab adları panelin aradığı adlardır; kart metinleriyle aynı yazılır, değiştirilmez.

## 1. Proje oluşturma

| Adım | Ne | Not |
|---|---|---|
| 1 | ~~Unity 6 LTS~~ → ~~6000.5.9f1~~ (18 Eki) → **Unity 6000.6.9f1** (Efe, 11 Ara) → şablon **2D (Built-in Render Pipeline)**, URP değil | Kuruldu: `unity projects new … --template com.unity.template.2d`. 11 Ara'da 6000.6.9f1'e yükseltildi. Hub deep-link'i: `unityhub://6000.6.9f1/8c45277fb9c5` |
| 2 | Proje adı `Workshop_101`, konum bu klasör | |
| 3 | ~~Both~~ → **Active Input Handling: Input System Package (New)** | 6.5'te eski Input Manager her açılışta Console'a deprecation uyarısı basıyor ("Console temiz" testi düşer). Script'ler `Keyboard.current` okur; katılımcı kodu görmediği için fark yok (§10.2) |
| 4 | Project Settings → Tags and Layers → Layer 6: **Zemin** · Tag: **Oyuncu** | Tag `Oyuncu`, trigger'larda `CompareTag("Oyuncu")` için; katılımcı tag'i elle koymaz, Oyuncu prefab'ında hazır |
| 5 | Window → TextMeshPro → **Import TMP Essentials** | Repo'ya girer; açılışta pencere çıkmaz |
| 6 | Package Manager: yalnız 2D şablonun getirdikleri + TextMeshPro (Unity 6'da UGUI içinde). **Kaldır:** Visual Scripting, Version Control, Timeline, Test Framework kullanılmıyorsa | Paket azaldıkça import kısalır |
| 7 | Edit → Preferences değil, Project Settings → Editor → **Enter Play Mode Settings: varsayılan** (domain reload açık) | Script'ler statik durum tutmaz; yine de risk alma |
| 8 | `.gitignore` (Unity standart: Library/, Temp/, Logs/, UserSettings/, obj/, *.csproj, *.sln) | GitHub public repo; "Download ZIP" ile dağıtılır, git istenmez |
| 9 | Build Settings: `01-Baslangic` 0. sırada, `02-Bolum` 1. sırada; Cevaplar sahneleri listede **yok** | `SahneYukle("02-Bolum")` için listede olmalı |

## 2. Klasör yapısı

```
Workshop_101/
├─ README.md                         ← katılımcı için: 3 adımda aç, görev kartlarına link, SSS
├─ PLAN.md                           ← bu dosya (yapımcı için; dağıtılan ZIP'te kalabilir)
├─ Kartlar/
│  ├─ Gorev-1-Yurume.md … Gorev-8-Ses-ve-His.md
│  ├─ Gorev-M-Arti-Bitmisler.md
│  ├─ Odev-Panelle-Kurulani-Sok-ve-Kur.md
│  └─ Parca-Kartlari.md              ← 32 parça kartının basılacak metni (vault Ek 3'ten)
├─ Assets/
│  ├─ _Atolye/                       ← bizim her şeyimiz; alt çizgi Project'te en üstte dursun diye
│  │  ├─ Scenes/
│  │  │  ├─ 01-Baslangic.unity       ← cansız sahne, herkes burada başlar
│  │  │  ├─ 02-Bolum.unity           ← SahneYukle hedefi (Baslangic'in kopyası, farklı dizilim)
│  │  │  └─ Cevaplar/ Adim-1 … Adim-8.unity · Tam-Oyun.unity
│  │  ├─ Scripts/
│  │  │  ├─ Parcalar/  (12 MonoBehaviour, §4)
│  │  │  └─ Yardimci/  Can · NoktaIsareti · TusIleYukle · WorkshopRecord.cs (gizli _Atolye nesnesinin component'i)
│  │  ├─ Editor/
│  │  │  ├─ SetupPanelWindow.cs      ← EditorWindow, menü "Atölye/Hızlı Kurulum Paneli"
│  │  │  ├─ WorkshopInstaller.cs     ← Install(mechanic), GetStatus(mechanic), ön koşullar
│  │  │  └─ WorkshopConfig.asset     ← ScriptableObject (WorkshopConfig.cs): prefab referansları + varsayılan değerler
│  │  ├─ Prefabs/  (§5)
│  │  ├─ Sprites/  çizimler (Tasarim/ hattı) + LISANS.md
│  │  └─ Audio/    topla.wav · kazan.wav · kaybet.wav
│  └─ TextMesh Pro/                  ← Essentials import'u
├─ Packages/ · ProjectSettings/      ← Unity
└─ .gitignore
```

## 3. Sahneler

### 3.1 `01-Baslangic` — cansız sahne (katılımcının açtığı)

| Nesne | Component'ler (hazır) | Değerler | Not |
|---|---|---|---|
| `Main Camera` | Camera (ortho, size 5), Audio Listener | arka plan rengi gökyüzünün tepesi (#0e1230) | KameraTakip **yok** (K8'de eklenir) |
| `Arkaplan` | 5 çocuk katman: Gokyuzu, Ay, Bulutlar, Daglar, Tepeler; her birinde Sprite Renderer + `Paralaks` (takip 1 / 0,97 / 0,92 / 0,85 / 0,6) | sortingOrder −100…−70 | Hazır; katılımcı dokunmaz. Kamera takip edince (K8) uzak katmanlar yavaş kayar |
| `Zemin` | Sprite Renderer (Draw Mode Tiled, ~~20×1~~ **36×1** birim), Box Collider 2D; çocuklar: `Toprak` (36×6 toprak dokusu, zeminin altı) · `SolDuvar`/`SagDuvar` (görünmez, x ±8,5) | Layer **Zemin**, konum (0, −3) | Tam hazır; katılımcı dokunmaz |
| `Platform_Sabit` ×2 | Sprite Renderer, Box Collider 2D | Layer Zemin, (4, −1) ve (−4, 0) | Zıplama hedefi; yürüme adımında "zıplıyor mu" görünsün |
| `Oyuncu` | Sprite Renderer + **Animator** (`Animasyon/Oyuncu.controller`: Bekle, Kos, Zipla, Dus) | Tag **Oyuncu**, konum (−7, −2), scale 1 | Rigidbody 2D / Collider / Hareket2D **yok**: K1 ekler |
| `Elma` | Sprite Renderer, Circle Collider 2D (**Is Trigger kapalı**) | konum (−3, −1,5) | K2: Is Trigger açılır, Toplanabilir eklenir, prefab yapılır |
| `Baslangic` | yalnız Transform | konum = Oyuncu'nun konumu | K3'te Tehlike'nin Başlangıç Noktası |
| `_Atolye` | WorkshopRecord | `hideFlags = HideInHierarchy` | Panelin kurulum kaydı; katılımcı görmez (§6) |
| EventSystem | yok | | UI_Skor prefab'ı sahneye girince Unity kendi ekler; sorun değil |

Sahnede **olmayanlar** (Project'te prefab olarak bekler): Diken, Bayrak, Platform (hareketli), NoktaA, NoktaB, UI_Skor, UI_Sure, Panel_Kazandin, Panel_Kaybettin, Uretici.

### 3.2 `Cevaplar/Adim-N` ve `Tam-Oyun`

`Adim-N` = `01-Baslangic`'in N. görev kartına kadar bitmiş kopyası, **elle** kurulmuş (panelle değil; panelin doğruluğu bunlara karşı test edilir). `Tam-Oyun` = Adim-8 + Tehlike'de Can Düşür + Bitiş süreyi durdurur; perdede oynanan sahne. Build listesine girmez. Her cevap sahnesinde Hierarchy'de en üstte boş bir nesne: `>> CEVAP SAHNESİ — bak, karşılaştır, kendi sahnene dön`.

### 3.3 `02-Bolum`

Baslangic'in kopyası, farklı dizilim (elmalar yukarıda, iki hareketli platform), Tam-Oyun ile aynı component seti. K4/M'de `SahneYukle.Yukle("02-Bolum")` hedefi.

## 4. Script'ler (`Assets/_Atolye/Scripts/Parcalar/`)

Ortak: `namespace Workshop { }` (eski Unity sürümleri için blok namespace) · `[DisallowMultipleComponent]` · `[AddComponentMenu("Atölye/<Ad>")]` (Add Component menüsünde "Atölye" başlığı altında toplansın; arama kutusuna "Hareket" yazınca da çıkar) · sınıf başında kart cümlesinin İngilizcesi iki satır yorum · her alanda `[Tooltip]` · `[SerializeField] private` + Türkçe alan adı · Inspector'da görünen ad Unity'nin otomatik boşluklamasıyla (`ziplamaGucu` → "Ziplama Gucu"; `[InspectorName]` alanlarda çalışmıyor, yalnız enum'da; §9.3).

| Script | Kart cümlesi | Alanlar (tip · varsayılan · tooltip) | Davranış | Bağımlılık |
|---|---|---|---|---|
| `Hareket2D` | girdiyi okur, karakteri sağa sola yürütür, zıplatır | `hiz` float 6 · `ziplamaGucu` float ~~12~~ **15** (yerçekimi −25 ile ~4,4 birim; §10.2) · `zeminKatmani` LayerMask (boş) | `Update`: ~~`Input.GetAxisRaw`~~ `Keyboard.current` (←/→, A/D; zıplama Boşluk/W/↑) → `FixedUpdate`'te `rb.linearVelocity = (x*hiz, rb.linearVelocity.y)`; `Space` → yerdeyse `rb.linearVelocity.y = ziplamaGucu`. Yerde mi: `Physics2D.OverlapCircle(ayak, 0,15, zeminKatmani)`; ayak = collider alt orta. Sprite yöne göre flipX. Oyuncu'daki hazır Animator'a `Speed`, `Grounded`, `VerticalSpeed` yollar. Zıplama hissi (Inspector'da değil): 0,1 sn coyote time, 0,12 sn zıplama tamponu, tuş erken bırakılınca kısa zıplama, düşerken 1,6× yerçekimi. | `[RequireComponent(typeof(Rigidbody2D))]` **koyma**: katılımcı Rigidbody'yi kendi ekliyor; Rigidbody yoksa `Awake`'te `Debug.LogWarning("Oyuncu'da Rigidbody 2D yok — Görev kartı 1, adım 2")`. Rigidbody'de Freeze Rotation Z'yi `Awake`'te kodla **ayarlama**; kartta elle var (ders). |
| `Toplanabilir` | oyuncu değince yok olur, puan verir, ses çalar | `puan` int 1 · `ses` AudioClip (boş) | `OnTriggerEnter2D` → tag Oyuncu ise `Skor.Instance?.Ekle(puan)`; ses varsa `AudioSource.PlayClipAtPoint`; `Destroy(gameObject)`. | Collider Is Trigger kapalıysa `OnCollisionEnter2D` ile de çalışsın mı? **Hayır**: kartın "Is Trigger" adımı ders. Ama `Start`'ta trigger kapalıysa `LogWarning("Elma'nın Collider'ında Is Trigger kapalı — Görev kartı 2, adım 1")`. |
| `Skor` | puanı tutar, metne yazar; hedef puana ulaşınca bir şey tetikler | `metin` TMP_Text (boş) · `hedefPuan` int 0 (0 = hedef yok) · `hedefeUlasinca` UnityEvent | Basit singleton (`public static Skor Instance`, `Awake`'te atanır; ikinci Skor varsa uyarı). `Ekle(int)`: toplam += ; metin varsa `metin.text = toplam.ToString()`; hedef > 0 ve toplam ≥ hedef ve henüz tetiklenmediyse `hedefeUlasinca.Invoke()`. Metin boşsa `LogWarning("Skor'un Metin alanı boş — Görev kartı 2, adım 6")`. | UI_Skor prefab'ında hazır, Metin alanı **boş** bırakılır (katılımcı sürükler). |
| `Tehlike` | oyuncu değince başlangıç noktasına ışınlar ya da canı azaltır | `baslangicNoktasi` Transform (boş) · `canDusur` bool false | `OnTriggerEnter2D` ve `OnCollisionEnter2D` **ikisi de** (diken trigger ya da katı olabilir): tag Oyuncu → `canDusur` ise `Can.Instance?.Dus()`; `Can` kalan 0'a düştüyse Can kendi event'ini atar; her durumda oyuncuyu `baslangicNoktasi.position`'a taşı ve `rb.linearVelocity = 0`. Nokta boşsa uyarı ("Görev kartı 3, adım 3"). | `Can` küçük yardımcı script (UI_Can prefab'ında; `can` int 3, `metin`, `bitince` UnityEvent). Yalnız M+ kartında (zor mod) ve Tam-Oyun'da kullanılır; parça kartı yok. |
| `Bitis` | oyuncu değince bir şey tetikler | `dokununca` UnityEvent · `birKez` bool true | `OnTriggerEnter2D` tag Oyuncu → `dokununca.Invoke()`; birKez ise collider'ı kapat. | Bayrak prefab'ında collider Is Trigger **açık** hazır. |
| `SahneYukle` | sahneyi yeniden yükler ya da adı verilen sahneyi açar | `sahneAdi` string "" | `public void Yukle()`: ad boşsa aktif sahneyi yeniden yükle, doluysa `SceneManager.LoadScene(sahneAdi)`; sahne build listesinde yoksa `LogError` anlaşılır mesaj. `public void YenidenBaslat()` ayrı metot (event menüsünde iki seçenek görünsün). | Event'ten çağrılır; parametresiz public metotlar. |
| `Uretici` | bir prefab'ı belirli aralıkla, rastgele yerden üretir | `prefab` GameObject (boş) · `aralik` float 1 · `genislik` float 8 · `omur` float 6 | `InvokeRepeating` yerine coroutine (aralık Inspector'da Play'de değişince etkisin): her `aralik` sn `Instantiate(prefab, pos + (Random.Range(-g/2, g/2), 0))`; üretilen nesneye `Destroy(obj, omur)`. Prefab boşsa uyarı ("Görev kartı 5, adım 2"). Scene'de Gizmo: üretim çizgisi (Gizmos.DrawLine). | Diken prefab'ında Rigidbody 2D (Gravity Scale 1, Freeze Rotation) **hazır** olmalı ki düşsün; K3'te yere konan diken için Rigidbody düşmesin diye **Body Type: Kinematic**? Hayır: tek Diken prefab'ı; K3'te yere koyunca zeminle çarpışır ve durur (dynamic). Kinematik ayrımı yapma. |
| `HareketliPlatform` | iki nokta arasında gider gelir | `a` Transform · `b` Transform · `hiz` float 2 | `FixedUpdate`'te `Mathf.PingPong(Time.time*hiz, 1)` ile lerp; `rb.MovePosition` (Platform'da **Kinematic Rigidbody 2D** hazır, yoksa karakter kayar). Oyuncu platformun üstündeyken taşınsın: `OnCollisionEnter2D/Exit2D` ile Oyuncu'yu geçici parent yap (**en basit**; Unity 6'da parent'lama yeterli). a/b boşsa uyarı. | NoktaA/NoktaB prefab: boş nesne + Gizmo çizen `NoktaIsareti` (küçük küre), yalnız Scene'de görünür. |
| `Zamanlayici` | geri sayar, metne yazar, sıfırda bir şey tetikler | `sure` float 30 · `metin` TMP_Text · `bitince` UnityEvent · `baslangictaCalis` bool true | `Update`: kalan −= dt; metin `Mathf.CeilToInt(kalan)`; 0'da bir kez `bitince.Invoke()`, dur. `public void Durdur()` / `Baslat()` event'ten çağrılabilsin (Skor hedefi süreyi durdursun diye). | UI_Sure prefab'ında hazır, Metin **bağlı** (K7 kısa olsun; ders UnityEvent). |
| `Donen` | nesneyi döndürür | `hiz` float 180 (derece/sn) | `transform.Rotate(0,0,hiz*dt)`. | — |
| `SesCal` | tetiklenince ses çalar | `klip` AudioClip · `sesSeviyesi` float 1 | `Awake`'te `AudioSource` yoksa ekler (playOnAwake false). `public void Cal()` → `PlayOneShot`. | Parça kartında "Audio Source: SesCal kendisi ekler" yazıyor; `RequireComponent` ile ekleme de olur ama o zaman Inspector'da katılımcı eklemeden belirir; ikisi de kabul, **RequireComponent seç** (Inspector'da Audio Source'u görsünler). |
| `KameraTakip` | kamerayı hedefe yumuşak takip ettirir | `hedef` Transform · `yumusaklik` float 0,15 · `ofset` Vector3 (0,1,−10) | `LateUpdate`'te `SmoothDamp`. Hedef boşsa uyarı. | Main Camera'ya eklenir. |

**Yardımcı** (`Scripts/Yardimci/`): `Can` (yukarıda) · `NoktaIsareti` (Gizmo) · `TusIleYukle` (panellerde R → SahneYukle; panel açılınca `Time.timeScale = 0`) · `WorkshopRecord` (§6; runtime'da hiçbir şey yapmaz, yalnız veri).

**Girdi:** ~~eski Input Manager~~ → Input System paketi, doğrudan `Keyboard.current` (action asset yok). Sebep §1 adım 3 ve §10.2.

**Uyarı mesajı kuralı:** her uyarı "ne eksik — hangi görev kartı, hangi adım" biçiminde, Türkçe. Console katılımcının okuyacağı ilk yer; mesaj kartı göstersin.

## 5. Prefab'lar (`Assets/_Atolye/Prefabs/`)

| Prefab | Component'ler | Değerler | Katılımcı ne yapar |
|---|---|---|---|
| `Elma` | — (katılımcı sahnedeki Elma'dan **kendisi** yapar, K2) | | Project'e sürükler; repo'da hazır **Elma prefab'ı yok** (varsa "zaten var" dersi kaçar). Panel için `WorkshopConfig.asset`'te gizli bir `Elma_Panel` kopyası durur (`Prefabs/_Panel/`). |
| `Diken` | Sprite Renderer (testere), ~~Box Collider 2D (Is Trigger açık)~~ **Circle Collider 2D katı** (r 0,42; trigger olsa K3'te yere konan diken zeminden düşerdi), Rigidbody 2D (Gravity 1, Freeze Rotation Z, Linear Damping 3), **Tehlike hazır** (karar §9.1) | | K3: sahneye koyar (3), Baslangic Noktasi'nı bağlar. K5: Uretici'nin Prefab alanına sürükler. |
| `Bayrak` | Sprite Renderer, Box Collider 2D (Is Trigger açık) | | K4: sahneye koyar, Bitis ekler, event bağlar. |
| `Platform` | Sprite Renderer (tile 3×1), Box Collider 2D, Rigidbody 2D **Kinematic** | Layer Zemin | K6: HareketliPlatform ekler, A/B bağlar. |
| `NoktaA`, `NoktaB` | NoktaIsareti | | K6: sahneye koyar, konumlandırır. |
| `UI_Skor` | Canvas (Screen Space Overlay, Scaler: Scale With Screen Size 1920×1080) → `SkorMetni` (TMP, sağ üst, "0", 48pt) · Canvas'ta **Skor** component'i, Metin alanı **boş** | | K2: sahneye sürükler, SkorMetni'ni Metin alanına bağlar. |
| `UI_Sure` | Canvas → `SureMetni` (TMP, üst orta) · **Zamanlayici** (Metin bağlı, Süre 30, Bitince boş) | | K7: sahneye sürükler, Bitince'ye Panel_Kaybettin bağlar. |
| `UI_Can` | Canvas → `CanMetni` ("♥♥♥") · **Can** | | M+ kartı (zor mod), Tam-Oyun. |
| `Panel_Kazandin` | Canvas → Panel (yarı saydam tam ekran) → TMP "KAZANDIN" + küçük "R: baştan" · **kapalı** (SetActive false) · üstünde SahneYukle (sahneAdi boş) + küçük `TusIleYukle` (R'ye basınca Yukle) | | K4: sahneye sürükler (kapalı kalır), Bitis event'inde SetActive(true). |
| `Panel_Kaybettin` | aynı, "KAYBETTİN" | | K7. |
| `Uretici` | boş nesne + **Uretici** component (Prefab boş, Aralık 1, Genişlik 8) | konum (0, 6) | K5: sahneye sürükler, Prefab'a Diken verir. |

Tek Canvas mı, çok Canvas mı? **Çok Canvas** (her UI prefab'ı kendi Canvas'ıyla): katılımcı "Canvas içine koy" adımı yaşamasın; Overlay Canvas'lar üst üste sorunsuz çalışır. Sort Order: Skor 0, Süre 0, paneller 10.

## 6. Hızlı Kurulum Paneli (`Assets/_Atolye/Editor/`)

**Amaç (vault §Ek 4):** gelmeyen grupların mekaniklerini tek tıkla kurmak (oturumun 62. dakikası) + yetişme modu ("bu adıma kadar kur", yalnız yardımcı onayıyla).

### 6.1 `WorkshopConfig.asset` (ScriptableObject `WorkshopConfig`)

Prefab referansları (`diken, bayrak, platform, noktaA, noktaB, uiSkor, uiSure, panelKazandin, panelKaybettin, uretici, elmaPanel`), ses klipleri, varsayılan değerler (hız 6, zıplama 12, aralık 1 …) ve sahne nesne adları (sabit string'ler). Tek kaynak: kart metinleri bu değerlerle aynı olmalı; değer değişirse kart da değişir.

### 6.2 `WorkshopInstaller` (static sınıf)

```
enum Mechanic { Walking=1, CollectAndScore, Hazard, Finish, FallingHazard, MovingPlatform, Timer, SoundAndFeel }
enum Status { Missing, Partial, Installed }
static Status GetStatus(Mechanic m)
static bool Install(Mechanic m)                       // ön koşulları kendisi kurar, idempotent, tek Undo grubu; değişiklik yaptıysa true
static bool InstallSelected(IEnumerable<Mechanic> ms) // "Seçilenleri kur", tek Undo grubu
static bool InstallUpTo(int n)                         // 1..n sırayla, tek Undo grubu
```

Her `Kur` için **kontrol → ekle** çiftleri; hiçbir şey körlemesine eklenmez:

| Mekanik | Ön koşul | Yapılanlar (yalnız eksikse) |
|---|---|---|
| Yurume | — | Oyuncu bul; `Rigidbody2D` yoksa `Undo.AddComponent`, Freeze Rotation Z; `BoxCollider2D` yoksa ekle; `Hareket2D` yoksa ekle; SerializedObject ile hiz/ziplamaGucu/zeminKatmani (Zemin layer mask) |
| ToplamaSkor | — | Elma'nın collider'ı Is Trigger aç; `Toplanabilir` ekle; sahnede Elma prefab instance değilse `elmaPanel` prefab'ından 5 kopya (sabit konum listesi) ve orijinali sil **mi?** → Hayır: orijinal Elma'ya Toplanabilir ekle, yanına 4 kopya `PrefabUtility.InstantiatePrefab(elmaPanel)`; UI_Skor sahnede yoksa instantiate; Skor.metin boşsa SkorMetni'ni bağla |
| Tehlike | — | Diken sahnede yoksa 3 instance (sabit konumlar); her Diken'de `Tehlike` yoksa ekle; baslangicNoktasi boşsa `Baslangic` bağla |
| Bitis | — | Bayrak yoksa instantiate; Panel_Kazandin yoksa instantiate (kapalı); `Bitis` yoksa ekle; event'te `Panel_Kazandin.SetActive(true)` satırı yoksa `UnityEventTools.AddBoolPersistentListener(bitis.dokununca, panel.SetActive, true)` |
| DusenEngel | **Tehlike** (Diken prefab'ının Tehlike'si sahnedeki instance'larda; prefab asset'ine dokunma) | Uretici yoksa instantiate; prefab alanı boşsa Diken; Diken prefab asset'inde Tehlike yoksa **Uretici'nin ürettiği dikenlerin Tehlike'si olmaz** → çözüm: Uretici, ürettiği nesnede `Tehlike` yoksa runtime'da ekleyip Baslangic'i bağlasın (`Uretici.uretilenlereEkle` gizli ayar) — ya da daha dürüst: Diken prefab asset'ine Tehlike **baştan** koy ve K3'ün "Tehlike ekle" adımı sahnedeki instance'a değil… ⚠ **Karar gerek**, §9 soru 1 |
| HareketliPlatform | Yurume (zıplayabilsin) | Platform, NoktaA, NoktaB instantiate (sabit konumlar); HareketliPlatform ekle; a/b bağla |
| Sure | ToplamaSkor (Canvas alışkanlığı; teknik ön koşul yok) | UI_Sure yoksa instantiate; Panel_Kaybettin yoksa instantiate (kapalı); Bitince'de SetActive(true) satırı yoksa ekle |
| SesVeHis | ToplamaSkor, Bitis | Toplanabilir.ses boşsa topla.wav (sahnedeki tüm Elma instance'ları + elmaPanel prefab'ı **değil**, yalnız sahne); Bayrak'ta SesCal yoksa ekle, klip kazan.wav, Bitis event'ine `SesCal.Cal` satırı yoksa `AddPersistentListener`; Diken'lerde Donen yoksa ekle; Main Camera'da KameraTakip yoksa ekle, hedef Oyuncu |

Teknik notlar: `Undo.RegisterCompleteObjectUndo` + `Undo.AddComponent` + `Undo.RecordObject`; event satırları `UnityEditor.Events.UnityEventTools`; prefab instance `PrefabUtility.InstantiatePrefab(prefab, scene)` (mavi kalsın); alan yazma `SerializedObject/SerializedProperty` + `ApplyModifiedProperties` (Inspector'da elle yazılmışla aynı görünsün); sonda `EditorSceneManager.MarkSceneDirty`. Event satırı var mı kontrolü: `GetPersistentEventCount` + `GetPersistentTarget/MethodName` taraması. Play modunda panel düğmeleri `GUI.enabled=false` + "Play'i durdur" uyarısı. Kurulumda bir şey değiştiyse `WorkshopRecord.installedByPanel`'e eklenir.

### 6.3 `SetupPanelWindow` (EditorWindow)

`[MenuItem("Atölye/Hızlı Kurulum Paneli")]`. Çizim: üstte tek satır uyarı (*"Elle yapmadan basma; adımın sahibine sor."*); sekiz satır: `Toggle` + mekanik adı + Durum etiketi (renkli: eksik gri, kısmen sarı, kurulu yeşil; `GetStatus` her `OnGUI`'de değil, `OnFocus`/`OnHierarchyChange`'de yenilenir); altta **"Seçilenleri kur"** (seçili ve kurulu olmayanları sırayla kurar); ayırıcı; `IntPopup` 1–8 + **"Bu adıma kadar kur"** (onay dialogu: *"Çekirdek adımlara da dokunur. Yardımcı onayladı mı?"* Evet/Vazgeç). En altta küçük: "Panelle kurulanlar: …" (`WorkshopRecord`'dan). Sahne `01-Baslangic`/`02-Bolum` değilse panel pasif: *"Bu panel yalnız atölye sahnelerinde çalışır."*

### 6.4 `WorkshopRecord` (runtime, `_Atolye` nesnesinde)

`List<int> installedByPanel`; `hideFlags = HideInHierarchy` (`Reset`/`OnValidate`'te). Ödev kartı "panelle kurulanı sök" bu listeyi okur (katılımcı okumaz; yardımcı Debug menüsünden görür: `Atölye/Kaydı Göster`).

## 7. Görseller, ses, metin

- **Sprite (uygulanan):** `Tasarim/` hattında üretilen çizimler: Codex imagegen düz renkli (chroma key) zeminde çizer, vtracer vektöre çevirir, `unity_teslim.py` PNG'yi ve `.meta`'yı yazar (GUID ve kare kimlikleri korunur, sahnelere dokunulmaz). 256 px = 1 birim, Bilinear, mipmap; Oyuncu 4 × 4 sayfa, 15 kare (384 px hücre: krem kenar + parlama); 5 katmanlı arka plan döşenir, oyuncu öne çıksın diye %35 koyulaştırılıp hafifçe bulanıklaştırılmış (Efe, 11 Ara). Ayrıntı ve komutlar `Tasarim/BENIOKU.md`, lisans `Sprites/LISANS.md`.
- **Ses:** Kenney "Interface Sounds" / "Impact Sounds" (CC0): topla, kazan, kaybet. Küçük, mono, wav.
- **Font:** TMP varsayılan (LiberationSans SDF) — Türkçe karakterler var; "KAZANDIN/KAYBETTİN" büyük harf, İ sorun çıkarırsa "KAYBETTIN" yazma, fallback font tablosu ekle.
- **Kartlar/**: vault'taki Ek 1 (görev kartları) ve Ek 3 (parça kartları) metinleri buraya **kopyalanır**, yazım tekleşir: kart değerleri = `WorkshopConfig.asset` değerleri.
- **README.md:** 1) Unity Hub'ı aç, [sürüm] kur (link) 2) ZIP'i aç, Hub → Add → klasör 3) `Assets/_Atolye/Scenes/01-Baslangic` çift tık. SSS: "Upgrade project?" penceresi → Hayır, doğru sürümü kur · "TMP Essentials" penceresi çıkarsa → Import (çıkmamalı) · Console kırmızıysa → mesaj kartı gösterir.

## 8. Yapım sırası ve test

**Sprint 1 (−14 gün, 1 gün):** proje oluştur (§1) · klasörler · sprite/ses import · `01-Baslangic` cansız sahne · 12 script (uyarı mesajlarıyla) · prefab'lar · elle K1→K8 yapıp `Cevaplar/Adim-1…8` ve `Tam-Oyun` kaydet (**bu aynı zamanda görev kartlarının ilk provası: her adımın süresini tut**) · `02-Bolum`.
**Sprint 2 (−13…−11, 1–2 gün):** `WorkshopConfig.asset` · `WorkshopInstaller` · panel · `WorkshopRecord` · Kartlar/ metinleri · README · .gitignore · GitHub public repo, Release'e ZIP.
**Sprint 3 (−10, yarım gün, iki laptop: Windows + Mac, biri düşük):** aşağıdaki test listesi; süreler; kart düzeltmeleri → vault'a işlenir.

**Test listesi.**
- Sıfırdan açılış süresi (Library yok) ≤ 3 dk düşük laptopta; TMP penceresi çıkmıyor; Console temiz.
- K1–K8 kartlardaki adımlarla, kartı okuyan **Unity bilmeyen** biri tarafından (kuru prova kişisi); çekirdek ≤ 8 dk, eklenti ≤ 5 dk; her "takıldıysan" satırı gerçek bir hatayla doğrulanmış.
- Panel: her mekanik tek başına boş sahnede · 5–8'in her alt kümesi (15 kombinasyon) çekirdek elle kuruluyken · "bu adıma kadar" 1…8 · iki kez basınca ikinci basış değişiklik yapmıyor (sahne dirty olmuyor) · yarım adım (Rigidbody var, Hareket2D yok) tamamlanıyor · Play'de düğmeler pasif · Ctrl+Z panel kurulumunu tek adımda geri alıyor · panelle kurulan Inspector'da elle kurulanla (Adim-N) birebir aynı (component sırası dahil) · Elma prefab'ı yokken ToplamaSkor kuruluyor.
- `SahneYukle("02-Bolum")` çalışıyor; "R" baştan başlatıyor.
- Build listesinde Cevaplar yok; Editor klasörü build'i bozmuyor (bir kez PC build al).
- Hareketli platform üstünde Oyuncu kaymıyor; dikenden ışınlanınca hız sıfır; iki Elma'ya aynı anda değince skor 2.

## 9. Karar bekleyen noktalar → durum (19 Eki)

1. **Diken prefab'ında Tehlike baştan var mı?** → **Uygulandı: evet** (öneri; Efe "planın tamamını yap" dedi, ayrıca sormadım). K3 kartı "Diken'i 3 kez koy, birlikte seç, Baslangic Noktasi'nı bağla" oldu. Uretici'nin yağdırdığı dikenlerin noktası boş kalıyor; Tehlike, sahnedeki dikenlerden birine bağlanmış noktayı onlar için de kullanıyor (sahnede hiçbiri bağlı değilse uyarı verir, yani K3'ün adımı hâlâ gerekli). Vault Ek 1 K3 buna göre.
2. **Unity tam sürümü** → **6000.6.9f1** (Efe, 11 Ara; önce 6000.5.9f1). Daha eski bir Unity 6'da açılıp açılmadığı bir kez denenmeli (§10.4).
3. **Türkçe Inspector adları** → **otomatik adlar** ("Ziplama Gucu", "Baslangic Noktasi"). `[InspectorName]` Unity'de yalnız enum değerlerinde çalışıyor, alanlarda işe yaramıyor; kartlar Inspector'daki yazımla birebir.
4. **Panelin oturumdaki yeri** → açık (kodu etkilemiyor).
5. **Repo adı** → açık. GitHub repo'su açılmadı, Release/ZIP yapılmadı (yayın = Efe'nin onayı).

## 10. Uygulama notları (18–19 Eki 2026, Claude + Unity CLI)

### 10.1 Ne kuruldu

- **Proje:** `unity projects new` ile 6000.5.9f1 + `com.unity.template.2d`; 11 Ara'da 6000.6.9f1'e yükseltildi (paket kilidi ve ProjectSettings Unity'nin yazdığı hâliyle; inputsystem 1.20.1, ugui 2.6.0). Kaldırılan paketler: collab-proxy, visualscripting, timeline, multiplayer.center, test-framework (Pipeline paketi test-framework'ü bağımlılık olarak yine çekiyor; §10.4). Şablonun `SampleScene`'i ve `InputSystem_Actions` dosyası silindi. Tag `Oyuncu`, Layer 6 `Zemin`, Enter Play Mode varsayılan, Dynamic Batching kapalı (6.5'te uyarı basıyordu), TMP Essentials import edildi, `.gitignore`.
- **Görseller ve sesler:** görseller `Tasarim/` hattından (§7); sesler `Araclar/PlaceholderArt.cs`'in chiptune yer tutucuları, CC0.
- **Animasyon ve arka plan (26 Eki):** Oyuncu için 15 karelik sprite sayfası (`Sprites/Oyuncu.png`: 8 bekleme, 4 koşu, 1 zıplama, 2 düşme) ve `Animasyon/` altında klipler + `Oyuncu.controller`; Animator `01-Baslangic`'te hazır, `Hareket2D` K1'de eklenince beslemeye başlar. Arka plan: alacakaranlık gökyüzü (yıldızlı, dithering'li), ay, bulutlar, karlı dağlar, çam ağaçlı tepeler; `Paralaks` (`Scripts/Yardimci/`) ile katmanlar kamerayı farklı oranlarda izler. Zemin 36 birime genişledi, altına toprak eklendi (K8'de kamera takip edince boşluk görünmesin).
- **Script'ler:** 12 parça (`Scripts/Parcalar/`) + `Can`, `NoktaIsareti`, `TusIleYukle`, `WorkshopRecord` (`Scripts/Yardimci/`). Dil kuralı ilke 2'de (19 Eki'de kod içi İngilizceye çevrildi; Inspector adları değişmedi).
- **Prefab'lar:** §5'teki 11 prefab + `UI_Can` + `_Panel/Elma_Panel`. **Sahneler:** `01-Baslangic`, `02-Bolum` (iki hareketli platform, biri dikey asansör; Tam-Oyun'la aynı parça seti), `Cevaplar/Adim-1…8`, `Cevaplar/Tam-Oyun` (= Adim-8 + Tehlike'de Can Düşür + Bitiş süreyi durdurur). Build listesi: 01, 02.
- **Panel:** `Editor/WorkshopConfig.cs` (+ `.asset`), `WorkshopInstaller.cs`, `SetupPanelWindow.cs`; menüler `Atölye/Hızlı Kurulum Paneli`, `Atölye/Kaydı Göster`. Namespace `Workshop.EditorTools`.
- **Metinler:** `Kartlar/` (8 görev + M+ + ödev + 32 parça kartı), `README.md`.
- **Araçlar:** `Araclar/` (Assets dışında; `BENIOKU.md`): `SceneBuilder.cs` prefab'ları ve bütün sahneleri baştan kurar, `PanelTests.cs` panel testleri, `PlayProbe.cs` play mode yardımcıları (zıplama testi dahil), `PlaceholderArt.cs` ilk piksel görseller, Oyuncu animasyonu ve sesler (`Run` yeni görselleri ezer, `BENIOKU.md`).

### 10.2 Plandan sapmalar (neden)

| Plan | Uygulama | Neden |
|---|---|---|
| Active Input Handling: Both, eski `Input` API | Input System, `Keyboard.current` | 6.5'te Input Manager her açılışta deprecation uyarısı veriyor; "Console temiz" testi. Katılımcı kodu görmüyor. |
| Zıplama 12, yerçekimi −9,81 | **Ziplama Gucu 15, yerçekimi −25** (Project Settings → Physics 2D) | 19 Eki'deki 8 değeri sol platforma yetmiyordu (3,26 birim yükselme, gereken 3,3) ve zıplama çok süzülüyordu. Şimdi ~4,4 birim yükselip ~1 sn'de iniyor; testte 01'deki iki sabit platforma ve hareketli platforma, 02'deki bütün platformlara çıkılıyor (`PlayProbe.JumpTest`). Sayı dakikasındaki Gravity Scale 0,3 / 4 deneyleri bu tabana göre yine ay / ağır hissi veriyor. |
| Hareket2D: düz hız ataması | + coyote time, zıplama tamponu, erken bırakınca kısa zıplama, düşerken 1,6× yerçekimi | Standart platform hissi; Inspector'a alan eklemeden (kartlar yalnız Hiz ve Ziplama Gucu'nden söz ediyor). |
| Diken: Box Collider 2D, Is Trigger açık | Circle Collider 2D, **katı**; Rigidbody'de Linear Damping 3 | Trigger + dinamik Rigidbody'li diken K3'te zeminden düşüp kayboluyordu. Tehlike zaten çarpışmayı da dinliyor. |
| HareketliPlatform: Oyuncu'yu parent yap | Platformun her adımdaki yer değişimi üstündeki Oyuncu'ya eklenir | Dinamik Rigidbody'yi parent'lamak Unity'de güvenilir değil; test: Oyuncu platformla birlikte gidiyor, "yerde" sayılıyor. Platform hızı birim/saniye (PingPong mesafeye bölünür). |
| — | Proje varsayılan fizik malzemesi `Fizik/Kaygan` (sürtünme 0) | Oyuncu duvara/platform kenarına basılı tutunca yapışıyordu; katılımcının ekleyeceği collider'a malzeme kartı eklememek için. |
| — | Zemin'in altında görünmez `SolDuvar`/`SagDuvar` (x ±8,5) | Oyuncu ekrandan yürüyüp düşmesin. Düzen 16:10 ekrana (MacBook) sığacak şekilde x −7,5…7,5. |
| — | Panel açılınca oyun durur (`TusIleYukle`, timeScale 0), R/SahneYukle geri açar | Kazandıktan sonra süre bitip "Kaybettin" gelmesin. |
| `SahneYukle.YenidenBaslat` = `LoadScene(buildIndex)` | Editor'da sahneyi yolundan yükler | Cevaplar/Tam-Oyun build listesinde değil; perdede R ile baştan başlayabilsin. |
| Uretici `omur` 6 | 4 | Yere düşen dikenler zemini daha kısa süre kaplasın. |

### 10.3 Testler (19 Eki, bu makine)

- **Panel (`Araclar/PanelTests.cs`): HEPSİ GEÇTİ** (19 Eki, İngilizceye çeviriden sonra yeniden koşuldu). Her mekanik tek başına boş sahnede (ön koşullarıyla) · ikinci basış değişiklik yapmıyor · Ctrl+Z tek adımda geri alıyor · Adim-4 üstünde 5–8'in 15 alt kümesi (kayıt = tam o alt küme, çekirdeğe dokunmuyor) · "bu adıma kadar" 1…8 → **elle kurulan `Adim-N` ile component sırası, alan değerleri ve event satırları birebir aynı** · yarım adım (Rigidbody var, Hareket2D yok) tamamlanıyor, çift Rigidbody yok.
- **Oynanış (Tam-Oyun, Play mode, CLI ile):** yürüme (hız 6), zıplama, elma toplama → skor, dikene değince başa dönme + can düşmesi, düşen dikenler, hareketli platformda taşınma, kamera takibi, bayrakta Kazandın + oyun durur, süre bitince Kaybettin, R ile baştan. Console'da hata/uyarı yok; açılışta da yok.
- **Windows build (StandaloneWindows64):** başarılı, 0 hata; tek uyarı Pipeline paketinden ("No RuntimePipelineConfig"), paket kalkınca gider. Build'de yalnız 01 ve 02 var; Editor klasörü build'i bozmuyor. (Build sırasında Pipeline'ın çektiği performans test paketi `Assets/Resources`'a geçici dosya yazıp siliyor; bir sebep daha §10.4.1 için.)
- **11 Ara, Mac, Unity 6000.6.9f1 (repo kopyasında):** Pipeline'sız manifest ile açılış ve derleme temiz (0 hata, 0 uyarı). Yeni görsellerle `Tam-Oyun`'da batch modda oynanış çekimi: yürüme, zıplama, elma → skor, düşen diken, can bitince Kaybettin; `Kazandın` ve `02-Bolum` sahnede. Pipeline manifest'teyken oturum açmamış Unity'de *"Cannot install package. You are not signed in"* penceresi çıktı: katılımcının ilk açılışında da çıkacaktı, paket bu yüzden kalktı. Aynı gün repo 6000.6.9f1'e yükseltildi (batch açılış ve editör açılışı 0 hata, 0 uyarı).
- **Yapılmadı:** iki laptop (Windows + Mac, düşük donanım), sıfırdan açılış süresi, Unity bilmeyen birinin kartlarla kuru provası, kart süreleri, panel penceresinin ekranda gözle kontrolü (pencere komut satırından görüntülenemiyor), TMP'siz açılış.

### 10.4 Yayın öncesi (ZIP / GitHub'dan önce)

1. `Library/`, `Logs/`, `UserSettings/`, `Builds/` ZIP'e girmesin (`.gitignore` hazır). `Tasarim/` de girmez (`.gitattributes` → `export-ignore`).
2. Proje 6000.6.9f1'de; katılımcı bu sürümü kurar. Başka bir Unity 6 sürümüyle (ör. 6000.5) bir kez aç, Console'a bak; hata çıkarsa README'nin SSS'ine yaz.
3. Kartları bas: `Kartlar/Basim/BENIOKU.md`. Kolaylaştırıcı rehberi (ders akışı, 9 sayfa): `Kolaylastirici/Parcalari-Bagla-Ders-Akisi.pdf`, kaynağı `Tasarim/akis/`.
4. GitHub repo'su ve Release ZIP'i (yayın = Efe'nin onayı).

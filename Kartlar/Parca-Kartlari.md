# Parça kartları (rol kartları): 8 mekanik × 4 = 32 kart + 8 yedek

Basılacak hâli: `Kartlar/Basim/Parca-Kartlari.pdf` (A6, A4'e dörtlü yerleşim, kesim işaretli). Tek deste: 32 kart + 8 yedek. Arka yüz kişinin notu için; kart herkeste kalır. PDF bu dosyadan üretilir (`Tasarim/kartlar/bas.py`): metin yalnız burada değişir.

Script parçalarının **Nedir** ve **Bu mekanikteki görevi** cümleleri, script'in başındaki iki satır İngilizce yorumun Türkçesidir; biri değişirse öteki de değişir. **Inspector'da** satırındaki değerler `WorkshopConfig.asset`, prefab'lar ve görev kartlarıyla aynıdır; değer değişirse kart da değişir. Bir kartta en çok 3 madde, maddeler ` · ` ile ayrılır.

Her kartın üstü: **Takımın:** mekanik adı ve numarası · **Rolün:** parçanın adı. Altı:

> Sıra: *Sıra takımına gelince kartını ve değerlerini salona oku.*
> *Takımını bul, birlikte oturun. Okunan parçayı herkes o an ekler. Adımın sonunda Play'de sayılarla oynayın; sözcünüz seçtiğiniz sayıyı perdedeki oyuna söyler.*

---

## Mekanik 1 · Karakter yürüme

**Rigidbody 2D**
Nedir: nesneye fizik verir; yerçekimi, kütle ve kuvvet onunla çalışır.
Bu mekanikteki görevi: karakteri yere düşürür, zıplamayı mümkün kılar; o olmadan Hareket2D'nin itecek bir şeyi yoktur.
Nerede: Inspector → Add Component → Physics 2D → Rigidbody 2D (Görev kartı 1)
Inspector'da: Gravity Scale 1 (makul aralık 0,3-4): yerçekiminin gücü · Constraints → Freeze Rotation Z işaretli: karakter yan yatmasın

**Box Collider 2D**
Nedir: nesnenin çarpışma sınırı; görünmez bir kutu.
Bu mekanikteki görevi: zemine batmamak, dikene "değmek".
Nerede: Add Component → Physics 2D → Box Collider 2D (Görev kartı 1)
Inspector'da: Size'a dokunma: Unity kutuyu resme göre kendisi çizer · Is Trigger kapalı: Oyuncu zemine basar, içinden geçmez

**Hareket2D** *(script)*
Nedir: girdiyi okur, karakteri sağa sola yürütür, zıplatır.
Bu mekanikteki görevi: ok tuşlarını hıza, Boşluk'u zıplamaya çevirir; Zemin Katmani'na bakarak "yerde miyim" der.
Nerede: Add Component → Hareket2D (Görev kartı 1)
Inspector'da: Hiz 6 (makul aralık 3-12): saniyede kaç birim yürür · Ziplama Gucu 15 (makul aralık 13-20): 13'ün altında platformlara yetişmez · Zemin Katmani: Zemin

**Layer / Katman**
Nedir: nesneleri gruplayan etiket; fizik ve kamera buna bakar.
Bu mekanikteki görevi: Hareket2D'ye "zemin budur" der; seçilmezse zıplama çalışmaz.
Nerede: Inspector sağ üst → Layer; Hareket2D → Zemin Katmani (Görev kartı 1)
Inspector'da: Zemin ve platformlarda Layer: Zemin hazır · Hareket2D → Zemin Katmani: Zemin seç; boşsa zıplama çalışmaz

## Mekanik 2 · Toplama ve skor

**Toplanabilir** *(script)*
Nedir: Oyuncu değince yok olur, puan verir, ses çalar.
Bu mekanikteki görevi: elmayı toplanabilir yapar, Skor'a puan yollar.
Nerede: Add Component → Toplanabilir (Görev kartı 2)
Inspector'da: Puan 1 (makul aralık 1-10): elma başına kaç puan · Ses: şimdilik boş; 8. mekanikte topla gelir

**Is Trigger**
Nedir: Collider ayarı: dokunmayı hisseder, durdurmaz.
Bu mekanikteki görevi: Oyuncu elmanın içinden geçer, elma yine "dokundu" der.
Nerede: Circle Collider 2D → Is Trigger (Görev kartı 2)
Inspector'da: Elma → Circle Collider 2D → Is Trigger işaretli: kapalıysa Oyuncu elmaya çarpıp durur

**Skor** *(script)*
Nedir: puanı tutar, metne yazar; hedefte bir şey tetikler.
Bu mekanikteki görevi: elmaları sayar, ekrana yazar.
Nerede: UI_Skor prefab'ında hazır (Görev kartı 2)
Inspector'da: Metin ← SkorMetni: UI_Skor'un okunu aç, sürükle · Hedef Puan 0: bugün hedef yok

**Canvas + Text (TMP)**
Nedir: ekranın üstünde duran arayüz katmanı ve yazısı.
Bu mekanikteki görevi: skorun köşede görünmesi; Skor'un Metin alanına sürüklenen şey.
Nerede: UI_Skor içinde: SkorMetni (Görev kartı 2)
Inspector'da: SkorMetni → Text 0: oyunun başındaki skor · Font Size 64 (makul aralık 36-96): köşedeki yazının boyu

## Mekanik 3 · Tehlike

**Tehlike** *(script)*
Nedir: Oyuncu değince başlangıca ışınlar ya da can düşürür.
Bu mekanikteki görevi: dikeni tehlikeli yapar; "nereye dönsün" = Başlangıç Noktası.
Nerede: Diken prefab'ında hazır → Baslangic Noktasi (Görev kartı 3)
Inspector'da: Baslangic Noktasi ← Baslangic (Hierarchy'den sürükle) · Can Dusur kapalı: değince yalnız başa döner

**Transform**
Nedir: her nesnede var: konum, dönüş, boyut.
Bu mekanikteki görevi: Baslangic boş nesnesinin tek işi bir konum tutmak.
Nerede: Hierarchy → Baslangic (Görev kartı 3)
Inspector'da: Position X -7, Y -2: Oyuncu'nun doğduğu yer · Scene'de W tuşuyla taşınır; dikenin üstüne koyma

**Prefab**
Nedir: bir kez yapılıp çok kez konan kalıp; Project'te mavi.
Bu mekanikteki görevi: diken bir kez ayarlanır, parkura çok kez konur.
Nerede: Project → Prefabs → Diken (Görev kartı 3)
Inspector'da: Diken'i sahneye 3 kez sürükle (makul aralık 2-6) · Hierarchy'de adı mavi: prefab'tan gelen kopya

**Sprite Renderer**
Nedir: 2D resmi çizen parça.
Bu mekanikteki görevi: dikenin görünmesi; resim değişince tehlike değişmez, mekanik Collider'da ve Tehlike'de.
Nerede: Diken'de hazır (Görev kartı 3)
Inspector'da: Sprite: Diken (resim) · Order in Layer 1: dikeni zeminin önünde çizer · Color beyaz: başka renk seçersen resmi boyar

## Mekanik 4 · Bitiş

**Bitis** *(script)*
Nedir: Oyuncu değince bir şey tetikler.
Bu mekanikteki görevi: bayrağa değince Dokununca listesini çalıştırır.
Nerede: Add Component → Bitis (Görev kartı 4)
Inspector'da: Dokununca: + ile satır ekle · Bir Kez işaretli: liste yalnız ilk dokunuşta çalışır

**UnityEvent**
Nedir: Inspector'da "şu olunca şunu yap" listesi; kodsuz bağlama.
Bu mekanikteki görevi: Bitis'in Dokununca alanı: +, nesne, fonksiyon.
Nerede: Bitis → Dokununca (Görev kartı 4)
Inspector'da: + → kutuya Hierarchy'deki Panel_Kazandin · No Function → GameObject → SetActive (bool) · çıkan kutuyu işaretle

**Panel (UI)**
Nedir: ekranı kaplayan arayüz kutusu; açılıp kapanır.
Bu mekanikteki görevi: "KAZANDIN"; kapalı durur, SetActive(true) açar.
Nerede: Prefabs → Panel_Kazandin (Görev kartı 4)
Inspector'da: adının solundaki kutu boş: kapalı başlar · açılınca oyun durur; R: baştan

**SahneYukle** *(script)*
Nedir: sahneyi yeniden yükler ya da adıyla açar.
Bu mekanikteki görevi: kazanınca ikinci bölüm ya da baştan.
Nerede: Panel_Kazandin'de hazır ("R: baştan"); Add Component (Görev kartı 4, M)
Inspector'da: Sahne Adi boş: aynı sahne baştan · Sahne Adi 02-Bolum: ikinci bölüme geçer

## Mekanik 5 · Düşen engel

**Uretici** *(script)*
Nedir: prefab'ı aralıkla, rastgele yerden üretir.
Bu mekanikteki görevi: dikenleri yağdırır; Aralık küçüldükçe zorlaşır.
Nerede: Prefabs → Uretici (Görev kartı 5)
Inspector'da: Prefab ← Prefabs → Diken · Aralik 1 (makul aralık 0,3-3): kaç saniyede bir diken · Genislik 8 (makul aralık 2-14): ne kadar geniş bir şeride

**Prefab** *(tekrar)*
Nedir: bir kez yapılıp çok kez konan kalıp.
Bu mekanikteki görevi: Uretici'nin "neyi üreteyim"i; tehlike bloğuyla aynı parça, başka mekanik.
Nerede: Uretici → Prefab alanı (Görev kartı 5)
Inspector'da: Prefab ← Project'teki Diken; Hierarchy'deki değil · 3. mekanikte yere konan kalıp burada gökten yağar

**Rigidbody 2D** *(tekrar)*
Nedir: nesneye fizik verir.
Bu mekanikteki görevi: yağan dikenin düşmesi; Diken prefab'ında hazır.
Nerede: Diken'de (Görev kartı 5)
Inspector'da: Gravity Scale 1 (makul aralık 0,2-3): ne hızlı düşer · Linear Damping 3: havada yavaşlar, yere yumuşak iner

**Aralik / Genislik** *(alanlar)*
Nedir: script'in Inspector'daki sayıları.
Bu mekanikteki görevi: oyunun zorluğu bu iki sayıda.
Nerede: Uretici'nin Inspector'ı (Görev kartı 5)
Inspector'da: Aralik 1 → 0,4: yağmur sıklaşır · Genislik 8 → 0: hep aynı yere düşer · Omur 4: diken kaç saniye sonra silinir

## Mekanik 6 · Hareketli platform

**HareketliPlatform** *(script)*
Nedir: iki nokta arasında gider gelir.
Bu mekanikteki görevi: platformu taşıyıcı yapar; üstündeki Oyuncu'yu da taşır.
Nerede: Platform'a Add Component (Görev kartı 6)
Inspector'da: A ← NoktaA · B ← NoktaB (Hierarchy'den sürükle) · Hiz 2 (makul aralık 1-6): saniyede kaç birim

**Transform ×2 (NoktaA / NoktaB)**
Nedir: konum tutan boş nesneler.
Bu mekanikteki görevi: gidip gelinen iki uç.
Nerede: Prefabs → NoktaA, NoktaB (Görev kartı 6)
Inspector'da: Scene'de W tuşuyla iki uca taşı · aradaki mesafe yolun uzunluğu (makul aralık 3-8 birim); kameranın içinde kalsın

**Box Collider 2D** *(tekrar)*
Nedir: çarpışma sınırı.
Bu mekanikteki görevi: karakterin platformda durması.
Nerede: Platform'da hazır (Görev kartı 6)
Inspector'da: Size 3 × 1: platformun boyu · Is Trigger kapalı: üstünde durulur

**Hiz** *(alan)*
Nedir: script'in Inspector'daki sayısı.
Bu mekanikteki görevi: zamanlama oyununun zorluğu.
Nerede: HareketliPlatform → Hiz (Görev kartı 6)
Inspector'da: Hiz 2: rahat binilir · Hiz 5: zamanlama ister (makul aralık 1-6)

## Mekanik 7 · Süre

**Zamanlayici** *(script)*
Nedir: geri sayar, metne yazar, sıfırda tetikler.
Bu mekanikteki görevi: 30 saniye; bitince Bitince listesini çalıştırır.
Nerede: UI_Sure prefab'ında hazır (Görev kartı 7)
Inspector'da: Sure 30 (makul aralık 10-90): kaç saniyeden sayar · Metin ← SureMetni (hazır bağlı) · Baslangicta Calis işaretli

**Text (TMP)** *(tekrar)*
Nedir: arayüz yazısı.
Bu mekanikteki görevi: kalan sürenin görünmesi.
Nerede: UI_Sure içinde: SureMetni (Görev kartı 7)
Inspector'da: kalan saniyeyi Zamanlayici yazar, sen yazmazsın · Zamanlayici → Metin boşsa SureMetni'ni sürükle

**Panel_Kaybettin (UI)**
Nedir: kapalı duran panel.
Bu mekanikteki görevi: "KAYBETTİN"; Zamanlayici açar.
Nerede: Prefabs → Panel_Kaybettin (Görev kartı 7)
Inspector'da: adının solundaki kutu boş: kapalı başlar · açılınca oyun durur; R: baştan

**UnityEvent** *(tekrar)*
Nedir: kodsuz bağlama listesi.
Bu mekanikteki görevi: Zamanlayici'nin Bitince alanı; bitiş bloğuyla aynı parça.
Nerede: Zamanlayici → Bitince (Görev kartı 7)
Inspector'da: + → kutuya Hierarchy'deki Panel_Kaybettin · No Function → GameObject → SetActive (bool) · çıkan kutuyu işaretle

## Mekanik 8 · Ses ve his

**SesCal** *(script)*
Nedir: tetiklenince ses çalar.
Bu mekanikteki görevi: kazanınca ses; Audio Source'u kendisi ekler.
Nerede: Bayrak'a Add Component (Görev kartı 8)
Inspector'da: Klip ← Audio → kazan · Ses Seviyesi 1 (makul aralık 0,2-1): ne kadar yüksek · Bitis → Dokununca'ya + → Bayrak → SesCal → Cal ()

**Audio Source**
Nedir: sesi çalan hoparlör parçası.
Bu mekanikteki görevi: SesCal'ın kullandığı; SesCal kendisi ekler.
Nerede: SesCal eklenince Inspector'da belirir (Görev kartı 8)
Inspector'da: Play On Awake kapalı: oyun başında çalmaz (SesCal kapatır) · Volume'a dokunma: sesi SesCal'ın Ses Seviyesi ayarlar

**Donen** *(script)*
Nedir: nesneyi döndürür.
Bu mekanikteki görevi: testereye dönüş; mekanik değişmez, his değişir.
Nerede: Diken'lere Add Component (Görev kartı 8)
Inspector'da: Hiz 180 (makul aralık -360 ile 720): saniyede kaç derece · eksi değer ters yöne döndürür

**KameraTakip** *(script)*
Nedir: kamerayı hedefe yumuşak takip ettirir.
Bu mekanikteki görevi: karakteri ekranda tutar; Yumuşaklık hissi değiştirir.
Nerede: Main Camera → Add Component (Görev kartı 8)
Inspector'da: Hedef ← Oyuncu · Yumusaklik 0,15 (makul aralık 0-0,5): 0 yapışık, büyüdükçe süzülür · Ofset Z -10 kalmalı

---

## Yedek kartlar (blok 5 kişiyse eklenen beşinci kart)

### Mekanik 1 · Karakter yürüme

**Sprite Renderer (Oyuncu)**
Nedir: 2D resmi çizen parça.
Bu mekanikteki görevi: Oyuncu'yu çizer; Animator bekleme, koşu, zıplama ve düşme karelerini sırayla değiştirir.
Nerede: Oyuncu'da hazır (Görev kartı 1)
Inspector'da: Sprite: Oyuncu_Bekle_0 (Play'de kendisi değişir) · Flip X: Hareket2D yöne göre kendisi çevirir

### Mekanik 2 · Toplama ve skor

**Prefab (Elma)**
Nedir: bir kez yapılıp çok kez konan kalıp; Project'te mavi.
Bu mekanikteki görevi: elma bir kez ayarlanır, parkura dört kez daha konur.
Nerede: Elma'yı Hierarchy'den Prefabs klasörüne sürükle (Görev kartı 2)
Inspector'da: Prefabs'taki Elma'yı sahneye 4 kez sürükle · prefab'ta yaptığın değişiklik bütün elmalara geçer

### Mekanik 3 · Tehlike

**Is Trigger (Diken)**
Nedir: Collider ayarı: dokunmayı hisseder, durdurmaz.
Bu mekanikteki görevi: Diken'de kapalı: diken yere düşüp durur, Tehlike çarpmayı yine duyar.
Nerede: Diken → Circle Collider 2D (Görev kartı 3)
Inspector'da: Is Trigger kapalı kalsın · Radius 0,42: dikenin çarpma çemberi

### Mekanik 4 · Bitiş

**Box Collider 2D (Bayrak)**
Nedir: nesnenin çarpışma sınırı; görünmez bir kutu.
Bu mekanikteki görevi: bayrağa "değmek"; Bitis bu dokunuşu dinler.
Nerede: Bayrak'ta hazır (Görev kartı 4)
Inspector'da: Is Trigger işaretli: Oyuncu bayrağın içinden geçer, Bitis dokunuşu duyar

### Mekanik 5 · Düşen engel

**Transform (Uretici'nin yeri)**
Nedir: her nesnede var: konum, dönüş, boyut.
Bu mekanikteki görevi: dikenlerin nereden yağacağı.
Nerede: Hierarchy → Uretici (Görev kartı 5)
Inspector'da: Position Y 6: kameranın hemen üstü · X 0: ekranın ortası; Scene'deki turuncu çizgi üretim yeri

### Mekanik 6 · Hareketli platform

**Hareket2D** *(tekrar)*
Nedir: girdiyi okur, karakteri yürütür, zıplatır.
Bu mekanikteki görevi: platforma zıplamak ve üstünde durmak; Zemin Katmani platformu da zemin sayar.
Nerede: Oyuncu'da (Görev kartı 1)
Inspector'da: Ziplama Gucu 15: platforma yetişir · Zemin Katmani: Zemin (Platform da Zemin katmanında)

### Mekanik 7 · Süre

**SahneYukle** *(tekrar)*
Nedir: sahneyi yeniden yükler ya da adıyla açar.
Bu mekanikteki görevi: Kaybettin'den sonra R ile baştan.
Nerede: Panel_Kaybettin'de hazır (Görev kartı 7)
Inspector'da: Sahne Adi boş: aynı sahne baştan · TusIleYukle: R tuşu Yukle'yi çağırır

### Mekanik 8 · Ses ve his

**Yumusaklik** *(alan)*
Nedir: KameraTakip'in Inspector'daki sayısı.
Bu mekanikteki görevi: kameranın hissi: yapışık mı, süzülen mi.
Nerede: Main Camera → KameraTakip → Yumusaklik (Görev kartı 8)
Inspector'da: Yumusaklik 0,15 (makul aralık 0-0,5) · 0: kamera yapışır · 0,5: tembel, sinematik

---

**Blok 3 kişiyse** düşen kart: 1 → Layer · 2 → Canvas · 3 → Sprite Renderer · 4 → SahneYukle · 5 → Aralik/Genislik · 6 → Hiz · 7 → Text · 8 → Audio Source (A o parçayı blok sonunda tek cümleyle söyler).

Tekrar eden parçalar kasıtlı; kartlarda resimleri de aynı: kurulumda A'nın tek yorumu *"aynı parça başka mekanikte başka iş görür."*

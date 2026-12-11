# Parça kartları — 8 mekanik × 4 = 32 kart

Basım: **A6**, iki renk kâğıt (beyaz = Unity'yi hiç açmamış, yeşil = açmış), deste iki renkte aynı. Arka yüz boş: kişinin notu. Kart herkeste kalır. Script parçalarının **Nedir** ve **Bu mekanikteki görevi** cümleleri, script'in başındaki iki satır İngilizce yorumun Türkçesidir; biri değişirse öteki de değişir.

Her kartın üstü (mekanik başlığı):

> **MEKANİK _n_ · _Ad_** · *Görev: aynı mekaniği taşıyanları bul, birlikte oturun. Sonra kartını salona oku. Bu mekanik _n_. adımda kurulacak; adımın sahibi sizsiniz.*

---

## Mekanik 1 · Karakter yürüme

**Rigidbody 2D**
Nedir: nesneye fizik verir; yerçekimi, kütle ve kuvvet onunla çalışır.
Bu mekanikteki görevi: karakteri yere düşürür, zıplamayı mümkün kılar; o olmadan Hareket2D'nin itecek bir şeyi yoktur.
Nerede: Inspector → Add Component → Physics 2D → Rigidbody 2D (Görev kartı 1)

**Box Collider 2D**
Nedir: nesnenin çarpışma sınırı; görünmez bir kutu.
Bu mekanikteki görevi: zemine batmamak, dikene "değmek".
Nerede: Add Component → Physics 2D → Box Collider 2D (Görev kartı 1)

**Hareket2D** *(script)*
Nedir: girdiyi okur, karakteri sağa sola yürütür, zıplatır.
Bu mekanikteki görevi: ok tuşlarını hıza, Boşluk'u zıplamaya çevirir; Zemin Katmanı'na bakarak "yerde miyim" der.
Nerede: Add Component → Hareket2D (Görev kartı 1)

**Layer / Katman**
Nedir: nesneleri gruplayan etiket; fizik ve kamera buna bakar.
Bu mekanikteki görevi: Hareket2D'ye "zemin budur" der; seçilmezse zıplama çalışmaz.
Nerede: Inspector sağ üst → Layer; Hareket2D → Zemin Katmani (Görev kartı 1)

## Mekanik 2 · Toplama ve skor

**Toplanabilir** *(script)*
Nedir: Oyuncu değince yok olur, puan verir, ses çalar.
Bu mekanikteki görevi: elmayı toplanabilir yapar, Skor'a puan yollar.
Nerede: Add Component → Toplanabilir (Görev kartı 2)

**Is Trigger**
Nedir: Collider ayarı: dokunmayı hisseder, durdurmaz.
Bu mekanikteki görevi: Oyuncu elmanın içinden geçer, elma yine "dokundu" der.
Nerede: Circle Collider 2D → Is Trigger (Görev kartı 2)

**Skor** *(script)*
Nedir: puanı tutar, metne yazar; hedefte bir şey tetikler.
Bu mekanikteki görevi: elmaları sayar, ekrana yazar.
Nerede: UI_Skor prefab'ında hazır (Görev kartı 2)

**Canvas + Text (TMP)**
Nedir: ekranın üstünde duran arayüz katmanı ve yazısı.
Bu mekanikteki görevi: skorun köşede görünmesi; Skor'un Metin alanına sürüklenen şey.
Nerede: UI_Skor içinde: SkorMetni (Görev kartı 2)

## Mekanik 3 · Tehlike

**Tehlike** *(script)*
Nedir: Oyuncu değince başlangıca ışınlar ya da can düşürür.
Bu mekanikteki görevi: dikeni tehlikeli yapar; "nereye dönsün" = Başlangıç Noktası.
Nerede: Diken prefab'ında hazır → Baslangic Noktasi (Görev kartı 3)

**Transform**
Nedir: her nesnede var: konum, dönüş, boyut.
Bu mekanikteki görevi: Baslangic boş nesnesinin tek işi bir konum tutmak.
Nerede: Hierarchy → Baslangic (Görev kartı 3)

**Prefab**
Nedir: bir kez yapılıp çok kez konan kalıp; Project'te mavi.
Bu mekanikteki görevi: diken bir kez ayarlanır, parkura çok kez konur.
Nerede: Project → Prefabs → Diken (Görev kartı 3)

**Sprite Renderer**
Nedir: 2D resmi çizen parça.
Bu mekanikteki görevi: dikenin görünmesi; resim değişince tehlike değişmez, mekanik Collider'da ve Tehlike'de.
Nerede: Diken'de hazır (Görev kartı 3)

## Mekanik 4 · Bitiş

**Bitis** *(script)*
Nedir: Oyuncu değince bir şey tetikler.
Bu mekanikteki görevi: bayrağa değince Dokununca listesini çalıştırır.
Nerede: Add Component → Bitis (Görev kartı 4)

**UnityEvent**
Nedir: Inspector'da "şu olunca şunu yap" listesi; kodsuz bağlama.
Bu mekanikteki görevi: Bitis'in Dokununca alanı: +, nesne, fonksiyon.
Nerede: Bitis → Dokununca (Görev kartı 4)

**Panel (UI)**
Nedir: ekranı kaplayan arayüz kutusu; açılıp kapanır.
Bu mekanikteki görevi: "KAZANDIN"; kapalı durur, SetActive(true) açar.
Nerede: Prefabs → Panel_Kazandin (Görev kartı 4)

**SahneYukle** *(script)*
Nedir: sahneyi yeniden yükler ya da adıyla açar.
Bu mekanikteki görevi: kazanınca ikinci bölüm ya da baştan.
Nerede: Panel_Kazandin'de hazır ("R: baştan"); Add Component (Görev kartı 4, M)

## Mekanik 5 · Düşen engel

**Uretici** *(script)*
Nedir: prefab'ı aralıkla, rastgele yerden üretir.
Bu mekanikteki görevi: dikenleri yağdırır; Aralık küçüldükçe zorlaşır.
Nerede: Prefabs → Uretici (Görev kartı 5)

**Prefab** *(tekrar)*
Nedir: bir kez yapılıp çok kez konan kalıp.
Bu mekanikteki görevi: Uretici'nin "neyi üreteyim"i; tehlike bloğuyla aynı parça, başka mekanik.
Nerede: Uretici → Prefab alanı (Görev kartı 5)

**Rigidbody 2D** *(tekrar)*
Nedir: nesneye fizik verir.
Bu mekanikteki görevi: yağan dikenin düşmesi; Diken prefab'ında hazır.
Nerede: Diken'de (Görev kartı 5)

**Aralik / Genislik** *(alanlar)*
Nedir: script'in Inspector'daki sayıları.
Bu mekanikteki görevi: oyunun zorluğu bu iki sayıda.
Nerede: Uretici'nin Inspector'ı (Görev kartı 5)

## Mekanik 6 · Hareketli platform

**HareketliPlatform** *(script)*
Nedir: iki nokta arasında gider gelir.
Bu mekanikteki görevi: platformu taşıyıcı yapar; üstündeki Oyuncu'yu da taşır.
Nerede: Platform'a Add Component (Görev kartı 6)

**Transform ×2 (NoktaA / NoktaB)**
Nedir: konum tutan boş nesneler.
Bu mekanikteki görevi: gidip gelinen iki uç.
Nerede: Prefabs → NoktaA, NoktaB (Görev kartı 6)

**Box Collider 2D** *(tekrar)*
Nedir: çarpışma sınırı.
Bu mekanikteki görevi: karakterin platformda durması.
Nerede: Platform'da hazır (Görev kartı 6)

**Hiz** *(alan)*
Nedir: script'in Inspector'daki sayısı.
Bu mekanikteki görevi: zamanlama oyununun zorluğu.
Nerede: HareketliPlatform → Hiz (Görev kartı 6)

## Mekanik 7 · Süre

**Zamanlayici** *(script)*
Nedir: geri sayar, metne yazar, sıfırda tetikler.
Bu mekanikteki görevi: 30 saniye; bitince Bitince listesini çalıştırır.
Nerede: UI_Sure prefab'ında hazır (Görev kartı 7)

**Text (TMP)** *(tekrar)*
Nedir: arayüz yazısı.
Bu mekanikteki görevi: kalan sürenin görünmesi.
Nerede: UI_Sure içinde: SureMetni (Görev kartı 7)

**Panel_Kaybettin (UI)**
Nedir: kapalı duran panel.
Bu mekanikteki görevi: "KAYBETTİN"; Zamanlayici açar.
Nerede: Prefabs → Panel_Kaybettin (Görev kartı 7)

**UnityEvent** *(tekrar)*
Nedir: kodsuz bağlama listesi.
Bu mekanikteki görevi: Zamanlayici'nin Bitince alanı; bitiş bloğuyla aynı parça.
Nerede: Zamanlayici → Bitince (Görev kartı 7)

## Mekanik 8 · Ses ve his

**SesCal** *(script)*
Nedir: tetiklenince ses çalar.
Bu mekanikteki görevi: kazanınca ses; Audio Source'u kendisi ekler.
Nerede: Bayrak'a Add Component (Görev kartı 8)

**Audio Source**
Nedir: sesi çalan hoparlör parçası.
Bu mekanikteki görevi: SesCal'ın kullandığı; SesCal kendisi ekler.
Nerede: SesCal eklenince Inspector'da belirir (Görev kartı 8)

**Donen** *(script)*
Nedir: nesneyi döndürür.
Bu mekanikteki görevi: testereye dönüş; mekanik değişmez, his değişir.
Nerede: Diken'lere Add Component (Görev kartı 8)

**KameraTakip** *(script)*
Nedir: kamerayı hedefe yumuşak takip ettirir.
Bu mekanikteki görevi: karakteri ekranda tutar; Yumuşaklık hissi değiştirir.
Nerede: Main Camera → Add Component (Görev kartı 8)

---

## Yedek kartlar

**Blok 5 kişiyse** eklenen beşinci kart: 1 → Sprite Renderer (Oyuncu) · 2 → Prefab (Elma) · 3 → Is Trigger · 4 → Box Collider 2D (Bayrak) · 5 → Transform (Uretici'nin yeri) · 6 → Hareket2D (tekrar) · 7 → SahneYukle (tekrar) · 8 → Yumusaklik (alan).

**Blok 3 kişiyse** düşen kart: 1 → Layer · 2 → Canvas · 3 → Sprite Renderer · 4 → SahneYukle · 5 → Aralik/Genislik · 6 → Hiz · 7 → Text · 8 → Audio Source (A o parçayı blok sonunda tek cümleyle söyler).

Tekrar eden parçalar kasıtlı: okuma turunda A'nın tek yorumu *"aynı parça başka mekanikte başka iş görür."*

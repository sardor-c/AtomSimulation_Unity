# 04. Foton: yorug'lik, to'lqin uzunligi va yutilish

## Bu darsda nima qo'shamiz va nega aynan hozir

03-darsda elektron faqat ma'lum energiya darajalarida bo'la olishini ko'rdik: `n = 1` dan `n = 2` ga chiqish uchun
roppa-rosa 10.2 eV kerak. Lekin hozircha elektronni strelka bilan yuqoriga "qo'lda" ko'taryapmiz. Haqiqiy atomda bu
energiyani **yorug'lik** olib keladi. Bu darsda:

- yorug'lik nima ekanini noldan tushunamiz: to'lqin, to'lqin uzunligi, chastota, rang;
- yorug'lik **foton** degan bo'laklardan iboratligini va bitta fotonning energiyasi uning to'lqin uzunligiga qanday
  bog'liqligini ko'ramiz: `energiya × to'lqin uzunligi = 1239.84`. 03-darsdagi 1.89 eV aynan shu yerda qizil
  yorug'likka aylanadi;
- sichqoncha bilan bosgan joyingizdan atomga foton uchadi;
- fotonni to'lqin shaklida, o'z to'lqin uzunligining rangida chizamiz;
- elektron fotonni **faqat** uning energiyasi ikki daraja orasidagi farqqa mos kelsagina yutadi. Inspector'da
  to'lqin uzunligini o'zingiz terib, vodorodning qaysi ranglarni yutishini o'zingiz topasiz.

Nega hozir: 05-darsda teskari jarayon keladi. Yuqoriga chiqqan elektron o'zi pastga tushadi va foton **chiqaradi**.
Buning uchun avval foton nima ekanini, uni qanday chizishni va energiyasidan rangini qanday topishni bilishimiz kerak.

Yangi tushunchalar:

- **Unity**: sichqoncha (Input System `Mouse`), ekran koordinatalari, `Camera.ScreenPointToRay` va `Ray`, ichki
  `class` ma'lumot qutisi sifatida, `List` va `foreach`, obyektlarni qayta ishlatish (pooling, `SetActive`),
  `static readonly` massivlar, `Mathf.InverseLerp`, `Color.Lerp`, `Math.Abs`.
- **Matematika**: to'lqin va uning uzunligi, chastota, teskari proporsionallik, nur (boshlanish nuqtasi + yo'nalish
  × masofa) va uning tekislik bilan kesishishi, vektor uzunligi va normallashtirish, vektorni 90° ga burish, to'lqin
  paketi, bo'laklarga bo'lingan chiziqli rang shkalasi, "taxminan teng" (ruxsat etilgan farq).
- **Fizika**: yorug'lik elektromagnit to'lqin sifatida, yorug'lik tezligi, spektr (ko'rinadigan, ultrabinafsha,
  infraqizil), foton, Plank doimiysi, `E = h × f`, yutilish va yutilish chiziqlari, lazer.

Dars oxirida loyiha shunday bo'ladi:

```
Assets/AtomSim/
├── Materials/Photon.mat              (yangi)
├── Runtime/
│   ├── Bohr/BohrAtom2D.cs            (o'zgardi: fotonlar, rang, yutilish)
│   └── Physics/Hydrogen.cs           (o'zgardi: HcEvNm, GapEv, PhotonWavelengthNm, PhotonEnergyEv)
└── Tests/Editor/HydrogenTests.cs     (o'zgardi: 2 ta yangi test, jami 11 ta)
```

Sahnada `Atom` komponentiga ikkita yangi maydon qo'shiladi: **Photon Material** va **Laser Wavelength Nm**.

## Dars qanday tuzilgan

| Qadam | Nima qilamiz | Natija |
|---|---|---|
| 1 | Yorug'lik, foton, `E × λ = 1239.84`; `Hydrogen` ga foton formulalari | Console'da har darajadan yuqoriga chiqish uchun kerak foton; 11 ta yashil test |
| 2 | Sichqoncha: ekrandan sahnaga, foton uchadi | bosgan joydan yadroga qarab oq chiziq uchadi |
| 3 | Fotonni to'lqin qilib chizish, to'lqin uzunligidan rang | foton o'z rangidagi to'lqin bo'lib uchadi |
| 4 | Yutilish va lazer | mos foton elektronni yuqoriga ko'taradi, mos kelmagani o'tib ketadi |

Har qadamdan keyin **Play** ni bosib tekshirasiz. Klaviatura qisqartmalari Windows uchun yozilgan, Mac'dagisi
qavs ichida.

**Boshlanish nuqtasi**: 03-darsning oxiri. `BohrAtom2D` oltita orbitani chizadi, strelkalar bilan `n` o'zgaradi,
elektron yangi orbitaga silliq suzib o'tadi, Console'ga energiya va haqiqiy radius yoziladi, Test Runner'da 7 ta test.

### 03-dars ishingiz haqida

Fayllaringizni ko'rib chiqdim:

- `BohrAtom2D.cs` dars oxiridagi fayl bilan harfma-harf bir xil. `.meta` dagi GUID (`28e8e5b1...`) saqlangan,
  sahnadagi komponent joyida. Ajoyib.
- `HydrogenTests.cs` darsdagidek, 7 ta test. 2-tajribadagi sakkizinchi test qo'shilmagan: u ixtiyoriy edi.
- `Hydrogen.cs` da bitta farq bor: `RydbergEv` va `BohrRadiusNm` **`public static double`** bo'lib qolgan, darsda
  **`public const double`** edi. Hozir hammasi to'g'ri ishlaydi, lekin farq muhim. `static` maydonni istalgan kod
  o'zgartira oladi: biror joyda `Hydrogen.RydbergEv = 0;` deb yozilsa, kod kompilyatsiya bo'ladi va hamma energiyalar
  0 ga aylanadi. Bizning loyihada esa Domain Reload o'chiq (00-dars), shuning uchun `static` maydonga yozilgan qiymat
  Play'dan chiqqandan keyin ham saqlanib qoladi. `const` bo'lsa, kompilyator buni darhol taqiqlaydi:

  ```
  error CS0131: The left-hand side of an assignment must be a variable, property or indexer
  ```

  (Unity'da tekshirdim.) 1-qadamda `Hydrogen.cs` to'liq almashtiriladi, `const` o'z-o'zidan qaytadi. Izohlardagi
  "eneggiya", "orbitanig" xatolari ham ketadi.

**02-darsning 5-qadami (MSAA) haqida.** GitHub'dagi loyihada `PC_RPAsset` ichida hali ham `m_MSAA: 1` (MSAA o'chiq).
Bu darsdagi fotonlar ingichka (0.1 birlik) va to'lqinsimon chiziqlar. Game view kichik bo'lsa, ular uzuq-uzuq
ko'rinadi (02-dars, 5-qadamda o'lchangan). 5-qadamni hali qilmagan bo'lsangiz, shu darsdan oldin qiling va alohida
commit qiling.

## 1-qadam. Yorug'lik va foton

Bu qadamda nazariya ko'p, kod esa kam. Lekin keyingi uchta qadam shu yerdagi sonlarga tayanadi.

### 1.1. To'lqin nima

Arqonning bir uchini qo'lingizga olib, yuqori-pastga silkiting. Arqon bo'ylab "tepaliklar" va "chuqurliklar" yugurib
ketadi. Arqonning o'zi uzoqqa ketmaydi: har bir bo'lagi faqat yuqori-pastga qimirlaydi. Uzoqqa **shakl** yuguradi.
Shuni **to'lqin** deymiz. Dengizdagi to'lqin ham shunday: suv deyarli joyida chayqaladi, to'lqin esa qirg'oqqa yetib
keladi.

To'lqinning uchta asosiy soni bor:

- **To'lqin uzunligi**: ikkita qo'shni tepalik (cho'qqi) orasidagi masofa. Fiziklar uni yunoncha `λ` harfi bilan
  yozadi ("lyambda" deb o'qiladi). Biz uni so'z bilan yozamiz.
- **Chastota**: bir soniyada bir nuqtadan nechta cho'qqi o'tadi. O'lchovi **gers** (Hz): 1 Hz = soniyasiga bitta.
- **Tezlik**: cho'qqi soniyasiga qancha masofani bosib o'tadi.

Uchalasi bitta oddiy qoida bilan bog'langan:

```
tezlik = to'lqin uzunligi × chastota
```

Nega: har soniyada `chastota` ta cho'qqi o'tadi, ular orasidagi masofa `to'lqin uzunligi`. Demak bir soniyada to'lqin
`to'lqin uzunligi × chastota` masofaga siljiydi. Dengizda: cho'qqilar orasi 10 metr va har 5 soniyada bitta cho'qqi
keladi (chastota `1 / 5 = 0.2` Hz). Tezlik `10 × 0.2 = 2` m/s.

**To'lqin va sinus.** To'lqinni bir lahzada "suratga olsak", uning shakli 01-darsdagi sinusning o'zi. Sinus har
`2 × π` radianda takrorlanadi (01-dars, 3.2). To'lqin esa har `to'lqin uzunligi` masofada takrorlanadi. Demak
chiziq bo'ylab `x` masofadagi balandlik:

```
balandlik = A × sin(2 × π × x / to'lqin uzunligi)
```

`A` eng katta balandlik (amplituda). `x` bitta to'lqin uzunligiga o'sganda, sinus ichidagi burchak roppa-rosa
`2 × π` ga o'sadi: bitta to'liq to'lqin. To'lqin uzunligi 1 va `A = 1` bo'lsa:

| `x` | `2 × π × x` | Balandlik |
|---|---|---|
| 0 | 0 | 0 |
| 0.25 | `π / 2` | 1 (cho'qqi) |
| 0.5 | `π` | 0 |
| 0.75 | `3 × π / 2` | −1 (chuqurlik) |
| 1 | `2 × π` | 0 (keyingi to'lqin boshlanadi) |

3-qadamda fotonni aynan shu formula bilan chizamiz.

### 1.2. Yorug'lik to'lqin

03-darsda zaryad atrofidagi boshqa zaryadni uzoqdan tortishini ko'rdik (Kulon qonuni). Zaryad atrofidagi bu
"ta'sir"ni fiziklar **elektr maydoni** deydi. Zaryad tebransa, uning maydoni ham tebranadi va bu tebranish arqondagi
to'lqindek atrofga tarqaladi. Shu **yorug'lik**: elektr va magnit maydonining to'lqini, ya'ni **elektromagnit
to'lqin**. Unga suv ham, havo ham kerak emas: Quyosh nuri bo'shliqdan o'tib keladi.

**Yorug'lik tezligi** `c = 299 792 458` m/s, taxminan `3e8` m/s (03-darsdagi yozuv: `3 × 10⁸`). Quyoshdan Yergacha
nur `1.496e11 / 2.998e8 = 499` soniyada, ya'ni 8 daqiqa 19 soniyada yetib keladi.

**Nanometr.** Yorug'likning to'lqin uzunligi juda kichik, uni **nanometr**da (nm) o'lchaymiz: `1 nm = 1e-9 m`,
millimetrning milliondan biri. Soch tolasining qalinligi taxminan 50 000–100 000 nm.

**Rang = to'lqin uzunligi.** Ko'zimiz faqat taxminan 380 dan 750 nm gacha bo'lgan to'lqinlarni ko'radi, va qaysi
rangni ko'rishimiz to'lqin uzunligiga bog'liq:

| To'lqin uzunligi (nm) | Rang |
|---|---|
| 380–450 | binafsha |
| 450–485 | ko'k |
| 485–500 | havorang (moviy-yashil) |
| 500–565 | yashil |
| 565–590 | sariq |
| 590–625 | to'q sariq |
| 625–750 | qizil |

Chegaralar taxminiy: ranglar bir-biriga asta-sekin o'tadi. Bu butun qator **spektr** deyiladi. Kamalak aynan shu
spektr: tomchi oq yorug'likni to'lqin uzunliklari bo'yicha ajratib beradi.

Spektr ikki tomonga davom etadi, faqat ko'zimiz u yerni ko'rmaydi:

- **Ultrabinafsha** (UB, ultraviolet): 380 nm dan qisqa. Quyoshda terini kuydiradigan nur.
- **Infraqizil** (IQ, infrared): 750 nm dan uzun. Issiq narsalar shunday nur chiqaradi; televizor pulti ham shu nur
  bilan ishlaydi.

**Qizil yorug'likning chastotasi.** 656 nm to'lqin uchun (bu son 1.5-bo'limda vodoroddan chiqadi):

```
chastota = tezlik / to'lqin uzunligi = 2.998e8 / 6.561e-7 = 0.4569e15 = 4.569e14 Hz
```

(Bo'lishda ko'rsatkichlar ayiriladi: `8 − (−7) = 15`. 656.1 nm = `6.561e-7` m.) Soniyasiga 457 trillion tebranish.

### 1.3. Foton: yorug'lik bo'laklari

1900 yilda nemis fizigi **Maks Plank** qizdirilgan jismlar chiqaradigan nurni o'rganib, bir g'alati narsani payqadi:
hisob tajriba bilan faqat energiya **bo'lak-bo'lak** chiqadi deb faraz qilinganda mos keladi. 1905 yilda **Albert
Eynshteyn** buni yorug'likning o'ziga qo'lladi: yorug'lik **foton** degan bo'laklardan iborat va har bir fotonning
energiyasi uning chastotasiga bog'liq (shu ishi uchun u 1921 yilda Nobel mukofotini oldi):

```
fotonning energiyasi = h × chastota
```

`h = 6.626e-34` J × s: **Plank doimiysi**. 03-darsdagi `hbar` shu sonning `2 × π` ga bo'lingani edi:
`6.626e-34 / 6.2832 = 1.0546e-34`. Ikkala darsdagi "kvant"lar bir xil tabiat sonidan keladi.

Chastota o'rniga to'lqin uzunligini qo'yamiz (1.1-bo'lim: `chastota = tezlik / to'lqin uzunligi`):

```
fotonning energiyasi = h × c / to'lqin uzunligi
```

Bu formulada to'lqin uzunligi **maxrajda**. Demak:

- to'lqin qancha **qisqa** bo'lsa, foton shuncha **kuchli**. Ultrabinafsha terini kuydiradi, qizil yorug'lik esa yo'q:
  gap yorug'likning ko'pligida emas, **har bir** fotonning energiyasida;
- to'lqin uzunligi ikki barobar oshsa, energiya ikki barobar kamayadi. Bunday bog'liqlik **teskari proporsional**
  deyiladi.

Qizil foton uchun qo'lda hisoblaymiz:

```
energiya = 6.626e-34 × 4.569e14 = 30.27e-20 = 3.027e-19 J
eV da:     3.027e-19 / 1.602e-19 = 1.89 eV
```

**1.89 eV.** 03-darsning 2-tajribasida `n = 2` dan `n = 3` ga sakrash uchun aynan 1.89 eV kerak bo'lgan edi va
"05-darsda u vodorodning qizil nuri bo'lib chiqadi" degan edik. Mana, u bir dars oldin chiqdi.

Ko'rinadigan yorug'lik fotonlari 1.65 eV (750 nm) dan 3.26 eV (380 nm) gacha. Bu atomdagi energiya farqlari bilan
bir xil o'lchov. Ko'zimiz ham shuning uchun ishlaydi: ko'z hujayralaridagi molekulalar aynan shunday energiyali
fotonni yutadi.

### 1.4. Qulay son: 1239.84

Har safar `h × c` ni joulda hisoblab, keyin eV ga o'tkazish noqulay. Buni bir marta qilib qo'yamiz:

```
h × c = 6.626e-34 × 2.998e8 = 19.865e-26 = 1.9865e-25 J × m
eV ga:  1.9865e-25 / 1.602e-19 = 1.2400e-6 eV × m
nm ga:  1.2400e-6 × 1e9      = 1240.0 eV × nm
```

Aniqroq doimiylar bilan 1239.84 chiqadi. Endi formula juda sodda:

```
energiya (eV) = 1239.84 / to'lqin uzunligi (nm)
to'lqin uzunligi (nm) = 1239.84 / energiya (eV)
```

Ikkalasi bitta qoidaning ikki ko'rinishi: **energiya × to'lqin uzunligi = 1239.84**. Biri ma'lum bo'lsa, ikkinchisi
1239.84 ni unga bo'lish bilan topiladi:

| To'lqin uzunligi (nm) | Hisob | Energiya (eV) |
|---|---|---|
| 656.1 (qizil) | 1239.84 / 656.1 | 1.89 |
| 500 (havorang-yashil) | 1239.84 / 500 | 2.48 |
| 121.5 (ultrabinafsha) | 1239.84 / 121.5 | 10.20 |
| 1875 (infraqizil) | 1239.84 / 1875 | 0.66 |

### 1.5. Vodorod qaysi fotonlarni yutadi

Elektronni `n` dan yuqoriroq `k` darajaga chiqarish uchun foton energiyasi `E(k) − E(n)` ga teng bo'lishi kerak.
03-darsdagi energiyalardan va 1.4-bo'limdagi formuladan:

| Sakrash | Energiya (eV) | To'lqin uzunligi (nm) | Qayerda |
|---|---|---|---|
| 1 → 2 | 10.20 | 121.5 | ultrabinafsha |
| 1 → 3 | 12.09 | 102.5 | ultrabinafsha |
| 1 → 4 | 12.75 | 97.2 | ultrabinafsha |
| 1 → 5 | 13.06 | 94.9 | ultrabinafsha |
| 1 → 6 | 13.23 | 93.7 | ultrabinafsha |
| 2 → 3 | 1.89 | 656.1 | qizil |
| 2 → 4 | 2.55 | 486.0 | havorang |
| 2 → 5 | 2.86 | 433.9 | ko'k-binafsha |
| 2 → 6 | 3.02 | 410.1 | binafsha |
| 3 → 4 | 0.66 | 1874.6 | infraqizil |
| 3 → 5 | 0.97 | 1281.5 | infraqizil |
| 3 → 6 | 1.13 | 1093.5 | infraqizil |
| 4 → 5 | 0.31 | 4050.1 | infraqizil |
| 4 → 6 | 0.47 | 2624.4 | infraqizil |
| 5 → 6 | 0.17 | 7455.8 | infraqizil |

Bitta qatorni qo'lda tekshiramiz, `2 → 4`: `E(4) − E(2) = −0.850 − (−3.401) = 2.551` eV,
`1239.84 / 2.551 = 486.0` nm.

Jadvaldan uchta xulosa:

- `n = 1` dagi (tinch turgan) vodorod faqat **ultrabinafsha** fotonlarni yutadi. Ko'rinadigan yorug'lik undan
  o'tib ketadi: vodorod gazi rangsiz va shaffof.
- `n = 2` dan sakrashlar roppa-rosa **ko'rinadigan** spektrga tushadi: qizil, havorang, ko'k-binafsha, binafsha. Bu
  to'rtta chiziqni 1885 yilda shveytsariyalik o'qituvchi Balmer o'rganib, ularning formulasini topgan (05-dars).
- Yuqori darajalar orasidagi sakrashlar **infraqizil**.

Haqiqiy o'lchov bilan solishtirish: tajribada `2 → 3` chizig'i vakuumda 656.5 nm. 0.05% farq bor, chunki biz protonni
qo'zg'almas deb oldik. Aslida u ham elektron bilan birga ozgina aylanadi.

### 1.6. Kodda

`Hydrogen` ga to'rtta narsa qo'shamiz:

- **`HcEvNm = 1239.841984`**: 1.4-bo'limdagi son, `const`.
- **`GapEv(lower, upper)`**: ikki daraja orasidagi energiya farqi, `EnergyEv(upper) − EnergyEv(lower)`. 03-darsdagi
  testda bu farqni qo'lda hisoblagan edik, endi u kodning uch joyida kerak, shuning uchun funksiya qilamiz.
- **`PhotonWavelengthNm(energyEv)`**: energiyadan to'lqin uzunligi.
- **`PhotonEnergyEv(wavelengthNm)`**: to'lqin uzunligidan energiya.

Oxirgi ikkalasi bir xil ko'rinadi (`HcEvNm / ...`), chunki 1.4-bo'limdagi qoida ikki tomonga bir xil ishlaydi. Lekin
nomlari har xil: kodni o'qiganda qaysi son kirib, qaysi son chiqayotgani darhol ko'rinadi.

`BohrAtom2D` dagi `SetLevel` endi har darajada yuqoriga chiqish uchun qanday foton kerakligini ham yozadi. `if
(m_Level < MaxLevel)`: 6-darajadan yuqorisi bizning modelda yo'q, u yerda bu qatorni yozmaymiz.

Ikkita yangi test:

- `GapPhoton_HasKnownWavelength`: jadvaldagi uchta qatorni (`1 → 2`, `2 → 3`, `2 → 4`) tekshiradi.
- `PhotonEnergy_AndWavelength_AreInverse`: ikkala funksiya bir-birini "bekor qiladi": energiyadan to'lqin uzunligini
  topib, undan yana energiyani topsak, boshlang'ich son chiqishi kerak.

### 1.7. Kod

`Assets/AtomSim/Runtime/Physics/Hydrogen.cs` ni **to'liq** almashtiring:

```csharp
namespace AtomSim.Physics {
    /// <summary>
    /// Vodorod atomining fizik formulalari (03-darsdan boshlab).
    /// Hamma sonlar double: fizikaga float'ning 7 xonasi yetmaydi.
    /// </summary>
    public static class Hydrogen {
        /// <summary>Ridberg energiyasi: n = 1 dagi elektronni atomdan chiqarish uchun kerak energiya, eV.</summary>
        public const double RydbergEv = 13.605693122994;

        /// <summary>Bor radiusi: n = 1 orbitaning haqiqiy radiusi, nanometrda.</summary>
        public const double BohrRadiusNm = 0.0529177;

        /// <summary>Plank doimiysi × yorug'lik tezligi, eV × nm. Foton uchun: energiya × to'lqin uzunligi = shu son.</summary>
        public const double HcEvNm = 1239.841984;

        /// <summary>n-orbitadagi elektronning to'liq energiyasi, eV. Manfiy: elektron atomga bog'langan.</summary>
        public static double EnergyEv(int n) => -RydbergEv / (n * n);

        /// <summary>n-orbitaning haqiqiy radiusi, nanometrda: n × n × Bor radiusi.</summary>
        public static double OrbitRadiusNm(int n) => BohrRadiusNm * n * n;

        /// <summary>Pastki va yuqori daraja orasidagi energiya farqi, eV. Doim musbat.</summary>
        public static double GapEv(int lower, int upper) => EnergyEv(upper) - EnergyEv(lower);

        /// <summary>Energiyasi energyEv bo'lgan fotonning to'lqin uzunligi, nm.</summary>
        public static double PhotonWavelengthNm(double energyEv) => HcEvNm / energyEv;

        /// <summary>To'lqin uzunligi wavelengthNm bo'lgan fotonning energiyasi, eV.</summary>
        public static double PhotonEnergyEv(double wavelengthNm) => HcEvNm / wavelengthNm;
    }
}
```

`BohrAtom2D.cs` dagi `SetLevel` ning oxiri:

```diff
             Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");
+
+            if (m_Level < MaxLevel) {
+                double gap = Hydrogen.GapEv(m_Level, m_Level + 1);
+                double wavelength = Hydrogen.PhotonWavelengthNm(gap);
+                Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
+            }
         }
```

`HydrogenTests.cs` ning oxiriga ikkita test:

```diff
             Assert.That(Hydrogen.OrbitRadiusNm(3) / Hydrogen.OrbitRadiusNm(1), Is.EqualTo(9.0).Within(1e-9));
         }
+
+        [TestCase(1, 2, 121.5)]
+        [TestCase(2, 3, 656.1)]
+        [TestCase(2, 4, 486.0)]
+        public void GapPhoton_HasKnownWavelength(int lower, int upper, double expectedNm) {
+            double energy = Hydrogen.GapEv(lower, upper);
+            Assert.That(Hydrogen.PhotonWavelengthNm(energy), Is.EqualTo(expectedNm).Within(0.1));
+        }
+
+        [Test]
+        public void PhotonEnergy_AndWavelength_AreInverse() {
+            Assert.That(Hydrogen.PhotonEnergyEv(Hydrogen.HcEvNm), Is.EqualTo(1.0).Within(1e-9));
+            double nm = Hydrogen.PhotonWavelengthNm(2.5);
+            Assert.That(Hydrogen.PhotonEnergyEv(nm), Is.EqualTo(2.5).Within(1e-9));
+        }
     }
 }
```

`PhotonEnergyEv(Hydrogen.HcEvNm)`: to'lqin uzunligi 1239.84 nm bo'lsa, energiya `1239.84 / 1239.84 = 1` eV.

### 1.8. Amal

1. Rider'da `Hydrogen.cs` ni oching, hammasini belgilang (**Ctrl+A**, Mac: **Cmd+A**) va 1.7-bo'limdagi matn bilan
   almashtiring. Saqlang.
2. `BohrAtom2D.cs` va `HydrogenTests.cs` ga o'zgarishlarni kiriting, saqlang.
3. Unity'ga qayting, kompilyatsiya tugashini kuting. Console'da qizil xato bo'lmasligi kerak.

### 1.9. Ishga tushirib ko'ring

- **Play**. Console'da:

  ```
  Orbita: n = 1, E = -13.61 eV, haqiqiy radius = 0.053 nm
  n = 2 ga chiqish uchun foton: 10.20 eV, 121.5 nm
  ```

- Yuqori strelkani besh marta bosing. Har darajada yangi juftlik: `n = 3` uchun `1.89 eV, 656.1 nm`, `n = 4` uchun
  `0.66 eV, 1874.6 nm`, `n = 5` uchun `0.31 eV, 4050.1 nm`, `n = 6` uchun `0.17 eV, 7455.8 nm`. `n = 6` da ikkinchi
  qator chiqmaydi.
- **Window → General → Test Runner → EditMode → Run All**: 11 ta yashil (7 ta eski, 3 ta `TestCase` va 1 ta yangi
  test).

Unity'da tekshirdim: 0 xato, 0 ogohlantirish, 11 ta test o'tdi, Console qatorlari yuqoridagidek.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// </summary>
    public sealed class BohrAtom2D : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
            m_VisualRadius = RadiusOf(m_Level);
        }

        void Update() {
            HandleKeyboard();

            float dt = Time.deltaTime;
            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * dt;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;
        }

        float RadiusOf(int level) => level * m_LevelSpacing;

        void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");

            if (m_Level < MaxLevel) {
                double gap = Hydrogen.GapEv(m_Level, m_Level + 1);
                double wavelength = Hydrogen.PhotonWavelengthNm(gap);
                Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
            }
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = RadiusOf(level);
            float step = 2f * Mathf.PI / OrbitPoints;
            line.positionCount = OrbitPoints;
            for (int i = 0; i < OrbitPoints; i++) {
                float angle = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
            return line;
        }

        void UpdateOrbitColors() {
            for (int i = 0; i < MaxLevel; i++) {
                bool isCurrent = i + 1 == m_Level;
                Color color = isCurrent ? m_CurrentOrbitColor : m_OrbitColor;
                LineRenderer line = m_Orbits[i];
                line.startColor = color;
                line.endColor = color;
                line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
            }
        }
    }
}
```

</details>

## 2-qadam. Sichqoncha bilan foton otamiz

Endi foton uchiramiz: Game view'da bosgan joyingizdan yadroga qarab. Buning uchun uchta savolga javob kerak:
ekrandagi nuqta sahnaning qayeriga to'g'ri keladi, foton qaysi yo'nalishda uchadi, va bir nechta fotonni qanday
saqlaymiz.

### 2.1. Ekran koordinatalari

Ekrandagi har bir nuqta **piksel**larda o'lchanadi. Input System'da boshlanish nuqtasi `(0, 0)` ekranning **pastki
chap** burchagida, `x` o'ngga, `y` yuqoriga o'sadi. 1920 × 1080 o'lchamli Game view'da:

| Joy | Piksel |
|---|---|
| pastki chap burchak | (0, 0) |
| markaz | (960, 540) |
| yuqori chet o'rtasi | (960, 1080) |
| yuqori o'ng burchak | (1920, 1080) |

Sichqonchaning joyi: `Mouse.current.position.ReadValue()`. Bu 01-darsdagi `Keyboard.current` ning juftligi.
Tugma: `mouse.leftButton.wasPressedThisFrame`, xuddi `upArrowKey.wasPressedThisFrame` kabi.

Sizning Game view'ingiz o'lchami boshqa bo'lishi mumkin. Bundan qo'rqmang: quyidagi hisob har qanday o'lcham uchun
ishlaydi, faqat oraliq sonlar boshqacha bo'ladi.

### 2.2. Ekrandan sahnaga: nur

Ekrandagi bitta piksel sahnadagi bitta nuqta emas. 01-darsdagi kamerani eslang (5.4-bo'lim): kamera bitta nuqtadan
qaraydi va har bir piksel kameradan uzoqqa ketadigan **bitta chiziq** bo'ylab ko'rinadigan narsani ko'rsatadi. Bu
chiziqni **nur** (ray) deymiz. Unda ikkita narsa bor:

- **boshlanish nuqtasi** (origin);
- **yo'nalish** (direction): uzunligi 1 bo'lgan vektor.

Nur ustidagi istalgan nuqta:

```
nuqta = boshlanish + yo'nalish × t
```

`t` "boshlanishdan qancha uzoqda". `t = 0` da boshlanish nuqtasining o'zi, `t = 10` da undan 10 birlik narida.

**Qo'lda hisoblaymiz.** Kameramiz `(0, 0, -55)` da, `+z` tomonga qaraydi, ko'rish burchagi 60°. Game view'ning yuqori
chetidagi o'rta pikselni olamiz. Bu piksel kamera o'qidan roppa-rosa `60 / 2 = 30°` yuqoriga qaraydi. Uzunligi 1
bo'lgan va 30° yuqoriga qaragan vektorni 01-darsdagi birlik aylanadan olamiz (3.2-bo'lim). Faqat bu safar aylana yon
tomondan ko'rinadigan `z`–`y` tekisligida yotadi: `cos` oldinga (`z` ga), `sin` yuqoriga (`y` ga):

```
yo'nalish = (0, sin 30°, cos 30°) = (0, 0.5, 0.866)
```

Atomimiz `z = 0` tekislikda. Nurning `z` qismi `−55 + 0.866 × t`. Uni 0 ga tenglaymiz va `t` ni topamiz:

```
−55 + 0.866 × t = 0
0.866 × t = 55
t = 55 / 0.866 = 63.5
```

Shu `t` dagi `y`: `0 + 0.5 × 63.5 = 31.75`. Demak ekranning yuqori cheti atom tekisligida `y = 31.75` da. 02-darsda
"kamera 55 da 63.5 birlik balandlikni ko'radi" degan edik: yarmi 31.75. Mos keldi.

Umumiy qoida: tekislik `z = tekislik_z` da bo'lsa,

```
t = (tekislik_z − boshlanish.z) / yo'nalish.z
nuqta = boshlanish + yo'nalish × t
```

**Unity nima qiladi.** `Camera.main.ScreenPointToRay(piksel)` pikseldan nurni o'zi hisoblaydi (kameraning ko'rish
burchagi va ekran o'lchami bilan, 01-darsdagi hisob). Nurning boshlanish nuqtasini Unity kameraning o'zida emas,
kameradan 0.3 birlik oldinda (Camera'dagi **Near** tekisligida) oladi. Nur baribir o'sha chiziq, demak tekislik
bilan kesishish nuqtasi ham o'sha. Unity'da o'lchadim: yuqori chet o'rtasi uchun boshlanish `(0, 0.173, -54.7)`,
yo'nalish `(0, 0.5, 0.866)`, `t = 63.16`, nuqta `(0, 31.75, 0)`.

**Yana bir nuqta.** 1080 piksel balandlikda 63.5 birlik ko'rinadi, ya'ni 1 birlik = `1080 / 63.5 = 17` piksel.
`(1500, 900)` pikselda bosilsa: markazdan `1500 − 960 = 540` piksel o'ngda va `900 − 540 = 360` piksel yuqorida, ya'ni
`540 / 17 = 31.76` va `360 / 17 = 21.18` birlik. Unity `(31.75, 21.17)` berdi.

**`transform.InverseTransformPoint(nuqta)`**: dunyo koordinatasini `Atom` ning lokal koordinatasiga o'tkazadi
(01-darsdagi ota-bola koordinatalari). `Atom` markazda turgani uchun sonlar o'zgarmaydi. Lekin `Atom` ni surib
qo'ysangiz ham, foton baribir to'g'ri joydan chiqadi.

Natija `Vector3`, biz uni `Vector2` ga beramiz: Unity `z` ni tashlab, `x` va `y` ni qoldiradi. Atom tekisligida `z`
baribir 0.

### 2.3. Yo'nalish: vektorni normallashtirish

Foton bosilgan nuqtadan (`from`) yadroga, ya'ni `(0, 0)` ga uchadi. "Qayerdan qayerga" vektori: `(0, 0) − from =
−from`. `from = (31.75, 21.17)` bo'lsa, `−from = (−31.75, −21.17)`.

Lekin bu vektorning uzunligi bosilgan joyga bog'liq. Pifagor bo'yicha (01-dars):

```
uzunlik = √(31.75 × 31.75 + 21.17 × 21.17) = √(1008.1 + 448.2) = √1456.3 = 38.16
```

Fotonni har kadrda `yo'nalish × tezlik × dt` ga suramiz (01-darsdagi `deltaTime`). Yo'nalishning uzunligi 38 bo'lsa,
foton 38 barobar tez uchadi. Bizga esa hamma foton bir xil tezlikda uchishi kerak. Shuning uchun vektorni o'z
uzunligiga bo'lamiz:

```
(−31.75 / 38.16, −21.17 / 38.16) = (−0.832, −0.555)
```

Tekshiramiz: `0.832 × 0.832 + 0.555 × 0.555 = 0.692 + 0.308 = 1.000`. Uzunligi 1. Bu amal **normallashtirish**
deyiladi, natija **birlik vektor**. Yo'nalishi o'sha, uzunligi 1. Unity'da `from.normalized`, uzunligi esa
`from.magnitude`.

Tezlik soniyasiga 20 birlik. 60 Hz monitorda bir kadrda foton `20 / 60 = 0.333` birlik suriladi. `(31.75, 21.17)` dan
bosilgan foton 1-orbitaga (radius 4) `(38.16 − 4) / 20 = 1.7` soniyada yetadi.

**Yadroning ustiga bosilsa.** `from` deyarli `(0, 0)` bo'lsa, uning uzunligi deyarli 0, va "yadroga qarab" yo'nalish
yo'q. Shuning uchun `from.magnitude < 1` bo'lsa, bosishga e'tibor bermaymiz.

### 2.4. Foton kodda: ichki `class`

Har bir fotonning o'z ma'lumotlari bor: qayerda turibdi, qayoqqa uchyapti, energiyasi qancha, uni chizadigan
`LineRenderer`. Bularni bitta "quti"ga yig'amiz:

```csharp
sealed class Photon {
    public LineRenderer Line;
    public Vector2 Position;
    public Vector2 Direction;
    public double EnergyEv;
    public bool Alive;
}
```

- **`class`** obyektning qolipi: qanday maydonlari borligini aytadi. `new Photon()` shu qolipdan yangi obyekt
  yaratadi. `MonoBehaviour` emas: bu shunchaki ma'lumot qutisi, uni GameObject'ga qo'shmaymiz.
- U `BohrAtom2D` ning **ichida** yoziladi: faqat `BohrAtom2D` unga muhtoj. `public` maydonlarni `BohrAtom2D` ko'radi,
  tashqaridagi boshqa classlar esa `Photon` ning o'zini ko'rmaydi.
- Ochiq (`public`) maydonlar Unity uslubida katta harf bilan boshlanadi (`Position`), yopiq maydonlardagi `m_` yo'q.
- **`Alive`**: foton hozir uchyaptimi (`true`) yoki bo'shmi (`false`). 2.6-bo'limda kerak.

**Havola.** `Photon photon = new Photon();` dan keyin `photon` o'zgaruvchisida obyektning o'zi emas, unga **havola**
(reference) turadi: "obyekt ana u yerda" degan manzil. Ikkita o'zgaruvchi bitta obyektga ishora qilishi mumkin va
biri orqali o'zgartirsangiz, ikkinchisi ham o'zgarganini ko'radi. Pastda ro'yxatdagi fotonni `foreach` orqali
o'zgartiramiz va bu ro'yxatdagi o'sha fotonning o'zini o'zgartiradi.

### 2.5. `List` va `foreach`

02-darsda orbitalarni massivda saqladik: `new LineRenderer[MaxLevel]`, o'lchami boshidan ma'lum, 6 ta. Fotonlar
soni esa oldindan noma'lum: siz qancha bossangiz, shuncha. Buning uchun **`List`** (ro'yxat) bor: u kerak bo'lganda
o'zi kattalashadi.

```csharp
readonly List<Photon> m_Photons = new List<Photon>();
```

- `List<Photon>`: ichida `Photon` lar turadigan ro'yxat. Burchak qavs ichida elementning turi.
- `m_Photons.Add(photon)`: oxiriga qo'shadi. `m_Photons.Count`: nechta element bor.
- Faylning boshiga `using System.Collections.Generic;` kerak: `List` shu namespace'da.

Ro'yxatni aylanib chiqish uchun **`foreach`**:

```csharp
foreach (Photon photon in m_Photons) {
    // har bir foton uchun bir marta
}
```

02-darsdagi `for` ham shu ishni qilardi (`for (int i = 0; i < m_Photons.Count; i++)`), lekin `foreach` da sanagich
yo'q: "har biri uchun" degani. Ichida:

- **`continue`**: shu elementni tashlab, keyingisiga o't;
- **`break`**: siklni butunlay to'xtat.

### 2.6. Chiziqni bir marta chizamiz, GameObject'ni suramiz

Har bir foton o'z GameObject'ida, o'z `LineRenderer` i bilan, `Atom` ning bolasi sifatida yaratiladi
(02-darsdagi `CreateOrbit` kabi). `useWorldSpace = false`: chiziq nuqtalari o'z GameObject'ining **lokal**
koordinatasida. Buning qulayligi bor:

- Foton uchayotganda uning **shakli** o'zgarmaydi: yo'nalishi bir xil, uzunligi bir xil. Shuning uchun chiziq
  nuqtalarini foton tug'ilganda **bir marta** hisoblaymiz: `(0, 0)` fotonning boshi.
- Har kadrda faqat GameObject'ning joyini (`transform.localPosition`) o'zgartiramiz. Chiziq u bilan birga siljiydi,
  01-darsda `Electron` `Atom` bilan birga siljigani kabi.

Bu qadamda foton oddiy to'g'ri chiziq: boshi `(0, 0)`, dumi `−Direction × 5`, ya'ni yadrodan uzoqroqda, 5 birlik
orqada. 3-qadamda uni to'lqinga aylantiramiz.

### 2.7. Obyektlarni qayta ishlatish (pooling)

Foton ekrandan chiqib ketgach, uni nima qilamiz? Eng oddiy yo'l: `Destroy` qilish va keyingi bosishda yangisini
yaratish. Ishlaydi, lekin har gal Unity yangi GameObject, yangi `LineRenderer` yaratadi, keyin ularni o'chiradi va
xotirani tozalaydi. O'yinlarda tez-tez paydo bo'ladigan narsalar (o'q, uchqun, foton) uchun boshqacha qilinadi:

- foton "o'lganda" uni o'chirmaymiz, faqat yashiramiz: `gameObject.SetActive(false)` va `Alive = false`;
- yangi foton kerak bo'lsa, avval ro'yxatdan `Alive == false` bo'lgan bo'sh fotonni qidiramiz. Topilsa, uni qayta
  ishlatamiz; topilmasa, yangisini yaratib, ro'yxatga qo'shamiz.

Bu **pooling** ("hovuz") deyiladi: obyektlar hovuzda kutib turadi va kerak bo'lganda qaytadan ishga tushadi. Bizning
bir nechta fotonimiz uchun tezlikdagi farq sezilmaydi, lekin bu foydali odat va uni Hierarchy'da ko'rish mumkin:
qancha bosmang, `Photon 1`, `Photon 2`, ... soni faqat **bir vaqtda** uchayotgan fotonlar sonicha o'sadi.

**Foton qachon o'ladi.** Yadrodan 100 birlikdan uzoqlashganda. Nega 100: 16:9 ekranning burchagi markazdan
`√(56.4 × 56.4 + 31.75 × 31.75) = 64.8` birlikda (56.4 = `31.75 × 16 / 9`). 100 undan ancha uzoq, ya'ni foton ekrandan
to'liq chiqib ketgandan keyin yashiriladi.

**`n = 6` da.** Chap tugma "elektronni bitta yuqoriga chiqaradigan" fotonni otadi: `GapEv(m_Level, m_Level + 1)`.
`n = 6` dan yuqori daraja bizning modelda yo'q, u yerda foton otmaymiz va Console'ga shuni yozamiz.

### 2.8. Kod

O'zgarishlar ko'p, ularni tartib bilan kiritamiz. Oxirida to'liq fayl bor.

Faylning boshi:

```diff
+using System.Collections.Generic;
 using AtomSim.Physics;
 using UnityEngine;
 using UnityEngine.InputSystem;
```

Izoh, doimiylar va yangi maydon:

```diff
     /// haqiqiy radius esa n × n ga o'sadi (03-dars).
+    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi (04-dars).
     /// </summary>
     public sealed class BohrAtom2D : MonoBehaviour {
         const int MaxLevel = 6;
         const int OrbitPoints = 160;
+        const float PhotonSpeed = 20f;
+        const float PhotonLength = 5f;
+        const float PhotonMaxDistance = 100f;
 
         [SerializeField] Transform m_Electron;
         [SerializeField] Material m_LineMaterial;
+        [SerializeField] Material m_PhotonMaterial;
         [SerializeField] float m_LevelSpacing = 4f;
```

`Photon` class'i va ro'yxat:

```diff
         [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);
 
+        sealed class Photon {
+            public LineRenderer Line;
+            public Vector2 Position;
+            public Vector2 Direction;
+            public double EnergyEv;
+            public bool Alive;
+        }
+
         readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
+        readonly List<Photon> m_Photons = new List<Photon>();
         int m_Level = 1;
```

`Update` ning boshi va oxiri:

```diff
         void Update() {
             HandleKeyboard();
+            HandleMouse();
 
             float dt = Time.deltaTime;
```

```diff
             m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;
+
+            UpdatePhotons(dt);
         }
```

`HandleKeyboard` dan keyin ikkita yangi funksiya:

```diff
             if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
         }
 
+        void HandleMouse() {
+            Mouse mouse = Mouse.current;
+            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
+
+            Vector2 from = ScreenToAtomPlane(mouse.position.ReadValue());
+            if (from.magnitude < 1f) return; // yadroning ustiga bosildi: qayoqqa uchishni bilmaymiz
+
+            if (m_Level == MaxLevel) {
+                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
+                return;
+            }
+            SpawnPhoton(from, Hydrogen.GapEv(m_Level, m_Level + 1));
+        }
+
+        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
+            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
+            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
+            Vector3 world = ray.origin + ray.direction * t;
+            return transform.InverseTransformPoint(world);
+        }
+
         void SetLevel(int level) {
```

Class'ning eng oxiriga, `UpdateOrbitColors` dan keyin, to'rtta funksiya:

```diff
                 line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
             }
         }
+
+        void SpawnPhoton(Vector2 from, double energyEv) {
+            Photon photon = null;
+            foreach (Photon candidate in m_Photons) {
+                if (!candidate.Alive) {
+                    photon = candidate;
+                    break;
+                }
+            }
+            if (photon == null) {
+                photon = new Photon();
+                photon.Line = CreatePhotonLine(m_Photons.Count + 1);
+                m_Photons.Add(photon);
+            }
+
+            photon.Position = from;
+            photon.Direction = -from.normalized;
+            photon.EnergyEv = energyEv;
+            photon.Alive = true;
+            photon.Line.transform.localPosition = from;
+            photon.Line.gameObject.SetActive(true);
+            DrawPhoton(photon);
+
+            double wavelength = Hydrogen.PhotonWavelengthNm(energyEv);
+            Debug.Log($"Foton: {energyEv:F2} eV, {wavelength:F1} nm");
+        }
+
+        void UpdatePhotons(float dt) {
+            foreach (Photon photon in m_Photons) {
+                if (!photon.Alive) continue;
+
+                photon.Position += photon.Direction * (PhotonSpeed * dt);
+                photon.Line.transform.localPosition = photon.Position;
+
+                if (photon.Position.magnitude > PhotonMaxDistance) {
+                    photon.Alive = false;
+                    photon.Line.gameObject.SetActive(false);
+                }
+            }
+        }
+
+        void DrawPhoton(Photon photon) {
+            LineRenderer line = photon.Line;
+            line.positionCount = 2;
+            line.SetPosition(0, Vector3.zero);
+            line.SetPosition(1, -photon.Direction * PhotonLength);
+        }
+
+        LineRenderer CreatePhotonLine(int number) {
+            GameObject photon = new GameObject($"Photon {number}");
+            photon.transform.SetParent(transform, false);
+
+            LineRenderer line = photon.AddComponent<LineRenderer>();
+            line.sharedMaterial = m_PhotonMaterial;
+            line.useWorldSpace = false;
+            line.widthMultiplier = 0.1f;
+            return line;
+        }
     }
 }
```

Qatorma-qator:

- **`if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;`**: `||` "yoki", `!` "emas". "Sichqoncha
  yo'q **yoki** tugma shu kadrda bosilmagan bo'lsa, chiqib ket". `||` chap tomoni `true` bo'lsa, o'ng tomonini
  tekshirmaydi ham: `mouse` `null` bo'lganda `mouse.leftButton` ga murojaat qilinmaydi.
- **`ScreenToAtomPlane`**: 2.2-bo'limdagi formula. `transform.position.z` `Atom` tekisligining `z` i (bizda 0).
- **`Photon photon = null;`**: `null` "hech narsa", hali foton topilmadi. `foreach` birinchi bo'sh fotonni topsa,
  `photon` ga yozadi va `break` bilan to'xtaydi. Hech biri bo'sh bo'lmasa, `photon` `null` bo'lib qoladi va yangisi
  yaratiladi. Bu 2.7-bo'limdagi pooling.
- **`CreatePhotonLine(m_Photons.Count + 1)`**: yangi fotonning raqami: ro'yxatda 2 ta bo'lsa, `Photon 3`.
- **`photon.Direction = -from.normalized;`**: 2.3-bo'limdagi birlik vektor, yadroga qarab.
- **`photon.Line.gameObject.SetActive(true)`**: qayta ishlatilayotgan foton avval yashirilgan bo'lishi mumkin.
- **`photon.Position += photon.Direction * (PhotonSpeed * dt);`**: `a += b` bu `a = a + b` ning qisqasi. Qavs ichida
  avval ikki son ko'paytiriladi, keyin vektor ularning ko'paytmasiga.
- **`line.SetPosition(1, -photon.Direction * PhotonLength)`**: `Vector2` beryapmiz, `SetPosition` esa `Vector3`
  kutadi. Unity `Vector2` ni `z = 0` bilan `Vector3` ga o'zi aylantiradi.
- **`Debug.Log($"Foton: ...")`**: har bir fotonning energiyasi va to'lqin uzunligi Console'da.

### 2.9. Amal

1. **Fotonning materiali.** Project oynasida `Assets/AtomSim/Materials/OrbitLine` ni tanlang va **Ctrl+D** (Mac:
   **Cmd+D**) bosing: nusxasi paydo bo'ladi (nomi `OrbitLine 1` ga o'xshash). Uni **F2** (Mac: **Return**) bilan
   `Photon` deb qayta nomlang. Inspector'da shader o'sha `AtomSim/AdditiveLine`, **Intensity** ni `3` qiling: foton
   orbitalardan yorqinroq porlasin (02-darsdagi HDR va Bloom).
2. `BohrAtom2D.cs` ga 2.8-bo'limdagi o'zgarishlarni kiriting va saqlang. Unity'ga qayting, xato bo'lmasligi kerak.
3. Hierarchy'da `Atom` ni tanlang. **Bohr Atom 2D** komponentida yangi **Photon Material** maydoni paydo bo'ldi.
   `Photon` materialini Project oynasidan shu maydonga sudrab tashlang.
4. Sahnani saqlang: **Ctrl+S** (Mac: **Cmd+S**).

### 2.10. Ishga tushirib ko'ring

- **Play**. Game view'ning istalgan joyiga sichqonchaning chap tugmasi bilan bosing. Bosgan joyingizdan yadroga
  qarab yorqin oq chiziq uchadi, yadro ustidan o'tib, narigi tomondan ekrandan chiqib ketadi. Console'da
  `Foton: 10.20 eV, 121.5 nm`. Elektron hozircha fotonga e'tibor bermaydi: buni 4-qadamda qilamiz.
- Hierarchy'da `Atom` ni oching: `Orbit n=1` ... `Orbit n=6` dan keyin `Photon 1` paydo bo'ldi.
- Tez-tez uch marta turli joylarga bosing: `Photon 2`, `Photon 3` qo'shiladi. 7–8 soniya kuting: hammasi
  ekrandan chiqib, Hierarchy'da xira (nofaol) bo'lib qoladi. Yana bosing: yangi `Photon 4` yaratilmaydi, `Photon 1`
  qaytadan ishga tushadi.
- Yadroning o'ziga bosing: hech narsa bo'lmaydi.
- Yuqori strelka bilan `n = 2` ga chiqib bosing: Console'da `Foton: 1.89 eV, 656.1 nm`. `n = 6` da: `n = 6: bizning
  modelda undan yuqori daraja yo'q`.

Agar birinchi bosish hech narsa qilmasa, Game view endigina fokus olgan bo'lishi mumkin: yana bir marta bosing.
Agar foton bosgan joyingizdan emas, boshqa joydan chiqsa, menga yozing: Mac'ning Retina ekranida buni tekshira
olmadim.

Unity'da tekshirdim (Game view o'rniga 1920 × 1080 tasvirga render qilib, sichqonchani kod bilan bosib): 0 xato,
0 ogohlantirish. `(1500, 900)` pikseldagi bosish fotonni `(31.75, 21.17)` dan boshladi, 0.5 soniyada u roppa-rosa
10 birlik yurdi, uchta bosishdan keyin `Photon 1..3` yaratildi, hammasi 100 birlikdan uzoqlashgach yashirildi va
keyingi bosish `Photon 1` ni qayta ishlatdi. Markazga bosish hech narsa qilmadi.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi (04-dars).
    /// </summary>
    public sealed class BohrAtom2D : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;
        const float PhotonSpeed = 20f;
        const float PhotonLength = 5f;
        const float PhotonMaxDistance = 100f;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] Material m_PhotonMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        sealed class Photon {
            public LineRenderer Line;
            public Vector2 Position;
            public Vector2 Direction;
            public double EnergyEv;
            public bool Alive;
        }

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        readonly List<Photon> m_Photons = new List<Photon>();
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
            m_VisualRadius = RadiusOf(m_Level);
        }

        void Update() {
            HandleKeyboard();
            HandleMouse();

            float dt = Time.deltaTime;
            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * dt;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;

            UpdatePhotons(dt);
        }

        float RadiusOf(int level) => level * m_LevelSpacing;

        void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void HandleMouse() {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

            Vector2 from = ScreenToAtomPlane(mouse.position.ReadValue());
            if (from.magnitude < 1f) return; // yadroning ustiga bosildi: qayoqqa uchishni bilmaymiz

            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, Hydrogen.GapEv(m_Level, m_Level + 1));
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");

            if (m_Level < MaxLevel) {
                double gap = Hydrogen.GapEv(m_Level, m_Level + 1);
                double wavelength = Hydrogen.PhotonWavelengthNm(gap);
                Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
            }
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = RadiusOf(level);
            float step = 2f * Mathf.PI / OrbitPoints;
            line.positionCount = OrbitPoints;
            for (int i = 0; i < OrbitPoints; i++) {
                float angle = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
            return line;
        }

        void UpdateOrbitColors() {
            for (int i = 0; i < MaxLevel; i++) {
                bool isCurrent = i + 1 == m_Level;
                Color color = isCurrent ? m_CurrentOrbitColor : m_OrbitColor;
                LineRenderer line = m_Orbits[i];
                line.startColor = color;
                line.endColor = color;
                line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
            }
        }

        void SpawnPhoton(Vector2 from, double energyEv) {
            Photon photon = null;
            foreach (Photon candidate in m_Photons) {
                if (!candidate.Alive) {
                    photon = candidate;
                    break;
                }
            }
            if (photon == null) {
                photon = new Photon();
                photon.Line = CreatePhotonLine(m_Photons.Count + 1);
                m_Photons.Add(photon);
            }

            photon.Position = from;
            photon.Direction = -from.normalized;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Line.transform.localPosition = from;
            photon.Line.gameObject.SetActive(true);
            DrawPhoton(photon);

            double wavelength = Hydrogen.PhotonWavelengthNm(energyEv);
            Debug.Log($"Foton: {energyEv:F2} eV, {wavelength:F1} nm");
        }

        void UpdatePhotons(float dt) {
            foreach (Photon photon in m_Photons) {
                if (!photon.Alive) continue;

                photon.Position += photon.Direction * (PhotonSpeed * dt);
                photon.Line.transform.localPosition = photon.Position;

                if (photon.Position.magnitude > PhotonMaxDistance) {
                    photon.Alive = false;
                    photon.Line.gameObject.SetActive(false);
                }
            }
        }

        void DrawPhoton(Photon photon) {
            LineRenderer line = photon.Line;
            line.positionCount = 2;
            line.SetPosition(0, Vector3.zero);
            line.SetPosition(1, -photon.Direction * PhotonLength);
        }

        LineRenderer CreatePhotonLine(int number) {
            GameObject photon = new GameObject($"Photon {number}");
            photon.transform.SetParent(transform, false);

            LineRenderer line = photon.AddComponent<LineRenderer>();
            line.sharedMaterial = m_PhotonMaterial;
            line.useWorldSpace = false;
            line.widthMultiplier = 0.1f;
            return line;
        }
    }
}
```

</details>

## 3-qadam. Fotonni to'lqin qilib chizamiz

### 3.1. To'lqin paketi

Foton yorug'likning bir bo'lagi. Uni cheksiz uzun to'lqin emas, **qisqa to'lqin bo'lagi** qilib chizamiz: o'rtasida
eng baland, ikki uchida nolga tushadigan to'lqin. Bu **to'lqin paketi** deyiladi.

Bir halol eslatma. Haqiqiy 656 nm li to'lqin vodorod atomidan (0.1–0.2 nm) bir necha ming barobar katta: butun atom
to'lqinning bitta tebranishi ichida qoladi. Bizning chizma ham, 03-darsdagi orbitalar kabi, belgi: fotonning qaysi
yo'nalishda uchayotganini, to'lqin uzunligi qisqa yoki uzunligini va rangini ko'rsatadi, haqiqiy o'lchamini emas.

Paket ikki narsaning ko'paytmasi:

```
yon tomonga siljish = 0.45 × o'rov × to'lqin
```

- **to'lqin** = `sin(2 × π × s / chizmadagi to'lqin uzunligi)`: 1.1-bo'limdagi formula. `s` fotonning boshidan
  dumigacha bo'lgan masofa, 0 dan 5 gacha.
- **o'rov** (envelope) = `sin(π × s / 5)`: to'lqinni o'rab turgan "do'nglik". Bu sinusning faqat **yarmi**:

  | `s` | `π × s / 5` | O'rov |
  |---|---|---|
  | 0 (boshi) | 0 | 0 |
  | 1.25 | `π / 4` | 0.71 |
  | 2.5 (o'rtasi) | `π / 2` | 1 |
  | 3.75 | `3 × π / 4` | 0.71 |
  | 5 (dumi) | `π` | 0 |

  Ko'paytirilgandan keyin to'lqin o'rtada to'liq balandlikda, uchlarida esa yo'qolib boradi.
- **0.45**: eng katta siljish (amplituda), birlikda.

**Chiziq nuqtalari.** Fotonni 100 ta nuqtadan chizamiz. `i`-nuqtaning boshdan masofasi:

```
s = 5 × i / 99
```

`i = 0` da 0, `i = 99` da 5, oraliqda bir xil qadam bilan (`5 / 99 = 0.0505`). Kodda bu `PhotonLength * i /
(PhotonPoints - 1)`. Tartib muhim: avval `float` son (`PhotonLength`) `i` ga ko'paytiriladi, natija `float`, keyin
bo'linadi. `i / (PhotonPoints - 1)` deb boshlasak, ikkala son ham `int` bo'lardi va 03-darsdagi butun sonlarni bo'lish
tuzog'iga tushardik: `i < 99` da hammasi 0 (dars oxiridagi jadvalda o'lchangan).

### 3.2. Yon tomonga: vektorni 90° ga burish

Nuqta fotonning yo'nalishi bo'ylab orqaga (`s` masofaga) va **yon tomonga** (siljish masofasiga) suriladi. Orqaga
yo'nalish oddiy: `back = −Direction`. Yon tomon esa yo'nalishga **perpendikulyar** (90° burchak ostida) vektor.

01-darsda birlik aylanadagi nuqta `(cos a, sin a)` edi. Uni chorak aylanaga (90°) bursak, burchak `a + 90°` bo'ladi.
Aylanada chorak burilish `x` va `y` ning o'rnini almashtiradi va birining ishorasini teskari qiladi:

```
(x, y) ni 90° ga burish = (−y, x)
```

Misollar bilan tekshiramiz:

| Yo'nalish | `(−y, x)` | To'g'rimi |
|---|---|---|
| `(1, 0)` o'ngga | `(0, 1)` yuqoriga | ha, soat miliga teskari chorak burilish |
| `(0, 1)` yuqoriga | `(−1, 0)` chapga | ha |
| `(−0.832, −0.555)` bizning foton | `(0.555, −0.832)` | uzunligi `0.308 + 0.692 = 1`, yo'nalish bilan 90° |

Kodda: `side = new Vector2(-photon.Direction.y, photon.Direction.x)`.

**Bitta nuqtani qo'lda hisoblaymiz.** Foton o'ngga uchyapti: `Direction = (1, 0)`, `back = (−1, 0)`, `side = (0, 1)`.
Chizmadagi to'lqin uzunligi 1. `s = 2.25`:

```
o'rov   = sin(π × 2.25 / 5) = sin(1.414) = 0.988
to'lqin = sin(2 × π × 2.25 / 1) = sin(14.14) = 1        (14.14 = 2 × 2π + π/2: ikki to'liq to'lqin va chorak)
siljish = 0.45 × 0.988 × 1 = 0.445
nuqta   = back × 2.25 + side × 0.445 = (−2.25, 0) + (0, 0.445) = (−2.25, 0.445)
```

Fotonning boshidan 2.25 birlik orqada va 0.445 birlik yuqorida: cho'qqilardan biri.

### 3.3. Chizmadagi to'lqin uzunligi

Haqiqiy to'lqin uzunliklarini chizmaga o'tkazish uchun masshtab tanlaymiz: **1 birlik = 500 nm**, ya'ni to'lqin
uzunligini 500 ga bo'lamiz. Ko'rinadigan spektrda nisbatlar haqiqiy bo'lib qoladi: qizil to'lqin binafshadan 1.6
barobar uzun. Lekin ikki chekkasini cheklaymiz (`Mathf.Clamp`, 01-darsdan):

| To'lqin uzunligi (nm) | `/ 500` | Chizmada (0.4 dan 2.5 gacha) | 5 birlikka nechta to'lqin |
|---|---|---|---|
| 121.5 (UB) | 0.24 | 0.4 | 12.5 |
| 410.1 | 0.82 | 0.82 | 6.1 |
| 486.0 | 0.97 | 0.97 | 5.1 |
| 656.1 | 1.31 | 1.31 | 3.8 |
| 1874.6 (IQ) | 3.75 | 2.5 | 2 |

Nega cheklaymiz: 0.24 birlik ekranda 4 piksel, to'lqin tebranishlari bir-biriga yopishib, chiziq "loyqa" bo'ladi.
3.75 bo'lsa, fotonga bir yarim to'lqin ham sig'maydi va u to'lqinga o'xshamay qoladi.

### 3.4. To'lqin uzunligidan rang

1.2-bo'limdagi jadvalni kodga o'tkazamiz. Har bir to'lqin uzunligi uchun alohida rang yozib chiqib bo'lmaydi, shuning
uchun bir nechta **tayanch nuqta** olamiz va ular orasidagi ranglarni hisoblaymiz:

| To'lqin uzunligi (nm) | Rang `(r, g, b)` | |
|---|---|---|
| 380 | (0.3, 0, 0.3) | xira binafsha |
| 420 | (0.33, 0, 1) | binafsha |
| 440 | (0, 0, 1) | ko'k |
| 490 | (0, 1, 1) | havorang |
| 510 | (0, 1, 0) | yashil |
| 580 | (1, 1, 0) | sariq (qizil + yashil, 02-darsdagi yorug'lik qo'shish) |
| 645 | (1, 0, 0) | qizil |
| 700 | (1, 0, 0) | qizil |
| 750 | (0.3, 0, 0) | xira qizil |

Spektrning ikki chekkasi xira: ko'z u yerda yomon sezadi, 380 va 750 nm dan keyin esa umuman ko'rmaydi. Bu tayanch
nuqtalar ranglarning taxminiy modeli, ko'zning aniq fizikasi emas, lekin kamalak ranglarini to'g'ri tartibda beradi.

**`Mathf.InverseLerp`: `Lerp` ning teskarisi.** 03-darsda `Lerp(a, b, t)` "a dan b gacha yo'lning `t` qismi"ni
berardi. `InverseLerp(a, b, x)` teskari savolga javob beradi: "`x` a dan b gacha yo'lning qancha qismida turibdi?"

```
InverseLerp(a, b, x) = (x − a) / (b − a)        (0 dan 1 gacha cheklanadi)
```

530 nm 510 va 580 orasida: `InverseLerp(510, 580, 530) = (530 − 510) / (580 − 510) = 20 / 70 = 0.286`. Ya'ni yashildan
sariqqa yo'lning 28.6% i.

**`Color.Lerp(a, b, t)`** ikki rangning har bir qismiga (`r`, `g`, `b`) alohida `Lerp` qiladi:

```
Color.Lerp(yashil, sariq, 0.286) = (Lerp(0, 1, 0.286), Lerp(1, 1, 0.286), Lerp(0, 0, 0.286)) = (0.286, 1, 0)
```

Sarg'ish-yashil: 530 nm aynan shunday ko'rinadi. Yana ikki misol:

- 486 nm, 440 (ko'k) va 490 (havorang) orasida: `t = 46 / 50 = 0.92`, rang `(0, 0.92, 1)`: havorangga yaqin ko'k.
- 656 nm, 645 va 700 orasida: ikkalasi ham `(1, 0, 0)`, demak sof qizil.

**Ko'rinmaydigan nurlar.** 380 nm dan qisqa (UB) va 750 nm dan uzun (IQ) nurni ko'z ko'rmaydi, lekin bizga ularni
ham chizish kerak. Ularga **shartli rang** beramiz, darsliklardagi rasmlardagidek: UB uchun och binafsha
`(0.55, 0.35, 1)`, IQ uchun xira to'q qizil `(0.3, 0.03, 0.03)`. Bu ranglar haqiqiy emas, ular "bu ko'rinmaydigan nur"
degan belgi.

**Kodda.** Tayanch nuqtalar ikkita massivda: `s_SpectrumNm` (to'lqin uzunliklari) va `s_SpectrumColors` (ranglar),
bir xil tartibda. `WavelengthToColor` `for` bilan qaysi ikki tayanch nuqta orasida ekanimizni topadi: birinchi bo'lib
`nm` dan katta yoki teng tayanch nuqta `i`, demak biz `i − 1` va `i` orasidamiz.

- **`static readonly`**: massiv **bitta**, hamma `BohrAtom2D` lar uchun umumiy (`static`), va yaratilgandan keyin
  boshqa massiv bilan almashtirilmaydi (`readonly`). Unity uslubida static maydonlar `s_` bilan boshlanadi.
- **`static Color WavelengthToColor(...)`**: funksiya ham `static`, chunki u faqat to'lqin uzunligiga bog'liq,
  atomning holatiga emas (03-darsdagi `Hydrogen` kabi).
- Funksiyaning eng oxiridagi `return` hech qachon bajarilmaydi (750 dan kattalar yuqorida qaytdi), lekin kompilyator
  har qanday yo'lda `return` bo'lishini talab qiladi.

### 3.5. Kod

Doimiylar va spektr, `PhotonMaxDistance` dan keyin:

```diff
         const float PhotonMaxDistance = 100f;
+        const int PhotonPoints = 100;
+        const float PhotonAmplitude = 0.45f;
+
+        // Ko'rinadigan spektr: tayanch to'lqin uzunliklari (nm) va o'sha joydagi rang.
+        // Oraliqdagi ranglar ikki qo'shni tayanch rangdan Lerp bilan olinadi.
+        static readonly float[] s_SpectrumNm = { 380f, 420f, 440f, 490f, 510f, 580f, 645f, 700f, 750f };
+        static readonly Color[] s_SpectrumColors = {
+            new Color(0.3f, 0f, 0.3f),  // 380: xira binafsha (ko'z bu yerda sezgir emas)
+            new Color(0.33f, 0f, 1f),   // 420: binafsha
+            new Color(0f, 0f, 1f),      // 440: ko'k
+            new Color(0f, 1f, 1f),      // 490: havorang
+            new Color(0f, 1f, 0f),      // 510: yashil
+            new Color(1f, 1f, 0f),      // 580: sariq
+            new Color(1f, 0f, 0f),      // 645: qizil
+            new Color(1f, 0f, 0f),      // 700: qizil
+            new Color(0.3f, 0f, 0f),    // 750: xira qizil (ko'z bu yerda sezgir emas)
+        };
 
         [SerializeField] Transform m_Electron;
```

`DrawPhoton` endi to'lqin chizadi:

```diff
         void DrawPhoton(Photon photon) {
+            double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
+            Color color = WavelengthToColor(wavelengthNm);
             LineRenderer line = photon.Line;
-            line.positionCount = 2;
-            line.SetPosition(0, Vector3.zero);
-            line.SetPosition(1, -photon.Direction * PhotonLength);
+            line.startColor = color;
+            line.endColor = color;
+
+            // Chizmadagi to'lqin uzunligi: 1 birlik = 500 nm, juda qisqasi va juda uzuni chegaralangan.
+            float drawnWavelength = Mathf.Clamp((float)wavelengthNm / 500f, 0.4f, 2.5f);
+            Vector2 back = -photon.Direction;
+            Vector2 side = new Vector2(-photon.Direction.y, photon.Direction.x);
+
+            line.positionCount = PhotonPoints;
+            for (int i = 0; i < PhotonPoints; i++) {
+                float s = PhotonLength * i / (PhotonPoints - 1);
+                float envelope = Mathf.Sin(Mathf.PI * s / PhotonLength);
+                float wave = Mathf.Sin(2f * Mathf.PI * s / drawnWavelength);
+                line.SetPosition(i, back * s + side * (PhotonAmplitude * envelope * wave));
+            }
         }
```

Class'ning oxiriga:

```diff
             line.widthMultiplier = 0.1f;
             return line;
         }
+
+        static Color WavelengthToColor(double nm) {
+            if (nm < 380) return new Color(0.55f, 0.35f, 1f);   // ultrabinafsha: ko'z ko'rmaydi, shartli rang
+            if (nm > 750) return new Color(0.3f, 0.03f, 0.03f); // infraqizil: ko'z ko'rmaydi, shartli rang
+
+            for (int i = 1; i < s_SpectrumNm.Length; i++) {
+                if (nm <= s_SpectrumNm[i]) {
+                    float t = Mathf.InverseLerp(s_SpectrumNm[i - 1], s_SpectrumNm[i], (float)nm);
+                    return Color.Lerp(s_SpectrumColors[i - 1], s_SpectrumColors[i], t);
+                }
+            }
+            return s_SpectrumColors[s_SpectrumColors.Length - 1];
+        }
     }
 }
```

- **`(float)wavelengthNm`**: `double` ni `float` ga aylantirish. `Mathf` funksiyalari `float` bilan ishlaydi.
  `double` dan `float` ga o'tishda aniqlik yo'qoladi (03-dars, 1.10), shuning uchun C# buni faqat ochiq so'raganingizda
  qiladi: qavs ichida tur nomi.
- **`line.startColor` va `line.endColor`**: butun chiziq bir rangda. Material'dagi Intensity 3 bu rangni 3 ga
  ko'paytiradi va Bloom uni porlatadi.
- `DrawPhoton` hali ham foton tug'ilganda bir marta chaqiriladi (2.6-bo'lim): to'lqin shakli foton bilan birga
  siljiydi. Haqiqiy yorug'lik ham shunday: bo'shliqda to'lqin va paket bir xil tezlikda, birga yuradi.

### 3.6. Amal

1. `BohrAtom2D.cs` ga uchta o'zgarishni kiriting, saqlang, Unity'ga qayting.

### 3.7. Ishga tushirib ko'ring

- **Play**, `n = 1` da bosing: foton endi **och binafsha** va zich to'lqinli (121.5 nm, ultrabinafsha: haqiqatda
  ko'rinmaydi, rangi shartli).
- Yuqori strelka (`n = 2`), bosing: **qizil** to'lqin, tebranishlari siyrakroq (656 nm). Fotonga 4 tacha to'lqin
  sig'adi.
- `n = 3` va `n = 4` da: **xira to'q qizil**, eng uzun to'lqinlar (infraqizil, 2 tadan to'lqin).
- Bir nechta foton bir vaqtda ucha oladi va har biri o'z rangini saqlaydi.

Unity'da tekshirdim: 0 xato, 0 ogohlantirish. `n = 1, 2, 3, 4` da otilgan to'rtta fotonni bitta kadrda render qilib
qaradim: och binafsha zich to'lqin, yorqin qizil to'lqin va ikkita xira qizil uzun to'lqin. Birinchi urinishda IQ
rangini `(0.55, 0.06, 0.06)` qilgan edim: Intensity 3 bilan u 656 nm li qizildan deyarli farq qilmadi, shuning uchun
xiraroq `(0.3, 0.03, 0.03)` ni tanladim.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi (04-dars).
    /// </summary>
    public sealed class BohrAtom2D : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;
        const float PhotonSpeed = 20f;
        const float PhotonLength = 5f;
        const float PhotonMaxDistance = 100f;
        const int PhotonPoints = 100;
        const float PhotonAmplitude = 0.45f;

        // Ko'rinadigan spektr: tayanch to'lqin uzunliklari (nm) va o'sha joydagi rang.
        // Oraliqdagi ranglar ikki qo'shni tayanch rangdan Lerp bilan olinadi.
        static readonly float[] s_SpectrumNm = { 380f, 420f, 440f, 490f, 510f, 580f, 645f, 700f, 750f };
        static readonly Color[] s_SpectrumColors = {
            new Color(0.3f, 0f, 0.3f),  // 380: xira binafsha (ko'z bu yerda sezgir emas)
            new Color(0.33f, 0f, 1f),   // 420: binafsha
            new Color(0f, 0f, 1f),      // 440: ko'k
            new Color(0f, 1f, 1f),      // 490: havorang
            new Color(0f, 1f, 0f),      // 510: yashil
            new Color(1f, 1f, 0f),      // 580: sariq
            new Color(1f, 0f, 0f),      // 645: qizil
            new Color(1f, 0f, 0f),      // 700: qizil
            new Color(0.3f, 0f, 0f),    // 750: xira qizil (ko'z bu yerda sezgir emas)
        };

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] Material m_PhotonMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        sealed class Photon {
            public LineRenderer Line;
            public Vector2 Position;
            public Vector2 Direction;
            public double EnergyEv;
            public bool Alive;
        }

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        readonly List<Photon> m_Photons = new List<Photon>();
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
            m_VisualRadius = RadiusOf(m_Level);
        }

        void Update() {
            HandleKeyboard();
            HandleMouse();

            float dt = Time.deltaTime;
            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * dt;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;

            UpdatePhotons(dt);
        }

        float RadiusOf(int level) => level * m_LevelSpacing;

        void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void HandleMouse() {
            Mouse mouse = Mouse.current;
            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;

            Vector2 from = ScreenToAtomPlane(mouse.position.ReadValue());
            if (from.magnitude < 1f) return; // yadroning ustiga bosildi: qayoqqa uchishni bilmaymiz

            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, Hydrogen.GapEv(m_Level, m_Level + 1));
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");

            if (m_Level < MaxLevel) {
                double gap = Hydrogen.GapEv(m_Level, m_Level + 1);
                double wavelength = Hydrogen.PhotonWavelengthNm(gap);
                Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
            }
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = RadiusOf(level);
            float step = 2f * Mathf.PI / OrbitPoints;
            line.positionCount = OrbitPoints;
            for (int i = 0; i < OrbitPoints; i++) {
                float angle = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
            return line;
        }

        void UpdateOrbitColors() {
            for (int i = 0; i < MaxLevel; i++) {
                bool isCurrent = i + 1 == m_Level;
                Color color = isCurrent ? m_CurrentOrbitColor : m_OrbitColor;
                LineRenderer line = m_Orbits[i];
                line.startColor = color;
                line.endColor = color;
                line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
            }
        }

        void SpawnPhoton(Vector2 from, double energyEv) {
            Photon photon = null;
            foreach (Photon candidate in m_Photons) {
                if (!candidate.Alive) {
                    photon = candidate;
                    break;
                }
            }
            if (photon == null) {
                photon = new Photon();
                photon.Line = CreatePhotonLine(m_Photons.Count + 1);
                m_Photons.Add(photon);
            }

            photon.Position = from;
            photon.Direction = -from.normalized;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Line.transform.localPosition = from;
            photon.Line.gameObject.SetActive(true);
            DrawPhoton(photon);

            double wavelength = Hydrogen.PhotonWavelengthNm(energyEv);
            Debug.Log($"Foton: {energyEv:F2} eV, {wavelength:F1} nm");
        }

        void UpdatePhotons(float dt) {
            foreach (Photon photon in m_Photons) {
                if (!photon.Alive) continue;

                photon.Position += photon.Direction * (PhotonSpeed * dt);
                photon.Line.transform.localPosition = photon.Position;

                if (photon.Position.magnitude > PhotonMaxDistance) {
                    photon.Alive = false;
                    photon.Line.gameObject.SetActive(false);
                }
            }
        }

        void DrawPhoton(Photon photon) {
            double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
            Color color = WavelengthToColor(wavelengthNm);
            LineRenderer line = photon.Line;
            line.startColor = color;
            line.endColor = color;

            // Chizmadagi to'lqin uzunligi: 1 birlik = 500 nm, juda qisqasi va juda uzuni chegaralangan.
            float drawnWavelength = Mathf.Clamp((float)wavelengthNm / 500f, 0.4f, 2.5f);
            Vector2 back = -photon.Direction;
            Vector2 side = new Vector2(-photon.Direction.y, photon.Direction.x);

            line.positionCount = PhotonPoints;
            for (int i = 0; i < PhotonPoints; i++) {
                float s = PhotonLength * i / (PhotonPoints - 1);
                float envelope = Mathf.Sin(Mathf.PI * s / PhotonLength);
                float wave = Mathf.Sin(2f * Mathf.PI * s / drawnWavelength);
                line.SetPosition(i, back * s + side * (PhotonAmplitude * envelope * wave));
            }
        }

        LineRenderer CreatePhotonLine(int number) {
            GameObject photon = new GameObject($"Photon {number}");
            photon.transform.SetParent(transform, false);

            LineRenderer line = photon.AddComponent<LineRenderer>();
            line.sharedMaterial = m_PhotonMaterial;
            line.useWorldSpace = false;
            line.widthMultiplier = 0.1f;
            return line;
        }

        static Color WavelengthToColor(double nm) {
            if (nm < 380) return new Color(0.55f, 0.35f, 1f);   // ultrabinafsha: ko'z ko'rmaydi, shartli rang
            if (nm > 750) return new Color(0.3f, 0.03f, 0.03f); // infraqizil: ko'z ko'rmaydi, shartli rang

            for (int i = 1; i < s_SpectrumNm.Length; i++) {
                if (nm <= s_SpectrumNm[i]) {
                    float t = Mathf.InverseLerp(s_SpectrumNm[i - 1], s_SpectrumNm[i], (float)nm);
                    return Color.Lerp(s_SpectrumColors[i - 1], s_SpectrumColors[i], t);
                }
            }
            return s_SpectrumColors[s_SpectrumColors.Length - 1];
        }
    }
}
```

</details>

## 4-qadam. Yutilish

### 4.1. Qachon yutiladi

Foton elektronga yetib keldi. Endi Bor qoidasi ishlaydi (03-dars, 1.7): elektron faqat ruxsat etilgan darajalarda
bo'la oladi. Foton esa bo'linmaydi: o'z energiyasini **butunlay** beradi yoki **umuman** bermaydi. Demak:

- foton energiyasi **qaysidir** yuqori darajaga sakrash uchun kerak energiyaga teng bo'lsa, elektron uni yutadi va
  o'sha darajaga sakraydi, foton yo'qoladi;
- teng bo'lmasa, elektron uni yuta olmaydi va foton o'tib ketadi.

Zinapoyani tasavvur qiling. Pog'ona 20 sm baland. Sizni 15 sm ko'taradigan sakrash hech narsa bermaydi: zinapoya
o'rtasida turib bo'lmaydi. 25 sm li sakrash ham bermaydi: ortiqcha 5 sm ni "qoldirib" bo'lmaydi. Faqat roppa-rosa
20 sm ishlaydi (yoki ikki pog'onaga roppa-rosa 40 sm).

**Bir nechta pog'ona.** `n = 1` dagi elektron 12.09 eV li fotonni yutsa, to'g'ridan-to'g'ri `n = 3` ga sakraydi
(1.5-bo'limdagi jadval). Shuning uchun `n + 1` dan 6 gacha **hamma** yuqori darajani tekshiramiz:

```csharp
for (int upper = m_Level + 1; upper <= MaxLevel; upper++) {
    double gap = Hydrogen.GapEv(m_Level, upper);
    // foton energiyasi gap ga tengmi?
}
```

### 4.2. "Teng" nima degani

03-darsda ko'rdik: kompyuterdagi kasr sonlar taxminiy (`-13.605693122993999`). Ikki xil yo'l bilan hisoblangan
"bir xil" son oxirgi raqamlarida farq qiladi. Masalan, Inspector'da 656.1 nm yozsangiz:

```
fotonning energiyasi = 1239.841984 / 656.1 = 1.889715...
2 → 3 sakrash        = 3.401423 − 1.511744 = 1.889680...
farq                 = 0.000035
```

`==` bilan solishtirsak, bular **teng emas** va foton o'tib ketardi (dars oxiridagi jadvalda o'lchangan). Shuning uchun
"teng" o'rniga "**yetarlicha yaqin**" deymiz:

```
|foton − sakrash| < 0.03 eV
```

`|...|` sonning **moduli**: ishorasiz kattaligi, `|−0.02| = 0.02`, `|0.02| = 0.02`. Bizga farq qaysi tomonga ekani
muhim emas, faqat qanchalik kattaligi. C# da `Math.Abs(...)` (faylning boshiga `using System;` kerak).

**Nega 0.03 eV.** Haqiqiy atomda bu oraliq juda tor: o'n mingdan bir eV dan ham kichik. Bizda esa inson qo'li bilan
o'ynash qulay bo'lsin. 0.03 eV to'lqin uzunligida qanchalik keng ekanini hisoblaymiz. `2 → 3` uchun energiya
`1.8897 − 0.03 = 1.8597` dan `1.8897 + 0.03 = 1.9197` gacha bo'lishi mumkin. 1.4-bo'limdagi formula bilan:

```
1239.84 / 1.9197 = 645.9 nm
1239.84 / 1.8597 = 666.7 nm
```

Ya'ni 646 dan 666 nm gacha hamma qizil fotonlar yutiladi. Boshqa sakrashlar uchun:

| Sakrash | Markaz (nm) | Yutiladigan oraliq (nm) |
|---|---|---|
| 1 → 2 | 121.5 | 121.1 – 121.9 |
| 2 → 3 | 656.1 | 645.9 – 666.7 |
| 2 → 4 | 486.0 | 480.4 – 491.7 |
| 3 → 4 | 1874.6 | 1793 – 1965 |

Bir xil eV oralig'i qisqa to'lqinlarda tor, uzun to'lqinlarda keng: sababi teskari proporsionallik (1.3-bo'lim).

### 4.3. Foton qayerda tekshiriladi

Foton yadroga qarab uchadi. Uning yadrodan masofasi elektronning (chizilgan) orbita radiusiga teng yoki undan kichik
bo'lganda, **bir marta** tekshiramiz: `photon.Position.magnitude <= m_VisualRadius`. Mos kelsa, foton yo'qoladi va
elektron sakraydi; mos kelmasa, foton uchishda davom etadi va narigi tomondan chiqib ketadi.

Bu ham soddalashtirish. 3.1-bo'limda aytdik: haqiqiy foton atomdan ming barobarlab katta, elektron esa nuqta emas
(06-dars). Foton orbitaga "tegishi" faqat rasm uchun.

**Bir marta.** Mos kelmagan foton orbita ichida bir necha kadr uchadi. Har kadrda tekshirsak, Console'ga o'nlab bir
xil qator yoziladi (o'lchangan). Shuning uchun `Photon` ga **`Checked`** ("tekshirildi") maydonini qo'shamiz:
birinchi tekshiruvda `true` bo'ladi va boshqa tekshirilmaydi.

**Pooling'ning tuzog'i.** Foton qayta ishlatilganda uning eski qiymatlari qoladi. `Position`, `Direction`, `EnergyEv`,
`Alive` ni `SpawnPhoton` har gal yangidan yozadi. `Checked` ni ham `false` ga qaytarish kerak, aks holda qayta
ishlatilgan foton "allaqachon tekshirilgan" bo'lib, jimgina o'tib ketadi (o'lchangan). Hovuzdan olingan har bir
obyektni yangi yaratilgandek holatga keltirish kerak.

### 4.4. Lazer

Chap tugma doim "mos" foton otadi. Elektron qaysi fotonlarni yutmasligini ko'rish uchun yana bitta "qurol" kerak:
**lazer**. Lazer bitta aniq to'lqin uzunligidagi yorug'lik chiqaradi. Bizning lazerimiz: sichqonchaning **o'ng**
tugmasi, to'lqin uzunligini esa Inspector'dagi **Laser Wavelength Nm** maydoniga o'zingiz yozasiz. Boshlang'ich
qiymat 500 nm (havorang-yashil): u hech qaysi sakrashga mos kelmaydi.

Play paytida Inspector'dagi qiymatni o'zgartirsangiz, keyingi lazer fotoni darhol yangi to'lqin uzunligi bilan
uchadi. Play'dan chiqqanda qiymat 500 ga qaytadi (01-dars).

### 4.5. Kod

Faylning boshi:

```diff
+using System;
 using System.Collections.Generic;
```

Izoh:

```diff
     /// haqiqiy radius esa n × n ga o'sadi (03-dars).
-    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi (04-dars).
+    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
+    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
     /// </summary>
```

Ruxsat etilgan farq, lazer maydoni va `Checked`:

```diff
         const float PhotonAmplitude = 0.45f;
+        const double EnergyTolerance = 0.03; // eV
```

```diff
         [SerializeField] Material m_PhotonMaterial;
+        [SerializeField] float m_LaserWavelengthNm = 500f;
```

```diff
             public bool Alive;
+            public bool Checked;
         }
```

`HandleMouse` ikkala tugmani ham tinglaydi:

```diff
         void HandleMouse() {
             Mouse mouse = Mouse.current;
-            if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
+            if (mouse == null) return;
+
+            bool left = mouse.leftButton.wasPressedThisFrame;
+            bool right = mouse.rightButton.wasPressedThisFrame;
+            if (!left && !right) return;
 
             Vector2 from = ScreenToAtomPlane(mouse.position.ReadValue());
             if (from.magnitude < 1f) return; // yadroning ustiga bosildi: qayoqqa uchishni bilmaymiz
 
+            if (right) {
+                SpawnPhoton(from, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm));
+                return;
+            }
             if (m_Level == MaxLevel) {
```

`SpawnPhoton` da:

```diff
             photon.Alive = true;
+            photon.Checked = false;
             photon.Line.transform.localPosition = from;
```

`UpdatePhotons` va yangi `TryAbsorb`:

```diff
                 photon.Line.transform.localPosition = photon.Position;
 
-                if (photon.Position.magnitude > PhotonMaxDistance) {
+                bool absorbed = false;
+                if (!photon.Checked && photon.Position.magnitude <= m_VisualRadius) {
+                    photon.Checked = true;
+                    absorbed = TryAbsorb(photon.EnergyEv);
+                }
+                if (absorbed || photon.Position.magnitude > PhotonMaxDistance) {
                     photon.Alive = false;
                     photon.Line.gameObject.SetActive(false);
                 }
             }
         }
+
+        bool TryAbsorb(double energyEv) {
+            for (int upper = m_Level + 1; upper <= MaxLevel; upper++) {
+                double gap = Hydrogen.GapEv(m_Level, upper);
+                if (Math.Abs(energyEv - gap) < EnergyTolerance) {
+                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {m_Level} → {upper}");
+                    SetLevel(upper);
+                    return true;
+                }
+            }
+            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {m_Level} dan hech qaysi sakrashga mos emas");
+            return false;
+        }
 
         void DrawPhoton(Photon photon) {
```

- **`bool left`, `bool right`**: ikkala tugmaning holatini bir marta o'qib olamiz. `!left && !right`: "chap ham
  bosilmagan, o'ng ham bosilmagan" (`&&` "va").
- **`if (right) { ...; return; }`**: o'ng tugma lazer fotonini otadi va funksiya shu yerda tugaydi. Pastdagi qism
  faqat chap tugma uchun qoladi.
- **`bool absorbed = false;`**: foton yutildimi. Yutilgan foton ham, uzoqlashgan foton ham bir xil yo'l bilan
  hovuzga qaytadi: `absorbed || ... > PhotonMaxDistance`.
- **`TryAbsorb`** ("yutishga urinib ko'r") `bool` qaytaradi: yutildi (`true`) yoki yo'q (`false`). Mos sakrash
  topilsa, `SetLevel(upper)` elektronni ko'taradi: orbitaning rangi, energiya, Console qatorlari va silliq o'tish
  03-darsdagi kod bilan o'zi ishlaydi.
- **`n = {m_Level} → {upper}`**: `SetLevel` dan **oldin** yoziladi, chunki undan keyin `m_Level` allaqachon `upper` ga
  teng bo'ladi.

### 4.6. Amal

1. `BohrAtom2D.cs` ga o'zgarishlarni kiriting, saqlang, Unity'ga qayting.
2. `Atom` ni tanlang: komponentda **Laser Wavelength Nm** maydoni paydo bo'ldi, qiymati 500.

O'ng tugma Mac'da: sichqonchada o'ng tugma; trackpad'da ikki barmoq bilan bosish (**System Settings → Trackpad →
Secondary click** yoqilgan bo'lsa). Mac'da tekshira olmadim, ishlamasa yozing.

### 4.7. Ishga tushirib ko'ring

**Chap tugma, mos fotonlar:**

- **Play**, `n = 1` da chap tugma bilan bosing. Och binafsha foton 1-orbitaga yetganda yo'qoladi, elektron 2-orbitaga
  suzib chiqadi, 2-orbita yonadi. Console:

  ```
  Foton: 10.20 eV, 121.5 nm
  Yutildi: 10.20 eV, n = 1 → 2
  Orbita: n = 2, E = -3.40 eV, haqiqiy radius = 0.212 nm
  n = 3 ga chiqish uchun foton: 1.89 eV, 656.1 nm
  ```

- Yana bosing: qizil foton elektronni `n = 3` ga ko'taradi. Shunday qilib, fotonlar bilan `n = 6` gacha chiqing.
  Pastga qaytish uchun hozircha pastki strelka (05-darsda elektron o'zi tushadi).

**O'ng tugma, lazer:**

- Pastki strelka bilan `n = 1` ga tushing. O'ng tugma bilan bosing: havorang-yashil foton (500 nm) elektron orbitasidan
  o'tib, narigi tomondan chiqib ketadi. Console: `O'tib ketdi: 2.48 eV, n = 1 dan hech qaysi sakrashga mos emas`.
- Inspector'da **Laser Wavelength Nm** ni `656.1` qiling. `n = 1` da otsangiz, qizil foton o'tib ketadi: tinch
  vodorod qizil yorug'likni yutmaydi (1.5-bo'lim).
- Yuqori strelka bilan `n = 2` ga chiqing va yana o'ng tugma: endi yutiladi, `n = 2 → 3`.
- `n = 2` da qolgan uchta chiziqni o'zingiz toping: `486` (`n = 4` ga), `434` (`n = 5` ga), `410` (`n = 6` ga). Har
  biridan keyin pastki strelka bilan `n = 2` ga qayting.
- Oraliqning chegaralari (4.2-bo'lim), `n = 2` da: `646` yutiladi, `645` o'tib ketadi; `666` yutiladi, `667` o'tib
  ketadi. 645 va 646 da Console bir xil `1.92 eV` deb yozadi: `F2` ikki xonagacha yaxlitlaydi, haqiqiy farq uchinchi
  xonada.
- `n = 1` da lazerni `121.5` qilsangiz, `n = 2` ga, `102.6` qilsangiz, to'g'ridan-to'g'ri `n = 3` ga sakraydi.

**Bu nima uchun muhim.** Siz hozir vodorodning **yutilish chiziqlarini** topdingiz. Yulduz nuri uning tashqi
qatlamidagi gazdan o'tadi va gaz o'z chiziqlaridagi fotonlarni yutib qoladi. Shuning uchun Quyosh spektrida
ingichka qora chiziqlar ko'rinadi. 1814 yilda ularni Fraungofer sanab chiqqan; ulardan ikkitasi (u `C` va `F` deb
atagan) 656 va 486 nm da: aynan siz lazer bilan topgan qizil va havorang chiziqlar. Astronomlar uzoq yulduzlarda
qaysi moddalar borligini shunday aniqlaydi.

Unity'da tekshirdim (sichqoncha va strelkalarni kod bilan bosib, 60 kadr/s): 0 xato, 0 ogohlantirish. `(1500, 900)`
dan otilgan mos foton taxminan 1.7 soniyada yutildi (`n = 1 → 2`, `n = 2 → 3`). Lazer: 500 nm `n = 1` da o'tib ketdi;
656.1 nm `n = 1` da o'tib ketdi, `n = 2` da `→ 3`; 486, 434, 410 nm `n = 2` dan `→ 4`, `→ 5`, `→ 6`; 646 va 666
yutildi, 645 va 667 o'tib ketdi; `n = 1` da 121.5 nm `→ 2`, 102.6 nm `→ 3`. Hammasida Console qatorlari yuqoridagidek.
Butun tekshiruv davomida hovuzda uchtadan ortiq foton obyekti yaratilmadi.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System;
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
    /// </summary>
    public sealed class BohrAtom2D : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;
        const float PhotonSpeed = 20f;
        const float PhotonLength = 5f;
        const float PhotonMaxDistance = 100f;
        const int PhotonPoints = 100;
        const float PhotonAmplitude = 0.45f;
        const double EnergyTolerance = 0.03; // eV

        // Ko'rinadigan spektr: tayanch to'lqin uzunliklari (nm) va o'sha joydagi rang.
        // Oraliqdagi ranglar ikki qo'shni tayanch rangdan Lerp bilan olinadi.
        static readonly float[] s_SpectrumNm = { 380f, 420f, 440f, 490f, 510f, 580f, 645f, 700f, 750f };
        static readonly Color[] s_SpectrumColors = {
            new Color(0.3f, 0f, 0.3f),  // 380: xira binafsha (ko'z bu yerda sezgir emas)
            new Color(0.33f, 0f, 1f),   // 420: binafsha
            new Color(0f, 0f, 1f),      // 440: ko'k
            new Color(0f, 1f, 1f),      // 490: havorang
            new Color(0f, 1f, 0f),      // 510: yashil
            new Color(1f, 1f, 0f),      // 580: sariq
            new Color(1f, 0f, 0f),      // 645: qizil
            new Color(1f, 0f, 0f),      // 700: qizil
            new Color(0.3f, 0f, 0f),    // 750: xira qizil (ko'z bu yerda sezgir emas)
        };

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] Material m_PhotonMaterial;
        [SerializeField] float m_LaserWavelengthNm = 500f;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        sealed class Photon {
            public LineRenderer Line;
            public Vector2 Position;
            public Vector2 Direction;
            public double EnergyEv;
            public bool Alive;
            public bool Checked;
        }

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        readonly List<Photon> m_Photons = new List<Photon>();
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
            m_VisualRadius = RadiusOf(m_Level);
        }

        void Update() {
            HandleKeyboard();
            HandleMouse();

            float dt = Time.deltaTime;
            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * dt;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;

            UpdatePhotons(dt);
        }

        float RadiusOf(int level) => level * m_LevelSpacing;

        void HandleKeyboard() {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.upArrowKey.wasPressedThisFrame) SetLevel(m_Level + 1);
            if (keyboard.downArrowKey.wasPressedThisFrame) SetLevel(m_Level - 1);
        }

        void HandleMouse() {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            bool left = mouse.leftButton.wasPressedThisFrame;
            bool right = mouse.rightButton.wasPressedThisFrame;
            if (!left && !right) return;

            Vector2 from = ScreenToAtomPlane(mouse.position.ReadValue());
            if (from.magnitude < 1f) return; // yadroning ustiga bosildi: qayoqqa uchishni bilmaymiz

            if (right) {
                SpawnPhoton(from, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm));
                return;
            }
            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, Hydrogen.GapEv(m_Level, m_Level + 1));
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            UpdateOrbitColors();

            double energy = Hydrogen.EnergyEv(m_Level);
            double radius = Hydrogen.OrbitRadiusNm(m_Level);
            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");

            if (m_Level < MaxLevel) {
                double gap = Hydrogen.GapEv(m_Level, m_Level + 1);
                double wavelength = Hydrogen.PhotonWavelengthNm(gap);
                Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
            }
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = RadiusOf(level);
            float step = 2f * Mathf.PI / OrbitPoints;
            line.positionCount = OrbitPoints;
            for (int i = 0; i < OrbitPoints; i++) {
                float angle = i * step;
                line.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
            return line;
        }

        void UpdateOrbitColors() {
            for (int i = 0; i < MaxLevel; i++) {
                bool isCurrent = i + 1 == m_Level;
                Color color = isCurrent ? m_CurrentOrbitColor : m_OrbitColor;
                LineRenderer line = m_Orbits[i];
                line.startColor = color;
                line.endColor = color;
                line.widthMultiplier = isCurrent ? 0.12f : 0.06f;
            }
        }

        void SpawnPhoton(Vector2 from, double energyEv) {
            Photon photon = null;
            foreach (Photon candidate in m_Photons) {
                if (!candidate.Alive) {
                    photon = candidate;
                    break;
                }
            }
            if (photon == null) {
                photon = new Photon();
                photon.Line = CreatePhotonLine(m_Photons.Count + 1);
                m_Photons.Add(photon);
            }

            photon.Position = from;
            photon.Direction = -from.normalized;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Checked = false;
            photon.Line.transform.localPosition = from;
            photon.Line.gameObject.SetActive(true);
            DrawPhoton(photon);

            double wavelength = Hydrogen.PhotonWavelengthNm(energyEv);
            Debug.Log($"Foton: {energyEv:F2} eV, {wavelength:F1} nm");
        }

        void UpdatePhotons(float dt) {
            foreach (Photon photon in m_Photons) {
                if (!photon.Alive) continue;

                photon.Position += photon.Direction * (PhotonSpeed * dt);
                photon.Line.transform.localPosition = photon.Position;

                bool absorbed = false;
                if (!photon.Checked && photon.Position.magnitude <= m_VisualRadius) {
                    photon.Checked = true;
                    absorbed = TryAbsorb(photon.EnergyEv);
                }
                if (absorbed || photon.Position.magnitude > PhotonMaxDistance) {
                    photon.Alive = false;
                    photon.Line.gameObject.SetActive(false);
                }
            }
        }

        bool TryAbsorb(double energyEv) {
            for (int upper = m_Level + 1; upper <= MaxLevel; upper++) {
                double gap = Hydrogen.GapEv(m_Level, upper);
                if (Math.Abs(energyEv - gap) < EnergyTolerance) {
                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {m_Level} → {upper}");
                    SetLevel(upper);
                    return true;
                }
            }
            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {m_Level} dan hech qaysi sakrashga mos emas");
            return false;
        }

        void DrawPhoton(Photon photon) {
            double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
            Color color = WavelengthToColor(wavelengthNm);
            LineRenderer line = photon.Line;
            line.startColor = color;
            line.endColor = color;

            // Chizmadagi to'lqin uzunligi: 1 birlik = 500 nm, juda qisqasi va juda uzuni chegaralangan.
            float drawnWavelength = Mathf.Clamp((float)wavelengthNm / 500f, 0.4f, 2.5f);
            Vector2 back = -photon.Direction;
            Vector2 side = new Vector2(-photon.Direction.y, photon.Direction.x);

            line.positionCount = PhotonPoints;
            for (int i = 0; i < PhotonPoints; i++) {
                float s = PhotonLength * i / (PhotonPoints - 1);
                float envelope = Mathf.Sin(Mathf.PI * s / PhotonLength);
                float wave = Mathf.Sin(2f * Mathf.PI * s / drawnWavelength);
                line.SetPosition(i, back * s + side * (PhotonAmplitude * envelope * wave));
            }
        }

        LineRenderer CreatePhotonLine(int number) {
            GameObject photon = new GameObject($"Photon {number}");
            photon.transform.SetParent(transform, false);

            LineRenderer line = photon.AddComponent<LineRenderer>();
            line.sharedMaterial = m_PhotonMaterial;
            line.useWorldSpace = false;
            line.widthMultiplier = 0.1f;
            return line;
        }

        static Color WavelengthToColor(double nm) {
            if (nm < 380) return new Color(0.55f, 0.35f, 1f);   // ultrabinafsha: ko'z ko'rmaydi, shartli rang
            if (nm > 750) return new Color(0.3f, 0.03f, 0.03f); // infraqizil: ko'z ko'rmaydi, shartli rang

            for (int i = 1; i < s_SpectrumNm.Length; i++) {
                if (nm <= s_SpectrumNm[i]) {
                    float t = Mathf.InverseLerp(s_SpectrumNm[i - 1], s_SpectrumNm[i], (float)nm);
                    return Color.Lerp(s_SpectrumColors[i - 1], s_SpectrumColors[i], t);
                }
            }
            return s_SpectrumColors[s_SpectrumColors.Length - 1];
        }
    }
}
```

</details>

## Nima buzilsa nima bo'ladi

Hammasini Unity'da ataylab buzib, o'lchadim (har biri 4-qadam oxiridagi faylda, bitta o'zgarish bilan):

| O'zgarish | Natija | Xabar bormi |
|---|---|---|
| `Atom` da **Photon Material** bo'sh (None) | fotonlar pushti-binafsha (magenta), to'lqin shakli to'g'ri | yo'q |
| `-from.normalized` o'rniga `from.normalized` | foton atomdan **uzoqlashadi**, hech qachon yutilmaydi | faqat `Foton: ...`, `Yutildi` ham, `O'tib ketdi` ham yo'q |
| `-from.normalized` o'rniga `-from` | tezlik bosilgan masofaga bog'liq: 38 birlikdan bosilsa soniyasiga 760 birlik, foton 3 kadrda yadroga yetadi; chizmasi ham 38 barobar katta (190 birlik uzun) | yo'q |
| `UpdatePhotons` da `photon.Line.transform.localPosition = photon.Position;` yo'q | foton bosilgan joyda qotib turadi, lekin 1.7 soniyadan keyin baribir `Yutildi` va elektron sakraydi: hisob va chizma bir-biridan ajralib qoldi | yo'q |
| `ScreenToAtomPlane` da `ray.direction * t` o'rniga `ray.direction` | bosish hech narsa qilmaydi: nuqta tekislikka yetmay, kameraning yonida qoladi; uning `x`, `y` lari juda kichik, `from.magnitude < 1` | yo'q |
| `float s = i / (PhotonPoints - 1) * PhotonLength;` | foton yana to'g'ri chiziq (rangi to'g'ri): `i < 99` da `int / int = 0`, hamma nuqta boshida | kompilyator jim |
| `line.positionCount = PhotonPoints;` yo'q | foton deyarli ko'rinmaydi (2 ta nuqta) | har fotonda 98 marta `LineRenderer.SetPosition index out of bounds!` |
| `Math.Abs(energyEv - gap) < EnergyTolerance` o'rniga `energyEv == gap` | chap tugma ishlaydi (energiya o'sha formula bilan hisoblangan), lazer 656.1 nm `n = 2` da o'tib ketadi | `O'tib ketdi: 1.89 eV, ...` |
| `!photon.Checked &&` yo'q | mos kelmagan foton orbita ichida har kadrda tekshiriladi | `n = 1` da bitta fotonga 24 ta `O'tib ketdi` (60 Hz; 165 Hz da 2.75 barobar ko'p) |
| `SpawnPhoton` da `photon.Checked = false;` yo'q | birinchi foton yutiladi; o'sha obyekt qayta ishlatilganda foton mos bo'lsa ham jimgina o'tib ketadi | yo'q |

To'rtinchi qator muhim saboq: kodda foton ikki xil yashaydi. `photon.Position` hisob uchun, `transform` chizma uchun.
Ular faqat biz ularni har kadrda bog'lab turganimiz uchun bir xil.

## Git

Dars tugagach:

```
git add .
git status
git commit -m "Lesson 04: photons, wavelength colours, absorption"
git push
```

`git status` da:

- o'zgargan: `Runtime/Bohr/BohrAtom2D.cs`, `Runtime/Physics/Hydrogen.cs`, `Tests/Editor/HydrogenTests.cs`,
  `Scenes/AtomSimulation.unity` (Photon Material havolasi);
- yangi: `Materials/Photon.mat` va `Photon.mat.meta`.

02-darsning 5-qadami (MSAA, `Assets/Settings/PC_RPAsset.asset`) hali push qilinmagan bo'lsa, uni alohida commit
qiling.

## Ixtiyoriy tajribalar

1. **Keng oraliq.** `EnergyTolerance` ni vaqtincha `0.3` qiling. `n = 2` da 500 nm li lazer endi yutiladi va elektron
   `n = 4` ga sakraydi: `2.48` va `2.55` orasidagi farq 0.07, bu 0.3 dan kichik. `n = 3` da 1500 nm (0.83 eV) ham
   yutiladi va `n = 4` ga olib chiqadi, garchi u `3 → 5` ga (0.97 eV) ham 0.3 dan yaqin bo'lsa: `for` sikli birinchi
   mos kelganini oladi. Oraliq keng bo'lsa, atom "hamma narsani yutadigan" bo'lib qoladi va yutilish chiziqlari
   ma'nosini yo'qotadi. Unity'da o'lchadim. Oxirida `0.03` ga qaytaring.
2. **Juda kuchli foton.** `n = 1` da lazerni `80` nm qiling (15.50 eV). Foton o'tib ketadi: 15.5 eV hech qaysi
   sakrashga teng emas (o'lchandi). Haqiqiy atomda esa 13.6 eV dan kuchli foton elektronni atomdan butunlay **urib
   chiqaradi** (03-dars, 1.6: energiyasi 0 dan oshadi), ortiqcha `15.5 − 13.6 = 1.9` eV esa uchib ketayotgan
   elektronning harakat energiyasi bo'ladi. Bu **fotoeffekt**: Eynshteyn Nobel mukofotini aynan shuni tushuntirgani
   uchun olgan. Bizning modelda "ozod elektron" holati yo'q, shuning uchun foton o'tib ketadi.

## Lug'at

| So'z | Ma'nosi |
|---|---|
| to'lqin | joyida tebranib, shaklni uzoqqa olib ketadigan harakat |
| cho'qqi | to'lqinning eng baland nuqtasi |
| to'lqin uzunligi (`λ`) | ikki qo'shni cho'qqi orasidagi masofa |
| chastota, gers (Hz) | bir soniyada o'tadigan cho'qqilar soni / uning o'lchovi |
| amplituda | to'lqinning eng katta balandligi |
| elektromagnit to'lqin | elektr va magnit maydonining to'lqini: yorug'lik |
| yorug'lik tezligi (`c`) | `2.998e8` m/s |
| nanometr (nm) | `1e-9` m, millimetrning milliondan biri |
| spektr | to'lqin uzunliklari bo'yicha tartiblangan ranglar qatori |
| ultrabinafsha (UB) / infraqizil (IQ) | 380 nm dan qisqa / 750 nm dan uzun, ko'zga ko'rinmaydigan nur |
| foton | yorug'likning bo'linmas bo'lagi |
| Plank doimiysi (`h`) | `6.626e-34` J × s; `hbar = h / (2 × π)` |
| `E = h × f` | fotonning energiyasi uning chastotasiga proporsional |
| `energiya × to'lqin uzunligi = 1239.84` | eV va nm da foton qoidasi |
| teskari proporsional | biri 2 barobar oshsa, ikkinchisi 2 barobar kamayadi |
| yutilish | elektron fotonni olib, yuqori darajaga sakrashi; faqat energiya mos kelsa |
| yutilish chiziqlari | atom yutadigan aniq to'lqin uzunliklari; vodorodda ko'rinadigani 656, 486, 434, 410 nm |
| Fraungofer chiziqlari | Quyosh spektridagi qora chiziqlar: gaz yutib qolgan to'lqin uzunliklari |
| lazer | bitta aniq to'lqin uzunligidagi yorug'lik |
| fotoeffekt | kuchli foton elektronni moddadan urib chiqarishi |
| piksel, ekran koordinatasi | ekran nuqtasi; Input System'da `(0, 0)` pastki chap burchak |
| nur (ray) | `boshlanish + yo'nalish × t`: bitta yo'nalishdagi cheksiz chiziq |
| `Camera.ScreenPointToRay` | pikseldan kamera nurini hisoblaydi |
| `InverseTransformPoint` | dunyo koordinatasini obyektning lokal koordinatasiga o'tkazadi |
| normallashtirish, birlik vektor | vektorni uzunligiga bo'lish / uzunligi 1 bo'lgan vektor (`.normalized`) |
| `.magnitude` | vektorning uzunligi (Pifagor) |
| perpendikulyar, `(−y, x)` | 90° burchak ostidagi / vektorni 90° ga burish |
| to'lqin paketi, o'rov (envelope) | uchlarida yo'qolib boradigan qisqa to'lqin / uni o'rab turgan do'nglik |
| `Mathf.InverseLerp(a, b, x)` | `(x − a) / (b − a)`: `x` a dan b gacha yo'lning qancha qismida |
| `Color.Lerp` | ikki rang orasidan tanlash, har bir qismiga alohida `Lerp` |
| tayanch nuqta | jadvalda berilgan qiymat; oraliqdagilar ulardan hisoblanadi |
| shartli rang | ko'rinmaydigan narsani ko'rsatish uchun tanlangan rang |
| ichki `class` | boshqa class ichida yozilgan class; bizda ma'lumot qutisi |
| havola (reference) | obyektning o'zi emas, uning "manzili"; `class` o'zgaruvchilari havola saqlaydi |
| `null` | "hech narsa": havola hech qanday obyektga ishora qilmaydi |
| `List<T>`, `Add`, `Count` | o'zi kattalashadigan ro'yxat / oxiriga qo'shish / elementlar soni |
| `foreach`, `continue`, `break` | har bir element uchun / keyingisiga o't / siklni to'xtat |
| pooling | obyektlarni o'chirmasdan yashirib, qayta ishlatish |
| `SetActive(false)` | GameObject'ni nofaol qilish: ko'rinmaydi, Hierarchy'da xira |
| `static readonly` | hamma uchun bitta va almashtirilmaydigan maydon (`s_` bilan) |
| `(float)x` | `double` ni `float` ga aylantirish (aniqlik yo'qolishi mumkin) |
| `Math.Abs`, modul | sonning ishorasiz kattaligi: `\|−0.02\| = 0.02` |
| ruxsat etilgan farq (tolerance) | "teng" o'rniga "shuncha yaqin": `\|a − b\| < 0.03` |
| `\|\|`, `&&`, `!` | "yoki", "va", "emas" |

## Keyingi dars

05-darsda elektron yuqorida qolib ketmaydi: tasodifiy vaqtdan keyin u o'zi pastki darajaga tushadi va **foton
chiqaradi** (o'z-o'zidan nurlanish). Tasodif va "o'rtacha yashash vaqti" nima, chiqqan foton qaysi rangda bo'ladi va
nega vodorod nuri spektrda aynan to'rtta rangli chiziq beradi (shu darsdagi 656, 486, 434, 410). Elektronning to'lqin
tabiatini ham chizamiz: orbitaga butun son marta sig'adigan to'lqin (de Broyl). Kod tomonda C# **event**lari.

Shu dars tugagach yozing. Xohlasangiz, ishingizni ko'rib chiqaman.

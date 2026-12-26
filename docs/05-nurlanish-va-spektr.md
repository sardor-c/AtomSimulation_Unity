# 05. Nurlanish va spektr: tasodif, vodorod chiziqlari va de Broyl to'lqini

## Bu darsda nima qo'shamiz va nega aynan hozir

04-darsda elektron fotonni yutib, yuqori darajaga chiqdi va o'sha yerda qolib ketdi: pastga faqat strelka bilan
tushira olardik. Haqiqiy atomda elektron yuqorida uzoq turmaydi. U **o'zi** pastga tushadi va ortiqcha energiyani yangi
foton qilib chiqaradi. Bu darsda:

- elektron o'zi pastga tushadi va tasodifiy tomonga foton chiqaradi;
- tushish vaqtini **tasodifiy** qilamiz va "tasodifiy, lekin qoidaga bo'ysunadi" nima deganini tushunamiz;
- atom chiqargan ko'rinadigan fotonlardan ekranning pastida **spektr** yig'amiz: vodorodning mashhur to'rtta rangli
  chizig'i ko'z oldingizda paydo bo'ladi;
- elektronning to'lqinini orbita bo'ylab chizamiz va Bor qoidasi **qayerdan** kelganini ko'ramiz.

Nega hozir: shu bilan Bor modeli (II qism) tugaydi. Oxirgi qadamdagi to'lqin esa keyingi qismga ko'prik: 06-darsda
elektron nuqta bo'lishni to'xtatib, butunlay to'lqinga aylanadi. Tasodif ham u yerda bosh qahramon.

Yangi tushunchalar:

- **Unity / C#**: `Random.value`, `Random.Range`, `using X = Y` (taxallus), `readonly struct`, `event` va `Action<T>`,
  `+=` / `-=`, `?.Invoke`, `OnEnable` / `OnDisable`, `Dictionary` va `TryGetValue`, `out`, `switch` ifodasi.
- **Matematika**: tasodifiy son, yarim yemirilish vaqti, logarifm (2 asosli), o'rtacha qiymat, katta sonlar qoidasi,
  butun son marta sig'ish.
- **Fizika**: o'z-o'zidan nurlanish, yashash vaqti, nurlanish chiziqlari, Layman / Balmer / Pashen seriyalari, de Broyl
  to'lqini, turg'un to'lqin.

Dars oxirida loyiha shunday bo'ladi:

```
Assets/AtomSim/
├── Runtime/
│   ├── Bohr/
│   │   ├── BohrAtom2D.cs             (o'zgardi: nurlanish, event, to'lqin)
│   │   ├── PhotonEvent.cs            (yangi: sakrash haqidagi xabar)
│   │   └── SpectrumStrip.cs          (yangi: ekrandagi spektr)
│   └── Physics/
│       ├── Hydrogen.cs               (o'zgardi: DecayTime, TransitionWavelengthNm, SeriesName)
│       └── WavelengthColor.cs        (yangi: rang jadvali BohrAtom2D dan ko'chdi)
└── Tests/Editor/HydrogenTests.cs     (o'zgardi: 10 ta yangi test, jami 21 ta)
```

Sahnada `Spectrum` degan yangi obyekt paydo bo'ladi.

## Dars qanday tuzilgan

| Qadam | Nima qilamiz | Natija |
|---|---|---|
| 1 | O'z-o'zidan nurlanish | elektron 1.5 soniyadan keyin o'zi tushadi va foton chiqaradi |
| 2 | Tasodifiy yashash vaqti | tushish vaqti har safar har xil, 5 ta yangi test |
| 3 | Seriyalar, `event` va spektr | pastda rangli chiziqlar o'sadi, yana 5 ta test |
| 4 | De Broyl to'lqini | orbita bo'ylab `n` ta to'lqin tebranadi |

**Boshlanish nuqtasi**: 04-darsning **oxiri** (4-qadamdan keyingi fayllar, 11 ta yashil test). Bu darsdagi
o'zgarishlar aynan o'sha faylga qo'yiladi, shuning uchun avval [04-darsni](04-foton.md) tugating.

> **`WaveDraver.cs` haqida.** `Wave.unity` sahnasida sinusni o'zingiz chizib ko'ribsiz, formulasi
> (`2 × π × x / to'lqin uzunligi`) to'g'ri. 04-darsning 3-qadamida aynan shu g'oya foton shakliga aylanadi. Faqat
> nomidagi harf almashgan: `Drawer` bo'lishi kerak edi. Xohlasangiz Unity'da qayta nomlang (03-dars, 3-qadamdagidek) va
> fayl ichidagi class nomini ham o'zgartiring. Kursga bu fayl kerak emas, turaversa ham zarari yo'q.

## 1-qadam. O'z-o'zidan nurlanish

### 1.1. Nega elektron pastga tushadi

Tepalikdagi to'pni tasavvur qiling: ozgina turtki yetadi va u pastga dumalaydi. Pastda esa o'z-o'zidan tepaga
chiqmaydi. Elektron ham shunday: yuqori darajada energiyasi ko'proq, u pastroq darajaga o'tib, ortiqchasidan
qutulishi mumkin. `n = 1` eng past daraja, undan pastga yo'l yo'q, shuning uchun u yerda elektron abadiy tura oladi.

Energiya yo'qolmaydi (03-dars). Elektron `n = 3` dan `n = 2` ga tushsa, energiyasi −1.51 dan −3.40 eV ga kamayadi.
Farqi foton bo'lib uchib ketadi:

```
foton energiyasi = E(3) − E(2) = −1.512 − (−3.401) = 1.89 eV
to'lqin uzunligi = 1239.84 / 1.8897 = 656.1 nm      (qizil)
```

Bu 04-darsdagi `2 → 3` yutilishning xuddi o'zi, faqat teskari tomonga. **Atom qaysi fotonlarni yuta olsa, aynan
shularni chiqaradi ham.** Shuning uchun yangi formula kerak emas: `Hydrogen.GapEv(lower, upper)` tayyor.

Hech kim turtmasa ham bo'ladigan bu jarayon **o'z-o'zidan nurlanish** (spontaneous emission) deyiladi. Neon reklama,
gaz alangasidagi ranglar, uzoq tumanliklarning qizil nuri: hammasi shu.

### 1.2. Qaysi darajaga tushadi

`n = 4` dagi elektron `3`, `2` yoki `1` ga tushishi mumkin. Qaysi biriga tushishini oldindan aytib bo'lmaydi. Bu
bizning bilimsizligimiz emas: kvant mexanikasiga ko'ra tabiatning o'zi shu yerda "tanga tashlaydi", biz faqat
ehtimolini hisoblay olamiz.

`2` ga tushsa, u yerdan yana tushadi: `4 → 2 → 1`, ikkita foton. Bunday zinapoya bo'ylab tushish **kaskad** deyiladi.

> **Soddalashtirish.** Biz hamma pastki darajalarni **bir xil** ehtimol bilan tanlaymiz. Haqiqiy vodorodda ehtimollar
> har xil bo'ladi va ularni hisoblash uchun to'lqin funksiyasi kerak (06-darsdan keyin). Fotonlarning energiyasi va
> rangi esa bizda haqiqiy: o'zgargani faqat qaysi biri qanchalik tez-tez chiqishi.

### 1.3. Kompyuterda tasodif

Unity'da tasodifiy son beradigan ikkita vosita kerak bo'ladi:

- `Random.Range(1, 4)`: **butun** sonlar bilan. Natija 1, 2 yoki 3. **Oxirgi son (4) hech qachon chiqmaydi.**
- `Random.Range(0f, 10f)`: **kasr** sonlar bilan. Natija 0 va 10 orasidagi istalgan son.

Butun sonli variantda oxirgi son kirmasligi bizga qulay. `upper` darajadan tushyapmiz, pastki darajalar 1 dan
`upper − 1` gacha, demak `Random.Range(1, upper)`:

| `upper` | `Random.Range(1, upper)` nimalarni beradi |
|---|---|
| 4 | 1, 2, 3 |
| 3 | 1, 2 |
| 2 | faqat 1 |

**Bitta tuzoq.** Faylimizning boshida ham `using System;`, ham `using UnityEngine;` bor va ikkalasida ham `Random`
degan class bor. Kompilyator qaysi birini nazarda tutganimizni bilolmaydi:

```
error CS0104: 'Random' is an ambiguous reference between 'UnityEngine.Random' and 'System.Random'
```

Yechim: fayl boshida **taxallus** beramiz. `using Random = UnityEngine.Random;` degani "bu faylda `Random` desam,
Unity'nikini tushun".

### 1.4. Foton qaysi tomonga uchadi

Foton tasodifiy tomonga uchadi. Yo'nalishni 01-darsdagi usul bilan olamiz: tasodifiy burchak tanlaymiz (0 dan `2 × π`
gacha, ya'ni to'liq aylana) va shu burchakdagi nuqta `(cos, sin)`. Bu nuqta markazdan roppa-rosa 1 masofada, demak u
tayyor birlik vektor. Masalan burchak `π / 2` (90°) chiqsa, yo'nalish `(0, 1)`: tik yuqoriga.

**Foton qayerdan boshlanadi.** Chizmamizda `photon.Position` fotonning **oldingi** uchi, 5 birlik uzun dumi esa orqaga
cho'ziladi (04-dars, 3-qadam). Oldingi uchni elektronning ustiga qo'ysak, dumi elektronning **narigi** tomonidan chiqib
turadi. Shuning uchun oldingi uchni yo'nalish bo'ylab 5 birlik oldinga suramiz, shunda dumning oxiri aynan elektronda
bo'ladi:

```
elektron (8, 0), yo'nalish (0, 1):   oldingi uch = (8, 0) + (0, 1) × 5 = (8, 5)
                                     dumning oxiri = (8, 5) − (0, 1) × 5 = (8, 0)   ← elektron
```

### 1.5. O'z fotonini qayta yutib olmasin

Yangi chiqqan foton orbitaning ichida turgan bo'lishi mumkin. 04-darsdagi tekshiruv uni ko'radi: "orbita ichida,
tekshirilmagan, energiyasi roppa-rosa mos" va elektron o'zi chiqargan fotonni darhol yutib oladi. Sinab ko'rdim:
`n = 2` dan 40 marta tushirdim, 20 tasida foton keyingi kadrdayoq qayta yutildi.

Yechim oddiy: chiqarilgan fotonni boshidanoq "tekshirilgan" deb belgilaymiz (`Checked = emitted`).

### 1.6. Kod

`SpawnPhoton` endi ikki xil vaziyatda ishlaydi: sichqonchadan (yadroga qarab) va atomdan (tasodifiy tomonga). Shuning
uchun yo'nalish va "atom chiqardimi" degan belgi endi parametr bo'lib keladi. Hammasi
`Assets/AtomSim/Runtime/Bohr/BohrAtom2D.cs` da.

Faylning boshi, izoh va yangi maydon:

```diff
 using UnityEngine;
 using UnityEngine.InputSystem;
+using Random = UnityEngine.Random;

 namespace AtomSim.Bohr {
```

```diff
     /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
     /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
+    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi (05-dars).
     /// </summary>
     public sealed class BohrAtom2D : MonoBehaviour {
```

```diff
         float m_Angle;
         float m_VisualRadius;
+        float m_DecayTimer;

         void Start() {
```

`Update` da, `HandleMouse` da va `SetLevel` da:

```diff
             m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;

+            UpdateDecay(dt);
             UpdatePhotons(dt);
         }
```

```diff

             if (right) {
-                SpawnPhoton(from, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm));
+                SpawnPhoton(from, -from.normalized, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm), emitted: false);
                 return;
             }
```

```diff
                 return;
             }
-            SpawnPhoton(from, Hydrogen.GapEv(m_Level, m_Level + 1));
+            SpawnPhoton(from, -from.normalized, Hydrogen.GapEv(m_Level, m_Level + 1), emitted: false);
         }

```

```diff
         void SetLevel(int level) {
             m_Level = Mathf.Clamp(level, 1, MaxLevel);
+            m_DecayTimer = NextDecayTime();
             UpdateOrbitColors();

```

`SetLevel` tugagan joydan keyin to'rtta yangi funksiya:

```diff
                 Debug.Log($"n = {m_Level + 1} ga chiqish uchun foton: {gap:F2} eV, {wavelength:F1} nm");
             }
+        }
+
+        float NextDecayTime() => 1.5f;
+
+        void UpdateDecay(float dt) {
+            if (m_Level == 1) return; // eng pastki daraja: tushadigan joy yo'q
+
+            m_DecayTimer -= dt;
+            if (m_DecayTimer <= 0f) Decay();
+        }
+
+        void Decay() {
+            int upper = m_Level;
+            int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
+            Debug.Log($"Nurlanish: n = {upper} → {lower}");
+
+            Vector2 electron = m_Electron.localPosition;
+            Vector2 direction = RandomDirection();
+            SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
+            SetLevel(lower);
+        }
+
+        static Vector2 RandomDirection() {
+            float angle = Random.Range(0f, 2f * Mathf.PI);
+            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
         }

```

`SpawnPhoton` da:

```diff
         }

-        void SpawnPhoton(Vector2 from, double energyEv) {
+        void SpawnPhoton(Vector2 from, Vector2 direction, double energyEv, bool emitted) {
             Photon photon = null;
             foreach (Photon candidate in m_Photons) {
```

```diff

             photon.Position = from;
-            photon.Direction = -from.normalized;
+            photon.Direction = direction;
             photon.EnergyEv = energyEv;
             photon.Alive = true;
-            photon.Checked = false;
+            photon.Checked = emitted; // atomning o'zi chiqargan foton qayta yutilmaydi
             photon.Line.transform.localPosition = from;
             photon.Line.gameObject.SetActive(true);
```

- **`m_DecayTimer`**: tushishgacha qolgan vaqt, soniyada. Har kadrda `dt` ga kamayadi, 0 ga yetganda elektron tushadi.
  Oshxona taymeri kabi.
- **`m_DecayTimer = NextDecayTime();`** `SetLevel` ichida: daraja har o'zgarganda (foton, strelka yoki tushish) taymer
  qaytadan qo'yiladi.
- **`NextDecayTime() => 1.5f`**: hozircha doim 1.5 soniya. 2-qadamda shu bitta qatorni tasodifiy qilamiz.
- **`Decay`** (tushish): `upper` va `lower` ni eslab qoladi, fotonni **eski** joydan chiqaradi, keyin `SetLevel(lower)`.
- **`emitted: true`**: parametrni nomi bilan yozish. `SpawnPhoton(..., true)` ham ishlaydi, lekin o'qiganda "nima true?"
  degan savol tug'iladi.
- **`UpdateDecay` `UpdatePhotons` dan oldin** chaqiriladi. `UpdatePhotons` ichida `foreach` ro'yxatni aylanib chiqadi, shu
  paytda ro'yxatga yangi foton qo'shish mumkin emas. `Decay` undan tashqarida, shuning uchun xavfsiz.

### 1.7. Ishga tushirib ko'ring

- **Play**, yuqori strelkani ikki marta bosing (`n = 3`) va kuting. 1.5 soniyadan keyin elektron tushadi va undan foton
  otilib chiqadi. `n = 2` ga tushgan bo'lsa, yana 1.5 soniyadan keyin `n = 1` ga tushadi. Console'da masalan:

  ```
  Nurlanish: n = 3 → 1
  Foton: 12.09 eV, 102.5 nm
  Orbita: n = 1, E = -13.61 eV, haqiqiy radius = 0.053 nm
  n = 2 ga chiqish uchun foton: 10.20 eV, 121.5 nm
  ```

- Bir necha marta takrorlang: ba'zan `3 → 1` (bitta foton), ba'zan `3 → 2 → 1` (ikkita foton: qizil va binafsha).
- Chap tugma bilan `n = 1` dan foton oting: elektron uni yutadi, 1.5 soniyadan keyin esa xuddi shunday fotonni boshqa
  tomonga chiqaradi.

> **04-darsdagi lazer tajribalari** endi qiyinroq: elektron `n = 2` da kutib turmaydi. 2-qadamdan keyin buning uchun
> Inspector'da sozlama bo'ladi.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System;
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi (05-dars).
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
        float m_DecayTimer;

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

            UpdateDecay(dt);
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
                SpawnPhoton(from, -from.normalized, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm), emitted: false);
                return;
            }
            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, -from.normalized, Hydrogen.GapEv(m_Level, m_Level + 1), emitted: false);
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            m_DecayTimer = NextDecayTime();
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

        float NextDecayTime() => 1.5f;

        void UpdateDecay(float dt) {
            if (m_Level == 1) return; // eng pastki daraja: tushadigan joy yo'q

            m_DecayTimer -= dt;
            if (m_DecayTimer <= 0f) Decay();
        }

        void Decay() {
            int upper = m_Level;
            int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
            Debug.Log($"Nurlanish: n = {upper} → {lower}");

            Vector2 electron = m_Electron.localPosition;
            Vector2 direction = RandomDirection();
            SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
            SetLevel(lower);
        }

        static Vector2 RandomDirection() {
            float angle = Random.Range(0f, 2f * Mathf.PI);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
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

        void SpawnPhoton(Vector2 from, Vector2 direction, double energyEv, bool emitted) {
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
            photon.Direction = direction;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Checked = emitted; // atomning o'zi chiqargan foton qayta yutilmaydi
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

## 2-qadam. Tasodifiy yashash vaqti

### 2.1. Tasodif ham qoidaga bo'ysunadi

Hozir elektron har safar roppa-rosa 1.5 soniya kutadi. Haqiqiy atomda bunday emas: biri darhol tushadi, boshqasi uzoq
kutadi. Lekin atomlar **ko'p** bo'lsa, aniq qoida ko'rinadi.

Tasavvur qiling: 1000 kishi tanga tashlayapti. Har daqiqada hamma bir marta tashlaydi, "gerb" tushgani o'tiradi:

| Daqiqa | Turganlar |
|---|---|
| 0 | 1000 |
| 1 | taxminan 500 |
| 2 | taxminan 250 |
| 3 | taxminan 125 |

Kim qachon o'tirishini hech kim ayta olmaydi, lekin har daqiqada turganlarning **yarmi** qolishi deyarli aniq. Atomlar
ham shunday: yuqoridagi atomlarning yarmi tushib bo'ladigan vaqt **yarim yemirilish vaqti** (half-life) deyiladi.
Bu 03-darsning 4-qadamidagi "har 0.1 soniyada qolgan masofa yarmiga kamayadi" qoidasining o'zi, faqat masofa o'rnida
atomlar soni:

```
qolgan ulush = 0.5 ^ (vaqt / yarim yemirilish vaqti)
```

Biz yarim yemirilish vaqtini **1 soniya** qilamiz, ko'zga qulay bo'lsin. Haqiqiy vodorodda bu juda tez: `n = 2` ning
nur chiqaradigan holati uchun taxminan `1.1e-9` soniya, ya'ni soniyaning milliarddan biri.

**Atom eslamaydi.** Tanga oldingi natijalarni bilmaydi. Atom ham shunday: u 3 soniya "omon qolgan" bo'lsa ham, keyingi
soniyada tushish ehtimoli hamon yarmi. U "qarimaydi".

### 2.2. Bitta atom uchun vaqtni qanday tanlaymiz

Bizda bitta elektron bor va unga shu qoidaga mos tasodifiy vaqt kerak. Kompyuter esa faqat 0 dan 1 gacha tekis
tarqalgan tasodifiy son beradi: `Random.value`. Uni `u` deymiz.

G'oya: `u` ni "qolgan ulush" deb o'qiymiz va savolni teskari qo'yamiz: **ulush `u` ga tushguncha qancha vaqt o'tadi?**
Yarim yemirilish vaqti 1 soniya bo'lsa:

| `u` | 1 ni necha marta yarimlash kerak | Vaqt |
|---|---|---|
| 1 | 0 | 0 s |
| 0.5 | 1 | 1 s |
| 0.25 | 2 | 2 s |
| 0.125 | 3 | 3 s |

Nega bu to'g'ri ishlaydi: `Random.value` ning yarmi 0.5 dan katta chiqadi, ular 1 soniyadan **kam** vaqt beradi. Demak
elektron yarim hollarda 1 soniya ichida tushadi. Chorak hollarda `u` 0.25 dan kichik va vaqt 2 soniyadan ko'p. Aynan
2.1-bo'limdagi jadval.

### 2.3. Logarifm

"Necha marta yarimlash kerak" degan savolning matematikada nomi bor: **logarifm**. `2` asosli logarifm: "berilgan sonni
olish uchun 2 ni o'ziga necha marta ko'paytirish kerak?"

```
log2(8) = 3          chunki 2 × 2 × 2 = 8
log2(2) = 1
log2(1) = 0
log2(0.5) = −1       ko'paytirish emas, bir marta yarimlash: manfiy
log2(0.125) = −3
```

Daraja "3 marta ko'paytirsam nima chiqadi?" deb so'raydi, logarifm teskarisini: "8 chiqishi uchun necha marta?". Bizning
`u` doim 1 dan kichik, logarifmi manfiy, vaqt esa musbat bo'lishi kerak. Shuning uchun oldiga minus qo'yamiz:

```
vaqt = −yarim yemirilish vaqti × log2(u)
```

`u = 0.7` ni sinab ko'ramiz: `log2(0.7) = −0.515`, vaqt `0.515` s. Tekshirish: `0.5 ^ 0.515 = 0.70`. To'g'ri.

C# da `Math.Log(u, 2)`: ikkinchi son asos. **Uni yozmasangiz**, C# boshqa asosni oladi (taxminan 2.718) va hamma
vaqtlar 0.69 barobar qisqa chiqadi. Kompilyator jim turadi, test esa ushlaydi.

**`u = 0` bo'lsa.** 0 ni yarimlash bilan hech qachon ololmaysiz: logarifm cheksiz, elektron abadiy kutadi. `Random.value`
0 ni juda kam bo'lsa ham berishi mumkin. `Math.Max(u, 1e-6)` uni milliondan birdan kichik qilmaydi: eng uzun kutish
taxminan 20 yarim yemirilish vaqti (`2` ni 20 marta ko'paytirsangiz, taxminan million).

**O'rtacha vaqt.** O'rtacha kutish 1 soniya emas, taxminan **1.44** soniya: kam uchraydigan, lekin juda uzun
kutishlar o'rtachani yuqoriga tortadi. Beshta odamning maoshi 1, 1, 1, 1 va 16 bo'lsa, o'rtachasi 4, garchi to'rttasi 1
olsa ham. Unity'da `NextDecayTime` ni 50 000 marta chaqirib o'lchadim: o'rtacha 1.443 s; 1 soniyadan uzun 50.0%, 2 dan
uzun 25.0%, 3 dan uzun 12.5%.

### 2.4. Kod

`Hydrogen.cs`:

```diff
+using System;
+
 namespace AtomSim.Physics {
     /// <summary>
```

```diff
         /// <summary>To'lqin uzunligi wavelengthNm bo'lgan fotonning energiyasi, eV.</summary>
         public static double PhotonEnergyEv(double wavelengthNm) => HcEvNm / wavelengthNm;
+
+        /// <summary>
+        /// Tasodifiy yashash vaqti. u: 0 dan 1 gacha tasodifiy son, halfLife: atomlarning yarmi tushib bo'ladigan vaqt.
+        /// 0.5^(vaqt / halfLife) = u tenglamasining yechimi.
+        /// </summary>
+        public static double DecayTime(double halfLife, double u) => -halfLife * Math.Log(Math.Max(u, 1e-6), 2);
     }
 }
```

`BohrAtom2D.cs`:

```diff
         [SerializeField] float m_AngularSpeed = 2.4f;
         [SerializeField] float m_RadiusHalfLife = 0.1f;
+        [SerializeField] float m_DecayHalfLife = 1f;
         [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
         [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);
```

```diff
         }

-        float NextDecayTime() => 1.5f;
+        float NextDecayTime() => (float)Hydrogen.DecayTime(m_DecayHalfLife, Random.value);

         void UpdateDecay(float dt) {
```

- **`Hydrogen.DecayTime(halfLife, u)`** tasodifiy sonni o'zi olmaydi, parametr sifatida oladi. Shu tufayli uni test qilish
  mumkin: `u = 0.25` bersak, javob doim 2.
- **`(float)`**: `DecayTime` `double` qaytaradi, taymer esa `float`.

`HydrogenTests.cs`: fayl boshiga `using System;`, oxiriga ikkita test:

```diff
+using System;
 using AtomSim.Physics;
 using NUnit.Framework;
```

```diff
             Assert.That(Hydrogen.PhotonEnergyEv(nm), Is.EqualTo(2.5).Within(1e-9));
         }
+
+        [TestCase(1.0, 0.0)]
+        [TestCase(0.5, 1.0)]
+        [TestCase(0.25, 2.0)]
+        [TestCase(0.125, 3.0)]
+        public void DecayTime_CountsHalvings(double u, double expected) {
+            Assert.That(Hydrogen.DecayTime(1.0, u), Is.EqualTo(expected).Within(1e-9));
+        }
+
+        [Test]
+        public void DecayTime_HalfOfAtomsRemain_AfterEachHalfLife() {
+            Random random = new Random(1);
+            const int Count = 100000;
+            int after1 = 0;
+            int after2 = 0;
+            for (int i = 0; i < Count; i++) {
+                double time = Hydrogen.DecayTime(1.0, random.NextDouble());
+                if (time > 1.0) after1++;
+                if (time > 2.0) after2++;
+            }
+            Assert.That(after1 / (double)Count, Is.EqualTo(0.5).Within(0.01));
+            Assert.That(after2 / (double)Count, Is.EqualTo(0.25).Within(0.01));
+        }
     }
 }
```

- **`DecayTime_CountsHalvings`**: 2.2-bo'limdagi jadval.
- **`DecayTime_HalfOfAtomsRemain_AfterEachHalfLife`**: 100 000 ta "atom" yaratib, 1 va 2 soniyadan keyin nechtasi
  qolganini sanaydi. Tasodifiy narsani test qilishda "aniq 50 000" deb bo'lmaydi, shuning uchun ±1% ruxsat beramiz.
  Son qancha ko'p bo'lsa, ulush kutilganiga shuncha yaqin bo'ladi: bu **katta sonlar qoidasi**.
- **`new Random(1)`**: bu fayldagi `Random` C# ning o'ziniki (bu yerda `using UnityEngine` yo'q). `1` boshlang'ich son
  (*seed*): kompyuterdagi tasodif aslida hisoblangan ketma-ketlik, bir xil seed doim bir xil ketma-ketlik beradi. Shuning
  uchun test har safar bir xil natija beradi. **`const int Count`** funksiya ichidagi o'zgarmas son.

### 2.5. Ishga tushirib ko'ring

- **Test Runner → EditMode → Run All**: 16 ta yashil.
- **Play**, yuqori strelkani besh marta tez bosing (`n = 6`) va kuting. Endi tushish vaqtlari har xil: ba'zan darhol,
  ba'zan 3–4 soniya. `n = 6` dan `n = 1` gacha bittadan beshtagacha foton chiqadi.
- `Atom` da yangi maydon: **Decay Half Life**, qiymati 1. Play paytida `0.2` qiling: kaskadlar tezlashadi.
- **Lazer tajribalari uchun** uni `1000` qiling: elektron amalda tushmay turadi va 04-darsdagi 656.1, 486, 434, 410 nm
  tajribalarini xotirjam qaytara olasiz. Yangi qiymat **keyingi** sakrashdan boshlab ishlaydi, chunki taymer allaqachon
  qo'yilgan. Play'dan chiqsangiz, 1 ga qaytadi.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System;
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi (05-dars).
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
        [SerializeField] float m_DecayHalfLife = 1f;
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
        float m_DecayTimer;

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

            UpdateDecay(dt);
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
                SpawnPhoton(from, -from.normalized, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm), emitted: false);
                return;
            }
            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, -from.normalized, Hydrogen.GapEv(m_Level, m_Level + 1), emitted: false);
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            m_DecayTimer = NextDecayTime();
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

        float NextDecayTime() => (float)Hydrogen.DecayTime(m_DecayHalfLife, Random.value);

        void UpdateDecay(float dt) {
            if (m_Level == 1) return; // eng pastki daraja: tushadigan joy yo'q

            m_DecayTimer -= dt;
            if (m_DecayTimer <= 0f) Decay();
        }

        void Decay() {
            int upper = m_Level;
            int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
            Debug.Log($"Nurlanish: n = {upper} → {lower}");

            Vector2 electron = m_Electron.localPosition;
            Vector2 direction = RandomDirection();
            SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
            SetLevel(lower);
        }

        static Vector2 RandomDirection() {
            float angle = Random.Range(0f, 2f * Mathf.PI);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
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

        void SpawnPhoton(Vector2 from, Vector2 direction, double energyEv, bool emitted) {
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
            photon.Direction = direction;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Checked = emitted; // atomning o'zi chiqargan foton qayta yutilmaydi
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

## 3-qadam. Seriyalar, `event` va ekrandagi spektr

### 3.1. Vodorod nurining barmoq izi

6 ta daraja orasida 15 xil tushish bor. Ular **qaysi darajaga tushgani** bo'yicha guruhlanadi. Har bir guruh **seriya**
deyiladi va uni topgan olim nomi bilan ataladi:

| Seriya | Qayerga tushadi | To'lqin uzunliklari (`n ≤ 6`) | Qayerda |
|---|---|---|---|
| Layman | `n = 1` | 93.7 – 121.5 nm | ultrabinafsha |
| **Balmer** | `n = 2` | **410.1, 433.9, 486.0, 656.1 nm** | **ko'rinadi** |
| Pashen | `n = 3` | 1093.5 – 1874.6 nm | infraqizil |
| Breket | `n = 4` | 2624.4, 4050.1 nm | infraqizil |
| Pfund | `n = 5` | 7455.8 nm | infraqizil |

Sababi oddiy. `n = 1` ga tushish juda katta sakrash (10.2 eV dan ko'p), foton juda kuchli: ultrabinafsha. Yuqoridagi
darajalar esa bir-biriga yaqin, sakrash kichik: infraqizil. Faqat `n = 2` ga tushishlar ko'z ko'radigan oraliqqa
tushadi.

Vodorod solingan nayga tok bersangiz va nurini prizmadan o'tkazsangiz, uzluksiz kamalak emas, qora fonda **alohida
rangli chiziqlar** ko'rasiz. Har bir element o'z chiziqlariga ega, xuddi barmoq izi kabi: yulduz nuriga qarab u yerda
qaysi moddalar borligini shunday bilishadi. 04-darsda xuddi shu to'rtta to'lqin uzunligi **yutilganda** qora chiziq
qoldirgan edi, bu yerda ular **chiqqanda** yorug' chiziq beradi.

Balmer bu to'rt sonning formulasini 1885 yilda topgan, lekin sababini bilmagan. 28 yildan keyin Bor modeli ularni
hisoblab chiqdi. Uning modeli shu bilan tan olingan. Endi buni sizning atomingiz ham qiladi.

### 3.2. Kim kimga xabar beradi: `event`

Ekranning pastida spektr chizmoqchimiz. Bu yangi ish, uni `BohrAtom2D` ga tiqishtirmaymiz: u allaqachon katta. Alohida
komponent bo'ladi: `SpectrumStrip`. Lekin u foton chiqqanini qayerdan biladi?

- **Har kadrda so'rab turish**: "chiqdimi? chiqdimi?" Behuda ish, ustiga-ustak ikkita voqea orasidagisini o'tkazib
  yuborish mumkin.
- **Atom to'g'ridan-to'g'ri chaqirsin**: `m_Spectrum.AddLine(...)`. Unda atom spektr haqida bilishi shart. Keyin panel,
  ovoz, hisoblagich qo'shilsa, atom ularning hammasini bilishi kerak bo'ladi.
- **Obuna**: atom "sakrash bo'ldi!" deb e'lon qiladi, kimga kerak bo'lsa, o'zi eshitadi. YouTube kanali kabi: kanal
  obunachilarni nomma-nom bilmaydi, video chiqqanda hammaga bildirishnoma boradi.

Uchinchisi C# da tayyor bor va **event** (voqea) deyiladi:

```csharp
public event Action<PhotonEvent> Transition;            // kanal
m_Atom.Transition += OnTransition;                      // obuna bo'lish
m_Atom.Transition -= OnTransition;                      // obunani bekor qilish
Transition?.Invoke(new PhotonEvent(...));               // hammaga e'lon
```

- **`Action<PhotonEvent>`**: "bitta `PhotonEvent` qabul qiladigan va hech narsa qaytarmaydigan funksiya". Faqat shunday
  funksiya obuna bo'la oladi.
- **`?.`**: "agar `null` bo'lmasa". Hech kim obuna bo'lmagan event `null` bo'ladi va uni chaqirish xato beradi. `?.` bunda
  shunchaki hech narsa qilmaydi.
- **`event`** so'zi himoya: tashqaridagi kod faqat `+=` va `-=` qila oladi, e'lon qilish huquqi faqat atomning o'zida.

**`OnEnable` / `OnDisable`.** Unity bu funksiyalarni komponent yoqilganda va o'chirilganda chaqiradi. Obuna bo'lish va
bekor qilishning odatiy joyi shu: birida `+=`, ikkinchisida `-=`. Obunani bekor qilmasangiz, atom yo'q qilingan
komponentga ham xabar yuboraveradi va xato chiqadi (dars oxiridagi jadval).

### 3.3. Xabarning ichi: `readonly struct`

Xabarda uchta narsa bor: yuqori daraja, pastki daraja, chiqdimi yoki yutildimi. 04-darsdagi `Photon` `class` edi, bu
esa **`struct`**. Farqi:

- `class` o'zgaruvchisi **manzil** saqlaydi: ikki kishi bitta uyning manzilini biladi, biri uyni bo'yasa, ikkinchisi ham
  ko'radi.
- `struct` o'zgaruvchisi **qiymatning o'zini** saqlaydi: har kimga alohida nusxa, son yoki `Vector2` kabi.

Kichik xabar uchun nusxa qulay. **`readonly`** esa "yaratilgandan keyin o'zgarmaydi" degani: bir obunachi xabarni
o'zgartirib, keyingisini chalg'ita olmaydi. `public PhotonEvent(int upper, ...)` **konstruktor**: `new PhotonEvent(3, 2,
true)` yozganda maydonlarni to'ldiradigan funksiya.

### 3.4. Spektrni qanday chizamiz

To'lqin uzunligini ekrandagi joyga aylantiramiz. O'q 40 birlik uzun, −20 dan 20 gacha. Chap uchi 380 nm, o'ng uchi
750 nm. 656.1 nm qayerda?

```
yo'lning qancha qismi = (656.1 − 380) / (750 − 380) = 276.1 / 370 = 0.746     ← InverseLerp
x = −20 + 40 × 0.746 = 9.85                                                    ← Lerp
```

Ikkalasi 04-darsdagi `Mathf.InverseLerp` va 03-darsdagi `Mathf.Lerp`.

Har bir to'lqin uzunligi uchun bitta tik chiziq. Shu turdagi har yangi foton uni 0.5 birlikka uzaytiradi, 5 birlikda
to'xtaydi. Demak chiziq balandligi "nechta shunday foton chiqdi" degani.

**`Dictionary`** (lug'at). "656 nm chizig'i bormi, bo'lsa qaysi?" degan savolga tez javob kerak. `List` da birma-bir
qidirish kerak bo'lardi. `Dictionary<int, SpectrumLine>` esa haqiqiy lug'atdek: **kalit** (butun nm) bo'yicha
**qiymat**ni (chiziq) darhol topadi. `TryGetValue(key, out SpectrumLine line)` "bormi?" ga `true` / `false` qaytaradi va
topsa, `line` ga yozib beradi. **`out`** funksiyaga "javobni shu o'zgaruvchiga yoz" deyish.

### 3.5. Kod

**Rang jadvali ko'chadi.** Endi to'lqin uzunligi → rang ikki joyda kerak: foton va spektr. Ikki nusxa qilsak, biri
o'zgarganda ikkinchisi eskicha qolardi. Shuning uchun uni alohida class'ga chiqaramiz. Ichidagi kod 04-darsdagi bilan
bir xil.

**`Assets/AtomSim/Runtime/Physics/WavelengthColor.cs`** (yangi fayl):

```csharp
using UnityEngine;

namespace AtomSim.Physics {
    /// <summary>To'lqin uzunligidan (nm) ekrandagi taxminiy rang (04-dars, 3-qadam).</summary>
    public static class WavelengthColor {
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

        public static Color FromNm(double nm) {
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

**`Assets/AtomSim/Runtime/Bohr/PhotonEvent.cs`** (yangi fayl):

```csharp
using AtomSim.Physics;

namespace AtomSim.Bohr {
    /// <summary>Bitta sakrash haqidagi xabar: qaysi darajalar orasida va foton chiqdimi yoki yutildimi.</summary>
    public readonly struct PhotonEvent {
        public readonly int Upper;
        public readonly int Lower;
        public readonly bool Emitted;

        public PhotonEvent(int upper, int lower, bool emitted) {
            Upper = upper;
            Lower = lower;
            Emitted = emitted;
        }

        public double WavelengthNm => Hydrogen.TransitionWavelengthNm(Upper, Lower);
    }
}
```

`Hydrogen.cs`:

```diff
         public static double PhotonEnergyEv(double wavelengthNm) => HcEvNm / wavelengthNm;

+        /// <summary>upper → lower sakrashda chiqadigan (yoki lower → upper da yutiladigan) fotonning to'lqin uzunligi, nm.</summary>
+        public static double TransitionWavelengthNm(int upper, int lower) => PhotonWavelengthNm(GapEv(lower, upper));
+
+        /// <summary>Seriya nomi: elektron qaysi darajaga tushganiga qarab.</summary>
+        public static string SeriesName(int lower) => lower switch {
+            1 => "Layman",
+            2 => "Balmer",
+            3 => "Pashen",
+            4 => "Breket",
+            5 => "Pfund",
+            _ => "nomsiz",
+        };
+
         /// <summary>
         /// Tasodifiy yashash vaqti. u: 0 dan 1 gacha tasodifiy son, halfLife: atomlarning yarmi tushib bo'ladigan vaqt.
```

**`switch` ifodasi**: "`lower` 1 bo'lsa bu, 2 bo'lsa bu...". `_` "qolgan hammasi".

`BohrAtom2D.cs`. Avval jadval va funksiyani **o'chiramiz** (ular `WavelengthColor` ga ko'chdi) va chaqiruvni
almashtiramiz:

```diff
         const double EnergyTolerance = 0.03; // eV

-        // Ko'rinadigan spektr: tayanch to'lqin uzunliklari (nm) va o'sha joydagi rang.
-        // Oraliqdagi ranglar ikki qo'shni tayanch rangdan Lerp bilan olinadi.
-        static readonly float[] s_SpectrumNm = { 380f, 420f, 440f, 490f, 510f, 580f, 645f, 700f, 750f };
-        static readonly Color[] s_SpectrumColors = {
-            new Color(0.3f, 0f, 0.3f),  // 380: xira binafsha (ko'z bu yerda sezgir emas)
-            new Color(0.33f, 0f, 1f),   // 420: binafsha
-            new Color(0f, 0f, 1f),      // 440: ko'k
-            new Color(0f, 1f, 1f),      // 490: havorang
-            new Color(0f, 1f, 0f),      // 510: yashil
-            new Color(1f, 1f, 0f),      // 580: sariq
-            new Color(1f, 0f, 0f),      // 645: qizil
-            new Color(1f, 0f, 0f),      // 700: qizil
-            new Color(0.3f, 0f, 0f),    // 750: xira qizil (ko'z bu yerda sezgir emas)
-        };
-
         [SerializeField] Transform m_Electron;
         [SerializeField] Material m_LineMaterial;
```

```diff
         void DrawPhoton(Photon photon) {
             double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
-            Color color = WavelengthToColor(wavelengthNm);
+            Color color = WavelengthColor.FromNm(wavelengthNm);
             LineRenderer line = photon.Line;
             line.startColor = color;
```

```diff
             return line;
         }
-
-        static Color WavelengthToColor(double nm) {
-            if (nm < 380) return new Color(0.55f, 0.35f, 1f);   // ultrabinafsha: ko'z ko'rmaydi, shartli rang
-            if (nm > 750) return new Color(0.3f, 0.03f, 0.03f); // infraqizil: ko'z ko'rmaydi, shartli rang
-
-            for (int i = 1; i < s_SpectrumNm.Length; i++) {
-                if (nm <= s_SpectrumNm[i]) {
-                    float t = Mathf.InverseLerp(s_SpectrumNm[i - 1], s_SpectrumNm[i], (float)nm);
-                    return Color.Lerp(s_SpectrumColors[i - 1], s_SpectrumColors[i], t);
-                }
-            }
-            return s_SpectrumColors[s_SpectrumColors.Length - 1];
-        }
     }
 }
```

Keyin event:

```diff
         float m_DecayTimer;

+        /// <summary>Elektron sakraganda xabar beradi: foton yutildi yoki chiqdi.</summary>
+        public event Action<PhotonEvent> Transition;
+
         void Start() {
             for (int level = 1; level <= MaxLevel; level++) {
```

```diff
             int upper = m_Level;
             int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
-            Debug.Log($"Nurlanish: n = {upper} → {lower}");
+            Debug.Log($"Nurlanish: n = {upper} → {lower}, {Hydrogen.SeriesName(lower)} seriyasi");

             Vector2 electron = m_Electron.localPosition;
```

```diff
             SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
             SetLevel(lower);
+            Transition?.Invoke(new PhotonEvent(upper, lower, emitted: true));
         }

```

```diff

         bool TryAbsorb(double energyEv) {
-            for (int upper = m_Level + 1; upper <= MaxLevel; upper++) {
-                double gap = Hydrogen.GapEv(m_Level, upper);
+            int lower = m_Level;
+            for (int upper = lower + 1; upper <= MaxLevel; upper++) {
+                double gap = Hydrogen.GapEv(lower, upper);
                 if (Math.Abs(energyEv - gap) < EnergyTolerance) {
-                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {m_Level} → {upper}");
+                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {lower} → {upper}");
                     SetLevel(upper);
+                    Transition?.Invoke(new PhotonEvent(upper, lower, emitted: false));
                     return true;
                 }
             }
-            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {m_Level} dan hech qaysi sakrashga mos emas");
+            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {lower} dan hech qaysi sakrashga mos emas");
             return false;
         }
```

`TryAbsorb` da `lower` ni boshida eslab qolamiz: `SetLevel(upper)` dan keyin `m_Level` allaqachon yangi son, xabarga esa
eskisi kerak.

**`Assets/AtomSim/Runtime/Bohr/SpectrumStrip.cs`** (yangi fayl):

```csharp
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;

namespace AtomSim.Bohr {
    /// <summary>
    /// Atom chiqargan ko'rinadigan fotonlarning spektri: gorizontal o'q 380-750 nm,
    /// har bir to'lqin uzunligida bitta chiziq, balandligi shu fotonlar soniga qarab o'sadi (05-dars).
    /// </summary>
    public sealed class SpectrumStrip : MonoBehaviour {
        const float MinNm = 380f;
        const float MaxNm = 750f;

        [SerializeField] BohrAtom2D m_Atom;
        [SerializeField] Material m_AxisMaterial;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] float m_Width = 40f;
        [SerializeField] float m_HeightPerPhoton = 0.5f;
        [SerializeField] float m_MaxHeight = 5f;

        sealed class SpectrumLine {
            public LineRenderer Line;
            public int Count;
        }

        readonly Dictionary<int, SpectrumLine> m_Lines = new Dictionary<int, SpectrumLine>();

        void OnEnable() {
            m_Atom.Transition += OnTransition;
        }

        void OnDisable() {
            m_Atom.Transition -= OnTransition;
        }

        void Start() {
            LineRenderer axis = CreateLine("Axis", m_AxisMaterial, 0.06f, new Color(0.45f, 0.5f, 0.62f, 0.35f));
            axis.SetPosition(0, new Vector3(-m_Width / 2f, 0f, 0f));
            axis.SetPosition(1, new Vector3(m_Width / 2f, 0f, 0f));
        }

        void OnTransition(PhotonEvent photon) {
            if (!photon.Emitted) return;

            double nm = photon.WavelengthNm;
            if (nm < MinNm || nm > MaxNm) return; // ultrabinafsha yoki infraqizil: bu o'qda joyi yo'q

            int key = Mathf.RoundToInt((float)nm);
            if (!m_Lines.TryGetValue(key, out SpectrumLine line)) {
                line = new SpectrumLine();
                line.Line = CreateLine($"{key} nm", m_LineMaterial, 0.2f, WavelengthColor.FromNm(nm));
                m_Lines.Add(key, line);
            }
            line.Count++;

            float x = Mathf.Lerp(-m_Width / 2f, m_Width / 2f, Mathf.InverseLerp(MinNm, MaxNm, (float)nm));
            float height = Mathf.Min(line.Count * m_HeightPerPhoton, m_MaxHeight);
            line.Line.SetPosition(0, new Vector3(x, 0f, 0f));
            line.Line.SetPosition(1, new Vector3(x, height, 0f));
        }

        LineRenderer CreateLine(string lineName, Material material, float width, Color color) {
            GameObject lineObject = new GameObject(lineName);
            lineObject.transform.SetParent(transform, false);

            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.sharedMaterial = material;
            line.useWorldSpace = false;
            line.widthMultiplier = width;
            line.startColor = color;
            line.endColor = color;
            line.positionCount = 2;
            return line;
        }
    }
}
```

`HydrogenTests.cs` ning oxiriga:

```diff
             Assert.That(after2 / (double)Count, Is.EqualTo(0.25).Within(0.01));
         }
+
+        [TestCase(3, 656.1)]
+        [TestCase(4, 486.0)]
+        [TestCase(5, 433.9)]
+        [TestCase(6, 410.1)]
+        public void BalmerLines_MatchTable(int upper, double expectedNm) {
+            Assert.That(Hydrogen.TransitionWavelengthNm(upper, 2), Is.EqualTo(expectedNm).Within(0.1));
+        }
+
+        [Test]
+        public void OnlyBalmerLines_AreVisible() {
+            for (int lower = 1; lower < 6; lower++) {
+                for (int upper = lower + 1; upper <= 6; upper++) {
+                    double nm = Hydrogen.TransitionWavelengthNm(upper, lower);
+                    bool visible = nm > 380 && nm < 750;
+                    Assert.That(visible, Is.EqualTo(lower == 2), $"{upper} → {lower}: {nm:F1} nm");
+                }
+            }
+        }
     }
 }
```

`OnlyBalmerLines_AreVisible` hamma 15 ta sakrashni aylanib chiqadi va "ko'rinadi" degani **aynan** "`n = 2` ga tushadi"
degani ekanini tekshiradi. Oxirgi `$"..."` matni faqat test yiqilsa chiqadi: qaysi sakrashda ekanini aytadi.

### 3.6. Amal

1. `Physics` papkasida **Create → Scripting → Empty C# Script**, nomi `WavelengthColor`; `Bohr` papkasida xuddi shunday
   `PhotonEvent`. `Bohr` da **MonoBehaviour Script**, nomi `SpectrumStrip`. Uchalasini 3.5-bo'limdagi matn bilan
   to'ldiring.
2. `Hydrogen.cs`, `BohrAtom2D.cs`, `HydrogenTests.cs` ga o'zgarishlarni kiriting. **Hammasini saqlab**, keyin Unity'ga
   qayting: fayllar bir-biriga bog'liq, yarmi saqlansa xato chiqadi.
3. Hierarchy'da bo'sh joyda o'ng tugma → **Create Empty**, nomi `Spectrum`. U `Atom` ning ichida **emas**, alohida
   tursin. Position: `(0, -30.5, 0)`.
4. **Add Component** → `Spectrum Strip`. Maydonlarni to'ldiring:
   - **Atom**: Hierarchy'dan `Atom` ni sudrang;
   - **Axis Material**: `Materials/OrbitLine`;
   - **Line Material**: `Materials/Photon`.
5. Sahnani saqlang: **Ctrl+S** (Mac: **Cmd+S**).

**Nega −30.5.** Kamera −55 da va FOV 60, demak ekranning pastki cheti `y = −55 × 0.577 = −31.75` (01-dars, 5.4). Eng
katta orbita −24 da tugaydi. Spektr shu ikkisining orasiga sig'adi: −30.5 dan −25.5 gacha.

### 3.7. Ishga tushirib ko'ring

- **Test Runner**: 21 ta yashil.
- **Play**. Pastda xira gorizontal o'q. Yuqori strelka bilan `n = 6` ga chiqing va kuting. `n = 2` ga tushish bo'lgan
  zahoti o'qda rangli chiziq paydo bo'ladi. Console'da endi seriya ham yoziladi:

  ```
  Nurlanish: n = 6 → 2, Balmer seriyasi
  Foton: 3.02 eV, 410.1 nm
  ```

- **Lazer bilan "nasos".** Har safar strelka bosish charchatadi. `Atom` da **Laser Wavelength Nm** ni `93.7` qiling: bu
  roppa-rosa `1 → 6` sakrash. Endi `n = 1` da har o'ng tugma elektronni to'g'ridan-to'g'ri `n = 6` ga chiqaradi, u esa
  kaskad bilan tushadi. Bir necha marta takrorlang: to'rtta chiziq ham yig'iladi: chapdan o'ngga binafsha (410),
  ko'k-binafsha (434), havorang (486) va qizil (656).
- Pastda chiziq chiqmagan tushishlar ham ko'p: ular Layman yoki infraqizil seriyalar, ko'zga ko'rinmaydi.

Unity'da tekshirdim: 60 ta kaskadda faqat shu to'rtta chiziq paydo bo'ldi, `x` lari −16.75, −14.17, −8.54 va 9.85;
`x = 9.85` yuqorida qo'lda hisoblaganimiz.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System;
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi (05-dars).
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

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] Material m_PhotonMaterial;
        [SerializeField] float m_LaserWavelengthNm = 500f;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] float m_DecayHalfLife = 1f;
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
        float m_DecayTimer;

        /// <summary>Elektron sakraganda xabar beradi: foton yutildi yoki chiqdi.</summary>
        public event Action<PhotonEvent> Transition;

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

            UpdateDecay(dt);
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
                SpawnPhoton(from, -from.normalized, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm), emitted: false);
                return;
            }
            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, -from.normalized, Hydrogen.GapEv(m_Level, m_Level + 1), emitted: false);
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            m_DecayTimer = NextDecayTime();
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

        float NextDecayTime() => (float)Hydrogen.DecayTime(m_DecayHalfLife, Random.value);

        void UpdateDecay(float dt) {
            if (m_Level == 1) return; // eng pastki daraja: tushadigan joy yo'q

            m_DecayTimer -= dt;
            if (m_DecayTimer <= 0f) Decay();
        }

        void Decay() {
            int upper = m_Level;
            int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
            Debug.Log($"Nurlanish: n = {upper} → {lower}, {Hydrogen.SeriesName(lower)} seriyasi");

            Vector2 electron = m_Electron.localPosition;
            Vector2 direction = RandomDirection();
            SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
            SetLevel(lower);
            Transition?.Invoke(new PhotonEvent(upper, lower, emitted: true));
        }

        static Vector2 RandomDirection() {
            float angle = Random.Range(0f, 2f * Mathf.PI);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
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

        void SpawnPhoton(Vector2 from, Vector2 direction, double energyEv, bool emitted) {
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
            photon.Direction = direction;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Checked = emitted; // atomning o'zi chiqargan foton qayta yutilmaydi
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
            int lower = m_Level;
            for (int upper = lower + 1; upper <= MaxLevel; upper++) {
                double gap = Hydrogen.GapEv(lower, upper);
                if (Math.Abs(energyEv - gap) < EnergyTolerance) {
                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {lower} → {upper}");
                    SetLevel(upper);
                    Transition?.Invoke(new PhotonEvent(upper, lower, emitted: false));
                    return true;
                }
            }
            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {lower} dan hech qaysi sakrashga mos emas");
            return false;
        }

        void DrawPhoton(Photon photon) {
            double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
            Color color = WavelengthColor.FromNm(wavelengthNm);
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
    }
}
```

</details>

## 4-qadam. De Broyl to'lqini: Bor qoidasi qayerdan keldi

### 4.1. Elektron ham to'lqin

04-darsda yorug'lik ham to'lqin, ham bo'lak (foton) ekanini ko'rdik. 1924 yilda fransuz fizigi **Lui de Broyl** savolni
teskari qo'ydi: to'lqin bo'lakka o'xshasa, balki **bo'laklar ham to'lqindir**? U har qanday jism uchun to'lqin
uzunligini taklif qildi:

```
to'lqin uzunligi = h / (massa × tezlik)
```

`h = 6.626e-34`, o'sha Plank doimiysi. Uch yildan keyin tajriba buni tasdiqladi: elektronlar kristalldan xuddi
to'lqindek qaytdi.

**Nega o'zimizning to'lqinimizni sezmaymiz.** 0.1 kg tosh, 3 m/s: `6.626e-34 / 0.3 = 2.2e-33` m. Bu atomdan ham
tasavvur qilib bo'lmas darajada kichik. Elektron esa juda yengil, uning to'lqini atom o'lchamida.

### 4.2. Orbitaga sig'ishi kerak

`n = 1` dagi elektron uchun (tezlik va radius 03-darsdan):

```
to'lqin uzunligi = 6.626e-34 / (9.109e-31 × 2.188e6) = 3.324e-10 m
aylana uzunligi  = 2 × π × 5.29e-11                 = 3.324e-10 m
```

**Bir xil son!** Birinchi orbitaga roppa-rosa **bitta** to'lqin sig'adi.

`n = 2` da tezlik 2 barobar kichik (to'lqin 2 barobar uzun), radius 4 barobar katta (aylana 4 barobar uzun):
`4 / 2 = 2` ta to'lqin. `n = 3` da `9 / 3 = 3` ta. Umuman, **`n`-orbitaga `n` ta to'lqin**.

Nega aynan butun son? To'lqin aylanani o'rab, o'zining boshiga qaytib keladi. Butun son marta sig'sa, uchi boshiga
aniq ulanadi va to'lqin o'zini kuchaytirib turaveradi. 2.3 marta sig'sa, har aylanishda cho'qqi boshqa joyga tushadi,
cho'qqilar chuqurliklar bilan ustma-ust kelib, bir-birini **yo'qotadi**. Bunday orbitada elektron bo'la olmaydi.

Mana 03-darsda Bor "shunday deb faraz qilaylik" degan qoida: `m × v × r = n × hbar`. U aslida "aylanaga butun son
marta to'lqin sig'sin" degani:

```
2 × π × r = n × h / (m × v)          aylana = n ta to'lqin
m × v × r = n × h / (2 × π) = n × hbar
```

(Ikkala tomonni `m × v` ga ko'paytirib, `2 × π` ga bo'ldik.)

Gitara torida ham shunday: ikki uchi mahkamlangan torda faqat butun sonli "yarim to'lqinlar" yashaydi, shuning uchun
u istalgan tovushni emas, aniq notalarni chiqaradi. Joyida tebranadigan bunday to'lqin **turg'un to'lqin** deyiladi.
Atomning energiya darajalari uning "notalari".

### 4.3. Aylana bo'ylab to'lqin chizish

02-darsda orbita nuqtalari `(cos, sin) × radius` edi, `radius` o'zgarmas. Endi radiusni burchakka qarab ozgina
o'zgartiramiz:

```
radius(burchak) = orbita radiusi + tebranish × sin(n × burchak)
```

Burchak 0 dan `2 × π` gacha borganda `n × burchak` `n` ta to'liq aylana bosib o'tadi, demak sinus `n` ta to'lqin
chizadi. `n = 2` uchun, tebranish 0.7, orbita radiusi 8:

| Burchak | `sin(2 × burchak)` | Radius |
|---|---|---|
| 0° | 0 | 8 |
| 45° | 1 | 8.7 (birinchi cho'qqi) |
| 90° | 0 | 8 |
| 135° | −1 | 7.3 (chuqurlik) |
| 180° | 0 | 8 (ikkinchi to'lqin boshlanadi) |
| 225° | 1 | 8.7 (ikkinchi cho'qqi) |

**Joyida tebranish.** `tebranish = 0.7 × cos(4 × vaqt)`: 0.7 dan −0.7 gacha borib keladi. Cho'qqilar yugurmaydi, joyida
chuqurlikka aylanib, yana cho'qqi bo'ladi. Sinus 0 bo'lgan nuqtalar (**tugunlar**) esa qimirlamaydi. Bitta tebranish
`2 × π / 4 = 1.57` soniya.

> **Halol gap.** Bu hali haqiqiy atom emas. Elektron aslida orbita bo'ylab ilon izi bo'lib yurmaydi, to'lqin tekis
> chiziqda ham emas: u yadro atrofidagi butun fazoni egallaydi. Shu bitta rasm bizga faqat "butun son qayerdan keladi"
> degan savolga javob beradi. Ekranda bir vaqtda nuqta ham, to'lqin ham bor: bu ikki xil tasvir, 06-darsda faqat
> to'lqin qoladi.

### 4.4. Kod

Faqat `BohrAtom2D.cs`. Izoh, sozlamalar va maydonlar:

```diff
     /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
     /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
-    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi (05-dars).
+    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi. Orbita bo'ylab de Broyl to'lqini:
+    /// n-orbitaga roppa-rosa n ta to'lqin sig'adi (05-dars).
     /// </summary>
     public sealed class BohrAtom2D : MonoBehaviour {
```

```diff
         const float PhotonAmplitude = 0.45f;
         const double EnergyTolerance = 0.03; // eV
+        const int WavePoints = 360;
+        const float WaveAmplitude = 0.7f;
+        const float WaveSpeed = 4f;

         [SerializeField] Transform m_Electron;
```

```diff
         [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
         [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);
+        [SerializeField] Color m_WaveColor = new Color(0.3f, 0.9f, 1f, 0.55f);

         sealed class Photon {
```

```diff
         readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
         readonly List<Photon> m_Photons = new List<Photon>();
+        LineRenderer m_Wave;
         int m_Level = 1;
         float m_Angle;
```

`Start` va `Update` da:

```diff
                 m_Orbits[level - 1] = CreateOrbit(level);
             }
+            m_Wave = CreateWave();
             SetLevel(m_Level);
             m_VisualRadius = RadiusOf(m_Level);
```

```diff
             UpdateDecay(dt);
             UpdatePhotons(dt);
+            UpdateWave();
         }

```

`CreateOrbit` dan keyin ikkita yangi funksiya:

```diff
             }
             return line;
+        }
+
+        LineRenderer CreateWave() {
+            GameObject wave = new GameObject("De Broglie wave");
+            wave.transform.SetParent(transform, false);
+
+            LineRenderer line = wave.AddComponent<LineRenderer>();
+            line.sharedMaterial = m_LineMaterial;
+            line.useWorldSpace = false;
+            line.loop = true;
+            line.widthMultiplier = 0.1f;
+            line.startColor = m_WaveColor;
+            line.endColor = m_WaveColor;
+            line.positionCount = WavePoints;
+            return line;
+        }
+
+        void UpdateWave() {
+            float swing = WaveAmplitude * Mathf.Cos(WaveSpeed * Time.time);
+            float step = 2f * Mathf.PI / WavePoints;
+            for (int i = 0; i < WavePoints; i++) {
+                float angle = i * step;
+                float radius = m_VisualRadius + swing * Mathf.Sin(m_Level * angle);
+                m_Wave.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
+            }
         }

```

- **`CreateWave`** `CreateOrbit` ga o'xshaydi, lekin nuqtalarini qo'ymaydi: ular har kadrda o'zgaradi, ularni
  `UpdateWave` qo'yadi.
- **`WavePoints = 360`**: har darajaga bitta nuqta. `n = 6` da bitta to'lqinga `360 / 6 = 60` nuqta tushadi, silliq.
- **`m_VisualRadius`**: to'lqin ham elektron bilan birga yangi orbitaga silliq suzadi.

### 4.5. Ishga tushirib ko'ring

- **Play**. `n = 1` da to'lqin sal siljigan aylanaga o'xshaydi va tepaga-pastga tebranadi: bitta to'lqin aylananing
  yarmini tashqariga, yarmini ichkariga suradi.
- **Decay Half Life** ni `1000` qilib, strelka bilan `n = 2, 3, 6` ga chiqing va tashqariga chiqqan **do'ngliklarni
  sanang**: 2, 3 va 6 ta. Cho'qqilar soni doim `n` ga teng.
- Uni 1 ga qaytaring va lazer (93.7) bilan butun manzarani tomosha qiling: yutilish, kaskad, fotonlar, spektr va to'lqin
  birga.

Unity'da tekshirdim: hamma qadamda 0 xato, 0 ogohlantirish; `n = 1, 2, 3, 6` uchun rasmni ko'rdim, do'ngliklar soni mos.
Play'ni ikkinchi marta bosganda hammasi toza boshlanadi (`n = 1`, fotonlar yo'q). Mac'da tekshira olmadim.

<details>
<summary>Shu qadamdan keyingi to'liq <code>BohrAtom2D.cs</code> (solishtirish uchun)</summary>

```csharp
using System;
using System.Collections.Generic;
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace AtomSim.Bohr {
    /// <summary>
    /// Vodorod atomining Bor modeli, 2D: oltita orbita va n-orbitada aylanayotgan elektron.
    /// Yuqori va pastki strelka n ni o'zgartiradi; energiya va haqiqiy radius Console'ga yoziladi.
    /// Burchak tezligi 1 / n³ ga proporsional. Orbitalar chizmada bir xil oraliqda turadi,
    /// haqiqiy radius esa n × n ga o'sadi (03-dars).
    /// Sichqoncha bosilgan joydan yadroga qarab foton uchadi; elektron uni faqat energiyasi
    /// ikki daraja orasidagi farqqa mos kelsa yutadi (04-dars).
    /// Yuqoridagi elektron o'zi pastga tushadi va foton chiqaradi. Orbita bo'ylab de Broyl to'lqini:
    /// n-orbitaga roppa-rosa n ta to'lqin sig'adi (05-dars).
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
        const int WavePoints = 360;
        const float WaveAmplitude = 0.7f;
        const float WaveSpeed = 4f;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] Material m_PhotonMaterial;
        [SerializeField] float m_LaserWavelengthNm = 500f;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] float m_RadiusHalfLife = 0.1f;
        [SerializeField] float m_DecayHalfLife = 1f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);
        [SerializeField] Color m_WaveColor = new Color(0.3f, 0.9f, 1f, 0.55f);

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
        LineRenderer m_Wave;
        int m_Level = 1;
        float m_Angle;
        float m_VisualRadius;
        float m_DecayTimer;

        /// <summary>Elektron sakraganda xabar beradi: foton yutildi yoki chiqdi.</summary>
        public event Action<PhotonEvent> Transition;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            m_Wave = CreateWave();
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

            UpdateDecay(dt);
            UpdatePhotons(dt);
            UpdateWave();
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
                SpawnPhoton(from, -from.normalized, Hydrogen.PhotonEnergyEv(m_LaserWavelengthNm), emitted: false);
                return;
            }
            if (m_Level == MaxLevel) {
                Debug.Log($"n = {MaxLevel}: bizning modelda undan yuqori daraja yo'q");
                return;
            }
            SpawnPhoton(from, -from.normalized, Hydrogen.GapEv(m_Level, m_Level + 1), emitted: false);
        }

        Vector2 ScreenToAtomPlane(Vector2 screenPoint) {
            Ray ray = Camera.main.ScreenPointToRay(screenPoint);
            float t = (transform.position.z - ray.origin.z) / ray.direction.z;
            Vector3 world = ray.origin + ray.direction * t;
            return transform.InverseTransformPoint(world);
        }

        void SetLevel(int level) {
            m_Level = Mathf.Clamp(level, 1, MaxLevel);
            m_DecayTimer = NextDecayTime();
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

        float NextDecayTime() => (float)Hydrogen.DecayTime(m_DecayHalfLife, Random.value);

        void UpdateDecay(float dt) {
            if (m_Level == 1) return; // eng pastki daraja: tushadigan joy yo'q

            m_DecayTimer -= dt;
            if (m_DecayTimer <= 0f) Decay();
        }

        void Decay() {
            int upper = m_Level;
            int lower = Random.Range(1, upper); // 1 dan upper - 1 gacha
            Debug.Log($"Nurlanish: n = {upper} → {lower}, {Hydrogen.SeriesName(lower)} seriyasi");

            Vector2 electron = m_Electron.localPosition;
            Vector2 direction = RandomDirection();
            SpawnPhoton(electron + direction * PhotonLength, direction, Hydrogen.GapEv(lower, upper), emitted: true);
            SetLevel(lower);
            Transition?.Invoke(new PhotonEvent(upper, lower, emitted: true));
        }

        static Vector2 RandomDirection() {
            float angle = Random.Range(0f, 2f * Mathf.PI);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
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

        LineRenderer CreateWave() {
            GameObject wave = new GameObject("De Broglie wave");
            wave.transform.SetParent(transform, false);

            LineRenderer line = wave.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;
            line.widthMultiplier = 0.1f;
            line.startColor = m_WaveColor;
            line.endColor = m_WaveColor;
            line.positionCount = WavePoints;
            return line;
        }

        void UpdateWave() {
            float swing = WaveAmplitude * Mathf.Cos(WaveSpeed * Time.time);
            float step = 2f * Mathf.PI / WavePoints;
            for (int i = 0; i < WavePoints; i++) {
                float angle = i * step;
                float radius = m_VisualRadius + swing * Mathf.Sin(m_Level * angle);
                m_Wave.SetPosition(i, new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius);
            }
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

        void SpawnPhoton(Vector2 from, Vector2 direction, double energyEv, bool emitted) {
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
            photon.Direction = direction;
            photon.EnergyEv = energyEv;
            photon.Alive = true;
            photon.Checked = emitted; // atomning o'zi chiqargan foton qayta yutilmaydi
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
            int lower = m_Level;
            for (int upper = lower + 1; upper <= MaxLevel; upper++) {
                double gap = Hydrogen.GapEv(lower, upper);
                if (Math.Abs(energyEv - gap) < EnergyTolerance) {
                    Debug.Log($"Yutildi: {energyEv:F2} eV, n = {lower} → {upper}");
                    SetLevel(upper);
                    Transition?.Invoke(new PhotonEvent(upper, lower, emitted: false));
                    return true;
                }
            }
            Debug.Log($"O'tib ketdi: {energyEv:F2} eV, n = {lower} dan hech qaysi sakrashga mos emas");
            return false;
        }

        void DrawPhoton(Photon photon) {
            double wavelengthNm = Hydrogen.PhotonWavelengthNm(photon.EnergyEv);
            Color color = WavelengthColor.FromNm(wavelengthNm);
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
    }
}
```

</details>

## Nima buzilsa nima bo'ladi

Hammasini Unity'da ataylab buzib, o'lchadim:

| O'zgarish | Natija | Xabar bormi |
|---|---|---|
| `using Random = UnityEngine.Random;` yo'q | kompilyatsiya bo'lmaydi | `CS0104: 'Random' is an ambiguous reference...` |
| `Checked = emitted` o'rniga `Checked = false` | atom o'z fotonini qayta yutadi va yana ko'tariladi: 40 tushishdan 20 tasida | faqat `Yutildi: ...` |
| `UpdateDecay` da `if (m_Level == 1) return;` yo'q | tinch atom ham "tushadi": `n = 1 → 1`, energiyasi nol foton | `Foton: 0.00 eV, Infinity nm`, 5 soniyada 7 marta |
| `SetLevel` da `m_DecayTimer = NextDecayTime();` yo'q | taymer doim tugagan: elektron har kadrda bir pog'ona tushadi, `3 → 2` va `2 → 1` ketma-ket ikki kadrda | yo'q |
| `Transition?.Invoke` o'rniga `Transition.Invoke`, `Spectrum` o'chirilgan | elektron tushadi, lekin har tushishda xato | `NullReferenceException` |
| `SpectrumStrip` da `OnDisable` (`-=`) yo'q, `Spectrum` Play paytida o'chirib tashlangan (Delete) | atom yo'q obyektga xabar yuboradi | ko'rinadigan foton chiqqanda `MissingReferenceException: ... 'SpectrumStrip' has been destroyed...` |
| `Spectrum` da **Atom** maydoni bo'sh | spektrga hech narsa chizilmaydi | Play boshida `NullReferenceException`, `SpectrumStrip.OnEnable` qatorida |
| `Math.Log(..., 2)` o'rniga `Math.Log(...)` | kutishlar 0.69 barobar qisqa, ko'zga bilinmaydi | kompilyator jim, 21 testdan 4 tasi yiqiladi |

## Git

```
git add .
git status
git commit -m "Lesson 05: spontaneous emission, spectrum strip, de Broglie wave"
git push
```

`git status` da yangi: `PhotonEvent.cs`, `SpectrumStrip.cs`, `WavelengthColor.cs` va ularning `.meta` lari. O'zgargan:
`BohrAtom2D.cs`, `Hydrogen.cs`, `HydrogenTests.cs`, `AtomSimulation.unity`.

## Ixtiyoriy tajribalar

1. **Sig'maydigan to'lqin.** `UpdateWave` da `m_Level * angle` ni vaqtincha `(m_Level + 0.3f) * angle` qiling va
   elektronga qarang. Aylananing o'ng tomonida (burchak 0) to'lqinning uchi boshiga ulanmaydi: **uzilish** (keskin
   sakrash) paydo bo'ladi. Unity'da o'lchadim: `n = 2` da birinchi nuqta radiusi 8.00, oxirgisiniki
   7.36. Tabiat aynan shunday orbitalarni taqiqlaydi. Oxirida qaytaring.
2. **Yettinchi daraja.** Vodorodning ko'rinadigan chiziqlari aslida to'rtta emas: `7 → 2` ni qo'lda hisoblang
   (`E(7) = −13.606 / 49`). Javob: `−0.278 − (−3.401) = 3.124` eV, `1239.84 / 3.124 = 396.9` nm, ko'rinish chegarasidagi
   binafsha. Bizning model 6 da to'xtagani uchun u yo'q.

## Lug'at

| So'z | Ma'nosi |
|---|---|
| o'z-o'zidan nurlanish | elektron o'zi pastga tushib, foton chiqarishi |
| kaskad | bir necha pog'ona orqali ketma-ket tushish |
| yarim yemirilish vaqti | ko'p atomning yarmi tushib bo'ladigan vaqt |
| logarifm, `log2(x)` | `x` ni olish uchun 2 ni necha marta ko'paytirish kerak; manfiy bo'lsa, yarimlash |
| katta sonlar qoidasi | tajriba soni oshgani sari ulush kutilganiga yaqinlashadi |
| seed | tasodifiy ketma-ketlikning boshlang'ich soni; bir xil seed, bir xil natija |
| nurlanish chiziqlari | atom chiqaradigan aniq to'lqin uzunliklari, uning "barmoq izi" |
| seriya | bitta pastki darajaga tushishlar guruhi: Layman 1, Balmer 2, Pashen 3 |
| de Broyl to'lqini | har bir zarraning to'lqini, uzunligi `h / (m × v)` |
| turg'un to'lqin, tugun | joyida tebranadigan to'lqin / uning qimirlamaydigan nuqtasi |
| `Random.value`, `Random.Range` | 0–1 orasidagi / berilgan oraliqdagi tasodifiy son (butun sonlarda oxirgisi kirmaydi) |
| `using X = Y;` | taxallus: shu faylda `Y` ni `X` deb chaqirish |
| `event`, `Action<T>` | obuna bo'lish mumkin bo'lgan xabar / `T` qabul qiladigan funksiya turi |
| `+=`, `-=` (event bilan) | obuna bo'lish / bekor qilish |
| `?.` | faqat `null` bo'lmasa chaqir |
| `OnEnable`, `OnDisable` | komponent yoqilganda / o'chirilganda Unity chaqiradigan funksiyalar |
| `struct` | qiymat turi: nusxasi ko'chiriladi, manzili emas |
| konstruktor | `new` bilan yaratilganda maydonlarni to'ldiradigan funksiya |
| `Dictionary<K, V>` | kalit bo'yicha qiymatni tez topadigan lug'at |
| `out` | funksiya javobni shu o'zgaruvchiga yozadi |
| `switch` ifodasi | qiymatga qarab natijalardan birini tanlash |

## Keyingi dars

II qism tugadi: Bor modeli vodorodning energiyasini va ranglarini to'g'ri aytadi. Lekin u ikki elektronli geliydayoq
ishlamay qoladi, "elektron aniq shu orbitada" degan tasavvur ham noto'g'ri. 06-darsda orbitalarni tashlab, elektronni
**to'lqin funksiyasi** bilan tasvirlaymiz: "elektron qayerda?" o'rniga "uni qayerda topish ehtimoli qancha?" deb so'raymiz.
Shu darsdagi tasodif va to'lqin aynan o'sha yerda birlashadi.

Shu dars tugagach yozing. Xohlasangiz, ishingizni ko'rib chiqaman.

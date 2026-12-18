# 02-video. Yorug'lik chizamiz: orbitalar, birinchi shader va Bloom

Asosi: [02-dars](../02-yoruglik-chizamiz.md). Belgilar [README](README.md) da tushuntirilgan.

**Video oxirida tomoshabinda**: oltita orbita chiziq bo'lib chizilgan, joriy orbita yorqin; yadro va elektron o'zi
porlab turgan nurga aylangan; Bloom nurni atrofga yoyadi; MSAA tufayli ingichka chiziqlar kichik Game oynasida ham
uzilmaydi.

**Kod darsdagi bilan bir xil**, u allaqachon K&R uslubida. Shuning uchun bu yerda takrorlanmagan: har bir sahnada
darsning qaysi bo'limidan olish yozilgan. Yozish paytida darsni ikkinchi ekranda (iPad, telefon) oching.

**Darsdan farqlari**:

- Darsning boshidagi "01-darsdagi faylingiz haqida" qismi videoda yo'q.
- Bir nechta **ixtiyoriy namoyish** qo'shildi: ataylab buzib, natijasini ko'rsatish (materialsiz chiziq, shader'dagi
  nuqtali vergul, UV'siz porlash). Natijalari darsning "Nima buzilsa" jadvalida o'lchangan. Vaqt bo'lmasa, tashlab
  keting.
- MSAA (darsda keyin qo'shilgan 5-qadam) videoda oddiy E qismi.
- Kod muharriri Rider emas, **VS Code** (00-video, C1–C3).

**Yozishdan oldin**:

- `.shader` faylni VS Code'da bir marta ochib ko'ring. C# kengaytmasi shader tilini tanimaydi, matn rangsiz,
  oddiy matn bo'lib chiqishi mumkin (tekshirilmagan). Shunday bo'lsa, Extensions'da (**Cmd+Shift+X**) "ShaderLab"
  yoki "HLSL" deb qidirib, ranglab ko'rsatadigan kengaytmani tanlang va B5 da bir gap bilan ayting. Rangsiz ham
  shader ishlaydi, faqat videoda o'qish qiyinroq.

- Video loyihasi 01-videoning oxiridagi holatda (kamera `z = -55`).
- **Hook uchun "oldin" kadrini hoziroq yozing**, hech narsa o'zgartirmasdan: Play, ikkita plastmassa shar,
  orbitalar ko'rinmaydi. "Keyin" kadrini video oxirida yozasiz.
- `Assets/Settings/PC_RPAsset` da **Anti Aliasing (MSAA)** ni ko'ring: `Disabled` bo'lishi kerak (shablonda shunday
  edi). Allaqachon `4x` bo'lsa, E1 dan oldin uni `Disabled` qilib, muammoni shunday ko'rsatasiz.
- `QO'L` kadrlari uchun: tanga va qog'oz (A3), ikkita telefon fonari (B4), ixtiyoriy katak daftar (E2).

---

## Qism A. Orbitalarni chizamiz (~16 daq)

### A1. Hook (~0:30)

**KADR**: EKRAN: "oldin" va "keyin" kadrlari yonma-yon yoki ketma-ket.

**MATN**:

> Oldingi videoning oxirida atomimiz shunday edi: ikkita plastmassa shar. Bugungi videoning oxirida esa shunday
> bo'ladi: orbitalar chizilgan, yadro va elektron o'zi nur sochib turibdi, nur esa atrofga yoyiladi. Buning uchun
> birinchi marta videokarta uchun dastur, ya'ni **shader** yozamiz.

### A2. Bugun nima qilamiz (~1 daq)

**KADR**: KAMERA.

**MATN**:

> Atomimizda ikkita kamchilik bor. Birinchisi: orbitalar ko'rinmaydi, elektron qayerda aylanishini faqat tasavvur
> qilamiz. Ikkinchisi: sharlar plastmassa o'yinchoqqa o'xshaydi. Ular o'zlari nur sochmaydi, ularni chiroq yoritib
> turibdi.
>
> Bugun to'rt ish qilamiz: oltita orbitani ingichka chiziq qilib chizamiz; ikkita o'z shader'imizni yozamiz; yadro va
> elektronni porlab turgan nuqtalarga aylantiramiz; va Unity'ning **Bloom** effekti bilan nurni atrofga yoyamiz.
> Keyingi videolardagi fotonlar va elektron buluti ham shu uchta narsaga tayanadi: shader, ranglarni qo'shish va
> yorqinlik.

### A3. Kompyuter doirani qanday chizadi (~2 daq)

**KADR**: QO'L (qog'oz, tanga, qalam, chizg'ich), keyin GRAFIKA `G02-1`.

**MATN**:

> Videokarta egri chiziqni egri holida chiza olmaydi. U faqat uchta narsani biladi: nuqta, to'g'ri kesma va
> uchburchak. Shuning uchun doira ko'p burchakli shakl bilan almashtiriladi.
>
> Tangani qog'ozga qo'yib, chetini qalam bilan oltita joyda nuqtalayman. Qo'shni nuqtalarni chizg'ich bilan
> tutashtiraman: olti burchak, asalari uyasidek. Nuqtalar ko'p bo'lsa, ko'z uni doiradan ajrata olmaydi.
>
> Nuqtalarni qayerga qo'yishni bilamiz: burchakni kosinus va sinus doiradagi nuqtaga aylantiradi, radiusga
> ko'paytirsak, kerakli kattalikdagi doira chiqadi. Faqat endi bitta emas, **N** ta nuqta kerak va ular doira bo'ylab
> teng taqsimlanadi. To'liq aylana 6.2832 radian, demak qo'shni nuqtalar orasidagi qadam 6.2832 bo'lingan N ga.
>
> N = 6 bo'lsa, qadam 1.0472 radian, ya'ni 60 gradus. Nuqtalar: 0, 60, 120, 180, 240, 300 gradusda. 360 gradus
> kerak emas: u 0 gradusning o'zi. Oxirgi nuqtani birinchisiga ulash kerak, buni chiziq sozlamasi qiladi.

**MONTAJ**: `qadam = 2 × π / N`, `i-nuqta = (cos(i × qadam) × r, sin(i × qadam) × r, 0)`.

### A4. Nechta nuqta yetadi (~2 daq)

**KADR**: GRAFIKA `G02-2`.

**MATN**:

> Ikki qo'shni nuqta orasidagi to'g'ri kesma doiradan biroz ichkarida o'tadi. Eng katta farq kesmaning o'rtasida.
> Hisoblaymiz.
>
> Markazdan kesmaning o'rtasiga chiziq tortamiz. U nuqtalar orasidagi burchakni teng ikkiga bo'ladi, yarim burchak
> pi bo'lingan N ga. To'g'ri burchakli uchburchak chiqdi: gipotenuzasi radius r, kesmaning o'rtasigacha masofa esa
> "qancha oldinga", ya'ni r karra kosinus. Doira esa markazdan aniq r uzoqlikda. Farq:
>
> farq = r − r × cos(pi / N).
>
> Eng katta orbita, r = 24. N = 6 da yarim burchak 30 gradus, kosinusi 0.866. 24 karra (1 minus 0.866): **3.2
> birlik**. Ekranda bu qancha? Oldingi videodagi formula: kamera 55 da bo'lsa, ekranga 63.5 birlik balandlik sig'adi.
> Ekran 1080 piksel bo'lsa, 1 birlik 17 piksel. 3.2 birlik esa **55 piksel**: juda ko'zga tashlanadi.
>
> 32 nuqtada farq 2 piksel. 160 nuqtada esa pikselning o'ndan biridan ham kichik, ko'z uni hech qachon sezmaydi. Biz
> **160** ni olamiz. Kompyuter uchun bu arzon: 6 orbita karra 160, 960 nuqta.

**MONTAJ**: jadval `N | farq`: `6 | 3.2 birlik = 55 px`, `12 | 0.82 = 14 px`, `32 | 0.12 = 2 px`,
`160 | 0.0046 = 0.08 px`.

### A5. `for`: bir ishni ko'p marta takrorlash (~2 daq)

**KADR**: KAMERA, GRAFIKA `G02-3`.

**MATN**:

> Bizga 6 orbita va har birida 160 nuqta kerak. Bir xil qatorni 960 marta yozmaymiz, kompyuterga "takrorla" deymiz.
> Buning uchun **`for` sikli** bor.
>
> `for (int level = 1; level <= MaxLevel; level++)`. Qavs ichida uch qism. **Boshlanish**: hisoblagich `level`,
> birinchi qiymati 1. **Shart**: `level` 6 dan oshmasa, ichidagi ish yana bajariladi. **Qadam**: har safar `level` ga
> 1 qo'shiladi, `++` shuni bildiradi.
>
> Zinadan chiqishga o'xshaydi: "birinchi pog'onadan boshla, oltinchidan oshmaguningcha chiq, har safar bir pog'ona
> ko'taril". 1, 2, 3, 4, 5, 6 da ish bajariladi. 7 da shart noto'g'ri, sikl tugaydi.
>
> Nuqtalar uchun ikkinchi sikl 0 dan boshlanadi: 0 dan 159 gacha, jami 160 marta. Shartda "kichik" belgisi turadi,
> "kichik yoki teng" emas. Aks holda 161-nuqta paydo bo'lardi, unga esa joy yo'q.

**MONTAJ**: `G02-3`: zinapoya, har pog'onada `level = 1..6`, 7-pog'onada "to'xta".

### A6. GameObject'ni koddan yaratish va LineRenderer (~2.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-4`.

**MATN**:

> O'tgan safar obyektlarni Hierarchy'da qo'lda yaratdik. Oltita orbitani qo'lda yaratib, har biriga 160 nuqta
> kiritish og'ir ish. Kod buni bir zumda qiladi. Editor'dagi har bir amalning kodda juftligi bor: **Create Empty**
> bu `new GameObject`; obyektni `Atom` ichiga sudrash bu `SetParent`; **Add Component** bu `AddComponent`.
>
> Bu obyektlar `Start` ichida, ya'ni Play bosilganda yaratiladi va Play tugashi bilan yo'qoladi. Sahna fayliga hech
> narsa yozilmaydi, har safar kod ularni qaytadan quradi.
>
> Chiziqni **LineRenderer** komponenti chizadi: u nuqtalarni ketma-ket tutashtirib, kameraga qaragan lenta yasaydi.
> Bizga kerakli sozlamalari: nechta nuqta; har bir nuqtaning joyi; **loop**, ya'ni oxirgi nuqtani birinchisiga ulash;
> nuqtalar `Atom` ga nisbatan, local; lentaning eni; va material.
>
> Material majburiy. Materialsiz chiziq pushti-binafsha bo'ladi. Unity bu rangni "material yo'q yoki shader
> ishlamayapti" degan ogohlantirish sifatida ishlatadi. Bu rangni eslab qoling, shader yozganda ko'p uchraydi.

**MONTAJ**: `G02-4`: chapda Editor amali, o'ngda kod qatori, uch juft.

### A7. Kod (~3 daq)

**KADR**: EKRAN (VS Code).

**AMAL**: `ElectronOrbit.cs` ni **to'liq** almashtiring (**Cmd+A**, keyin joylang): darsning **1.6-bo'limidagi**
fayl. Farqli joylarini birma-bir belgilab ko'rsating: `OrbitPoints`, `m_LineMaterial`, `Start`, `CreateOrbit`.

**MATN**:

> Bu safar o'zgarish ko'p, shuning uchun faylni to'liq almashtiramiz. Farqlarini ko'ramiz.
>
> `const int OrbitPoints = 160`: har bir orbitadagi nuqtalar soni.
>
> `m_LineMaterial`: chiziq materiali, xuddi elektron kabi Inspector'dan beramiz.
>
> `Start` endi xabar yozmaydi, `for` bilan oltita orbita yaratadi.
>
> `CreateOrbit`: bitta orbitani yaratadi. Yangi GameObject, nomi `Orbit n=` va raqami. `SetParent`: `Atom` ning bolasi
> qilamiz. `AddComponent<LineRenderer>`: chiziq komponenti. Keyin sozlamalar: material, local nuqtalar, loop, eni
> 0.1.
>
> Radius n karra 4, xuddi elektronniki kabi. Qadam: 2 karra pi bo'lingan 160, `Mathf.PI` bu pi soni. Ichki `for`
> har bir nuqtani kosinus va sinus bilan doiraga qo'yadi.

**MONTAJ**: har bir aytilgan qatorga yaqinlashtiring.

### A8. Material (~2 daq)

**KADR**: EKRAN.

**AMAL**:

1. *Ixtiyoriy namoyish*: material bermasdan **Play**: oltita pushti-binafsha doira. Play'dan chiqing.
2. `Assets/AtomSim/Materials` → **Create → Material**, nomi `OrbitLine`. **Shader**: **Universal Render Pipeline →
   Unlit**. Rangi oq qoladi.
3. `Atom` → Electron Orbit → **Line Material** maydoniga `OrbitLine` ni sudrang. **Cmd+S**.

**MATN**:

> Avval materialni bermasdan Play'ni bosaman. Mana o'sha pushti-binafsha rang: Unity "material yo'q" deyapti. Xato
> xabari ham yo'q, shuning uchun bu rangni tanib olish muhim.
>
> Material yaratamiz, `OrbitLine`. Shader'ini URP'ning **Unlit** iga o'zgartiramiz. "Unlit" yoritilmagan degani:
> yorug'likka qaramaydi, hamma joyi bir xil rangda. Chiziq uchun shu kerak. Komponentdagi **Line Material**
> maydoniga tashlaymiz va saqlaymiz.

### A9. Play (~2.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. **Play**: oltita oq doira. Strelkalar bilan elektronni boshqa orbitaga o'tkazing.
2. Play paytida Hierarchy: `Atom` ichida `Orbit n=1` ... `Orbit n=6`. `Orbit n=1` → Line Renderer → **Positions**:
   160 element. **Element 0** `(4, 0, 0)`, **Element 40** `(0, 4, 0)`. **Loop** belgilangan.
3. Element 40 ning `X` maydonidagi `-1.748456e-07` kabi sonni ko'rsating.
4. Play'dan chiqing: orbitalar Hierarchy'dan yo'qoladi.

**MATN**:

> Play. Atom atrofida oltita ingichka oq doira, radiuslari 4, 8, 12, 16, 20, 24. Elektron birinchisida aylanyapti.
>
> Hierarchy'ga qarang: `Atom` ichida oltita yangi obyekt, ularni kod yaratdi. Birinchisini tanlaymiz. Positions
> ichida 160 element. 0-element (4, 0, 0): burchak nol. 40-element (0, 4, 0). Nega? 40 karra qadam, 40 karra 0.0393,
> 1.5708 radian, ya'ni 90 gradus: strelka tik yuqoriga.
>
> Bu yerda X maydonida g'alati son bor: minus 1.748 va `e-07`. `e-07` "vergulni 7 xona chapga sur" degani: minus
> 0.0000001748, amalda nol. Kompyuter pi ni cheksiz aniqlikda saqlay olmaydi, shuning uchun 90 gradusning kosinusi
> aniq nol emas, juda kichik son chiqadi. Bu xato emas.
>
> Play'dan chiqamiz: oltita orbita yo'qoldi. Keyingi Play'da kod ularni qaytadan quradi.

**MONTAJ**: orbitalar ingichka. Game oynasi kichik bo'lsa, ular uzuq-uzuq ko'rinishi mumkin. Shunday bo'lsa, MATN ga
qo'shing: "Chiziqlar biroz uzuq ko'rinyapti. Sababi qiziq, buni videoning oxirida tuzatamiz."

### A10. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Orbitalar bor, lekin hammasi bir xil oq. Keyingi qismda birinchi shader'imizni yozamiz va elektron turgan orbitani
> yorqin qilamiz.

---

## Qism B. Birinchi shader (~20 daq)

### B1. CPU, GPU va shader (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-5`.

**MATN**:

> Kompyuterda ikki xil "ishchi" bor. **CPU**, protsessor: bir nechta juda aqlli ishchi. Bizning C# kodimiz shu yerda
> ishlaydi. **GPU**, videokarta: minglab oddiy ishchi. Har biri bitta kichik ishni qiladi, lekin hammasi bir vaqtda.
> Masalan, ekrandagi 2 million pikselning har biri uchun "qaysi rang?" degan savolga bir paytda javob topadi.
>
> **Shader** bu GPU'da ishlaydigan kichik dastur. Har bir materialda shader bor. Shu paytgacha Unity'ning tayyor
> shader'larini ishlatdik, endi o'zimiznikini yozamiz. Shader **HLSL** tilida yoziladi, u C# ga o'xshaydi: o'sha
> `float`, `return`, jingalak qavslar va nuqtali vergul.

### B2. Uchburchakdan piksellargacha (~2.5 daq)

**KADR**: GRAFIKA `G02-6` (zanjir bosqichma-bosqich yonadi).

**MATN**:

> GPU har bir obyektni bir xil yo'l bilan chizadi. Besh bosqich.
>
> Birinchi: **mesh**, obyektning shakli: uchlar, inglizchasi *vertex*, va ulardan tuzilgan uchburchaklar.
> LineRenderer bizning 160 nuqtamizdan o'zi lenta yasaydi, har bir bo'lagi ikkita uchburchak.
>
> Ikkinchi: **vertex shader**. Har bir uch uchun bir marta ishlaydi va uning ekrandagi joyini topadi. Kamera qayerda,
> FOV qancha, oldingi videodagi tangens ham shuning ichida.
>
> Uchinchi: **rasterlash**. GPU har bir uchburchak ekranning qaysi piksellarini qoplashini o'zi topadi. Bu qismni biz
> yozmaymiz.
>
> To'rtinchi: **fragment shader**. Har bir piksel uchun bir marta ishlaydi va uning rangini qaytaradi.
>
> Beshinchi: **aralashtirish**. Yangi rang ekranda turgan rang bilan qanday birlashadi. Buni ham GPU qiladi, biz faqat
> qoidasini aytamiz.
>
> Biz ikkinchi va to'rtinchi bosqichni yozamiz. Ular ikkita funksiya bo'ladi: `Vert` va `Frag`.

### B3. Rang bu uchta son (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-7`.

**MATN**:

> 00-videoda ko'rdik: piksel uchta mitti chiroq, qizil, yashil va ko'k. Shader'da har birining kuchi 0 dan 1 gacha
> son: 0 o'chiq, 1 to'liq yoniq. Hammasi 0: qora. Hammasi 1: oq. Qizil va yashil 1, ko'k 0: sariq. Hammasi 0.5:
> kulrang.
>
> Yadroning rangi `FF7040` ham shunday uchta son: `FF` 255, ya'ni 1. `70` 112, ya'ni 0.44. `40` 64, ya'ni 0.25.
>
> Unity'da to'rtinchi son ham bor, **alpha**. Odatda u shaffoflikni bildiradi. Bizning shader'da u yorqinlik
> ko'paytuvchisi bo'ladi: alpha 0.35 bo'lsa, chiziq 35 foiz yorqinlikda.
>
> Bitta nozik joy: Unity rangni shader'ga berishdan oldin biroz o'zgartiradi, o'rtadagi qiymatlar kichrayadi. Bu
> ko'zimiz yorqinlikni qanday sezishiga bog'liq, kursning keyingi qismida batafsil ko'ramiz. Hozircha shuni bilish
> yetadi: Inspector'da tanlagan rangingiz ekranda o'sha rang bo'lib chiqadi.

### B4. Yorug'likni qo'shish (~2.5 daq)

**KADR**: QO'L (qorong'i xonada ikkita telefon fonarini devorga tutasiz), keyin KAMERA.

**MATN**:

> Devorga ikkita fonar tutaman. Ular ustma-ust tushgan joy yorqinroq: yorug'lik **qo'shiladi**. Qizil va yashil fonar
> ustma-ust tushsa, sariq dog' chiqardi.
>
> Shader'ga ham shunday qilishni aytamiz: `Blend One One`. Yangi piksel = shader rangi karra 1 qo'shuv ekranda turgan
> rang karra 1. Bu **qo'shiluvchi aralashtirish**. Sonlar bilan: fon (0.008, 0.008, 0.016), xira orbita (0.06, 0.075,
> 0.12). Qo'shamiz: (0.068, 0.083, 0.136).
>
> Uchta qulayligi bor. Birinchisi: **qora hech narsa qo'shmaydi**, nol qo'shsangiz son o'zgarmaydi. Demak shaklning
> qora qismlari ko'rinmaydi, alohida shaffoflik kerak emas. Bu keyingi qismda juda asqotadi. Ikkinchisi: ustma-ust
> tushgan nur yorqinroq, xuddi haqiqiy yorug'likdagidek. Uchinchisi: qaysi chiziq oldin chizilganining farqi yo'q,
> chunki a qo'shuv b teng b qo'shuv a.
>
> Yana ikki sozlama. **`ZWrite Off`**: GPU'da "kim kameraga yaqinroq" degan daftar bor, inglizchasi *depth buffer*.
> Odatda har bir obyekt unga yozadi, shunda orqadagi narsa oldingisini to'smaydi. Nur hech narsani to'smaydi, shuning
> uchun daftarga yozmaymiz. **`Cull Off`**: uchburchakning ikkala tomonini ham chizamiz. Odatda GPU orqasi bilan
> turgan uchburchakni tashlab yuboradi.

**MONTAJ**: qo'shish hisobi ekranda ustun ko'rinishida.

### B5. Shader fayli (~5 daq)

**KADR**: EKRAN (Unity, keyin VS Code), GRAFIKA `G02-8`.

**AMAL**:

1. `Assets/AtomSim` → **Create → Folder** `Shaders`. Ichida **Create → Shader → URP Unlit Shader**, nomi
   `AdditiveLine`.
2. VS Code'da oching, hammasini o'chirib, darsning **2.5-bo'limidagi** matnni joylang, saqlang.
3. Faylni qism-qism belgilab tushuntiring.

**MATN**:

> `Shaders` papkasi va unda URP Unlit Shader, nomi `AdditiveLine`. Unity namunaviy shader yaratdi. VS Code'da ochib,
> o'rniga o'zimiznikini qo'yamiz. Uzun matn, yozib o'tirmayman, u GitHub'da bor. Qism-qism ko'ramiz.
>
> Fayl ikki qavatdan iborat. Tashqi qavat **ShaderLab**: Unity'ning o'z tili, shader haqida "pasport". Ichki qavat,
> `HLSLPROGRAM` va `ENDHLSL` orasida, **HLSL**: GPU bajaradigan kodning o'zi.
>
> Pasport qismi. `Shader "AtomSim/AdditiveLine"`: nomi, material'ning ro'yxatida `AtomSim` papkasi ichida chiqadi.
> `Properties`: Inspector'da ko'rinadigan maydonlar. Bizda bitta, `_Intensity`, yorqinlik, boshlang'ich qiymati 1.
> `Tags` ichidagi `Queue = Transparent`: "bu obyektni oddiy obyektlardan keyin chiz". `Pass`: bitta chizish. Va
> tanish uch qator: `Blend One One`, `ZWrite Off`, `Cull Off`.
>
> HLSL qismi. `pragma` qatorlari: vertex shader `Vert` funksiyasida, fragment shader `Frag` da. `include`: URP'ning
> tayyor funksiyalarini ulaydi, C# dagi `using` kabi. `CBUFFER`: material'dagi sonlar shu yerga keladi. `Properties`
> dagi har bir maydon bu yerda **xuddi shu nom** bilan yoziladi, aks holda qiymat yetib bormaydi.
>
> `float4`: to'rtta son, C# dagi `Vector4` kabi. `half4` ham to'rtta son, faqat kamroq aniqlikda: rangga shu yetadi
> va tezroq.
>
> `struct Attributes`: har bir uch mesh'dan nima olib keladi. Bizga ikkitasi kerak: joyi va rangi. Ikki nuqtadan
> keyingi `POSITION` va `COLOR` **semantika**: GPU'ga "bu maydonda nima bor" degan yorliq. LineRenderer'ga beradigan
> rangimiz aynan `COLOR` ga tushadi.
>
> `struct Varyings`: vertex shader fragment shader'ga nima uzatadi: ekrandagi joy va rang.
>
> `Vert`: uchning local joyini ekran koordinatasiga aylantiradi, rangni o'zgartirmasdan uzatadi.
>
> `Frag`: piksel rangini qaytaradi. Rang karra alpha karra yorqinlik. Oxirgi 1, alpha, bu yerda ishlatilmaydi.
> `SV_Target`: "natija ekranga yoziladi".
>
> Uchlar orasidagi piksellar qaysi rangni oladi? GPU qiymatlarni uchlar orasida silliq aralashtiradi, bunga
> **interpolyatsiya** deyiladi. Bizda lentaning hamma uchlari bir xil rangda, shuning uchun piksellar ham o'sha rangda.

**MONTAJ**: `G02-8`: shader faylining sxemasi: tashqi quti "ShaderLab: pasport", ichki quti "HLSL: GPU kodi", ichida
`Vert` va `Frag`. Har bir tushuntirilgan qismga yaqinlashtiring va ramka bilan belgilang.

### B6. Massiv va `?:` (~2.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-9`.

**MATN**:

> Endi C# tomoni. Orbitaning rangini keyin, n o'zgarganda almashtirish kerak. Buning uchun yaratilgan orbitalarni
> bir joyda saqlaymiz.
>
> **Massiv**, inglizchasi *array*: bir xil turdagi qiymatlar uchun raqamlangan qutilar qatori. Oltita katakli
> javonni tasavvur qiling. `new LineRenderer[6]`: 6 katakli javon, kataklar hozircha bo'sh.
>
> Muhim: **raqamlash 0 dan boshlanadi**. Birinchi katak `[0]`, oltinchisi `[5]`. Demak n raqamli orbita `n − 1`
> katakda turadi. `[6]` deb so'rasangiz, xato.
>
> Javonga narsa qo'yish uchun `CreateOrbit` yaratgan chiziqni **qaytarishi** kerak. Funksiya oldidagi `void` "hech
> narsa qaytarmaydi" degani edi. Endi u `LineRenderer` qaytaradi, oxirida `return line`.
>
> Qaysi orbita joriy? `bool isCurrent = i + 1 == m_Level`. Ikkita teng belgisi "tengmi?" degan savol. Javob ha yoki
> yo'q, `true` yoki `false`, uni `bool` turi saqlaydi.
>
> Ikki qiymatdan birini tanlash: `isCurrent ? a : b`. "Agar joriy bo'lsa a, aks holda b." Joriy orbita yorqin havorang
> va qalinroq, eni 0.12. Qolganlari xira kulrang-havorang, eni 0.06.

**MONTAJ**: `G02-9`: 6 katakli javon, ustida `[0]...[5]`, ostida `n = 1...6`.

### B7. Kod (~2.5 daq)

**KADR**: EKRAN (VS Code).

**AMAL**: darsning **2.7-bo'limidagi** uchta o'zgarishni kiriting: ikkita rang maydoni va massiv, `Start` da
massivga yozish va `UpdateOrbitColors()`, `SetLevel` da `UpdateOrbitColors()`, `CreateOrbit` dan `widthMultiplier`
ni olib tashlash va `return line`, yangi `UpdateOrbitColors` funksiyasi. Saqlang.

**MATN**:

> Ikkita rang maydoni: xira va joriy orbita uchun. Ular Inspector'da rang qutisi bo'lib chiqadi.
>
> Massiv: oltita katak. `Start` da har bir yaratilgan orbitani katakka qo'yamiz: `level − 1` katakka. Oxirida
> ranglarni beramiz.
>
> `CreateOrbit` endi `LineRenderer` qaytaradi. Enini bu yerdan olib tashladik, uni endi rang funksiyasi beradi.
>
> Yangi funksiya `UpdateOrbitColors`: oltita orbitani aylanib chiqadi, joriysiga yorqin rang va qalin en, qolganiga
> xira rang va ingichka en beradi. `startColor` va `endColor` chiziqning boshi va oxiridagi rang, ikkalasi bir xil.
>
> Bu funksiya ikki joyda chaqiriladi: `Start` da va `SetLevel` da, ya'ni n o'zgarganda.

### B8. Material'ga shader beramiz (~1 daq)

**KADR**: EKRAN.

**AMAL**: `Materials/OrbitLine` → **Shader** → **AtomSim → AdditiveLine**. **Intensity** 1, pastdagi **Render
Queue** 3000. **Cmd+S**.

**MATN**:

> `OrbitLine` materialining shader'ini o'zimiznikiga almashtiramiz: **AtomSim, AdditiveLine**. Material'da bitta
> maydon qoldi, **Intensity**. Pastdagi **Render Queue** 2000 dan 3000 ga o'tdi: bu `Queue = Transparent` ning soni.

### B9. Play (~2 daq)

**KADR**: EKRAN.

**AMAL**:

1. **Play**: birinchi orbita yorqin va qalinroq, qolganlari xira.
2. Game oynasiga bosing, yuqori strelka: yorqinlik ikkinchi orbitaga o'tadi.
3. `Atom` → **Current Orbit Color** ni boshqa rangga o'zgartiring, strelkani bosing.
4. `OrbitLine` → **Intensity** `3`: hamma chiziq yorqinlashadi. Play'dan chiqing: Intensity 3 bo'lib qoladi. `1` ga
   qaytaring.

**MATN**:

> Play. Birinchi orbita yorqin havorang, qolganlari xira. Strelka: yorqinlik elektron bilan birga ikkinchi orbitaga
> o'tdi.
>
> Play paytida joriy orbita rangini o'zgartiraman va strelkani bosaman: yangi rang qo'llandi.
>
> Material'ning Intensity'sini 3 qilaman: hamma chiziq yorqinlashdi. Endi Play'dan chiqaman va... Intensity 3 bo'lib
> qoldi! Play'dagi o'zgarish saqlanmaydi degan qoida faqat sahnaga tegishli. Material esa fayl, u darhol saqlanadi.
> Buni ham yodda tuting. 1 ga qaytaramiz.

### B10. Ixtiyoriy namoyish: shader'dagi xato (~1.5 daq)

**KADR**: EKRAN.

**AMAL**: `AdditiveLine.shader` da `output.color = input.color;` qatoridagi nuqtali vergulni o'chiring, saqlang.
Console'dagi xatoni va pushti-binafsha chiziqlarni ko'rsating. Nuqtali vergulni qaytaring.

**MATN**:

> Shader'da xato qilsak nima bo'ladi? Bitta nuqtali vergulni o'chiraman. Chiziqlar darhol pushti-binafsha bo'ldi va
> Console'da xato: "syntax error: unexpected token return", oxirida qator raqami.
>
> Qiziq joyi: xato **keyingi** qatorni ko'rsatyapti. Kompilyator nuqtali vergulni kutadi, keyingi so'zga, `return`
> ga, duch kelgandagina adashganini tushunadi. Shuning uchun xato qatorining bir qator yuqorisiga ham qarang.
> Qaytaramiz.

**MONTAJ**: Console'dagi xabarga yaqinlashtiring. Mac'da xabar oxirida `(on metal)` chiqishi kutiladi, Windows'da
`(on dx12)`. Ekranda nima chiqsa, o'shani ko'rsating.

### B11. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Birinchi shader'imiz ishlayapti. Keyingi qismda ikkinchisini yozamiz va plastmassa sharlarni porlab turgan nurga
> aylantiramiz.

---

## Qism C. Sharlar o'rniga porlayotgan nuqtalar (~17 daq)

### C1. Reja (~0:45)

**KADR**: KAMERA.

**MATN**:

> Yadro va elektron hali ham yorug'lik tushib turgan sharlar. Ularni o'zi nur sochayotgan nuqtalarga aylantiramiz.
> Shar o'rniga eng oddiy shaklni, kvadratni olamiz va uning ustiga shader bilan yumaloq porlash chizamiz.
>
> Bir eslatma: haqiqiy proton va elektronning rangi yo'q. To'q sariq va havorang faqat ajratib turish uchun.

### C2. Mesh: uchlar va uchburchaklar (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-10`.

**MATN**:

> Obyektning shakli **mesh** deyiladi: uchlar ro'yxati va ularni uchtadan birlashtirgan uchburchaklar. Unity'ning
> shari 515 ta uch va 768 ta uchburchakdan iborat. Kvadrat, inglizchasi **Quad**: 4 ta uch va 2 ta uchburchak.
>
> Quad'ning uchlari (±0.5, ±0.5, 0) da, `x` va `y` tekisligida, yuzi kamera tomonga qaragan. Kamera uni to'g'ri
> oldidan ko'radi.

**MONTAJ**: `G02-10`: Quad'ning 4 uchi raqamlari va koordinatalari bilan, diagonal bo'ylab 2 uchburchak.

### C3. UV: sirt ustidagi manzil (~2 daq)

**KADR**: GRAFIKA `G02-11`.

**MATN**:

> Har bir uchda joydan tashqari yana ikkita son bor: **UV**. Bu sirt ustidagi manzil: rasm yoki naqsh sirtga qanday
> yopishtirilishini aytadi. `u` chapdan o'ngga, `v` pastdan yuqoriga, ikkalasi ham 0 dan 1 gacha. Chap-past burchak
> (0, 0), o'ng-yuqori (1, 1). Uchlar orasidagi piksellar UV'ni interpolyatsiya bilan oladi: kvadratning o'rtasi
> (0.5, 0.5).
>
> Bizga porlash markazda kerak, shuning uchun markaz (0, 0) bo'lgani qulay. UV'ni o'zgartiramiz: **karra 2 minus 1**.
> Burchak (0, 0) dan: 0 karra 2 minus 1, minus 1. Markaz 0.5 dan: 0.5 karra 2 minus 1, nol. O'ng chet 1 dan: 1 karra 2
> minus 1, plyus 1. Endi markaz (0, 0), chetlar minus 1 va plyus 1 da.

**MONTAJ**: `G02-11`: chapda kvadrat UV 0..1 bilan, o'ngda o'sha kvadrat −1..1 bilan, o'rtada `× 2 − 1`.

### C4. Markazdan masofa (~1 daq)

**KADR**: KAMERA.

**MATN**:

> Har bir piksel markazdan qancha uzoqda? Pifagor yana keldi: x karra x qo'shuv y karra y, ildizi. HLSL'da buning tayyor
> funksiyasi bor: `length`, uzunlik. Markazda 0. O'ng chetning o'rtasida 1. Burchakda ildiz 2, 1.414.
>
> Masofasi 1 bo'lgan hamma nuqta kvadratga ichki chizilgan doirani hosil qiladi. Porlashni shu masofaga qarab
> beramiz: natijada yumaloq dog' chiqadi, garchi shakl kvadrat bo'lsa ham.

### C5. Porlash shakli: o'zak va gardish (~3 daq)

**KADR**: GRAFIKA `G02-12`.

**MATN**:

> Porlash ikki qismdan yig'iladi.
>
> **O'zak**: markazdagi yorqin doira. Masofa 0.15 gacha to'liq yorug', 0.25 dan keyin umuman yo'q, orasida silliq
> o'tadi. Buni **smoothstep** qiladi: u 0 dan 1 ga yumshoq S shaklida o'tadi. Bizga teskarisi kerak, markazda 1,
> shuning uchun 1 dan ayiramiz.
>
> **Gardish**: o'zakdan tashqariga sekin so'nib boradigan nur. Formula: (1 minus masofa) **uchinchi darajada**,
> karra 0.6. Uchinchi daraja: son o'ziga uch marta ko'paytiriladi. 0.5 ning uchinchi darajasi: 0.5 karra 0.5 karra
> 0.5, 0.125. 1 dan kichik son darajaga ko'tarilsa kichrayadi, shuning uchun gardish markazdan uzoqlashgani sari tez
> so'nadi. HLSL'da daraja `pow`. `saturate` esa sonni 0 va 1 orasida ushlaydi, Clamp'ning o'zi: burchaklarda masofa
> 1 dan katta, ayirma manfiy bo'lib qolmasin.
>
> Ikkalasini qo'shamiz. Markazda 1 qo'shuv 0.6, 1.6. Masofa 0.25 da o'zak tugadi, gardish 0.25. 0.5 da 0.075. 1 da
> nol.
>
> Piksel rangi: material rangi karra yorqinlik karra shu yig'indi. Burchaklarda nol, qo'shiluvchi aralashtirishda nol
> hech narsa qo'shmaydi. Shuning uchun kvadratning burchaklari ko'rinmaydi.
>
> Bu fizik formula emas, chiroyli ko'rinishi uchun tanlangan.

**MONTAJ**: `G02-12`: grafik "yorqinlik / masofa" (1.6 dan 0 gacha tushadi), yonida jadval `r | o'zak | gardish |
yig'indi`: `0 | 1 | 0.6 | 1.6`, `0.15 | 1 | 0.37 | 1.37`, `0.2 | 0.5 | 0.31 | 0.81`, `0.25 | 0 | 0.25 | 0.25`,
`0.5 | 0 | 0.075 | 0.075`, `1 | 0 | 0 | 0`.

### C6. Glow shader (~2.5 daq)

**KADR**: EKRAN (VS Code).

**AMAL**: `Shaders` → **Create → Shader → URP Unlit Shader**, nomi `Glow`. Ichini darsning **3.6-bo'limidagi**
matn bilan almashtiring, saqlang. Farqli joylarini belgilang.

**MATN**:

> Ikkinchi shader, `Glow`. Tuzilishi `AdditiveLine` bilan bir xil, farqlarini ko'ramiz.
>
> `Properties` da uchta maydon: rang, yorqinlik va o'zak o'lchami. `Range` Inspector'da slayder bo'lib chiqadi.
>
> Rang maydonining nomi `_BaseColor`. Bu tasodif emas: Unity'ning Lit shader'ida ham rang aynan shu nomda. Material'ning
> shader'ini almashtirsak, Unity bir xil nomli maydonning qiymatini saqlab qoladi. Demak yadroning to'q sariq rangi
> yo'qolmaydi.
>
> `Attributes` da rang o'rniga `uv`, semantikasi `TEXCOORD0`. Rang endi mesh'dan emas, material'dan keladi.
>
> `Vert` da UV karra 2 minus 1. `Frag` da uch qator: masofa, o'zak, gardish. Natija: rang karra yorqinlik karra
> yig'indi.

### C7. Yadro va elektron (~3 daq)

**KADR**: EKRAN.

**AMAL**:

1. `Nucleus` → **Mesh Filter** → **Mesh** yonidagi ⊙ → `Quad` (ikki marta bosing).
2. Transform → Scale `(6, 6, 6)`.
3. Material `Nucleus` → **Shader** → **AtomSim → Glow**. **Color** to'q sariq qoladi, **Intensity** 1, **Core Size**
   0.25.
4. `Electron`: Mesh `Quad`, Scale `(3, 3, 3)`, material shader'i **AtomSim → Glow**.
5. `Directional Light` ni tanlab, **Cmd+Delete** (Windows: **Delete**).
6. **Cmd+S**.

**MATN**:

> Yadroni tanlaymiz. **Mesh Filter** da shakl `Sphere`. Yonidagi kichik doiracha tugma, ro'yxatdan `Quad`. Scene'da
> shar yassi kvadratga aylandi.
>
> Scale 6. Kvadrat katta, lekin uning faqat markazidagi o'zak yorqin: o'zak radiusi 0.25 karra 6 bo'lingan 2, 0.75
> birlik, eski sharniki 1 edi. Qolgan joyni so'nib boruvchi gardish egallaydi.
>
> Material'ning shader'i **AtomSim, Glow**. Qarang, rang to'q sariq bo'lib qoldi, `_BaseColor` nomi tufayli.
>
> Elektron uchun ham xuddi shunday, faqat Scale 3.
>
> Sahnada endi yorug'likka qaraydigan material qolmadi. `Directional Light` kerak emas, o'chiramiz. Mac'da Cmd va
> Delete.

**MONTAJ**: o'chirish tugmasini ekranga yozing: Mac'da Cmd+Delete, Windows'da Delete.

### C8. Play (~1.5 daq)

**KADR**: EKRAN.

**AMAL**: **Play**. Play paytida `Nucleus` materialining **Core Size** slayderini `0.5` va `0.05` ga suring, `0.25`
ga qaytaring.

**MATN**:

> Play. Yadro o'rnida markazi yorqin to'q sariq, atrofi sekin so'nib boruvchi dog'. Elektron havorang dog', orbitalar
> ustida aylanadi. Kvadratning burchaklari ko'rinmaydi. Soya va yaltiroq joylar yo'qoldi: dog'lar yorug'likka
> bog'liq emas.
>
> Core Size slayderini suraman: 0.5 da o'zak kattalashdi, 0.05 da mitti yorqin nuqta. 0.25 ga qaytaramiz.
>
> Yaxshi, lekin hali "porlamayapti": rangi oddiy, atrofga nur sochmaydi. Bunisi keyingi qismda.

### C9. Ixtiyoriy namoyish: UV'siz (~1 daq)

**KADR**: EKRAN.

**AMAL**: `Glow.shader` da `output.uv = input.uv * 2.0 - 1.0;` ni `output.uv = input.uv;` qiling, saqlang. Porlash
kvadratning chap-pastki burchagiga ko'chib, chorak doira bo'lib ko'rinadi. Qaytaring.

**MATN**:

> UV'ni o'zgartirmasak nima bo'ladi? Karra 2 minus 1 ni olib tashlayman. Porlash burchakka ko'chdi va chorak doira
> bo'lib qoldi. Chunki endi (0, 0) nuqta kvadratning markazida emas, chap-past burchagida, masofa ham o'sha yerdan
> hisoblanyapti. Qaytaramiz.

### C10. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Nuqtalar tayyor. Keyingi qismda ularni haqiqatan porlatamiz: ekran ko'rsata oladiganidan ham yorug' qilamiz.

---

## Qism D. HDR va Bloom (~15 daq)

### D1. Monitor qancha yorqin bo'la oladi (~2.5 daq)

**KADR**: KAMERA, keyin EKRAN.

**AMAL**: `Materials/Nucleus` va `Materials/Electron` da **Intensity** `4`. Play: dog'larning markazi och sariq va oq.
Play'dan chiqing.

**MATN**:

> Pikseldagi har bir chiroq 0 dan 1 gacha yonadi. Monitor 1 dan yorqinini ko'rsata olmaydi. Haqiqiy dunyoda esa
> yorqinlik farqi juda katta: quyoshli ko'cha xonadagi chiroqdan yuzlab marta yorug'. Ko'z va fotoapparat bunga
> moslashadi.
>
> Yadroni monitor ko'rsata oladiganidan 4 marta yorug' qilsak nima bo'ladi? Intensity 4. Rangning eng kuchli kanali,
> qizil, 1. Markazda: 1 karra 4 karra 1.6, **6.4**. Kamera hisoblagan rasmni o'lchasa, markaz yonida 6.25 chiqadi.
>
> Monitorga 6.25 ni ko'rsatib bo'lmaydi. Eng oddiy yo'l: 1 da **kesib** qo'yish. Play'da ko'ring: markaz och sariq. Kesilganda
> rang buziladi. To'q sariq (6.25, 1, 0.32) edi, kesilgach (1, 1, 0.32): bu sariq. Rangni rang qilib turgan narsa,
> kanallar orasidagi nisbat, yo'qoldi.

**MONTAJ**: `(6.25, 1.0, 0.32) → kesish → (1, 1, 0.32)`, yonida ikki rang namunasi: to'q sariq va sariq.

### D2. HDR (~1 daq)

**KADR**: EKRAN.

**AMAL**: `Assets/Settings/PC_RPAsset` → Inspector'da **HDR** belgisini ko'rsating (o'zgartirmang).

**MATN**:

> **HDR**, keng yorqinlik oralig'i: kamera rasmni 1 dan katta sonlarni ham saqlay oladigan xotiraga chizadi. Bizda bu
> allaqachon yoqilgan, URP sozlamalarida. Rasm tayyor bo'lgach, uni 0 dan 1 gacha oraliqqa aqlli usulda o'tkazish
> kerak. Buni **post-processing** qiladi.

### D3. Post-processing va Volume (~2 daq)

**KADR**: KAMERA, GRAFIKA `G02-13`.

**MATN**:

> **Post-processing** "keyingi ishlov" degani: kamera sahnani chizib bo'lgach, URP tayyor rasmga effektlar qo'llaydi,
> xuddi telefondagi suratga filtr qo'yilgandek. Uchtasini ishlatamiz: Bloom, Tonemapping va Vignette.
>
> Ular qayerda sozlanadi? **Volume Profile**: effektlar ro'yxati saqlanadigan fayl, har bir effekt **override** deb
> ataladi. **Volume** komponenti: sahnadagi obyektga qo'yiladi va qaysi profil ishlashini aytadi. **Global** Volume
> butun sahnaga ta'sir qiladi. Va kameradagi **Post Processing** belgisi: o'chiq bo'lsa, hech qanday effekt yo'q.
>
> Yana bir qatlam bor: URP sozlamalarining o'zida standart profil turibdi, unda kuchsiz Bloom va boshqa effektlar.
> Kamerada Post Processing yoqilishi bilan ular ishlaydi. Bizning Volume ularning ustidan yozadi, lekin faqat biz
> belgilagan maydonlarda.

**MONTAJ**: `G02-13`: `Kamera (Post Processing ✓) → standart profil → bizning Global Volume (faqat ✓ maydonlar) →
ekran`.

### D4. Bloom, Tonemapping, Vignette (~2.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-14`.

**MATN**:

> Tunda ko'chadagi chiroqqa qarang: atrofida nur gardishi ko'rinadi. Yorug'lik ko'z ichida biroz sochiladi, kuchli nur
> esa ko'p sochiladi. Fotoapparat linzasida ham shunday. **Bloom** shuni taqlid qiladi. Uch qadam: rasmdan yorqinligi
> **Threshold** dan, chegaradan, katta piksellarni ajratadi; ularni bir necha marta xiralashtirib yoyadi; natijani
> asl rasmga qo'shadi. Qo'shish bizga tanish.
>
> Qiymatlar: **Threshold 0.85**, shundan yorqin piksellar nur sochadi. Yadro markazi 6.25, u kuchli porlaydi. Xira
> orbitalar taxminan 0.1, ular porlamaydi. **Intensity 1.1**: nur qanchalik kuchli. **Scatter 0.72**: qanchalik keng
> yoyiladi.
>
> **Tonemapping** 0 dan cheksizgacha bo'lgan yorqinlikni kesmasdan, silliq siqib 0 dan 1 ga joylaydi: qorong'i
> joylar deyarli o'zgarmaydi, juda yorug' joylar sekin-asta 1 ga yaqinlashadi. **Neutral** rejimi ranglarni iloji
> boricha o'zgartirmaydi. Juda yorug' narsaning markazi oq-sariq bo'lib ko'rinishi tabiiy: olovning eng issiq joyi
> ham oqarib ko'rinadi.
>
> **Vignette** ekran chetlarini biroz qoraytiradi, eski fotoapparatdagidek. Ko'z o'zi markazga, atomga tortiladi.

**MONTAJ**: `G02-14`: Bloomning uch qadami: yorug' piksellar → xiralashtirish → qo'shish. Tunda chiroq surati
(o'zingiz olsangiz bo'ladi).

### D5. Amal (~4 daq)

**KADR**: EKRAN.

**AMAL**:

1. `Main Camera` → Camera → **Rendering** → **Post Processing** ✓. Play: markaz yumshoqroq, kuchsiz nur. Chiqing.
2. `Assets/AtomSim` → **Create → Folder** `Settings`. Ichida **Create → Rendering → Volume Profile**, nomi
   `AtomSimVolumeProfile`.
3. Profil → **Add Override → Post-processing → Bloom**: maydonlarni belgilab, **Threshold** `0.85`, **Intensity**
   `1.1`, **Scatter** `0.72`, **High Quality Filtering** ✓.
4. **Add Override → Post-processing → Tonemapping**: **Mode** ✓ **Neutral**.
5. **Add Override → Post-processing → Vignette**: **Intensity** `0.28`, **Smoothness** `0.45`.
6. Hierarchy'ning bo'sh joyida o'ng tugma → **Volume → Global Volume**. Profilni **Profile** maydoniga sudrang.
7. **Cmd+S**.

**MATN**:

> Avval kamerada **Post Processing** ni yoqamiz. Play: markaz yumshoqroq bo'ldi, atrofida kuchsiz nur. Bu standart
> profilning ishi.
>
> Endi o'z profilimiz. `Settings` papkasi, **Volume Profile**. **Add Override**, Bloom. Har bir maydonning chap
> tomonida belgi qutisi bor: faqat belgilangan maydon ustidan yozadi. Belgilab, qiymatlarni kiritamiz.
>
> Tonemapping: Mode, Neutral. Vignette: Intensity 0.28, Smoothness 0.45.
>
> Sahnaga **Global Volume** qo'shamiz va profilimizni beramiz. Saqlaymiz.

### D6. Play (~2 daq)

**KADR**: EKRAN (keyin "keyin" kadrini shu yerda yozing).

**AMAL**:

1. **Play**: yadro oq-sariq markazli, keng to'q sariq nur; elektron havorang nuri bilan aylanadi; joriy orbita sal
   porlaydi.
2. `Global Volume` belgisini o'chirib-yoqing.
3. Profildagi Bloom **Threshold** `0`: orbitalar ham porlaydi. `0.85` ga qaytaring.

**MATN**:

> Play. Mana! Yadroning markazi oq-sariq, atrofida keng to'q sariq nur. Elektron havorang porlaydi va aylanganda nuri
> bilan birga yuradi. Joriy orbita ham sal porlaydi, uning ko'k kanali chegaradan biroz yuqori. Xira orbitalar
> porlamaydi. Burchaklar biroz qorong'iroq.
>
> Global Volume'ni o'chirsam: faqat standart profil, nur kuchsiz, burchaklar yorug'. Yoqaman.
>
> Threshold'ni nol qilsam, hamma narsa chegaradan yorug', orbitalar ham porlaydi. 0.85 ga qaytaramiz. Profil ham fayl,
> Play'dagi o'zgarish saqlanib qoladi, shuning uchun qaytarish shart.

### D7. Ixtiyoriy tajriba: ranglar qo'shiladi (~1 daq)

**KADR**: EKRAN.

**AMAL**: Play paytida `Atom` → Electron Orbit → **Level Spacing** `0`. Play'dan chiqing.

**MATN**:

> Bir tajriba. Level Spacing nol: elektron radiusi nol bo'lib, aynan yadro ustiga tushdi. Ikki dog' ustma-ust tushgan
> markaz oqish-pushti bo'ldi: to'q sariq bilan havorang qo'shildi, xuddi ikki fonardagidek. Orbitalar joyida qoldi,
> chunki ular faqat `Start` da chizilgan.

### D8. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Atom porlayapti. Oxirgi qismda bitta muammoni hal qilamiz: kichik ekranda ingichka orbitalar uzuq-uzuq bo'lib
> qoladi.

---

## Qism E. Uzuq chiziqlar: MSAA (~10 daq)

### E1. Muammo (~1 daq)

**KADR**: EKRAN.

**AMAL**: Play paytida Game oynasini chegarasidan surib kichraytiring. Xira orbitalar uzuq-uzuq bo'ladi, joriy
orbita butunroq. Yaqinlashtirib ko'rsating.

**MATN**:

> Game oynasini kichraytiraman. Qarang: xira orbitalar uzuq-uzuq bo'lib qoldi, xuddi sifatsiz rasmdek. Joriy orbita
> esa deyarli butun. Nega? Videokarta chiziqni qanday bo'yashini ko'rishimiz kerak.

**MONTAJ**: uzilgan joyga 300–400% yaqinlashtiring.

### E2. Piksel qachon bo'yaladi (~3 daq)

**KADR**: QO'L (katak daftar) yoki GRAFIKA `G02-15`.

**MATN**:

> Rasterlashni eslang: uchburchak qaysi piksellarni qoplashini topish. GPU buni juda oddiy qoida bilan qiladi: har
> bir pikselda faqat **bitta nuqtani**, uning markazini tekshiradi. Markaz uchburchak ichida bo'lsa, piksel to'liq
> bo'yaladi. Tashqarida bo'lsa, umuman bo'yalmaydi, hatto uchburchak pikselning yarmini qoplab turgan bo'lsa ham.
>
> Katak daftarni olamiz. Har bir katak bitta piksel, balandligi 1. Markazlari 0.5, 1.5, 2.5, 3.5 balandlikda. Eni
> **yarim piksel** bo'lgan lenta har ustunda 0.15 ga ko'tarilib boradi, orbitaning sekin egilayotgan bir bo'lagi
> shunday.
>
> Birinchi ustun: lenta 2.30 dan 2.80 gacha. Ichida 2.5 markaz bor: piksel yonadi. Ikkinchi: 2.45 dan 2.95 gacha,
> yana 2.5 bor, yonadi. Uchinchi: 2.60 dan 3.10 gacha. 2.5 pastda qoldi, 3.5 hali yuqorida. Ichida markaz yo'q:
> **bo'sh**. To'rtinchi va beshinchi ham bo'sh. Oltinchida 3.05 dan 3.55 gacha, 3.5 ichida, yana yonadi.
>
> Lenta uchinchi-beshinchi ustunlarda ham bor, lekin markazlar orasidan sirg'alib o'tib ketdi. Uch piksellik teshik.
> Mana bizning uzilishlar.
>
> Lentaning eni 1 piksel bo'lsa, istalgan oraliqqa albatta bitta markaz tushadi, chunki markazlar roppa-rosa 1
> piksel oraliqda. Demak 1 pikseldan qalin chiziq uzilmaydi, faqat zinapoyaga o'xshaydi. Bu buzilishlar, uzilish va
> zinapoya, **aliasing** deyiladi.

**MONTAJ**: `G02-15`: katak to'r, 6 ustun, qiya lenta, markazlar nuqta bilan; lenta ichidagi markazlar to'q sariq,
3–5 ustunlar "bo'sh" deb belgilangan.

### E3. Bizning chiziq necha piksel (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G02-16`.

**MATN**:

> Bizning orbita necha piksel? Kamera 55 da, FOV 60: ekranga 63.5 birlik balandlik sig'adi. Game oynasining
> balandligi H piksel bo'lsa, bir birlik H bo'lingan 63.5 piksel.
>
> 1080 piksel balandlikda: 1 birlik 17 piksel, xira orbita 0.06 karra 17, **1.02 piksel**. Chegaradan sal qalin.
> 720 pikselda 0.68 piksel, 540 da 0.51: yarim piksel, aynan daftardagi misolimiz. Joriy orbita ikki barobar qalin,
> shuning uchun kamroq uziladi.
>
> Game oynasi odatda kichik, ayniqsa noutbukda: u Scene, Hierarchy va Inspector bilan bir ekranni bo'lishadi.
> O'lchab ko'rilgan: 720 piksel balandlikda xira orbitalar uzunligining 2–10 foizida uziladi, 540 da 17–23 foizida.

**MONTAJ**: `G02-16`: jadval `Game balandligi | xira orbita | uzilish`: `1080 | 1.02 px | 0%`, `720 | 0.68 px | 2–10%`,
`540 | 0.51 px | 17–23%`.

### E4. MSAA: pikselga to'rtta nuqta (~2 daq)

**KADR**: GRAFIKA `G02-17`.

**MATN**:

> **MSAA** qoidani o'zgartiradi. GPU endi har pikselda bitta markazni emas, **4 ta nuqtani** tekshiradi. Ular
> pikselning ichida turli balandlikda turadi: pastdan sakkizdan bir, sakkizdan uch, sakkizdan besh va sakkizdan yetti
> qismida. Piksel endi chiziq rangini to'liq emas, **qoplangan nuqtalar ulushicha** oladi.
>
> Uchinchi ustunni qayta hisoblaymiz. Lenta 2.60 dan 3.10 gacha. Pastki pikselning nuqtalari 2.125, 2.375, 2.625,
> 2.875. Lenta ichiga oxirgi ikkitasi tushadi: 4 dan 2, piksel yarim yorqinlikda. Ustun bo'sh emas, teshik yo'q.
> Ingichka chiziq xiraroq ko'rinadi, bu to'g'ri ham: yarim piksel enli chiziq to'liq pikseldagidan ikki barobar kam
> yorug'lik beradi.
>
> Arzonligi: fragment shader baribir har piksel uchun bir marta ishlaydi. To'rt nuqta faqat "qoplandimi" degan
> savolga javob beradi. Kadr oxirida GPU har pikseldagi to'rt rangning o'rtachasini oladi.
>
> Kameraning o'zida ham **Anti-aliasing** maydoni bor, FXAA va SMAA. Ular tayyor rasmdagi keskin chegaralarni
> yumshatadi, lekin umuman chizilmagan pikselni qaytara olmaydi. Ingichka chiziqlar uchun bizga MSAA kerak.

**MONTAJ**: `G02-17`: bitta piksel, ichida 4 nuqta; lenta ikkitasini qoplaydi; `rang × 2/4`.

### E5. Amal (~1 daq)

**KADR**: EKRAN.

**AMAL**:

1. **Edit → Project Settings → Quality**: **PC** qatori tanlanganini ko'rsating.
2. Project oynasida `Assets/Settings/PC_RPAsset` (loyiha ildizidagi `Settings`, `AtomSim/Settings` emas).
3. Inspector → **Quality** → **Anti Aliasing (MSAA)**: `Disabled` → `4x`.
4. **File → Save Project**.

**MATN**:

> MSAA kamerada emas, URP sozlamalarida yoqiladi. Editor kompyuter, ya'ni **PC** sifat darajasini ishlatadi, uning
> fayli `PC_RPAsset`. Quality bo'limida **Anti Aliasing (MSAA)**: 4x. Bu sozlama sahnada emas, faylda, shuning uchun
> **File → Save Project** bilan saqlaymiz.

### E6. Play (~1 daq)

**KADR**: EKRAN.

**AMAL**: Play, Game oynasini kichraytiring: chiziqlar uzilmaydi. Taqqoslash uchun Play paytida MSAA `Disabled`,
keyin yana `4x`.

**MATN**:

> Play va yana kichraytiraman. Chiziqlar ingichkalashdi va xiralashdi, lekin uzilmadi. Taqqoslash uchun MSAA'ni
> o'chiraman: yana uzuq-uzuq. Yoqaman: butun.
>
> Mac'da yana ikki narsa. Game oynasining o'lcham menyusida **Low Resolution Aspect Ratios** belgisi bo'lsa, u o'chiq
> tursin, yonidagi **Scale** esa 1x da. Aks holda rasm kattalashtirilgan va xira bo'ladi.

**MONTAJ**: "oldin / keyin" ni yonma-yon, yaqinlashtirilgan holda ko'rsating.

### E7. Yakun (~2.5 daq)

**KADR**: KAMERA, keyin EKRAN (VS Code terminali).

**AMAL**:

```
git add .
git status
git commit -m "Video 02: orbit lines, AdditiveLine and Glow shaders, Bloom, MSAA"
git push
```

`git status` da: yangi shader'lar, `OrbitLine.mat`, `AtomSimVolumeProfile.asset` va ularning `.meta` lari;
o'zgarganlar: `ElectronOrbit.cs`, sahna, `Nucleus.mat`, `Electron.mat`, `Assets/Settings/PC_RPAsset.asset`.

**MATN**:

> Bugun atomni yoritdik. Doirani 160 nuqta bilan chizdik va xatosini oldindan hisobladik. Koddan obyekt yaratdik,
> `for` va massivni o'rgandik. Ikkita shader yozdik: videokarta har bir uch va har bir piksel uchun qanday ishlashini
> ko'rdik, ranglarni yorug'likdek qo'shdik. UV, masofa va daraja bilan porlash chizdik. HDR bilan monitordan yorug'
> qiymatlarni saqladik, Bloom ularni atrofga yoydi. Oxirida MSAA ingichka chiziqlarni tuzatdi.
>
> GitHub'ga yuklaymiz. `git status` da `PC_RPAsset` ham bor: MSAA sozlamasi shu faylda.
>
> Keyingi videoda fizikaga qaytamiz: **Bor atomi**. Nega elektron yadroga qulab tushmaydi, energiya nima, nega u faqat
> ma'lum orbitalarda bo'la oladi va mashhur "minus 13.6" soni qayerdan keladi. Birinchi avtomatik testimizni ham
> yozamiz. Obuna bo'ling, ko'rishguncha!

---

## Grafikalar ro'yxati

| Raqam | Sahna | Nima ko'rsatiladi | Manba |
|---|---|---|---|
| G02-1 | A3 | Doira ustida 6 nuqta → olti burchak; 160 nuqta → doira | darsning 1.1 |
| G02-2 | A4 | Kesma va yoy orasidagi farq, yarim burchak `π / N`; `N` jadvali | darsning 1.2 (chizma) |
| G02-3 | A5 | Zinapoya: `level = 1..6`, 7 da to'xtash | darsning 1.3 |
| G02-4 | A6 | Editor amali ↔ kod qatori (3 juft) | darsning 1.4 |
| G02-5 | B1 | CPU: bir nechta katta ishchi; GPU: minglab mayda ishchi | darsning 2.1 |
| G02-6 | B2 | Mesh → Vertex shader → Rasterlash → Fragment shader → Aralashtirish | darsning 2.2 |
| G02-7 | B3 | RGB jadvali rang namunalari bilan; `FF7040 = (1, 0.44, 0.25)` | darsning 2.3 |
| G02-8 | B5 | Shader faylining tuzilishi: ShaderLab ichida HLSL, `Vert`, `Frag` | darsning 2.5 |
| G02-9 | B6 | 6 katakli javon `[0]..[5]`, ostida `n = 1..6` | darsning 2.6 |
| G02-10 | C2 | Quad: 4 uch koordinatalari, 2 uchburchak | darsning 3.1 (chizma) |
| G02-11 | C3 | UV `0..1` → `× 2 − 1` → `−1..1` | darsning 3.2 |
| G02-12 | C5 | Yorqinlik grafigi (o'zak + gardish) va jadval | darsning 3.4 |
| G02-13 | D3 | Kamera → standart profil → Global Volume → ekran | darsning 4.3 |
| G02-14 | D4 | Bloom: yorug' piksellar → xiralashtirish → qo'shish | darsning 4.4 |
| G02-15 | E2 | Katak to'r, piksel markazlari, yarim pikselli lenta, bo'sh ustunlar | darsning 5.1 |
| G02-16 | E3 | Game balandligi va uzilishlar jadvali | darsning 5.2 |
| G02-17 | E4 | Pikseldagi 4 nuqta, lenta 2 tasini qoplaydi | darsning 5.3 |

## YouTube uchun

**Sarlavha**: `Unity'da atom simulyatsiyasi #2: birinchi shader, porlash va Bloom`

Qismlar alohida chiqsa: `#2-A Orbitalarni chizamiz (LineRenderer, for)`, `#2-B Birinchi shader (HLSL)`, `#2-C
Porlayotgan nuqtalar (UV, smoothstep)`, `#2-D HDR va Bloom`, `#2-E Nega ingichka chiziq uziladi (MSAA)`.

**Tavsif**:

```
Atomni yoritamiz: orbitalarni LineRenderer bilan koddan chizamiz, birinchi shader'larimizni HLSL'da yozamiz,
yadro va elektronni porlayotgan nuqtalarga aylantiramiz, HDR va Bloom bilan nurni yoyamiz, MSAA bilan ingichka
chiziqlarni tuzatamiz. Matematika: doirani ko'pburchak bilan chizish xatosi, rang sonlar sifatida, UV, smoothstep,
daraja, piksel va rasterlash.

00:00 Kirish
...

Kod: https://github.com/<akkaunt>/AtomSimulation
Oldingi video: <link>
```

**Boblar**: Kirish · Doirani nuqtalar bilan chizish · Nechta nuqta yetadi · for sikli · LineRenderer · GPU va shader ·
Uchburchakdan piksellargacha · Rang va yorug'likni qo'shish · AdditiveLine shader · Massiv · Joriy orbita · Mesh va UV ·
Porlash shakli · Glow shader · HDR · Post-processing va Bloom · Piksel qachon bo'yaladi · MSAA · Yakun.

**Muqova g'oyasi**: chapda "oldin" (ikkita kulrang shar), o'ngda "keyin" (porlayotgan atom), o'rtada strelka; yozuv
"BIRINCHI SHADER".

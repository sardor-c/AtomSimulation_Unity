# 03. Bor atomi: energiya darajalari va birinchi test

## Bu darsda nima qo'shamiz va nega aynan hozir

01-darsning 1.3-bo'limida jumboq qoldirgan edik. Yadro elektronni tortadi. O'sha davr fizikasiga ko'ra aylanayotgan
elektron doim nur chiqarib, energiya yo'qotishi va spiral bo'ylab yadroga qulashi kerak edi. Atomlar esa milliardlab
yil barqaror turibdi. 1913 yilda daniyalik fizik **Nils Bor** bunga dadil javob berdi: elektron faqat **ruxsat
etilgan** orbitalarda bo'la oladi va ularda nur chiqarmaydi. Bu darsda shu modelni quramiz:

- kuch va energiyani noldan tushunamiz va vodorod atomi uchun haqiqiy sonlarni qo'lda hisoblaymiz: elektron
  tezligi, bir aylanish vaqti, energiyasi. Fizikadagi mashhur **13.6** soni aynan shu hisobdan chiqadi;
- Bor qoidasi nega faqat ba'zi orbitalarga ruxsat berishini va undan `E = −13.6 / (n × n)` formulasi qanday kelib
  chiqishini ko'ramiz;
- fizik formulalarni alohida `Hydrogen` classiga yig'amiz;
- **birinchi avtomatik test**ni yozamiz: kompyuter formulalarimizni o'zi tekshiradi;
- elektron yuqori orbitalarda haqiqiy nisbatda sekinlashadi va bir orbitadan boshqasiga silliq o'tadi.

Nega hozir: 04-darsda **foton** keladi. Elektron uni faqat foton energiyasi ikki daraja orasidagi farqqa roppa-rosa
teng bo'lganda yutadi. Demak avval darajalarning o'zini bilishimiz kerak. 06–08-darslarda esa `Hydrogen` classi
to'lqin funksiyasi bilan kattalashadi va testlar har o'zgarishdan keyin eski formulalar buzilmaganini tekshirib
turadi.

Yangi tushunchalar:

- **Unity**: `static` class, assembly va Assembly Definition (asmdef), Test Runner va EditMode testlar, skriptni
  qayta nomlash (yana `.meta` va GUID).
- **Matematika**: juda katta va juda kichik sonlarni yozish (`1.6e-19`), kvadrat va kub, "biri ikki barobar
  oshsa, boshqasi to'rt barobar" kabi nisbatlar, teskari kvadrat, `double` va yaxlitlash xatosi, butun sonlarni
  bo'lish tuzog'i, ikki son orasidan tanlash (`Lerp`), yarim yo'l vaqti.
- **Fizika**: kuch, Kulon qonuni, doira bo'ylab harakat uchun kerak kuch, kinetik va potensial energiya, nega
  energiya manfiy, elektronvolt, Bor qoidasi, energiya darajalari.

Dars oxirida loyiha shunday bo'ladi:

```
Assets/AtomSim/
├── Runtime/
│   ├── AtomSim.Runtime.asmdef      (yangi)
│   ├── Bohr/BohrAtom2D.cs          (ElectronOrbit.cs qayta nomlandi va o'zgardi)
│   └── Physics/Hydrogen.cs         (yangi)
└── Tests/                          (yangi)
    └── Editor/
        ├── AtomSim.Tests.asmdef
        └── HydrogenTests.cs
```

Sahna va materiallar o'zgarmaydi. Tayyor loyiha yadro va elektronni koddan yaratadi, biz esa ularni 02-darsdagidek
sahnada qoldiramiz: skript ularni Inspector orqali oladi.

## Dars qanday tuzilgan

| Qadam | Nima qilamiz | Natija |
|---|---|---|
| 1 | Kuch, energiya, Bor qoidasi; `Hydrogen` classi | Console'da har bir orbitaning energiyasi va haqiqiy radiusi |
| 2 | Assembly Definition va birinchi testlar | Test Runner'da 7 ta yashil belgi |
| 3 | `BohrAtom2D`: elektron tezligi `1 / (n × n × n)` | yuqori orbitalarda elektron ancha sekin aylanadi |
| 4 | Silliq o'tish: `Lerp` va yarim yo'l vaqti | elektron orbitadan orbitaga suzib o'tadi |

Har qadamdan keyin **Play** ni bosib tekshirasiz. Klaviatura qisqartmalari Windows uchun yozilgan, Mac'dagisi
qavs ichida.

**Boshlanish nuqtasi**: 02-darsning oxiri. Kamera `(0, 0, -55)` da, `Atom` ichida `Nucleus` va `Electron` (Quad +
Glow), `ElectronOrbit` skripti oltita orbitani chizadi va strelkalar bilan `n` ni o'zgartiradi.

**02-darsning 5-qadami haqida.** GitHub'dagi loyihada `Assets/Settings/PC_RPAsset.asset` ichida hali `m_MSAA: 1`
turibdi, ya'ni MSAA o'chiq. 5-qadamni Mac'da bajargan bo'lsangiz, uni commit qilib push qiling (02-darsning "Git"
bo'limi). Bajarmagan bo'lsangiz, shu darsdan oldin bajaring: bu darsga ta'sir qilmaydi, lekin ingichka orbitalar
uzilmasligi uchun kerak.

**Faylingiz haqida.** Sizning `ElectronOrbit.cs` dars faylidan bir necha mayda joyda farq qiladi: `new(...)`
(`new Color(...)` ning qisqa yozuvi, ma'nosi bir xil), `private void Update`, `Keyboard current`,
`m_Orbits[level-1]` va ortiqcha bo'sh qatorlar. Hammasi to'g'ri ishlaydi. 1-qadamdagi diff'larning kontekst
qatorlari (`+` yoki `-` belgisiz qatorlar) sizdagidan biroz farq qilishi mumkin, o'zgaradigan qatorlarga qarang.
3-qadamda fayl to'liq almashtiriladi va farqlar o'z-o'zidan yo'qoladi.

## 1-qadam. Kuch, energiya va Bor qoidasi

Bu qadamda nazariya ko'p, kod esa kam: bitta yangi fayl va uch qator o'zgarish. Lekin butun kursning fizikasi shu
yerdan boshlanadi, shuning uchun sekin, sonlar bilan boramiz.

### 1.1. Juda katta va juda kichik sonlar

Atomda sonlar g'ayrioddiy. Elektron massasi kilogrammda kasr nuqtasidan keyin 30 ta nol, keyin 9109. Bunday
sonlarni qisqa yozishning usuli bor: **darajali yozuv** (scientific notation).

`10³` "10 ni o'ziga 3 marta ko'paytir" degani. Kichik raqam (`³`) **daraja ko'rsatkichi**. U manfiy bo'lsa, 1 shuncha
marta 10 ga **bo'linadi**:

| Yozuv | Ma'nosi | Son |
|---|---|---|
| `10³` | 10 × 10 × 10 | 1 000 |
| `10¹` | 10 | 10 |
| `10⁰` | hech narsaga ko'paytirmaymiz | 1 |
| `10⁻¹` | 1 / 10 | 0.1 |
| `10⁻³` | 1 / (10 × 10 × 10) | 0.001 |

Amalda qoida oddiy: ko'rsatkich musbat bo'lsa, kasr nuqtasini shuncha xona **o'ngga**, manfiy bo'lsa **chapga**
surasiz. `1.6 × 10⁻¹⁹` da nuqta 19 xona chapga ketadi: `0.00000000000000000016`.

Kodda va Unity'da `× 10` o'rniga `e` harfi yoziladi: `1.6e-19`. 02-darsda Inspector'da `-1.748456e-07` ni ko'rgan
edik, bu ham shu yozuv. Bu darsda sonlarni shu ko'rinishda yozamiz, chunki kodda ham xuddi shunday bo'ladi.
Bir eslatma: bu `e` faqat "× 10 ning darajasi" degani, boshqa hech narsa emas.

Hisob uchun uchta qoida yetadi:

- **Ko'paytirishda ko'rsatkichlar qo'shiladi.** `1e3 × 1e4 = 1e7`: uchta nol va to'rtta nol, jami yettita.
  Manfiylar bilan ham ishlaydi: `1e9 × 1e-11 = 1e-2`.
- **Bo'lishda ayiriladi.** `1e-18 / 1e-31 = 1e13`, chunki `−18 − (−31) = 13`.
- **Kvadrat** (sonni o'ziga ko'paytirish): oldingi sonlar ko'paytiriladi, ko'rsatkichlar qo'shiladi.
  `5.29e-11 × 5.29e-11 = 27.98e-22`. Nuqtani bir xona chapga surib, ko'rsatkichni bittaga oshirsak,
  odatiy ko'rinish chiqadi: `2.798e-21`.

**Kvadrat** `n × n` qisqacha `n²` deb yoziladi va "n kvadrat" deb o'qiladi. **Kub** `n × n × n = n³`, "n kub".
`2² = 4`, `3² = 9`, `2³ = 8`, `3³ = 27`.

### 1.2. Kuch

**Kuch** (force) bu itarish yoki tortish. U **nyuton** (N) bilan o'lchanadi. 1 nyuton taxminan 100 grammlik olmaning
og'irligi: kaftingizdagi olma uni aynan shuncha kuch bilan bosadi.

Kuchning asosiy ishi harakatni o'zgartirish. Kuch bo'lmasa, narsa to'g'ri chiziq bo'ylab bir xil tezlikda
ketaveradi. 01-darsdagi ip bilan aylantirilgan toshni eslang (1.3-bo'lim): ipni qo'yib yuborsangiz, tosh to'g'ri
chiziq bo'ylab uchib ketadi. Ip tortib turgani uchungina u doira chizadi.

### 1.3. Doira bo'ylab yurish uchun qancha kuch kerak

Fizikada buning aniq formulasi bor:

```
kerak bo'lgan kuch = m × v × v / r
```

- `m` massa, kilogrammda;
- `v` tezlik, metr/soniyada;
- `r` doiraning radiusi, metrda.

Har bir harfni tosh bilan tushunamiz:

- **Og'irroq tosh** (`m` katta) ipni kuchliroq tortadi.
- **Tezroq aylantirsangiz** (`v` katta), kuch ancha oshadi: `v` ikki marta ko'paygani uchun tezlik ikki barobar
  oshsa, kuch **to'rt** barobar oshadi. Sababi ikkita: tosh har bir burilishga ikki barobar tez yetib keladi va
  har bir burilish ikki barobar keskinroq bo'ladi.
- **Uzunroq ip** (`r` katta) bilan burilish yumshoqroq, kuch kamroq kerak.

Qo'lda hisoblaymiz. 100 grammlik (0.1 kg) tosh, ipi 1 metr, tezligi 3 m/s (bir aylanish taxminan 2 soniya):

```
kuch = 0.1 × 3 × 3 / 1 = 0.9 N         (qo'lda 90 grammlik narsani ushlagandek)
tezlik 6 m/s bo'lsa: 0.1 × 6 × 6 / 1 = 3.6 N       (to'rt barobar)
```

Bu formula yangi turdagi kuch emas. U faqat "doira bo'ylab yurish uchun markazga qarab **qancha** tortish kerak"
degan savolga javob beradi. Toshda bu tortishni ip beradi. Atomda esa zaryadlarning tortishishi.

### 1.4. Kulon qonuni: zaryadlar qanchalik kuchli tortishadi

01-darsda (1.2-bo'lim) proton va elektron bir-birini tortishini aytgan edik, aniq formulasini va'da qilgan edik.
Mana u, 1785 yilda fransuz fizigi Kulon o'lchab topgan:

```
kuch = k × q₁ × q₂ / (r × r)
```

- `q₁`, `q₂`: ikkita zaryad. Zaryad **kulon** (C) bilan o'lchanadi. Protonning zaryadi `+1.602e-19` C, elektronniki
  `−1.602e-19` C: kattaligi bir xil, ishorasi qarama-qarshi. Tabiatda bundan kichik erkin zaryad uchramaydi.
- `r`: zaryadlar orasidagi masofa, metrda.
- `k = 8.99e9`: **Kulon doimiysi**, tajribada o'lchangan tabiat soni.

Biz kuchning **kattaligini** hisoblaymiz va ishoralarni tashlab ketamiz. Ishoralar faqat yo'nalishni aytadi: har xil
ishora "tortishadi" degani.

**Teskari kvadrat.** Maxrajda `r × r` turibdi. Masofa ikki barobar oshsa, kuch ikki emas, **to'rt** barobar
kamayadi:

| Masofa | `r × r` | Kuch |
|---|---|---|
| 1 | 1 | `F` |
| 2 | 4 | `F / 4` |
| 3 | 9 | `F / 9` |
| 10 | 100 | `F / 100` |

Nega kvadrat? Qorong'i xonada chiroqni tasavvur qiling. Uning nuri har tomonga, shar sirti bo'ylab tarqaladi. 2 metr
uzoqlikdagi sharning sirti 1 metrlikdan 4 barobar katta, shuning uchun o'sha nur 4 barobar katta yuzaga yoyiladi va
har bir joy 4 barobar xira bo'ladi. 02-darsning 3.4-bo'limida "haqiqiy nuqtaviy yorug'lik manbaining yorqinligi
masofaning kvadratiga teskari kamayadi" degan edik: mana o'sha. Zaryadning ta'siri ham shunday "yoyiladi".

**Vodorod uchun sonlar.** Proton va elektron orasidagi masofani `r = 5.29e-11` metr (0.0529 nanometr) deb olamiz. Bu
son qayerdan kelishini 1.7-bo'limda ko'ramiz.

```
q × q   = 1.602e-19 × 1.602e-19  = 2.567e-38
r × r   = 5.29e-11  × 5.29e-11   = 2.800e-21
k × q × q = 8.99e9 × 2.567e-38   = 2.308e-28
kuch    = 2.308e-28 / 2.800e-21  = 8.24e-8 N
```

0.0000000824 nyuton. Juda kam ko'rinadi, lekin elektron ham aql bovar qilmas darajada yengil: `9.109e-31` kg.
Taqqoslash uchun: Yer elektronni `9.109e-31 × 9.81 = 8.9e-30` N kuch bilan tortadi. Kulon kuchi bundan
`9.2e21` marta, ya'ni 9 200 milliard milliard marta kuchli. Shuning uchun atom ichida og'irlik kuchi umuman hisobga
olinmaydi.

### 1.5. Elektron qanchalik tez aylanadi

Atomda ip vazifasini Kulon kuchi bajaradi. Demak 1.3-bo'limdagi "kerak bo'lgan kuch" aynan Kulon kuchiga teng:

```
m × v × v / r = 8.24e-8
```

Bizga `v` kerak. Tenglamaning ikkala tomonini bir xil songa ko'paytirsak yoki bo'lsak, tenglik buzilmaydi (tarozining
ikkala pallasiga bir xil yuk qo'shgandek). Ikkala tomonni `r` ga ko'paytirib, `m` ga bo'lamiz:

```
v × v = 8.24e-8 × r / m
      = 8.24e-8 × 5.29e-11 / 9.109e-31
      = 4.36e-18 / 9.109e-31
      = 4.786e12
v     = sqrt(4.786e12) = 2.188e6 m/s
```

`sqrt` kvadrat ildiz (01-dars, Pifagor): o'ziga ko'paytirilganda shu sonni beradigan son. `sqrt(4.786) = 2.188`,
`sqrt(1e12) = 1e6` (`1e6 × 1e6 = 1e12`).

**Soniyasiga 2188 kilometr.** Yorug'lik soniyasiga 300 000 km yuradi, demak elektron yorug'likdan atigi 137 marta
sekin.

Bir aylanish qancha vaqt oladi? Doiraning uzunligi `2 × π × r` (01-dars, 4.2):

```
aylana uzunligi = 6.2832 × 5.29e-11 = 3.324e-10 m
bir aylanish    = 3.324e-10 / 2.188e6 = 1.52e-16 s
```

Bir soniyada `6.6e15` marta, ya'ni 6 600 000 000 000 000 marta aylanadi. Burchak tezligi (01-dars, 4.2: chiziqli
tezlik = radius × burchak tezligi):

```
burchak tezligi = v / r = 2.188e6 / 5.29e-11 = 4.14e16 rad/s
```

Bizning elektron soniyasiga 2.4 radian aylanadi, ya'ni haqiqiydan `4.14e16 / 2.4 = 1.7e16` marta sekin. Kompyuterda
atomni xuddi sekinlashtirilgan kinodek ko'rsatamiz.

### 1.6. Energiya

**Energiya** bu "ish qila olish qobiliyati". U **joul** (J) bilan o'lchanadi. 100 grammlik olmani 1 metr ko'tarish
uchun taxminan 1 joul kerak.

**Kinetik energiya** (harakat energiyasi). Harakatlanayotgan narsada energiya bor: u boshqa narsani urib, siljita
oladi.

```
kinetik energiya = m × v × v / 2
```

1 kg to'p 2 m/s tezlikda: `1 × 2 × 2 / 2 = 2` J. Tezlik ikki barobar oshsa, energiya to'rt barobar oshadi.

Elektron uchun (1.5-bo'limdagi `v × v = 4.786e12` dan):

```
kinetik = 9.109e-31 × 4.786e12 / 2 = 2.18e-18 J
```

**Potensial energiya** (joylashuv energiyasi). Baland javondagi kitobda ham energiya bor: u yiqilganda bu energiya
harakatga aylanadi. Energiya kitobning **joyida** saqlangan. Ikkita zaryad uchun:

```
potensial energiya = −k × q × q / r
```

**Nega minus?** "Nol" qayerda ekanini o'zimiz tanlaymiz. Fiziklar shunday tanlaydi: elektron yadrodan cheksiz uzoqda
va harakatsiz turganda energiya 0. Tortishish bor, shuning uchun elektron yadroga yaqinlashgan sari tezlashadi:
harakat energiyasini "bepul" oladi. U energiya joylashuvdan olinadi, demak joylashuv energiyasi noldan **pastga**
tushadi. Yerda chuqurni tasavvur qiling: yer sathi 0, chuqur tubi manfiy balandlik. Yadro atrofi xuddi shunday
chuqur.

```
potensial = −2.308e-28 / 5.29e-11 = −4.36e-18 J
```

(`2.308e-28` bu 1.4-bo'limdagi `k × q × q`.)

**To'liq energiya** ikkalasining yig'indisi:

```
to'liq = kinetik + potensial = 2.18e-18 + (−4.36e-18) = −2.18e-18 J
```

E'tibor bering: kinetik energiya potensial energiya kattaligining roppa-rosa yarmi. Kulon kuchi bilan doira bo'ylab
har qanday aylanishda shunday bo'ladi. Shu sababli to'liq energiya doim manfiy.

**Manfiy energiya = bog'langan.** Elektronni atomdan butunlay chiqarib yuborish, ya'ni uni uzoqqa olib borib,
to'liq energiyasini 0 ga yetkazish uchun unga tashqaridan `+2.18e-18` J berish kerak. Chuqurdagi to'p o'zi chiqib
keta olmaganidek, elektron ham atomdan o'zi chiqa olmaydi.

| To'liq energiya | Ma'nosi |
|---|---|
| manfiy | elektron atomga bog'langan, o'zi chiqib keta olmaydi |
| 0 | chegarada: endigina ozod bo'ldi |
| musbat | erkin elektron, uchib ketadi |

**Elektronvolt.** Joul atom uchun juda katta o'lchov, guruch donasini tonnada o'lchagandek. Atom fizikasida
**elektronvolt** (eV) ishlatiladi:

```
1 eV = 1.602e-19 J
```

Bu bitta elektron 1 volt kuchlanishdan o'tganda oladigan energiya. Oddiy AA batareyka 1.5 volt: undan o'tgan har bir
elektron 1.5 eV oladi. Elektronimizning energiyasi:

```
to'liq = −2.18e-18 / 1.602e-19 = −13.6 eV
```

**Mana o'sha 13.6.** Uni tajriba ham tasdiqlaydi: vodorod atomidan elektronni urib chiqarish uchun taxminan 13.6 eV
kerakligi o'lchangan. Model tajriba bilan mos keldi. Qolgan ikki qism ham eV'da: kinetik `+13.6` eV, potensial
`−27.2` eV.

### 1.7. Bor qoidasi: faqat ba'zi orbitalar

Hozircha `r` ni o'zimiz tanladik. Aslida 1.5-bo'limdagi hisob **istalgan** radius uchun ishlaydi: har qanday `r` uchun
kuchlar tenglashadigan `v` topiladi. Ya'ni Kulon qonuni bo'yicha elektron yadrodan istalgan uzoqlikda aylana olardi.
Ustiga-ustak 01-darsdagi muammo ham qoladi: eski fizikaga ko'ra u nur chiqarib, yadroga qulashi kerak.

1913 yilda Bor ikkita dadil qoida taklif qildi:

1. Elektron faqat shunday orbitalarda bo'la oladiki, ularda **massa × tezlik × radius** ko'paytmasi ma'lum bir
   tabiat sonining **butun** karralisiga teng:

   ```
   m × v × r = n × hbar          n = 1, 2, 3, ...
   ```

   `hbar = 1.0546e-34`. Fiziklar uni `ħ` (h harfi ustiga chiziq) deb yozadi va "h-bar" deb o'qiydi. U 1900 yilda Plank
   yorug'likni o'rganib topgan sonning `2 × π` ga bo'lingani. Biz uni `hbar` deb yozamiz.
2. Bu orbitalarda elektron **nur chiqarmaydi**. Nur faqat u bir orbitadan boshqasiga **sakraganda** chiqadi yoki
   yutiladi (04–05-darslar).

Bor buning **nega** shunday ekanini tushuntira olmadi. U shunchaki aytdi: "shunday deb faraz qilsak, hisob tajriba
bilan mos keladi". Sababi 1924 yilda ma'lum bo'ldi: elektron to'lqin xossasiga ega, ruxsat etilgan orbitaga esa
butun son marta to'lqin sig'adi. Buni 05-darsda chizamiz, 06–08-darslarda esa butun kvant mexanikasini ko'ramiz.

**`n = 1` ni tekshiramiz:**

```
m × v × r = 9.109e-31 × 2.188e6 × 5.29e-11 = 1.054e-34
```

Bu aynan `hbar`. Demak 1.4-bo'limda olgan `r = 5.29e-11` m tasodifiy son emas: bu `m × v × r` roppa-rosa bitta `hbar` ga
teng bo'ladigan orbitaning radiusi. U **Bor radiusi** deyiladi: 0.0529 nanometr.

**`n = 2` ni topamiz.** Endi `m × v × r = 2 × hbar` bo'lishi va kuchlar hamon tenglashishi kerak. Taxmin qilamiz:
radius **4** barobar katta, tezlik **2** barobar kichik. Ikkala shartni tekshiramiz:

- **Bor qoidasi**: `m × (v / 2) × (4 × r) = (4 / 2) × m × v × r = 2 × hbar`. To'g'ri.
- **Kuchlar**: kerak bo'lgan kuch `m × v × v / r`. Tezlik yarim bo'lsa, `v × v` chorak bo'ladi, keyin 4 barobar
  katta radiusga bo'linadi: jami `1/4 × 1/4 = 1/16`. Kulon kuchi: masofa 4 barobar, `r × r` 16 barobar, kuch
  `1/16`. Ikkalasi ham 16 barobar kamaydi, demak hamon teng. To'g'ri.

`n = 3` uchun ham xuddi shunday: radius 9 barobar, tezlik 3 barobar kichik. Bor qoidasi `9 / 3 = 3`, kuchlar ikkalasi
ham `1/9 × 1/9 = 1/81`. Umumiy qoida:

```
n-orbitaning radiusi = n × n × Bor radiusi
n-orbitadagi tezlik  = (n = 1 dagi tezlik) / n
```

**Energiya qanday o'zgaradi.** Kinetik energiyada `v × v` bor: tezlik `n` barobar kichik, demak energiya `n × n`
barobar kichik. Potensial energiyada `/ r` bor: radius `n × n` barobar katta, demak u ham `n × n` barobar kichik.
Ikkalasi bir xil kamaydi, yig'indisi ham:

```
E(n) = −13.6 / (n × n)   eV
```

`n = 2` ni sonlar bilan tekshiramiz: kinetik `2.18e-18 / 4 = 0.545e-18` J, potensial `−4.36e-18 / 4 = −1.09e-18` J,
to'liq `−0.545e-18` J, ya'ni `−0.545e-18 / 1.602e-19 = −3.40` eV. Formula bo'yicha `−13.6 / 4 = −3.40`. Mos keldi.

13.6 eV ning o'z nomi bor: **Ridberg energiyasi**. Shved fizigi Yuhannes Ridberg 1888 yilda vodorod nurlarining
to'lqin uzunliklari uchun formula topgan edi, Borning nazariyasidan 25 yil oldin. Bor uni nazariy jihatdan
tushuntirib berdi.

### 1.8. Energiya zinapoyasi

| `n` | Energiya (eV) | Keyingi darajagacha farq (eV) | Haqiqiy radius (nm) | Tezlik (km/s) |
|---|---|---|---|---|
| 1 | −13.61 | 10.20 | 0.053 | 2188 |
| 2 | −3.40 | 1.89 | 0.212 | 1094 |
| 3 | −1.51 | 0.66 | 0.476 | 729 |
| 4 | −0.85 | 0.31 | 0.847 | 547 |
| 5 | −0.54 | 0.17 | 1.323 | 438 |
| 6 | −0.38 | 0.10 | 1.905 | 365 |
| cheksiz | 0 | | | |

Bularni zinapoya deb tasavvur qiling, faqat pog'onalari notekis:

```
 energiya (eV)
    0.00 ┼──────────────────  n = cheksiz (elektron ozod)
   -0.38 ┼──────────────────  n = 6
   -0.54 ┼──────────────────  n = 5      yuqori pog'onalar
   -0.85 ┼──────────────────  n = 4      bir-biriga yopishib boradi
   -1.51 ┼──────────────────  n = 3
         │
   -3.40 ┼──────────────────  n = 2
         │
         │
         │        10.2 eV: eng katta oraliq
         │
         │
  -13.61 ┼──────────────────  n = 1 (asosiy holat)
```

(Masshtab taxminiy: yuqori pog'onalar aslida bundan ham zichroq.)

- `n = 1` **asosiy holat** (ground state): eng past energiya. Tinch qo'yilgan atom shu holatda turadi.
- `n = 2, 3, ...` **uyg'ongan holatlar** (excited states).
- `n` oshgan sari energiya 0 ga yaqinlashadi, lekin hech qachon unga yetmaydi. 0 da elektron ozod bo'ladi.
- Elektronni `n = 1` dan `n = 2` ga chiqarish uchun roppa-rosa **10.2 eV** kerak: 9 ham emas, 11 ham emas. Bu 04-darsning
  asosiy g'oyasi.

### 1.9. Chizmadagi radius va haqiqiy radius

Jadvalda haqiqiy radiuslar `n × n` ga o'sadi: 1, 4, 9, 16, 25, 36. Bizning chizmada esa 01-darsdan beri `n × 4`
birlik, ya'ni orbitalar bir xil oraliqda (01-dars, 5.1). Haqiqiy nisbatda 6-orbita 1-sidan 36 marta katta bo'lib,
ichki orbitalar yadro nuriga ko'milib ketardi. Shuning uchun chizmani o'zgartirmaymiz, haqiqiy radiusni esa Console'ga
son bilan yozamiz. Haqiqiy nisbat qanday ko'rinishini dars oxiridagi 1-tajribada ko'rasiz.

### 1.10. Kodda: `static` class, `double`, `=>`

**`static` class.** Energiya formulasi sahnada nima borligiga bog'liq emas: unga GameObject ham, Transform ham kerak
emas. Shuning uchun uni `MonoBehaviour` ga emas, alohida **`static` class** ga yozamiz. `static` "obyekt yaratmasdan,
class nomi orqali chaqiriladi" degani. 01-darsdagi `Mathf.Cos(...)` aynan shunday edi: `Mathf` ham static class.
Bizniki `Hydrogen.EnergyEv(2)` deb chaqiriladi. U komponent emas, uni GameObject'ga qo'shib bo'lmaydi va unga kerak
ham emas.

**`public`**: boshqa classlar ham ko'ra oladi. `ElectronOrbit` va keyin testlar `Hydrogen` dan foydalanadi.

**`double`.** Shu paytgacha kasr sonlar uchun `float` ishlatdik. `float` taxminan **7** ta raqamni aniq saqlaydi,
`double` esa **15–16** ta. `13.605693122994` ni `float` ga yozsangiz, u `13.60569286...` bo'lib qoladi: 7-raqamdan
keyin xato boshlanadi. Unity pozitsiya va ranglar uchun `float` ishlatadi, u yerda bu aniqlik yetadi. Fizik
doimiylar va formulalar uchun esa `double` olamiz.

**`const`**: o'zgarmas son (01-dars, 5.1: `MaxLevel`). `RydbergEv` va `BohrRadiusNm` hech qachon o'zgarmaydi.

**`=>`**: bitta ifodadan iborat funksiyaning qisqa yozuvi. Quyidagi ikkalasi bir xil:

```csharp
public static double EnergyEv(int n) => -RydbergEv / (n * n);

public static double EnergyEv(int n) {
    return -RydbergEv / (n * n);
}
```

**Qavslar muhim.** `(n * n)` avval hisoblanadi, keyin bo'linadi. `n = 2`: `−13.6057 / 4 = −3.4014`.

**`namespace AtomSim.Physics`**: fizik kodlar uchun alohida "papka" nomi. `ElectronOrbit` uni ishlatishi uchun faylning
boshiga `using AtomSim.Physics;` qo'shiladi.

**`{energy:F2}`**: sonni matnga qo'yganda ikki xonali kasr bilan yozadi. `F2` "fixed, 2 ta xona" degani:
`-13.605693...` dan `-13.61` chiqadi. `F3` uch xona: `0.0529177` dan `0.053`.

**`SetLevel(m_Level)` `Start` da.** Shu paytgacha `Start` faqat ranglarni yangilardi. Endi u `SetLevel` ni chaqiradi:
bitta funksiya darajaga oid hamma ishni qiladi (ranglar va Console xabari) va Play boshlanishi bilan `n = 1` ning
qatori ham chiqadi.

### 1.11. Kod

Yangi fayl `Assets/AtomSim/Runtime/Physics/Hydrogen.cs`:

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

        /// <summary>n-orbitadagi elektronning to'liq energiyasi, eV. Manfiy: elektron atomga bog'langan.</summary>
        public static double EnergyEv(int n) => -RydbergEv / (n * n);

        /// <summary>n-orbitaning haqiqiy radiusi, nanometrda: n × n × Bor radiusi.</summary>
        public static double OrbitRadiusNm(int n) => BohrRadiusNm * n * n;
    }
}
```

`using UnityEngine;` yo'q: bu faylga Unity kerak emas, faqat arifmetika.

`ElectronOrbit.cs` ning boshi:

```diff
+using AtomSim.Physics;
 using UnityEngine;
 using UnityEngine.InputSystem;
```

`Start`:

```diff
         void Start() {
             for (int level = 1; level <= MaxLevel; level++) {
                 m_Orbits[level - 1] = CreateOrbit(level);
             }
-            UpdateOrbitColors();
+            SetLevel(m_Level);
         }
```

`SetLevel`:

```diff
         void SetLevel(int level) {
             m_Level = Mathf.Clamp(level, 1, MaxLevel);
             UpdateOrbitColors();
-            Debug.Log($"Orbita: n = {m_Level}, radius = {m_Level * m_LevelSpacing}");
+
+            double energy = Hydrogen.EnergyEv(m_Level);
+            double radius = Hydrogen.OrbitRadiusNm(m_Level);
+            Debug.Log($"Orbita: n = {m_Level}, E = {energy:F2} eV, haqiqiy radius = {radius:F3} nm");
         }
```

### 1.12. Amal

1. Project oynasida `Assets/AtomSim/Runtime` ichida o'ng tugma → **Create → Folder**, nomi `Physics`.
2. `Physics` ichida o'ng tugma → **Create → Scripting → Empty C# Script**, nomi `Hydrogen`. Bu safar **MonoBehaviour
   Script** emas: bizga komponent kerak emas. Unity ichida `public class Hydrogen { }` bo'lgan fayl yaratadi.
3. Faylni VS Code'da oching, hammasini belgilang (**Ctrl+A**, Mac: **Cmd+A**) va 1.11-bo'limdagi matn bilan
   almashtiring. Saqlang.
4. `ElectronOrbit.cs` ga uchta o'zgarishni kiriting va saqlang.
5. Unity'ga qayting va kompilyatsiya tugashini kuting. Console'da qizil xato bo'lmasligi kerak.

### 1.13. Ishga tushirib ko'ring

- **Play**. Console'da birinchi qator: `Orbita: n = 1, E = -13.61 eV, haqiqiy radius = 0.053 nm`.
- Game oynasiga bosib, yuqori strelkani bosing: `Orbita: n = 2, E = -3.40 eV, haqiqiy radius = 0.212 nm`. Yana bir
  marta: `Orbita: n = 3, E = -1.51 eV, haqiqiy radius = 0.476 nm`. 1.8-bo'limdagi jadval bilan solishtiring.
- Elektron hali avvalgidek aylanadi, buni 3-qadamda o'zgartiramiz.
- Kompyuteringizning til va mintaqa sozlamasiga qarab, sonlarda nuqta o'rniga vergul chiqishi mumkin (`-13,61`).
  Bu xato emas: C# sonni tizim tilida yozadi. Men tekshirgan kompyuterda (ingliz tili) nuqta chiqdi.

Unity'da tekshirdim: 0 xato, 0 ogohlantirish. Play'da yuqoridagi uchta qator aynan shu ko'rinishda chiqdi.

<details>
<summary>Shu qadamdan keyingi to'liq <code>ElectronOrbit.cs</code> (solishtirish uchun)</summary>

```csharp
using AtomSim.Physics;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Elektronni yadro atrofida doira bo'ylab aylantiradi (01-dars) va orbitalarni chizadi (02-dars).
    /// Yuqori va pastki strelka orbita raqamini (n) o'zgartiradi.
    /// </summary>
    public sealed class ElectronOrbit : MonoBehaviour {
        const int MaxLevel = 6;
        const int OrbitPoints = 160;

        [SerializeField] Transform m_Electron;
        [SerializeField] Material m_LineMaterial;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        int m_Level = 1;
        float m_Angle;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
        }

        void Update() {
            HandleKeyboard();

            m_Angle += m_AngularSpeed * Time.deltaTime;
            float radius = m_Level * m_LevelSpacing;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * radius;
        }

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
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = level * m_LevelSpacing;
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

## 2-qadam. Birinchi test

### 2.1. Nega test kerak

Formuladagi xato jim turadi. Masalan, `EnergyEv` da `(n * n)` o'rniga faqat `n` yozib qo'ysak, dastur baribir
ishlaydi va Console'ga `n = 2` uchun `E = -6.80 eV` yozadi. Son ishonarli ko'rinadi, chunki to'g'ri javobni yoddan
bilmaymiz. Har o'zgarishdan keyin jadval bilan qo'lda solishtirish esa sekin va tez orada unutiladi.

**Test** bu kodni tekshiradigan kod. U funksiyani chaqiradi va natijani biz **oldindan bilgan** to'g'ri qiymat bilan
solishtiradi. Bitta tugma hamma testlarni bir zumda o'tkazadi: yashil belgi "to'g'ri", qizil "xato, mana sababi".
06–08-darslarda `Hydrogen` ancha kattalashadi. Shunda testlar har o'zgarishdan keyin eski formulalar buzilmaganini
kafolatlaydi.

Muhim qoida: kutilgan qiymat **mustaqil** hisobdan olinadi (bizda 1.8-bo'limdagi jadval). Kod chiqargan sonni testga
ko'chirib qo'ysangiz, test hech narsani tekshirmaydi: xato kod o'zini o'zi "tasdiqlaydi".

Unity'da testlar **NUnit** kutubxonasi asosida yoziladi va **Test Runner** oynasida ishga tushiriladi. Ikki xil test
bor:

- **EditMode** testlar Play bosmasdan, Editor ichida bir zumda ishlaydi. Sahnaga bog'liq bo'lmagan hisoblar uchun
  aynan shu kerak.
- **PlayMode** testlar o'yinni ishga tushirib, uning ichida tekshiradi. Bizga hozircha kerak emas.

### 2.2. Test qanday yoziladi

```csharp
[Test]
public void Jump1To2_Needs10_2eV() {
    double gap = Hydrogen.EnergyEv(2) - Hydrogen.EnergyEv(1);
    Assert.That(gap, Is.EqualTo(10.2).Within(0.01));
}
```

- **`[Test]`** bu **atribut** (attribute): funksiya ustiga qo'yilgan yorliq, `[SerializeField]` ga o'xshaydi. Test
  Runner `[Test]` belgili funksiyalarni o'zi topadi.
- Funksiya nomi testning nomi. U nimani tekshirishini aytib tursin: "1 dan 2 ga sakrash 10.2 eV talab qiladi". Pastki
  chiziq `_` o'qishni osonlashtiradi.
- **`Assert.That(haqiqiy, shart)`**: "tasdiqla". Shart bajarilmasa, test **yiqiladi** (qizil) va nima kutilgani, nima
  chiqqanini yozadi.
- **`Is.EqualTo(10.2).Within(0.01)`**: "10.2 ga teng, ±0.01 aniqlikda", ya'ni 10.19 dan 10.21 gacha bo'lsa yetadi.
- Yana ikkita shart ishlatamiz: **`Is.LessThan(0.0)`** "0 dan kichik", **`Is.GreaterThan(x)`** "x dan katta".

**Nega `Within`?** Ikki sabab bor:

1. Kutilgan qiymatni yaxlitlab yozamiz: aslida farq `10.2043`, biz `10.2` deymiz.
2. Kompyuter kasr sonlarni **taxminan** saqlaydi. U ikkilik sanoq tizimida ishlaydi va `0.1` kabi oddiy kasrni ham
   aniq yoza olmaydi, xuddi biz `1/3` ni `0.333...` deb oxirigacha yoza olmaganimizdek. Shuning uchun `double` da
   `0.1 + 0.2` ning natijasi `0.30000000000000004` bo'ladi. Test Runner bu taxminiylikni ko'rsatadi ham: 2.8-bo'limda
   `RydbergEv` ning qiymati `-13.605693122993999` bo'lib chiqadi, biz esa `13.605693122994` deb yozgan edik.

Shuning uchun kasr sonlarni hech qachon "aniq teng" deb solishtirmaymiz, doim kichik farqqa ruxsat beramiz.

**`[TestCase]`**: bitta funksiya, bir nechta qator ma'lumot:

```csharp
[TestCase(1, -13.606)]
[TestCase(2, -3.401)]
public void EnergyLevels_MatchTable(int n, double expectedEv) {
    Assert.That(Hydrogen.EnergyEv(n), Is.EqualTo(expectedEv).Within(0.001));
}
```

Har bir `[TestCase(...)]` funksiyani qavs ichidagi qiymatlar bilan alohida chaqiradi: birinchisida `n = 1`,
`expectedEv = -13.606`, ikkinchisida `n = 2`, `expectedEv = -3.401`. Test Runner ularni alohida test qilib
ko'rsatadi: `EnergyLevels_MatchTable(1,-13.606d)`. Oxiridagi `d` "double" degani.

Bizning to'rtta testimiz:

| Test | Nimani tekshiradi |
|---|---|
| `EnergyLevels_MatchTable` (4 qator) | 1.8-bo'limdagi jadvaldan `n = 1, 2, 3, 6` energiyalari |
| `Energies_AreNegative_AndRiseTowardsZero` | `n = 1` dan 20 gacha har bir energiya manfiy va keyingisi undan katta (0 ga yaqinroq) |
| `Jump1To2_Needs10_2eV` | 1 dan 2 ga o'tish 10.2 eV (04-darsda aynan shu foton keladi) |
| `OrbitRadius_GrowsAsNSquared` | Bor radiusi 0.0529 nm, 3-orbita 1-sidan 9 barobar katta |

### 2.3. Assembly va Assembly Definition

Testlar uchun yana bir Unity tushunchasi kerak.

Unity bizning hamma `.cs` fayllarimizni bitta **assembly** ga kompilyatsiya qiladi. Assembly bu kompilyatsiya qilingan
kod to'plami, `.dll` fayli. Hozircha hammasi `Assembly-CSharp.dll` ichida. Loyiha ildizidagi
`Assembly-CSharp.csproj` fayli ham shuning uchun shunday nomlangan.

Test kodi uchun ikki shart bor:

1. U o'z alohida assembly'sida turishi va "bu test" deb belgilanishi kerak. Shunda u hech qachon tayyor o'yinga
   (build) kirmaydi.
2. U bizning kodimizni "ko'ra" olishi kerak.

Muammo: Unity qoidasiga ko'ra alohida assembly `Assembly-CSharp` ni ko'ra olmaydi. Yechim: kodimizni ham o'z nomli
assembly'siga ko'chiramiz. Buning uchun **Assembly Definition** (qisqasi **asmdef**) fayli bor. Papkaga qo'yilgan
`.asmdef` fayli shu papka va uning ichidagi papkalardagi hamma `.cs` fayllarni bitta assembly'ga yig'adi.

Bizda ikkita asmdef bo'ladi:

```
 AtomSim.Tests  ────►  AtomSim.Runtime  ────►  Unity.InputSystem
 Tests/Editor papkasi   Runtime papkasi:        Unity'ning klaviatura
 (faqat Editor'da)      Hydrogen, ElectronOrbit paketi
```

Strelka "ishlatadi" degani. U bir tomonlama: `AtomSim.Tests` bizning kodimizni ko'radi, `AtomSim.Runtime` esa testlar
haqida hech narsa bilmaydi.

**Qoida**: asmdef assembly'si faqat ro'yxatida yozilgan assembly'larni ko'radi. Bu ro'yxat **references** (havolalar)
deyiladi. `ElectronOrbit` klaviatura uchun `UnityEngine.InputSystem` ni ishlatadi, demak `AtomSim.Runtime` ning
ro'yxatida `Unity.InputSystem` bo'lishi shart. Unity'ning asosiy qismi (`UnityEngine`) esa doim ko'rinadi, uni yozish
shart emas.

Qo'shimcha foyda: faqat testni o'zgartirsangiz, Unity faqat test assembly'sini qayta kompilyatsiya qiladi.

### 2.4. Amal: kodimiz uchun asmdef

1. Project oynasida `Assets/AtomSim/Runtime` papkasida o'ng tugma → **Create → Scripting → Assembly Definition**.
   Nomi `AtomSim.Runtime`, **Enter**.
2. Console'da darhol qizil xato chiqadi:

   ```
   Assets\AtomSim\Runtime\Bohr\ElectronOrbit.cs(3,19): error CS0234: The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine' (are you missing an assembly reference?)
   ```

   Bu kutilgan holat (Mac'da yo'l `/` bilan yoziladi). Kodimiz endi yangi assembly'da, u esa hali Input System'ni
   ko'rmaydi. 3–5-bandlarda tuzatamiz.
3. Project'da `AtomSim.Runtime` faylini tanlang. Inspector'da **Name** maydonida `AtomSim.Runtime` turibdi (fayl
   nomidan olingan). **Root Namespace** maydoniga `AtomSim` yozing: bu yangi fayllar uchun boshlang'ich
   namespace. Majburiy emas, lekin qulay.
4. **Assembly Definition References** ro'yxatining pastidagi **+** tugmasini bosing. Yangi bo'sh qator paydo bo'ladi.
   Uning o'ng tomonidagi kichik doiracha tugmani (⊙) bosing va ochilgan ro'yxatdan `Unity.InputSystem` ni tanlang
   (qidiruvga `InputSystem` deb yozsangiz tez topiladi). **Use GUIDs** belgisi o'z holicha qolsin.
5. Inspector'ning eng pastidagi **Apply** tugmasini bosing. Unity qayta kompilyatsiya qiladi va Console'dagi xato
   yo'qoladi.

Unity loyiha fayllarini ham yangilaydi: loyiha ildizida `AtomSim.Runtime.csproj` paydo bo'ladi va VS Code uni o'zi
yuklaydi.

<details>
<summary><code>AtomSim.Runtime.asmdef</code> ichida nima bor</summary>

Asmdef oddiy matnli fayl, **JSON** formatida: `{ }` ichida `"nom": qiymat` juftlari, ro'yxatlar `[ ]` ichida.
Inspector'dagi har bir maydon shu yerda bitta qator. Apply'dan keyin taxminan shunday bo'ladi:

```json
{
    "name": "AtomSim.Runtime",
    "rootNamespace": "AtomSim",
    "references": [
        "GUID:75469ad4d38634e559750d17036d5f7c"
    ],
    "includePlatforms": [],
    "excludePlatforms": [],
    "allowUnsafeCode": false,
    "overrideReferences": false,
    "precompiledReferences": [],
    "autoReferenced": true,
    "defineConstraints": [],
    "versionDefines": [],
    "noEngineReferences": false
}
```

`GUID:75469ad4...` bu `Unity.InputSystem` asmdef'ining GUID'i (00-dars: har bir asset'ning o'z GUID'i bor). **Use
GUIDs** belgilangani uchun havola nom bilan emas, GUID bilan yoziladi: kimdir assembly nomini o'zgartirsa ham havola
uzilmaydi.

</details>

### 2.5. Amal: test assembly'si

6. `Assets/AtomSim` ichida **Create → Folder**, nomi `Tests`. Uning ichida yana bitta papka: `Editor`.
7. `Tests/Editor` ichida o'ng tugma → **Create → Scripting → Assembly Definition**, nomi `AtomSim.Tests`.
8. Faylni VS Code'da oching: Unity'da ikki marta bosing (ochilmasa, VS Code'ning Explorer oynasidan
   `Assets/AtomSim/Tests/Editor/AtomSim.Tests.asmdef` ni toping). Ichidagini quyidagi bilan almashtiring va saqlang:

   ```json
   {
       "name": "AtomSim.Tests",
       "references": [
           "AtomSim.Runtime"
       ],
       "optionalUnityReferences": [
           "TestAssemblies"
       ],
       "includePlatforms": [
           "Editor"
       ]
   }
   ```

   - **`name`**: assembly nomi.
   - **`references`**: bizning kodimiz. Bu yerda havola nom bilan yozilgan, GUID bilan emas: ikkalasi ham ishlaydi,
     nom bilan qo'lda yozish osonroq.
   - **`optionalUnityReferences: TestAssemblies`**: "bu test assembly'si: unga NUnit va Test Runner'ni ula". Unity
     o'zi EditMode test assembly'si yaratganda ham `optionalUnityReferences` va `includePlatforms` ni aynan shunday
     yozadi: Unity papkasidagi shablon faylini o'qib, tekshirdim.
   - **`includePlatforms: Editor`**: assembly faqat Editor'da mavjud, tayyor o'yinga kirmaydi. Shuning uchun testlar
     **EditMode** testlar bo'ladi.

   Papka nomi `Editor` bo'lgani shart emas (asmdef o'zi hal qiladi), lekin Unity loyihalarida shunday nomlash odat.
9. `Tests/Editor` ichida **Create → Scripting → Empty C# Script**, nomi `HydrogenTests`. VS Code'da oching va 2.6-bo'limdagi
   matn bilan almashtiring, saqlang.

### 2.6. Kod

Yangi fayl `Assets/AtomSim/Tests/Editor/HydrogenTests.cs`:

```csharp
using AtomSim.Physics;
using NUnit.Framework;

namespace AtomSim.Tests {
    /// <summary>
    /// Hydrogen formulalarini tekshiradi (03-dars).
    /// Ishga tushirish: Window → General → Test Runner → EditMode → Run All.
    /// </summary>
    public class HydrogenTests {
        [TestCase(1, -13.606)]
        [TestCase(2, -3.401)]
        [TestCase(3, -1.512)]
        [TestCase(6, -0.378)]
        public void EnergyLevels_MatchTable(int n, double expectedEv) {
            Assert.That(Hydrogen.EnergyEv(n), Is.EqualTo(expectedEv).Within(0.001));
        }

        [Test]
        public void Energies_AreNegative_AndRiseTowardsZero() {
            for (int n = 1; n < 20; n++) {
                Assert.That(Hydrogen.EnergyEv(n), Is.LessThan(0.0));
                Assert.That(Hydrogen.EnergyEv(n + 1), Is.GreaterThan(Hydrogen.EnergyEv(n)));
            }
        }

        [Test]
        public void Jump1To2_Needs10_2eV() {
            double gap = Hydrogen.EnergyEv(2) - Hydrogen.EnergyEv(1);
            Assert.That(gap, Is.EqualTo(10.2).Within(0.01));
        }

        [Test]
        public void OrbitRadius_GrowsAsNSquared() {
            Assert.That(Hydrogen.OrbitRadiusNm(1), Is.EqualTo(0.0529).Within(0.0001));
            Assert.That(Hydrogen.OrbitRadiusNm(3) / Hydrogen.OrbitRadiusNm(1), Is.EqualTo(9.0).Within(1e-9));
        }
    }
}
```

- `using NUnit.Framework;` `[Test]`, `Assert` va `Is` ni beradi.
- Test class'i `MonoBehaviour` emas, oddiy class.
- `Energies_AreNegative_AndRiseTowardsZero` ichida 02-darsdagi `for` sikli: bitta test 19 ta `n` ni tekshiradi.
  Birinchi yiqilgan `Assert` testni to'xtatadi va qaysi qiymatda yiqilganini yozadi.
- `1e-9` bu `0.000000001` (1.1-bo'lim): 9 ga juda yaqin bo'lishi kerak, chunki bu yerda yaxlitlangan son yo'q, faqat
  kompyuterning taxminiyligi bor.

### 2.7. Amal: testlarni ishga tushirish

10. **Window → General → Test Runner**. Oynaning tepasida uchta tugma: **EditMode**, **PlayMode**, **Player**.
    **EditMode** tanlangan bo'lsin.
11. Ro'yxatda `AtomSim.Tests.dll` paydo bo'ladi, uning ichida `HydrogenTests` va testlar (namespace qismlari, `AtomSim`
    va `Tests`, alohida tugun bo'lib ko'rinishi mumkin). **Run All** ni bosing.

### 2.8. Ishga tushirib ko'ring

- **Run All** dan keyin hamma testlar yonida yashil belgi. `EnergyLevels_MatchTable` ichida to'rtta bola: har bir
  `[TestCase]` uchun bittadan. Jami 7 ta test.
- **Ataylab buzib ko'ring.** `HydrogenTests.cs` da `[TestCase(1, -13.606)]` ni `[TestCase(1, -13.6)]` qiling, saqlang,
  Unity'ga qayting va **Run All**. Bitta test qizil bo'ladi. Uni tanlasangiz, pastda sababi:

  ```
    Expected: -13.6d +/- 0.001d
    But was:  -13.605693122993999d
  ```

  `-13.6` bilan haqiqiy qiymat orasidagi farq `0.0057`, ruxsat esa `0.001`. Qiymatning oxiridagi `...993999` ga
  e'tibor bering: 2.2-bo'limdagi taxminiylik shu. Testni `-13.606` ga qaytaring.
- **Formulani buzib ko'ring.** `Hydrogen.cs` da `-RydbergEv / (n * n)` ni `-RydbergEv / n` qiling. 7 testdan 4 tasi
  qizil, masalan `EnergyLevels_MatchTable(2,-3.401d)`: `But was: -6.8028465614969997d`. Bu paytda Play hamon ishlaydi
  va Console'ga ishonarli ko'rinadigan sonlar yozadi: test bo'lmasa, xatoni sezmasdik. Formulani qaytaring.
- **Play**. Hammasi 1-qadamdagidek. Kod boshqa assembly'ga ko'chdi, lekin sahnadagi komponent joyida, Inspector'dagi
  qiymatlar ham.

Unity'da tekshirdim: ikkala asmdef bilan 0 xato va 0 ogohlantirish, 7 ta test o'tdi. Sahnadagi komponent endi
`AtomSim.Runtime` assembly'sida, Inspector'dagi hamma qiymatlar saqlangan. Ikkala buzilishning natijasi yuqorida
yozilgani bilan aynan bir xil chiqdi.

## 3-qadam. `BohrAtom2D`: yuqori orbitalarda sekinroq

### 3.1. Burchak tezligi `n` ga qanday bog'liq

1.7-bo'limda topdik: `n`-orbitada tezlik `n` barobar kichik, radius `n × n` barobar katta. Burchak tezligi esa
"tezlik / radius" (01-dars, 4.2):

```
burchak tezligi = (tezlik / n) / (n × n × radius) = (tezlik / radius) / (n × n × n)
```

Ya'ni burchak tezligi `n³` barobar kichik. Bizning `n = 1` dagi tezlik 2.4 rad/s, bir aylanish `6.2832 / 2.4 = 2.6` s:

| `n` | `n × n × n` | Burchak tezligi (rad/s) | Bizda bir aylanish | Haqiqiy atomda bir aylanish |
|---|---|---|---|---|
| 1 | 1 | 2.4 | 2.6 s | `1.52e-16` s |
| 2 | 8 | 0.3 | 20.9 s | `1.22e-15` s |
| 3 | 27 | 0.089 | 70.7 s | `4.10e-15` s |
| 4 | 64 | 0.0375 | 2 daqiqa 48 s | `9.73e-15` s |
| 5 | 125 | 0.0192 | 5 daqiqa 27 s | `1.90e-14` s |
| 6 | 216 | 0.0111 | 9 daqiqa 25 s | `3.28e-14` s |

Ikkala ustun bir xil nisbatda o'sadi: bizniki haqiqiydan `1.7e16` marta sekin, lekin `n = 6` ning `n = 1` ga nisbati
xuddi haqiqiydagidek, 216. Chizmada radius haqiqiy emas (1.9-bo'lim), tezliklar nisbati esa haqiqiy.

Kodda bitta o'zgarish:

```csharp
float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
m_Angle += angularSpeed * Time.deltaTime;
```

`m_Level * m_Level * m_Level` butun son (`int`), `m_AngularSpeed` esa `float`. `float` ni `int` ga bo'lsak, natija
`float` bo'ladi, kasr qismi yo'qolmaydi. `m_AngularSpeed` maydoni endi "`n = 1` dagi burchak tezligi" degan ma'noni
oladi.

### 3.2. Skriptni qayta nomlash

Skriptimiz endi shunchaki "elektron orbitasi" emas, butun Bor modeli. Uning nomini tayyor loyihadagidek
`BohrAtom2D` ga o'zgartiramiz ("2D": hammasi bitta tekislikda).

**Sahna skriptni qanday eslab qoladi?** 00-darsda ko'rdik: har bir asset'ning `.meta` fayli bor, unda **GUID**
yozilgan. Sahna fayli skriptni **nomi bilan emas, GUID'i bilan** eslaydi. Sizning sahnangizda (`AtomSimulation.unity`)
`Atom` obyektining komponenti shunday yozilgan:

```
m_Script: {fileID: 11500000, guid: 28e8e5b19942f3549be0a2681ad89201, type: 3}
```

Bu `ElectronOrbit.cs.meta` dagi GUID'ning o'zi. Demak:

- **Unity'ning Project oynasida** qayta nomlasangiz, Unity `.meta` faylni ham birga qayta nomlaydi, GUID o'zgarmaydi.
  Sahnadagi havola uzilmaydi, Inspector'dagi qiymatlar ham saqlanadi.
- **Finder yoki Explorer'da** faqat `.cs` faylni qayta nomlasangiz, eski `.meta` "egasiz" qoladi. Unity uni o'chiradi
  va yangi faylga **yangi GUID** bilan yangi `.meta` yaratadi. Sahna eski GUID'ni qidiradi, topolmaydi: komponent
  "Missing" bo'lib qoladi (dars oxiridagi jadvalda o'lchangan).

Shuning uchun asset'larni doim Unity ichida qayta nomlang va ko'chiring.

Class nomi ham fayl nomiga mos bo'lsin. 01-darsda ko'rdik, Unity 6.6 nomlar farq qilganda ham ishlaydi, lekin bir xil
nom chalkashlikning oldini oladi.

### 3.3. Amal

1. Project oynasida `Assets/AtomSim/Runtime/Bohr/ElectronOrbit.cs` ni tanlang. **F2** (Mac: **Return**) yoki o'ng tugma
   → **Rename**. Yangi nom `BohrAtom2D`, **Enter**. Kengaytmani (`.cs`) Unity o'zi qoldiradi.
2. VS Code'da fayl endi `BohrAtom2D.cs` deb ataladi. Uni oching, hammasini belgilang va 3.4-bo'limdagi matn bilan
   almashtiring. Saqlang.
3. Unity'ga qayting. Hierarchy'da `Atom` ni tanlang: Inspector'da endi **Bohr Atom 2D** komponenti, qiymatlari o'sha:
   Electron, Line Material, Level Spacing 4, Angular Speed 2.4, ikkita rang.

Sahna fayli o'zgarmaydi: unda GUID turibdi, GUID esa o'sha.

### 3.4. Kod

`BohrAtom2D.cs` ning to'liq matni:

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
        [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
        [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);

        readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
        int m_Level = 1;
        float m_Angle;

        void Start() {
            for (int level = 1; level <= MaxLevel; level++) {
                m_Orbits[level - 1] = CreateOrbit(level);
            }
            SetLevel(m_Level);
        }

        void Update() {
            HandleKeyboard();

            float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
            m_Angle += angularSpeed * Time.deltaTime;
            float radius = m_Level * m_LevelSpacing;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * radius;
        }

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
        }

        LineRenderer CreateOrbit(int level) {
            GameObject orbit = new GameObject($"Orbit n={level}");
            orbit.transform.SetParent(transform, false);

            LineRenderer line = orbit.AddComponent<LineRenderer>();
            line.sharedMaterial = m_LineMaterial;
            line.useWorldSpace = false;
            line.loop = true;

            float radius = level * m_LevelSpacing;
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

1-qadamdagi fayldan farqlari:

- class nomi `BohrAtom2D`, izoh (`/// <summary>`) yangilandi;
- `Update` da burchak tezligi `n × n × n` ga bo'linadi (3.1-bo'lim).

Qolgan hamma narsa o'sha. Sizning faylingizdagi farqlar (`new(...)`, `private void Update` va hokazo) shu bilan
yo'qoladi.

### 3.5. Ishga tushirib ko'ring

- **Play**. `n = 1` da elektron avvalgidek aylanadi: bir aylanish 2.6 soniya.
- Yuqori strelka: `n = 2`. Elektron 8 barobar sekinlashadi, bir aylanish 21 soniya.
- Yana to'rt marta bosib, `n = 6` ga chiqing. Elektron deyarli turib qoladi: soniyasiga `0.0111 × 24 = 0.27` birlik
  siljiydi, bir aylanish 9.5 daqiqa. Diqqat bilan qarasangiz, sekin harakatlanayotgani ko'rinadi.
- Pastki strelka bilan `n = 1` ga qayting: elektron yana tez aylanadi.

Unity'da o'lchadim: burchak tezligi `n = 1` da 2.400 rad/s, `n = 2` da 0.300 rad/s, `n = 6` da taxminan 0.011 rad/s.
Qayta nomlashdan keyin sahnadagi komponent o'sha GUID bilan qoldi, Inspector'dagi hamma qiymatlar saqlandi.

## 4-qadam. Silliq o'tish

### 4.1. Sakrash va ko'z

Hozir `n` o'zgarsa, elektron bir kadrda yangi orbitaga "teleport" bo'ladi. Fizika nuqtai nazaridan bu to'g'ri: Bor
modelida o'tish bir zumda bo'ladi, oraliq yo'l yo'q. Buni **kvant sakrashi** deyishadi. Kvant mexanikasida (06-dars)
esa elektronning aniq "yo'li" haqida gapirishning o'zi ma'nosiz bo'lib qoladi.

Lekin ekranda ko'z elektronni yo'qotib qo'yadi: u qayoqqa ketdi? Shuning uchun **faqat chizilgan radiusni** bir necha
o'ndan bir soniya ichida silliq o'zgartiramiz. `n`, energiya va burchak tezligi esa bir zumda o'zgaradi. Bu sof
ko'rinish uchun qilingan narsa, fizika emas.

### 4.2. `Lerp`: ikki son orasidan tanlash

```
Lerp(a, b, t) = a + (b − a) × t
```

`t` 0 dan 1 gacha son: 0 bo'lsa natija `a`, 1 bo'lsa `b`, 0.5 bo'lsa roppa-rosa o'rtasi. `a = 4`, `b = 8`:

| `t` | Hisob | Natija |
|---|---|---|
| 0 | 4 + 4 × 0 | 4 |
| 0.25 | 4 + 4 × 0.25 | 5 |
| 0.5 | 4 + 4 × 0.5 | 6 |
| 1 | 4 + 4 × 1 | 8 |

Nomi inglizcha "linear interpolation" (chiziqli oraliq qiymat) so'zlaridan. Unity'da `Mathf.Lerp(a, b, t)`, u `t` ni
o'zi 0 va 1 orasida ushlaydi.

### 4.3. Har kadrda bir oz yaqinlashish

G'oya: har kadrda chizilgan radiusni qolgan masofaning bir qismiga yaqinlashtiramiz:

```csharp
m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), 0.1f);
```

Har kadrda qolgan masofaning 10% i yopiladi, 90% i qoladi. Radius 4 dan 8 ga:

| Kadr | Radius | Qolgan masofa |
|---|---|---|
| 0 | 4 | 4 |
| 1 | 4 + 4 × 0.1 = 4.40 | 3.60 |
| 2 | 4.40 + 3.60 × 0.1 = 4.76 | 3.24 |
| 3 | 5.08 | 2.92 |
| 6 | 5.87 | 2.13 |

Boshida tez, oxirida sekin: ko'zga yoqimli harakat. Lekin bitta katta muammo bor. Qolgan masofa har **kadrda**
0.9 ga ko'payadi, 6 kadrdan keyin `0.9 × 0.9 × 0.9 × 0.9 × 0.9 × 0.9 = 0.9 ^ 6 = 0.53` (02-darsdagi daraja). 0.1
soniyada esa turli monitorlarda turlicha kadr bo'ladi:

| Monitor | 0.1 soniyada kadrlar | Qolgan masofa | Radius |
|---|---|---|---|
| 60 Hz | 6 | `4 × 0.9 ^ 6 = 2.13` | 5.87 |
| 165 Hz | 16.5 | `4 × 0.9 ^ 16.5 = 0.70` | 7.30 |

Bu 01-darsdagi muammoning o'zi (3.4-bo'lim: `deltaTime` siz tezlik kompyuterga bog'liq edi). O'lchadim: 60 va 165 kadr
bilan radiuslar ketma-ketligi kadrma-kadr bir xil chiqdi (4.40, 4.76, 5.08, 5.38, ...), demak vaqt bo'yicha
harakat turlicha.

### 4.4. Yarim yo'l vaqti

Yechim: qoidani kadr bilan emas, **vaqt** bilan aytamiz: "har 0.1 soniyada qolgan masofa **yarmiga** kamaysin". Bu
**yarim yo'l vaqti** (fizikada radioaktiv moddalarning **yarim yemirilish davri**, half-life, xuddi shu g'oya).

| Vaqt | Qolgan masofa | Radius (4 dan 8 ga) |
|---|---|---|
| 0 | 4 | 4 |
| 0.1 s | 2 | 6 |
| 0.2 s | 1 | 7 |
| 0.3 s | 0.5 | 7.5 |
| 0.5 s | 0.125 | 7.875 |

0.3 soniyada elektron yo'lning 7/8 qismini bosib o'tadi. `t` soniyadan keyin qolgan ulush:

```
qolgan ulush = 0.5 ^ (t / 0.1)
```

`t = 0.2`: `0.5 ^ 2 = 0.25`, qolgan masofa `4 × 0.25 = 1`. Jadval bilan mos.

**Bitta kadr uchun** `t` o'rniga kadr vaqti `dt` qo'yiladi. Qolgan ulush `0.5 ^ (dt / 0.1)`, kadrda yopiladigan ulush
esa `1 − 0.5 ^ (dt / 0.1)`. Aynan shu son `Lerp` ning uchinchi qiymati bo'ladi.

**Nega bu har qanday kadr tezligida ishlaydi.** Daraja ko'rsatkichlari ko'paytirishda qo'shiladi (1.1-bo'lim):
`0.5^a × 0.5^b = 0.5^(a + b)`. Qo'lda hisoblaymiz:

- **60 Hz**: `dt = 1/60 = 0.01667`, `dt / 0.1 = 0.1667`. `0.5 ^ 0.1667 = 0.891`: bu o'ziga 6 marta ko'paytirilganda
  0.5 beradigan son (`0.891 ^ 6 = 0.500`). Har kadrda 89.1% qoladi, `Lerp` ga `1 − 0.891 = 0.109` beriladi. 6 kadrdan
  keyin (0.1 s) qolgan ulush `0.891 ^ 6 = 0.5`.
- **165 Hz**: `dt = 0.00606`, `dt / 0.1 = 0.0606`, `0.5 ^ 0.0606 = 0.959`. Har kadrda 95.9% qoladi, `Lerp` ga 0.041
  beriladi. 16.5 kadrdan keyin (0.1 s) qolgan ulush `0.959 ^ 16.5 = 0.5`.

Kadr qisqa bo'lsa, har kadrda kamroq yuradi, lekin kadrlar ko'proq: 0.1 soniyada ikkalasi ham roppa-rosa yarim yo'lni
bosadi.

Tayyor loyihada xuddi shu narsa `1f - Mathf.Exp(-8f * dt)` deb yozilgan. Bu ham "har vaqt bo'lagida qolgan masofaning
bir xil ulushi", faqat 0.5 o'rniga boshqa asos bilan. Uning yarim yo'l vaqti 0.087 soniya, bizniki 0.1.

### 4.5. Kod

Yangi maydonlar:

```diff
         [SerializeField] float m_LevelSpacing = 4f;
         [SerializeField] float m_AngularSpeed = 2.4f;
+        [SerializeField] float m_RadiusHalfLife = 0.1f;
         [SerializeField] Color m_OrbitColor = new Color(0.45f, 0.5f, 0.62f, 0.35f);
         [SerializeField] Color m_CurrentOrbitColor = new Color(0.25f, 0.75f, 1f, 0.9f);
 
         readonly LineRenderer[] m_Orbits = new LineRenderer[MaxLevel];
         int m_Level = 1;
         float m_Angle;
+        float m_VisualRadius;
```

`Start` ning oxiri, `Update` va yangi `RadiusOf` funksiyasi:

```diff
                 m_Orbits[level - 1] = CreateOrbit(level);
             }
             SetLevel(m_Level);
+            m_VisualRadius = RadiusOf(m_Level);
         }
 
         void Update() {
             HandleKeyboard();
 
+            float dt = Time.deltaTime;
+            float t = 1f - Mathf.Pow(0.5f, dt / m_RadiusHalfLife);
+            m_VisualRadius = Mathf.Lerp(m_VisualRadius, RadiusOf(m_Level), t);
+
             float angularSpeed = m_AngularSpeed / (m_Level * m_Level * m_Level);
-            m_Angle += angularSpeed * Time.deltaTime;
-            float radius = m_Level * m_LevelSpacing;
-            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * radius;
+            m_Angle += angularSpeed * dt;
+            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_VisualRadius;
         }
 
+        float RadiusOf(int level) => level * m_LevelSpacing;
+
         void HandleKeyboard() {
```

`CreateOrbit` ichida:

```diff
             line.loop = true;
 
-            float radius = level * m_LevelSpacing;
+            float radius = RadiusOf(level);
             float step = 2f * Mathf.PI / OrbitPoints;
```

- **`m_RadiusHalfLife`**: yarim yo'l vaqti, soniyada. Inspector'da **Radius Half Life**.
- **`m_VisualRadius`**: elektronning **chizilgan** radiusi. U `RadiusOf(m_Level)` ga silliq yaqinlashadi.
- **`Start` da `m_VisualRadius = RadiusOf(m_Level)`**: Play boshida elektron darhol o'z orbitasida tursin. Bu qatorsiz
  `m_VisualRadius` 0 dan boshlanadi va elektron yadrodan suzib chiqib keladi (o'lchangan).
- **`Mathf.Pow(0.5f, x)`**: 0.5 ning `x` darajasi (02-darsdagi `pow`).
- **`dt`** bir kadr vaqti, ikki joyda kerak, shuning uchun o'zgaruvchiga oldik.
- **`RadiusOf(int level)`**: chizilgan radiusning formulasi endi bitta joyda. Orbitalar ham, elektron ham shundan
  foydalanadi: formulani o'zgartirsangiz (1-tajriba), ikkalasi birga o'zgaradi. `=>` 1.10-bo'limdagi qisqa yozuv.

### 4.6. Ishga tushirib ko'ring

- **Play**. Elektron `n = 1` da, avvalgidek.
- Yuqori strelka: elektron sakramasdan, spiral bo'ylab tashqariga suzib, taxminan 0.3 soniyada 2-orbitaga o'tadi.
  Pastki strelka: ichkariga suzib qaytadi. Orbitalarning rangi esa darhol almashadi: `n` bir zumda o'zgardi.
- Strelkani tez-tez besh marta bosing: elektron to'xtamasdan 6-orbitaga suzib boradi.
- Play paytida `Atom` dagi **Radius Half Life** ni `1` qiling: o'tish ancha sekin, 1 soniyada yarim yo'l. `0` qilsangiz,
  elektron yana bir kadrda sakraydi (`dt / 0` cheksiz, `0.5` ning cheksiz darajasi 0, demak `t = 1`). Oxirida `0.1` ga
  qaytaring (Play'dan chiqqanda o'zi qaytadi).

Unity'da o'lchadim. Kadr tezligini 60 va 165 qilib, 4 dan 8 ga o'tishni kadrma-kadr yozib oldim. Ikkala holatda ham
radius 4.4-bo'limdagi jadval bo'yicha o'zgardi (0.1 s da 6.0, 0.2 s da 7.0, 0.3 s da 7.5, 0.5 s da 7.875), farq
0.008 birlikdan oshmadi. Bitta kadr tasodifan 0.224 soniya cho'zilganda ham elektron o'sha kadrda `8 − 4 × 0.5 ^ 2.24 =
7.15` ga sakradi, ya'ni o'sha egri chiziqdan chiqmadi. `Radius Half Life` 0 bo'lganda radius birinchi kadrdayoq 8 bo'ldi.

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

## Nima buzilsa nima bo'ladi

Hammasini Unity'da ataylab buzib, o'lchadim:

| O'zgarish | Natija | Xabar bormi |
|---|---|---|
| `AtomSim.Runtime` da `Unity.InputSystem` havolasi yo'q | kod kompilyatsiya bo'lmaydi | ha: `ElectronOrbit.cs(3,19): error CS0234: The type or namespace name 'InputSystem' does not exist in the namespace 'UnityEngine' (are you missing an assembly reference?)` |
| `AtomSim.Tests` da `"AtomSim.Runtime"` havolasi yo'q | testlar kompilyatsiya bo'lmaydi | ha: `HydrogenTests.cs(1,15): error CS0234: The type or namespace name 'Physics' does not exist in the namespace 'AtomSim' (are you missing an assembly reference?)` |
| `EnergyEv` da `/ (n * n)` o'rniga `/ n` | Play ishlaydi, `n = 2` da `E = -6.80 eV`; 7 testdan 4 tasi qizil | faqat testlarda: `Expected: -3.4009999999999998d +/- 0.001d  But was: -6.8028465614969997d` |
| `EnergyEv` da `-RydbergEv * (1 / (n * n))` | `n = 2` dan boshlab hamma energiya 0; 7 testdan 5 tasi qizil | kompilyator jim; testda: `Expected: less than 0.0d  But was: 0.0d` |
| `[TestCase(1, -13.6)]` (`-13.606` o'rniga) | bitta test qizil | `Expected: -13.6d +/- 0.001d  But was: -13.605693122993999d` |
| `ElectronOrbit.cs` Unity'dan tashqarida (Explorer/Finder) qayta nomlangan | `Atom` dagi komponent "Missing", elektron aylanmaydi, orbitalar chizilmaydi | sariq ogohlantirish: `A meta data file (.meta) exists but its asset '...' can't be found. When moving or deleting files outside of Unity, please ensure that the corresponding .meta file is moved or deleted along with it.` |
| `Lerp` ga `t` o'rniga doimiy `0.1f` | o'tish kadr tezligiga bog'liq: 0.1 s da 60 Hz'da 5.87, 165 Hz'da 7.30 | yo'q |
| `Start` da `m_VisualRadius = RadiusOf(m_Level)` yo'q | Play boshida elektron yadrodan chiqib, taxminan yarim soniyada 1-orbitaga yetadi | yo'q |

**Butun sonlarni bo'lish tuzog'i** (to'rtinchi qator). `1 / (n * n)` da ikkala son ham `int`. C# da `int` ni `int` ga
bo'lsangiz, natija ham `int` bo'ladi va kasr qismi **tashlab yuboriladi**: `1 / 4 = 0`, `7 / 2 = 3`. Shuning uchun
`n = 2` da `-13.6 × 0 = 0`. Bizning formulada `-RydbergEv / (n * n)` `double` ni `int` ga bo'ladi, natija `double`,
kasr saqlanadi. Kompilyator bu xatoni sezmaydi, uni faqat test topdi.

## Git

Dars tugagach:

```
git add .
git status
git commit -m "Lesson 03: Hydrogen energy levels, asmdef, first tests, BohrAtom2D"
git push
```

`git status` da:

- yangi fayllar va ularning `.meta` lari: `Runtime/AtomSim.Runtime.asmdef`, `Runtime/Physics/Hydrogen.cs`,
  `Tests/Editor/AtomSim.Tests.asmdef`, `Tests/Editor/HydrogenTests.cs`, papkalar uchun `Physics.meta`, `Tests.meta`,
  `Editor.meta`;
- `renamed: .../ElectronOrbit.cs -> .../BohrAtom2D.cs` va xuddi shunday `.meta` uchun. Git qayta nomlashni fayllar
  mazmunining o'xshashligidan o'zi topadi. Sizning `ElectronOrbit.cs` ingiz va dars oxiridagi `BohrAtom2D.cs` bilan
  tekshirdim: ikkalasi ham `renamed` bo'lib chiqdi.

Sahna fayli o'zgarmaydi. 02-darsning 5-qadami (MSAA) hali push qilinmagan bo'lsa, uni ham alohida commit qiling.

## Ixtiyoriy tajribalar

1. **Haqiqiy nisbatdagi radiuslar.** `RadiusOf` ni vaqtincha shunday qiling:

   ```csharp
   float RadiusOf(int level) => level * level * m_LevelSpacing / MaxLevel;
   ```

   Radiuslar `n × n × 4 / 6`: 0.67, 2.67, 6, 10.67, 16.67, 24. Eng tashqi orbita avvalgidek 24 da, demak hammasi
   ekranga sig'adi, nisbatlar esa haqiqiy (1 : 4 : 9 : 16 : 25 : 36). **Play**: `n = 1` da elektron va uning orbitasi
   yadro nuri ichida yo'qolib ketadi (markaz pushtiroq tusga kiradi: ikki nur qo'shildi), ichki orbitalar yadroga
   yopishib turadi, tashqilari keng tarqalgan. Strelka bilan `n = 3` ga chiqsangiz, elektron ko'rinadi. Unity'da
   render qilib qaradim. Oxirida `level * m_LevelSpacing` ga qaytaring.
2. **O'zingiz test yozing.** `HydrogenTests` ga yana bitta test qo'shing:

   ```csharp
   [Test]
   public void Jump2To3_Needs1_89eV() {
       double gap = Hydrogen.EnergyEv(3) - Hydrogen.EnergyEv(2);
       Assert.That(gap, Is.EqualTo(1.89).Within(0.01));
   }
   ```

   Kutilgan qiymatni 1.8-bo'limdagi jadvaldan oldik. **Run All**: 8 ta yashil. Bu 1.89 eV ni eslab qoling: 05-darsda
   u vodorodning qizil nuri bo'lib chiqadi.

## Lug'at

| So'z | Ma'nosi |
|---|---|
| darajali yozuv, `1.6e-19` | `1.6 × 10⁻¹⁹`: kasr nuqtasini 19 xona chapga surish |
| kvadrat, kub | `n × n = n²`, `n × n × n = n³` |
| kuch, nyuton (N) | itarish yoki tortish; 1 N taxminan 100 g olmaning og'irligi |
| doira uchun kerak kuch | `m × v × v / r`: doira bo'ylab yurish uchun markazga qarab qancha tortish kerak |
| zaryad, kulon (C) | elektr zaryadi va uning o'lchovi; proton `+1.602e-19` C, elektron `−1.602e-19` C |
| Kulon qonuni | `k × q₁ × q₂ / (r × r)`: zaryadlar orasidagi kuch |
| teskari kvadrat | masofa 2 barobar oshsa, ta'sir 4 barobar kamayadi |
| energiya, joul (J) | ish qila olish qobiliyati va uning o'lchovi |
| kinetik energiya | harakat energiyasi: `m × v × v / 2` |
| potensial energiya | joylashuv energiyasi; zaryadlar uchun `−k × q × q / r`, uzoqda 0 |
| to'liq energiya | kinetik + potensial; manfiy bo'lsa elektron bog'langan |
| elektronvolt (eV) | `1.602e-19` J: elektron 1 voltdan o'tganda oladigan energiya |
| Bor qoidasi | `m × v × r = n × hbar`: faqat shu orbitalarga ruxsat bor |
| `hbar` (`ħ`) | `1.0546e-34`: Plank doimiysi `2 × π` ga bo'lingan |
| Bor radiusi | `n = 1` orbitaning radiusi, 0.0529 nm |
| energiya darajasi | `E(n) = −13.6 / (n × n)` eV |
| asosiy holat, uyg'ongan holat | `n = 1` / `n = 2, 3, ...` |
| Ridberg energiyasi | 13.6 eV: vodoroddan elektronni chiqarish uchun kerak energiya |
| kvant sakrashi | elektronning bir darajadan boshqasiga bir zumda, oraliq yo'lsiz o'tishi |
| `static` class | obyekt yaratmasdan class nomi orqali chaqiriladigan funksiyalar to'plami (`Mathf`, `Hydrogen`) |
| `double` | 15–16 raqam aniqlikdagi kasr son (`float` da 7 ta) |
| `=>` | bitta ifodali funksiyaning qisqa yozuvi |
| `:F2` | sonni matnda ikki xonali kasr bilan yozish |
| test, NUnit | kodni tekshiradigan kod / Unity testlari asoslangan kutubxona |
| `[Test]`, `[TestCase]` | test funksiyasi belgisi / bitta testni bir nechta qiymat bilan ishga tushirish |
| `Assert.That`, `Within` | shartni tekshirish, bajarilmasa test yiqiladi / ruxsat etilgan farq |
| Test Runner, EditMode test | testlar oynasi (Window → General → Test Runner) / Play'siz, Editor ichida ishlaydigan test |
| assembly | kompilyatsiya qilingan kod to'plami (`.dll`) |
| Assembly Definition (asmdef) | papkadagi kodni alohida nomli assembly'ga yig'adigan fayl |
| reference (havola) | assembly ko'ra oladigan boshqa assembly'lar ro'yxati |
| butun sonlarni bo'lish | `int / int` kasrni tashlaydi: `1 / 4 = 0` |
| `Lerp(a, b, t)` | `a + (b − a) × t`: ikki son orasidan tanlash |
| yarim yo'l vaqti (half-life) | qolgan masofa yarmiga kamayadigan vaqt; kadr tezligiga bog'liq bo'lmagan silliqlash |

## Keyingi dars

04-darsda **foton** keladi. Yorug'lik nima, to'lqin uzunligi va rang qanday bog'liq, nega foton energiyasi
`E = h × c / to'lqin uzunligi`. Sichqoncha bilan bosgan joyingizdan atomga foton uchadi, uni to'lqin shaklida
chizamiz. Elektron uni faqat energiyasi darajalar orasidagi farqqa mos kelsagina yutadi: bu darsdagi 10.2 eV aynan
shu yerda ishga tushadi.

Shu dars tugagach yozing. Xohlasangiz, ishingizni ko'rib chiqaman.

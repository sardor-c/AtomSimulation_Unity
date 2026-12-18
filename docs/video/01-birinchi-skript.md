# 01-video. Birinchi skript: yadro atrofida aylanayotgan elektron

Asosi: [01-dars](../01-birinchi-skript.md). Belgilar [README](README.md) da tushuntirilgan.

**Video oxirida tomoshabinda**: `Atom` ichida yadro va elektron, `ElectronOrbit` skripti elektronni doira bo'ylab
aylantiradi, strelkalar orbitani `n = 1..6` gacha almashtiradi, kamera hamma orbitani sig'diradigan `z = -55` da.

**Darsdan farqlari**:

- Kod Java/K&R uslubida (`{` qator oxirida), 02-darsdagi kabi. Darsda 01 Allman uslubida edi, kod bir xil.
- Kod muharriri Rider emas, **VS Code** (00-video, C1–C3).
- Qo'lda hisoblangan misollar 165 Hz o'rniga **60 Hz** bilan (ko'p tomoshabinning monitori shunday).
- Darsda kamera `-55` ga 5-qadamning o'rtasida o'tkaziladi. Videoda D qismi "`n = 5` da elektron ekrandan chiqib
  ketyapti!" degan savol bilan tugaydi, E qismida FOV bilan sababini topib, kamerani `-55` ga qo'yamiz.
- Kamera piramidasini yon tomondan ko'rish (darsda 5.6, 8-band) E qismining boshiga, nazariyadan oldin ko'chdi.

**Yozishdan oldin**:

- Video loyihasi 00-videoning oxiridagi holatda: `AtomSimulation` sahnasi, `Main Camera` (fon `020204`),
  `Directional Light`.
- Loyiha ildiziga kurs loyihangizdagi `.editorconfig` faylini nusxalang (kamerasiz). U VS Code'ning C# kengaytmasiga
  qavs uslubini aytadi: **Format Document** (**Shift+Option+F**) faylni shu uslubga keltiradi. B4 da bir gap bilan
  tushuntirasiz, git'ga shu videoning commit'i bilan kiradi.
- `QO'L` kadrlari uchun: ipga bog'langan kalit (A5), stakan yoki likopcha, ip, chizg'ich (C2), qog'oz, sirkul yoki
  stakan tagi, qalam (C3, C4), telefon sekundomeri (C10), qog'oz sochiq trubkasi (E1).
- Hook'ni (A1) eng oxirida yozing.

---

## Qism A. Atom va sahna (~17 daq)

### A1. Hook (~0:30)

**KADR**: EKRAN (video oxiridagi natija), keyin KAMERA.

**AMAL**: Play. Elektron aylanadi. Yuqori strelka bilan `n = 1 → 6`, pastki bilan qaytadi.

**MATN**:

> Bugungi videoning oxirida ekranda shu bo'ladi: yadro, uning atrofida aylanayotgan elektron, strelkalar bilan
> elektron bir orbitadan boshqasiga sakraydi. Buning uchun birinchi C# skriptimizni yozamiz. Va maktabdagi eng
> "qo'rqinchli" ikki so'z, sinus va kosinusni, oddiy doira va ip bilan tushunib olamiz.

### A2. Bugun nima qilamiz (~1 daq)

**KADR**: KAMERA.

**MATN**:

> Oldingi videoda bo'sh, deyarli qora sahna yaratdik. Bugun unga atom qo'yamiz.
>
> Oldindan aytib qo'yay: bugungi atom rasmi **noto'g'ri**. Haqiqiy elektron yadro atrofida sayyora kabi aylanmaydi.
> Lekin fizika tarixi ham aynan shu rasmdan boshlangan. Uning xatolarini tuzatish yuz yil oldin butun kvant
> mexanikasini tug'dirgan. Biz ham shu yo'ldan boramiz: avval eski rasm, keyin uning muammolari, keyin haqiqiy
> atom.

### A3. Atom nima (~2.5 daq)

**KADR**: KAMERA, GRAFIKA `G01-1`, `G01-2`.

**MATN**:

> Qo'lingizdagi telefon, havo, suv, o'zingiz: hammasi **atom**lardan tuzilgan. Atom juda kichik. Eng kichigi,
> vodorod atomining diametri taxminan 0.1 nanometr. Nanometr bu metrning milliarddan biri.
>
> Taqqoslaymiz. Bir tola sochning qalinligi taxminan 0.07 millimetr, ya'ni 70 ming nanometr. 70 mingni 0.1 ga
> bo'lamiz: soch qalinligiga 700 mingta vodorod atomi qator bo'lib sig'adi.
>
> Har bir atomning ikki qismi bor. O'rtada **yadro**: og'ir va juda kichik. Atrofida **elektron**lar: yengil.
>
> Biz **vodorod**ni olamiz, chunki u eng oddiysi: yadrosi bitta **proton**, atrofida bitta elektron. Koinotdagi
> atomlarning taxminan 90 foizi vodorod. Eng muhimi, vodorod uchun kvant mexanikasi tenglamalarini aniq yechish
> mumkin, kursning oxirida aynan shu yechimlarni chizamiz.
>
> Ikkita son. Proton elektrondan **1836 marta og'ir**: shuning uchun yadro deyarli qimirlamaydi, harakatni elektron
> qiladi. Va yadro atomdan **taxminan 60 ming marta kichik**. Atom katta stadion bo'lsa, yadro uning o'rtasidagi qum
> donasi. Atomning deyarli hamma joyi bo'shliq.
>
> Shuning uchun bizning sahnadagi o'lchamlar **haqiqiy emas**. Orbitaning radiusi 4 bo'lsa, haqiqiy yadro 4 ni 60
> mingga bo'lganicha, 0.00007 bo'lardi va hech qachon ko'rinmasdi. Biz yadroni ko'rinadigan qilib katta chizamiz.
> Fizik chizmalarda bu odatiy hol, faqat buni yodda tuting.

**MONTAJ**: har bir son ekranga: `0.1 nm`, `70 000 nm / 0.1 nm = 700 000`, `× 1836`, `÷ 60 000`.

### A4. Zaryad (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G01-3`.

**MATN**:

> Proton va elektronda **elektr zaryadi** bor. Zaryad ikki xil: musbat va manfiy. Proton musbat, elektron manfiy.
> Qoida juda oddiy: har xil zaryadlar bir-birini **tortadi**, bir xillari **itaradi**.
>
> Magnitga o'xshaydi: qarama-qarshi qutblar yopishadi, bir xillari qochadi. Zaryadlar qanchalik yaqin bo'lsa,
> tortishish shunchalik kuchli. Aniq formulasi uchinchi videoda.
>
> Demak yadro elektronni o'ziga tortadi. Unda savol: **nega elektron yadroga yopishib qolmaydi?**

### A5. Sayyoraviy model va uning muammosi (~2.5 daq)

**KADR**: QO'L (ipga bog'langan kalitni aylantirasiz), keyin GRAFIKA `G01-4`.

**MATN**:

> 1911 yilda Rezerford atomning o'rtasida kichik og'ir yadro borligini tajribada topdi va shunday rasm taklif qildi:
> elektron yadro atrofida Yer Quyosh atrofida aylangandek aylanadi. Bu **sayyoraviy model**.
>
> Nega aylanayotgan narsa markazga tushmaydi? Mana, ipga kalit bog'ladim va aylantiryapman. Kalit har lahzada yon
> tomonga, to'g'ri chiziq bo'ylab ketmoqchi. Ipni qo'yib yuborsam, aynan shunday uchib ketadi. Ip esa uni doim
> markazga tortadi. Ikkalasi birga: kalit markazga tushmaydi ham, uchib ketmaydi ham, doira chizadi.
>
> Atomda ip vazifasini zaryadlarning tortishishi bajaradi. Muhim xulosa: **doira bo'ylab harakat uchun markazga
> yo'nalgan kuch kerak.** Kuch bo'lmasa, harakat to'g'ri chiziq bo'ladi.
>
> Lekin muammo bor. O'sha davr fizikasiga ko'ra, aylanayotgan zaryad doim yorug'lik chiqaradi va energiya yo'qotadi.
> Energiyasi kamaygan elektron spiral bo'ylab yadroga tushishi kerak edi, hisob bo'yicha soniyaning o'n milliarddan
> biridan ham tezroq. Unda hech bir atom mavjud bo'lmasdi. Atomlar esa milliardlab yil barqaror turibdi. Demak bu
> modelda nimadir tubdan noto'g'ri. Shu jumboqqa uchinchi videoda qaytamiz.
>
> Bugun kuchni hisoblamaymiz. Natijani, ya'ni doirani, to'g'ridan-to'g'ri chizamiz.

**MONTAJ**: kalitni aylantirish sekinlashtirilgan, "ipni qo'yib yuborsam" degan joyda kalitning yo'nalishiga strelka
(qo'yib yubormang, xavfli: faqat strelka bilan ko'rsating). `G01-4`: spiral bo'ylab yadroga tushayotgan elektron.

### A6. Koordinatalar va vektor (~2.5 daq)

**KADR**: KAMERA, EKRAN (Scene oynasidagi o'qlar belgisi), GRAFIKA `G01-5`, `G01-6`.

**MATN**:

> Sahnadagi har bir nuqtaning joyi uchta son bilan aytiladi. Xonaning bir burchagini boshlang'ich nuqta deb oling:
> "o'ngga 3 metr, yuqoriga 1 metr, oldinga 2 metr" degan gap istalgan joyni aniq ko'rsatadi.
>
> Unity'da: **x** o'ngga, ekranda qizil. **y** yuqoriga, yashil. **z** oldinga, ekran ichiga, ko'k. Markaz
> (0, 0, 0). Manfiy son teskari tomon: x manfiy bo'lsa chapga.
>
> Bizning atom `z = 0` tekisligida yotadi, kamera esa unga to'g'ri oldidan qaraydi. Shuning uchun atomni qog'ozdagi
> rasmdek ko'ramiz.
>
> Uchta son doim birga yuradi, shuning uchun ularni bitta narsa deb qaraymiz. Bunday guruh **vektor** deyiladi.
> Uni markazdan shu nuqtagacha chizilgan strelka deb tasavvur qiling. Unity'da turi `Vector3`, uchta son.
>
> Vektor bilan bitta amal hozir kerak: songa ko'paytirish. Har bir sonni alohida ko'paytiramiz. (0.5, 0.866, 0)
> karra 4: (2, 3.464, 0). Strelka yo'nalishi o'zgarmadi, uzunligi 4 barobar oshdi. Elektronni kerakli masofaga
> aynan shu amal qo'yadi.

**MONTAJ**: Scene oynasining yuqori o'ng burchagidagi o'qlar belgisiga yaqinlashtiring (qizil x, yashil y, ko'k z).

### A7. GameObject, komponent, Transform (~2 daq)

**KADR**: KAMERA, GRAFIKA `G01-7`.

**MATN**:

> Unity sahnasidagi har bir narsa **GameObject**. GameObject'ning o'zi bo'sh quti, deyarli hech narsa qila olmaydi.
> Unga **komponent**lar qo'shiladi va har bir komponent bitta ish qiladi. LEGO'ni tasavvur qiling: GameObject asos
> plastinka, komponentlar unga taqiladigan detallar. G'ildirak taqsangiz yuradi, chiroq taqsangiz yonadi.
>
> Har bir GameObject'da majburiy komponent bor: **Transform**. U uchta narsani saqlaydi: **Position**, o'rni;
> **Rotation**, burilishi, gradusda; **Scale**, o'lchami. Scale 1 asl o'lcham, 2 ikki barobar katta.
>
> Bitta GameObject'ni boshqasining ichiga qo'ysak, u **bola** bo'ladi, ikkinchisi **ota**. Bolaning joyi otasiga
> nisbatan yoziladi. Avtobusdagi yo'lovchini tasavvur qiling. "Haydovchidan 3 metr orqada o'tiribdi": bu uning
> avtobusga nisbatan joyi, **local** koordinata. Avtobus shahar bo'ylab yursa ham, bu gap to'g'ri. "Toshkentning
> qaysi ko'chasida": bu dunyodagi joyi, **world** koordinata, u avtobus bilan birga o'zgaradi.
>
> Bizda `Atom` ota bo'ladi, yadro va elektron uning bolalari. Atomni sursak, hammasi birga ko'chadi.

### A8. Amal: atom, yadro, elektron (~3 daq)

**KADR**: EKRAN.

**AMAL**:

1. Hierarchy'ning bo'sh joyida o'ng tugma → **Create Empty**, nomi `Atom`. Transform → **⋮** → **Reset**.
2. `Atom` ustida o'ng tugma → **3D Object → Sphere**, nomi `Nucleus`. Position `(0, 0, 0)`, Scale `(2, 2, 2)`.
3. Inspector'da komponentlarni ko'rsating: **Transform**, **Mesh Filter**, **Mesh Renderer**, **Sphere Collider**.
   Sphere Collider → **⋮** → **Remove Component**.
4. Yana `Atom` ustida: **3D Object → Sphere**, nomi `Electron`. Position `(4, 0, 0)`, Scale `(1, 1, 1)`. Sphere
   Collider'ni olib tashlang.

**MATN**:

> Hierarchy'da o'ng tugma, **Create Empty**: bo'sh GameObject. Nomi `Atom`. Unity uni Scene oynasining o'rtasiga
> qo'ygan bo'lishi mumkin, shuning uchun Transform menyusidan **Reset**: hammasi nol, Scale bir.
>
> `Atom` ustida o'ng tugma, **3D Object, Sphere**. Shar `Atom` ning bolasi bo'lib yaratildi, ko'ryapsizmi, biroz
> o'ngga surilgan. Nomi `Nucleus`, ya'ni yadro. Joyi markazda, Scale 2.
>
> Shar to'rtta komponentdan iborat. **Transform**: joyi. **Mesh Filter**: shakli, ya'ni qaysi uchburchaklardan
> tuzilgani. **Mesh Renderer**: shu shaklni chizadi. **Sphere Collider**: urilishni sezish uchun. Atomda hech narsa
> urilmaydi, shuning uchun uni olib tashlaymiz.
>
> Ikkinchi shar, `Electron`. Joyi `x = 4`: markazdan 4 birlik o'ngda. Unity'ning shari Scale 1 da diametri 1 birlik.

**MONTAJ**: nom o'zgartirish tugmasini ekranga yozing: Mac'da Return, Windows'da F2 (yoki sekin ikki marta bosish).

### A9. Material (~2 daq)

**KADR**: EKRAN.

**AMAL**:

1. Project: `Assets/AtomSim` ichida **Create → Folder** `Materials`.
2. `Materials` ichida **Create → Material**, nomi `Nucleus`. Shader `Universal Render Pipeline/Lit` ekanini
   ko'rsating. **Surface Inputs → Base Map** rang qutisi → Hexadecimal `FF7040`.
3. Xuddi shunday `Electron`, rang `40A0FF`.
4. Materiallarni sudrab Hierarchy'dagi `Nucleus` va `Electron` ga tashlang.

**MATN**:

> Mesh Renderer shaklni chizadi, lekin qanday rangda? Buni **material** aytadi. Material ikki narsadan iborat:
> **shader**, ya'ni sirt qanday hisoblanishini aytuvchi videokarta dasturi, va uning sozlamalari: rang,
> yaltiroqlik va hokazo.
>
> URP'ning standart shader'i **Lit**, "yoritilgan": yorug'lik tushgan tomon yorug', narigi tomoni qorong'i.
> Sahnadagi `Directional Light` shuning uchun kerak. Ikkinchi videoda o'z shader'imizni yozamiz va yadroni o'zi
> porlaydigan qilamiz.
>
> Yadro to'q sariq, `FF7040`. Elektron havorang, `40A0FF`. Bu ranglar shartli: haqiqiy proton va elektronning rangi
> yo'q, ajratib turish uchun tanladik.

### A10. Kamera va tekshirish (~2 daq)

**KADR**: EKRAN.

**AMAL**:

1. `Main Camera`: Position `(0, 0, -30)`, Rotation `(0, 0, 0)`. **Cmd+S**.
2. Hierarchy'da `Atom`, sichqoncha Scene ustida → **F**. Scene oynasi tepasidagi **2D** tugmasi: yoqing, keyin
   o'chiring.
3. **Play**: qora fonda katta to'q sariq va kichik havorang shar. Play'dan chiqing.
4. `Atom` Position `x` = `10`: ikkala shar birga suriladi. `Nucleus` va `Electron` ni tanlab, ularning Position
   qiymatlari o'zgarmaganini ko'rsating. `x` ni `0` ga qaytaring.

**MATN**:

> Kamerani markazdan 30 birlik orqaga qo'yamiz, `z = -30`, burilishsiz. Endi u aniq `z` o'qi bo'ylab atomga qaraydi.
> Cmd+S bilan saqlaymiz.
>
> Play. Qora fonda yadro va elektron. Ikkalasining yuqori o'ng tomoni yorug'roq: `Directional Light` nurni o'sha
> tomondan tushiryapti. Hozircha hech narsa qimirlamaydi.
>
> Kichik tajriba. `Atom` ni o'ngga 10 birlik suraman: yadro ham, elektron ham birga ketdi. Lekin ularning o'z
> qiymatlariga qarang: yadro hali ham 0 da, elektron 4 da. Bu **local** koordinata: otaga nisbatan joy. Atomni joyiga
> qaytaramiz.

### A11. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Atom bor, lekin u qotib turibdi. Keyingi qismda birinchi skriptimizni yozamiz.

---

## Qism B. Birinchi skript (~13 daq)

### B1. Skript bu komponent (~2 daq)

**KADR**: KAMERA.

**MATN**:

> Unity'da o'z komponentingizni yozish mumkin. Buning uchun C# tilida **class** yozasiz. Class bu qolip, chizma:
> unda qanday ma'lumotlar va qanday amallar borligi yoziladi. Uy chizmasi bitta, undan istalgancha uy qurish mumkin.
> Unity ham sahnadagi har bir komponent uchun shu qolipdan bitta nusxa yasaydi.
>
> Classni komponentga aylantiradigan narsa `: MonoBehaviour` qismi. U "bu class Unity'ning MonoBehaviour classining
> hamma imkoniyatlariga ega, ustiga yana o'zimizniki" degani. Shunda uni GameObject'ga taqish mumkin bo'ladi va
> Unity uni o'zi chaqiradi.
>
> Yana bir qoida: fayl nomi va class nomi bir xil bo'ladi. Unity'ning yangi versiyasi nomlar farq qilsa ham ishlaydi,
> lekin eskilari ishlamaydi va internetdagi deyarli hamma qo'llanma shunga tayanadi. Biz doim bir xil yozamiz.

### B2. Unity bizning kodni qachon chaqiradi (~2 daq)

**KADR**: KAMERA, GRAFIKA `G01-8`.

**MATN**:

> Oddiy dasturda kod boshidan oxirigacha bajariladi. Unity'da esa dasturning asosiy sikli Unity'ning o'zida. Biz
> faqat ma'lum nomli funksiyalar yozamiz, Unity ularni kerakli paytda chaqiradi.
>
> **Start**: bir marta, eng boshida. **Update**: **har kadrda** bir marta. Yana boshqalari ham bor, `Awake`,
> `OnDestroy`, keyinroq kerak bo'ladi.
>
> Unity bu funksiyalarni **nomi bo'yicha** topadi. Nom harfma-harf to'g'ri bo'lishi shart. `Update` ni kichik harf
> bilan yozsangiz, xato ham chiqmaydi, funksiya esa hech qachon chaqirilmaydi. Buni hozir sinab ko'ramiz.

**MONTAJ**: `G01-8`: vaqt chizig'i `Start → Update → Update → Update → ...`, har `Update` ostida kichik kadr rasmi.

### B3. Kadr va `Time.deltaTime` (~1.5 daq)

**KADR**: KAMERA, QO'L (ixtiyoriy: daftar chetiga chizilgan multfilm).

**MATN**:

> **Kadr** ekranga chizilgan bitta rasm. Daftar chetiga chizib, tez varaqlanadigan multfilmni eslang: alohida
> rasmlar tez almashsa, harakat ko'rinadi. Unity ham soniyasiga o'nlab yoki yuzlab rasm chizadi. **FPS**,
> soniyadagi kadrlar soni, shuni aytadi.
>
> Kadrlar orasidagi vaqt har doim bir xil emas: kompyuter band bo'lsa, kadr uzoqroq chiziladi. Kompyuterlarning
> tezligi ham har xil. Shuning uchun Unity har kadrda **`Time.deltaTime`** ni beradi: "oldingi kadrdan beri necha
> soniya o'tdi". 60 kadr bo'lsa, bu 1 ni 60 ga bo'lganicha, 0.0167 soniya. 120 kadrda 0.0083.
>
> **`Debug.Log`** esa Console'ga xabar yozadi. Unity'dagi eng oddiy tekshiruv usuli.

### B4. Skript yaratish va kod (~4 daq)

**KADR**: EKRAN (Unity, keyin VS Code).

**AMAL**:

1. `Assets/AtomSim` ichida `Runtime` papkasi, uning ichida `Bohr` papkasi.
2. `Bohr` ustida o'ng tugma → **Create → Scripting → MonoBehaviour Script**. **Darhol** nomini `ElectronOrbit` deb
   yozing va Return.
3. Ikki marta bosing: VS Code'da ochiladi. Unity yozgan matnni o'chirib, quyidagini yozing.

```csharp
using UnityEngine;

namespace AtomSim.Bohr {
    public sealed class ElectronOrbit : MonoBehaviour {
        void Start() {
            Debug.Log("ElectronOrbit ishga tushdi");
        }

        void Update() {
            Debug.Log($"Kadr {Time.frameCount}: dt = {Time.deltaTime} s");
        }
    }
}
```

4. **Cmd+S**, Unity'ga qayting (pastki o'ng burchakda aylanayotgan belgi). `Atom` → **Add Component** →
   `Electron Orbit`.

**MATN**:

> `Runtime` papkasi: Play paytida ishlaydigan kod. Uning ichida `Bohr`: Bor modelining kodi, bu nom keyinroq
> tushunarli bo'ladi.
>
> **Create, Scripting, MonoBehaviour Script**. Nomini **darhol** yozamiz, `ElectronOrbit`. Unity faylning ichidagi
> class nomini aynan shu paytda fayl nomidan oladi. Keyin qayta nomlasangiz, ichidagi class nomi eskicha qolib
> ketadi.
>
> VS Code'da ochamiz. Unity yozgan namunani o'chirib, o'zimiznikini yozamiz.
>
> `using UnityEngine`: Unity'ning asosiy turlarini, `Debug`, `Time` va boshqalarni, qisqa nom bilan ishlatishga
> ruxsat.
>
> `namespace AtomSim.Bohr`: classga "familiya" beramiz, to'liq nomi `AtomSim.Bohr.ElectronOrbit`. Boshqa paketlarda
> ham shu nomli class bo'lsa, to'qnashmaydi.
>
> `public sealed class ElectronOrbit : MonoBehaviour`: bizning komponent. `sealed` "bu classdan boshqa class meros
> olmaydi" degani, bizga meros kerak emas.
>
> `void Start`: `void` "funksiya hech narsa qaytarmaydi". Ichida bitta xabar.
>
> `Update` ichida har kadrda xabar: dollar belgili satrda jingalak qavs ichidagi ifoda hisoblanib, matnga qo'yiladi.
> `Time.frameCount` Play boshlanganidan beri nechanchi kadr ekani.
>
> Bir eslatma: men ochuvchi qavsni qator oxirida yozaman. Ko'p C# kodida u yangi qatorda turadi. Ikkalasi ham
> to'g'ri, did masalasi. VS Code'ga mening uslubimni loyihadagi `.editorconfig` fayli aytadi, u GitHub'da bor.
> **Shift+Option+F**, Format Document, faylni shu uslubga keltiradi.
>
> Saqlab, Unity'ga qaytamiz. Unity kodni kompilyatsiya qildi. `Atom` ni tanlab, **Add Component**, `Electron Orbit`.
> Mana bizning komponent, Transform'ning tagida.

**MONTAJ**: kod yozilishi 2–3x tezlikda, har qator tushuntirilganda oddiy tezlik va shu qatorga yaqinlashtirish.

### B5. Play: Console (~2 daq)

**KADR**: EKRAN.

**AMAL**: **Play**. Console to'xtovsiz suriladi. **Pause** (**Cmd+Shift+P**), Console'ni yuqoriga suring. Birinchi
qatorlarni o'qing. Play'dan chiqing.

**MATN**:

> Play va Console'ga qarang. Birinchi qator bir marta: `ElectronOrbit ishga tushdi`. Keyin har kadrda bittadan, shu
> qadar tez yog'iladiki, Console to'xtovsiz pastga suriladi.
>
> Pauza qilib, boshiga qaytamiz. Birinchi kadrlarda `dt` <ekrandagi son>. <0.02 bo'lsa:> Bu haqiqiy o'lchov emas:
> Unity'da hali "oldingi kadr" yo'q, shuning uchun u boshlang'ich qiymat beradi. Keyingi kadrlarda haqiqiy vaqt: mana
> <ekrandagi son>. Kadrdan kadrga biroz farq qiladi: kompyuter hech qachon aynan bir xil tezlikda ishlamaydi. Sizda
> boshqa son chiqadi, bu kompyuterga bog'liq.
>
> Har kadrda Console'ga yozish sekin ish, keyingi qismda olib tashlaymiz.

**MONTAJ**: o'qilgan qatorlarga yaqinlashtiring. Ekrandagi son 0.02 bo'lmasa, "boshlang'ich qiymat" haqidagi gapni
kesing.

### B6. Ataylab xato: `update` (~1 daq)

**KADR**: EKRAN.

**AMAL**: VS Code'da `void Update()` ni `void update()` qiling, saqlang. Play: Console'da faqat birinchi qator, xato
yo'q. `update` so'ziga qarang: VS Code'ning Unity kengaytmasi uni nuqtali chiziq bilan belgilab, sichqoncha
olib borilganda "Incorrect message case" (UNT0033) deyishi kerak; **Problems** paneli (**Cmd+Shift+M**) ham shuni
ko'rsatadi. `Update` ga qaytaring, saqlang.

> Kamerasiz sinovda tekshiring: bu belgi VS Code'da chiqadimi va qanday ko'rinadi. Bu qoida Unity kengaytmasida bor,
> lekin uning VS Code'dagi ko'rinishi hech qayerda tekshirilmagan. Hech narsa chiqmasa, MATN dagi ikkinchi xatboshini
> kesing.

**MATN**:

> Va'da qilgan tajriba. `Update` ni kichik harf bilan yozaman. Saqlayman, Play. Faqat bitta xabar, `Start` niki.
> Xato yo'q, ogohlantirish ham yo'q, shunchaki `update` hech qachon chaqirilmayapti. Bu eng xavfli turdagi xato.
>
> VS Code bu yerda biroz yordam beradi: Unity kengaytmasi `update` ni belgilab qo'ydi, "Incorrect message case",
> ya'ni "Unity funksiyasining nomi noto'g'ri harf bilan yozilgan". Biror narsa "ishlamayapti, xato ham yo'q" bo'lsa,
> birinchi funksiya nomining harflariga qarang. Qaytaramiz.

### B7. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Unity bizning kodimizni har kadrda chaqiryapti. Endi shu kadrlar yordamida elektronni aylantiramiz. Buning uchun
> uchta narsa kerak: burchak, sinus-kosinus va burchak tezligi.

---

## Qism C. Elektronni aylantiramiz (~22 daq)

### C1. Gradus (~0:45)

**KADR**: KAMERA.

**MATN**:

> Soat milini tasavvur qiling. Mil to'liq aylanib, joyiga qaytsa, u to'liq aylana bosib o'tgan bo'ladi. Uni 360
> bo'lakka bo'lish odat bo'lib qolgan, har bo'lak **1 gradus**. Chorak aylana 90 gradus, yarim aylana 180.
>
> Kompyuter esa burchakni boshqa o'lchovda o'lchaydi: **radian**da. Uni tushunish uchun avval bitta sonni ko'raylik.

### C2. Pi soni (~2 daq)

**KADR**: QO'L (stakan yoki likopcha, ip, chizg'ich).

**AMAL**: stakanning atrofini ip bilan o'lchang, ipni chizg'ichga qo'ying. Keyin stakanning diametrini o'lchang.
Telefon kalkulyatorida bo'ling.

**MATN**:

> Istalgan dumaloq narsani oling. Atrofini ip bilan o'lchayman: <son> santimetr. Endi bir chetidan ikkinchi chetigacha
> to'g'ri chiziq bilan, bu diametr: <son> santimetr. Birinchisini ikkinchisiga bo'lamiz: <natija>, taxminan 3.14.
>
> Likopcha olsangiz ham, g'ildirak olsangiz ham, doim shu son chiqadi: **3.1416**. Bu son **pi** deb ataladi.
> Demak aylananing uzunligi pi karra diametr. Diametr ikkita radius, radius esa markazdan chetgacha masofa. Shuning
> uchun:
>
> aylana uzunligi = 2 × pi × radius.
>
> Radiusi 4 bo'lgan aylana: 2 karra 3.1416 karra 4, 25.13 birlik.

**MONTAJ**: o'lchov aniq 3.14 chiqmaydi (3.1 yoki 3.2), bu normal: "ip bilan o'lchash aniq emas" deb ayting. Ekranga
`aylana = 2 × π × radius`, yonida `π ≈ 3.1416` ("pi" deb o'qiladi).

### C3. Radian (~2.5 daq)

**KADR**: QO'L (qog'ozda doira, radius uzunligidagi ip), GRAFIKA `G01-9`.

**MATN**:

> Endi radian. Doira chizdim, markazidan chetigacha bu radius. Radius uzunligida ip kesaman va uni doira chetiga
> egib yotqizaman. Ipning ikki uchidan markazga chiziq tortaman. Shu ikki chiziq orasidagi burchak **1 radian**.
>
> Butun aylanaga bunday iplardan nechta sig'adi? Aylana uzunligi 2 karra pi karra radius, demak 2 karra pi ta ip,
> ya'ni 6.2832 ta. Shuning uchun:
>
> to'liq aylana = 360 gradus = 6.2832 radian. 1 radian esa 360 ni 6.2832 ga bo'lganicha, 57.3 gradus.
>
> Chorak aylana 90 gradus, 1.5708 radian. Yarim aylana 180 gradus, aynan pi, 3.1416.
>
> Muhim narsa: Unity'ning sinus va kosinus funksiyalari burchakni **faqat radianda** oladi. 90 gradus deb `90`
> yozsangiz, kompyuter uni 90 radian deb tushunadi va noto'g'ri javob beradi. Xato ham chiqmaydi, shuning uchun bu
> xavfli.

**MONTAJ**: jadval: `0° = 0`, `90° = 1.5708`, `180° = 3.1416 (π)`, `360° = 6.2832 (2π)`. `G01-9`: radius uzunligidagi
ip doira chetiga o'raladi, 6 ta to'liq va bitta chala ip.

### C4. Sinus va kosinus (~3.5 daq)

**KADR**: QO'L yoki GRAFIKA `G01-10` (eng muhim animatsiya).

**MATN**:

> Endi eng asosiysi. Radiusi 1 bo'lgan doira chizaman, markazi (0, 0) da. Markazdan o'ngga strelka chizaman va uni
> soat miliga **teskari** yo'nalishda biror burchakka buraman. Strelkaning uchi doira ustidagi qaysidir nuqtaga
> tushdi. Shu nuqtaning ikki soni bor: qancha o'ngda va qancha yuqorida. Ularning maxsus nomi bor:
>
> qancha o'ngda: **kosinus**, `cos`; qancha yuqorida: **sinus**, `sin`.
>
> Masalan 30 gradusda strelka uchi 0.866 o'ngda va 0.5 yuqorida. Demak cos 30 = 0.866, sin 30 = 0.5.
>
> 90 gradusda strelka tik yuqoriga qaraydi: o'ngga 0, yuqoriga 1. 180 da chapga: o'ngga minus 1, yuqoriga 0.
> Ikkalasi doim minus 1 bilan 1 orasida.
>
> Bizga hozircha shu ma'nosi yetadi: **kosinus va sinus burchakni doira ustidagi nuqtaga aylantiradi.**
>
> Radiusi 4 bo'lgan doira kerak bo'lsa, natijani 4 ga ko'paytiramiz, vektorni songa ko'paytirgandek. 30 gradus:
> (0.866, 0.5) karra 4, (3.464, 2). 90 gradus: (0, 4).
>
> Burchak 0 dan 6.2832 gacha o'ssa, nuqta doirani bir marta aylanib chiqadi. Keyin hammasi qaytadan takrorlanadi.
> Elektronni aylantirish uchun aynan shu kerak: burchakni oshirib boramiz, sinus va kosinus esa nuqtani doira
> bo'ylab olib yuradi.

**MONTAJ**: `G01-10`: doirada aylanayotgan strelka, uchidan `x` o'qiga va `y` o'qiga tushirilgan chiziqlar, yonida
jonli sonlar `cos = ...`, `sin = ...`. 30°, 90°, 180° da to'xtab turadi. Jadval: `0° → (4, 0)`, `30° → (3.464, 2)`,
`90° → (0, 4)`, `180° → (−4, 0)`, `270° → (0, −4)`.

### C5. Pifagor: nega bu aniq doira (~2 daq)

**KADR**: KAMERA, GRAFIKA `G01-11`.

**MATN**:

> Bu nuqtalar haqiqatan markazdan 4 birlik uzoqdami? Tekshirishning eng qadimiy usuli bor.
>
> To'g'ri burchakli uchburchak: bir burchagi aniq 90 gradus, kitobning burchagidek. 90 gradus yonidagi ikki tomoni
> **katet**lar, qarshisidagi eng uzun tomoni **gipotenuza**. **Pifagor teoremasi**: katetning o'ziga ko'paytmasi
> qo'shuv ikkinchi katetning o'ziga ko'paytmasi teng gipotenuzaning o'ziga ko'paytmasi.
>
> Misol: katetlar 3 va 4. 3 karra 3, 9. 4 karra 4, 16. Yig'indisi 25. Qaysi son o'ziga ko'paytirilsa 25 bo'ladi? 5.
> Sonning o'ziga ko'paytmasi **kvadrat**, kvadratdan sonni qaytarib topish **kvadrat ildiz**: ildiz 25 teng 5.
>
> Markazdan nuqtagacha chiziq tortamiz va nuqtadan pastga tik tushiramiz: katetlari x va y bo'lgan uchburchak.
> Gipotenuzasi esa markazgacha masofa. (3.464, 2) nuqta: 3.464 karra 3.464, 12. 2 karra 2, 4. Yig'indi 16, ildizi
> 4. Har doim 4 chiqadi. Demak sinus va kosinus bilan yasalgan har bir nuqta aniq doira ustida yotadi.

**MONTAJ**: ekranga `a × a + b × b = c × c`, `3 × 3 + 4 × 4 = 25 = 5 × 5`, `3.464 × 3.464 + 2 × 2 = 16`, `√16 = 4`.

### C6. Burchak tezligi va aylanish davri (~2 daq)

**KADR**: KAMERA.

**MATN**:

> Elektronni aylantirish uchun burchakni har kadrda biroz oshirib boramiz. Qanchaga?
>
> **Burchak tezligi**: bir soniyada burchak qanchaga o'zgaradi. Biz **2.4 radian soniyasiga** olamiz.
>
> Bitta to'liq aylanish qancha vaqt oladi? To'liq aylana 6.2832 radian, har soniyada 2.4: 6.2832 ni 2.4 ga
> bo'lamiz, **2.618 soniya**. Bu **aylanish davri**. 10 marta aylanish 26.2 soniya. Bu sonni birozdan keyin
> sekundomer bilan tekshiramiz.
>
> Har kadrda burchakka nima qo'shamiz? Tezlik karra vaqt, xuddi yo'ldagidek: soatiga 60 kilometr tezlik bilan 2
> soat yursangiz, 120 kilometr. Bitta kadrning vaqti `Time.deltaTime`. Demak kodda:
>
> burchak += 2.4 × deltaTime.
>
> Bitta kadrni qo'lda hisoblaymiz. Monitor 60 kadr, deltaTime 0.0167. Burchak hozir 1 radian. 2.4 karra 0.0167,
> 0.04. Yangi burchak 1.04. Kosinusi 0.506, karra 4: 2.025. Sinusi 0.862, karra 4: 3.450. Masofa: Pifagor bo'yicha
> 4. Elektron doira ustida biroz oldinga surildi.

**MONTAJ**: hisob ekranda qatorma-qator: `1.0 + 2.4 × 0.0167 = 1.04`, `cos(1.04) × 4 = 2.025`,
`sin(1.04) × 4 = 3.450`, `√(2.025 × 2.025 + 3.450 × 3.450) = 4.000`.

### C7. Nega `deltaTime` shart (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G01-12`.

**MATN**:

> `deltaTime` ni yozmasak nima bo'ladi? Burchak har **kadrda** 2.4 radianga oshadi. Unda tezlik kompyuterga bog'liq
> bo'lib qoladi.
>
> 60 kadrli kompyuterda: soniyasiga 144 radian, ya'ni 23 marta aylanish. 120 kadrlida 288 radian, 46 marta. Tez
> kompyuterda 500 kadr bo'lsa, 191 marta! `deltaTime` bilan esa hammasida aynan 2.4 radian.
>
> Usiz ko'z buni aylanish deb ham ko'rmaydi: elektron har kadrda 137 gradusdan ko'proq sakraydi va doira ustida
> tartibsiz miltillayotgan nuqtalarga aylanadi.

**MONTAJ**: `G01-12` jadval: `FPS | deltaTime bilan | deltaTime'siz`: `60 | 2.4 rad/s | 144 rad/s (23 aylanish)`,
`120 | 2.4 | 288 (46)`, `500 | 2.4 | 1200 (191)`.

### C8. Inspector'dan havola: `[SerializeField]` (~2 daq)

**KADR**: KAMERA, keyin EKRAN.

**MATN**:

> Skript `Atom` da turibdi, harakatlantirish kerak bo'lgan narsa esa `Electron`. Skript elektronni qayerdan biladi?
>
> Classga maydon qo'shamiz: `[SerializeField] Transform m_Electron`. `Transform m_Electron`: bu yerda bitta
> Transform'ga **havola** saqlanadi. Havola obyektning o'zi emas, uning manzili. Telefon kitobidagi yozuv kabi:
> odamning o'zi emas, unga qanday bog'lanish.
>
> `[SerializeField]` Unity'ga "bu maydonni Inspector'da ko'rsat va sahna bilan birga saqla" deydi. Maydonning
> boshidagi `m_` "class a'zosi" degani, Unity'ning o'z kodi shunday yozilgan. Inspector esa uni tashlab, chiroyli
> qilib ko'rsatadi: **Electron**.
>
> Burchak esa Inspector'ga kerak emas, u faqat kod ichida o'zgaradi: `float m_Angle`. `float` o'nli kasr son.
> Boshlang'ich qiymati 0, demak elektron 0 gradusdan, (4, 0, 0) nuqtadan boshlaydi.

### C9. Kod (~3 daq)

**KADR**: EKRAN (VS Code, keyin Unity).

**AMAL**: faylni shunday qiling (`Start` va `Update` o'zgaradi, ikki maydon qo'shiladi):

```csharp
using UnityEngine;

namespace AtomSim.Bohr {
    public sealed class ElectronOrbit : MonoBehaviour {
        [SerializeField] Transform m_Electron;

        float m_Angle;

        void Start() {
            Debug.Log($"ElectronOrbit ishga tushdi. Elektron: {m_Electron.name}");
        }

        void Update() {
            m_Angle += 2.4f * Time.deltaTime;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * 4f;
        }
    }
}
```

Saqlang, Unity'ga qayting. `Atom` → Electron Orbit'da **Electron** maydoni `None (Transform)`. Hierarchy'dan
`Electron` ni sudrab, maydonga tashlang. **Cmd+S**.

**MATN**:

> Ikkita maydon qo'shamiz: elektronga havola va burchak.
>
> `Update` dagi birinchi qator: burchakka 2.4 karra deltaTime qo'shamiz. `+=` "qo'shib, natijani o'zida qoldir"
> degani. `2.4f` dagi `f` "bu float son" degani.
>
> Ikkinchi qator: `new Vector3`, uchta sondan vektor yasaymiz: x kosinus, y sinus, z nol. Bu radiusi 1 doiradagi
> nuqta. Karra 4: radiusi 4 doira. `localPosition`: `Atom` ga nisbatan joy.
>
> `Start` endi elektronning nomini yozadi. Bu kichik tekshiruv: havola ulanmagan bo'lsa, xato aynan shu yerda,
> Play boshlanishi bilanoq chiqadi.
>
> Unity'ga qaytamiz. Komponentda yangi **Electron** maydoni, ichida `None`, ya'ni hech narsa. Hierarchy'dan
> elektronni sudrab, shu maydonga tashlaymiz. Havola sahnada saqlanishi uchun Cmd+S.

**MONTAJ**: o'zgargan qatorlarni rang bilan belgilang (yangi: yashil, o'chirilgan: qizil).

### C10. Play va tekshirish (~2.5 daq)

**KADR**: EKRAN + KAMERA (sekundomer kadrda).

**AMAL**:

1. **Play**: elektron soat miliga teskari aylanadi. Console'da bitta qator.
2. Telefon sekundomeri bilan 10 ta aylanishni sanang.
3. Play paytida **Pause**, Hierarchy'da `Electron`: Inspector'da Position `x` va `y`. Kalkulyatorda
   `x × x + y × y`.

**MATN**:

> Play. Elektron aylanyapti! Soat miliga teskari, xuddi sinus-kosinus doirasidagi strelka kabi.
>
> Hisobni tekshiramiz: 10 aylanish 26.2 soniya bo'lishi kerak. Sekundomer... <natija>. To'g'ri.
>
> Yana bir tekshiruv. Pauza qilaman va elektronni tanlayman. Uning joyi: x <son>, y <son>. Kalkulyatorda: x karra x
> qo'shuv y karra y... <taxminan 16>. 16 ning ildizi 4. Elektron haqiqatan doim markazdan 4 birlik uzoqda.

**MONTAJ**: sekundomerni tezlashtiring, oxirgi 2 soniyani oddiy tezlikda. Inspector sonlariga yaqinlashtiring.

### C11. Sonlarni Inspector'ga chiqaramiz (~3 daq)

**KADR**: KAMERA, keyin EKRAN.

**AMAL**: ikkita maydon qo'shing, `Update` da sonlar o'rniga ularni ishlating:

```csharp
        [SerializeField] Transform m_Electron;
        [SerializeField] float m_Radius = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;
```

```csharp
        void Update() {
            m_Angle += m_AngularSpeed * Time.deltaTime;
            m_Electron.localPosition = new Vector3(Mathf.Cos(m_Angle), Mathf.Sin(m_Angle), 0f) * m_Radius;
        }
```

Unity'da: komponentda **Radius** 4, **Angular Speed** 2.4. Play paytida: Radius `8`; Angular Speed `-2.4`, keyin
`0`. Play'dan chiqing: qiymatlar qaytadi.

**MATN**:

> Kodda ikkita "sehrli son" bor: 4 va 2.4. Ularni o'zgartirish uchun har safar kodni tahrirlash va kompilyatsiyani
> kutish kerak. Ularni ham Inspector'ga chiqaramiz.
>
> `= 4f` boshlang'ich qiymat. Diqqat, bu yerda ko'p odam adashadi: bu qiymat faqat komponent birinchi marta
> qo'shilganda ishlatiladi. Keyin Inspector'dagi son asosiy bo'ladi. Kodda 4 ni 5 ga o'zgartirsangiz, sahnadagi
> komponent baribir 4 bilan qoladi.
>
> Play. Radius'ni 8 qilaman: elektron kattaroq doiraga o'tdi va tezroq yugurayotgandek ko'rinadi. Nega?
>
> Radianning qulayligi shu yerda. 1 radianga radius uzunligidagi yoy to'g'ri keladi. Demak elektron bir soniyada
> bosib o'tgan yo'l: **burchak tezligi karra radius**. Radius 4 da: 2.4 karra 4, soniyasiga 9.6 birlik. Radius 8 da:
> 19.2. Aylanish vaqti bir xil, yo'l esa ikki barobar uzun. Karuselga o'xshaydi: chetidagi ot markazdagisidan
> tezroq yuguradi. Gradusda bunday oddiy formula yo'q.
>
> Angular Speed minus 2.4: soat mili bo'yicha aylanadi. Nol: to'xtadi.
>
> Play'dan chiqaman: Radius yana 4, tezlik 2.4. Play'dagi o'zgarishlar saqlanmaydi, eslaysizmi.

**MONTAJ**: ekranga `chiziqli tezlik = burchak tezligi × radius`, `2.4 × 4 = 9.6`, `2.4 × 8 = 19.2`.

### C12. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Elektron aylanyapti va uni Inspector'dan boshqaramiz. Keyingi qismda klaviatura bilan uni bir orbitadan boshqasiga
> o'tkazamiz.

---

## Qism D. Klaviatura: orbitani almashtiramiz (~10 daq)

### D1. Orbita raqami `n` (~2 daq)

**KADR**: KAMERA.

**MATN**:

> Endi elektron bitta emas, bir nechta orbitada bo'la oladi. Orbitalarni 1, 2, 3 deb raqamlaymiz va raqamni **n**
> harfi bilan belgilaymiz. Fizikada ham aynan shu harf ishlatiladi. Yuqori strelka n ni oshiradi, pastki kamaytiradi.
>
> Radiusni n dan hisoblaymiz: radius = n karra 4. n = 1 da 4, n = 2 da 8, n = 6 da 24. Orbitalar bir-biridan teng
> masofada. Haqiqiy atomda bunday emas: u yerda orbitalar n karra n ga bog'liq, 1, 4, 9, 16. Oltinchisi
> birinchisidan 36 marta katta bo'lardi va ekranga sig'masdi. Uchinchi videoda haqiqiy sonlarni hisoblaymiz,
> rasmda esa teng oraliqni qoldiramiz.
>
> Shuning uchun `m_Radius` maydoni `m_LevelSpacing`, "darajalar orasidagi masofa" ga aylanadi. Eng katta n 6: buni
> `const int MaxLevel = 6` deb yozamiz. `const` o'zgarmas, `int` butun son. Orbita raqami butun, shuning uchun
> `m_Level` ham `int`.

### D2. Input System (~2 daq)

**KADR**: KAMERA, GRAFIKA `G01-13`.

**MATN**:

> Klaviaturani yangi **Input System** bilan o'qiymiz. `Keyboard.current`: hozirgi klaviatura. Klaviatura ulanmagan
> bo'lsa, masalan telefonda, u **null** bo'ladi, ya'ni "hech narsa". `null` dan biror narsani so'rasak, dastur xato
> beradi, shuning uchun avval tekshiramiz.
>
> Tugmani ikki xil so'rash mumkin. `isPressed`: tugma bosib turilgan **har bir kadrda** "ha". `wasPressedThisFrame`:
> faqat tugma bosilgan **o'sha bitta kadrda** "ha".
>
> Bizga ikkinchisi kerak. Odam tugmani odatda 0.1–0.2 soniya bosib turadi. 120 kadrda 0.2 soniya bu 24 kadr.
> `isPressed` bilan bitta bosishda n 24 marta oshib, darhol 6 ga sakrab ketardi.
>
> Chegaradan chiqmaslik uchun **`Mathf.Clamp`**: sonni oraliqqa "qisib" qo'yadi. Clamp(3, 1, 6) bu 3. Clamp(7, 1, 6)
> bu 6. Clamp(0, 1, 6) bu 1.

**MONTAJ**: `G01-13`: vaqt chizig'ida tugma 0.2 soniya bosilgan; ostida 24 ta kadr; `isPressed` 24 tasida yonadi,
`wasPressedThisFrame` faqat birinchisida.

### D3. Kod (~3 daq)

**KADR**: EKRAN (VS Code).

**AMAL**: fayl shunday bo'lsin:

```csharp
using UnityEngine;
using UnityEngine.InputSystem;

namespace AtomSim.Bohr {
    /// <summary>
    /// Elektronni yadro atrofida doira bo'ylab aylantiradi.
    /// Yuqori va pastki strelka orbita raqamini (n) o'zgartiradi.
    /// </summary>
    public sealed class ElectronOrbit : MonoBehaviour {
        const int MaxLevel = 6;

        [SerializeField] Transform m_Electron;
        [SerializeField] float m_LevelSpacing = 4f;
        [SerializeField] float m_AngularSpeed = 2.4f;

        int m_Level = 1;
        float m_Angle;

        void Start() {
            Debug.Log($"ElectronOrbit ishga tushdi. Elektron: {m_Electron.name}");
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
            Debug.Log($"Orbita: n = {m_Level}, radius = {m_Level * m_LevelSpacing}");
        }
    }
}
```

**MATN**:

> Fayl boshida `using UnityEngine.InputSystem`: `Keyboard` turini qisqa nom bilan ishlatish uchun.
>
> Uch qiyshiq chiziqli qatorlar **hujjat izohi**: VS Code class nomi ustiga sichqoncha olib borganda shu matnni
> ko'rsatadi. Kodga ta'sir qilmaydi.
>
> `Update` endi avval klaviaturani tekshiradi, keyin radiusni n dan hisoblaydi. `float radius`: **mahalliy
> o'zgaruvchi**, faqat shu funksiya ichida yashaydi va har kadrda qaytadan hisoblanadi.
>
> Ikkita yangi funksiya. `HandleKeyboard`: klaviaturani o'qiydi. `SetLevel`: yangi n ni Clamp bilan chegarada ushlab,
> Console'ga yozadi. Hammasini `Update` ichiga yozsa ham bo'lardi, lekin funksiya nomi nima qilinayotganini aytib
> turadi. Keyinroq `SetLevel` ni klaviatura emas, foton chaqiradi, shuning uchun u hozirdanoq alohida.

### D4. Play va kutilmagan muammo (~2.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. **Play**, Game oynasining ichiga bir marta bosing.
2. Yuqori strelka: `n = 2`, Console'da `Orbita: n = 2, radius = 8`. Yana: `n = 3`, `4`.
3. `n = 5` va `n = 6`: elektron tepada va pastda ekrandan chiqib, qaytib keladi.
4. `n = 6` da yana yuqori: `n = 6` qoladi. Pastki strelka bilan 1 gacha qayting.

**MATN**:

> Play. Muhim: Editor'da klaviatura faqat Game oynasi faol bo'lganda o'yinga boradi, shuning uchun avval Game
> oynasining ichiga bir marta bosamiz.
>
> Yuqori strelka: elektron ikkinchi orbitaga sakradi, Console'da `n = 2, radius = 8`. Yana: 3, 4.
>
> Endi 5... Qarang, elektron tepada ekrandan chiqib ketyapti, keyin pastda yana yo'qolyapti. 6 da yo'qolib turadigan
> qismi yanada uzun. Yon tomonlarda esa doim ko'rinadi.
>
> 6 da yana bossam, Clamp 7 ni 6 ga qaytaradi: elektron joyida qoladi. Pastki strelka bilan 1 gacha qaytamiz.
>
> Demak kamera hamma orbitani ko'rmayapti. Kamerani orqaroqqa surish kerak. Lekin qanchaga? Ko'z bilan tanlash
> mumkin, lekin keyingi qismda buni qog'ozda, aniq hisoblaymiz.

### D5. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Klaviatura ishlaydi. Keyingi qismda kamera qancha ko'rishini hisoblaymiz va elektronni ekranga qaytaramiz.

---

## Qism E. Kamera qancha ko'radi: ko'rish burchagi (~15 daq)

### E1. Ko'rish burchagi (~1.5 daq)

**KADR**: QO'L (qog'oz sochiq trubkasi bilan devorga qaraysiz), KAMERA.

**MATN**:

> Qog'oz sochiqning karton trubkasini ko'zimga tutib, devorga qarayman. Trubka ichidan devorning faqat dumaloq bir
> bo'lagi ko'rinadi. Yaqinlashsam, bo'lak kichrayadi. Uzoqlashsam, kattalashadi. Trubka o'zgarmadi. O'zgarmagan
> narsa: ko'zdan trubkaning ikki chetiga qarab ketgan ikki chiziq orasidagi **burchak**. Bu chiziqlar uzoqlashgan
> sari bir-biridan ochilib boradi, shuning uchun uzoqda ko'proq narsa sig'adi.
>
> Shu burchak **ko'rish burchagi**, inglizchasiga **Field of View**, qisqasi **FOV**. Telefon kamerasida ham bor:
> "0.5x" rejimi keng burchak, kadrga ko'p narsa sig'adi. "3x" zoom tor burchak, kam narsa sig'adi, lekin kattaroq
> ko'rinadi. Zoom aslida FOV'ni kichraytirish.

### E2. Kamera Inspector'da (~1 daq)

**KADR**: EKRAN.

**AMAL**: `Main Camera` → Camera → **Projection**: Perspective, **Field of View Axis**: Vertical, **Field of View**:
60, **Clipping Planes**: Near 0.3, Far 1000.

**MATN**:

> Kamerada bu sozlamalar. **Projection: Perspective**: uzoqdagi narsa kichikroq ko'rinadi, xuddi ko'zimizdagidek.
> **Field of View Axis: Vertical**: burchak tik o'lchanadi, ekranning tepasidan pastigacha. **Field of View: 60**
> gradus. **Clipping Planes**: kameradan 0.3 birlikdan yaqin va 1000 dan uzoq narsalar chizilmaydi.

### E3. Piramidani ko'ramiz (~1.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. Scene oynasi 3D rejimda (**2D** tugmasi o'chiq). Hierarchy'da `Main Camera`: Scene'da kameradan chiqqan chiziqlar.
2. Scene Gizmo'dagi qizil **x** konusini bosing: sahnaga yon tomondan qaraysiz.
3. Sichqoncha Scene ustida → **F**, keyin g'ildirak bilan uzoqlashtiring: kamera, ikki chet chizig'i va ular
   orasida tik chiziq bo'lib turgan atom.

**MATN**:

> Kameraning "ko'zi"dan ekranning to'rt burchagiga to'rtta chiziq tortilgan deb tasavvur qiling. Ular **piramida**
> hosil qiladi: uchi kamerada, kamera qaragan tomonga kengayib boradi. Piramida ichidagi hamma narsa ekranga tushadi,
> tashqaridagisi ko'rinmaydi. Unity bu piramidani chizib ko'rsatadi, mana.
>
> Aslida piramidaning uchi kesilgan, Near 0.3 da, oxiri ham bor, Far 1000 da. Uchi kesilgan piramida inglizchada
> **frustum**, Unity hujjatlarida bu so'z ko'p uchraydi.
>
> Endi sahnaga yon tomondan qaraymiz. Kamera chapda, atom o'ngda tik chiziq bo'lib turibdi, chunki u yassi. Kamera
> undan chiqqan ikki chiziq orasida. Hozir buni hisoblaymiz.

### E4. Yon tomondan: uchburchak (~1.5 daq)

**KADR**: GRAFIKA `G01-14` (yoki QO'L: qog'ozda chizing).

**MATN**:

> Chizmani soddalashtiramiz. Kamera chapda, atom markazi o'ngda, oraliq **d**, bizda 30. 60 gradusli burchakni
> kameradan markazga borgan chiziq teng ikkiga bo'ladi: tepada 30, pastda 30.
>
> Yuqoridagi uchburchakni olamiz: kamera, atom markazi va ko'rinadigan maydonning yuqori cheti. Kameradagi burchagi
> 30 gradus. Atom markazidagi burchagi 90, chunki kamera atomga tik qaraydi. Demak bu to'g'ri burchakli uchburchak.
> Bir tomoni d = 30. Ikkinchi tomoni **h**, markazdan ko'rinadigan maydonning yuqori chetigacha. Shuni topamiz. h
> topilsa, ekranga y = minus h dan plyus h gacha sig'adi.

### E5. O'xshash uchburchaklar (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G01-15`.

**MATN**:

> Quyoshli kun. Bir vaqtning o'zida 1 metrli tayoq 2 metr soya tashlasa, 10 metrli daraxt 20 metr soya tashlaydi.
> Nega? Quyosh nuri ikkalasiga bir xil burchak bilan tushadi. Ikkala uchburchak bir xil shaklda, faqat o'lchami
> har xil. Bunday uchburchaklar **o'xshash** deyiladi. Qoidasi: **burchaklari bir xil bo'lsa, tomonlarining nisbati
> ham bir xil.** 2 ni 1 ga bo'lsak 2, 20 ni 10 ga bo'lsak ham 2.
>
> Bizning uchburchakda burchaklar doim 30 va 90. Kamera qancha uzoqda turmasin, shakli bir xil, faqat kattaroq yoki
> kichikroq. Demak h ni d ga bo'lgan nisbat doim bitta son. Uni bir marta topsak bo'ldi. Va darrov xulosa: masofa
> ikki barobar oshsa, h ham ikki barobar oshadi.

### E6. Nisbatni sinus va kosinusdan topamiz (~1.5 daq)

**KADR**: GRAFIKA `G01-16` (C4 dagi doira qaytadan).

**MATN**:

> Sinus-kosinus doirasini eslang. Strelkani 30 gradusga burdik, uchi (0.866, 0.5) ga tushdi. Uchidan pastga tik
> chiziq tushiramiz. Bu ham to'g'ri burchakli uchburchak va undagi burchak ham 30. Demak u bizning kamera
> uchburchagi bilan **o'xshash**, faqat kichikroq.
>
> Undagi "yuqoriga bo'lingan oldinga" nisbati: 0.5 ni 0.866 ga bo'lamiz, **0.577**. Ya'ni 30 gradusli chiziq har 1
> birlik oldinga yurganda 0.577 birlik yuqoriga ko'tariladi. Kameraning yuqori chet chizig'i ham shunday: 30 birlik
> oldinga borib, atomga yetganda 30 karra 0.577, **17.32** birlik ko'tarilgan bo'ladi.

### E7. Tangens (~1.5 daq)

**KADR**: KAMERA, GRAFIKA `G01-17`.

**MATN**:

> "Qancha ko'tariladi bo'lingan qancha oldinga yuradi" nisbati shunchalik ko'p kerak bo'ladiki, uning o'z nomi bor:
> **tangens**, qisqasi **tan**. Tangens = sinus bo'lingan kosinusga.
>
> Kundalik misol: tog' yo'lidagi "12%" belgisi. U "har 100 metr oldinga yurganda 12 metr ko'tarilasiz" degani. Yo'l
> qiyaligining tangensi 12 bo'lingan 100, 0.12.
>
> 0 gradus: tangens 0, tekis yo'l. 30: 0.577, bizning holat. 45: 1, qancha oldinga, shuncha yuqoriga. 80: 5.7, juda
> tik. 89: 57. 90 ga yaqinlashgan sari tangens cheksiz o'sadi: tik chiziq oldinga umuman yurmaydi. Shuning uchun
> Unity'da Field of View 179 dan oshmaydi.

**AMAL** (ixtiyoriy, EKRAN): Field of View slayderini oxirigacha suring, 179 da to'xtaganini ko'rsating, `60` ga
qaytaring.

**MONTAJ**: `G01-17`: 12% belgisi va jadval `0° → 0`, `30° → 0.577`, `45° → 1`, `80° → 5.67`, `89° → 57.3`.

### E8. Formula (~1 daq)

**KADR**: KAMERA, ekranda formula.

**MATN**:

> Hammasi bitta qatorda:
>
> yarim balandlik = masofa × tan(FOV / 2).
>
> FOV yarimga bo'linadi, chunki uchburchak faqat yuqori yarmini oladi. Kamera 30 da: 30 karra tangens 30 gradus, 30
> karra 0.577, **17.32**. To'liq balandlik ikki barobar: 34.64 birlik.
>
> Unity kameraning o'zi har kadrda shu tangens bilan har bir nuqta ekranning qayeriga tushishini hisoblaydi. Biz
> faqat FOV va kameraning joyini beramiz.

### E9. Kenglik (~1.5 daq)

**KADR**: KAMERA, EKRAN (Game oynasidagi 16:9).

**MATN**:

> Bu balandlik edi. Kenglik ekranning shakliga bog'liq. Shakl **tomonlar nisbati** bilan aytiladi: kenglik bo'lingan
> balandlikka. "16:9" ekran "kengligi 16 bo'lak, balandligi 9 bo'lak" degani. 16 ni 9 ga bo'lamiz, 1.778.
>
> Ko'rinadigan maydon ham xuddi shu shaklda: yarim kenglik = 17.32 karra 1.778, **30.79**.
>
> Game oynasida 16:9 ni tanlaganmiz, shuning uchun bu sonlar ekrandagi rasm bilan mos keladi. Free Aspect bo'lsa,
> nisbat Game oynasining o'zi qanday cho'zilganiga bog'liq.

### E10. Javob (~2 daq)

**KADR**: GRAFIKA `G01-18`, keyin EKRAN.

**AMAL**: Play, Game oynasiga bosing, `n = 5`. Elektron tepada va pastda yo'qolishini ko'rsating.

**MATN**:

> Endi savolimizga javob. Kamera 30 da: tepada va pastda chegara 17.3, yon tomonlarda 30.8.
>
> n = 4, radius 16: sig'adi, lekin chetga juda yaqin. n = 5, radius 20: tepada va pastda chiqib ketadi. n = 6,
> radius 24: yanada ko'proq. Yon tomonlarda esa hammasi sig'adi, 30.8 dan kichik.
>
> n = 5 da elektron aynan qachon yo'qoladi? Uning balandligi sinus karra 20. U 17.32 dan katta bo'lishi uchun sinus
> 17.32 bo'lingan 20 dan, ya'ni 0.866 dan katta bo'lishi kerak. sin 60 gradus aynan 0.866. 90 da 1, keyin yana
> kamayadi va 120 da yana 0.866. Demak 60 dan 120 gradusgacha elektron tepada ekrandan chiqib turadi, xuddi shunday
> 240 dan 300 gacha pastda. Har aylanishning taxminan uchdan bir qismi.
>
> Tekshiramiz: n = 5. Mana, tepada yo'qoldi... qaytdi... pastda yo'qoldi. Hisob to'g'ri.

**MONTAJ**: `G01-18`: radiusi 20 doira va `y = 17.32`, `y = −17.32` chiziqlari; 60°–120° va 240°–300° yoylari
qizil.

### E11. Teskari hisob: kamerani qayerga qo'yamiz (~2 daq)

**KADR**: KAMERA, keyin EKRAN.

**AMAL**: Play'dan chiqing. `Main Camera` Position `z` = `-55`. **Cmd+S**. Play: `n = 6` gacha boring, hammasi
ko'rinadi.

**MATN**:

> Formulani teskari aylantiramiz: kerakli yarim balandlik ma'lum, masofani topamiz:
>
> masofa = yarim balandlik / tan(FOV / 2).
>
> Eng katta orbita 24, ustiga elektron sharining radiusi 0.5: 24.5. Bo'lamiz 0.577 ga: **42.4**. Kamera bundan
> uzoqroq tursa, hamma orbita sig'adi.
>
> Biz 55 ni olamiz. Unda yarim balandlik 31.8 bo'ladi: eng katta orbita uning to'rtdan uch qismini egallaydi, tepada
> ham pastda ham 7.8 birlik bo'sh joy qoladi. Keyingi videoda elektron atrofida nur paydo bo'ladi, unga ham joy bor.
>
> Play'dan chiqib, kamerani `z = -55` ga qo'yamiz va saqlaymiz. Play. n = 6... butun orbita ekranda.

### E12. Yakun (~2.5 daq)

**KADR**: KAMERA, keyin EKRAN (VS Code terminali).

**AMAL**:

```
git add .
git status
git commit -m "Video 01: nucleus, orbiting electron, ElectronOrbit script"
git push
```

`git status` da `ElectronOrbit.cs` va `ElectronOrbit.cs.meta`, materiallar va ularning `.meta` lari, `.editorconfig`.

**MATN**:

> Bugun ko'p ish qildik. Sahnaga atom qo'ydik: GameObject, komponent, Transform, ota va bola. Birinchi C#
> skriptimizni yozdik: Unity uni har kadrda chaqiradi, `deltaTime` esa har qanday kompyuterda tezlikni bir xil
> qiladi. Matematikada: radian, pi, sinus va kosinus burchakni doiradagi nuqtaga aylantiradi, Pifagor esa nuqta
> haqiqatan doirada ekanini isbotladi. Oxirida tangens bilan kamera qancha ko'rishini oldindan hisobladik.
>
> Uchta keng tarqalgan xato. Birinchisi: Inspector'da Electron maydoni bo'sh qolsa, har kadrda qizil
> `UnassignedReferenceException`. Ikkinchisi: internetdagi eski `Input.GetKeyDown` bizda `InvalidOperationException`
> beradi, chunki loyihada faqat yangi Input System yoqilgan. Uchinchisi, eng xavflisi: `Update` ni kichik harf bilan
> yozsangiz, hech qanday xabar chiqmaydi.
>
> Kodni GitHub'ga yuklaymiz. `git status` da skript bilan birga uning `.meta` fayli ham bor, bu muhim.
>
> Keyingi videoda atomni "yoritamiz": oltita orbitani chiziq qilib chizamiz, birinchi shader'imizni yozamiz, yadro va
> elektron esa plastmassa sharlardan o'zi porlab turgan nurga aylanadi. Obuna bo'ling, ko'rishguncha!

**MONTAJ**: uchta xato ekranda qisqa ro'yxat bo'lib chiqadi.

---

## Grafikalar ro'yxati

| Raqam | Sahna | Nima ko'rsatiladi | Manba |
|---|---|---|---|
| G01-1 | A3 | Soch tolasining kesimi va unga qator tizilgan atomlar: `70 000 nm / 0.1 nm = 700 000` | darsning 1.1 |
| G01-2 | A3 | Stadion va uning o'rtasida qum donasi: atom va yadro | darsning 1.1 |
| G01-3 | A4 | `+` va `−` tortishadi, `+ +` va `− −` itarishadi (magnit qutblari bilan yonma-yon) | darsning 1.2 |
| G01-4 | A5 | Elektron spiral bo'ylab yadroga tushadi, ustida "soniyaning 10 milliarddan biridan tez" | darsning 1.3 |
| G01-5 | A6 | Uchta o'q: x qizil, y yashil, z ko'k; kamera `z = −30` da | darsning 1.4 |
| G01-6 | A6 | Strelka `(0.5, 0.866, 0)` va 4 barobar uzun strelka `(2, 3.464, 0)` | darsning 1.4 |
| G01-7 | A7 | LEGO plastinka va detallar; avtobusdagi yo'lovchi (local / world) | darsning 1.5–1.6 |
| G01-8 | B2 | Vaqt chizig'i: `Start → Update → Update → ...` | darsning 2.2 |
| G01-9 | C3 | Radius uzunligidagi ip doira chetiga o'raladi: 1 radian; 6.28 ta ip butun aylanaga | darsning 3.1 |
| G01-10 | C4 | Radiusi 1 doirada aylanayotgan strelka, `cos` (x) va `sin` (y) jonli sonlar bilan | darsning 3.2 |
| G01-11 | C5 | 3-4-5 uchburchak; doiradagi nuqta va uning katetlari `x`, `y` | darsning 3.3 |
| G01-12 | C7 | FPS jadvali: `deltaTime` bilan va usiz | darsning 3.4 |
| G01-13 | D2 | Tugma 0.2 s bosilgan: `isPressed` 24 kadr, `wasPressedThisFrame` 1 kadr | darsning 5.2 |
| G01-14 | E4 | Yon tomondan: kamera, 30°/30°, `d = 30`, `h` | darsning 5.4 (chizma) |
| G01-15 | E5 | Tayoq (1 m, soya 2 m) va daraxt (10 m, soya 20 m), bir xil quyosh nuri | darsning 5.4 |
| G01-16 | E6 | Radiusi 1 doiradagi 30° uchburchak `0.5 / 0.866 = 0.577`, yonida kamera uchburchagi | darsning 5.4 |
| G01-17 | E7 | "12%" yo'l belgisi; tangens jadvali | darsning 5.4 |
| G01-18 | E10 | Radiusi 20 doira, `y = ±17.32` chiziqlari, 60°–120° va 240°–300° yoylari | darsning 5.4 |

## YouTube uchun

**Sarlavha**: `Unity'da atom simulyatsiyasi #1: birinchi C# skript, sinus va kosinus noldan`

Qismlar alohida chiqsa: `#1-A Atom va sahna`, `#1-B Birinchi skript`, `#1-C Elektronni aylantiramiz (radian, sin,
cos)`, `#1-D Klaviatura`, `#1-E Kamera qancha ko'radi (FOV va tangens)`.

**Tavsif**:

```
Sahnaga atom qo'yamiz va elektronni yadro atrofida aylantiramiz. Unity: GameObject, komponent, Transform,
birinchi C# skript, Start va Update, Time.deltaTime, Inspector, Input System. Matematika noldan: koordinata,
vektor, pi, radian, sinus va kosinus, Pifagor, tangens va kameraning ko'rish burchagi.

00:00 Kirish
...

Kod: https://github.com/<akkaunt>/AtomSimulation
Oldingi video: <link>
```

**Boblar**: Kirish · Atom nima · Zaryad · Sayyoraviy model · Koordinata va vektor · GameObject va Transform · Sahnaga
atom · Birinchi skript · Start va Update · deltaTime · Pi va radian · Sinus va kosinus · Pifagor · Elektron aylanadi ·
Inspector maydonlari · Klaviatura · Ko'rish burchagi (FOV) · Tangens · Kamerani joylash · Yakun.

**Muqova g'oyasi**: qora fon, to'q sariq yadro va havorang elektron, orbita bo'ylab strelka; yonida doira ichidagi
`sin` va `cos` chiziqlari; katta yozuv "BIRINCHI SKRIPT".

# 00-video. Muhit va loyiha: Unity, VS Code va GitHub

Asosi: [00-dars](../00-muhit-va-loyiha.md). Mac'dagi farqlar: [00b](../00b-macbookga-kochish.md) ning oxirgi
jadvali. Belgilar (KADR, AMAL, MATN, MONTAJ) [README](README.md) da tushuntirilgan.

**Video oxirida tomoshabinda**: Unity Hub va Unity Editor o'rnatilgan, URP loyihasi yaratilgan, VS Code ulangan,
o'z sahnasi qora "kosmos" fonida, loyiha GitHub'da.

**Darsdan farqlari**:

- Darsda loyihani Claude yaratib bergan edi. Videoda uni Unity Hub orqali o'zingiz yaratasiz (B1). Darsdagi
  Claude'ga oid narsalar (`CLAUDE.md`, `docs/`, `com.unity.pipeline` paketi) videoda yo'q.
- Kod muharriri darsda ham, videoda ham **VS Code** (C1–C3). Unity bilan VS Code'ni `Visual Studio Editor` paketi
  bog'laydi, u Universal 3D shablonida bor.

**Yozishdan oldin**:

- Unity Hub va Unity **6000.6.11f1** o'rnatilgan (Mac'ingizda bor). Video loyihasi hali yaratilmagan.
- `~/dev/YouTube` papkasi bor va bo'sh.
- VS Code o'rnatilgan, GitHub'ga kirilgan, Terminal'da `git --version` ishlaydi.
- VS Code'dagi **Unity** kengaytmasini (Microsoft) C2 da kamera oldida o'rnatasiz. U allaqachon o'rnatilgan bo'lsa,
  C2 ni o'rnatilgan holini ko'rsatib, qisqa qiling.
- Hook uchun kurs loyihangizdan 20–30 soniyalik yozuv: Play, porlayotgan atom, strelkalar bilan elektron orbitadan
  orbitaga o'tadi.

---

## Qism A. Kurs haqida va Unity (~9 daq)

### A1. Hook (~0:30)

**KADR**: EKRAN (kurs loyihangizdan yozuv), keyin KAMERA.

**AMAL**: kurs loyihasida Play. Elektron aylanadi, strelka bilan boshqa orbitaga o'tadi, yadro porlaydi.

**MATN**:

> Bu vodorod atomi. To'g'rirog'i, uning Unity'dagi simulyatsiyasi: o'rtada yadro, atrofida elektron, orbitalar.
> Bu kursda shuni noldan, birinchi qatordan boshlab yasaymiz. Eng muhimi: buning uchun matematika yoki fizikani
> bilishingiz shart emas. Hammasini noldan, oddiy misollar bilan tushuntiraman.

**MONTAJ**: 2–3 ta eng chiroyli lahza, tez kesmalar, keyin kurs nomi yozilgan sarlavha kadri.

### A2. Salom va kurs haqida (~2 daq)

**KADR**: KAMERA.

**MATN**:

> Assalomu alaykum! Men <ismingiz>. Bu video Unity'da atom simulyatsiyasi kursining boshlanishi.
>
> Kurs uch narsani birga o'rgatadi. Birinchisi, **Unity**: dastur, sahna, C# skriptlar, shader'lar. Ikkinchisi,
> **matematika**: koordinata, vektor, burchak, sinus va kosinus. Hammasi noldan. Uchinchisi, **fizika**: atom nima,
> zaryad, energiya, yorug'lik va oxirida kvant mexanikasi.
>
> Reja shunday. Avval atomning eski, "maktab" rasmini yasaymiz: elektron yadro atrofida orbitalarda aylanadi, u
> yorug'lik yutadi va chiqaradi. Keyin haqiqiy, kvant atomga o'tamiz: elektron u yerda nuqta emas, bulut. O'sha
> bulutni videokartada millionlab nuqta bilan chizamiz.
>
> Nima kerak: kompyuter, internet va sabr. Men MacBook'da ko'rsataman. Windows'da ham hammasi deyarli bir xil,
> farqli joylarini aytib boraman. Har bir videoda kichik qadamlar bilan boramiz va har qadamdan keyin natijani
> ekranda tekshiramiz.

### A3. Bugun nima qilamiz (~0:45)

**KADR**: KAMERA.

**MATN**:

> Bugun atom yo'q. Bugun poydevor quramiz: Unity'ni o'rnatamiz, loyiha yaratamiz, uning ichida nima borligini
> tushunamiz, kod yozish uchun VS Code dasturini ulaymiz va hammasini GitHub'ga yuklaymiz.
>
> Zerikarli tuyulishi mumkin. Lekin poydevor mustahkam bo'lsa, keyin "skript ochilmayapti", "fayl qayoqqadir
> yo'qoldi" degan muammolarga vaqt ketmaydi va butun e'tiborimiz atomda bo'ladi.

### A4. O'yin dvigateli nima (~1.5 daq)

**KADR**: KAMERA, o'rtasida GRAFIKA `G00-1`.

**MATN**:

> Ekranda 3D atomni ko'rsatish uchun juda ko'p ish kerak: oyna ochish, videokarta bilan gaplashish, klaviatura va
> sichqonchani o'qish, tugma va matn chizish, kamera nimani ko'rishini hisoblash, oxirida tayyor dasturni yig'ish.
> Bularning hech biri atom fizikasiga aloqador emas, lekin hammasi kerak.
>
> **Unity** shularning hammasini tayyor beradigan o'yin dvigateli, inglizchasi *game engine*. Uy qurishni tasavvur
> qiling. Har bir g'ishtni o'zingiz pishirishingiz mumkin. Yoki tayyor g'isht, sement va kran olib, kuchingizni
> uyning o'ziga sarflaysiz. Unity bu tayyor g'isht va kran, bizning uy esa atom simulyatsiyasi.
>
> Nomida "o'yin" bo'lsa ham, Unity'da simulyatsiya, vizualizatsiya va o'quv dasturlari ham yasaladi.

### A5. Editor va Player (~1 daq)

**KADR**: KAMERA.

**MATN**:

> Unity ikki qismdan iborat. **Editor**: biz ishlaydigan dastur. Unda sahnani yig'amiz, sozlaymiz va **Play**
> tugmasi bilan darhol sinaymiz. **Player**: tayyor dastur, Mac'da `.app`, Windows'da `.exe`. U Unity'siz,
> istalgan kompyuterda ishlaydi.
>
> Editor'dagi Play rejimi tayyor dasturning deyarli o'zi. Shuning uchun kurs davomida asosan Editor'da ishlaymiz,
> tayyor dasturni eng oxirida yig'amiz.

### A6. Unity Hub (~1.5 daq)

**KADR**: EKRAN (brauzer), keyin EKRAN (Unity Hub).

**AMAL**:

1. Brauzerda `unity.com/download` sahifasi. Mac uchun yuklash tugmasini ko'rsating (bosish shart emas).
2. Unity Hub'ni oching. Chapda **Projects** va **Installs** bo'limlarini ko'rsating.

**MATN**:

> Unity'ni to'g'ridan-to'g'ri emas, **Unity Hub** orqali o'rnatamiz. Hub kompyuterdagi Unity versiyalarini va
> loyihalarni boshqaradi: qaysi versiyalar o'rnatilgan, qaysi loyiha qaysi versiyada ochiladi.
>
> `unity.com/download` sahifasidan Hub'ni yuklab, o'rnating, Unity hisobingiz bilan kiring. Hisob bo'lmasa, shu
> yerda bepul ochiladi. Hub litsenziya so'rasa, bepul **Personal** litsenziyani tanlang, o'qish uchun shu yetadi.
>
> Mana Hub. Chapda **Projects**, ya'ni loyihalar, va **Installs**, ya'ni o'rnatilgan Unity versiyalari.

**MONTAJ**: hisob belgisi yoki email ko'rinsa, xiralashtiring.

### A7. Versiya (~2 daq)

**KADR**: EKRAN (Hub → Installs), versiya raqami yaqindan.

**AMAL**: **Installs** da `6000.6.11f1` ni ko'rsating. **Install Editor** oynasini ochib, versiyalar ro'yxatini
ko'rsating va yoping (qayta o'rnatmaysiz).

**MATN**:

> Bizning versiya **6000.6.11f1**. Bu raqam shunday o'qiladi: `6000` Unity 6 avlodi, keyingi `6` uning oltinchi
> yangilanishi, ya'ni Unity 6.6. `11` tuzatishlar raqami. `f1` esa "final", barqaror versiya degani. Harf `a` yoki
> `b` bo'lsa, bu sinov versiyasi, alpha yoki beta.
>
> Iloji bo'lsa, aynan shu versiyani o'rnating, shunda ekraningiz meniki bilan bir xil bo'ladi. Ro'yxatda bo'lmasa,
> uni Unity'ning versiyalar arxividan topasiz, linki tavsifda. Yangiroq 6.6 versiyasi ham ishlaydi, faqat ba'zi
> menyular biroz boshqacha bo'lishi mumkin.
>
> Bitta muhim qoida: **loyihani boshqa versiyada ochmang.** Unity uni o'sha versiyaga "ko'chiradi" va ortga
> qaytarib bo'lmasligi mumkin.
>
> O'rnatishda modullar so'raladi, hozircha hech qaysisi kerak emas. Mac'ingizda M1 yoki undan yangi protsessor
> bo'lsa, **Apple silicon** variantini tanlang. O'rnatish ancha vaqt oladi.

**MONTAJ**: ekranga jadval: `6000 → Unity 6`, `6 → 6.6`, `11 → tuzatish`, `f1 → barqaror`.

### A8. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Unity o'rnatildi. Endi birinchi loyihani yaratamiz va uning ichida nima borligini ko'ramiz.

---

## Qism B. Loyiha va uning ichi (~15 daq)

### B1. Loyiha yaratish (~2.5 daq)

**KADR**: EKRAN (Unity Hub).

**AMAL**:

1. **Projects** → **New project**.
2. Tepada Editor versiyasi: `6000.6.11f1`.
3. Shablonlardan **Universal 3D** (shablon yuklanmagan bo'lsa, Hub avval uni yuklaydi).
4. O'ngda: **Project name** `AtomSimulation`, **Location** `~/dev/YouTube`.
5. Unity Cloud va Unity Version Control belgilarini o'chiring.
6. **Create project**.

**MATN**:

> **Projects** bo'limida **New project** ni bosamiz. Tepada versiya, 6000.6.11f1.
>
> Shablonlardan **Universal 3D** ni tanlaymiz. "Universal" bu URP, Unity'ning zamonaviy chizish tizimi. U haqida
> shu videoda qisqacha gaplashamiz.
>
> Nomi `AtomSimulation`, joyi mening `dev/YouTube` papkam. Siz o'zingizga qulay joyni tanlang, faqat yo'lda bo'sh
> joy va kirill harflari bo'lmagani ma'qul.
>
> Unity Cloud va Version Control belgilarini o'chiramiz: loyihani o'zimiz Git va GitHub bilan saqlaymiz, buni
> videoning oxirida qilamiz. **Create project**.

**MONTAJ**: Hub'dagi yozuvlar sizning versiyangizda boshqacha bo'lsa, MATN ni ekranga moslang. Kutishni kesing,
ekranga "bir necha daqiqadan keyin" yozuvi.

> **Yozishdan oldin tekshiring.** Bu qadam darsda yo'q (loyihani Claude buyruq qatoridan yaratgan) va Mac'dagi Hub
> oynasi tekshirilmagan. Quruq mashqda shablon nomi, belgilar nomi va tugma nomini o'z ekraningizdan o'qib oling.

### B2. Editor birinchi marta (~1 daq)

**KADR**: EKRAN + KAMERA.

**AMAL**: ochilgan Editor. Oyna sarlavhasini, o'ngdagi Readme sahifasini, pastdagi Console'ni ko'rsating. Console
ko'rinmasa: **Window → General → Console**.

**MATN**:

> Editor ochildi. Tepada loyiha nomi, ochiq sahna nomi, `SampleScene`, va Unity versiyasi. Mac'da oxirida `Metal`
> deb yozilgan: Mac'da Unity videokarta bilan Metal orqali gaplashadi, Windows'da esa DirectX orqali.
>
> O'ngda shablonning tanishtiruv sahifasi ochilgan, hozir unga e'tibor bermaymiz. Pastda **Console**: bu yerda xabar
> va xatolar chiqadi. Qizil xato yo'q, demak loyiha joyida.

### B3. Loyiha bu oddiy papka (~1 daq)

**KADR**: EKRAN (Finder).

**AMAL**: Project oynasida `Assets` ustida o'ng tugma → **Reveal in Finder**. Finder'da loyiha papkasiga bir pog'ona
chiqing.

**MATN**:

> Unity loyihasi oddiy papka. Project oynasida `Assets` ustida o'ng tugma, **Reveal in Finder**. Windows'da bu
> **Show in Explorer** deb ataladi.
>
> Mana: `Assets`, `Library`, `Packages`, `ProjectSettings` va boshqalar. Har biri nimaga kerakligini bilib olamiz,
> chunki videoning oxirida qaysi birini GitHub'ga yuklash kerakligini aynan shu hal qiladi.

### B4. `Assets` (~1 daq)

**KADR**: EKRAN (Unity, Project oynasi).

**AMAL**: Project oynasida `Assets` ichini ko'rsating: `Scenes/SampleScene`, `Settings`, `InputSystem_Actions`,
`TutorialInfo`, `Readme`.

**MATN**:

> `Assets` bu loyihaning o'zi. Biz yaratadigan hamma narsa shu yerda turadi: sahnalar, skriptlar, materiallar,
> shader'lar. Unity'dagi **Project** oynasi aynan shu papkani ko'rsatadi.
>
> Hozir bu yerda shablondan kelgan narsalar bor: namunaviy sahna, `Settings` papkasida chizish sozlamalari va
> shablonning tanishtiruv sahifasi.
>
> Bitta muhim qoida: **`Assets` ichidagi fayllarni Finder'da emas, Unity'ning Project oynasida ko'chiring va nomini
> o'zgartiring.** Sababini hozir ko'ramiz.

### B5. `.meta` fayllar va GUID (~2.5 daq)

**KADR**: EKRAN (Finder), keyin GRAFIKA `G00-2`.

**AMAL**:

1. Finder'da `Assets/Scenes`: `SampleScene.unity` va `SampleScene.unity.meta`.
2. `.meta` ustida o'ng tugma → **Open With → TextEdit**. `guid:` qatorini ko'rsating. Hech narsani o'zgartirmasdan
   yoping.
3. Unity'da Project oynasida `Assets/Scenes`: u yerda faqat `SampleScene`, `.meta` yo'q.

**MATN**:

> Finder'da qarang: har bir fayl yonida xuddi shu nomli, oxiri `.meta` bo'lgan yana bitta fayl bor. Ochib ko'ramiz.
> Mana `guid` degan qator va uzun tasodifiy son.
>
> **GUID** bu faylning pasport raqami. Dunyoda takrorlanmaydi. Unity fayllarni bir-biriga nomi bilan emas, shu raqam
> bilan bog'laydi. Sahna "bu obyektda falon nomli skript bor" deb yozmaydi, "bu obyektda falon raqamli skript bor"
> deb yozadi.
>
> Telefoningizdagi kontaktlarni tasavvur qiling. Do'stingiz ismini o'zgartirsa ham, raqami o'sha bo'lgani uchun
> telefon uni taniydi. Raqam o'zgarsa, ism o'sha bo'lsa ham, eski kontakt endi ishlamaydi. Unity'da ism bu fayl
> nomi, raqam bu GUID.
>
> Shuning uchun faylni Unity ichida ko'chirsangiz, `.meta` u bilan birga ko'chadi va hamma bog'lanishlar saqlanadi.
> `.meta` yo'qolsa, fayl yangi raqam oladi va unga ulangan hamma narsa uziladi: masalan sahnadagi skript "Missing"
> bo'lib qoladi.
>
> Unity'ning Project oynasi `.meta` fayllarni ko'rsatmaydi, ular Unity'ning ichki ishi. Lekin unutmang: **`.meta`
> fayllar Git'ga albatta kiradi.**

**MONTAJ**: `G00-2` kontakt va GUID taqqoslashi. TextEdit'dagi `guid:` qatoriga yaqinlashtiring.

### B6. `Packages` (~1 daq)

**KADR**: EKRAN.

**AMAL**: **Window → Package Management → Package Manager**. "In Project" ro'yxatidan Universal Render Pipeline,
Input System va **Visual Studio Editor** paketlarini ko'rsating. Visual Studio Editor'ning versiyasiga
yaqinlashtiring (2.0.20 yoki undan yuqori bo'lishi kerak; kurs loyihasida 2.0.28 edi).

**MATN**:

> Unity'ning ko'p qismi alohida **paket** bo'lib keladi. Loyihada qaysi paketlar borligini Package Manager
> ko'rsatadi. Bizga uchtasi muhim: **Universal Render Pipeline**, ya'ni chizish tizimi; **Input System**, klaviatura
> va sichqonchani o'qish uchun; va **Visual Studio Editor**, Unity bilan kod muharriri orasidagi ko'prik. Nomida
> Visual Studio bo'lsa ham, biz ishlatadigan VS Code'ni ham aynan shu paket ulaydi. Versiyasi 2.0.20 dan past
> bo'lmasin. Internetda eski "Visual Studio Code Editor" paketini uchratsangiz, uni o'rnatmang: u endi
> yangilanmaydi.
>
> Paketlarning o'zi internetdan yuklanadi. Loyihada faqat ularning ro'yxati turadi, `Packages` papkasidagi
> `manifest.json` faylida. Git'ga ham faqat shu ro'yxat kiradi.

### B7. `ProjectSettings` (~1.5 daq)

**KADR**: EKRAN.

**AMAL**: **Edit → Project Settings...** → **Player** → **Other Settings** → **Active Input Handling**. Keyin
**Editor** → **Enter Play Mode Settings**.

**MATN**:

> **Edit → Project Settings** oynasida o'zgartiradigan hamma narsa `ProjectSettings` papkasiga yoziladi: grafika
> sifati, loyiha nomi, Unity versiyasi. Bu papka ham Git'ga kiradi.
>
> Ikkita sozlamani hozir bilib qo'ying. Birinchisi, **Active Input Handling**: unda **Input System Package (New)**.
> Ya'ni klaviaturani faqat yangi usul bilan o'qiymiz. Internetdagi eski qo'llanmalardagi `Input.GetKey` bizda xato
> beradi.
>
> Ikkinchisi, **Enter Play Mode Settings**. U Play bosilganda Unity nimani qaytadan yuklashini aytadi. Shablonda u
> Play tez boshlanadigan qilib sozlangan. Hozircha tegmaymiz.

**MONTAJ**: ikkala sozlamaga yaqinlashtiring. Enter Play Mode Settings'da qaysi variant tanlangan bo'lsa, uning
nomini ekranga yozing.

### B8. `Library` va Unity yaratadigan papkalar (~1.5 daq)

**KADR**: EKRAN (Finder).

**AMAL**: Finder'da `Library` ni tanlab **Cmd+I** (Get Info): hajmini ko'rsating. Keyin `Assets` uchun ham.

**MATN**:

> **`Library`** bu Unity'ning keshi. Har bir rasm, model va shader'ni Unity bir marta o'zi uchun qulay formatga
> o'giradi, bunga *import* deyiladi, va natijani shu yerda saqlaydi. Paketlar ham shu yerda.
>
> Hajmiga qarang: <ekrandagi son>. `Assets` esa atigi <ekrandagi son>. Ya'ni Unity yaratgan qism biz yozgan
> qismdan ming barobarlab katta. `Library` ni o'chirsangiz, Unity uni keyingi ochilishda qaytadan quradi, faqat vaqt
> oladi. Shuning uchun u Git'ga kirmaydi.
>
> `Temp`, `Logs` va `UserSettings` ham shunday: vaqtinchalik fayllar, jurnal va sizning shaxsiy oyna
> joylashuvingiz. Ular ham Git'ga kirmaydi.

**MONTAJ**: ekranga ikki son yonma-yon: `Library ≈ 1 GB`, `Assets ≈ 200 KB` (o'z sonlaringiz).

### B9. Editor oynalari (~2 daq)

**KADR**: EKRAN.

**AMAL**: Unity'da har bir oynani sichqoncha bilan aylantirib ko'rsating.

**MATN**:

> Endi Editor'ning asosiy oynalari.
>
> **Hierarchy**, chapda: ochiq sahnadagi hamma obyektlar ro'yxati.
> **Scene**, o'rtada: sahna. Unda aylanib yurib, obyektlarni joylashtiramiz.
> **Game**, Scene yonida: kamera ko'rayotgan rasm, ya'ni foydalanuvchi ko'radigan narsa.
> **Inspector**, o'ngda: tanlangan obyekt yoki faylning sozlamalari.
> **Project**, pastda: `Assets` va `Packages` papkalari.
> **Console**, Project yonida: xabarlar va xatolar.
>
> Biror oyna yo'qolib qolsa, **Window → General** menyusidan qaytadan ochiladi.

**MONTAJ**: `G00-3`: har bir oyna ustiga uning nomi va bir so'zli vazifasi chiqadi.

### B10. Scene oynasida harakatlanish (~1.5 daq)

**KADR**: EKRAN (KeyCastr yoqilgan).

**AMAL**: Scene oynasida:

- o'ng tugmani bosib turib sichqonchani suring;
- o'ng tugma bosilgan holda W, A, S, D;
- g'ildirak;
- o'rta tugmani bosib suring;
- **Option** + chap tugma;
- Hierarchy'da `Main Camera` ni tanlab, sichqoncha Scene ustida turganda **F**.

**MATN**:

> Scene oynasida harakatlanish. O'ng tugmani bosib tursangiz, atrofga qaraysiz. O'ng tugma bosilgan holda W, A, S, D
> bilan "uchib" yurasiz, xuddi o'yindagidek. G'ildirak yaqinlashtiradi va uzoqlashtiradi. O'rta tugma bilan
> sahnani surasiz. **Option** va chap tugma tanlangan nuqta atrofida aylantiradi, Windows'da bu **Alt**.
>
> Eng foydalisi **F** tugmasi: Hierarchy'da obyektni tanlab, F ni bossangiz, Scene oynasi o'sha obyektga
> yaqinlashadi. Adashib qolsangiz, shu bilan qaytasiz.

**MONTAJ**: ekran burchagiga qaysi sichqoncha tugmasi bosilgani yozilsin.

### B11. Play rejimi va eng muhim qoida (~2.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. Game oynasining yuqorisidagi **Free Aspect** ro'yxatidan **16:9 Aspect**.
2. **Play** (**Cmd+P**): osmon va gorizont. **Stats** tugmasi.
3. Play paytida `Main Camera` ni tanlab, Position `y` ni `5` qiling: Game'dagi rasm o'zgaradi.
4. Play'dan chiqing: `y` yana `1`.
5. **Unity → Settings...** (**Cmd+,**) → **Colors** → **Playmode tint**: och qizil rang. Yana Play: Editor qizg'ish
   bo'ladi. Chiqing.

**MATN**:

> Game oynasining tepasida ekran shaklini **16:9** qilib qo'yamiz, monitor kabi. Keyingi videolarda bu muhim bo'ladi.
>
> **Play**, Mac'da Cmd+P. Shablon sahnasi: osmon va gorizont. **Stats** tugmasi soniyada nechta kadr chizilayotganini
> va boshqa raqamlarni ko'rsatadi. Yonidagi tugmalar: pauza va bitta kadr oldinga.
>
> Endi eng muhim qoida. Play paytida kamerani tanlab, balandligini 5 qilaman. Rasm o'zgardi. Play'dan chiqaman, va...
> qiymat yana 1. **Play rejimida qilingan o'zgarishlar Play'dan chiqqanda yo'qoladi.** Bu sinab ko'rish uchun juda
> qulay, lekin yangi boshlaganlar ko'p marta shunga tushadi: yarim soat sahnani bezab, keyin hammasi yo'qolganini
> ko'radi.
>
> Bundan saqlanishning oson yo'li bor. **Unity → Settings**, Windows'da **Edit → Preferences**, **Colors** bo'limida
> **Playmode tint**. Sezilarli rang tanlaymiz, masalan och qizil. Endi Play'da butun Editor shu rangga bo'yaladi va
> qaysi rejimda ekaningiz doim ko'rinib turadi.

### B12. Render pipeline va URP (~1 daq)

**KADR**: EKRAN (Project → `Assets/Settings`), keyin KAMERA.

**AMAL**: `Assets/Settings` ni oching: `PC_RPAsset`, `Mobile_RPAsset` va profillar.

**MATN**:

> Sahna bu obyektlar ro'yxati: qayerda nima turibdi, qanday rangda. Ekran esa piksellar. Birinchisidan ikkinchisini
> yasaydigan bosqichlar zanjiri **render pipeline** deyiladi: qaysi obyekt ko'rinadi, qanday tartibda chiziladi,
> yorug'lik qanday hisoblanadi, oxirida qanday effektlar qo'shiladi.
>
> Bizniki **URP**, Universal Render Pipeline: tez va har xil qurilmada ishlaydi. Sozlamalari shu yerda:
> `PC_RPAsset` kompyuter uchun, `Mobile_RPAsset` telefon uchun. Hozircha tegmaymiz. Ikkinchi videoda ularga qaytamiz:
> orbitalarni chizganda va yadroni porlatganda.

### B13. Qism oxiri (~0:15)

**KADR**: KAMERA.

**MATN**:

> Loyiha tayyor va uning ichini bilamiz. Endi kod yozish uchun VS Code'ni ulaymiz, o'z sahnamizni yaratamiz va
> hammasini GitHub'ga yuklaymiz.

---

## Qism C. VS Code, o'z sahnamiz va GitHub (~15 daq)

### C1. Nega VS Code (~1 daq)

**KADR**: KAMERA.

**MATN**:

> Unity'ning ichida kod muharriri yo'q. Skript oddiy matn fayli, uni istalgan dasturda yozsa bo'ladi. Lekin yaxshi
> muharrir juda ko'p yordam beradi: so'zni yozishni boshlasangiz, davomini taklif qiladi, xatoni Unity'ga qaytmasdan
> qizil chiziq bilan ko'rsatadi.
>
> Men **Visual Studio Code** ishlataman, qisqasi VS Code. U bepul, Mac'da ham, Windows'da ham bir xil ishlaydi va
> Microsoft'ning Unity uchun rasmiy kengaytmasi bor. JetBrains Rider yoki Windows'dagi Visual Studio ham bo'ladi,
> faqat menyulari boshqacha.

### C2. VS Code va Unity kengaytmasi (~2 daq)

**KADR**: EKRAN (VS Code).

**AMAL**:

1. VS Code o'rnatilmagan bo'lsa: `code.visualstudio.com` dan yuklab, o'rnating (sahifani ko'rsatish yetadi).
2. VS Code'da chapdagi **Extensions** (**Cmd+Shift+X**). Qidiruvga `Unity` yozing.
3. Nashriyotchisi **Microsoft** bo'lgan **Unity** kengaytmasini tanlang → **Install**. U o'zi bilan **C# Dev Kit**
   va **C#** kengaytmalarini ham o'rnatadi: ro'yxatda ularni ko'rsating.

**MATN**:

> VS Code'ni `code.visualstudio.com` dan yuklab olasiz. O'zi oddiy matn muharriri, C# va Unity'ni kengaytmalar
> orqali o'rganadi.
>
> Chapda **Extensions**, ya'ni kengaytmalar. Qidiruvga `Unity` deb yozamiz. Bizga kerakli kengaytma **Unity**, uni
> **Microsoft** chiqargan, nashriyotchi nomiga qarang: o'xshash nomli boshqalar ham bor. **Install**.
>
> U o'zi bilan yana ikkitasini o'rnatdi: **C#** va **C# Dev Kit**. Ular C# tilini tushunadi: so'zlarni taklif qiladi,
> xatolarni ko'rsatadi. Unity kengaytmasi esa ustiga Unity'ga xos narsalarni qo'shadi.

**MONTAJ**: nashriyotchi nomi "Microsoft" ga yaqinlashtiring.

> **Yozishdan oldin tekshiring.** VS Code yoki C# Dev Kit qo'shimcha narsa so'rashi mumkin (masalan, .NET SDK
> o'rnatish yoki hisobga kirish). Microsoft'ning qo'llanmasida bu haqda yozilmagan, Mac'ingizda nima chiqsa,
> quruq mashqda ko'rib, MATN ga bir gap qo'shing.

### C3. VS Code'ni Unity'ga ulash (~2.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. Unity'da **Unity → Settings...** (**Cmd+,**) → **External Tools**.
2. **External Script Editor**: **Visual Studio Code**.
3. **Regenerate project files**. Oynani yoping.
4. **Assets → Open C# Project**. VS Code loyiha papkasini ochadi. "Do you trust the authors..." deb so'rasa, **Yes,
   I trust the authors**.
5. Explorer'da pastda **Solution Explorer** bo'limi va unda loyiha paydo bo'lishini kuting (uni C# Dev Kit
   qo'shadi).
6. Unity'ga qayting, `Assets/TutorialInfo` ichidagi `Readme` skriptini ikki marta bosing: u VS Code'da ochiladi.
   O'zgartirmasdan yoping.

**MATN**:

> **Unity → Settings**, Windows'da **Edit → Preferences**. **External Tools** bo'limida **External Script Editor**
> ro'yxatidan **Visual Studio Code** ni tanlaymiz va **Regenerate project files** ni bir marta bosamiz.
>
> Nima bo'ldi? Unity loyiha papkasida bir nechta fayl yaratdi. `.csproj` va `.slnx`: ular orqali Unity VS Code'ga
> qaysi skriptlar borligini va ular qaysi kutubxonalarni ko'rishini aytadi. Yana `.vscode` papkasi, VS Code'ning
> shu loyihadagi sozlamalari. Unity u yerda VS Code'ga `.meta`, sahna va `Library` kabi fayllarni ko'rsatmaslikni
> aytadi: ular kod emas, ularga VS Code'da tegmaymiz. Bu fayllarning hammasini Unity o'zi yaratadi va o'zi
> yangilaydi. Qo'lda tegmaymiz, Git'ga ham qo'shmaymiz.
>
> **Assets → Open C# Project**. VS Code ochildi. Papka mualliflariga ishonasizmi, deb so'rayapti: bu bizning
> loyihamiz, ha. Birinchi marta C# kengaytmasi loyihani o'qib chiqadi, biroz kutamiz. Pastda **Solution Explorer**
> da loyiha paydo bo'ldi.
>
> Tekshiramiz: Unity'da istalgan skriptni ikki marta bossam, u VS Code'da ochilishi kerak. Ochildi. Shu paytdan
> boshlab kodni VS Code'da yozamiz, saqlaymiz, Unity esa o'zgarishni o'zi sezadi va kodni kompilyatsiya qiladi.

**MONTAJ**: loyiha yuklanishini kesing. Solution Explorer ko'rinmasa, 5-bandni va u haqidagi gapni tashlang.

### C4. O'z papkamiz va sahnamiz (~2.5 daq)

**KADR**: EKRAN.

**AMAL**:

1. Project oynasida `Assets` ustida o'ng tugma → **Create → Folder**, nomi `AtomSim`. Ichida xuddi shunday `Scenes`.
2. **File → New Scene** → **Basic (URP)** → **Create**.
3. **File → Save As...** → `Assets/AtomSim/Scenes`, nomi `AtomSimulation` → **Save**.

**MATN**:

> Bizning hamma narsamiz bitta papkada turadi, `AtomSim`. Shablondan kelgan narsalar bilan bizniki aralashib
> ketmasin. Kurs davomida uning ichida skriptlar, materiallar, shader'lar uchun papkalar paydo bo'ladi. Hozircha
> faqat `Scenes` kerak.
>
> **Sahna** bu bitta "dunyo": unda qaysi obyektlar borligi, ular qayerda turgani va qanday sozlangani. O'yinlarda
> har bir bosqich odatda alohida sahna bo'ladi, bizga bittasi yetadi.
>
> **File → New Scene**, **Basic (URP)** shabloni. Unda ikkita obyekt bor: **Main Camera**, kamera, va **Directional
> Light**, quyosh kabi yorug'lik. **File → Save As**, bizning `Scenes` papkamizga, nomi `AtomSimulation`.
>
> Hierarchy'ning tepasida sahna nomi. Saqlanmagan o'zgarish bo'lsa, nomi yonida yulduzcha chiqadi. **Cmd+S** sahnani
> saqlaydi, uni tez-tez bosing.

### C5. Kosmos foni va rang qanday yoziladi (~3 daq)

**KADR**: EKRAN, keyin GRAFIKA `G00-4`.

**AMAL**:

1. Hierarchy'da `Main Camera`. Inspector'da **Camera** → **Environment**.
2. **Background Type**: **Solid Color**.
3. **Background** rangini bosing → **Hexadecimal** maydoniga `020204`.
4. **Cmd+S**.

**MATN**:

> Kamera hozir fonga osmon chizadi. Atom esa qorong'i fonda yaxshi ko'rinadi. **Background Type** ni **Solid Color**
> qilamiz va rang oynasidagi **Hexadecimal** maydoniga `020204` yozamiz.
>
> Bu nima degani? Ekrandagi har bir piksel aslida uchta mitti chiroq: qizil, yashil va ko'k. Har birining kuchi 0 dan
> 255 gacha. `020204` uchta juftlik: `02` qizil, `02` yashil, `04` ko'k.
>
> Bu sonlar 16 lik sanoq tizimida yozilgan, inglizchasi *hexadecimal*. Biz odatda 10 lik tizimda sanaymiz: 25 bu
> "2 ta o'n va 5". 16 lik tizimda raqamlar 9 dan keyin tugamaydi: A o'n, B o'n bir va hokazo, F o'n besh. `FF` esa
> "15 ta o'n olti va 15": 15 karra 16 = 240, ustiga 15, jami 255, eng katta qiymat. Bizning `02` shunchaki 2, `04`
> esa 4.
>
> Demak fonimiz (2, 2, 4): deyarli qora, ko'k esa ikki barobar ko'proq, ya'ni ozgina ko'kish. Kosmos.

**MONTAJ**: `G00-4`: `02 | 02 | 04` → `R 2 | G 2 | B 4`, yonida `FF = 15 × 16 + 15 = 255`.

### C6. Sahnani asosiy qilish (~1 daq)

**KADR**: EKRAN.

**AMAL**: **File → Build Profiles** → **Scene List** → **Add Open Scenes**. `Scenes/SampleScene` belgisini oling,
`AtomSim/Scenes/AtomSimulation` ni eng tepaga suring. Oynani yoping.

**MATN**:

> Tayyor dastur ishga tushganda qaysi sahna ochilishini **Build Profiles** aytadi. **Scene List**, **Add Open
> Scenes**: bizning sahna ro'yxatga qo'shildi. Namunaviy sahnani o'chiramiz va biznikini eng tepaga suramiz.
> Ro'yxatdagi birinchi sahna dastur ochilganda birinchi yuklanadi.

### C7. Tekshiramiz (~0:30)

**KADR**: EKRAN.

**AMAL**: **Play**. Game deyarli qora. Console'da xato yo'q. Play'dan chiqing.

**MATN**:

> Play. Deyarli qora, chunki fonni o'zimiz tanladik, sahnada esa hali ko'rinadigan hech narsa yo'q. Keyingi videoda
> shu yerga yadro va elektron qo'yamiz.

### C8. Nega Git (~1.5 daq)

**KADR**: KAMERA, o'rtasida GRAFIKA `G00-5`.

**MATN**:

> Endi loyihani saqlab qo'yamiz. Buning uchun **Git** va **GitHub**.
>
> Git loyihaning tarixini saqlaydi. Har bir **commit** butun loyihaning bir lahzadagi surati. Biror narsa buzilsa,
> oldingi suratga qaytasiz. **GitHub** esa shu tarixning internetdagi nusxasi: kompyuter buzilsa ham loyiha
> yo'qolmaydi, boshqa kompyuterda ishlamoqchi bo'lsangiz, u yerdan tortib olasiz. Siz uchun yana bir foydasi: men
> yozgan kod ham GitHub'da turadi, linki tavsifda.
>
> Qoida bitta: Git'ga **odam yaratgan narsa** kiradi. Unity qayta yaratadigan narsa, masalan bir gigabaytlik
> `Library`, kirmaydi. Buni Git'ga **`.gitignore`** fayli aytadi.

**MONTAJ**: `G00-5`: `fayllar → (git add) → tayyorlov → (git commit) → tarix → (git push) → GitHub`.

### C9. `.gitignore` (~3 daq)

**KADR**: EKRAN (VS Code).

**AMAL**:

1. VS Code'da chapdagi **Explorer** (**Cmd+Shift+E**). Loyiha papkasi nomining yonidagi **New File...** belgisini
   bosing (yoki bo'sh joyda o'ng tugma → **New File...**). Fayl loyihaning ildizida, `Assets` ichida emas, yaratilsin.
2. Nomi `.gitignore`, Return.
3. Matnni joylang (darsning 6.2-bo'limidagi matn), **Cmd+S**.

**MATN**:

> Loyiha ildizida `.gitignore` faylini yaratamiz. Nomi nuqta bilan boshlanadi, kengaytmasi yo'q. Matnni yozib
> o'tirmayman, u tavsifdagi linkda bor. Qatorma-qator ko'ramiz.
>
> **`/[Ll]ibrary/`**: boshidagi qiya chiziq "faqat loyiha ildizidagi `Library`" degani. Kvadrat qavs ichidagi `Ll`
> "katta yoki kichik L" degani: ba'zi tizimlar fayl nomida harf katta-kichikligini farqlaydi, shuning uchun
> ikkalasini ham yozamiz.
>
> `Temp`, `Logs`, `UserSettings` va boshqalar: biz ko'rgan, Unity o'zi yaratadigan papkalar. `Build` esa kursning
> oxirida tayyor dastur tushadigan joy.
>
> `.vscode`, `.idea`, `.vs`: kod muharrirlarining shaxsiy sozlamalari, VS Code'niki ham shu yerda. `*.csproj`,
> `*.slnx`: kod muharriri uchun Unity yaratadigan fayllar, yulduzcha "istalgan nom" degani.
>
> `.DS_Store`: Mac har bir papkada yaratadigan yashirin fayl, `Thumbs.db` esa Windows'dagi shunday fayl.
>
> E'tibor bering: `.meta` ro'yxatda yo'q. Demak `.meta` fayllar Git'ga kiradi. Aynan shunday bo'lishi kerak.

**MONTAJ**: faylning to'liq matni ekranda 3–4 soniya to'xtab tursin (tomoshabin pauza qilib ko'chirib olishi
uchun).

### C10. Repo va birinchi commit (~2.5 daq)

**KADR**: EKRAN (VS Code, Terminal).

**AMAL**: VS Code'da **Terminal → New Terminal**. Terminal loyiha papkasida ochiladi:

```
git init -b main
git add .
git status
```

Ro'yxatni aylantirib ko'rsating. Keyin:

```
git commit -m "Video 00: Unity project, own scene, .gitignore"
```

**MATN**:

> VS Code'ning o'zida terminal bor: **Terminal, New Terminal**. U loyiha papkasida ochiladi. `git init -b main`:
> loyiha Git repo'siga aylandi, asosiy branch nomi `main`.
> `git add .`: hamma o'zgarishni commit'ga tayyorlaymiz. `git status`: nima tayyorlanganini ko'ramiz.
>
> Ro'yxatni diqqat bilan o'qing. Unda bo'lishi kerak: `.gitignore`, `Assets` ichidagi fayllar va ularning `.meta`
> lari, `Packages` ichidagi `manifest.json`, `ProjectSettings`. Unda bo'lmasligi kerak: `Library`, `Temp`, `Logs`,
> `UserSettings`, `.vscode`, `.csproj`. Agar `Library` ichidagi fayllar ro'yxatda bo'lsa, `.gitignore` noto'g'ri
> joyda yoki nomi xato yozilgan.
>
> Windows'da bu yerda "LF will be replaced by CRLF" degan ogohlantirishlar chiqishi mumkin, zarari yo'q.
>
> Hammasi to'g'ri, commit qilamiz. Qo'shtirnoq ichida commit'ning qisqa tavsifi.
>
> Git'ni birinchi marta ishlatayotgan bo'lsangiz, u sizdan ism va email so'raydi. Ekrandagi ikki buyruq bilan bir
> marta kiritasiz.

**MONTAJ**: ekranga `git config --global user.name "Ismingiz"` va `git config --global user.email "email@..."`
yozuvi. Ro'yxatdagi "bo'lishi kerak" va "bo'lmasligi kerak" qismlarini rang bilan belgilang.

### C11. GitHub'ga yuklash (~2.5 daq)

**KADR**: EKRAN (brauzer, keyin Terminal, keyin brauzer).

**AMAL**:

1. `github.com/new`: nomi `AtomSimulation`, **Public**, README, `.gitignore` va litsenziya **qo'shmang**. **Create
   repository**.
2. Terminal:

```
git remote add origin https://github.com/<akkaunt>/AtomSimulation.git
git push -u origin main
```

3. GitHub sahifasini yangilang.

**MATN**:

> GitHub'da yangi repo yaratamiz. Nomi `AtomSimulation`. Muhim: README, `.gitignore` va litsenziya qo'shmaymiz, repo
> bo'sh qolsin. Aks holda birinchi yuklash rad etiladi.
>
> Terminal'da `git remote add`: bizning repo'ga "GitHub'dagi nusxang mana shu manzilda" deymiz. `git push`: tarixni
> GitHub'ga yuklaymiz. `-u` belgisi `main` ni GitHub'dagisi bilan bog'laydi, keyingi safar shunchaki `git push`
> yetadi.
>
> Birinchi marta GitHub kirishni so'raydi. Oddiy parol bu yerda ishlamaydi: brauzer orqali kirish yoki maxsus
> token kerak bo'ladi. Qanday qilinishi tavsifdagi linkda.
>
> Sahifani yangilaymiz: `Assets`, `Packages`, `ProjectSettings`, `.gitignore`. `Library` yo'q. Ajoyib.

**MONTAJ**: token yoki parol oynasi kadrga tushsa, kesing.

### C12. Yakun (~1.5 daq)

**KADR**: KAMERA.

**MATN**:

> Bugun poydevor qurdik. Unity Hub va Unity'ni o'rnatdik, loyiha yaratdik. Bildikki, `Assets` loyihaning o'zi,
> `.meta` fayllar esa uning pasport raqamlari. Editor oynalarini ko'rdik va eng muhim qoidani esladik: Play'dagi
> o'zgarish saqlanmaydi. VS Code'ni uladik, o'z sahnamizni yaratdik va hammasini GitHub'ga yukladik.
>
> Bundan keyin har bir video oxirida xuddi shunday qilamiz: `git add`, `git commit`, `git push`.
>
> Keyingi videoda nihoyat atom paydo bo'ladi: yadro, uning atrofida aylanayotgan elektron va birinchi C# skriptimiz.
> Elektronni aylantirish uchun sinus va kosinus kerak bo'ladi. Ulardan qo'rqmang: noldan, doira va ip bilan
> tushuntiraman.
>
> Savollaringizni izohlarda yozing. Kanalga obuna bo'ling, ko'rishguncha!

**Ixtiyoriy vazifa** (MATN ga qo'shsa bo'ladi): shablonning `TutorialInfo` papkasi va `Readme` fayli endi kerak
emas. Project oynasida ularni tanlab o'chiring, keyin `git status` da o'chgan fayllar va ularning `.meta` lari
ko'rinadi.

---

## Grafikalar ro'yxati

| Raqam | Sahna | Nima ko'rsatiladi | Manba |
|---|---|---|---|
| G00-1 | A4 | Ikki ustun: chapda "g'ishtni o'zing pishir" (oyna, videokarta, klaviatura, kamera), o'ngda "tayyor g'isht va kran" (Unity) | darsning 1.1 |
| G00-2 | B5 | Telefon kontakti (ism, raqam) va fayl (`SampleScene.unity`, `guid: 99c9...`) yonma-yon; ism o'zgaradi, raqam qoladi | darsning 2.2 |
| G00-3 | B9 | Editor skrinshoti, har bir oyna ustida nomi va vazifasi | darsning 3.1 |
| G00-4 | C5 | `020204` → uch juftlik → `R 2, G 2, B 4`; `FF = 15 × 16 + 15 = 255` | darsning 5.4 |
| G00-5 | C8 | `fayllar → git add → git commit → git push → GitHub` oqimi | darsning 6.1 |

## YouTube uchun

**Sarlavha**: `Unity'da atom simulyatsiyasi #0: Unity, VS Code va GitHub, noldan boshlaymiz`

**Tavsif**:

```
Unity'da vodorod atomining simulyatsiyasini noldan yasaymiz. Matematika va fizika ham noldan tushuntiriladi.
Bu videoda: Unity Hub va Unity 6.6 ni o'rnatamiz, URP loyihasi yaratamiz, loyiha papkalari va .meta fayllarni
o'rganamiz, VS Code'ni ulaymiz, o'z sahnamizni yaratamiz va loyihani GitHub'ga yuklaymiz.

00:00 Kirish
...   (boblar vaqtini montajdan keyin yozing)

Kod: https://github.com/<akkaunt>/AtomSimulation
.gitignore matni: https://github.com/<akkaunt>/AtomSimulation/blob/main/.gitignore
Unity Hub: https://unity.com/download
Unity versiyalari arxivi: https://unity.com/releases/editor/archive
Hub o'rnatilgan bo'lsa, brauzer manzil qatoriga: unityhub://6000.6.11f1/34837772f4f8
VS Code: https://code.visualstudio.com/
Unity va VS Code (Microsoft qo'llanmasi): https://code.visualstudio.com/docs/other/unity
GitHub'ga kirish (token): https://docs.github.com/en/authentication
```

**Boblar** (qismlar alohida video bo'lmasa): Kirish · Kurs haqida · O'yin dvigateli · Unity Hub va versiya · Loyiha
yaratish · Loyiha papkalari · .meta va GUID · Editor oynalari · Play rejimi · URP · VS Code va Unity kengaytmasi ·
O'z sahnamiz · Rang va hexadecimal · Git va .gitignore · GitHub · Yakun.

**Muqova g'oyasi**: qora fon, o'ng tomonda porlayotgan atom (kurs loyihangizdan kadr), chapda katta yozuv
"UNITY 0 dan", burchakda Unity va VS Code belgilari.

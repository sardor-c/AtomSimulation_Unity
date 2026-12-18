# YouTube video kurs: ssenariylar

Bu papkada kursning video versiyasi uchun ssenariylar turadi: har bir videoda qaysi kadrni olish, ekranda nima
qilish va nima deyish. Asosi darslar ([../README.md](../README.md)): sonlar, formulalar va kod o'sha darslardan
olingan, ular Unity'da tekshirilgan. Video uchun tartib va so'zlar soddalashtirilgan, darslardagi siz bilan Claude
orasidagi gaplar (ishingizni ko'rib chiqish, "men o'lchadim" degan joylar) olib tashlangan.

Ssenariylar MacBook uchun yozilgan: tugmalar **Cmd**, sozlamalar **Unity → Settings...**. Windows'dagi farqni
tomoshabinga bir og'iz aytib o'tish kerak bo'lgan joylar matnda belgilangan.

## Videolar

| Video | Qismlar | Taxminiy uzunligi | Ssenariy |
|---|---|---|---|
| 00. Muhit va loyiha | A. Kurs haqida va Unity · B. Loyiha va uning ichi · C. VS Code, sahna va GitHub | 35–40 daq | [00-muhit-va-loyiha.md](00-muhit-va-loyiha.md) |
| 01. Birinchi skript | A. Atom va sahna · B. Birinchi skript · C. Elektronni aylantiramiz · D. Klaviatura · E. Kamera qancha ko'radi | 75–85 daq | [01-birinchi-skript.md](01-birinchi-skript.md) |
| 02. Yorug'lik chizamiz | A. Orbitalar · B. Birinchi shader · C. Porlash · D. HDR va Bloom · E. Uzuq chiziqlar | 75–85 daq | [02-yoruglik-chizamiz.md](02-yoruglik-chizamiz.md) |

Uzunliklar matn hajmi va ekrandagi ishlardan taxminan hisoblangan. Har bir qism 8–20 daqiqa. Ssenariy ikki yo'lga
ham mos:

- **har bir qism alohida video** ("01-B. Birinchi skript"): qisqa videoni ko'rish va qidiruvda topish osonroq;
- **har bir dars bitta uzun video**, qismlar esa uning boblari (YouTube chapters).

Qaysi birini tanlasangiz ham, har bir qismning boshida va oxirida "oldingi qismda / keyingi qismda" degan qisqa
gaplar bor, ular ikkala holatda ham to'g'ri eshitiladi.

## Ssenariy qanday o'qiladi

Har bir qism raqamlangan sahnalardan iborat (`A1`, `A2`, ...). Har bir sahnada:

- **KADR**: videoda qaysi yozuv ko'rinadi.
  - `KAMERA`: sizning yuzingiz.
  - `EKRAN`: MacBook ekrani.
  - `EKRAN + KAMERA`: ekran, burchakda kichik oynada yuzingiz.
  - `GRAFIKA`: montajda qo'shiladigan rasm yoki animatsiya. Ro'yxati har bir ssenariyning oxirida, raqami bilan
    (masalan `G01-4`).
  - `QO'L`: stol ustida qog'oz, ip, stakan kabi narsalar bilan ko'rsatasiz, telefon tepadan yoki yondan oladi.
    Ko'p grafikalarning o'rniga shu ham bo'ladi: qo'lda chizilgan doira ko'pincha animatsiyadan tushunarliroq.
- **AMAL**: ekranda nima qilasiz.
- **MATN**: nima deysiz (iqtibos ko'rinishida).
- **MONTAJ**: montaj uchun eslatma.
- `(~2 daq)`: sahnaning taxminiy uzunligi.

**MATN ni so'zma-so'z o'qish shart emas.** Yozishdan oldin bir-ikki marta ovoz chiqarib o'qing, keyin kameraga
qarab o'z so'zlaringiz bilan ayting. O'zgartirmaydigan narsalar faqat uchta: **sonlar, formulalar va ta'riflar**.
Ular darslarda tekshirilgan. Ekranda boshqa son chiqsa (masalan Mac'da `deltaTime`), ssenariydagisini emas,
ekrandagisini o'qing: bunday joylar matnda alohida aytilgan.

## Bir martalik tayyorgarlik

### Alohida video loyiha

Videoda hammasini noldan, tomoshabin bilan birga qilasiz. Kurs loyihangiz (`AtomSimulation_Scratch`) ancha oldinga
ketgan, unga tegmaymiz. Video loyihasi 00-videoda kamera oldida yaratiladi:

- papka: `~/dev/YouTube/AtomSimulation` (kurs papkasidan alohida);
- GitHub: yangi repo `AtomSimulation`. Tomoshabin kodni shu yerdan oladi, shuning uchun uni ochiq (public) qilish
  ma'qul. Har video oxirida commit va push, linki video tavsifida.

Darslarni o'zingiz bajargansiz, video siz uchun takrorlash bo'ladi. Baribir **har bir qismni yozishdan oldin uni
ssenariy bo'yicha bir marta kamerasiz o'tib chiqing**: Mac'dagi menyu yoki tugma ssenariydagidan farq qilsa, buni
yozish paytida emas, oldindan bilasiz. Ayniqsa 00-videodagi Unity Hub qadamlari: ularni Mac'da hali hech kim
tekshirmagan.

**Har videoning boshidagi "natija" kadrini (hook) eng oxirida yozing**, ish tayyor bo'lganda.

### Ekran

- **System Settings → Displays**: "More Space" emas, odatdagi yoki "Larger Text" o'lchamni tanlang. Unity
  menyulari va Inspector yozuvlari videoda o'qiladigan bo'ladi.
- Ekranni **to'liq piksel o'lchamida** yozing. Retina ekranda yozilgan video montajda Inspector'ga yoki kod
  qatoriga 2 barobar yaqinlashtirilganda ham tiniq qoladi. Yozish uchun: macOS'ning o'zi (**Cmd+Shift+5**) yoki
  bepul OBS Studio (unda Canvas va Output o'lchamini ekranning piksel o'lchamiga qo'ying).
- **VS Code**: **Cmd+,** (Settings) → qidiruvga `font size`: **Editor: Font Size** 18–20, **Terminal › Integrated:
  Font Size** ham shuncha. Yoki butun oynani **View → Appearance → Zoom In** (**Cmd+=**) bilan kattalashtiring.
  Ixtiyoriy: buyruqlar paneli (**Cmd+Shift+P**) → **Developer: Toggle Screencast Mode**: VS Code bosilgan tugmalarni
  o'zi ko'rsatadi (KeyCastr faqat VS Code ichida kerak bo'lmaydi).
- Git buyruqlari VS Code ichidagi terminalda yoziladi (00-video, C10). macOS'ning alohida Terminal ilovasini
  ishlatsangiz, unda shriftni **Cmd+Plus** bilan kattalashtiring.
- **KeyCastr** (bepul, macOS uchun) bosilgan tugmalarni ekranda ko'rsatadi. Bu kursda Cmd+S, Cmd+P, strelkalar
  ko'p, tomoshabin nima bosilganini ko'rib turadi.
- **Sichqoncha** ulang: Scene oynasida aylanish uchun o'ng va o'rta tugma kerak, trackpad'da noqulay.

### Unity

- Bitta oyna joylashuvini tanlang va saqlang (**Window → Layouts → Save Layout...**, nomi `YouTube`). Hamma videoda
  oynalar bir joyda tursin.
- Game oynasi: **16:9 Aspect** (00-video, B11).
- **Playmode tint** rangi (00-video, B11): tomoshabin Play rejimini darrov ko'radi.
- Console'da **Clear on Play** yoqilgan bo'lsin: har Play'da eski xabarlar o'chadi.

### Shaxsiy ma'lumot

- **Focus → Do Not Disturb**: yozish paytida bildirishnomalar chiqmasin. Telegram va boshqa messenjerlarni yoping.
- Unity Hub'da hisob belgisi ochilsa, email ko'rinadi: montajda xiralashtiring.
- GitHub token yoki parol hech qachon kadrga tushmasin (00-video, C11).
- Terminal satri boshida Mac'dagi foydalanuvchi va kompyuter nomi yoziladi. Xohlamasangiz, zsh'da
  `PROMPT='%1~ $ '` bilan qisqartiring (faqat shu terminal oynasi uchun, VS Code ichidagisida ham ishlaydi).
- Brauzerda bo'sh profil yoki ortiqcha xatcho'p va tablarsiz oyna.

### Kamera va ovoz

- Kamera ko'z balandligida, yorug'lik oldingizdan (deraza), orqa fon tartibli.
- Mikrofon og'izga yaqin, xona jim. Har yozuv boshida 10 soniya jim turing: montajda shovqinni tozalash uchun
  "xona ovozi" kerak.
- Kamera va ekran alohida yozilsa: **har bir yozuvning boshida kamera oldida bir marta chapak chaling**. Montajda
  ovozdagi shu cho'qqi bo'yicha ikkala yozuvni tekislaysiz. Ovozni ekran yozuvchisiga (OBS) ulang: shunda gap va
  ekrandagi harakat doim bir-biriga mos bo'ladi.
- Kichik bo'laklar bilan yozing: bitta sahna, bitta yozuv. Adashsangiz, to'xtang, bir soniya jim turing va gapni
  boshidan ayting. Montajda kesiladi.

## Montaj qoidalari

- **Kutishni kesing**: loyiha yaratilishi, Unity kompilyatsiyasi (pastki o'ng burchakdagi aylanayotgan belgi), VS Code'da
  loyiha yuklanishi (pastdagi holat satri).
- **Kod yozishni tezlashtiring** (2–4x), lekin har bir qatordan keyin to'xtab tushuntirgan joyni oddiy tezlikda
  qoldiring. Uzun kodni (shader'lar) oldindan tayyorlab qo'yib, qism-qism ko'rsatish ham mumkin: ssenariyda qaysi
  usul qayerda ekani yozilgan.
- **Yaqinlashtiring**: Inspector'dagi maydon yoki kod qatori haqida gapirayotganda, o'sha joy ekranning yarmini
  egallasin. Kichik shrift telefonda o'qilmaydi, ko'p tomoshabin telefondan ko'radi.
- **Har bir son va formula ekranda ham yozilsin.** "6.2832 bo'linadi 2.4 ga, 2.618 soniya" deyilsa, ekranda
  `6.2832 / 2.4 = 2.618 s` chiqsin.
- **Grafikalarning rangi bir xil**: fon deyarli qora (`#020204`, sahnamizdagi kabi), asosiy rang to'q sariq
  (`#FF7040`, yadro), ikkinchi rang havorang (`#40A0FF`, elektron), matn oq. Butun kurs bo'yicha shu uchta rang.
- Musiqa faqat kirish va yakunda, tushuntirish paytida yo'q yoki juda past.
- Ssenariydagi MATN dan o'zbekcha subtitr tayyorlash oson: yozilganidan keyin aytilganiga moslab tuzatiladi.

## YouTube

Har bir ssenariyning oxirida shu videoga sarlavha, tavsif, boblar ro'yxati va muqova (thumbnail) g'oyasi bor. Umumiy
qoidalar:

- Sarlavha: `Unity'da atom simulyatsiyasi #N: ...`. Qismlar alohida chiqsa: `#1-A`, `#1-B`.
- Tavsifda: video nima haqida (2–3 gap), boblar vaqti, GitHub'dagi kod linki, o'rnatiladigan dasturlar linklari.
- Kodni har video oxirida commit qilasiz. Commit xabari `Video NN: ...` bo'lsa, tomoshabin GitHub'da kerakli
  holatni oson topadi.

## Qisqa videolar (Shorts) uchun g'oyalar

Darslarda bir daqiqada tushuntirsa bo'ladigan mavzular ko'p. Asosiy videodan qirqib, vertikal formatga o'tkazish
mumkin:

- "Radian nima?" (01-video, C3), "Sinus va kosinus doirada" (01-video, C4)
- "Nega `Time.deltaTime` kerak?" (01-video, C7)
- "Kamera qancha ko'radi: tangens" (01-video, E5–E8)
- "Ekran 1 dan yorug'ini ko'rsata olmaydi: HDR va Bloom" (02-video, D1–D4)
- "Nega ingichka chiziq uziladi?" (02-video, E1–E3)

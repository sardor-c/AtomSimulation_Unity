# Unity'da atom simulyatsiyasi: kurs mundarijasi

Bu kursda vodorod atomining simulyatsiyasini Unity'da noldan quramiz. Yonidagi `AtomSimulation` loyihasi tayyor
natija: Bor modeli (2D orbitalar, fotonlar, spektr), kvant orbitallari (GPU'da millionlab nuqta bilan chizilgan
elektron buluti), hajmiy ko'rinish va boshqaruv paneli. Biz shu natijaga qadam-baqadam boramiz.

Kursning uchta maqsadi bor va har bir darsda uchchalasi birga keladi:

- **Unity**: Editor, sahna, GameObject, C# skriptlar, shader, compute shader, UI Toolkit.
- **Matematika**: koordinata, vektor, burchak, sin/cos, darajalar, yig'indi, ehtimollik, matritsa. Hammasi noldan.
- **Fizika**: atom, zaryad va kuch, energiya, yorug'lik va foton, kvant mexanikasi. Hammasi noldan.

Kodni va Editor'dagi har bir ishni o'zingiz qilasiz, har bir qadam darsda tushuntiriladi. Kodni VS Code'da yozasiz.
Har bir dars avvalgisining ustiga quriladi, shuning uchun tartib bilan boring.

Holat: **bajarildi** (siz qilib bo'ldingiz), **yozildi** (dars tayyor), **reja** (hali yozilmagan). Reja kurs
davomida o'zgarishi mumkin. Darslar odatda oldingisi tugagach yoziladi.

## I qism: Unity asoslari

| # | Dars | Holat |
|---|---|---|
| 00 | [Muhit va loyiha: Unity, VS Code va Git](00-muhit-va-loyiha.md) | bajarildi |
| 00b | [MacBook'ga ko'chish](00b-macbookga-kochish.md) (dars emas, qo'llanma) | yozildi |
| 01 | [Birinchi skript: yadro atrofida aylanayotgan elektron](01-birinchi-skript.md) | bajarildi |
| 02 | [Yorug'lik chizamiz: orbitalar, birinchi shader va Bloom](02-yoruglik-chizamiz.md) | bajarildi (5-qadam keyin qo'shildi) |

## II qism: Bor modeli (2D)

| # | Dars | Holat |
|---|---|---|
| 03 | [Bor atomi: energiya darajalari va birinchi test](03-bor-atomi.md) | bajarildi |
| 04 | [Foton: yorug'lik, to'lqin uzunligi va yutilish](04-foton.md) | yozildi |
| 05 | [Nurlanish va spektr: tasodif, vodorod chiziqlari va de Broyl to'lqini](05-nurlanish-va-spektr.md) | yozildi |

## III qism: Kvant atom

| # | Dars | Holat |
|---|---|---|
| 06 | To'lqin funksiyasi: ehtimollik va radial qism | reja |
| 07 | Orbital shakllari: burchak qismi, n, l, m | reja |
| 08 | Bulutni nuqtalar bilan chizish: tasodifiy tanlash | reja |
| 09 | 3D kamera va boshqaruv | reja |

## IV qism: GPU

| # | Dars | Holat |
|---|---|---|
| 10 | Compute shader: millionta nuqta GPU'da | reja |
| 11 | Zarrachalarni chizish: procedural draw, billboard, rang | reja |
| 12 | Faza va ehtimollik oqimi | reja |
| 13 | Hajmiy ko'rinish: ray marching | reja |

## V qism: Interfeys va yakun

| # | Dars | Holat |
|---|---|---|
| 14 | UI Toolkit: boshqaruv paneli | reja |
| 15 | Bor paneli va spektr | reja |
| 16 | Yakun: build, testlar, Profiler | reja |

## YouTube videolari

Kursning video versiyasi uchun ssenariylar (kadrlar, ekrandagi ishlar va aytiladigan matn):
[video/README.md](video/README.md). Hozircha 00, 01 va 02-darslar uchun.

[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · **Oʻzbekcha** · [繁體中文](README.zh-TW.md)

# WindowPin — Oynani doim ustida ushlab turuvchi vosita

Raqam yoki sarlavha boʻyicha oynani tanlab Enter bosing — u ustida qoladi. Chegarasiz toʻliq ekran va 0,6 s ichida ikki marta Esc bilan tiklash mavjud. Windows va Linux X11 uchun mavjud.

## Asosiy xususiyatlar

- Indeks, sarlavha yoki ilova nomi boʻyicha tanlash; Ctrl+F qidiruv, F5 yangilash, ↑/↓ harakat, jonli oldindan koʻrish
- Ustiga mahkamlash yoki maqsadli monitor chegarasiz toʻliq ekranga oʻtish; ustida turish holati har 200 ms saqlanadi
- Windows 2.1 oldindan koʻrishida tarelkaga yashirish, undan tiklash, kichraytish va orqaga yuborish qoʻshilgan
- Yordamchi oynalarni koʻrsatish yoki yashirish mumkin; oyna sarlavhalari va koʻrinishlari mahalliy qoladi, hech qachon saqlanmaydi yoki yuklanmaydi

## Tez boshlash

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) dan `WindowPin.exe` yoki oʻrnatuvchini yuklab olib ishga tushiring.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozitsiyali WM talab qilinadi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Mahkamlashni yechib tanlagichga qaytish uchun 0,6 s ichida `Esc` ni ikki marta bosing; Windowsda chiqish uchun tarelka belgisiga oʻng tugma bosing.

## Tizim talablari

.NET Framework 4.x li Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH va CJK shriftlari.

## Izohlar

- Windows binar fayllari va oʻrnatuvchi imzolanmagan; SHA-256 ni tekshiring. Avtoishga tushish yoki fon xizmati qoʻshilmaydi.
- Linux faqat X11 sessiyalarini qoʻllab-quvvatlaydi; mahalliy Wayland oynalarini boshqarib boʻlmaydi.

## Litsenziya va eʼtirof

Repozitoriy eslatmalariga qarang; qurish skriptlari va testlar: `build-windows.ps1`, `build-linux.sh`.

---

Batafsil maʼlumot, ekran tasvirlari va texnik izohlar uchun qarang [Toʻliq Xitoy hujjatlari](README.md)


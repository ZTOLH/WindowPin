[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

Batafsil maʼlumot, ekran tasvirlari va texnik izohlar uchun qarang [Toʻliq Xitoy hujjatlari](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

#  ⁇ Ähli wagt ýokarda bolan äpişgäniň guraly

Bir äpişgäni san ýa-da titul boýunça saýlaň we ony ýokarda saklamak üçin Enter düymesini basyň. Çäksiz ekrany doly ekrana girizýär we maksady 0.6 s içinde ikinji Esc basmak bilen dikeldýär. Windows we Linux X11 üçin elýeterli.

## Öňki aýratynlyklar

- Indeks, başlyk ýa-da program ady bilen saýla; Ctrl+F agtarmak üçin, F5 täzeltmek üçin, ↑/↓ ýöremek üçin, janly nusga
- Maksad edilen ekranyň üstüni örtýän iň ýokarky ekrana geçişi et
- Windows 2.1 öñünden seretmek gizle-tray, trayden gaýtartmak, kiçişdirmek we aşak ugratmak ekleýär
- Ähli äpişgeler görkezilsin ýa-da gizlensin; äpişge başlyglary we önizlemeleri ýerli durar we hiç haçan gaýd edilmez we ýüklenmez

## Tizden başlamak

Windows: `WindowPin.exe` ýükle ýa-da [Releases](https://github.com/ZTOLH/WindowPin/releases) programmasyny yukle we ony başla.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM kompoziting gerek):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` düymesini 0.6 sekuntda iki gezek basyp, açmak we saýlawçyna dolanmak üçin; Windows-da çaltlyk çekmek üçin saýgaç bilen tray nusgasyny çaplaň.

## Çykgytlar

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH we CJK şablonlary bilen.

## Ýapyklamalar

- Windows binary we installer imzasyz; SHA-256 yntylan. Hiç bir başlama girişi ýa arka plan hyzmaty eklenmedi.
- Linux diňe X11 seanslaryny goldaýar; ýerli Wayland äpişgelerini kontrol edip bolmaýar.

## Lisans we kreditler

`build-windows.ps1`, `build-linux.sh`.

---

Galyberse - de, bu barada köpräk bilmek üçin [Gümraçlanan Çinçe okamak](../../../README.md)


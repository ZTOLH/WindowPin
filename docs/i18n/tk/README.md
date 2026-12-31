[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Elmydama üstünde penjire guraly

Penjiräni san ýa-da at boýunça saýlaň we ýokarsynda saklamak üçin Enter basyň. Serhetsiz doly ekrany öz içine alýar we 0,6 s aralygynda goşa Esc basyşy bilen nyşany dikeldýär. Windows we Linux X11 üçin elýeterli.

## Öňki aýratynlyklar

- Indeks, at ýa-da programma ady boýunça saýlaň; Gözlemek üçin Ctrl + F, täzelenmek üçin F5, gezmek üçin ↑ /,, göni syn
- Üstüne çümdüriň ýa-da nyşan monitoryny örtýän serhetsiz doly ekrana geçiň; iň ýokary derejesi her 200 ms
- Windows 2.1 deslapky synynda gizlinlik goşulýar, lýuboýdan dikeldilýär, kiçeldilýär we aşak iberilýär
- Islege görä kömekçi penjireleri görkeziň ýa-da gizläň; penjiräniň atlary we deslapky synlary ýerli bolup galýar we hiç haçan ýatda saklanmaýar we ýüklenmeýär

## Tizden başlamak

Windows: `WindowPin.exe` ýa-da gurnaýjyny [Releases] (https://github.com/ZTOLH/WindowPin/releases) -den göçürip alyň.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozisiýa WM zerur):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Açmak we saýlaýjynyň ýanyna gaýdyp gelmek üçin 0.6 s aralygynda `Esc` iki gezek basyň; Windows-da çykmak üçin lýubo nyşanyna sag basyň.

## Çykgytlar

Windows 10/11.NET Çarçuwasy 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH we CJK şriftleri.

## Ýapyklamalar

- Windows ikili we gurnaýjy gol çekmedi; SHA-256 barlaň. Başlangyç giriş ýa-da fon hyzmaty goşulmaýar.
- Linux diňe X11 sessiýalaryny goldaýar; ýerli Wayland penjirelerini dolandyryp bolmaýar.

## Lisans we kreditler

Ammar habarnamalaryna serediň; skriptleri we synaglary gurmak: `build-windows.ps1`, `build-linux.sh`.

---

Galyberse - de, bu barada köpräk bilmek üçin [Gümraçlanan Çinçe okamak](../../../README.md)


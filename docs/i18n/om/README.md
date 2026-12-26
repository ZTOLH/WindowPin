[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Sagantaa-wal'aa-barruu

Filtee teelaara nama ykn tiitiin fi ba'i Enter akka itti hin galchin. Akkasumas sirni guutuu hin qabneefi kan nuuf deebi'u yoo Esc lamaan qabnu yeroo 0.6 s. Ijoollee Windows fi Linux X11

## Fakkii

- Filannoo irratti hundaa'ee, tiitiilaa ykn akkasii app; Ctrl+F yoo barbaadde, F5 yoo itti fufuu barbaadde ↑/↓ yoo barbaade
- Daangeessii gaditti ykn jijjiira akka sirni guutuu hin-ga'iin kan mootiira itti gaafatamaa qabsiise; daangeeffamu yeroo 200ms
- Fuula-fiduu Windows 2.1tti galchuu, deebi'uu fidu, cicciruu fi akka bakkeetti ergu
- Fuula-dhabdee fiigicha ykn faffaca'ina teektora gargaarsaa; tiitiwwan teektara fi qabxiilee alatti akka jiru yookaan hin qortamne

## Bituu Fuulaa

Windows: `WindowPin.exe` ykn stallaatara irraa [Releases](https://github.com/ZTOLH/WindowPin/releases) dabalatee galchi.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM barbaachisu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` dhibba tokkoon booda 0.6 s keessatti dhiquun akka hin fi'amne fi gara galmeetti deebi'uuf; kan Windows, tikka qubee saalaa irratti agarsiiftu akka bahe

## Filannoo

Windows 10/11 kan qabu.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH fi fontii CJK

## Xiqqaa

- Biinaarii fi installer Windows hin sigin; itti fufu SHA-256. Akkaataa jalqabaa ykn hojii bakka bu'aa hin addne.
- Linux seansi X11 qofa nuuf gargaara; Wayland's native window hin danda'amu.

## Liiziinii fi Bu'aawwan

Argee ibsaa repository; ijaarsi skriptoota fi ittisa: `build-windows.ps1`, `build-linux.sh`.

---

Akkasumas, akka fuula duraatti, [README dhaan](../../../README.md)


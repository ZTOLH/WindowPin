[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Offeryn Ffenestr Bob amser ar y Brig

Dewiswch ffenestr yn ôl rhif neu deitl a gwasgwch Enter i'w chadw ar y brig. Yn cynnwys sgrin lawn heb ffiniau ac yn adfer y targed gyda gwasg Esc dwbl o fewn 0.6 s. Ar gael ar gyfer Windows a Linux X11.

## Mae'r nodweddion

- Dewiswch yn ôl mynegai, teitl neu enw ap; Ctrl+F i chwilio, F5 i adnewyddu, ↑/↓ i lywio, rhagolwg byw
- Pin ar ei ben neu newid i sgrin lawn heb ffiniau sy'n gorchuddio'r monitor targed; cynnal a chadw topmost bob 200 ms
- Mae rhagolwg Windows 2.1 yn ychwanegu cudd-i-hambwrdd, adfer o'r hambwrdd, lleihau ac anfon i'r gwaelod
- Dangoswch neu guddio ffenestri cynorthwy-ydd yn ddewisol; mae teitlau ffenestri a rhagolygon yn aros yn lleol ac nid ydynt byth yn cael eu cadw na'u huwchlwytho

## Dechreuad cyflym

Windows: lawrlwythwch `WindowPin.exe` neu'r gosodwr o [Releases] (https://github.com/ZTOLH/WindowPin/releases) a'i redeg.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM gofynnol):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pwyswch `Esc` ddwywaith o fewn 0.6 s i ddadbinio a dychwelyd i'r codwr; ar Windows, de-gliciwch yr eicon hambwrdd i adael.

## Gofynion

Windows 10/11 gyda.NET Framework 4.x; Ffontiau Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a CJK.

## Nodynnau

- Mae deuaidd Windows a gosodwr heb eu llofnodi; gwirio SHA-256. Ni ychwanegir mynediad cychwyn na gwasanaeth cefndir.
- Mae Linux yn cefnogi sesiynau X11 yn unig; ni ellir rheoli ffenestri Wayland brodorol.

## Cyfarwydded & Credyd

Gweler hysbysiadau ystorfa; adeiladu sgriptiau a phrofion: `build-windows.ps1`, `build-linux.sh`.

---

Am fwy o fanylion, lluniau sgrin a chyfrifydrwydd llawn, gweler y [Ystyr geiriau:](../../../README.md)


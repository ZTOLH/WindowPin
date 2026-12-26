[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Gweithredol ffenestr bob amser ar y gweled

Dewiswch ffenestr gan rhif neu uchod a phwyswch Enter i'w gadw ar y gweill. Mae'n cynnwys sgrin llawn heb ffiniau ac yn adfer y targwydd gyda physwch Esc ddwywaith o fewn 0.6 s. Ar gael ar gyfer Windows a Linux X11.

## Mae'r nodweddion

- Dewiswch gan index, enw neu enw'r ap; Ctrl+F i chwilio, F5 i arbed, ↑/↓ i gerdded, rhagolwg byw
- Pini ar ben neu newid i sgrin llawn heb ffiniau sy'n cwmpasu'r monitwr targedu; y mwyaf yn cael ei gynnal bob 200 ms
- Windows 2.1 rhagolwg yn ychwanegu gwyddo i draeth, adfer o draeth, lleihau a anfon-i-ddyf
- Yn ddewisol dangos neu osgoi ffenestri cymorth; mae enwau ffenestr a rhagweldiau yn aros yn lleol ac ni chaiff eu cadw na'u llwytho i fyny byth

## Dechreuad cyflym

Windows: lawrlwytho `WindowPin.exe` neu'r gosodwr o [Releases](https://github.com/ZTOLH/WindowPin/releases) a rhedeg.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM yn ofynnol):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Preswch `Esc` ddwywaith o fewn 0.6 s i ddi-pinio a dychwelyd at y picer; ar Windows, cliciwch ar dde ar yr icon tray i adael.

## Gofynion

Windows 10/11 gyda.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a ffonti CJK.

## Nodynnau

- Nid oes cychwynnol i Windows yn defnyddio'r system.
- Mae Linux yn cefnogi sesiynau X11 yn unig; ni ellir rheoli ffenestri Wayland cenedlaethol.

## Cyfarwydded & Credyd

Gweler hysbysebion cofnod; sgriptiau adeiladu a thesau: `build-windows.ps1`, `build-linux.sh`.

---

Am fwy o fanylion, lluniau sgrin a chyfrifydrwydd llawn, gweler y [Ystyr geiriau:](../../../README.md)


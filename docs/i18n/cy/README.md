[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Allwedd bob amser ar ben

Dewiswch ffenestr yn ôl rhif neu deitl a phwyswch ENTER i'w gadw ar y brig. Yn cynnwys sgrin llawn heb ffiniau ac yn adfer y targed gyda phwyswch Esc dwbl o fewn 0.6 s. Ar gael ar gyfer Windows a Linux X11.

## Mae'r nodweddion

- Dewiswch yn ôl index, teitl neu enw app; Ctrl+F i chwilio, F5 i adnewyddu, ↑/↓ i lywio, rhagolwg byw
- Pin ar y top neu newid i fullscreen borderless sy'n cwmpasu'r monitwr targed; topmost a gefnogir bob 200 ms
- Mae rhagolwg Windows 2.1 yn ychwanegu cuddio i'r teclyn, adfer o'r teflyn, lleihau a hanfon i'r gwaelod
- Yn ddewisol dangos neu guddio ffenestri cymorth; teitlau ffenestr a rhagolygon aros yn lleol ac ni fydd byth yn cael eu cadw na'u llwytho i fyny

## Dechreuad cyflym

Windows: lawrlwytho `WindowPin.exe` neu'r gosodwr o [Releases] ((https://github.com/ZTOLH/WindowPin/releases) a'i redeg.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH sy'n cyfansoddi WM yn ofynnol):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pwyswch `Esc` ddwywaith o fewn 0.6 s i'w datgysylltu a dychwelyd at y dewiswr; ar Windows, cliciwch ar yr eicon trac i adael.

## Gofynion

Windows 10/11 gyda.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a ffont CJK.

## Nodynnau

- Nid yw binariau Windows a'r gosodwr wedi eu llofnodi; gwiriwch SHA-256. Ni ychwanegir mynediad cychwyn na gwasanaeth cefndir.
- Mae Linux yn cefnogi sesiynau X11 yn unig; ni ellir rheoli ffenestri Wayland brodorol.

## Cyfarwydded & Credyd

Gweler hysbysiadau cronfa; sgriptiau a phrofion adeiladu: `build-windows.ps1`, `build-linux.sh`.

---

Am fwy o fanylion, lluniau sgrin a chyfrifydrwydd llawn, gweler y [Ystyr geiriau:](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Għodda ta ' Windows li Dejjem tkun fuq l- Agħla

Agħżel tieqa skont in-numru jew it-titolu u agħfas Enter biex iżżommha fuq il-quċċata. jinkludi fullscreen mingħajr borders u jirrestawra l-mira b'press Esc doppju fi żmien 0.6 s. Disponibbli għal Windows u Linux X11.

## Karatteristiċi

- Agħżel skont l-indiċi, it-titolu jew l-isem tal-app; Ctrl+F biex tfittex, F5 biex tiġġedded, ↑/↓ biex tinnaviga, live preview
- Pin fuq il-quċċata jew jaqleb għal fullscreen mingħajr bord li jkopri l-monitor mira; topmost miżmuma kull 200 ms
- Windows 2.1 preview iżżid ħabi għall-tray, jirrestawra mill-tray, jimminimizza u jibgħat għall-qiegħ
- Optionally juru jew jaħbu twieqi ta ' għajnuna; titli tat- tieqa u previews jibqgħu lokali u qatt ma jiġu ffrankati jew mgħobbija

## Bidu malajr

Windows: niżżel `WindowPin.exe` jew l-installatur minn [Releases](https://github.com/ZTOLH/WindowPin/releases) u tmexxih.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH li jikkomponi WM meħtieġ):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Agħfas `Esc` darbtejn fi żmien 0.6 s biex tneħħi l- pin u terġa' lura għall-picker; fuq Windows, ikklikkja b'lemin fuq l- ikona tat-trej biex toħroġ.

## Rekwiżiti

Windows 10/11 b'.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH u fonts CJK.

## Noti

- Il-binarji ta' Windows u l-installatur mhumiex iffirmati; ivverifika SHA-256. L-ebda entrata tal-istartjar jew servizz fl-isfond ma ġew miżjuda.
- Linux jappoġġja sessjonijiet X11 biss; windows Wayland nattivi ma jistgħux jiġu kkontrollati.

## Il-liċenzja u l-krediti

Ara l-avviżi tar-repożitorju; tibni skripts u testijiet: `build-windows.ps1`, `build-linux.sh`.

---

Għal aktar dettalji, skrinshots u dokumentazzjoni sħiħa, ara l- [QREDIJA KBISA Semplifikata taċ-Ċiniż](../../../README.md)


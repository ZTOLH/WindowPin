[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Għodda tat-Tieqa Dejjem fuq Fuq

Agħżel tieqa bin-numru jew it-titlu u agħfas Enter biex iżżommha fuq nett. Jinkludi fullscreen bla fruntieri u jirrestawra l-mira bi pressa Esc doppja fi żmien 0.6 s. Disponibbli għall-Windows u Linux X11.

## Karatteristiċi

- Agħżel bl-indiċi, it-titlu jew l-isem tal-app; Ctrl+F biex tfittex, F5 biex taġġorna, ↑/↓ biex tinnaviga, preview live
- Pin fuq nett jew aqleb għal fullscreen bla fruntieri li jkopri l-monitor fil-mira; fuq nett jinżamm kull 200 ms
- Il-preview tal-Windows 2.1 iżżid il-ħbi għal trej, tirrestawra mit-trej, timminimizza u tibgħat mal-qiegħ
- B'għażla uri jew aħbi twieqi helper; it-titli tat-twieqi u l-previews jibqgħu lokali u qatt ma jiġu ssejvjati jew imtella’

## Bidu malajr

Windows: niżżel `WindowPin.exe` jew l-installatur minn [Releases](https://github.com/ZTOLH/WindowPin/releases) u ħaddem.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompost WM meħtieġ):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Agħfas `Esc` darbtejn fi żmien 0.6 s biex tneħħi l-pinnijiet u terġa 'lura lejn il-picker; fuq il-Windows, ikklikkja bil-lemin fuq l-ikona tat-trej biex toħroġ.

## Rekwiżiti

Windows 10/11 b'.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH u fonts CJK.

## Noti

- Il-binarji u l-installatur tal-Windows mhumiex iffirmati; jivverifika SHA-256. L-ebda dħul tal-istartjar jew servizz fl-isfond ma huwa miżjud.
- Linux jappoġġja sessjonijiet X11 biss; it-twieqi indiġeni ta' Wayland ma jistgħux jiġu kkontrollati.

## Il-liċenzja u l-krediti

Ara l-avviżi tar-repożitorju; jibnu skripts u testijiet: `build-windows.ps1`, `build-linux.sh`.

---

Għal aktar dettalji, skrinshots u dokumentazzjoni sħiħa, ara l- [QREDIJA KBISA Semplifikata taċ-Ċiniż](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Għodda tal-Ħanut dejjem fuq l- Arfa

Agħżel fintera skont in-numru jew it-titolu u tiċċaqlaq Enter biex iżommha fuq l-art. Jinkludi skrin sħiħ mingħajr fruntiera u jirrestawra t-tarġett b'press doppju Esc fi żmien 0.6 sekonda. Disponibbli għal Windows u Linux X11.

## Karatteristiċi

- Agħżel skont l-indiċi, it-titolu jew isem tal-app; Ctrl+F biex tfittex, F5 biex tniġġes, ↑/↓ biex tinnaviga, preview live
- Il-punt ta' fuq jew il-bidla għal skrin sħiħ mingħajr fruntiera li jkopri l-monitor tal-mira; massimu miżmum kull 200 ms
- Windows 2.1 preview jżid-tkissir għal-tray, jirrestawra mill-tray, minimizza u tibgħat-il-qiegħ
- Jekk jogħġbok turi jew taħbi t-tieqa tal-helper; titli u preview tat-tieqa jibqgħu lokali u qatt ma jiġu salvati jew imniżżla

## Bidu malajr

Windows: tniżżel `WindowPin.exe` jew l-installazzjoni minn [Releases](https://github.com/ZTOLH/WindowPin/releases) u jħaddmuha.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH komposting WM meħtieġ):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Iċċekkja `Esc` darbtejn fi żmien 0.6 sekonda biex tinfetaħ u terġa 'lura għall- picker; fuq Windows, ikklikkja b'demek fuq l-ikona tat-tray biex tistedjel.

## Rekwiżiti

Windows 10/11 b'.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH u CJK fonts.

## Noti

- Il-binarji u l-installazzjoni tal-Windows mhumiex iffirmati; jivverifika SHA-256. L-ebda dħul ta 'l-istart jew servizz ta' sfond ma jiżdied.
- Linux jappoġġja sessjonijiet X11 biss; Windows Wayland nativi ma jistgħux jiġu kkontrollati.

## Il-liċenzja u l-krediti

Ara notifikajiet tar-repożitorju; skripts ta' bini u testijiet: `build-windows.ps1`, `build-linux.sh`.

---

Għal aktar dettalji, skrinshots u dokumentazzjoni sħiħa, ara l- [QREDIJA KBISA Semplifikata taċ-Ċiniż](../../../README.md)


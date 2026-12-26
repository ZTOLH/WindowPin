[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Værktøj til altid øverst liggende vindue

Vælg et vindue efter nummer eller titel, og tryk Enter for at holde det øverst. Inkluderer rammefri fuldskærm og gendannelse med dobbelt Esc inden for 0,6 s. Tilgængelig til Windows og Linux X11.

## Hovedfunktioner

- Vælg efter indeks, titel eller appnavn; Ctrl+F søg, F5 opdater, ↑/↓ naviger, live-forhåndsvisning
- Fastgør øverst eller skift til rammefri fuldskærm på målskærmen; øverst-status opretholdes hvert 200. ms
- Windows 2.1-forhåndsvisning tilføjer skjul til bakke, gendan fra bakke, minimer og send til bund
- Hjælpevinduer kan vises eller skjules; vinduestitler og forhåndsvisninger forbliver lokale og gemmes eller uploades aldrig

## Hurtig start

Windows: download `WindowPin.exe` eller installationspakken fra [Releases](https://github.com/ZTOLH/WindowPin/releases) og kør.
Linux x86-64 / X11 (kræver GTK 3.24, XComposite, EWMH-komponerende WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tryk `Esc` to gange inden for 0,6 s for at løsne og vende tilbage til vælgeren; på Windows højreklik på bakkeikonet for at afslutte.

## Systemkrav

Windows 10/11 med .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK-skrifttyper.

## Noter

- Windows-binærfiler og installationspakken er ikke signeret; kontroller SHA-256. Der tilføjes ingen autostart eller baggrundstjeneste.
- Linux understøtter kun X11-sessioner; indbyggede Wayland-vinduer kan ikke styres.

## Licens og kreditering

Se repositoryets meddelelser; byggeskript og test: `build-windows.ps1`, `build-linux.sh`.

---

Alle detaljer, skærmbilleder og tekniske noter finder du i [Fuld kinesisk dokumentation](../../../README.md)


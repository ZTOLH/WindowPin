[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Verktøy for alltid øverst liggende vindu

Velg et vindue etter nummer eller tittel og trykk Enter for å holde det øverst. Inneholder rammefri fullskjerm og gjenoppretting med dobbelt Esc innen 0,6 s. Tilgjengelig for Windows og Linux X11.

## Hovedfunksjoner

- Velg etter indeks, tittel eller appnavn; Ctrl+F søk, F5 oppdater, ↑/↓ naviger, live-forhåndsvisning
- Fest øverst eller bytt til rammefri fullskjerm på målskjermen; øverst-status opprettholdes hvert 200. ms
- Windows 2.1-forhåndsvisning legger til skjul til oppgavelinjen, gjenopprett derfra, minimer og send til bunnen
- Hjelpevinduer kan vises eller skjules; vinduestitler og forhåndsvisninger forblir lokale og lagres eller lastes aldri opp

## Hurtigstart

Windows: last ned `WindowPin.exe` eller installasjonspakken fra [Releases](https://github.com/ZTOLH/WindowPin/releases) og kjør.
Linux x86-64 / X11 (krever GTK 3.24, XComposite, EWMH-komponerende WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Trykk `Esc` to ganger innen 0,6 s for å løsne og gå tilbake til velgeren; på Windows høyreklikk på ikonet i oppgavelinjen for å avslutte.

## Systemkrav

Windows 10/11 med .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK-skrifttyper.

## Merknader

- Windows-binærfiler og installasjonspakken er ikke signert; kontroller SHA-256. Ingen oppstartspost eller bakgrunnstjeneste legges til.
- Linux støtter kun X11-økter; innebygde Wayland-vinduer kan ikke styres.

## Lisens og kredittering

Se repositoriets meldinger; byggeskript og tester: `build-windows.ps1`, `build-linux.sh`.

---

Alle detaljer, skjermbilder og tekniske notater finner du i [Fullstendig kinesisk dokumentasjon](../../../README.md)


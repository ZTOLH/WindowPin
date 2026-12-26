[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · **Norsk bokmål** · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Alle detaljer, skjermbilder og tekniske notater finner du i [Fullstendig kinesisk dokumentasjon](README.md)


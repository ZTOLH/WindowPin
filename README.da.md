[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · **Dansk** · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Alle detaljer, skærmbilleder og tekniske noter finder du i [Fuld kinesisk dokumentation](README.md)


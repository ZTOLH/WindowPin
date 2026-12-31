[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Mjet i dritares gjithmonë në krye

Zgjidhni një dritare sipas numrit ose titullit dhe shtypni Enter për ta mbajtur atë në krye. Përfshin ekranin e plotë pa kufij dhe rikthen objektivin me një shtypje të dyfishtë Esc brenda 0,6 s. Në dispozicion për Windows dhe Linux X11.

## Karakteristikat

- Zgjidhni sipas indeksit, titullit ose emrit të aplikacionit; Ctrl+F për të kërkuar, F5 për të rifreskuar, ↑/↓ për të naviguar, pamje paraprake e drejtpërdrejtë
- Vendosni sipër ose kaloni në ekran të plotë pa kufij që mbulon monitorin e synuar; më i larti mbahet çdo 200 ms
- Pamja paraprake e Windows 2.1 shton fshehjen në tabaka, rivendosjen nga tabaka, minimizimin dhe dërgimin në fund
- Shfaq ose fshih opsionalisht dritaret ndihmëse; Titujt e dritareve dhe pamjet paraprake qëndrojnë lokale dhe nuk ruhen apo ngarkohen kurrë

## Filloni shpejt

Windows: shkarkoni `WindowPin.exe` ose instaluesin nga [Releases](https://github.com/ZTOLH/WindowPin/releases) dhe ekzekutoni atë.
Linux x86-64 / X11 (kërkohet GTK 3.24, XComposite, EWMH që kompozon WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Shtypni `Esc` dy herë brenda 0,6 s për ta zhbllokuar dhe për t'u kthyer te zgjedhësi; në Windows, kliko me të djathtën në ikonën e tabakasë për të dalë.

## Kërkesat

Windows 10/11 me.NET Framework 4.x; Shkronjat Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dhe CJK.

## Notat

- Binarët dhe instaluesi i Windows janë të panënshkruar; verifikoni SHA-256. Nuk shtohet asnjë hyrje në fillim ose shërbim në sfond.
- Linux mbështet vetëm sesionet X11; Dritaret vendase të Wayland nuk mund të kontrollohen.

## Licenca & Kredite

Shihni njoftimet e depove; ndërtoni skriptet dhe testet: `build-windows.ps1`, `build-linux.sh`.

---

Për më shumë detaje, fotografi të ekranit dhe dokumentim të plotë, shihni [README e plotë i Shqipërisë së Shqipshme](../../../README.md)


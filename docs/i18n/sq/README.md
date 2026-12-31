[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Zgjidhni një dritare sipas numrit ose titullit dhe shtypni Enter për ta mbajtur atë në krye. përfshin ekran të plotë pa kufij dhe rivendos objektivin me një shtypje të dyfishtë Esc brenda 0.6 sekondave.

## Karakteristikat

- Zgjidhni sipas indeksit, titullit ose emrit të aplikacionit; Ctrl+F për të kërkuar, F5 për të rifreskuar, ↑/↓ për të lundruar, paraqitje live
- Pin në krye ose të kalojë në fullscreen bordless mbulon monitorin e synuar; topmost mbajtur çdo 200 ms
- Windows 2.1 preview shton fshehur-për-trojë, rivendos nga troje, minimizuar dhe dërgojnë në fund
- Opsionalisht shfaq ose fshih dritaret ndihmuese; titujt e dritareve dhe paraqitjet qëndrojnë lokale dhe kurrë nuk ruhen apo ngarkohen

## Filloni shpejt

Windows: shkarko `WindowPin.exe` ose instaluesin nga [Releases](https://github.com/ZTOLH/WindowPin/releases) dhe ekzekutoje.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH që kompozon WM kërkohet):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Shtypni `Esc` dy herë brenda 0.6 sekondave për t'u çliruar dhe të ktheheni në zgjedhës; në Windows, klikoni me të djathtë ikonën e tepsiut për të dalë.

## Kërkesat

Windows 10/11 me.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dhe CJK.

## Notat

- Windows binary dhe instaluesi janë të pa nënshkruar; verifiko SHA-256. Nuk është shtuar asnjë hyrje fillimi ose shërbim në sfond.
- Linux mbështet vetëm sesione X11; dritaret Wayland vendase nuk mund të kontrollohen.

## Licenca & Kredite

Shiko njoftimet e repozitoriumit; ndërtoni skena dhe teste: `build-windows.ps1`, `build-linux.sh`.

---

Për më shumë detaje, fotografi të ekranit dhe dokumentim të plotë, shihni [README e plotë i Shqipërisë së Shqipshme](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Gjithmonë në sipërfaqe Windows Tool

Zgjidhni një dritare sipas numrit ose titullit dhe shtypni Enter për ta mbajtur atë në krye. Përfshinë ekran të plotë pa kufij dhe rikonstrua objektivin me një shtypje të dyfishtë Esc brenda 0.6 sekondave.

## Karakteristikat

- Zgjidhni sipas indeksit, titullit ose emrit të aplikacionit; Ctrl+F për të kërkuar, F5 për t'u arrijtur, ↑/↓ për të navigjuar, paraqitje live
- Përdorni ekranin e plotë pa kufij që mbulon monitorin objektiv; maksimumi i mbajtur çdo 200 ms
- Windows 2.1 paraqitje shton fshehur në tray, rikthimi nga tray, minimizuar dhe dërgojë-në-fund
- Për opsion të shfaqet ose fshehet dritaret e ndihmës; titujt dhe paraqitjet e dritareve qëndrojnë lokale dhe nuk ruhen kurrë ose ngarkohen

## Filloni shpejt

Windows: shkarko `WindowPin.exe` ose instalatorin nga [Releases](https://github.com/ZTOLH/WindowPin/releases) dhe e drejto.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH për të kompozuar WM e kërkuar):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Shtyp `Esc` dy herë brenda 0.6 sekondave për të zhbërë dhe kthyer në piker; në Windows, klikoni me djathtën ikonë e tray-it për të dalë.

## Kërkesat

Windows 10/11 me.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH dhe CJK font.

## Notat

- Binaritë dhe instalatori i Windows janë të pafirmuar; verifiko SHA-256. Nuk shtohet asnjë hyrje fillestare ose shërbim në sfond.
- Linux mbështet vetëm sesione X11; dritaret e origjinale Wayland nuk mund të kontrollohen.

## Licenca & Kredite

Shiko njoftimet e regjistrimit; skripte të ndërtimit dhe teste: `build-windows.ps1`, `build-linux.sh`.

---

Për më shumë detaje, fotografi të ekranit dhe dokumentim të plotë, shihni [README e plotë i Shqipërisë së Shqipshme](../../../README.md)


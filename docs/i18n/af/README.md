[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Altyd-op-top venster hulpmiddel

Kies 'n venster deur nommer of titel en druk Enter om dit op die top te hou. Dit bevat grenslose volle skerm en herstel die teiken met 'n dubbele Esc-druk binne 0,6 sekondes.

## Kenmerke

- Kies volgens indeks, titel of app naam; Klik op Ctrl+F om te soek, F5 om te verfris, ↑/↓ om te navigeer, live voorskou
- Skakel op of skakel na 'n grenslose volle skerm wat die teikenmonitor dek; maksimum onderhou elke 200 ms
- Windows 2.1 voorskou voeg hide-to-tray, herstel van die bak, verminder en stuur na die onderkant
- Opsioneel wys of verberg helper vensters; venster titels en voorskou bly plaaslike en word nooit gestoor of opgelaai

## Vinnige begin

Windows: laai `WindowPin.exe` of die installering van [Releases](https://github.com/ZTOLH/WindowPin/releases) en loop dit.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH saamgestelde WM vereis):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk `Esc` twee keer binne 0,6 sekondes om te onttrek en terug na die kiesers; op Windows, regs kliek op die skinkbord ikoon om uit te gaan.

## Vereistes

Windows 10/11 met.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH en CJK lettertipes.

## Notas

- Windows binaries en installering is ongesign; verifieer SHA-256. Geen opstart inskrywing of agtergrond diens word bygevoeg.
- Linux ondersteun slegs X11 sessies; inheemse Wayland vensters kan nie beheer word nie.

## Lisensie en krediete

Sien bewaarplek kennisgewings; bou skrifte en toetse: `build-windows.ps1`, `build-linux.sh`.

---

Vir meer besonderhede, skermkiekies en volledige dokumentasie, sien die [Volledige vereenvoudigde Chinese LEES](../../../README.md)


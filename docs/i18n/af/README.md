[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Tool vir venstertjie wat altyd bo die ander is

Kies 'n venster deur nommer of titel en druk Enter om dit bo die ander te hou. Bevat grensloos volledige skerm en herstel die doelvenster met 'n dubbele Esc in 0,6 s. Beskikbaar vir Windows en Linux X11.

## Kenmerke

- Kies deur indeks, titel of toepassing naam; Ctrl+F om te soek, F5 om op te fris, ↑/↓ om te navigeer, leef voorbeeld
- Pin bo die ander of skakel oor na grensloos volledige skerm wat die doelmonitor oorkom; die bo-voorstelling word elke 200 ms behou
- Windows 2.1 voorbeeld voeg versteek-in-tray, herstel uit tray, minimum en stuur-na-onder toe by
- Optioneel wys of versteek hulpvensters; venster titels en voorbeelde bly plaaslik en word nooit opgeslaan of opgevoer nie

## Vinnige begin

Windows: laai `WindowPin.exe` of die instellingsprogram af van [Releases](https://github.com/ZTOLH/WindowPin/releases) en voer dit uit.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM vereist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Druk `Esc` twee keer in 0,6 s om te onpin en terug na die keusevenster te keer; op Windows, kliek regs op die tray-ikon om te verlaat.

## Vereistes

Windows 10/11 met.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK-letters

## Notas

- Windows binaries en instellers is ongeskryf; bevestig SHA-256. Geen opstartinvoer of agtergronddiens is bygevoeg nie.
- Linux ondersteun slegs X11 sessies; native Wayland vensters kan nie gestuur word nie.

## Lisensie en krediete

Sien repository-notities; bou skripte en toets: `build-windows.ps1`, `build-linux.sh`.

---

Vir meer besonderhede, skermkiekies en volledige dokumentasie, sien die [Volledige vereenvoudigde Chinese LEES](../../../README.md)


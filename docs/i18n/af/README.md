[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Altyd-aan-bo-vensternutsding

Kies 'n venster volgens nommer of titel en druk Enter om dit bo te hou. Sluit randlose volskerm in en herstel die teiken met 'n dubbele Esc-druk binne 0,6 s. Beskikbaar vir Windows en Linux X11.

## Kenmerke

- Kies volgens indeks, titel of programnaam; Ctrl+F om te soek, F5 om te verfris, ↑/↓ om te navigeer, regstreekse voorskou
- Speld bo-op of skakel oor na randlose volskerm wat die teikenmonitor dek; top onderhou elke 200 ms
- Windows 2.1-voorskou voeg versteek-tot-laai by, herstel vanaf skinkbord, minimaliseer en stuur-na-onder
- Opsioneel wys of versteek helper vensters; venstertitels en voorskoue bly plaaslik en word nooit gestoor of opgelaai nie

## Vinnige begin

Windows: laai `WindowPin.exe` of die installeerder af vanaf [Vrystellings](https://github.com/ZTOLH/WindowPin/releases) en voer dit uit.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH-samestelling WM vereis):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk `Esc` twee keer binne 0,6 s om los te pen en terug te keer na die kieser; op Windows, regskliek die skinkbordikoon om af te sluit.

## Vereistes

Windows 10/11 met.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK lettertipes.

## Notas

- Windows-binêre lêers en installeerder is ongeteken; verifieer SHA-256. Geen opstartinskrywing of agtergronddiens word bygevoeg nie.
- Linux ondersteun slegs X11-sessies; inheemse Wayland-vensters kan nie beheer word nie.

## Lisensie en krediete

Sien bewaarplekkennisgewings; bou skrifte en toetse: `build-windows.ps1`, `build-linux.sh`.

---

Vir meer besonderhede, skermkiekies en volledige dokumentasie, sien die [Volledige vereenvoudigde Chinese LEES](../../../README.md)


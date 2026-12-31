[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Altyd-op-bo venster gereedskap

Kies 'n venster volgens nommer of titel en druk Enter om dit bo-op te hou. Sluit grenslose volskerm in en herstel die teiken met 'n dubbele Esc-druk binne 0.6 s. Beskikbaar vir Windows en Linux X11.

## Kenmerke

- Kies volgens indeks, titel of app naam; Ctrl+F om te soek, F5 om te verfris, ↑/↓ om te navigeer, live voorskou
- Pin op die top of oorskakel na grenslose volle skerm wat die teiken monitor; topmost gehandhaaf elke 200 ms
- Windows 2.1 voorskou voeg verberg-tot-bakkie, herstel van bakkie, verminder en stuur na onder
- Opsioneel wys of verberg helper vensters; venster titels en voorskoue bly plaaslik en word nooit gestoor of opgelaai

## Vinnige begin

Windows: laai `WindowPin.exe` of die installeerder van [Releases] ((https://github.com/ZTOLH/WindowPin/releases) af en hardloop dit.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH wat WM saamstel is nodig):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk `Esc` twee keer binne 0.6 s om te ontkoppel en terug te keer na die plukker; op Windows, klik regs op die skinkbord-ikoon om uit te gaan.

## Vereistes

Windows 10/11 met.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK lettertipes.

## Notas

- Windows binaries en installeerder is nie onderteken nie; verifieer SHA-256. Geen opstart inskrywing of agtergrond diens bygevoeg.
- Linux ondersteun slegs X11 sessies; native Wayland vensters kan nie beheer word nie.

## Lisensie en krediete

Sien bewaarplek kennisgewings; bou skrifte en toetse: `build-windows.ps1`, `build-linux.sh`.

---

Vir meer besonderhede, skermkiekies en volledige dokumentasie, sien die [Volledige vereenvoudigde Chinese LEES](../../../README.md)


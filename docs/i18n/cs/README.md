[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Nástroj pro udržení okna v popředí

Vyberte okno podle čísla nebo názvu a stiskněte Enter, aby zůstalo v popředí. Obsahuje bezokrajové zobrazení na celou obrazovku a obnovení dvojím stisknutím Esc do 0,6 s. Dostupné pro Windows a Linux X11.

## Hlavní funkce

- Výběr podle indexu, názvu nebo aplikace; Ctrl+F hledání, F5 obnovení, ↑/↓ navigace, živý náhled
- Připnutí do popředí nebo přepnutí na bezokrajovou celou obrazovku cílového monitoru; stav nejvyššího okna udržován každých 200 ms
- Náhled verze Windows 2.1 přidává skrytí do lišty, obnovení z lišty, minimalizaci a odeslání do pozadí
- Pomocná okna lze zobrazit nebo skrýt; názvy a náhledy oken zůstávají lokální a nikdy se neukládají ani nenahrávají

## Rychlý start

Windows: stáhněte `WindowPin.exe` nebo instalační balíček z [Releases](https://github.com/ZTOLH/WindowPin/releases) a spusťte.
Linux x86-64 / X11 (vyžadováno GTK 3.24, XComposite, WM s kompozicí EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dvakrát stiskněte `Esc` do 0,6 s pro odepnutí a návrat k výběru; ve Windows ukončíte kliknutím pravým tlačítkem na ikonu v liště.

## Systémové požadavky

Windows 10/11 s .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a fonty CJK.

## Poznámky

- Binární soubory a instalační balíček pro Windows nejsou podepsané; ověřte SHA-256. Nepřidává se položka po spuštění ani služba na pozadí.
- Linux podporuje pouze relace X11; nativní okna Wayland nelze ovládat.

## Licence a poděkování

Viz informace v repozitáři; skripty sestavení a testy: `build-windows.ps1`, `build-linux.sh`.

---

Podrobnosti, snímky obrazovky a technické poznámky najdete v [Úplná čínská dokumentace](../../../README.md)


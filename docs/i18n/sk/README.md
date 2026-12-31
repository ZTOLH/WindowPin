[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Nástroj na udržanie okna v horizontálnej pozícii

Vyberte okno podľa čísla alebo názvu a stlačte Enter, aby sa základné okno udržalo v horizontálnej pozícii. Zahrňuje bezhraničný plný režim a obnovuje cieľové okno po dvoch stlačeniach Esc vo 0,6 sekundách. Dostupné pre Windows a Linux X11.

## Vytváranie

- Vyberajte podľa indexu, názvu alebo názvu aplikácie; Ctrl+F na vyhľadávanie, F5 na obnovenie, ↑/↓ na navigáciu, živá predstava
- Udržanie v horizontálnej pozícii alebo prechod do bezhraničného plného režimu, ktorý pokryva cieľový monitor; pozícia v horizontálnej pozícii je udržiavajúca každých 200 ms
- Verzia Windows 2.1 pridáva schopnosť skryť do látok, obnoviť z látok, minimalizovať a odoslať na spodný riadok
- Voliteľne zobrazovať alebo skryť pomocné okno; názvy okien a predstavy zostávajú lokálne a nikdy nie sú uložené alebo odoslané

## Rýchly začiatok

Windows: stiahnite `WindowPin.exe` alebo inštalátor z [Releases](https://github.com/ZTOLH/WindowPin/releases) a spustite ho.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM vyžadované):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Stlačte `Esc` dvakrát v dobe do 0,6 sekundy na odstránenie základného okna a vrátenie k výberu; na Windowse kliknite pravým tlačidlom na ikonu v látke pre ukončenie.

## Požiadavky

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a CJK písma

## Poznámky

- Windows bináre a instalátor sú neznačené; overte SHA-256. Nie je pridané žiadne spustenie ani pozadový služba.
- Linux podporuje len X11 sessiony; natívne Wayland okná sa nemôžu ovládať.

## Licencia a kreditné prostriedky

Pozrite si upozornenia v repozitári; skripty pre zostavenie a testy: `build-windows.ps1`, `build-linux.sh`.

---

Ďalšie podrobnosti, screenshoty a úplná dokumentácia nájdete v [Úplné zjednodušené čínske čítačky](../../../README.md)


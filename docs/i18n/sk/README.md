[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Vždy na vrcholu nástroj pre okno

Vyberte okno podľa čísla alebo názvu a stlačte Enter, aby ste ho udrželi na vrchole. Zahŕňa bezhraničný plný obrazovka a obnovuje cieľ dvojitým tlačením Esc v priebehu 0,6 sekundy.

## Vytváranie

- Vyberte podľa indexu, názvu alebo názvu aplikácie; kliknite na tlačidlo F+F na vyhľadávanie, F5 na obnovenie, ↑/↓ na navigáciu, prezeranie v živom režime
- Vypniť alebo prepnúť na bezhraničný plný obrazovka, ktorý pokrýva cieľový monitor; maximálne udržiavať každé 200 ms
- Preview systému Windows 2.1 pridá skrytý na zásobník, obnoví z zásobníka, minimalizuje a pošle do spodnej časti
- Možné zobrazenie alebo skrytie okna pomocníka; názvy a predbežné prehliadky okna zostávajú miestne a nikdy sa neukladajú ani nevkladajú

## Rýchly začiatok

Windows: stiahnite `WindowPin.exe` alebo inštalátor z [Releases](https://github.com/ZTOLH/WindowPin/releases) a spustite ho.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompostovanie WM požadované):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Na tlačidlo `Esc` tlačte dvakrát v priebehu 0,6 sekundy, aby ste sa odstavili a vrátili do vyberateľa; na Windows kliknite pravým kliknutím na ikonu zásobníka na opustenie.

## Požiadavky

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a CJK fonty.

## Poznámky

- Binárne systémy Windows a inštalátory nie sú podpísané; overte SHA-256.
- Linux podporuje len X11 sezóny; native Wayland okná nemožno ovládať.

## Licencia a kreditné prostriedky

Pozri oznámenie o repuzore; textové skripty a testy: `build-windows.ps1`, `build-linux.sh`.

---

Ďalšie podrobnosti, screenshoty a úplná dokumentácia nájdete v [Úplné zjednodušené čínske čítačky](../../../README.md)


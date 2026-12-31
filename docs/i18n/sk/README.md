[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Vždy na vrchu nástroj pre okná

Vyberte okno podľa čísla alebo názvu a stlačte kláves Enter, aby bolo na vrchu. Obsahuje bezhraničný plný displej a obnovuje cieľ dvojitým stlačením Esc do 0,6 s. Dostupné pre Windows a Linux X11.

## Vytváranie

- Vyberte podľa indexu, titulu alebo názvu aplikácie; Ctrl+F pre vyhľadávanie, F5 na obnovenie, ↑/↓ na navigáciu, živý náhled
- Pin na vrchole alebo prejsť na bezhraničné plný displej pokrývajúci cieľový monitor; topmost udržiavaný každých 200 ms
- Windows 2.1 preview pridáva skrytie do zásobníka, obnovenie z zásobníka a minimalizuje a posiela na dno
- Zobraziť alebo skryť pomocné okná; názvy a náhľady okien zostávajú lokálne a nie sú uložené ani nahrané

## Rýchly začiatok

Windows: stiahnite `WindowPin.exe` alebo inštalátor z [Releases] ((https://github.com/ZTOLH/WindowPin/releases) a spustite ho.
Linux x86-64 / X11 (vyžaduje sa GTK 3.24, XComposite, EWMH kompostovanie WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Stlačte `Esc` dvakrát v priebehu 0,6 s, aby ste ho odšpendlili a vrátili sa k vyberateľovi; v systéme Windows kliknite pravým tlačidlom myši na ikonu zásobníka, aby ste vystúpili.

## Požiadavky

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a CJK fonty.

## Poznámky

- Windows binárne súbory a inštalátor nie sú podpísané; overte SHA-256.
- Linux podporuje iba X11 relácie; natívne okná Wayland sa nedajú ovládať.

## Licencia a kreditné prostriedky

Pozri poznámky k repozitóriu; skrípty a testy: `build-windows.ps1`, `build-linux.sh`.

---

Ďalšie podrobnosti, screenshoty a úplná dokumentácia nájdete v [Úplné zjednodušené čínske čítačky](../../../README.md)


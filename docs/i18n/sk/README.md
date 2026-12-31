[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Nástroj okna vždy navrchu

Vyberte okno podľa čísla alebo názvu a stlačením klávesu Enter ho ponechajte navrchu. Zahŕňa celú obrazovku bez okrajov a obnoví cieľ dvojitým stlačením Esc do 0,6 s. K dispozícii pre Windows a Linux X11.

## Vytváranie

- Vyberte podľa indexu, názvu alebo názvu aplikácie; Ctrl+F na vyhľadávanie, F5 na obnovenie, ↑/↓ na navigáciu, živý náhľad
- Pripnite na vrch alebo prepnite na bezokrajovú celú obrazovku, ktorá pokrýva cieľový monitor; najvyššia udržiavaná každých 200 ms
- Ukážka systému Windows 2.1 pridáva možnosť skryť do zásobníka, obnoviť zo zásobníka, minimalizovať a odoslať nadol
- Voliteľne zobraziť alebo skryť pomocné okná; názvy okien a náhľady zostávajú lokálne a nikdy sa neukladajú ani neodovzdávajú

## Rýchly začiatok

Windows: stiahnite si `WindowPin.exe` alebo inštalačný program z [Releases] (https://github.com/ZTOLH/WindowPin/releases) a spustite ho.
Linux x86-64 / X11 (vyžaduje sa GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Stlačte tlačidlo `Esc` dvakrát v priebehu 0,6 s, čím sa odopne a vrátite sa do zberača; v systéme Windows kliknite pravým tlačidlom myši na ikonu na paneli úloh, čím ukončíte program.

## Požiadavky

Windows 10/11 s rozhraním.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, písma X11/XComposite/EWMH a CJK.

## Poznámky

- Binárne súbory Windows a inštalačný program sú nepodpísané; overiť SHA-256. Nie je pridaná žiadna položka pri spustení ani služba na pozadí.
- Linux podporuje iba relácie X11; natívne okná Wayland nemožno ovládať.

## Licencia a kreditné prostriedky

Pozri oznámenia o úložisku; zostavovacie skripty a testy: `build-windows.ps1`, `build-linux.sh`.

---

Ďalšie podrobnosti, screenshoty a úplná dokumentácia nájdete v [Úplné zjednodušené čínske čítačky](../../../README.md)


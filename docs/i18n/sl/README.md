[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — orodje za okno, ki vedno ostane na vrhu

Izberite okno po številki ali naslovu in pritisnite Enter, da ga ohranite na vrhu. Vključuje mejo brez mej in vrnemo ciljno okno z dvojnim Esc v 0,6 sekundi. Razočen za Windows in Linux X11.

## Značilnosti

- Izberite po indeksu, naslovu ali imenu aplikacije; Ctrl+F za iskanje, F5 za ponovno nalaganje, ↑/↓ za navigacijo, živ postopak predvajanja
- Poveži na vrhu ali preklopi v mejo brez mej, ki pokrije ciljno monitorje; največja vrhna pozicija se ohranja vsakih 200 ms
- Predlog Windows 2.1 dodaja skrivanje v traku, ponovno izbrisan iz traka, zmanjšanje in pošiljanje na spodnji del
- Opcionalno prikazuj ali skriži pomožna okna; naslove in predvajanja oknov ostanejo lokalna in nikoli ne shranjujejo ali ne prenašajo

## Hitro začetek

Windows: prejmite `WindowPin.exe` ali namestnik iz [Izvornih izdaj](https://github.com/ZTOLH/WindowPin/releases) in ga izvedite.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozitni WM potrebno):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Pritisnite `Esc` dva krat v 0,6 sekundi za odstranitev povezave in vračanje v izbrano; na Windowsu desno kliknite ikono v traku za izhod.

## Zahteve

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH in CJK fonti

## Opombe

- Windows binarji in namestilo niso podpisan; preverite SHA-256. Ni določenega vnosnega elementa ali ozadnjega storitve.
- Linux podpira le X11 sesije; naravne Wayland okna ne morejo biti upravljanj.

## Licenca in krediti

Oglejte se opombe v repozitoriju; skripte za konstrukcijo in teste: `build-windows.ps1`, `build-linux.sh`.

---

Za več podrobnosti, zaslone in celotno dokumentacijo glejte [Celotna preprosta kitajska README](../../../README.md)


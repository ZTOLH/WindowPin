[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — orodje za okna vedno na vrhu

Izberite okno po številki ali naslovu in pritisnite Enter, da ostane na vrhu. Vključuje celozaslonski način brez robov in obnovi cilj z dvojnim pritiskom Esc v 0,6 s. Na voljo za Windows in Linux X11.

## Značilnosti

- Izberite po indeksu, naslovu ali imenu aplikacije; Ctrl+F za iskanje, F5 za osvežitev, ↑/↓ za navigacijo, predogled v živo
- Pripnite na vrh ali preklopite na celozaslonski način brez robov, ki pokriva ciljni monitor; najvišja vzdržuje vsakih 200 ms
- Predogled sistema Windows 2.1 doda skrij v pladenj, obnovi iz pladnja, pomanjšaj in pošlji na dno
- Izbirno prikaži ali skrij pomožna okna; naslovi oken in predogledi ostanejo lokalni in se nikoli ne shranijo ali naložijo

## Hitro začetek

Windows: prenesite `WindowPin.exe` ali namestitveni program iz [Izdaje](https://github.com/ZTOLH/WindowPin/releases) in ga zaženite.
Linux x86-64 / X11 (GTK 3.24, XComposite, zahtevan WM za sestavljanje EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dvakrat v 0,6 s, da odpnete in se vrnete v izbirnik; v sistemu Windows z desno miškino tipko kliknite ikono v pladnju za izhod.

## Zahteve

Windows 10/11 z.NET Framework 4.x; Pisave Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH in CJK.

## Opombe

- Binarne datoteke sistema Windows in namestitveni program so nepodpisani; preverite SHA-256. Dodan ni noben zagonski vnos ali storitev v ozadju.
- Linux podpira samo seje X11; domačih oken Wayland ni mogoče nadzorovati.

## Licenca in krediti

Oglejte si obvestila o repozitoriju; graditi skripte in teste: `build-windows.ps1`, `build-linux.sh`.

---

Za več podrobnosti, zaslone in celotno dokumentacijo glejte [Celotna preprosta kitajska README](../../../README.md)


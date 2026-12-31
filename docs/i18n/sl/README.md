[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Vedno na vrhu orodje za okna

Izberite okno po številki ali naslovu in pritisnite tipko Enter, da ga obdržite na vrhu.

## Značilnosti

- Izberite po indeksu, naslovu ali imenu aplikacije; Ctrl+F za iskanje, F5 za osveževanje, ↑/↓ za krmarjenje, predogled v živo
- Pin na vrhu ali preklopite na brezmejni polni zaslon, ki pokriva ciljni monitor; topmost ohranja vsakih 200 ms
- Windows 2.1 predogled dodaja skriti v pladnju, obnovite iz pladnja, zmanjšajte in pošljite na dno
- Opcijsko prikazati ali skriti pomožna okna; naslovi oken in predogledi ostanejo lokalni in se nikoli ne shranijo ali naložijo

## Hitro začetek

Windows: prenesite `WindowPin.exe` ali namestitveni program iz [Releases] ((https://github.com/ZTOLH/WindowPin/releases) in ga zaženite.
Linux x86-64 / X11 (zahtevan GTK 3.24, XComposite, EWMH za sestavljanje WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dvakrat v roku 0,6 sekunde, da se odklopite in vrnete na izbirnik; v sistemu Windows desno kliknite ikono pladnja za izhod.

## Zahteve

Windows 10/11 z.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH in CJK pisave.

## Opombe

- Windowsovi binarni zapisi in namestitveni program niso podpisani; preverite SHA-256.
- Linux podpira le X11 seje; native Wayland okna ni mogoče nadzorovati.

## Licenca in krediti

Glej obvestila o repozitoriju; sestavni skripti in testi: `build-windows.ps1`, `build-linux.sh`.

---

Za več podrobnosti, zaslone in celotno dokumentacijo glejte [Celotna preprosta kitajska README](../../../README.md)


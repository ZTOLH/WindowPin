[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ orodje za okno vedno na vrhu

Izberite okno po številki ali naslovu in pritisnite Enter, da ga boste ohranjali na vrhu.

## Značilnosti

- Izberite po indeksu, naslovu ali imenu aplikacije; kliknite na F+F za iskanje, F5 za osvežitev, ↑/↓ za navigacijo, predvajanje v živo
- Vključite v vrh ali prepustite na brezobmečni polni zaslon, ki pokriva ciljni monitor; največ vzdrževanje vsakih 200 ms
- Preveritev sistema Windows 2.1 doda skrivanje na posodo, obnovitev iz posode, zmanjšanje in pošiljanje na dno
- Izbira ali skrivanje oken pomagača; naslovi oken in predogled sta vedno lokalni in se nikoli ne shranijo ali preneseta

## Hitro začetek

Windows: prenesite `WindowPin.exe` ali namestnik iz [Releases](https://github.com/ZTOLH/WindowPin/releases) in ga zagnite.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH komponiranje WM potrebno):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` dvakrat pritisnite v 0,6 sekunde, da se odklonite in vrnete na izbralnik; v Windowsu pa desno kliknite ikono posode za izstop.

## Zahteve

Windows 10/11 z.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH in CJK črke.

## Opombe

- Za Windows binarne in namestnik je ne podpisana; preverite SHA-256.
- Linux podpira samo X11 zasedanja; domača Wayland okna ni mogoče nadzorovati.

## Licenca in krediti

Glej obvestila v skladišču; gradivni skripti in teste: `build-windows.ps1`, `build-linux.sh`.

---

Za več podrobnosti, zaslone in celotno dokumentacijo glejte [Celotna preprosta kitajska README](../../../README.md)


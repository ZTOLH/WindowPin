[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Funa enjuyi ng'ogoberera ennamba oba omutwe n'okukuba Enter okugireka ku ntikko.

## Ebintu

- Londa ku index, omutwe oba erinnya ly'ekikopo; Ctrl+F okunoonya, F5 okuzza obuggya, ↑/↓ okukyala, preview live
- Pini ku ntikko oba okukyusa ku kikopo ekirimu ebitundu byonna eby'okuzannya ebifaanana nga kizingiramu ekifaananyi; ekisinga okuzibikka buli 200 ms
- Windows 2.1 preview adds hide-to-tray, restore from tray, minimize and send-to-bottom
- Okugeza, geza oba weekweka enjuba z'omuyambi; emizingo n'ebisooka ku mpapula bikyaliwo era tebirikuumizibwa

## Okutandika Amangu

Windows: Download `WindowPin.exe` oba installer okuva [Releases](https://github.com/ZTOLH/WindowPin/releases) era ogizimbye.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH okuteeka WM ku kyetaagisa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Bw'oba oyima `Esc` emirundi ebiri mu s. 0,6 okuggyawo n'okudda ku kivvulu; ku Windows, kkiriza ku ddyo ku kikonde kya tray ogende.

## Ebisaanyizo

Windows 10/11 nga.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ne CJK fonts.

## Ebimu ku byo

- Windows binaries ne installer tebirina musingi; gezaako SHA-256. Tewaabaddewo kuyingira oba obuweereza bwa background.
- Linux ekwatagana ne X11 sessions zokka; windows ez'omu Wayland tezisobola kulagibwa.

## License & Credits

Laba ebiwandiiko ebikubibwa; bba essimu n'ebikemo: `build-windows.ps1`, `build-linux.sh`.

---

Okumanya ebisingawo, ebifaananyi by'ekizikiza n'ebitabo byonna, laba [ENKULU EY'OBUCHINJA Obwanguyiddwa](../../../README.md)


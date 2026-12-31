[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool (Sedirisiwa sa go Tsaya Fensetere ka Dinako Tsotlhe)

Tlhopha fensetere ka nomoro kgotsa setlhogo o bo o tobetsa Enter go e boloka kwa godimo. E akaretsa setshwantsho se se tletseng sa disekeretara mme e busetsa kwa mokgeleng ka go tobetsa Esc gabedi mo metsotswaneng e le 0.6. E teng mo Windows le Linux X11.

## Dikarolo

- Tlhopha ka index, title kgotsa app name; Ctrl+F go batla, F5 go refresh, ↑/↓ go tsamaya, live preview
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost e tsholwa ka 200 ms nngwe le nngwe
- Windows 2.1 preview e tsenya go fitlha-go-tray, busetsa go tswa go tray, fokotsa le go romela kwa tlase
- O ka kgona go bontsha kgotsa go fitlha difensetere tsa thuso; ditlhogo tsa difensetere le diponelopele di nna mo lefelong la gago mme ga di ke di bolokwa kana go tsenngwa

## Simolola ka Bonako

Windows: downloader `WindowPin.exe` kgotsa installer go tswa [Releases](https://github.com/ZTOLH/WindowPin/releases) mme o e dirise.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH e kopanyeletsa WM e a tlhokega):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tobetsa `Esc` gabedi mo metsotswaneng e le 0.6 go tlosa pin mme o boele kwa selekaneng; mo Windows, tobetsa letshwao la tray ka fa mojeng gore o tswe.

## Ditlhokego

Windows 10/11 ka.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH le CJK difonti.

## Dintlha

- Dibainari tsa Windows le motlhatlhobi ga di saeniwe; netefatsa SHA-256. Ga go na tswalo ya tshimologo kgotsa tirelo ya kwa morago e e okeditsweng.
- Linux e tshegetsa X11 sessions fela; difenstere tsa Wayland tse di tlholegileng ga di ka ke tsa laolwa.

## Laesense & Dikadimo

Bona dikitsiso tsa polokelo; go aga dikwalo le diteko: `build-windows.ps1`, `build-linux.sh`.

---

Go bona dintlha tse di oketsegileng, ditshwantsho tsa sekirini le ditokomane tsotlhe, bona [KGAOLO YA BOITHUTLHOGANYO YA Se-China e e Tletseng](../../../README.md)


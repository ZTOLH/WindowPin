[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool (Sedirisiwa sa go Kwala Fensetere ka Dinako Tsotlhe)

Tlhopha fensetere ka nomoro kgotsa setlhogo o bo o tobetsa Enter go e tshola kwa godimo. E na le setshwantsho se se feletseng sa sekirini se se senang melelwane mme e busetsa selo se o batlang go se bona ka go tobetsa Esc gabedi mo metsotswaneng e le 0.6. E teng mo Windows le Linux X11.

## Dikarolo

- Tlhopha go ya ka index, setlhogo kgotsa leina la app; Ctrl+F go batla, F5 go ntšhwafatsa, ↑/↓ go tsamaya, ponelopele e e tshelang
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms (Kgokagantswe mo godimo ga sekirini se se feletseng)
- Windows 2.1 preview e tsenya go fitlha-go-tray, busetsa go tswa go tray, fokotsa le go romela kwa tlase
- Go bontsha kgotsa go fitlha difensetere tsa mothusi ka boikgethelo; ditlhogo tsa difensetere le di-preview di nna mo lefelong la gago mme ga di ke di bolokiwa kana go tsenngwa

## Simolola ka Bonako

Windows: downloader `WindowPin.exe` or the installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) mme o e tsamaise.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH e kopanyeletsa WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tobetsa `Esc` gabedi mo metsotswaneng e le 0.6 go tlosa pin mme o boele kwa selekaneng; mo Windows, tobetsa letshwao la tray ka fa mojeng go tswa.

## Ditlhokego

Windows 10/11 ka.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH le CJK difonto.

## Dintlha

- Windows binaries le installer di unsigned; verify SHA-256. Ga go na entry ya go simolola kgotsa background service e e okeditsweng.
- Linux e tshegetsa dikopano tsa X11 fela; difensetere tse di tlholegileng tsa Wayland ga di ka ke tsa laolwa.

## Laesense & Dikadimo

Bona dikitsiso tsa bobolokelo; go aga dikaelo le diteko: `build-windows.ps1`, `build-linux.sh`.

---

Go bona dintlha tse di oketsegileng, ditshwantsho tsa sekirini le ditokomane tsotlhe, bona [KGAOLO YA BOITHUTLHOGANYO YA Se-China e e Tletseng](../../../README.md)


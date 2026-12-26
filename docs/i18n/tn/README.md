[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Sesebelisoa sa Windows se se Tshwaraganang ka Metlha

Tlhopha fensetere ka nomoro kgotsa setlhogo mme o tobetse Enter go e boloka kwa godimo. E akaretsa sefatlhego se se tletseng se se senang melelwane mme e busetsa sekgala sa yone ka go tobetsa Esc gabedi mo metsotsong e le 0.6.

## Dikarolo

- Tlhopha ka fa tlase ga index, setlhogo kgotsa leina la app; Ctrl+F go batla, F5 go ntšhafatsa, ↑/↓ go tsamaya, ponelopele e e tshelang
- Go tsenya mo godimo ga yone kgotsa go fetogela kwa sefatlhegong sa polanete e e tletseng se se nang melelwane se se sireletsang sedirisiwa sa go lebelela; se se ka fa godimo se tla bolokiwang gangwe le gape ka 200 ms
- Windows 2.1 preview e oketsa go fitlha mo tray, go busetsa kwa morago go tswa mo tray le go fokotsa le go romela kwa tlase
- O ka tlhopha go bontsha kgotsa go fitlha difensetere tsa mothusi; ditlhogo tsa fensetere le di-preview di nna mo lefelong la tsone mme ga di ke di bolokwa kana go tsenngwa

## Simolola ka Bonako

Windows: itseele `WindowPin.exe` kgotsa installer go tswa mo [Releases](https://github.com/ZTOLH/WindowPin/releases) mme o e tsamaise.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH e e kopanyang WM e a tlhokega):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tlanya `Esc` gabedi mo lobakeng lwa metsotsoana e le 0,6 go ntsha pin mme o boele kwa setsheng sa go tsaya; mo Windows, tobetsa ka fa mojeng wa letshwao la tray gore o tswe.

## Ditlhokego

Windows 10/11 e na le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH le difonti tsa CJK.

## Dintlha

- Di-binary tsa Windows le installer ga di saenisiwe; netefatsa SHA-256. Ga go tsenngwe sepe kgotsa tirelo ya sethala.
- Linux e tshehetsa di-X11 sessions fela; difensetere tsa Wayland ga di kgone go laolwa.

## Laesense & Dikadimo

Bona ditsebiso tsa polokelo; dikwalo le diteko tsa go aga: `build-windows.ps1`, `build-linux.sh`.

---

Go bona dintlha tse di oketsegileng, ditshwantsho tsa sekirini le ditokomane tsotlhe, bona [KGAOLO YA BOITHUTLHOGANYO YA Se-China e e Tletseng](../../../README.md)


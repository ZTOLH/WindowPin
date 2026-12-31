[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Verk fyrir að hafa vinnu á hæði

Veldu vinnu á tölu eða titil og trykkja Enter til að hafa það á hæði. Hefur borderless full screen og reiknar til baka með tvö Esc á 0.6 sekundum. Tilgngar fyrir Windows og Linux X11.

## Líkleikar

- Veldu á viðskipti, titil eða nafn á vinnu; Ctrl+F til leit, F5 til uppfyllingar, ↑/↓ til reikningar, líkamsviða
- Hafa á hæði eða skifta í borderless full screen sem fylgir á vinnunni; hæði var hafið hver 200 ms
- Windows 2.1 preview er hafði skjúða í træ, reikna úr træ, minnka og senda til enda
- Hætta eða veldu hjálparvinnu; titlir og viðskipti birta á lok og eru ekki vistaðar eða sendar

## Hraða byrjun

Windows: hlaða `WindowPin.exe` eða installer frá [Releases](https://github.com/ZTOLH/WindowPin/releases) og keyra það.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM verkefni):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Trykkja `Esc` tvö einu á 0.6 sekundum til að hafa vinnu til baka og keyra til vinnu; á Windows, trykkja hægt að hafa træs í stöðu til að hafa

## Þörf

Windows 10/11 með.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK fonts.

## Viðskiptablaði

- Windows binar og installer eru ósýnt; gera athugasemja á SHA-256. Engin startup-íslögg eða háttvæður tækifæri er bæði bæði.
- Linux stýrir aðeins X11-sesjónum; native Wayland-vinnslur geta ekki verið styrkt.

## Leyfingar og lán

Sjá upplýsingar um ákveðna skilaboð; byggingarrit og prúf: `build-windows.ps1`, `build-linux.sh`.

---

Til að fá nánari upplýsingar, skjáskot og fullri heimildir sjá [Fullur einfaldur kínverski README](../../../README.md)


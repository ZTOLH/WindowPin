[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Fitam-baovany ny fahatongavana

Famaranana ny fahatongavana amin'ny nandritra ao anatin'ny vondrona sy ny fahatongavana ary hafa ny fahatongavana amin'ny vondrona, ary mampiditra ny fahatongavana noho ny vondrona amin'ny 0.6 s. Nandritra amin'ny Windows sy Linux X11.

## Endri-javatra

- Famaranana amin'ny nandritra, ny fahatongavana sy ny maha-izay; Ctrl+F ny fahalalam-baovany, F5 ny fahalalam-baovany, ↑/↓ ny fahalalam-baovany, ny fahalalam-baovany amin'ny vondrona
- Famaranana amin'ny vondrona sy mampiditra ny fahatongavana amin'ny vondrona; ny vondrona noho amin'ny 200 ms
- Nandritra 2.1 dia nandritra ny fahalalam-baovany, ny fahalalam-baovany sy ny fahalalam-baovany amin'ny vondrona, ny fahalalam-baovany sy ny fahalalam-baovany amin'ny vondrona
- Famaranana amin'ny vondrona sy ny fahalalam-baovany; ny fahatongavana sy ny fahalalam-baovany noho amin'ny vondrona ary dia nandritra amin'ny vondrona sy ny fahalalam-baovany

## Manomboka haingana

Windows: tao `WindowPin.exe` sy ny fahalalam-baovany amin'ny [Releases](https://github.com/ZTOLH/WindowPin/releases) ary hafa ny fahalalam-baovany.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM nandritra):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Famaranana ny vondrona amin'ny 0.6 s ny fahalalam-baovany ary hafa ny fahalalam-baovany amin'ny vondrona; amin'ny Windows, fahalalam-baovany ny vondrona amin'ny fahalalam-baovany.

## Fepetra takiana

Windows 10/11 nandritra.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH sy ny fonto CJK.

## Fanamarihana

- Binairina sy installer indrindra ny Windows; fahana ny SHA-256. Tsy misy maha-ny olona sy maha-ny fahatongavana amin’ny vondrona.
- Ny Linux dia tsy mampiditra ny X11; ny vondrona Wayland dia tsy mampiditra ny vondrona.

## Fahazoan-dàlana sy trosa

Famaranana ny fahalalana ny repository; ny fahalalana sy ny fahatongavana: `build-windows.ps1`, `build-linux.sh`.

---

Raha mila tsipiriany bebe kokoa, sary sy antontan-taratasy feno dia jereo ny [Famakiana feno amin'ny teny sinoa tsotra](../../../README.md)


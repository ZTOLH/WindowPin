[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Fitaovana varavarankely eo an-tampony foana

Mifidiana varavarankely amin'ny alalan'ny isa na ny lohateny ary tsindrio Enter mba hitandrina azy eo an-tampony.

## Endri-javatra

- Safidio amin'ny alàlan'ny index, lohateny na anaran'ny fampiharana; Ctrl+F hikarohana, F5 hanavao, ↑/↓ hivezivezy, fijerena mivantana
- Pin eo an-tampony na mifamadika amin'ny tsy misy sisiny efijery feno manarona ny tanjona mpanara-maso; topmost foana isaky ny 200 ms
- Windows 2.1 preview dia manampy ny manafina-to-tray, mamerina avy amin'ny lovia, manamaivana ary mandefa any ambany
- Asehoy na afeno ny varavarankely mpanampy; mijanona eo an-toerana ny lohatenin'ny varavarankelo sy ny fijerena mialoha ary tsy voatahiry na nakarina mihitsy

## Manomboka haingana

Windows: misintona ny `WindowPin.exe` na ny installer avy amin'ny [Releases](https://github.com/ZTOLH/WindowPin/releases) ary mihazakazaha.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH mitaky ny fanoratana WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tsindrio indroa ny `Esc` ao anatin'ny 0.6 segondra mba hanafoanana sy hiverenana amin'ny mpisafidy; amin'ny Windows, tsindrio havanana ny kisary lovia hivoahana.

## Fepetra takiana

Windows 10/11 miaraka amin'ny.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ary ny endri-tsoratra CJK.

## Fanamarihana

- Tsy misy sonia ny binary Windows sy ny installer; manamarina SHA-256. tsy misy fidirana fanombohana na serivisy ambadika.
- Ny Linux dia manohana ny fivoriana X11 ihany; tsy azo fehezina ny varavarankely Wayland.

## Fahazoan-dàlana sy trosa

Jereo ny fampandrenesana momba ny tahiry; manangana script sy fitsapana: `build-windows.ps1`, `build-linux.sh`.

---

Raha mila tsipiriany bebe kokoa, sary sy antontan-taratasy feno dia jereo ny [Famakiana feno amin'ny teny sinoa tsotra](../../../README.md)


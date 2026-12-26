[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Fitaovana varavarankely foana

Safidio ny varavarankely amin'ny isa na lohateny ary tsindrio Enter mba hitazomana azy eo ambony.

## Endri-javatra

- Safidio amin'ny alàlan'ny index, lohateny na anaran'ny fampiharana; Ctrl+F mba hitadiavana, F5 mba hanavaozana, ↑/↓ mba hamakivaky, Live preview
- Fitaovana amin'ny efijery feno tsy misy sisin-tany mandrakotra ny monitor lasibatra; ambony indrindra foana isaky ny 200 ms
- Windows 2.1 mialoha manampy miafina-to-tray, hamerina avy tray, hampihena sy handefa-to-tsena
- Asehoy na afenoy ny varavarankely mpanampy; mitoetra eo an-toerana ny lohatenin'ny varavarankelan'ny varavarana sy ny famerenana mialoha ary tsy voatahiry na nampidirina mihitsy

## Manomboka haingana

Windows: misintona ny `WindowPin.exe` na ny installer avy amin'ny [Releases](https://github.com/ZTOLH/WindowPin/releases) ary alefaso.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH mitambatra WM takiana):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tsindrio indroa ao anatin'ny 0.6 segondra ny `Esc` mba hanafoanana sy hiverina amin'ny mpisehatra; ao amin'ny Windows, tsindrio eo amin'ny bokotra ankavanana ny kisary tray mba hiala.

## Fepetra takiana

Windows 10/11 miaraka amin'ny.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH ary CJK endri-tsoratra.

## Fanamarihana

- Tsy misy sonia ny binary Windows sy ny installer; manamarina SHA-256. Tsy misy fidirana fanombohana na serivisy fototra ampiana.
- Ny Linux dia manohana ny fotoam-pivoriana X11 ihany; tsy azo fehezina ny varavarankely natiora Wayland.

## Fahazoan-dàlana sy trosa

Jereo ny fampandrenesana momba ny tahiry; manangana script sy fitsapana: `build-windows.ps1`, `build-linux.sh`.

---

Raha mila tsipiriany bebe kokoa, sary sy antontan-taratasy feno dia jereo ny [Famakiana feno amin'ny teny sinoa tsotra](../../../README.md)


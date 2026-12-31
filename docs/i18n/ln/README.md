[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Esaleli ya fenetre oyo ezalaka ntango nyonso na likolo

Poná vitre na nimero to titre mpe finisa Enter mpo na kotika yango na likolo. Ezali na ekulusu mobimba oyo ezangi ndelo mpe ezongisaka mokano na kofina Esc mbala mibale na kati ya 0.6 s. Ezwami na Windows mpe Linux X11.

## Bizaleli

- Poná na index, titre to kombo ya app; Ctrl+F mpo na koluka, F5 mpo na kofandisa, ↑/↓ mpo na kotambola, preview live
- Pin na likolo to baluka na plein écran sans bordure kozipa moniteur ya objectif; topmost ebatelami 200 ms nionso
- Windows 2.1 preview ebakisi hid-to-tray, kozongisa na tray, kokitisa mpe kotinda na nse
- Soki olingi kolakisa to kobomba bafenetre ya mosungi; bakombo ya bafenetre mpe ba prévisualisations etikalaka na esika mpe babombamaka te to batindaka yango

## Kobanda mbangu

Windows: Zwá `WindowPin.exe` to programɛ ya kotya yango na [Releases](https://github.com/ZTOLH/WindowPin/releases) mpe salelá yango.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composition WM esengi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Batela `Esc` mbala mibale na kati ya 0,6 s mpo na kolongola mpe kozonga na moponami; na Windows, salela loboko ya mobali na elembo ya tray mpo na kobima.

## Masɛngami

Windows 10/11 na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH mpe CJK.

## Ba notes

- Windows binaries mpe installer ezali na signé te; tala SHA-256.
- Linux esungaka kaka ba sessions X11; ba fenêtres Wayland ya native ekoki kotambwisama te.

## Licence & Credits

Tala bansango ya référentiel; kosala ba scripts mpe ba tests: `build-windows.ps1`, `build-linux.sh`.

---

Mpo na koyeba makambo mosusu, ba screenshots mpe mikanda nyonso, talá [LITEYA ya ordinatɛrɛ mobimba na monɔkɔ ya Chinois](../../../README.md)


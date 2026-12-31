[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Esaleli ya Fenêtre oyo ezali ntango nyonso na likoló

Pona pona nomero to titre ya fenetre moko pe kotia enter po na kotika yango likolo.

## Bizaleli

- Pona index, titre to app; Ctrl+F pona koluka, F5 pona ko refresh, ↑/↓ pona ko naviguer, prévisualisation en direct
- Pin na likolo to baluka na ekolanda ya plein écran oyo eza kozipa moniteur ya objectif; topmost ebatelami 200 ms nionso
- Windows 2.1 preview ebakisi hid-to-tray, kozongisa na tray, kokitisa mpe kotinda na nse
- Na boponi kolakisa to kobomba bafenetre ya mosungi; bakombo ya bafenetre mpe ba-preview etikalaka na esika mpe babombamaka te to batindaka yango te

## Kobanda mbangu

Windows: `WindowPin.exe` to installer na [Releases] ((https://github.com/ZTOLH/WindowPin/releases) mpe ko landela yango.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH oyo ezali na WM esengeli):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` mbala mibale na kati ya 0.6 s mpo na kolongola mpe kozonga na moponami; na Windows, salela loboko ya mobali ya butɔ na elembo ya tray mpo na kobima.

## Masɛngami

Windows 10/11 na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH mpe CJK.

## Ba notes

- Ba binaries ya Windows mpe ba installateur ezali na signé te; tala SHA-256.
- Linux esungaka kaka ba session X11; ba fenêtre Wayland ya mboka ekoki ko contrôlé te.

## Licence & Credits

Tala bansango ya référentiel; kosala ba scripts mpe ba tests: `build-windows.ps1`, `build-linux.sh`.

---

Mpo na koyeba makambo mosusu, ba screenshots mpe mikanda nyonso, talá [LITEYA ya ordinatɛrɛ mobimba na monɔkɔ ya Chinois](../../../README.md)


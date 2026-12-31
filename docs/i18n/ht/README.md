[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WinPin — Obyekt mèt kote tout jwenn

Pèmèt yon fèt par nòm oswa tèl ak pres Enter pou genyen kote. Kote kote an kote an, ak pres Double Esc, genyen kote an dwe 0.6 s. Disponibl pou Windows ak Linux X11.

## Karakteristik

- Pèmèt par indik, tèl oswa nom aplikasyon; Ctrl+F pou cherche, F5 pou refreshe, ↑/↓ pou navige, vèw live
- Pin kote oswa twa kote an fèt kote an ak ekran sans marge; kote kote genyen tout 200 ms
- Prèvye 2.1 Windows ajoute fèt kote an tray, restwòk kote an tray, minimize ak envye kote an bas
- Pèmèt montrer oswa kach kote ajout; tèl ak vèw genyen lokal ak genyen moun kote genyen moun kote genyen

## Kòmanse rapid

Windows: telechache `WindowPin.exe` oswa installer mwen sou [Releases](https://github.com/ZTOLH/WindowPin/releases) ak run.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM reqwiz):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pres `Esc` dwe 0.6 s pou dekòt ak retoun nan picker; sou Windows, pres kote an tray pou fèt.

## Rechèch

Windows 10/11 ak.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ak font CJK.

## Nòt

- Binay la ak instalete pou Windows se sans sèl; vèf SHA-256. Pase kote ak servis fòs yo pa ajoute.
- Linux se kote X11 se kote se kote; fenèt natif Wayland pa pèmèt kote.

## Lisans & Kredi

Vèf notis la nan reyòt; skript pou konstru ak test: `build-windows.ps1`, `build-linux.sh`.

---

Pou plis detay, ekran ak dokiman konplè, gade [README Chinwa Senplifye konplè](../../../README.md)


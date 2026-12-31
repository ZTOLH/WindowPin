[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Always-on-Top Window Tool

Wielt eng Fënster no Nummer oder Titel an dréckt Enter fir se uewen ze halen. Ëmfaasst grenzlos Vollbildschierm a restauréiert d'Zil mat enger duebeler Esc Press bannent 0,6 s. Verfügbar fir Windows a Linux X11.

## Features

- Wielt duerch Index, Titel oder App Numm; Ctrl+F fir ze sichen, F5 fir ze erfrëschen, ↑/↓ fir ze navigéieren, Live Virschau
- Pin op Top oder schalt op grenzlos Vollbildschierm deen den Zilmonitor deckt; ieweschte erhale all 200 ms
- Windows 2.1 Virschau füügt Hide-to-Tray, restauréiert vum Schacht, miniméiert a schéckt-zu-ënnen
- Optional Hëlleffenster weisen oder verstoppen; Fënstertitelen an Virschau bleiwen lokal a ginn ni gespäichert oder eropgelueden

## Schnell Start

Windows: Luet `WindowPin.exe` oder den Installateur vun [Verëffentlechungen](https://github.com/ZTOLH/WindowPin/releases) erof a lafen se.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH Compositing WM erfuerderlech):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` zweemol bannent 0,6 s fir unpin an zréck op de Picker; op Windows, riets-klickt op d'Schacht icon fir Sortie.

## D'Erfuerderunge

Windows 10/11 mat.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH an CJK Schrëften.

## Notzen

- Windows Binären an Installateur sinn net ënnerschriwwen; SHA-256 z'iwwerpréiwen. Keen Startup-Entrée oder Hannergrondservice gëtt bäigefüügt.
- Linux ënnerstëtzt nëmmen X11 Sessiounen; gebierteg Wayland Fënstere kënnen net kontrolléiert ginn.

## Lizenz & Kreditt

Gesinn Repository Notifikatiounen; bauen Scripten an Tester: `build-windows.ps1`, `build-linux.sh`.

---

Fir méi Detailer, Screenshots an komplett Dokumentatioun kuckt [FULL Vereinfacht chinesesch README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ala ten-na-a-top-fennster-tutori

Piki wan fisyun na ini a nen fu en èn poti en na tapu. A e meki taki a fisyun de na fesi nanga ala den rampu, èn a e tyari en go baka te yu prei Esc tu leisi na ini 0.6 sekon. Disponibel gi Windows nanga Linux X11.

## Feiti

- Selekti fu indeks, nen of app-nama; Ctrl+F fu sori, F5 fu hori na fesi, ↑/↓ fu go, live-preview
- Pin na tapu noso kenki go na wan heri scherm nanga nowan rand fu deki a monitor; a moro hei presi e tan sowan ala 200 ms
- Windows 2.1 preview e tyari wan feti kon nanga a traw, fu man meki sani go baka na a trawy, fu miti en èn fu poti den na ini a gron
- Fu sori noso fu meki den yepifennster no de na a srefi. Fenstertittelen en fesifoto e tan na ini a gron èn den no e arki noso tyari go

## Start

Windows: meki download fu `WindowPin.exe` noso a installer fu [Releases](https://github.com/ZTOLH/WindowPin/releases) èn luku en.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM de fanowdu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk `Esc` tu leisi ini 0.6 s fu meki a no de pin èn go baka na a picker; op Windows, klik rechts op het laadvak icoon om te verlaten.

## Reki

A e sori.NET Framework 4.x, Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Noti

- Windows binary's nanga installer no de teken. Verifië SHA-256. No startup entry noso background service ben adicion.
- Linux e yepi nomo X11-sesyo; native Wayland-fenstri no kan de.

## Lisensi & Credits

Si a notisi fu a repository; meki skripti nanga tes: `build-windows.ps1`, `build-linux.sh`.

---

Fu moro deki-ati, screenshots nanga furu tra sani, luku a wiki fu [Futu Simplified Chinese README](../../../README.md)


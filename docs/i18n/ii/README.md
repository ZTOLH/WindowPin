[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Window Gga-nyi

Window a-lyx bbu gge title zzit-la, Enter zo, window gga-nyi; borderless mox-kox gge 0.6 segundos gge nyip Esc zo oz. Windows gge Linux X11 gge ex.

## Sse-zhybbu

- A-lyx, title, app nm gge ndo-zyx; Ctrl+F hxep, F5 oz ndo, ↑/↓ pat, mox-zo
- Gga-nyi gge borderless mox-kox; 200 ms gge gga-nyi ndo
- Windows 2.1 preview: tray gge hxiti, oz lox, gga-nyi
- Helper window mo / lo; title gge mox-zo local zza, ap-ke

## Hxep-zzit ap-zyx

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) gge `WindowPin.exe` ba installer lox, nyip box zo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
0.6 s gge nyip `Esc` zo gga-nyi lo; Windows tray icon right click → Salir.

## Ap-dzu sse

Windows 10/11 +.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH, Zzit-nyi sse.

## Zzit-mo

- Windows installer signature ap-ho; SHA-256 ndo-tso; auto-start gge background service ap-zo.
- Linux X11 zza; Wayland gge window ap-ndo.

## Bbu-la gge ndo

Repo gge zzit-mo hxep; build/test `build-windows.ps1` gge `build-linux.sh`.

---

Bahu zzit-mo, ap-zo lox gge zzit-hmo, hxep: [Nuosu-ndza Zzit-hmo README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Always-on-Top Window Tool

Pick a window by number or title and press Enter to keep it on top.Includes borderless fullscreen and restores the target with a double Esc press within 0.6 s.Available for Windows and Linux X11.

## Функции

- 1,99 $ USD Select by index, title or app name; Ctrl + F to search, F5 to refresh, ↑ / ↓ to navigate, live preview
- Pin on top or switch to borderless fullscreen covering the target monitor; Topmost maintained every 200 ms - Advertisement
- Windows 2.1 preview addo hide-to-tray, restore from tray, minimize and send-to -bottom
- По желанию показывать или скрывать окна помощника; названия окон и предварительные просмотры остаются локальными и никогда не сохраняются или не загружаются

## Quick Start

Windows: deskar `WindowPin.exe` o el instalador da [Releases] (https://github.com/ZTOLH/WindowPin/releases) e lanzar.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM required):
```sh
chmod +x ./windowpin && ./windowpin
```
Дебиан / Убунту: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` two times within 0.6 s to unpin and return to the picker; in Windows, right-click the tray icon to exit.

## Рекомендации

Windows 10/11 with.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Ноты

- Windows binary and installer are unsigned; verify SHA-256.No startup entry or background service is added.
- Linux ха 11-сесияха; нативные Wayland windows не могут быть контролированы.

## Licence & Credits

See repository notices; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

For more details, screenshots and full documentation, see the Detailed description of this page. [Simplified Chinese README](../../../README.md)


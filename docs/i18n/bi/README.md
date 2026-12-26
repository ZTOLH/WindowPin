[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat blong Window we i stap long top

Wan fenestron i save go long wan fenestro we i no gat border. I save go wetem Esc, mo i save kam blong mekem se winstool i stap. Disponibel for Windows and Linux X11.

## Feature

- Selekt blong index, titlem or nem ya; Ctrl+F i go search, F5 i go refresh, ↑/↓ i go navigate, live preview
- Pin long top blong screen, mo switchem long fullscreen blong no gat border we i stap long monitor; topmost i mekem wan 200 ms
- Windows 2.1 preview i mekem se i save go long tray, restore from tray, minimize and send-to-bottom
- Opsional i show or hide helper windows; window titles and previews stay local and are never saved or uploaded

## Start

Windows: download `WindowPin.exe` or the installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) and run it.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM i stap mekem):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian/Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pres `Esc` blong go long 1/2 sekon, mo i kam back; on Windows, klik lang na ikon ya blong tray blong mekem.

## Requirements

Windows 10/11 with.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Not blong

- Binari blong Windows mo program i stap mekem i no signem; verify SHA-256. No startup entry or background service is added.
- Linux i gat X11 session; native Wayland windows no save kontrol.

## Lisensi mo Credits

Look long not blong repository; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

For more details, screenshots and full documentation, see the [Full Simplified Chinese README](../../../README.md)


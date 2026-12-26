[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Window Thama/kora

Window number likhi ba title diya filter kori Enter chapun, window thak jabe; borderless full-screen aru 0.6 second faala dui bar Esc chaple firi jabe. Windows aru Linux X11 faala chole.

## Khas-khas

- Number, title ba app nam diya bachao; Ctrl+F khoj, F5 firi gona, ↑/↓ bodol, live preview
- Uporot thama ba borderless full-screen; har 200 ms position thik rakhe
- Windows 2.1 preview: tray faala chhota kora, firi ana, minimize aru niche namao
- Helper window dikha/lukao; title aru preview shudhu local, save na kore na upload kore

## Honta Shuru

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) faala `WindowPin.exe` ba installer download kori dui bar click korun.
Linux x86-64 / X11 (GTK 3.24, XComposite aru EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
0.6 s faala dui bar `Esc` chaple thama khulibe; Windowsot tray icon-ot right click → Salir.

## Chai-ba

Windows 10/11 +.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH aru Chinia font.

## Khet-khet

- Windows installer aru program signature na; SHA-256 jachai korun; auto-start ba background service na jog kore.
- Linux shudhu X11 session support kore; Waylandot native window control na korte pari.

## Laisens aru Dhonnobad

Repo faala likha dekhaun; build/test script `build-windows.ps1` aru `build-linux.sh`.

---

Beshi bisari, chobi aru pura likhia faala, dekha: [Pura Sohoj Chinia README](../../../README.md)


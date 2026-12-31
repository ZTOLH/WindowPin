[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Amûra pencereya herdem-ser-jor

Window bi hejmara an sernavê hilbijêre û Enter bitikîne da ku ew li jor.

## Taybetî

- Bi index, sernav an navê app hilbijêre; Ctrl+F ji bo lêgerînê, F5 ji bo nûvekirinê, ↑/↓ ji bo geşkirinê, pêşbînîya zindî
- Pin li ser top an veguherîne fullscreen borderless ku monitor armanca; topmost her 200 ms parastin
- Windows 2.1 preview lê zêde bike veşêre-to-tray, ji tray vegerîne, kêmtir û send-to-bottom
- Bi awayekî vebijêrk xuya bike an veşêre pencereyên alîkar; sernavên pencereyan û pêşbînî li herêmî dimînin û tu caran nayên tomarkirin an barkirin

## Destpêkirina Zû

Windows: `WindowPin.exe` an sazkerê ji [Releases] ((https://github.com/ZTOLH/WindowPin/releases) dakêşin û bişînin.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozîtkirina WM pêwîst e):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` du caran di nava 0.6 s ji bo unpin û vegerin li ser hilbijêr; li Windows, mafê-click icon tray ji bo derketina.

## Pêdiviyên

Windows 10/11 bi.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH û CJK fonts.

## Notên

- Binary Windows û sazker ne îmze kirin; SHA-256 bicîh bikin. No entry destpêkirin an xizmeta background added e.
- Linux tenê rûniştinên X11 piştgiriya dike; pencereyên Wayland ên xwecih nikarin werin kontrol kirin.

## License & Credits

Têbînîyên depoyê bibînin; skriptên çêkirin û ceribandin: `build-windows.ps1`, `build-linux.sh`.

---

Ji bo hûrgilîyên bêhtir, screenshots û belgeyên temam, li ser [README Çînî ya Bi Serûbî](../../../README.md)


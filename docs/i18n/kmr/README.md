[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Li ser herêma ku hûn li ser wê dixwînin, ji bo ku hûn bi navê xwe û hejmara xwe ve diçin, hilbijêre pencereyekê.

## Taybetî

- Bi rêzname, nameya title an app hilbijêre; Ctrl + F ji bo lêgerînê, F5 ji bo nûjenkirina, ↑/↓ ji bo navigation, pêşînekirina zindî
- Pin li jorê an veguherîne fullscreen bê sînor ku monitor hedef de; herî zêde her 200 ms parastin
- Windows 2.1 pêşbînî lê zêde bike hide-to-tray, ji tray vegerîne, kêm bikin û şandina-to-bottom
- Bi awayekî bijartî windowên alîkar nîşan bide an veşêre; navê pencereyan û pêşbînî li cihê xwe bimînin û tu carî neyên şîrove kirin an barkirin

## Destpêkirina Zû

Windows: download `WindowPin.exe` an sazî ji [Releases](https://github.com/ZTOLH/WindowPin/releases) û bicih bike.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composing WM pêwîst e):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` du caran di 0.6 s de bişîne û vegere ser picker; li Windows, li icon tray ji bo derketina.

## Pêdiviyên

Windows 10/11 bi.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH û CJK fonts.

## Notên

- Binary Windows û sazîner ne îmze kirin; SHA-256 kontrol bikin.
- Linux tenê piştgiriya rûniştinên X11; windows Wayland yên domdar nayê kontrolkirin.

## License & Credits

Binêre notên depo; çêkirina script û test: `build-windows.ps1`, `build-linux.sh`.

---

Ji bo hûrgilîyên bêhtir, screenshots û belgeyên temam, li ser [README Çînî ya Bi Serûbî](../../../README.md)


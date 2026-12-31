[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Azpiko zutikoa dauden pertsona batekin

Zerbitzua hautatu zenbaki edo izena bidez eta Enter presioa erabili, zutikoa mantentzen du. Bidea bezala, fullscreen bereiztua daude eta 0.6 s batean presioa duen dagoen zutikoa berrezarri daiteke. Windows eta Linux X11 bidezkoak daude.

## Berezitasunak

- Indizea, izena edo aplikazioaren izena hautatu; Ctrl+F bilatu, F5 berrezarri, ↑/↓ muga, ikusten dagoen ikuspegia
- Zutikoa mantentzen edo bereiztua dauden zutikoa hautatuz; zutikoa 200 ms batean mantentzen da
- Windows 2.1 bidezko ikuspegia, traiak erabili, traiak berrezarri, minimalizatu eta behera bidali
- Zerbitzua zehaztuz gero edo ez erabili; zutikoen izenak eta ikuspegia lokal daude eta ez dira gorde edo igotzen

## Azkar hasi

Windows: `WindowPin.exe` edo instalatzailea deskargatu [Releases](https://github.com/ZTOLH/WindowPin/releases) bidez eta exekutatu.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM behar da):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
0.6 s batean `Esc` presioa bi aldiz erabili, zutikoa ezartu eta hautatzen jarraitu; Windows bidez, traiak klikatu eta itxi.

## Beharrezkoak

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH eta CJK fontak.

## Oharrak

- Windows binario eta instalatzaileak zehaztik ez dituzte; SH-256 egiaztatu. Ez da gehitzen erabiltzailearen hasierako sarrera edo antzeko zerbitzu bat.
- Linux X11 sesioak onartzen ditu; Wayland zerbitzua ezin da kendu.

## Lizentzia eta kredituak

Errepoietan dagoen aukerak: `build-windows.ps1`, `build-linux.sh`.

---

Informazio gehiago, pantaila-irudiak eta dokumentazio osoa [Txinatar Hizkuntza Sinplifikatuaren Irakurketa](../../../README.md)


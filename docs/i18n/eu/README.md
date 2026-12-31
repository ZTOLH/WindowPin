[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Beti goian dagoen leihoaren tresna

Aukeratu leihoa zenbakiaren edo izenburuaren arabera eta sakatu Enter gakoa goiko aldean mantentzeko.

## Berezitasunak

- Aukeratu indizearen, tituluaren edo aplikazioaren izenaren arabera; Ctrl+F bilatzeko, F5 eguneratzeko, ↑/↓ nabigatzeko, zuzeneko aurrerapena
- Pin goian edo aldatzeko borderless pantaila osoa helburua monitor estaltzen; topmost mantendu 200 ms bakoitzean
- Windows 2.1 aurrerapena ezkutatzeko-to-tray, erretilutik berreskuratzeko, minimizatu eta bidaltzeko-behera gehitzen du
- Laguntza-leihoak erakutsi edo ezkutatu; leihoen izenburuak eta aurreikuspenak tokian bertan geratzen dira eta ez dira inoiz gordetzen edo kargatzen

## Azkar hasi

Windows: deskargatu `WindowPin.exe` edo instalatzailea [Askaketa] ((https://github.com/ZTOLH/WindowPin/releases) -tik eta exekutatu.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM konposatzen beharrezkoa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Sakatu `Esc` bi aldiz 0,6 s-ren barruan deskonektatzeko eta hautaketara itzultzeko; Windowsen, egin klik eskuinetik erretiluaren ikonoan irteteko.

## Beharrezkoak

Windows 10/11.NET Framework 4.x-arekin; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH eta CJK idazkerekin.

## Oharrak

- Windows binarioak eta instalatzailea sinatu gabe daude; egiaztatu SHA-256.
- Linuxek X11 saioak bakarrik onartzen ditu; Wayland-eko leihatila natiboak ezin dira kontrolatu.

## Lizentzia eta kredituak

Ikus artxiboko oharrak; eraiki gidoia eta probak: `build-windows.ps1`, `build-linux.sh`.

---

Informazio gehiago, pantaila-irudiak eta dokumentazio osoa [Txinatar Hizkuntza Sinplifikatuaren Irakurketa](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Beti goiko leiho tresna

Hautatu leiho bat zenbaki edo izenburuaren arabera eta sakatu Sartu goian mantentzeko. Pantaila osoa barne hartzen du eta helburua berrezartzen du Esc sakatu bikoitzarekin 0,6 s-ko epean. Windows eta Linux X11rako eskuragarri.

## Berezitasunak

- Hautatu indizearen, izenburuaren edo aplikazioaren izenaren arabera; Ktrl+F bilatzeko, F5 freskatzeko, ↑/↓ nabigatzeko, zuzeneko aurrebista
- Apintza gainean edo aldatu helburuko monitorea estaltzen duen ertz gabeko pantaila osora; goikoa 200 ms behin mantentzen da
- Windows 2.1 aurrebistak ezkutatu erretiluan gehitzen ditu, erretilutik leheneratu, minimizatu eta behealdera bidaltzen ditu
- Aukeran erakutsi edo ezkutatu laguntzaile leihoak; leihoen izenburuak eta aurrebistak tokian tokikoak izaten dira eta ez dira inoiz gordetzen edo kargatzen

## Azkar hasi

Windows: deskargatu `WindowPin.exe` edo instalatzailea [Oharra] (https://github.com/ZTOLH/WindowPin/releases) eta exekutatu.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH konposaketa WM behar da):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Sakatu `Esc` bi aldiz 0,6 s-ko epean ainguratzea kentzeko eta hautatzailera itzultzeko; Windows-en, egin klik eskuineko botoiarekin erretiluaren ikonoan irteteko.

## Beharrezkoak

Windows 10/11.NET Framework 4.x-rekin; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH eta CJK letra-tipoak.

## Oharrak

- Windows bitarrak eta instalatzailea sinatu gabe daude; egiaztatu SHA-256. Ez da hasierako sarrerarik edo atzeko planoko zerbitzurik gehitzen.
- Linux-ek X11 saioak soilik onartzen ditu; jatorrizko Wayland leihoak ezin dira kontrolatu.

## Lizentzia eta kredituak

Ikusi biltegiko oharrak; gidoiak eta probak eraiki: `build-windows.ps1`, `build-linux.sh`.

---

Informazio gehiago, pantaila-irudiak eta dokumentazio osoa [Txinatar Hizkuntza Sinplifikatuaren Irakurketa](../../../README.md)


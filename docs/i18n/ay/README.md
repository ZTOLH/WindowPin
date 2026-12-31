[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Always-on-Top ventana herramienta

Jamuqa: " 'Jamuqa: {{PLURAL:$1_x}} " ' Jamuqax mä jisk'a qillqatawa, [[{{MediaWiki:Grouppage-sysop}}]] ukan qilqt'ata.

## Características

- Index, title jan ukax app sutinakamp ajllt'ama; Ctrl+F thaqhañataki, F5 machaqachañataki, ↑/↓ uñakipañataki, nayrïr uñtawi
- P'iqiru ch'uqiyaña jan ukaxa taqpach pantalla ukaru mantaña, monitor ukaru imxatañataki; 200 ms sapa kutiw p'iqiru uchata
- Windows 2.1 uñakipawimpix imantasiñawjanw, k'añaskunat kutkatayañawjanw juk'amp jisk'achayaña ukatx aynachar apayani
- Jani wakichata uñachayiri ventana imantaña; ventananakapaxa, nayrir uñtawinakasa janipuniwa imañasa apañasa

## Inicio Rápido

Windows: `WindowPin.exe` jan ukax instalador ukx [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ukatx apkat'am.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM wakichata mayt'äwi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` ukarux pä kutiw 0,6 s ukhanakan apkatama, ukatx chhijllayiriruw kutt'ayma; Windows ukanx kupi tupt'am tray icon ukar mistuñataki.

## Requerimientos

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ukat CJK qillqanakamp.

## Nota

- Windows binarios ukat instalador ukanakax janiw firmados; SHA-256 ukas chiqachata. Janiw kuna servicio de inicio jan ukax background ukax yapxatatäkiti.
- Linux ukax sesiones X11 ukak yanapt'i; janirakiw ventanas nativas Wayland ukan apnaqatakaspati.

## Licencia & Créditos

Uñt'añataki: Repository notices; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

Jaqenak jan walt'äwinx, pantallas ukat documentación completat uñjirïta. [Chino simplificado README](../../../README.md)


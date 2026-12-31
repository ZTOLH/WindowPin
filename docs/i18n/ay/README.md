[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alaxpachankir ventana wakichawi

Mä ventana chhijllasma, jan ukax sutipxaru ukatx Enter uk apkataskakima, ukjamat nayrar sarantaskakiñama. Jan qurpachayata pantalla completa ukankiwa, ukatx escripción ukamp ch'uxña pulsillump 0.6 s ukhaw uka wakichäw kut'ayawiyi. Windows ukat Linux X11 ukanakatak utji.

## Características

- Index, title jan ukax app sutinakamp ajllt'ama; Ctrl+F thaqhañataki, F5 machaqañataki, ↑/↓ uñakipañataki, live preview
- P'iqinchirimpi jan ukax taqpach pantalla ukaruw chikancht'asma, monitor ukar uñakipañataki; 200 ms sapa kutiw p'iqinchirix uñakipatäni
- Windows 2.1 uñakipawinx imantasiñaruw uchasi, jak'at kutkatayaña, jisk'achayaña ukat aynacharu apayata
- Uñacht'ayaña jan ukax imant'aña yanapt'iri ventana; ventana sutinaka ukat nayrïr uñtawinaka ukankapxi ukatxa janiw imxatatäkiti ni apkatatarakisa

## Inicio Rápido

Windows: `WindowPin.exe` jan ukax [Releases] ((https://github.com/ZTOLH/WindowPin/releases) uksat instalador apaqasina, ukatx apnaqaña.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM wakichata mayiña):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` ukarux pä kutiw 0,6 s ukjax ch'ukthapiña, ukat picker ukar kutt'añataki; Windows ukanx tray icon ukaruw k'umipxam mistuñataki.

## Requerimientos

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ukat CJK qillqanakamp.

## Nota

- Windows binarios ukatx instalador ukanakax janiw chimpuntatäkiti; SHA-256 ukatuqitw uñakipañapa. Janiw kuna servicio de inicio jan ukax servicio de fondo ukax yapxatatäkiti.
- Linux ukax sesiones X11 ukakiw yanapt'i, janiw native Wayland ventananakax apnaqatakaspati.

## Licencia & Créditos

Uñt'añataki: Repository notices; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

Jaqenak jan walt'äwinx, pantallas ukat documentación completat uñjirïta. [Chino simplificado README](../../../README.md)


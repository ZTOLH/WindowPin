[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Always-on-Top ventana herramienta

Jaqe'a jan walt'äwinx mä ventana satäki, uka ventanat mayjt'i ukat t'aqesi Enter siski ukata qhuyapayañataki. Aka ventanax pantalla completawa 0.6 s aqa phaxsinxa, Esc takpach taqiniw ch'amachawayi. Windows y Linux X11-rjam disponible.

## Características

- Jaqeq'a:
- Jaqata uñakiriw jan walt'ayiri, mä pantalla completan taqiruw ch'amachasi; uka jaqejj 200 ms maranwa mant'awayi
- Windows 2.1 preview añade ocultar bandeja-r, restaurar desde la bandeja, minimizar y enviar al fondo
- Uka jan walt'äwinx uka ventanas auxiliares uñacht'ayañatakisa, jach'achirinakwa; ventananakata taqinakax janiw kunatpis guardatäkiti ni apaqatikiti

## Inicio Rápido

Windows: t'aqa `WindowPin.exe` ukaw installador [Releases](https://github.com/ZTOLH/WindowPin/releases) ukat ch'amacha.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM necesitado):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian/Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Q'ochak `Esc` bifurcado 0.6 s ukaruw ch'amachañataki ukat jaqeruw luratapxañapataki; Windows-an, taqi k'umarakiw t'aqhesqa icon de bandeja para salir.

## Requerimientos

Windows 10/11 ukata.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ukat CJK fuentes.

## Nota

- Windows binarios ukat instalador janiw siñkatkiti; jikxatay SHA-256. Jan walt'äwinx jan ukax servicio de fondos jayp'ataw jayt'atäniwa.
- Linuxax X11 sessions-atak yat'i; Wayland native windows janiw controlatakiti.

## Licencia & Créditos

Qhepa'a repositorio avisos; compilar scripts y pruebas: `build-windows.ps1`, `build-linux.sh`.

---

Jaqenak jan walt'äwinx, pantallas ukat documentación completat uñjirïta. [Chino simplificado README](../../../README.md)


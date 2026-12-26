[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Fijar Ventana

Escribe el numero de ventana o filtra por titulo i presiona Enter para fijar la ventana; soporta pantalla kompleta sin borde i dos vezes Esc en 0.6 segundos para bolver. Ay versiones para Windows i Linux X11.

## Karakteristikas

- Seleksionar por numero, titulo o nombre de aplikasion; Ctrl+F buska, F5 reenumera, ↑/↓ kambia, vista previa en vivo
- Solo fijar arriba o pantalla kompleta sin borde; mantiene la posision kada 200 ms
- Windows 2.1 preview: minimizar a bandeja, restorar, minimizar i bajar la ventana
- Muestra o eskonde la ventana ayudante; titulos i vistas previas solo lokalos, no se guardan ni se suben

## Empieso Rapido

Windows: descargar `WindowPin.exe` o el instalador de [Releases](https://github.com/ZTOLH/WindowPin/releases) i açer doble klik.
Linux x86-64 / X11 (GTK 3.24, XComposite i manejador kon EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dos vezes `Esc` (en 0.6 s) desfija i bolve ala lista; en Windows klik derecho en el ikono de bandeja →Salir.

## Rekizitos

Windows 10/11 kon.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i fuentes chinas.

## Notas

- El instalador i programa de Windows no estan firmados; verifika SHA-256; no agrega inisio automatiko ni servisio en segundo plano.
- Linux solo soporta sesion X11; en Wayland no puede kontrolar ventanas nativas.

## Lisensia i Rekonosimiento

Mirar la deklarasion en el repozitorio; scripts de build i pruebas en `build-windows.ps1` i `build-linux.sh`.

---

Para mas detalyos, imajes i dokumentasion kompleta, mirar el [README Kompleto en Chino Simplifikado](../../../README.md)


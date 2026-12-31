[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Herramienta ventana siempre-en-Top

Seleccione jump'éel ventana tumen número wa título yéetel presione Enter utia'al mantenerlo ti' le parte superior. Incluye pantalla completa sin bordes y restaura el objetivo con una doble presión de Esc dentro de los 0,6 s. Disponible para Windows y Linux X11.

## Características

- Seleccione por índice, título o nombre de app; Ctrl+F para buscar, F5 para refrescar, ↑/↓ para navegar, vista previa en vivo
- Pin ti' le superior wa cambiar a pantalla completa yéetel ma' bordes ku cubre u monitor objetivo; mantenido tu kaajil superior cada 200 ms
- Windows 2.1 previsualización añade ocultar-a-bandeja, restaurar le bandeja, minimizar yéetel enviar-to-bottom
- Opcionalmente, mostrar u ocultar le ventanas ayudantes; los títulos de las ventanas y vistas previas permanecen locales y nunca se guardan ni cargan

## Inicio rápido

Windows: descargar `WindowPin.exe` wa le instalador ti' [Releases] (https://github.com/ZTOLH/WindowPin/releases) yéetel ejecutarlo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composición WM requerido):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Presione `Esc` dos veces ti' 0,6 segundos utia'al desbloquear yéetel u regresar al selector; en Windows, haga clic derecho ti' le icono bandeja para salir.

## Requisitos

Windows 10/11 yéetel.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, fuentes X11/XComposite/EWMH y CJK.

## Notas

- Le binarios yéetel le instalador Windows ma' firmados; verifique SHA-256. No se agrega ninguna entrada de inicio ni servicio en segundo plano.
- Linux ku ts'aako'ob solo le sesiones X11; no'ox u controlar ventanas Wayland nativas.

## Licencia & Créditos

Vea le avisos ti' repositorio; compile scripts yéetel pruebas: `build-windows.ps1`, `build-linux.sh`.

---

Para u ma'alo'ob detalles, capturas pantalla yéetel documentación completa, consulte le [Chino simplificado completo README](../../../README.md)


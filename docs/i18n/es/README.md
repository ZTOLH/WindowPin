[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · **Español** · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — fijar ventana siempre encima

Elige una ventana por número o título y pulsa Enter para mantenerla siempre encima. Incluye pantalla completa sin bordes y restaura con doble Esc en 0,6 s. Disponible para Windows y Linux X11.

## Funciones principales

- Selección por índice, título o aplicación; Ctrl+F buscar, F5 actualizar, ↑/↓ navegar, vista previa en vivo
- Fijar encima o pantalla completa sin bordes en el monitor de la ventana; se mantiene cada 200 ms
- La vista previa de Windows 2.1 añade ocultar en bandeja, restaurar, minimizar y enviar al fondo
- Muestra u oculta ventanas auxiliares; títulos y vistas previas solo se usan localmente

## Inicio rápido

Windows: descarga `WindowPin.exe` o el instalador desde [Releases](https://github.com/ZTOLH/WindowPin/releases) y ejecútalo.
Linux x86-64 / X11 (GTK 3.24, XComposite, gestor con EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pulsa `Esc` dos veces en 0,6 s para desfijar y volver a la lista; en Windows, sal desde el icono de bandeja.

## Requisitos

Windows 10/11 con .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH y fuentes CJK.

## Notas

- Los binarios de Windows no están firmados; verifica SHA-256. No añade inicio automático ni servicios en segundo plano.
- Linux solo admite sesiones X11; no controla ventanas Wayland nativas.

## Licencia y créditos

Consulte los avisos del repositorio; scripts de compilación: `build-windows.ps1`, `build-linux.sh`.

---

Para detalles completos, capturas y notas técnicas, consulte [Documentación completa en chino](../../../README.md)

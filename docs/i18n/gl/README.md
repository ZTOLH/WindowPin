[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Ferramenta de ventanas sempre na parte superior

Seleccione unha ventana por número ou título e presione Enter para mantelo na parte superior. Incluíu pantalla completa sen fronteiras e restaura o obxectivo cunha doble presión Esc dentro de 0,6 segundos. Disponible para Windows e Linux X11.

## Características

- Seleccione por índice, título ou nome da aplicación; Ctrl+F para buscar, F5 para actualizar, ↑/↓ para navegar, vista previa en directo
- Pinta en cima ou substituto para pantalla completa sen límites que cobre o monitor de destino; manténse a parte superior cada 200 ms
- Windows 2.1 preview engade ocultar-a-baixo, restaurar desde a bandexa, minimizar e enviar-a-bottom
- Opcionalmente mostrar ou ocultar as ventanas auxiliares; os títulos e as vistas previas da ventana permanecen locais e nunca se almacenan nin cargan

## Comezo rápido

Windows: descarga `WindowPin.exe` ou o instalador desde [Releases](https://github.com/ZTOLH/WindowPin/releases) e executa.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composición WM requerida):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Presiona `Esc` dúas veces dentro de 0,6 segundos para despejar e volver ao selector; en Windows, fai clic dereito no icono da bandeira para saír.

## Requisitos

Windows 10/11 con.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e fontes CJK.

## Notas

- Os binarios e instaladores de Windows non están asinados; verifique SHA-256. Non se engade entrada de inicio ou servizo de fondo.
- Linux só admite sesións X11; as ventanas Wayland nativas non se poden controlar.

## Licencias e créditos

Ver notificacións do repositorio; scripts de construción e probas: `build-windows.ps1`, `build-linux.sh`.

---

Para máis detalles, capturas de pantalla e documentación completa, consulte o [Completo README en chino simplificado](../../../README.md)


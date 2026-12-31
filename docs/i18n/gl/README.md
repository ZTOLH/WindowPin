[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ferramenta para gardar a ventana sempre sobre

Escolle unha ventana por número ou título e prema Entrar para gardala sempre sobre. Inclúe pantalla completa sen bordos e restaura a ventana de destino con dous pulsos de Esc en menos de 0,6 s. Dispoñible para Windows e Linux X11.

## Características

- Escolle por índice, título ou nome da aplicación; Ctrl+F para buscar, F5 para refrescar, ↑/↓ para navegar, previsualización en tempo real
- Garda sobre ou cambia a pantalla completa sen bordos que cubre o monitor de destino; o estado de cima manténdose cada 200 ms
- A versión 2.1 de Windows engade ocultar na barra de tareas, restaurar da barra de tareas, minimizar e enviar ao fondo
- Opcionalmente mostra ou oculta as ventanas auxiliares; os títulos das ventanas e as previsualizacións permanecen locais e nunca se gardan ou subixen

## Comezo rápido

Windows: descarga `WindowPin.exe` ou o instalador desde [Releases](https://github.com/ZTOLH/WindowPin/releases) e execútalo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM necesario):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Preme `Esc` dous veces en menos de 0,6 s para desanclar e volver ao selector; no Windows, preme o botón dereito do ícono na barra de tareas para sair.

## Requisitos

Windows 10/11 con.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e fuentes CJK.

## Notas

- Os binarios de Windows e o instalador non ten firma; verifique o SHA-256. Non se engade entrada de arranque ni servizo de fondo.
- O Linux só admite sessiós X11; non é posible controlar ventallas nativas Wayland.

## Licencias e créditos

Vea as notícias do repositorio; os scripts de compilación e testes: `build-windows.ps1`, `build-linux.sh`.

---

Para máis detalles, capturas de pantalla e documentación completa, consulte o [Completo README en chino simplificado](../../../README.md)


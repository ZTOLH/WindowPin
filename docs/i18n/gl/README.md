[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ferramenta de fiestras sempre na parte superior

Escolle unha fiestra por número ou título e preme Intro para mantela enriba. Inclúe a pantalla completa sen bordes e restaura o obxectivo cunha dobre pulsación de Esc en 0,6 s. Dispoñible para Windows e Linux X11.

## Características

- Seleccione por índice, título ou nome da aplicación; Ctrl+F para buscar, F5 para actualizar, ↑/↓ para navegar, vista previa en directo
- Fixa na parte superior ou cambia á pantalla completa sen bordes que cobre o monitor de destino; superior mantense cada 200 ms
- A vista previa de Windows 2.1 engade ocultar á bandexa, restaurar desde a bandexa, minimizar e enviar ao fondo
- Opcionalmente mostrar ou ocultar as fiestras auxiliares; os títulos e as vistas previas das fiestras permanecen locais e nunca se gardan nin se cargan

## Comezo rápido

Windows: descarga `WindowPin.exe` ou o instalador de [Versións](https://github.com/ZTOLH/WindowPin/releases) e execútao.
Linux x86-64 / X11 (requírese GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian/Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Preme `Esc` dúas veces dentro de 0,6 s para desenganchar e volver ao selector; en Windows, fai clic co botón dereito na icona da bandexa para saír.

## Requisitos

Windows 10/11 con.NET Framework 4.x; Fontes Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e CJK.

## Notas

- Os binarios e o instalador de Windows non están asinados; verificar SHA-256. Non se engade ningunha entrada de inicio nin servizo en segundo plano.
- Linux só admite sesións X11; as fiestras nativas de Wayland non se poden controlar.

## Licencias e créditos

Consulte os avisos do repositorio; construír scripts e probas: `build-windows.ps1`, `build-linux.sh`.

---

Para máis detalles, capturas de pantalla e documentación completa, consulte o [Completo README en chino simplificado](../../../README.md)


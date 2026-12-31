[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Ferramenta de xanela sempre na parte superior

Selecciona unha xanela por número ou título e premer Enter para mantelo na parte superior. Inclúe pantalla completa sen bordas e restaura o obxectivo con un dobre Esc preme dentro de 0.6 s. Dispoñible para Windows e Linux X11.

## Características

- Seleccione por índice, título ou nome da aplicación; Ctrl+F para buscar, F5 para actualizar, ↑/↓ para navegar, vista previa en directo
- Pin na parte superior ou cambiar a pantalla completa sen bordas que cobre o monitor de destino; topmost mantido cada 200 ms
- A vista previa de Windows 2.1 engade ocultar-a bandexa, restaurar desde a bandexa, minimizar e enviar ao fondo
- Mostrar ou ocultar opcionalmente as ventás auxiliares; os títulos e visualizacións das ventás permanecen locais e nunca se gardan nin cargan

## Comezo rápido

Windows: descarga `WindowPin.exe` ou o instalador de [Releases] ((https://github.com/ZTOLH/WindowPin/releases) e executa-lo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM required):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Preme `Esc` dúas veces dentro de 0,6 s para desafinar e volver ao selector; en Windows, fai clic co botón dereito no icono da bandexa para saír.

## Requisitos

Windows 10/11 con.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e fontes CJK.

## Notas

- Os binarios de Windows e o instalador non están asinados; verifique SHA-256. Non se engade ningunha entrada de inicio ou servizo de fondo.
- Linux soporta só sesións X11; as ventás nativas de Wayland non poden ser controladas.

## Licencias e créditos

Ver os avisos do repositorio; construír scripts e probas: `build-windows.ps1`, `build-linux.sh`.

---

Para máis detalles, capturas de pantalla e documentación completa, consulte o [Completo README en chino simplificado](../../../README.md)


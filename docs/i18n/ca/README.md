[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Eina per posar finestres en posició superior

Seleccioneu una finestra per número o títol i premeu Enter per mantenir-la en posició superior. Inclou fullscreen sense borde i restaura la finestra seleccionada amb un doble Esc dins de 0,6 s. Disponible per a Windows i Linux X11.

## Característiques

- Selecció per índex, títol o nom de l'aplicació; Ctrl+F per cercar, F5 per actualitzar, ↑/↓ per navegar, vista en temps real
- Posar en posició superior o canviar a fullscreen sense borde que cobri el monitor de la finestra seleccionada; la posició superior es manté cada 200 ms
- La versió 2.1 de Windows afegit: ocultar a la barra d'icons, restaurar des de la barra d'icons, minimitzar i enviar a dalt
- Opcionalment mostrar o ocultar finestres d'ajuda; els títols i previsió de les finestres es mantenen locals i mai es guarden ni s'envien

## Un començament ràpid

Windows: descarregui `WindowPin.exe` o l'instal·lador des de [Releases](https://github.com/ZTOLH/WindowPin/releases) i executi-ho.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM necessari):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Premeu `Esc` dues vegades dins de 0,6 s per desfer la pinatge i tornar a la selecció; al Windows, feu clic dret sobre l'icona de la barra per sortir.

## Requisits

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i fonts CJK

## Notes

- Els binaris i l'instal·lador per a Windows són sense signatura; verifica el SHA-256. No es crea cap entrada de inici ni servei en fons.
- Linux només supporta sessions X11; no es poden controlar finestres natives Wayland.

## Licència i crèdits

Veure les notificacions del repositori; els scripts d'execució i proves: `build-windows.ps1`, `build-linux.sh`.

---

Per més detalls, captures d'escrí i documentació completa, consulteu el [Completa lectura simplificada xinesa](../../../README.md)


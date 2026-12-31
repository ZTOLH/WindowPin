[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Seleccioneu una finestra per nombre o títol i premeu Enter per mantenir-la a la part superior.

## Característiques

- Seleccioneu per índex, títol o nom de l'aplicació; Ctrl+F per buscar, F5 per actualitzar, ↑/↓ per navegar, vista prèvia en directe
- Pin a la part superior o canviar a pantalla completa sense bornes que cobreix el monitor objectiu; topmost mantingut cada 200 ms
- Windows 2.1 preview afegeix amagar-a-tray, restaurar des de la bandeja, minimitzar i enviar a baix
- Opcionalment mostrar o amagar les finestres d'ajut; els títols de les finestres i les previsions es mantenen locals i mai s'emmagatzemen ni es carregen

## Un començament ràpid

Windows: descarregueu `WindowPin.exe` o el programari d'instal·lació de [Releases] (((https://github.com/ZTOLH/WindowPin/releases) i executeu-lo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM requerit):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premeu `Esc` dues vegades dins de 0,6 s per desvincular-lo i tornar al selector; a Windows, feu clic amb el botó dret sobre l'icona de la bandeja per sortir.

## Requisits

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i fonts CJK.

## Notes

- Els binaris i instal·ladors de Windows no estan signats; comproveu SHA-256. No s'afegeix cap entrada d'inici o servei d'inventari.
- Linux només suporta sessions X11; les finestres natives de Wayland no es poden controlar.

## Licència i crèdits

Vegeu els avisos del repositori; construir scripts i proves: `build-windows.ps1`, `build-linux.sh`.

---

Per més detalls, captures d'escrí i documentació completa, consulteu el [Completa lectura simplificada xinesa](../../../README.md)


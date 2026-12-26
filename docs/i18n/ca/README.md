[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Sempre a la part superior de l'eina de finestra

Selecciona una finestra per número o títol i premeu Enter per mantenir-la en la part superior. Incloue pantalla completa sense límits i restaura l'objectiu amb una doble premsa Esc en 0,6 s. Disponible per Windows i Linux X11.

## Característiques

- Seleccionar per index, títol o nom de l'aplicació; Ctrl+F per a la recerca, F5 per a la actualització, ↑/↓ per navegar, vista d'avant en viu
- Pin en la part superior o canviar a pantalla completa sense límit que cobreixi el monitor objectiu; mantingut maximament cada 200 ms
- Windows 2.1 preview addiciona ocultar-a-placa, restaurar de placa, minimitzar i enviar-a-país
- Opcionalment mostrar o ocultar les finestres auxiliars; els títols de les finestres i les previs d'obra es mantenen locals i mai s'estalven o submeten

## Un començament ràpid

Windows: descarregueu `WindowPin.exe` o l'instal·lador des de [Releases](https://github.com/ZTOLH/WindowPin/releases) i executar-lo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composta WM requerida):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premere `Esc` dues vegades en un període de 0,6 s per desinstalar-se i tornar al selector; a Windows, clic amb el botó dret sobre l'icona del tall per sortir.

## Requisits

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i fonts CJK.

## Notes

- Windows binaries i instal·lador no estan signats; verifiqui SHA-256. No s'afegeix entrada de arrancament o servei d'esfondrament.
- Linux només dóna suport a sessions X11; les finestres Wayland natives no es poden controlar.

## Licència i crèdits

Vegeu avisos de repositori; scripts i proves de construcció: `build-windows.ps1`, `build-linux.sh`.

---

Per més detalls, captures d'escrí i documentació completa, consulteu el [Completa lectura simplificada xinesa](../../../README.md)


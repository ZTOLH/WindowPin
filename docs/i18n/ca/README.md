[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Eina de la finestra sempre a la part superior

Trieu una finestra per número o títol i premeu Intro per mantenir-la a la part superior. Inclou pantalla completa sense vores i restaura l'objectiu amb una doble pressió d'Esc en 0,6 s. Disponible per a Windows i Linux X11.

## Característiques

- Seleccioneu per índex, títol o nom de l'aplicació; Ctrl+F per cercar, F5 per actualitzar, ↑/↓ per navegar, previsualització en directe
- Fixeu-vos a la part superior o canvieu a la pantalla completa sense vores que cobreix el monitor objectiu; superior es manté cada 200 ms
- La vista prèvia de Windows 2.1 afegeix amagar a la safata, restaurar des de la safata, minimitzar i enviar a la part inferior
- Opcionalment, mostra o amaga les finestres d'ajuda; els títols de les finestres i les previsualitzacions es mantenen locals i mai es desen ni es pengen

## Un començament ràpid

Windows: descarregueu `WindowPin.exe` o l'instal·lador des de [Versions](https://github.com/ZTOLH/WindowPin/releases) i executeu-lo.
Linux x86-64 / X11 (es requereix GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premeu `Esc` dues vegades en 0,6 s per desenganxar i tornar al selector; a Windows, feu clic amb el botó dret a la icona de la safata per sortir.

## Requisits

Windows 10/11 amb.NET Framework 4.x; Tipus de lletra Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK.

## Notes

- Els binaris i l'instal·lador de Windows no estan signats; verificar SHA-256. No s'afegeix cap entrada d'inici ni servei de fons.
- Linux només admet sessions X11; les finestres natives de Wayland no es poden controlar.

## Licència i crèdits

Vegeu els avisos del repositori; crear scripts i proves: `build-windows.ps1`, `build-linux.sh`.

---

Per més detalls, captures d'escrí i documentació completa, consulteu el [Completa lectura simplificada xinesa](../../../README.md)


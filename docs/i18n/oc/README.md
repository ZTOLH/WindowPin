[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Instrument de fenèstra sempre sus lo cap

Seleccionar una finèstra per nombre o títol e pressionar Enter per la mantenir en naut. Incluís un fullscreen sens frontièra e restaura la tòca amb una dobla pressa Esc dins 0,6 s. Disponible per Windows e Linux X11.

## Caracteristicas

- Seleccionar per index, títol o nom de l'aplicacion; Ctrl+F per cercar, F5 per refrescar, ↑/↓ per navegar, preview en viu
- Pin en naut o cambiar a l'ecran complet sens frontièra que cobrís lo monitor objectiu; maximala mantenguda cada 200 ms
- Windows 2.1 preview agrega hide-to-tray, restaure de tray, minimiza e manda-to-bottom
- Foguèt opcional mostrar o amagar las fenèstras auxiliaras; los títols de las fenèstra e las previus demòran localizats e son pas mai salvats o cargats

## Començament rapid

Windows: descargar `WindowPin.exe` o l'installator de [Releases](https://github.com/ZTOLH/WindowPin/releases) e lo far executar.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM requisit):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Prèsi `Esc` dos còps dins 0,6 s per despinar e tornar al picker; sus Windows, clicatz amb la dreta sus l'icona de la plaqueta per sortir.

## Requèstas

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e CJK fonts.

## Notas

- Los binaris de Windows e l'installator son pas signats; verificar SHA-256. Pas d'entrada de començament o servici de fons es agrecat.
- Linux pren en carga solament las sessions X11; las fenèstras nativas de Wayland son pas contrarotladas.

## Licéncia e credits

Veire las notificacions del repositòri; construccion de scripts e tests: `build-windows.ps1`, `build-linux.sh`.

---

Per mai de detalhs, caps d'escrans e documentacion complèta, véder lo [Completa README chinesa simplificada](../../../README.md)


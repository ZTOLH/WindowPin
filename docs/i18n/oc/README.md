[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Aisina de fenèstra totjorn en naut

Causissètz una fenèstra per numèro o títol e quichatz Entrada per la gardar en naut. Inclutz l'ecran complet sens bòrd e restaura la tòca amb una pression Esc dobla dins 0,6 s. Disponible per Windows e Linux X11.

## Caracteristicas

- Seleccionatz per index, títol o nom de l'aplicacion; Ctrl+F per cercar, F5 per actualizar, ↑/↓ per navegar, apercebut en dirècte
- Fixatz en naut o passatz a l'ecran complet sens bòrd que cobrís lo monitor cibla; lo mai naut mantengut cada 200 ms
- L'apercebut de Windows 2.1 apond l'amagatge dins la safata, la restauracion dempuèi la safata, la minimizacion e l'enviament en bas
- Facultativament afichar o amagar las fenèstras d'ajuda; los títols de fenèstra e las apercebuts demòran locals e son pas jamai enregistrats o mandats

## Començament rapid

Windows: telecargatz `WindowPin.exe` o l'installador dempuèi [Releases](https://github.com/ZTOLH/WindowPin/releases) e executatz-lo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM requerit):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Quichatz `Esc` dos còps dins 0,6 s per desfichar e tornar al selector; sus Windows, clicatz amb lo boton drech sus l'icòna de la safata per sortir.

## Requèstas

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e poliças CJK.

## Notas

- Los binaris e l'installador de Windows son pas signats; verificar SHA-256. Cap d'entrada d'aviada o de servici de fons es pas apondut.
- Linux pren en carga las sesilhas X11 solament; las fenèstras Wayland nativas pòdon pas èsser contrarotladas.

## Licéncia e credits

Veire los avís de depaus; construccion d'escripts e de tèsts: `build-windows.ps1`, `build-linux.sh`.

---

Per mai de detalhs, caps d'escrans e documentacion complèta, véder lo [Completa README chinesa simplificada](../../../README.md)


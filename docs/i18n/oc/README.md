[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Outil de fenèstra totjorn en naut

Seleccionatz una fenèstra per numèro o títol e pressionatz Enter per la gardar en naut. Inclutz un ecran complet sens bòrdas e torna a l'objectiu amb una dobla pression Esc dins 0,6 s. Disponible per Windows e Linux X11.

## Caracteristicas

- Seleccionatz per l'indèx, lo títol o lo nom de l'aplicacion; Ctrl+F per cercar, F5 per refrescar, ↑/↓ per navegar, vista d'abans
- Pin sus naut o cambiar a ecran complet sens bòrdas cobrissent lo monitora de destinacion; mantengut totjorn mai naut cada 200 ms
- Windows 2.1 preview apond escondir-a-tray, restaurar dempuèi tray, minimizar e mandar a bas
- Opcionalament mostrar o amagar las fenèstras d'ajuda; los títols de fenèstra e las previsions demòran localas e son pas jamai enregistradas ni cargadas

## Començament rapid

Windows: descarga `WindowPin.exe` o l'installaire de [Releases](https://github.com/ZTOLH/WindowPin/releases) e lo fonciona.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH que compausa WM es necessari):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Prenètz `Esc` dos còps dins 0,6 s per desfendre e tornar al picador; sus Windows, clicatz amb lo boton drech sus l'icòna de la baqueta per sortir.

## Requèstas

Windows 10/11 amb.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e CJK fonts.

## Notas

- Los binaris e installaire de Windows son pas signats; verificatz SHA-256.
- Linux sosten solament las sessions X11; las fenèstras Wayland nativas pòdon pas èsser contrarotladas.

## Licéncia e credits

Vejatz las notificacions del repositori; bastir de scripts e tèsts: `build-windows.ps1`, `build-linux.sh`.

---

Per mai de detalhs, caps d'escrans e documentacion complèta, véder lo [Completa README chinesa simplificada](../../../README.md)


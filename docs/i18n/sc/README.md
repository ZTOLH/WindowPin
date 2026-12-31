[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Istùdiu de finestrada semper in su cima

Select a window by number or title and press Enter to keep it on top. Include borderless fullscreen and restores the target with a double Esc press in 0.6 s. Disponible for Windows and Linux X11.

## Caraterìsticas

- Select by index, title or app name; Ctrl+F to search, F5 to refresh, ↑/↓ to navigate, live preview
- Pin in su prus o mudare a s'iscrenu cumpletu sena cunfrontu chi coprat su monitor de destinu; mantenuu in su prus ogni 200 ms
- Windows 2.1 preview at agiuntu su cache a sa bandeja, restauradu dae sa bandeja e minimadu
- In manera opzionale ammustrare o iscobèrrere finestros de assistente; sos tìtulos e sas antevisas de sa finestra sunt localizadas e non sunt mai salvados o carrigados

## Comintzu de s'isperimentu

Windows: scaricare `WindowPin.exe` o s'installatore dae [Releases](https://github.com/ZTOLH/WindowPin/releases) e esecutare.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositzione WM netzessàriu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Presione `Esc` duas bortas in 0,6 segundos pro s'impinnare e torrare a su picker; in Windows, clicca a destra subra de s'icona de sa pratza pro partire.

## Requisitos

Windows 10/11 cun.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e is fuentes CJK.

## Notas

- Is binàrios de Windows e s'installatore sunt non firmados; verificare SHA-256. Non si at agiuntu servìtziu de cumintzu o de fundamentu.
- Linux sustentat solu sas sesiones X11; is finestras nativas de Wayland non podent èssere controlladas.

## Licèntzia e creditos

Vede annùntzios de repositoriu; script e test de costrutzione: `build-windows.ps1`, `build-linux.sh`.

---

Pro prus detàllios, iscranes e documentatzione cumpleta, agatare su [Completa Lìtera de su chinesu simplificadu](../../../README.md)


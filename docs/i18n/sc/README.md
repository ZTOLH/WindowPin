[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Allways-on-Top Window Tool

Iscàrriga una ventana pro nùmeru o tìtulu e premet Enter pro la mantènnere in artu. Includet ischermu cumpletu sena làcanas e torrat a su bersàgiu cun una doppia pressione Esc intro de 0,6 s. Disponìbile pro Windows e Linux X11.

## Caraterìsticas

- Seletzione pro inditzu, tìtulu o nùmene de s'aplicatzione; Ctrl+F pro chircare, F5 pro agiornare, ↑/↓ pro navigare, anteprima in direta
- Pin in artu o cambiai a totu s'ischermu chene bordas chi cobert su monitor de sa punna; su prus artu si mantenet ogni 200 ms
- S'anteprima de Windows 2.1 agiunghet s'isconder-a-tray, su ristabilire dae tray, su minimizare e s'imbiare-a-bottom
- Mòstra o oculta is ventanas de agiudu; sos tìtulos e sas anteprimas abarrant locales e non sunt mai sarvados o carrigados

## Comintzu de s'isperimentu

Windows: iscarrighe `WindowPin.exe` o s'installadore dae [Releases] (((https://github.com/ZTOLH/WindowPin/releases) e esecutade·lu.
Linux x86-64 / X11 (GTK 3.24, XComposite, est netzessàriu su WM de cumpositzione EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premere `Esc` duas bortas in intro de 0,6 s pro isblocare e torrare a su seletzionadore; in Windows, clicca cun sa manu dereta subra de s'icona de su tray pro essire.

## Requisitos

Windows 10/11 cun.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e tipos de iscritura CJK.

## Notas

- Sos binàrios de Windows e s'installadore non sunt firmados; verificare SHA-256.
- Linux suportat solu sessiones X11; sas ventanas Wayland nativas non podent èssere controlladas.

## Licèntzia e creditos

Cfr. sas notìficas de su repositoriu; iscriptos e proas: `build-windows.ps1`, `build-linux.sh`.

---

Pro prus detàllios, iscranes e documentatzione cumpleta, agatare su [Completa Lìtera de su chinesu simplificadu](../../../README.md)


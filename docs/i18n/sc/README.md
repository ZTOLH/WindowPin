[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ All-on-Top Window Tool (Unu istrumentu pro abèrrere semper in artu)

Iscàrriga una finestra segundu su nùmeru o su tìtulu e premet Enter pro la mantènnere in artu.

## Caraterìsticas

- Si podet seberare segundu s'inditzu, su tìtulu o su nùmene de s'aplicatzione; Ctrl+F pro chircare, F5 pro agiornare, ↑/↓ pro navigare, anteprima in direta
- Pin in artu o cambiai a totu s'ischermu chene bordas chi cobert su monitor de sa punna; su prus artu si mantenet ogni 200 ms
- Windows 2.1 preview agiunghet su hide-to-tray, restore from tray, minimize e send-to-bottom
- Mostra o oculta is ventanas de agiudu; sos tìtulos e sas anteprimas de sas ventanas abarrant locales e non sunt mai sarvados o carrigados

## Comintzu de s'isperimentu

Windows: iscarrigare `WindowPin.exe` o s'installadore dae [Releases] (((https://github.com/ZTOLH/WindowPin/releases) e esecutare.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH cun WM de cumpositzione rechertu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premere `Esc` duas bortas intro de 0,6 s pro isfregare e torrare a su seletzionadore; in Windows, clicca cun sa manu dereta subra s'icona de sa tray pro essire.

## Requisitos

Windows 10/11 cun.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e sos tipos de iscritura CJK.

## Notas

- Sos binàrios de Windows e s'installadore non sunt firmados; verificare SHA-256.
- Linux suportat solu sessiones X11; sas ventanas Wayland no podent èssere controlladas.

## Licèntzia e creditos

V. Avisos de repositoriu; iscriptas e proas de cumpiladura: `build-windows.ps1`, `build-linux.sh`.

---

Pro prus detàllios, iscranes e documentatzione cumpleta, agatare su [Completa Lìtera de su chinesu simplificadu](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Strumentu di finestra sempre in cima

Sceglite una finestra per numeru o titulu è appughjà Enter per mantene in cima. Include fullscreen senza frontiere è restaurà u target cù una doppia pressa Esc in 0,6 s. Disponibile per Windows è Linux X11.

## Carattiristichi

- Selezziunate per indice, titulu o nome di l'app; Ctrl + F per circà, F5 per rinfriscà, ↑/↓ per navigà, vista previa in diretta
- Pin in cima o cambia à fullscreen senza frontiere chì copre u monitor di destinazione; u più altu mantene ogni 200 ms
- L'anteprima di Windows 2.1 aghjunghje l'hide-to-tray, restaurà da u tray, minimize è mandà à u fondu
- Opzionalmente mostra o nasconde Windows helper; I tituli di a finestra è i previews restanu lucali è ùn sò mai salvati o caricati

## Avviu rapidu

Windows: scaricate `WindowPin.exe` o l'installatore da [Releases](https://github.com/ZTOLH/WindowPin/releases) è eseguite.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM necessariu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` duie volte in 0,6 s per unpin è vultà à u picker; in Windows, cliccate right-click l'icona di a bandeja per esce.

## Riquisiti

Windows 10/11 cù.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH è fonti CJK.

## Note

- I binari di Windows è l'installatore ùn sò micca firmati; verificate SHA-256. Nisuna entrata di startup o serviziu di fondo hè aghjuntu.
- Linux supporta solu sessioni X11; Windows nativu Wayland ùn pò esse cuntrullati.

## Licenza e crediti

Vede l'avvisi di repository; custruisce scripts è testi: `build-windows.ps1`, `build-linux.sh`.

---

Pi cchiù dettagghi, screenshots e documentazzioni cumpleta, vidi u situ web di [README Cinisi Simplificatu Completu](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · **Italiano** · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — finestra sempre in primo piano

Scegli una finestra per numero o titolo e premi Invio per mantenerla sempre in primo piano. Include la modalità schermo intero senza bordi e il ripristino con doppio Esc entro 0,6 s. Versioni per Windows e Linux X11.

## Funzionalità principali

- Selezione per indice, titolo o app; Ctrl+F cerca, F5 aggiorna, ↑/↓ naviga, anteprima in tempo reale
- Fissaggio in primo piano o schermo intero senza bordi sul monitor della finestra; mantenuto ogni 200 ms
- L'anteprima di Windows 2.1 aggiunge riduci a vassoio, ripristina, minimizza e porta in secondo piano
- Mostra/nascondi finestre ausiliarie; titoli e anteprime restano solo locali

## Avvio rapido

Windows: scarica `WindowPin.exe` o il programma di installazione da [Releases](https://github.com/ZTOLH/WindowPin/releases) e avvialo.
Linux x86-64 / X11 (GTK 3.24, XComposite, WM con EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Premi `Esc` due volte entro 0,6 s per rimuovere il fissaggio e tornare all'elenco; su Windows esci dall'icona nel vassoio.

## Requisiti

Windows 10/11 con .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH e font CJK.

## Note

- I binari Windows non sono firmati: verifica lo SHA-256. Nessun avvio automatico né servizio in background.
- Linux supporta solo sessioni X11; le finestre Wayland native non sono gestibili.

## Licenza e crediti

Vedi le note nel repository; script di build: `build-windows.ps1`, `build-linux.sh`.

---

Per dettagli completi, screenshot e note tecniche, consultare [Documentazione completa in cinese](../../../README.md)

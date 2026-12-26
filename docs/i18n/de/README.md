[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · **Deutsch** · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Fenster immer im Vordergrund

Fenster per Nummer oder Titel auswählen und mit Enter immer nach vorn fixieren. Randloser Vollbildmodus und Rückkehr durch Doppel-Esc innerhalb von 0,6 s. Für Windows und Linux X11.

## Hauptfunktionen

- Auswahl per Index, Titel oder App-Name; Ctrl+F Suche, F5 Aktualisierung, ↑/↓ Navigation, Live-Vorschau
- Im Vordergrund fixieren oder randloser Vollbildmodus für den Zielmonitor; alle 200 ms erneut gesichert
- Windows 2.1 Preview: in den Tray ablegen, wiederherstellen, minimieren und nach hinten senden
- Hilfsfenster ein-/ausblenden; Fenstertitel und Vorschauen bleiben lokal und werden nie gespeichert oder hochgeladen

## Schnellstart

Windows: `WindowPin.exe` oder Installer aus [Releases](https://github.com/ZTOLH/WindowPin/releases) laden und starten.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH-fähiger WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` zweimal innerhalb von 0,6 s hebt die Fixierung auf und öffnet die Liste; unter Windows über das Tray-Symbol beenden.

## Systemanforderungen

Windows 10/11 mit .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH und CJK-Schriften.

## Hinweise

- Windows-Dateien sind nicht codesigniert — bitte SHA-256 prüfen. Kein Autostart und kein Hintergrunddienst.
- Linux unterstützt nur X11-Sitzungen; native Wayland-Fenster lassen sich nicht steuern.

## Lizenz und Nachweise

Siehe Hinweise im Repository; Build-Skripte: `build-windows.ps1`, `build-linux.sh`.

---

Alle Details, Screenshots und technische Hinweise finden Sie in [Vollständige chinesische Dokumentation](../../../README.md)

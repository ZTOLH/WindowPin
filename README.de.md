[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · **Deutsch** · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Alle Details, Screenshots und technische Hinweise finden Sie in [Vollständige chinesische Dokumentation](README.md)

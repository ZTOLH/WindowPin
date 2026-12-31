[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Igikoresho c'idirisha kiguma kiri hejuru

Hitamwo idirishya ukurikije inomero canke izina ry'igihimba hanyuma ukande Enter kugira ugume hejuru. Harimwo isura yuzuye itagira imipaka kandi igarukana ico ugiye gukorako ukoresheje igikoresho ca Esc incuro zibiri mu masegonda 0.6.

## Ibimenyetso

- Hitamwo ukurikije index, title canke izina rya app; Ctrl+F kugira ushakishe, F5 kugira uhindure, ↑/↓ kugira urondere, live preview
- Nushire ku giharuro canke uhindure ukoreshe igiharuro c'inyuma kigizwe n'ibice vy'inyuma bipfukisha igikoresho uriko urarondera; ikiharuro co hejuru gisanzwe gikoreshwa incuro 200
- Windows 2.1 ibanza kwongerako ukwihisha-ku-gushira, kugarura kuva ku gashirukabute, kugabanya no kurungika hasi
- Ubishatse urashobora kwerekana canke guhisha amadirisha afasha; amazina y'amadirisha n'ivyerekanwa imbere y'igihe biguma mu karere kandi ntibigenda bizigurwa canke ngo vyinjizwe

## Gutangura ningoga

Windows: kura `WindowPin.exe` canke installer kuri [Releases](https://github.com/ZTOLH/WindowPin/releases) hanyuma uyitanguze.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH igizwe na WM ikenewe):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Fyonda `Esc` incuro zibiri mu masegonda 0.6 kugira ngo ukureho uruzitiro maze usubire ku rutonde rw'ibikenewe; kuri Windows, ufyonde iburyo kw'ikimenyetso c'igicapo kugira usohoke.

## Ibisabwa

Windows 10/11 hamwe na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH na CJK.

## Amanota

- Windows binaries na installer ni unsigned; verify SHA-256. No startup entry or background service is added.
- Linux ishigikira X11 sessions gusa; windows z'imvukira za Wayland ntizishobora kugenzurwa.

## Urutonde rw'ibitabu vy'umutsindo

Raba amabwirizwa y'ububiko; kwubaka inyandiko n'ibigeragezo: `build-windows.ps1`, `build-linux.sh`.

---

Ushaka kumenya n'ibindi, amafoto y'icaduka be n'ibitabu vy'ido n'ido, raba [INKURU Y'IGICHINESE YORONDIWE mu buryo bworoshe](../../../README.md)


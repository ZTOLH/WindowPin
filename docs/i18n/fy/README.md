[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindePin — Tool foar ‘t eet-gein winde

Kies in winde op ‘t nummer of titel en druk Enter om ‘t op ‘t bovenste te hâlde. Bie de borderless fullscreene en herstelt de doel winde mei dwaal Esc binnen 0.6 s. Tegewoart for Windows en Linux X11.

## Funksjes

- Kies op indeks, titel of appnaam; Ctrl+F te zoekje, F5 te verfrisje, ↑/↓ te navigeere, live preview
- Pin op ‘t bovenste of wèrde oonder de borderless fullscreene op ‘t doelmonitoer; de bovenste hâldt elke 200 ms
- Windows 2.1 preview veur 't verberge in tray, herstel út tray, minimaliseer en stèn oonder
- Optioneel zien of verberge heeplin winde; winde-titels en previews blyve lokal en wèrde nooit besjouw of opgeleve

## Snelstart

Windows: laad `WindowPin.exe` of de installer vaan [Releases](https://github.com/ZTOLH/WindowPin/releases) en runne.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM vereist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk `Esc` twaals binnen 0.6 s om te onpinne en te gein de picker; op Windows, kliks rechts op de tray-icoon om te sliep.

## Fersiken

Windows 10/11 mei.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK fonts.

## Notysje

- Windows binarie en installer is ondertekend; kontroleer SHA-256. Gein start-up inlog of achtergrond dienst is toegevoegd.
- Linux stuet X11 sessies sje; native Wayland winne kan neet gecontroleerd.

## Lisinsje en tankbewiis

Zie repository berjier; bouw skript en test: `build-windows.ps1`, `build-linux.sh`.

---

Foar mear details, skermfoljekopyen en folsleine dokumintaasje sjoch de [Folslein ienfâldich Sjineesk READMEName](../../../README.md)


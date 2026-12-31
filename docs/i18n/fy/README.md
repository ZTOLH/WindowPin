[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Always-on-Top Finster-ark

Kies in finster op nûmer of titel en druk op Enter om it boppe te hâlden. Omfettet folslein skerm sûnder grinzen en herstelt it doel mei in dûbele Esc-parse binnen 0,6 s. Beskikber foar Windows en Linux X11.

## Funksjes

- Selektearje op yndeks, titel of app namme; Ctrl+F om te sykjen, F5 om te ferfarskje, ↑/↓ om te navigearjen, live foarbyld
- Pin boppe of skeakelje nei grinsleaze folslein skerm dat de doelmonitor dekt; topmost ûnderhâlden elke 200 ms
- Windows 2.1-foarbyld foeget hide-to-tray ta, weromsette fan tray, minimalisearje en stjoer-nei-ûnder
- Opsjoneel helpfinsters sjen litte of ferbergje; finstertitels en foarbylden bliuwe lokaal en wurde nea bewarre of upload

## Snelstart

Windows: download `WindowPin.exe` as it ynstallearder fan [Releases] (https://github.com/ZTOLH/WindowPin/releases) en fier it út.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH gearstalde WM fereaske):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk twa kear op `Esc` binnen 0,6 s om los te meitsjen en werom te gean nei de picker; op Windows, klik mei de rjochter-klik op it ikoan yn 'e lade om út te gean.

## Fersiken

Windows 10/11 mei.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK lettertypen.

## Notysje

- Windows binaries en ynstallearder binne net ûndertekene; ferifiearje SHA-256. Gjin opstartyngong of eftergrûntsjinst wurdt tafoege.
- Linux stipet allinich X11-sesjes; native Wayland-finsters kinne net kontrolearre wurde.

## Lisinsje en tankbewiis

Sjoch repository meidielings; build skripts en tests: `build-windows.ps1`, `build-linux.sh`.

---

Foar mear details, skermfoljekopyen en folsleine dokumintaasje sjoch de [Folslein ienfâldich Sjineesk READMEName](../../../README.md)


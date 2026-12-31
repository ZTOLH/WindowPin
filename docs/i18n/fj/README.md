[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Dau-ena-teba ni katubaleka na iyaya

Digitaka e dua na katubaleka mai na naba se na itutu ka tabaka na Enter me maroroi tiko ena dela ni. E oka kina na fullscreen borderless kei na vakalesuya tale na takete vata kei na rua na Esc press ena loma 0.6 s. Sa vakarautaki tu me baleta na Windows kei na Linux X11.

## iTuvatuva

- Digidigi mai na idusidusi, itutu se yaca ni app; Ctrl+F me vakasaqaqara, F5 me vakavoui, ↑/↓ mo veilakoyaki, railesu bula
- Pin on top or switch to borderless fullscreen covering the target monitor; uppermost maintained every 200 ms (Vakamatautaki na kena e cake ena vei 200 na sekodi)
- Na railesuva ni Windows 2.1 e vakuria na vunitaki-ki-tray, vakalesuya mai na tray, vakalailaitaka sobu ka vakauta ki ra
- Ena rawa ni vakaraitaka se vunitaka na katubaleka ni veivuke; na yaca ni katubaleka kei na railesuva taumada e tiko ga ena vanua ka sega ni maroroi se vakau cake

## Tekivu totolo

Windows: lavetaka na `WindowPin.exe` se na installer mai na [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ka cicivaka.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM gadrevi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tabaka na `Esc` vakarua ena loma ni 0.6 s me unpin ka lesu tale ki na picker; ena katubaleka, kiliki-imatau na ivakatakilakila ni tray mo biubiu.

## Na ka e gadrevi

Windows 10/11 vata kei na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH kei na CJK ni ivakatakilakila.

## iVakamacala

- E sega ni saini na Windows binaries kei na installer; vakadeitaka na SHA-256. Sega ni dua na curu ni itekitekivu se veiqaravi ni ivakananumi e vakuri.
- Na Linux e tokona walega na X11 soqoni; sega ni rawa ni lewa na katubaleka ni Wayland.

## Laivani & iTaukei

Raica na itukutuku ni repository; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

Me ikuri ni ivakamacala, iyaloyalo kei na ivolatukutuku taucoko, raica na [WASE VAKARUA NI VOSA VAKAIVOLATABU](../../../README.md)


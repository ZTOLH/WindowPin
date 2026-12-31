[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Dau-ena-teba ni katubaleka iyaya

Digitaka e dua na katubaleka ena naba se na itutu ka tabaka na curu me maroroi tiko kina ena dela. E oka kina na fullscreen sega ni vakaiyalayala kei na restores na takete vata kei na rua Esc press ena loma 0.6 s. Sa vakarautaki tu me baleta na katuba leka kei na Linux X11.

## iTuvatuva

- Digitaka na idusidusi, yaca ni ulutaga se yaca ni app; Ctrl+F me vakasaqara, F5 me vakavoui, ↑/↓ mo veilakoyaki, railesu bula
- Pin ena cake se veisau ki na iyaloyalo taucoko ka sega ni vakaiyalayala e ubia na kena inaki na kena itabataba; topmost maroroi yadua 200 ms
- Na railesuva ni Windows 2.1 e vakuria na vunitaki-ki-tray, vakalesuya mai na tray, vakalailaitaka ka vakauta-ki-taudaku
- Ena rawa ni vakaraitaka se vunitaka na katubaleka ni veivuke; na yaca ni katubaleka kei na railesu ena tiko ga e loma ka sega ni maroroi se vakau cake

## Tekivu totolo

Windows: lavetaka na `WindowPin.exe` se na installer mai [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ka cicivaka.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM gadrevi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tabaka na `Esc` vakarua ena loma ni 0.6 s me unpin ka lesu tale ki na picker; ena katubaleka, kiliki matau na icake ni itutu me curu yani.

## Na ka e gadrevi

Windows 10/11 vata kei na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH kei CJK ni ivakatakilakila.

## iVakamacala

- Na Windows na binaries kei na installer e sega ni sainitaki; vakadeitaka na SHA-256. Sega ni dua na curu ni tekivu se veiqaravi ni background e vakuri.
- Na Linux e tokona ga na X11 veisoqoni; sega ni rawa ni lewa na katubaleka ni Wayland.

## Laivani & iTaukei

Raica na itukutuku ni repository; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

Me ikuri ni ivakamacala, iyaloyalo kei na ivolatukutuku taucoko, raica na [WASE VAKARUA NI VOSA VAKAIVOLATABU](../../../README.md)


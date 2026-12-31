[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alltaf efst í glugganum

Veldu glugga eftir númeri eða titli og ýttu á Enter til að halda henni efst. Inniheldur borderless fullscreen og endurheimtir markmið með tvöfalda Esc press innan 0.6 s. Fáanlegt fyrir Windows og Linux X11.

## Líkleikar

- Veldu eftir vísitölu, titli eða nafni app; Ctrl + F til að leita, F5 til að endurnýja, ↑ / ↓ til að sigla, lifandi forsýning
- Pin á top eða skipta yfir í borderless fullscreen sem nær markvörn; topmost viðhaldið hvert 200 ms
- Windows 2.1 forskoðun bætir falda-til-skífu, endurheimta úr skífu, lágmarka og senda til botns
- Valfrjálst að sýna eða fela hjálparglugga; gluggatitlar og forskoðanir verða staðbundnar og eru aldrei vistaðar eða hlaðnar upp

## Hraða byrjun

Windows: hlaða niður `WindowPin.exe` eða uppsetningarforritið frá [Releases](https://github.com/ZTOLH/WindowPin/releases) og keyra það.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH samsetja WM krafist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ýttu á `Esc` tvisvar innan 0,6 sekúndur til að afpinna og snúa aftur til valkera; í Windows skaltu hægri smella á töflu táknið til að fara út.

## Þörf

Windows 10/11 með.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK leturgerðir.

## Viðskiptablaði

- Windows binary og uppsetningarkerfi eru óundirritað; sannreyndu SHA-256. Ekkert upphafsefni eða bakgrunnsþjónusta er sett.
- Linux styður aðeins X11 fundir; innfæddum Wayland gluggum er ekki hægt að stjórna.

## Leyfingar og lán

Sjá upplýsingar um geymslur; smíða handrit og prófanir: `build-windows.ps1`, `build-linux.sh`.

---

Til að fá nánari upplýsingar, skjáskot og fullri heimildir sjá [Fullur einfaldur kínverski README](../../../README.md)


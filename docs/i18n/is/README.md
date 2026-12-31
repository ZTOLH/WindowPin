[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Alltaf-á-topp gluggatól

Veldu glugga eftir númeri eða titli og ýttu á Enter til að halda honum efst. Inniheldur rammalausan fullan skjá og endurheimtir markið með tvöföldu Esc-ýti innan 0,6 sek. Í boði fyrir Windows og Linux X11.

## Líkleikar

- Veldu eftir vísitölu, titli eða nafni forrits; Ctrl+F til að leita, F5 til að endurnýja, ↑/↓ til að fletta, sýnishorn í beinni
- Festu ofan á eða skiptu yfir í rammalausan allan skjá sem nær yfir markskjáinn; efst viðhaldið á 200 ms fresti
- Windows 2.1 forskoðun bætir við felum í bakka, endurheimtir úr bakka, lágmarkar og sendu til botns
- Sýna eða fela hjálparglugga valfrjálst; gluggatitlar og forskoðun eru staðbundin og eru aldrei vistuð eða hlaðið upp

## Hraða byrjun

Windows: halaðu niður `WindowPin.exe` eða uppsetningarforritinu frá [Releases](https://github.com/ZTOLH/WindowPin/releases) og keyrðu það.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH samsetning WM krafist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ýttu tvisvar á `Esc` innan 0,6 s til að losa og fara aftur í veljarann; í Windows, hægrismelltu á bakka táknið til að hætta.

## Þörf

Windows 10/11 með.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK leturgerðir.

## Viðskiptablaði

- Windows tvöfaldur og uppsetningarforrit eru óundirrituð; staðfestu SHA-256. Engin ræsingarfærsla eða bakgrunnsþjónusta er bætt við.
- Linux styður aðeins X11 lotur; Ekki er hægt að stjórna innfæddum Wayland gluggum.

## Leyfingar og lán

Sjá tilkynningar um geymslu; smíða forskriftir og próf: `build-windows.ps1`, `build-linux.sh`.

---

Til að fá nánari upplýsingar, skjáskot og fullri heimildir sjá [Fullur einfaldur kínverski README](../../../README.md)


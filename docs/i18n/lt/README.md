[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# Visada ant viršutinės langos įrankis

Pasirinkite langą pagal numerį ar pavadinimą ir paspauskite Įvesti, kad jį laikytumėte viršūnėje.

## Įvairūs požymiai

- Pasirinkite pagal indekso, pavadinimą ar programos pavadinimą; Skelbkite F5 ieškoti, atnaujinti F5, parodyti ↑/↓ navigaciją, tiesioginį peržiūrą
- Įjungti į viršutinę arba perjungti prie viso skydo, kuris apima tikslinio monitorio; didžiausias išlaikomas kas 200 ms
- "Windows 2.1" išankstinė matoma prideda "skirt to tray", atkuria iš tray, sumažina ir siunčia į apačią
- Parodykite arba paslėpkite pagalbos langus; langų pavadinimai ir išankstiniai vaizdai lieka vietos, o niekada nėra išsaugoti ar įkelti

## Greitas pradžia

Windows: atsisiųskite `WindowPin.exe` arba įrenginį iš [Releases](https://github.com/ZTOLH/WindowPin/releases) ir paleiskite jį.
Linux x86-64 / X11 (pagal GTK 3.24, XComposite, EWMH kompone WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Spauskite `Esc` du kartus per 0,6 sekundę, kad atsiskyrtumėte ir grįžtumėte prie rinkiklio; "Windows" - dešinio spustelėkite dėžutės ikoną išvykti.

## Reikalavimas

Windows 10/11 su.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ir CJK rašytojai.

## Pastabos

- Windows binariniai ir instaliacijos įrenginiai nėra pasirašyti; patikrinkite SHA-256.
- Linux palaiko tik X11 sesijas; vietiniai Wayland langų negalima valdyti.

## Licencijos ir kreditai

Žr. duomenų saugyklos pranešimus; statybos skriptus ir bandymus: `build-windows.ps1`, `build-linux.sh`.

---

Daugiau informacijos, ekrano nuotraukų ir išsamios dokumentacijos galima rasti [Visas paprastesnis kinų kalbos skaitymas](../../../README.md)


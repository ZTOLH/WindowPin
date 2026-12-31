[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# „WindowPin“ – „Visada viršuje esantis lango įrankis“.

Pasirinkite langą pagal numerį arba pavadinimą ir paspauskite Enter, kad jis liktų viršuje. Apima visą ekraną be paraščių ir atkuria taikinį dvigubu Esc paspaudimu per 0,6 s. Galima naudoti „Windows“ ir „Linux X11“.

## Įvairūs požymiai

- Pasirinkite pagal indeksą, pavadinimą arba programos pavadinimą; Ctrl+F ieškoti, F5 atnaujinti, ↑/↓ naršyti, tiesioginė peržiūra
- Prisegti viršuje arba perjungti į visą ekraną be paraščių, dengiantį tikslinį monitorių; viršuje prižiūrimas kas 200 ms
- „Windows 2.1“ peržiūra prideda slėpimo į dėklą, atkuria iš dėklo, sumažina ir siunčia į apačią
- Pasirinktinai rodyti arba slėpti pagalbinius langus; langų pavadinimai ir peržiūros išlieka vietiniai ir niekada neišsaugomi arba neįkeliami

## Greitas pradžia

Windows: atsisiųskite `WindowPin.exe` arba diegimo programą iš [Releases] (https://github.com/ZTOLH/WindowPin/releases) ir paleiskite ją.
Linux x86-64 / X11 (reikalingas GTK 3.24, XComposite, EWMH kompozicinis WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Paspauskite `Esc` du kartus per 0,6 s, kad atsegtumėte ir grįžtumėte į rinkiklį; „Windows“ sistemoje dešiniuoju pelės mygtuku spustelėkite dėklo piktogramą, kad išeitumėte.

## Reikalavimas

Windows 10/11 su.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ir CJK šriftai.

## Pastabos

- „Windows“ dvejetainiai failai ir diegimo programa nepasirašyti; patikrinkite SHA-256. Paleisties įrašas ar foninė paslauga nepridedama.
- Linux palaiko tik X11 seansus; vietinių „Wayland“ langų negalima valdyti.

## Licencijos ir kreditai

Žr. saugyklos pranešimus; kurti scenarijus ir testus: `build-windows.ps1`, `build-linux.sh`.

---

Daugiau informacijos, ekrano nuotraukų ir išsamios dokumentacijos galima rasti [Visas paprastesnis kinų kalbos skaitymas](../../../README.md)


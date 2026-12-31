[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# "WindowPin" ⁇ Visada viršuje esantis langų įrankis

Pasirinkite langą pagal numerį arba pavadinimą ir paspauskite enter, kad jis liktų viršuje. Įtraukia be sienų visą ekraną ir atkuria tikslą per 0,6 sekundės du kartus paspaudę Esc. Galima naudoti Windows ir Linux X11.

## Įvairūs požymiai

- Pasirinkite pagal indeksą, pavadinimą arba programos vardą; Ctrl+F ieškoti, F5 atnaujinti, ↑/↓ naršyti, tiesioginis peržiūra
- Paspauskite ant viršaus arba pereikite į visą ekraną be ribos, apimančią tikslinio monitorio; viršutinė vertė išlaikoma kas 200 ms
- "Windows 2.1 preview" prideda paslėpti į dėžutę, atkurti iš dėžutės, sumažinti ir siųsti į apačią
- Galimybė parodyti ar paslėpti pagalbines langas; langų pavadinimai ir apžvalgos lieka vietiniai ir niekada nėra saugomi arba įkeliami

## Greitas pradžia

"Windows": atsisiųskite `WindowPin.exe` arba diegimo programą iš [Releases] (((https://github.com/ZTOLH/WindowPin/releases) ir paleiskite.
Linux x86-64 / X11 (reikalaujama GTK 3.24, XComposite, EWMH komponavimo WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Spauskite `Esc` du kartus per 0,6 s, kad ištaisytumėte ir grįžtumėte į rinkiklį; "Windows" sistemoje dešiniuoju mygtuku spustelėkite dėžutės piktogramą, kad išeitumėte.

## Reikalavimas

Windows 10/11 su.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ir CJK šriftų.

## Pastabos

- "Windows" binarinės ir diegimo programos yra nepasirašytos; patikrinkite SHA-256.
- Linux palaiko tik X11 sesijas; vietinių Wayland langų negalima valdyti.

## Licencijos ir kreditai

Žr. duomenų saugyklos pranešimus; kurti skriptus ir bandymus: `build-windows.ps1`, `build-linux.sh`.

---

Daugiau informacijos, ekrano nuotraukų ir išsamios dokumentacijos galima rasti [Visas paprastesnis kinų kalbos skaitymas](../../../README.md)


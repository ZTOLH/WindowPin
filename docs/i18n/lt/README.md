[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — visada viršutinės ekrano langų įrankis

Pasirinkite langą pagal numerį arba pavadinimą ir spauskite Enter, kad jis būtų visada viršutinėje pozicijoje. Sprendžia borderless pilnas ekranas ir atgauna tikslą per 0,6 s, spustindamas du kartus Esc. Pateikta Windows ir Linux X11 versijai.

## Įvairūs požymiai

- Pasirinkti pagal indeksą, pavadinimą ar programos pavadinimą; Ctrl+F – paieška, F5 – atnaujinimas, ↑/↓ – navigavimo, gyvybės priemonės
- Įdėti viršutinę arba permainoti į borderless pilną ekraną, kuri užtikrina tikslų monitorių; viršutinė pozicija išlaikoma kiekvieną 200 ms
- Windows 2.1 versijos apžvalga prideda paslėpti į šalį, atkurti iš šalies, mažinti ir siųsti į apačią
- Pateikti arba slėpti pagalbos langus; langų pavadinimai ir priemonės lieka vietinėse ir neverčiau saugomos ar įkeltas

## Greitas pradžia

Windows: atsisiųskite `WindowPin.exe` arba instaliatorių iš [Releases](https://github.com/ZTOLH/WindowPin/releases) ir paleiskite jį.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozicinės WM reikalinga):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Spauskite `Esc` du kartus per 0,6 s, kad atšauktumėte ir grąžintumėte į pasirinkimą; Windows, kairės spalvos ikonos paspaudimo, kad išeitumėte.

## Reikalavimas

Windows 10/11 su.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ir CJK šriftai.

## Pastabos

- Windows binarių ir įdiegimo programos nėra pasirašytos; patikrinkite SHA-255. Nėra pradžios įeigoje ar fone veikiančio programinio kūrinio.
- Linux palaiko tik X11 sesijas; natūralūs Wayland langai negali būti valdomi.

## Licencijos ir kreditai

Štai repositorijoje nurodyta informacija; konstravimo skriptai ir testai: `build-windows.ps1`, `build-linux.sh`.

---

Daugiau informacijos, ekrano nuotraukų ir išsamios dokumentacijos galima rasti [Visas paprastesnis kinų kalbos skaitymas](../../../README.md)


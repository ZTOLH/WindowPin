[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Instrument pentru menținerea ferestrei în prim-plan

Alege o fereastră după număr sau titlu și apasă Enter pentru a o menține în prim-plan. Include ecran complet fără chenar și restaurare prin dublu Esc în 0,6 s. Disponibil pentru Windows și Linux X11.

## Funcții principale

- Selectare după index, titlu sau nume de aplicație; Ctrl+F căutare, F5 reîmprospătare, ↑/↓ navigare, previzualizare live
- Fixare în prim-plan sau trecere la ecran complet fără chenar pe monitorul țintă; starea de prim-plan menținută la fiecare 200 ms
- Previzualizarea Windows 2.1 adaugă ascundere în bara de sistem, restaurare, minimizare și trimitere în fundal
- Ferestrele ajutătoare pot fi afișate sau ascunse; titlurile și previzualizările rămân locale și nu sunt niciodată salvate sau încărcate

## Pornire rapidă

Windows: descarcă `WindowPin.exe` sau pachetul de instalare de la [Releases](https://github.com/ZTOLH/WindowPin/releases) și rulează.
Linux x86-64 / X11 (necesită GTK 3.24, XComposite, WM cu compoziție EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Apasă `Esc` de două ori în 0,6 s pentru a defixa și a reveni la selector; pe Windows click dreapta pe iconița din bara de sistem pentru ieșire.

## Cerințe de sistem

Windows 10/11 cu .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH și fonturi CJK.

## Note

- Binarele și pachetul de instalare Windows nu sunt semnate; verifică SHA-256. Nu se adaugă intrare la pornire sau serviciu în fundal.
- Linux acceptă doar sesiuni X11; ferestrele native Wayland nu pot fi controlate.

## Licență și credite

Vezi notele din depozit; scripturi de compilare și teste: `build-windows.ps1`, `build-linux.sh`.

---

Pentru detalii complete, capturi de ecran și note tehnice, consultați [Documentație completă în chineză](../../../README.md)


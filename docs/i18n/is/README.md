[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alltaf á topp glugga tól

Veldu glugga eftir númer eða titli og ýttu á Enter til að halda henni uppi. Inniheldur landamótlaust fullskjá og endurreisir markmið með tvöföldum Esc þrýstingu innan 0,6 sek. Tilgengileg fyrir Windows og Linux X11.

## Líkleikar

- Veldu eftir vísitölu, titli eða app nafni; F5 til að endurnýja, F5 til ađ fara í gegnum, sýning á beinni
- Búnað á topp eða breyttu á fullskjá án mörk sem nær til markmiðunarstjóra; efst varðveitt á hverjum 200 ms
- Windows 2.1 formynd bætir við skjald-til-sjá, endurheimta frá sjá, minnka og senda niður
- Að valinu sýndu eða leitið hjálpartæki glugga; glugga titlar og forsýn verða staðbundin og eru aldrei vistað eða hlaðið upp

## Hraða byrjun

Windows: hlaða niður `WindowPin.exe` eða uppsetningsinn frá [Releases](https://github.com/ZTOLH/WindowPin/releases) og keyra hann.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH samsetningu WM krafist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Þrýstið á `Esc` tvisvar innan 0,6 sek. til að afspína og snúa aftur til valsins; á Windows, hægri smelltu á skálsmyndina til að fara út.

## Þörf

Windows 10/11 með.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH og CJK skrifrit.

## Viðskiptablaði

- Windows binary og uppsetjandi eru ósignað; staðfesta SHA-256. Engin upphafsköru eða bakgrunnshöfðing er bætt við.
- Linux styður aðeins X11 sessjónir; innfæddar Wayland gluggar geta ekki verið stjórnað.

## Leyfingar og lán

Sjá gögn um skráning; byggingarrit og próf: `build-windows.ps1`, `build-linux.sh`.

---

Til að fá nánari upplýsingar, skjáskot og fullri heimildir sjá [Fullur einfaldur kínverski README](../../../README.md)


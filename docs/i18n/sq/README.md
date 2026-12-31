[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Tools i përdorur për të kryer një fushë e gjatë

Zgjidhni një fushë duke përdorur numrin e saj ose titullin dhe bëni klikun në "Enter" për të kryer që të qëndron në të lartë. Përmbajnë full screen pa rreth dhe riprodhojnë fushën e dhënë me dy presion të "Esc" në 0.6 sekondë. Përdorim i përhershëm për Windows dhe Linux X11.

## Karakteristikat

- Zgjidhni duke përdorur indeksin, titullin ose emrin e aplikacionit; Ctrl+F për të kërkuar, F5 për të rikujtuar, ↑/↓ për navigim, vizija e veçantë
- Përdorimi i fushës në të lartë ose kryerje e full screen pa rreth që kryen përfshirjen e monitorit të cilin është dhënë; fusha e lartë mbahet në 200 ms
- Versioni 2.1 i Windows-së shton mundësinë e shkruar në fushë, riprodhimit nga fusha, minimizimit dhe përfshirjes së poshtëm
- Për të dhënë ose të marrë fushat e ndihmës; titulli i fushës dhe vizjat mbahen lokale dhe as nuk janë ruajtura apo shtypura

## Filloni shpejt

Windows: hyni në `WindowPin.exe` ose instaluesin nga [Releases](https://github.com/ZTOLH/WindowPin/releases) dhe kryeni.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM i nevojshëm):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Klikoni `Esc` dy herë në 0.6 sekondë për të marrë fushën dhe të kthehesh në zgjidhjen e parë; në Windows, klikoni me drejtimin e qendrës së fushës për të shkruar.

## Kërkesat

Windows 10/11 me.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dhe fontet CJK.

## Notat

- Binaret e Windows dhe installeri nuk janë në formë të shtuar; verifikoni SHA-256. Nuk është shtuar një hyrje në start ose një serbik i përbërë në mënyrë e fundit.
- Linuxi mbështet vetëm sesione X11; ndonjë rrethim i përbërë i Wayland nuk mund të kontrollohet.

## Licenca & Kredite

Shiko notifikimet e repositorit; skriptet e konstruimit dhe testet: `build-windows.ps1`, `build-linux.sh`.

---

Për më shumë detaje, fotografi të ekranit dhe dokumentim të plotë, shihni [README e plotë i Shqipërisë së Shqipshme](../../../README.md)


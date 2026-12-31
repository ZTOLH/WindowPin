[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Londawo eddirisa ng'eriko ennamba oba omutwe oguliko n'onyumya Enter okulisimba ku ntikko. Erimu ekitundu ekijjuvu nga tekirina nsalo era lizzaawo ekigendererwa ng'oyiiya Esc emirundi ebiri mu 0.6 s. Libeerawo ku Windows ne Linux X11.

## Ebintu

- Londa okusinziira ku index, omutwe oba erinnya lya app; Ctrl+F okunoonya, F5 okuzza obuggya, ↑/↓ okutambuza, live preview
- Pini ku ntikko oba kkakkanya ku kifaananyi ekiriko byonna nga tekiriiko nsalo ekibikkako omulabirizi w'ekigendererwa; waggulu ennyo kikuumibwa buli 200 ms
- Windows 2.1 preview eyongerako okwekweka-ku tray, okuzzaawo okuva ku tray, okukendeeza n'okusindika wansi
- Okulaga oba okukweka amadirisa ag'omuyambi; emitwe gy'amadirisa n'ebifaananyi ebisooka bibeera bya wano era tebisobola kuterekebwa oba kusindikibwa

## Okutandika Amangu

Windows: download `WindowPin.exe` or the installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) era ogitambuze.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM yeetaagisa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ppa `Esc` emirundi ebiri mu ssaawa 0.6 okuggyawo n'okudda ku ky'okulonda; ku Windows, kozesa kkono ku kabonero ka tray okufuluma.

## Ebisaanyizo

Windows 10/11 ne.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH n'ebiwandiiko bya CJK.

## Ebimu ku byo

- Windows binaries ne installer tebinnyonnyoddwa; kakasa SHA-256. Tewali kuyingira mu kutandika oba buweereza bw'enkyukakyuka.
- Linux eyamba X11 sessions zokka; amadirisa g'omu Wayland tegasobola kulagibwa.

## License & Credits

Laba ebiwandiiko by'ebitabo; okuzimba ebiwandiiko n'okugezesa: `build-windows.ps1`, `build-linux.sh`.

---

Okumanya ebisingawo, ebifaananyi by'ekizikiza n'ebitabo byonna, laba [ENKULU EY'OBUCHINJA Obwanguyiddwa](../../../README.md)


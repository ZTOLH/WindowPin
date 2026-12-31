[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ekikozesebwa mu Madirisa Bulijjo-ku-Waggulu

Londa eddirisa ng'eriko ennamba oba omutwe era onyweze Enter okulitwala waggulu. Erimu ekiralu ekijjuvu nga tekirina nsalo ate n'eddira ekigendererwa ng'onywezezza Esc emirundi ebiri mu ssaawa 0.6. Liweebwayo ku Windows ne Linux X11.

## Ebintu

- Londa okusinziira ku index, omutwe oba erinnya ly'ekikopo; Ctrl+F okunoonya, F5 okuzza obuggya, ↑/↓ okutambuza, ekitundu eky'omu maaso
- Pin ku ntikko oba kkakkanya ku fullscreen nga tolina nsalo ezisaako ekitundu ky'ekigendererwa; waggulu ennyo kukuumibwa buli 200 ms
- Windows 2.1 preview eyongera okubikka ku tray, okuzzaawo okuva mu tray, okukendeeza n'okuweereza wansi
- Okulaga oba okukweka amadirisa ag'omuyambi; emitwe gy'amadirisa n'ebifaananyi ebisooka bibeera bya wano era tebisobola kuterekebwa oba kusindikibwa

## Okutandika Amangu

Windows: download `WindowPin.exe` oba installer okuva ku [Releases](https://github.com/ZTOLH/WindowPin/releases) era ogitambuze.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM yeetaagisa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ppa `Esc` emirundi ebiri mu ssaawa 0.6 okuggya n'okudda ku mukolo gw'okusala; ku Windows, kozesa kkono ku kabonero k'ekibbo okufuluma.

## Ebisaanyizo

Windows 10/11 ne.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ne CJK ebiwandiiko.

## Ebimu ku byo

- Windows binaries ne installer tebyasayinzibwa; kakasa SHA-256. Tewali kuyingira mu kutandika oba buweereza bw'omu ttaka obuyongerwako.
- Linux ekubiriza X11 sessions zokka; amadirisa g'omu Wayland tegasobola kufuga.

## License & Credits

Laba eby'okwanjula; okuzimba ebiwandiiko n'ebigezo: `build-windows.ps1`, `build-linux.sh`.

---

Okumanya ebisingawo, ebifaananyi by'ekizikiza n'ebitabo byonna, laba [ENKULU EY'OBUCHINJA Obwanguyiddwa](../../../README.md)


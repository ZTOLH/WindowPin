[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ablak mindig elöl tartása

Válasszon ablakot sorszám vagy cím alapján, és nyomja meg az Entert, hogy elöl tartsa. Tartalmaz keret nélküli teljes képernyőt és 0,6 s-on belüli dupla Esc-cel történő visszaállítást. Windowsra és Linux X11-re elérhető.

## Fő funkciók

- Választás index, cím vagy alkalmazásnév szerint; Ctrl+F keresés, F5 frissítés, ↑/↓ navigáció, élő előnézet
- Elöl rögzítés vagy keret nélküli teljes képernyő a célmonitoron; a legfelső állapot 200 ms-onként fenntartva
- A Windows 2.1 előnézet tálcára rejtést, onnan visszaállítást, minimalizálást és háttérbe küldést ad hozzá
- A segédablakok megjeleníthetők vagy elrejthetők; az ablakcímek és előnézetek helyben maradnak, sosem mentődnek vagy töltődnek fel

## Gyors indítás

Windows: töltse le a `WindowPin.exe` fájlt vagy a telepítőt a [Releases](https://github.com/ZTOLH/WindowPin/releases) oldalról, és futtassa.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozíciós WM szükséges):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Nyomja meg kétszer az `Esc`-t 0,6 s-on belül a rögzítés feloldásához és a választóhoz való visszatéréshez; Windowson jobb kattintással a tálcaikonra léphet ki.

## Rendszerkövetelmények

Windows 10/11 .NET Framework 4.x-szel; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH és CJK betűtípusok.

## Megjegyzések

- A Windows binárisok és a telepítő nincsenek aláírva; ellenőrizze a SHA-256-ot. Nem kerül hozzá indítási bejegyzés vagy háttérszolgáltatás.
- Linux csak X11-munkameneteket támogat; natív Wayland-ablakok nem vezérelhetők.

## Licenc és köszönetnyilvánítás

Lásd a tároló megjegyzéseit; buildszkriptek és tesztek: `build-windows.ps1`, `build-linux.sh`.

---

A részletekért, képernyőképekért és műszaki megjegyzésekért lásd [Teljes kínai dokumentáció](../../../README.md)


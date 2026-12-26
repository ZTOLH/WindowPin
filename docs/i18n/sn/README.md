[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Nguva Dzose-Pamusoro Window Chishandiso

Sarudza hwindo nenhamba kana zita uye tinya Enter kuti urambe uri pamusoro. Inosanganisira isina muganho yakazara skrini uye inodzorera chinangwa neakapetwa kaviri Esc kumanikidza mukati me0.6 s. Inowanikwa yeWindows neLinux X11.

## Zvinhu

- Sarudza neindekisi, zita kana zita reapp; Ctrl+F kutsvaga, F5 yekuvandudza, ↑/↓ yekufambisa, live preview
- Pinda pamusoro kana kuti chinja kune isina muganhu yakazara skrini inovhara tarisiro yekutarisa; yepamusoro inoramba ichichengetwa yega yega 200 ms
- Windows 2.1 preview inowedzera hide-to-tray, kudzorera kubva tray, kuderedza uye kutumira pasi
- Sarudza kuratidza kana kuvanza windows yeanobatsira; mazita emahwindo uye maonero ekutanga anoramba aripo uye haamboponeswi kana kuiswa

## Kutanga Nokukurumidza

Windows: dhawunirodha `WindowPin.exe` kana installer kubva [Releases](https://github.com/ZTOLH/WindowPin/releases) uye kumhanya.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM inodiwa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dzvanya `Esc` kaviri mukati me0.6 s kuti ubvise uye udzokere kune picker; paWindows, tinya kurudyi pane tray icon kuti ubude.

## Zvinodikanwa

Windows 10/11 ine.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH uye CJK mafonti.

## Mashoko

- Windows binaries uye installer hazvina kusainwa; simbisa SHA-256. Hapana kutanga kupinda kana basa remashure rakawedzerwa.
- Linux inotsigira X11 zvikamu chete; mavhidhiyo emuno eWayland haakwanisi kudzorwa.

## Zviremera & Credits

Ona zviziviso zvekuchengetedza; kuvaka zvinyorwa uye kuedza: `build-windows.ps1`, `build-linux.sh`.

---

Kuti uwane mamwe mashoko, screenshots uye zvinyorwa zvizere, ona [Full Simplified Chinese README](../../../README.md)


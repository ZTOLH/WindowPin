[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Nguva Dzose-Pamusoro-paWindow Chishandiso

Sarudza hwindo ne nhamba kana zita uye tinya Enter kuti irambe pamusoro. Inosanganisira borderless azere chidzitiro uye anodzosa chinangwa ane kaviri Esc wokudhinda mukati 0.6 s. Available for Windows and Linux X11.

## Zvinhu

- Sarudza neindekisi, zita kana zita rekushandisa; Ctrl + F kutsvaga, F5 kuzorodza, ↑ / ↓ kufamba, kurarama preview
- Pin pamusoro kana chinja kuti borderless azere chidzitiro kufukidza chipfuro tarisisa; topmost akaramba ose 200 ms
- Windows 2.1 preview inowedzera kuvanza-ku-tray, kudzorera kubva mu tray, kuderedza uye kutumira-kusvika pasi
- Zvingasarudzwa kuratidza kana kuvanza hwindo rinobatsira; mazita ewindo uye previews zvinogara zviripo uye hazvichengetwi kana kuiswa

## Kutanga Nokukurumidza

Windows: download `WindowPin.exe` kana installer kubva [Releases](https://github.com/ZTOLH/WindowPin/releases) uye kumhanya nayo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM inodiwa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dhinda `Esc` kaviri mukati me0.6 s kuti usunungure uye udzokere kumusarudzi; paWindows, tinya kurudyi-tinya mufananidzo wetreyi kuti ubude.

## Zvinodikanwa

Windows 10/11 ine.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH uye CJK mafonti.

## Mashoko

- Windows binaries uye installer hazvina siginecha; chengetedza SHA-256. Hapana kupinda kwekutanga kana basa rekumashure rinowedzerwa.
- Linux inotsigira X11 zvikamu chete; native Wayland windows haigoni kudzorwa.

## Zviremera & Credits

Ona zviziviso zve repository; kuvaka zvinyorwa uye bvunzo: `build-windows.ps1`, `build-linux.sh`.

---

Kuti uwane mamwe mashoko, screenshots uye zvinyorwa zvizere, ona [Full Simplified Chinese README](../../../README.md)


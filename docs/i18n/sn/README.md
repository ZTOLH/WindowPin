[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Chishandiso Chewindo Rinogara Riri Pamusoro

Sarudza hwindo nenhamba kana zita uye tinya Enter kuti urambe uri pamusoro. Inosanganisira isina muganho yakazara skrini uye inodzosera chinangwa nekudzvanya kaviri Esc mukati me0.6 s. Inowanikwa yeWindows neLinux X11.

## Zvinhu

- Sarudza neindekisi, zita kana zita rekushandisa; Ctrl + F kutsvaga, F5 kuzorodza, ↑ / ↓ kufamba, kurarama preview
- Pin pamusoro kana chinja kuti borderless zvizere chidzitiro kufukidza chipfuro tarisisa; topmost akaramba ose 200 ms
- Windows 2.1 preview inowedzera kuvanza-ku-tray, kudzorera kubva mu tray, kuderedza uye kutumira pasi
- Zvingasarudzwa kuratidza kana kuvanza hwindo rinobatsira; mazita ehwindo uye previews zvinogara zviripo uye hazvichengetwi kana kuiswa

## Kutanga Nokukurumidza

Windows: download `WindowPin.exe` kana installer kubva [Releases](https://github.com/ZTOLH/WindowPin/releases) uye kumhanya nayo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM inodiwa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dzvanya `Esc` kaviri mukati me0.6 s kuti usunungure uye udzokere kumusarudza; paWindows, tinya kurudyi-tinya iyo tray icon kuti ubude.

## Zvinodikanwa

Windows 10/11 ine.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH uye CJK mafonti.

## Mashoko

- Windows binaries ne installer hazvina siginecha; verify SHA-256. Hapana startup entry kana background service inowedzerwa.
- Linux inotsigira X11 zvikamu chete; native Wayland windows haigoni kudzorwa.

## Zviremera & Credits

Ona zviziviso zve repository; gadzira zvinyorwa uye bvunzo: `build-windows.ps1`, `build-linux.sh`.

---

Kuti uwane mamwe mashoko, screenshots uye zvinyorwa zvizere, ona [Full Simplified Chinese README](../../../README.md)


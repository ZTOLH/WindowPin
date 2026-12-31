[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool

Pilih jendhela miturut nomer utawa judhul banjur pencet Enter supaya tetep ing ndhuwur. Kalebu layar wutuh tanpa wates lan mulihake target kanthi pencet Esc kaping pindho sajrone 0.6 s. Kasedhiya kanggo Windows lan Linux X11.

## Fitur

- Pilih miturut indeks, judhul utawa jeneng app; Ctrl + F kanggo nggoleki, F5 kanggo refresh, ↑ / ↓ kanggo navigasi, pratinjau langsung
- Pin ing ndhuwur utawa ngalih menyang layar wutuh tanpa wates sing nutupi monitor target; paling dhuwur dijaga saben 200 ms
- Pratinjau Windows 2.1 nambahake ndhelik-kanggo-tas, mulihake saka tray, minimalake lan ngirim menyang ngisor
- Tampilake utawa ndhelikake jendhela helper; judhul jendhela lan pratinjau tetep lokal lan ora bakal disimpen utawa diunggah

## Wiwit cepet

Windows: download `WindowPin.exe` utawa installer saka [Releases] ((https://github.com/ZTOLH/WindowPin/releases) lan mbukak.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM dibutuhake):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pencet `Esc` kaping pindho ing 0.6 s kanggo unpin lan bali menyang picker; ing Windows, klik-tengen lambang tray kanggo metu.

## Syarat

Windows 10/11 karo.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH lan CJK fonts.

## Cathetan

- Windows binary lan installer ora ditandatangani; verifikasi SHA-256. Ora ana entri wiwitan utawa layanan latar mburi ditambahake.
- Linux mung ndhukung sesi X11; windows Wayland asli ora bisa dikontrol.

## Lisensi & Kredit

Deleng kabar repositori; nggawe skrip lan tes: `build-windows.ps1`, `build-linux.sh`.

---

Kanggo rincian liyane, gambar layar lan dokumentasi lengkap, deleng [README Cina sing Diprasajahi Lengkap](../../../README.md)


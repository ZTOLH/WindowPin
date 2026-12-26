[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat mengekalkan tetingkap di atas

Pilih tetingkap mengikut nombor atau tajuk dan tekan Enter untuk mengekalkannya di atas. Termasuk skrin penuh tanpa bingkai dan pemulihan dengan Esc dua kali dalam 0,6 s. Tersedia untuk Windows dan Linux X11.

## Ciri Utama

- Pilih mengikut indeks, tajuk atau nama aplikasi; Ctrl+F cari, F5 muat semula, ↑/↓ navigasi, pratonton langsung
- Semat di atas atau tukar ke skrin penuh tanpa bingkai pada monitor sasaran; status atas dikekalkan setiap 200 ms
- Pratonton Windows 2.1 menambah sembunyi ke dulang, pulih dari dulang, minimumkan dan hantar ke belakang
- Tetingkap bantu boleh dipaparkan atau disembunyikan; tajuk dan pratonton kekal setempat dan tidak pernah disimpan atau dimuat naik

## Mula Pantas

Windows: muat turun `WindowPin.exe` atau pakej pemasangan daripada [Releases](https://github.com/ZTOLH/WindowPin/releases) dan jalankan.
Linux x86-64 / X11 (memerlukan GTK 3.24, XComposite, WM penggabungan EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tekan `Esc` dua kali dalam 0,6 s untuk membuka sematan dan kembali ke pemilih; pada Windows klik kanan ikon dulang untuk keluar.

## Keperluan Sistem

Windows 10/11 dengan .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dan fon CJK.

## Nota

- Binari dan pakej pemasangan Windows tidak ditandatangani; sahkan SHA-256. Tiada entri autorun atau perkhidmatan latar belakang ditambah.
- Linux hanya menyokong sesi X11; tetingkap Wayland asli tidak boleh dikawal.

## Lesen & Penghargaan

Lihat notis repositori; skrip bina dan ujian: `build-windows.ps1`, `build-linux.sh`.

---

Untuk butiran lengkap, tangkapan skrin dan nota teknikal, lihat [Dokumentasi penuh bahasa Cina](../../../README.md)


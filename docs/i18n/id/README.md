[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat Jendela Selalu di Atas

Pilih jendela berdasarkan nomor atau judul lalu tekan Enter agar selalu berada di atas. Termasuk layar penuh tanpa bingkai, dan tekan Esc dua kali dalam 0,6 s untuk kembali ke jendela semula. Tersedia untuk Windows dan Linux X11.

## Fitur Utama

- Pilih berdasarkan indeks, judul, atau nama aplikasi; Ctrl+F mencari, F5 menyegarkan, ↑/↓ navigasi, pratinjau langsung
- Pin di atas atau layar penuh tanpa bingkai menutupi monitor target; status topmost dijaga tiap 200 ms
- Pratinjau Windows 2.1 menambah sembunyikan ke tray, pulihkan dari tray, minimalkan, dan kirim ke paling bawah
- Opsi tampilkan/sembunyikan jendela bantu; judul dan pratinjau jendela tetap lokal, tidak pernah disimpan atau diunggah

## Mulai Cepat

Windows: unduh `WindowPin.exe` atau installer dari [Releases](https://github.com/ZTOLH/WindowPin/releases) lalu jalankan.
Linux x86-64 / X11 (memerlukan GTK 3.24, XComposite, window manager komposisi EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tekan `Esc` dua kali dalam 0,6 s untuk melepas pin dan kembali ke pemilih; di Windows, klik kanan ikon tray untuk keluar.

## Persyaratan Sistem

Windows 10/11 dengan .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dan font CJK.

## Catatan

- Biner dan installer Windows belum ditandatangani; verifikasi SHA-256. Tidak menambahkan entri startup atau layanan latar belakang.
- Linux hanya mendukung sesi X11; jendela Wayland native tidak dapat dikendalikan.

---

Untuk detail lengkap, tangkapan layar dan catatan teknis, lihat [Dokumentasi lengkap bahasa Mandarin](../../../README.md)


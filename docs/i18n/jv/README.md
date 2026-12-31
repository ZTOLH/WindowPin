[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat Pembarui Jendela Selalu Di Atas

Pilih jendela berdasarkan nomor atau judul, lalu tekan Enter agar tetap di atas. Termasuk mode penuh layar tanpa batas dan memulai kembali target dengan dua kali Esc dalam waktu 0,6 detik. Tersedia untuk Windows dan Linux X11.

## Fitur

- Pilih berdasarkan indeks, judul, atau nama aplikasi; Ctrl+F untuk pencarian, F5 untuk memperbarui, ↑/↓ untuk navigasi, tampilan langsung
- Tetapkan di atas atau beralih ke mode penuh layar tanpa batas yang menutupi monitor target; posisi teratas dipertahankan setiap 200 ms
- Pratinjau Windows 2.1 menambahkan fitur menyembunyikan ke tray, memulai dari tray, meminimalkan, dan mengirim ke bagian bawah
- Opsional tampilkan atau sembunyikan jendela bantuan; judul jendela dan tampilan tetap lokal dan tidak pernah disimpan atau diunggah

## Wiwit cepet

Windows: unduh `WindowPin.exe` atau installer dari [Releases](https://github.com/ZTOLH/WindowPin/releases) dan jalankan.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM diperlukan):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tekan `Esc` dua kali dalam waktu 0,6 detik untuk melepas dan kembali ke pilihan jendela; di Windows, klik kanan ikon tray untuk keluar.

## Syarat

Windows 10/11 dengan.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH dan font CJK.

## Cathetan

- Binari Windows lan installer ana ingkang tak sign; verifikasi SHA-256. Tidak ana entri startup neka layanan background yenah ditambah.
- Linux madya X11 sesi; jendela Wayland asli ora bisa dikontrol.

## Lisensi & Kredit

Lihat perhatian repositori; script pembangunan lan uji: `build-windows.ps1`, `build-linux.sh`.

---

Kanggo rincian liyane, gambar layar lan dokumentasi lengkap, deleng [README Cina sing Diprasajahi Lengkap](../../../README.md)


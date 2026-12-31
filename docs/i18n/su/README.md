[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WinPin — Alat Pinter Sajen Winet

Pilih winet den kana angka at judul, lan tekan Enter ageng kana tetep di atas. Ngetawaan fullscreen tanpa batas lan mewahakeke winet den lewat dua Esc dina 0.6 s. Tersedia bagian Windows lan Linux X11.

## Fitur-fitur

- Pilih den lewat indeks, judul, atawa nama app; Ctrl+F ngarep cari, F5 ngarep segar, ↑/↓ ngarep navigasi, tampilan langsung
- Pin di atas atanapi beralih ke fullscreen tanpa batas yang mewahakeke monitor target; posisi paling atas dijaga setiap 200 ms
- Pratinjau Windows 2.1 menambahkan fungsi sembunyi ke tray, restore dari tray, minimasi, lan kirim ke bagian bawah
- Opsi tampilan atawa sembunyi jendela bantuan; judul winet lan tampilan tetap lokal lan tak disimpan atawa diunggah

## Mimiti Gancang

Windows: unduh `WindowPin.exe` atanapi installer den dari [Releases](https://github.com/ZTOLH/WindowPin/releases) lan jalankan.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM diperlukan):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tekan `Esc` dua kali den lewat 0.6 s ageng unpin lan kembali ke picker; di Windows, klik kanan ikon tray ageng keluar.

## Syarat

Windows 10/11 den.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH atanapi font CJK.

## Catetan

- Binari Windows éta onta sarta installer teu tanda; verifikasi SHA-256. Tidak dianggo pisan atawa layanan latar belakang.
- Linux henteu mendukung sesi Wayland; jendela Wayland asli tida bisa dikendali.

## Lisénsi & Kredit

Lihat peringatan repositori; script pembangunan sarta uji: `build-windows.ps1`, `build-linux.sh`.

---

Pikeun leuwih jéntré, screenshots jeung dokuméntasi lengkep, tingali [Bacaan Basa Cina Nu Dibasajankeun](../../../README.md)


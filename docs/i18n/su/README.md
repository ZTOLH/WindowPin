[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alat Jandéla Anu Sok Di Luhur

Pilih jandela ku nomer atawa judul jeung pencét Enter pikeun ngajaga eta di luhur.

## Fitur-fitur

- Pilih ku indéks, judul atawa ngaran aplikasi; Ctrl+F pikeun milarian, F5 pikeun ngeusian, ↑/↓ pikeun nganapigasi, pratinjau langsung
- Pin on luhur atawa ngalih ka layar pinuh tanpa wates nutupan monitor sasaran; luhureun dijaga unggal 200 ms
- Windows 2.1 preview nambahan hide-to-tray, mulangkeun tina tray, minimizing jeung ngirim-to-bottom
- Opsional mintonkeun atawa nyumputkeun jandéla asisten; judul jandela jeung previews tetep lokal sarta teu pernah disimpen atawa diunggah

## Mimiti Gancang

Windows: ngundeur `WindowPin.exe` atawa installer ti [Releases](https://github.com/ZTOLH/WindowPin/releases) jeung ngajalankeun eta.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH komposisi WM diperlukeun):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pencét `Esc` dua kali dina 0.6 detik pikeun unpin jeung balik ka picker; dina Windows, klik katuhu kana ikon baki pikeun kaluar.

## Syarat

Windows 10/11 kalawan.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH jeung CJK font.

## Catetan

- Windows binaries jeung installer nu unsigned; pariksa SHA-256. No entry startup atawa layanan tukang ditambahkeun.
- Linux ngan ukur ngadukung sési X11; windows Wayland asli henteu tiasa dikontrol.

## Lisénsi & Kredit

Tingali bewara repository; nyieun skrip jeung tés: `build-windows.ps1`, `build-linux.sh`.

---

Pikeun leuwih jéntré, screenshots jeung dokuméntasi lengkep, tingali [Bacaan Basa Cina Nu Dibasajankeun](../../../README.md)


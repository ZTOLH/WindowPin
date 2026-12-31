[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alat Jandéla Salawasna-di luhur

Pilih hiji jandela ku nomer atawa judul jeung pencét Enter pikeun ngajaga eta di luhur. Ngawengku fullscreen borderless jeung restores target jeung ganda Esc pencét dina 0.6 s. Sadia pikeun Windows jeung Linux X11.

## Fitur-fitur

- Pilih ku indéks, judul atawa ngaran aplikasi; Ctrl+F pikeun milarian, F5 pikeun nyegerkeun, ↑/↓ pikeun nganapigasi, sawangan langsung
- Pin di luhur atawa pindah ka fullscreen borderless ngawengku monitor target; topmost dijaga unggal 200 ms
- Windows 2.1 preview nambahkeun hide-to-tray, restore from tray, minimize jeung send-to-bottom
- Opsional némbongkeun atawa nyumputkeun jandela nulungan; judul jandela jeung sawangan tetep lokal sarta pernah disimpen atawa diunggah

## Mimiti Gancang

Windows: ngundeur `WindowPin.exe` atawa installer ti [Releases](https://github.com/ZTOLH/WindowPin/releases) jeung ngajalankeun eta.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM diperlukeun):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pencét `Esc` dua kali dina 0.6 s pikeun unpin sarta balik deui ka picker; dina Windows, klik katuhu ikon baki pikeun kaluar.

## Syarat

Windows 10/11 kalawan.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH jeung CJK font.

## Catetan

- Windows binaries and installer are unsigned; verify SHA-256. No startup entry or background service is added.
- Linux ngan ngarojong sési X11; jandela Wayland asli teu bisa dikawasa.

## Lisénsi & Kredit

Tempo bewara repositori; ngawangun naskah jeung tés: `build-windows.ps1`, `build-linux.sh`.

---

Pikeun leuwih jéntré, screenshots jeung dokuméntasi lengkep, tingali [Bacaan Basa Cina Nu Dibasajankeun](../../../README.md)


[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · **Bahasa Indonesia** · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Untuk detail lengkap, tangkapan layar dan catatan teknis, lihat [Dokumentasi lengkap bahasa Mandarin](README.md)


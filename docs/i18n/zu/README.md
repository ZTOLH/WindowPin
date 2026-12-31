[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# I-WindowPin — Ithuluzi Lewindi Elihlala liphezulu

Khetha iwindi ngenombolo noma isihloko bese ucindezela u-Enter ukuze uhlale phezulu. Ihlanganisa isikrini esigcwele esingenamngcele futhi ibuyisela inhloso ngokucindezela kabili i-Esc kungakapheli amasekhondi angu-0.6. Itholakala ngeWindows neLinux X11.

## Izici

- Khetha ngenkomba, isihloko noma igama lokusebenza; Ctrl+F ukucinga, F5 ukuvuselela, ↑/↓ ukuzulazula, ukubuka kuqala bukhoma
- Pin on top noma ushintshele ku-fullscreen engenamngcele ehlanganisa umqaphi okuhloswe ngawo; phezulu kakhulu kugcinwa njalo nge-200 ms
- Ukubuka kuqala kwe-Windows 2.1 kunezela ukufihla-ku-tray, ukubuyisela kusuka etreyini, ukunciphisa nokuthumela phansi
- Khetha ukubonisa noma ukufihla amawindi omsizi; izihloko zamawindi nokubuka kuqala kuhlala kusendaweni futhi akulondolozwa noma kulayishwe

## Qala Ngokushesha

I-Windows: landa i-`WindowPin.exe` noma i-installer kusuka ku- [Releases] (((https://github.com/ZTOLH/WindowPin/releases) bese uyiqalisa.
I-Linux x86-64 / X11 (i-GTK 3.24, i-XComposite, i-EWMH edinga ukuhlanganiswa kweWM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Cindezela i-`Esc` kabili phakathi nemizuzwana engu-0.6 ukuze ukhiphe iphini bese ubuyela ku-picker; kuma-Windows, chofoza kwesokudla isithonjana setreyi ukuze uphume.

## Izidingo

I-Windows 10/11 ene-.NET Framework 4.x; i-Linux x86-64, i-glibc 2.34+, GTK 3.24, X11/XComposite/EWMH namafonti e-CJK.

## Amanothi

- Ama-Windows binaries kanye ne-installer azisayiniwe; qinisekisa i-SHA-256. Akukho ukungena kokuqalisa noma isevisi yangemuva engeziwe.
- I-Linux isekela izikhathi ze-X11 kuphela; amafasitela e-Wayland omdabu awakwazi ukulawulwa.

## Amalayisense Nezikweletu

Bheka izimemezelo zendawo yokugcina; ukwakha imibhalo nokuhlolwa: `build-windows.ps1`, `build-linux.sh`.

---

Ukuze uthole imininingwane eyengeziwe, izithombe zesikrini kanye nedokhumenti ephelele, bheka [INDLELA EYENZEKAYO Yokufunda IsiShayina Esenziwe Lula](../../../README.md)


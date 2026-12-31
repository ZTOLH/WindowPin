[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Igikoresho cy'idirishya gihora hejuru

Hitamo idirishya ukurikije nimero cyangwa umutwe hanyuma ukande Enter kugirango ugumane hejuru. Harimo imbonerahamwe yuzuye idafite imipaka kandi igarura intego ukoresheje gufunga kabiri Esc mumasegonda 0.6. Iboneka kuri Windows na Linux X11.

## Imirimo

- Hitamo ukurikije indangamanota, umutwe cyangwa izina rya porogaramu; Ctrl + F gushakisha, F5 kuvugurura, ↑/↓ kuyobora, kureba mbere
- Pin hejuru cyangwa uhindure kuri ecran yuzuye idafite imipaka ifungura monitor igenewe; topmost ikomeza buri 200 ms
- Windows 2.1 ibanza kongeramo guhisha-ku gisanduku, kugarura kuva mu gitebo, kugabanya no kohereza hasi
- Guhitamo kwerekana cyangwa guhisha amadirishya afasha; umutwe w'idirishya n'ibisobanuro byambere bikomeza kuba ahabugenewe kandi ntibizigera bibikwa cyangwa byinjizwa

## Gutangira vuba

Windows: gukuramo `WindowPin.exe` cyangwa uyishyiraho kuri [Releases] ((https://github.com/ZTOLH/WindowPin/releases) hanyuma uyikore.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM byasabwe):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Kanda `Esc` inshuro ebyiri mu masegonda 0.6 kugirango ukureho hanyuma usubire ku gitore; kuri Windows, kanda iburyo kuri icyapa cyo gutoranya kugira ngo usohoke.

## Ibyo usabwa

Windows 10/11 hamwe na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH na CJK inyuguti.

## Ibimenyetso

- Windows binaries na installer ntabwo byashyizweho umukono; reba SHA-256. Nta kwinjiza gutangira cyangwa serivisi y'inyuma.
- Linux ishyigikira X11 sessions gusa; amadirishya ya Wayland kavukire ntashobora kugenzurwa.

## Imirimo y'ubucuruzi

Reba amatangazo y'ububiko; kora inyandiko n'ibizamini: `build-windows.ps1`, `build-linux.sh`.

---

Niba ushaka ibindi bisobanuro, amashusho ya screenshot n'inyandiko yuzuye, reba [Gusoma mu rurimi rw'igishinwa cyoroheje](../../../README.md)


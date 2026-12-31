[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Her wagt üstde duran Pencere gural

Bir penjiräni san ýa-da başlyg bilen saýla we ony ýokarky ýerde saklamak üçin Enter bas. Bu seretmeçsiz doly ekran içer we 0,6 s içinde iki esse Esc basyp, hedefi gaýtarýar. Windows we Linux X11 üçin ulanylýar.

## Öňki aýratynlyklar

- Indeks, baştutanlyk ýa-da ulag adyna görä saýla; gözlemek üçin Ctrl+F, täzeden taýýarlamak üçin F5, navig etmek üçin ↑/↓, direlge seretmek
- Ýüz monýoryny örtýän seretmeçli doly ekran bilen başlap ýa-da geçişi; iň ýokary 200 msda bir saklanýar
- Windows 2.1 öň seredegi gizlenmek üçin süýji goşýar, süýjiden gaýtaryp ber, azaltmak we aşak iber
- Öňki ýaly kömekçi äpişgesini görkez we gizle; äpişge baştutanlary we öňünden seredil ýerli bolup, hiç haçan salynmaýar ýa-da yüklenmeýär

## Tizden başlamak

Windows: `WindowPin.exe` ýa-da sazlanjyny [Releases](https://github.com/ZTOLH/WindowPin/releasesden alyň we ony işletip beriň.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM komposiýasy gerek):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc`-i 0,6 s içinde iki gezek basyp, ony çözüp, saýlajak ýere gaýdyp gel; Windows-da çakyrmaçdan çykmak üçin sag sahna nyşanyna bas.

## Çykgytlar

.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH we CJK şriftleri bilen Windows 10/11

## Ýapyklamalar

- Windows binarylary we sazçylar imzalanmady; SHA-256-y barlaň. Başlanýan girişi ýa-da arka tarapy hyzmaty goşulmaýar.
- Linux diňe X11 sessiýasyny goldar; ýerli Wayland penjirelerini kontrol edip bolmaýar.

## Lisans we kreditler

Repozitoryyň habarlamalaryna serediň; gurluşyk skriptleri we testler: `build-windows.ps1`, `build-linux.sh`.

---

Galyberse - de, bu barada köpräk bilmek üçin [Gümraçlanan Çinçe okamak](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Zana ya Dirisha Kukaa Juu Daima

Chagua dirisha kwa namba au kichwa na ubonyeze Enter ili likae juu daima. Lina hali ya skrini kamili bila mpaka, na kushinikiza Esc mara mbili ndani ya 0.6 s hukurudisha kwenye dirisha la awali. Linaweza kutumika Windows na Linux X11.

## Vipengele Vikuu

- Chagua kwa namba, kichwa au jina la programu; Ctrl+F kutafuta, F5 kusasisha, ↑/↓ kusogea, onyesho la moja kwa moja
- Pini juu au badilisha skrini kamili bila mpaka inayofunika monitor lengwa; hudumisha topmost kila 200 ms
- Hakiki ya Windows 2.1 huongeza kuficha kwenye tray, kurejesha kutoka tray, kupunguza na kutuma chini kabisa
- Chaguo la kuonyesha au kuficha madirisha saidizi; vichwa na maonyesho hubaki kwenye kifaa chako, havihifadhiwi wala kupakiwa

## Kuanza Haraka

Windows: pakua `WindowPin.exe` au kisakinishi kutoka [Releases](https://github.com/ZTOLH/WindowPin/releases) na uendeshe.
Linux x86-64 / X11 (inahitaji GTK 3.24, XComposite, kidhibiti dirisha chenye EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Bofya `Esc` mara mbili ndani ya 0.6 s ili kuondoa pini na kurudi kwenye orodha; kwenye Windows bofya kulia ikoni ya tray ili kutoka.

## Mahitaji ya Mfumo

Windows 10/11 yenye .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH na fonti za CJK.

## Maelezo

- Faili za Windows na kisakinishi hazijasainiwa; thibitisha SHA-256. Hakuna ingizo la kuanza kiotomatiki wala huduma ya chinichini inayoongezwa.
- Linux inasaidia vipindi vya X11 tu; madirisha asili ya Wayland hayawezi kudhibitiwa.

---

Kwa maelezo yote, picha za skrini na maelezo ya kiufundi, angalia [Nyaraka kamili kwa Kichina](../../../README.md)


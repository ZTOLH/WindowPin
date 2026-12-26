[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · **Kiswahili** · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Kwa maelezo yote, picha za skrini na maelezo ya kiufundi, angalia [Nyaraka kamili kwa Kichina](README.md)


[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · **Čeština** · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Nástroj pro udržení okna v popředí

Vyberte okno podle čísla nebo názvu a stiskněte Enter, aby zůstalo v popředí. Obsahuje bezokrajové zobrazení na celou obrazovku a obnovení dvojím stisknutím Esc do 0,6 s. Dostupné pro Windows a Linux X11.

## Hlavní funkce

- Výběr podle indexu, názvu nebo aplikace; Ctrl+F hledání, F5 obnovení, ↑/↓ navigace, živý náhled
- Připnutí do popředí nebo přepnutí na bezokrajovou celou obrazovku cílového monitoru; stav nejvyššího okna udržován každých 200 ms
- Náhled verze Windows 2.1 přidává skrytí do lišty, obnovení z lišty, minimalizaci a odeslání do pozadí
- Pomocná okna lze zobrazit nebo skrýt; názvy a náhledy oken zůstávají lokální a nikdy se neukládají ani nenahrávají

## Rychlý start

Windows: stáhněte `WindowPin.exe` nebo instalační balíček z [Releases](https://github.com/ZTOLH/WindowPin/releases) a spusťte.
Linux x86-64 / X11 (vyžadováno GTK 3.24, XComposite, WM s kompozicí EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dvakrát stiskněte `Esc` do 0,6 s pro odepnutí a návrat k výběru; ve Windows ukončíte kliknutím pravým tlačítkem na ikonu v liště.

## Systémové požadavky

Windows 10/11 s .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH a fonty CJK.

## Poznámky

- Binární soubory a instalační balíček pro Windows nejsou podepsané; ověřte SHA-256. Nepřidává se položka po spuštění ani služba na pozadí.
- Linux podporuje pouze relace X11; nativní okna Wayland nelze ovládat.

## Licence a poděkování

Viz informace v repozitáři; skripty sestavení a testy: `build-windows.ps1`, `build-linux.sh`.

---

Podrobnosti, snímky obrazovky a technické poznámky najdete v [Úplná čínská dokumentace](README.md)


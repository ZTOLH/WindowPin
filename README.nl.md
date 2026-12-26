[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · **Nederlands** · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Venster altijd bovenaan houden

Kies een venster op nummer of titel en druk op Enter om het bovenaan te houden. Inclusief randloze volledige schermweergave en herstel met dubbele Esc binnen 0,6 s. Beschikbaar voor Windows en Linux X11.

## Belangrijkste functies

- Selecteer op index, titel of app-naam; Ctrl+F om te zoeken, F5 om te verversen, ↑/↓ om te navigeren, live voorbeeld
- Vastmaken bovenaan of overschakelen naar randloos volledig scherm over de doelmonitor; bovenaanstatus elke 200 ms gehandhaafd
- Windows 2.1-preview voegt verbergen naar sysemvak, herstellen vanuit vak, minimaliseren en naar onderen sturen toe
- Hulpvensters desgewenst tonen of verbergen; venstertitels en voorbeelden blijven lokaal en worden nooit opgeslagen of geüpload

## Snel aan de slag

Windows: download `WindowPin.exe` of het installatiepakket via [Releases](https://github.com/ZTOLH/WindowPin/releases) en start het.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH-compositing WM vereist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk tweemaal op `Esc` binnen 0,6 s om los te maken en terug te keren naar de kiezer; op Windows klik met de rechtermuisknop op het systeemvakpictogram om af te sluiten.

## Systeemvereisten

Windows 10/11 met .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK-lettertypen.

## Opmerkingen

- Windows-binaire bestanden en het installatiepakket zijn niet ondertekend; controleer SHA-256. Er wordt geen opstartitem of achtergrondservice toegevoegd.
- Linux ondersteunt uitsluitend X11-sessies; native Wayland-vensters kunnen niet worden bediend.

## Licentie & bronvermelding

Zie de repository-meldingen; bouwscripts en tests: `build-windows.ps1`, `build-linux.sh`.

---

Alle details, schermafbeeldingen en technische notities vindt u in [Volledige Chinese documentatie](README.md)


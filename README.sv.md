[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · **Svenska** · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Verktyg för alltid överst liggande fönster

Välj ett fönster via nummer eller titel och tryck Enter för att hålla det överst. Innehåller ramfri helskärm och återställning med dubbel Esc inom 0,6 s. Finns för Windows och Linux X11.

## Huvudfunktioner

- Välj via index, titel eller appnamn; Ctrl+F sök, F5 uppdatera, ↑/↓ navigera, live-förhandsvisning
- Fäst överst eller växla till ramfri helskärm på målskärmen; överst-läget upprätthålls var 200 ms
- Windows 2.1-förhandsvisning lägger till dölj till aktivitetsfält, återställ därifrån, minimera och skicka längst bak
- Hjälpfönster kan visas eller döljas; fönstertitlar och förhandsvisningar stannar lokalt och sparas eller laddas aldrig upp

## Snabbstart

Windows: ladda ned `WindowPin.exe` eller installationspaketet från [Releases](https://github.com/ZTOLH/WindowPin/releases) och kör.
Linux x86-64 / X11 (kräver GTK 3.24, XComposite, EWMH-komponerande WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tryck `Esc` två gånger inom 0,6 s för att_lossa och återgå till väljaren; på Windows högerklicka på ikonen i aktivitetsfältet för att avsluta.

## Systemkrav

Windows 10/11 med .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH och CJK-typsnitt.

## Anteckningar

- Windows-binärfiler och installationspaketet är osignerade; verifiera SHA-256. Ingen autostartpost eller bakgrundstjänst läggs till.
- Linux stöder endast X11-sessioner; inbyggda Wayland-fönster kan inte styras.

## Licens och erkännanden

Se repositoryns meddelanden; byggskript och tester: `build-windows.ps1`, `build-linux.sh`.

---

Alla detaljer, skärmbilder och tekniska anteckningar finns i [Fullständig kinesisk dokumentation](README.md)


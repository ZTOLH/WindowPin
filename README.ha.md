[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · **Hausa** · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Kayan Aiki don Taga Ta Kasance a Sama Koyaushe

Zaɓi taga ta lambar ko take sannan danna Enter don ta kasance a sama koyaushe. Yana da cikakken allon ba tare da iyaka ba, kuma danna Esc sau biyu cikin 0.6 s yana komawa taga ta baya. Akwai don Windows da Linux X11.

## Manyan Siffofi

- Zaɓi ta lambar, take ko sunan app; Ctrl+F don nema, F5 don sabunta, ↑/↓ don kewaya, samfurin kai tsaye
- Ƙulle a sama ko canza zuwa cikakken allo mara iyaka wanda ya rufe allon da aka nufa; yana kiyaye topmost kowace 200 ms
- Samfurin Windows 2.1 ya ƙara ɓoyewa zuwa tray, dawo da shi daga tray, rage girma da aika zuwa ƙasa
- Zaɓi nuna/ɓoye tagogi masu taimako; taken tagogi da samfurin suna gida ne kawai, ba a adana su ko lodawa ba

## Fara Da Sauri

Windows: sauke `WindowPin.exe` ko mai sakawa daga [Releases](https://github.com/ZTOLH/WindowPin/releases) sannan gudanar da shi.
Linux x86-64 / X11 (yana buƙatar GTK 3.24, XComposite, WM mai EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Danna `Esc` sau biyu cikin 0.6 s don cire ƙullewa da komawa jerin zaɓi; a Windows danna dama kan alamar tray don fita.

## Abubuwan Da Ake Bukata

Windows 10/11 tare da .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH da fontunan CJK.

## Bayanan Kula

- Fayil ɗin Windows da mai sakawa ba su da sa hannu; tabbatar da SHA-256. Ba a ƙara shigarwar farawa ta atomatik ko sabis na baya ba.
- Linux yana goyan bayan zaman X11 kawai; ba za a iya sarrafa tagogin Wayland na asali ba.

---

Don cikakkun bayanai, hotunan allo da bayanan fasaha, duba [Cikakken Takardar Sinanci](README.md)


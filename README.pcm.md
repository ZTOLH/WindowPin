[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · **Nigerian Pidgin** · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Make Window Stay On Top

Pick one window by number or title and press Enter make am stay on top. E get borderless fullscreen too, and if you press Esc two times inside 0.6 s, e go bring back di window you dey use before. E dey work for Windows and Linux X11.

## Di Main Thing Dem

- Choose by index, title or app name; Ctrl+F to search, F5 to refresh, ↑/↓ to move, live preview
- Pin am on top or switch am to borderless fullscreen wey go cover di monitor; e dey keep topmost every 200 ms
- Windows 2.1 preview add hide-to-tray, restore from tray, minimize and send-to-bottom
- You fit show or hide helper windows; window titles and previews dey stay for your machine only, e no go save or upload dem

## How to Start Am Quick

Windows: download `WindowPin.exe` or di installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) and run am.
Linux x86-64 / X11 (you need GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` two times inside 0.6 s to unpin and return to di picker; for Windows, right-click di tray icon to exit.

## Wetin You Need

Windows 10/11 with .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Take Note

- Di Windows binary and installer no get signature; verify SHA-256. E no go add startup entry or background service.
- Linux only dey support X11 sessions; e no fit control native Wayland windows.

---

For all di details, screenshots and technical notes, check [Full Chinese Doc](README.md)


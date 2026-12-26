[简体中文](README.md) · **English** · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Always-on-Top Window Tool

Pick a window by number or title and press Enter to keep it on top. Includes borderless fullscreen and restores the target with a double Esc press within 0.6 s. Available for Windows and Linux X11.

## Key Features

- Select by index, title or app name; Ctrl+F to search, F5 to refresh, ↑/↓ to navigate, live preview
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms
- Windows 2.1 preview adds hide-to-tray, restore from tray, minimize and send-to-bottom
- Optionally show or hide helper windows; window titles and previews stay local and are never saved or uploaded

## Quick Start

Windows: download `WindowPin.exe` or the installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) and run it.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM required):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` twice within 0.6 s to unpin and return to the picker; on Windows, right-click the tray icon to exit.

## Requirements

Windows 10/11 with .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Notes

- Windows binaries and installer are unsigned; verify SHA-256. No startup entry or background service is added.
- Linux supports X11 sessions only; native Wayland windows cannot be controlled.

## License & Credits

See repository notices; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

For full details, screenshots and technical notes, see [Full Chinese documentation](README.md)

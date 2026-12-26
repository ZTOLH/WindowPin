[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · **Filipino** · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Tool para panatilihing nasa itaas ang window

Pumili ng window ayon sa numero o pamagat at pindutin ang Enter para panatilihin itong nasa itaas. May kasamang borderless fullscreen at pagbabalik gamit ang dobleng Esc sa loob ng 0,6 s. Magagamit para sa Windows at Linux X11.

## Mga Pangunahing Tampok

- Pumili ayon sa index, pamagat o pangalan ng app; Ctrl+F paghahanap, F5 refresh, ↑/↓ pag-navigate, live preview
- I-pin sa itaas o lumipat sa borderless fullscreen sa target monitor; pinapanatili ang topmost bawat 200 ms
- Ang Windows 2.1 preview ay nagdaragdag ng hide-to-tray, restore mula sa tray, minimize at send-to-bottom
- Maaaring ipakita o itago ang helper windows; ang mga pamagat at preview ay nananatiling lokal at hindi kailanman sine-save o ina-upload

## Mabilis na Pagsisimula

Windows: i-download ang `WindowPin.exe` o installer mula sa [Releases](https://github.com/ZTOLH/WindowPin/releases) at patakbuhin.
Linux x86-64 / X11 (kailangan ang GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pindutin ang `Esc` nang dalawang beses sa loob ng 0,6 s para i-unpin at bumalik sa picker; sa Windows i-right click ang tray icon para lumabas.

## Mga Kinakailangan sa System

Windows 10/11 na may .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH at CJK fonts.

## Mga Tala

- Ang mga binary at installer ng Windows ay hindi signed; i-verify ang SHA-256. Walang idinadagdag na startup entry o background service.
- Sinusuportahan ng Linux ang X11 sessions lamang; hindi makokontrol ang native Wayland windows.

## Lisensya at Kredito

Tingnan ang mga notice sa repository; build scripts at tests: `build-windows.ps1`, `build-linux.sh`.

---

Para sa buong detalye, screenshot at teknikal na tala, tingnan ang [Buong dokumentasyong Tsino](README.md)


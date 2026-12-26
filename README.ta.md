[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · **தமிழ்** · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — எப்போதும் மேலே இருக்கும் சாளரக் கருவி

எண் அல்லது தலைப்பால் சாளரத்தைத் தேர்ந்து Enter அழுத்தினால் அது எப்போதும் மேலே இருக்கும். எல்லைகளற்ற முழுத்திரை உள்ளது; 0.6 s-க்குள் Esc இருமுறை அழுத்தினால் முந்தைய சாளரத்திற்குத் திரும்பும். Windows மற்றும் Linux X11-க்கு.

## முக்கிய அம்சங்கள்

- எண், தலைப்பு அல்லது பயன்பாட்டுப் பெயரால் தேர்வு; Ctrl+F தேடல், F5 புதுப்பிப்பு, ↑/↓ வழிசெலுத்தல், நேரடி முன்னோட்டம்
- மேலே நிறுத்தல் அல்லது இலக்கு மானிட்டரை மூடும் எல்லைகளற்ற முழுத்திரை; ஒவ்வொரு 200 ms-க்கும் மேல்நிலை பராமரிப்பு
- Windows 2.1 முன்னோட்டத்தில் தட்டில் மறைத்தல், தட்டிலிருந்து மீட்பு, சிறுமாக்கல், கீழே அனுப்புதல் சேர்க்கப்பட்டுள்ளது
- உதவி சாளரங்களைக் காட்ட/மறைக்கும் விருப்பம்; சாளரத் தலைப்புகளும் முன்னோட்டங்களும் உள்ளூரிலேயே இருக்கும், ஒருபோதும் சேமிக்கப்படாது அல்லது பதிவேற்றப்படாது

## விரைவுத் தொடக்கம்

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) இலிருந்து `WindowPin.exe` அல்லது நிறுவியைப் பதிவிறக்கி இயக்கவும்.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH கலவை WM தேவை):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
நிறுத்தலை நீக்கி தேர்வுக்குத் திரும்ப 0.6 s-க்குள் `Esc` இருமுறை அழுத்தவும்; Windows-இல் தட்டு ஐகானில் வலது கிளிக் செய்து வெளியேறவும்.

## கணினி தேவைகள்

.NET Framework 4.x உடன் Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH மற்றும் CJK எழுத்துருக்கள்.

## குறிப்புகள்

- Windows இயல்நிரலுக்கும் நிறுவிக்கும் கையொப்பம் இல்லை; SHA-256 சரிபார்க்கவும். தொடக்கப் பதிவோ பின்னணி சேவையோ சேர்க்கப்படாது.
- Linux X11 அமர்வுகளை மட்டுமே ஆதரிக்கிறது; Wayland சாளரங்களைக் கட்டுப்படுத்த முடியாது.

---

முழு விவரங்கள், திரைச் சித்திரங்கள் மற்றும் தொழில்நுட்ப குறிப்புகளுக்கு பார்க்கவும் [முழு சீன ஆவணம்](README.md)


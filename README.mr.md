[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · **मराठी** · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — नेहमी वर राहणारी विंडो

क्रमांक किंवा शीर्षकानुसार विंडो निवडा आणि Enter दाबा — विंडो नेहमी वर राहील. सीमाहीन फुलस्क्रीन समाविष्ट आहे आणि 0.6 s मध्ये Esc दोनदा दाबल्यास मूळ विंडोकडे परत जाते. Windows व Linux X11 साठी.

## मुख्य वैशिष्ट्ये

- इंडेक्स, शीर्षक किंवा अॅप नावाने निवड; Ctrl+F शोध, F5 ताजे करा, ↑/↓ नेव्हिगेशन, लाइव्ह प्रिव्ह्यू
- वर पिन किंवा लक्ष्य मॉनिटर व्यापणारे सीमाहीन फुलस्क्रीन; दर 200 ms नी टॉपमोस्ट टिकवून ठेवते
- Windows 2.1 प्रिव्ह्यूमध्ये ट्रेमध्ये लपवा, ट्रेमधून परत या, मिनिमाइज व सर्वात खाली पाठवा जोडले आहे
- सहाय्यक विंडो दाखवा/लपवा पर्याय; विंडो शीर्षके व प्रिव्ह्यू स्थानिक राहतात, कधी जतन किंवा अपलोड होत नाहीत

## झटपट सुरुवात

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) मधून `WindowPin.exe` किंवा इन्स्टॉलर डाउनलोड करून चालवा.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH कंपोझिटिंग WM आवश्यक):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
अनपिन करण्यासाठी व निवडकर्त्याकडे परत येण्यासाठी 0.6 s मध्ये `Esc` दोनदा दाबा; Windows वर ट्रे आयकॉनवर उजवा-क्लिक करून बाहेर पडा.

## सिस्टम आवश्यकता

.NET Framework 4.x सह Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH व CJK फॉन्ट.

## टिपा

- Windows बायनरी व इन्स्टॉलर अस्वाक्षरित आहेत; SHA-256 तपासा. कोणतीही स्टार्टअप नोंद किंवा पार्श्वभूमी सेवा जोडली जात नाही.
- Linux फक्त X11 सत्रांना समर्थन देते; नेटिव्ह Wayland विंडो नियंत्रित करता येत नाहीत.

---

संपूर्ण तपशील, स्क्रीनशॉट आणि तांत्रिक माहितीसाठी पहा [संपूर्ण चीनी दस्तऐवज](README.md)


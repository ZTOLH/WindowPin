[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · **हिन्दी** · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — हमेशा ऊपर रहने वाली विंडो

नंबर या शीर्षक से विंडो चुनें और Enter दबाएँ — विंडो हमेशा ऊपर रहेगी। बिना बॉर्डर फ़ुलस्क्रीन शामिल है, और 0.6 s के भीतर Esc दो बार दबाकर मूल विंडो पर लौटा जा सकता है। Windows और Linux X11 के लिए उपलब्ध।

## मुख्य विशेषताएँ

- इंडेक्स, शीर्षक या ऐप नाम से चयन; Ctrl+F खोज, F5 रिफ़्रेश, ↑/↓ नेविगेशन, लाइव प्रीव्यू
- ऊपर पिन करें या लक्ष्य मॉनिटर को covered करने वाला बिना बॉर्डर फ़ुलस्क्रीन; हर 200 ms में टॉपमोस्ट बनाए रखता है
- Windows 2.1 प्रीव्यू में ट्रे में छिपाना, ट्रे से वापस लाना, मिनिमाइज़ और सबसे नीचे भेजना जोड़ा गया
- सहायक विंडो दिखाने/छिपाने का विकल्प; विंडो शीर्षक और प्रीव्यू स्थानीय रहते हैं, कभी सहेजे या अपलोड नहीं जाते

## त्वरित आरंभ

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) से `WindowPin.exe` या इंस्टॉलर डाउनलोड कर चलाएँ।
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH कंपोज़िटिंग WM आवश्यक):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`।
अनपिन करने और चयनकर्ता पर लौटने के लिए 0.6 s में `Esc` दो बार दबाएँ; Windows पर ट्रे आइकन पर राइट-क्लिक कर बाहर निकलें।

## सिस्टम आवश्यकताएँ

.NET Framework 4.x सहित Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH और CJK फ़ॉन्ट।

## नोट्स

- Windows बाइनरी और इंस्टॉलर असहाक्षरित (unsigned) हैं; SHA-256 सत्यापित करें। कोई स्टार्टअप एंट्री या बैकग्राउंड सेवा नहीं जोड़ी जाती।
- Linux केवल X11 सत्रों का समर्थन करता है; नेटिव Wayland विंडो नियंत्रित नहीं की जा सकतीं।

---

पूर्ण विवरण, स्क्रीनशॉट और तकनीकी जानकारी के लिए देखें [पूर्ण चीनी दस्तावेज़](README.md)


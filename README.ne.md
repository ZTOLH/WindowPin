[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · **नेपाली** · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — विन्डो सधैँ माथि राख्ने उपकरण

नम्बर वा शीर्षकले विन्डो छानेर Enter थिच्दा माथि रहन्छ। बोर्डरलेस फुलस्क्रिन र 0,6 s भित्र दोहोरो Esc ले पुनर्स्थापना समावेश छ। Windows र Linux X11 मा उपलब्ध।

## मुख्य विशेषताहरू

- इन्डेक्स, शीर्षक वा एप नामले छनोट; Ctrl+F खोजी, F5 रिफ्रेस, ↑/↓ नेभिगेसन, लाइभ प्रिभ्यू
- माथि पिन गर्ने वा लक्ष्य मनिटरमा बोर्डरलेस फुलस्क्रिन; माथिको अवस्था हरेक 200 मा कायम
- Windows 2.1 प्रिभ्यूले ट्रेमा लुकाउने, ट्रेबाट फर्काउने, मिनिमाइज र पछाडि पठाउने थप गर्छ
- सहायक विन्डो देखाउन वा लुकाउन सकिन्छ; विन्डो शीर्षक र प्रिभ्यू स्थानीय रहन्छन् र कहिल्यै सुरक्षित वा अपलोड हुँदैनन्

## छिटो सुरुवात

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) बाट `WindowPin.exe` वा इन्स्टलर डाउनलोड गरी चलाउनुहोस्।
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH कम्पोजिङ WM आवश्यक):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`।
पिन हटाउन र छनोटमा फर्कन 0,6 s भित्र `Esc` दुई पटक थिच्नुहोस्; Windows मा ट्रे आइकनमा दायाँ-क्लिक गरी बाहिर निस्कनुहोस्।

## प्रणाली आवश्यकताहरू

.NET Framework 4.x भएको Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH र CJK फन्टहरू।

## नोटहरू

- Windows बाइनरी र इन्स्टलर हस्ताक्षरित छैनन्; SHA-256 जाँच गर्नुहोस्। कुनै स्टार्टअप वा पृष्ठभूमि सेवा थपिँदैन।
- Linux ले केवल X11 सत्र मात्र समर्थन गर्छ; मूल Wayland विन्डो नियन्त्रण गर्न सकिँदैन।

## इजाजतपत्र र श्रेय

रिपोजिटरीका सूचनाहरू हेर्नुहोस्; निर्माण स्क्रिप्ट र परीक्षण: `build-windows.ps1`, `build-linux.sh`।

---

पूर्ण विवरण, स्क्रिनसट र प्राविधिक नोटहरूका लागि हेर्नुहोस् [पूर्ण चिनियाँ कागजात](README.md)


[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · **বাংলা** · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — সবসময় উপরে থাকা উইন্ডো

নম্বর বা শিরোনাম দিয়ে উইন্ডো বেছে Enter চাপুন—উইন্ডোটা সবসময় উপরে থাকবে। বর্ডারবিহীন ফুলস্ক্রিন আছে এবং 0.6 s-এর মধ্যে দুবার Esc চাপলে আগের উইন্ডোতে ফিরে যায়। Windows ও Linux X11-এর জন্য।

## মূল বৈশিষ্ট্য

- ইনডেক্স, শিরোনাম বা অ্যাপ নাম দিয়ে নির্বাচন; Ctrl+F খোঁজা, F5 রিফ্রেশ, ↑/↓ নেভিগেশন, লাইভ প্রিভিউ
- উপরে পিন বা লক্ষ্য মনিটর জুড়ে বর্ডারবিহীন ফুলস্ক্রিন; প্রতি 200 ms-এ টপমোস্ট বজায় রাখে
- Windows 2.1 প্রিভিউতে ট্রে-তে লুকানো, ট্রে থেকে ফেরত আনা, মিনিমাইজ এবং সবচেয়ে নিচে পাঠানো যোগ হয়েছে
- সহায়ক উইন্ডো দেখানো/লুকানোর বিকল্প; উইন্ডোর শিরোনাম ও প্রিভিউ স্থানীয় থাকে, কখনো সংরক্ষিত বা আপলোড হয় না

## দ্রুত শুরু

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) থেকে `WindowPin.exe` বা ইনস্টলার ডাউনলোড করে চালান।
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH কম্পোজিটিং WM প্রয়োজন):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`।
আনপিন করতে ও নির্বাচকের কাছে ফিরতে 0.6 s-এ `Esc` দুবার চাপুন; Windows-এ ট্রে আইকনে রাইট-ক্লিক করে বের হন।

## সিস্টেম প্রয়োজনীয়তা

.NET Framework 4.x সহ Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ও CJK ফন্ট।

## নোট

- Windows বাইনারি ও ইনস্টলার স্বাক্ষরহীন; SHA-256 যাচাই করুন। কোনো স্টার্টআপ এন্ট্রি বা ব্যাকগ্রাউন্ড সার্ভিস যোগ করা হয় না।
- Linux কেবল X11 সেশন সমর্থন করে; নেটিভ Wayland উইন্ডো নিয়ন্ত্রণ করা যায় না।

---

বিস্তারিত, স্ক্রিনশট ও প্রযুক্তিগত তথ্যের জন্য দেখুন [সম্পূর্ণ চীনা ডকুমেন্টেশন](README.md)


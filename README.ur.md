[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · **اردو** · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ہمیشہ اوپر رہنے والی ونڈو

نمبر یا عنوان سے ونڈو منتخب کریں اور Enter دبائیں، ونڈو ہمیشہ اوپر رہے گی۔ بے سرحد فل اسکرین بھی شامل ہے، اور 0.6 s کے اندر Esc دو بار دبا کر اصل ونڈو پر لوٹا جا سکتا ہے۔ ونڈوز اور لینکس X11 کے لیے۔

## اہم خصوصیات

- انڈیکس، عنوان یا ایپ نام سے انتخاب؛ Ctrl+F تلاش، F5 تازہ کاری، ↑/↓ نیویگیشن، لائیو پیش منظر
- اوپر پن یا ہدف مانیٹر پر پھیلا بے سرحد فل اسکرین؛ ہر 200 ms میں ٹاپ ماسٹ برقرار رکھتا ہے
- ونڈوز 2.1 پریویو میں ٹرے میں چھپانا، ٹرے سے واپس لانا، منیمائز اور سب سے نیچے بھیجنا شامل
- معاون ونڈو دکھانے/چھپانے کا اختیار؛ ونڈو کے عنوانات اور پیش منظر مقامی رہتے ہیں، کبھی محفوظ یا اپ لوڈ نہیں ہوتے

## فوری آغاز

ونڈوز: [Releases](https://github.com/ZTOLH/WindowPin/releases) سے `WindowPin.exe` یا انسٹالر ڈاؤن لوڈ کریں اور چلائیں۔
لینکس x86-64 / X11 (GTK 3.24، XComposite، EWMH کمپوزٹنگ WM ضروری):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`۔
پن ہٹانے اور منتخب کرنے والے پر لوٹنے کے لیے 0.6 s میں `Esc` دو بار دبائیں؛ ونڈوز میں ٹرے آئیکن پر رائٹ کلک کر کے باہر نکلیں۔

## سسٹم کی ضروریات

.NET Framework 4.x کے ساتھ ونڈوز 10/11؛ لینکس x86-64، glibc 2.34+، GTK 3.24، X11/XComposite/EWMH اور CJK فونٹس۔

## نوٹس

- ونڈوز بائنری اور انسٹالر دستخط شدہ نہیں؛ SHA-256 تصدیق کریں۔ کوئی اسٹارٹ اپ اندراج یا بیک گراؤنڈ سروس شامل نہیں کی جاتی۔
- لینکس صرف X11 سیشنز کی حمایت کرتا ہے؛ مقامی Wayland ونڈوز پر قابو نہیں پایا جا سکتا۔

---

مکمل تفصیلات، اسکرین شاٹس اور تکنیکی معلومات کے لیے دیکھیں [مکمل چینی دستاویزات](README.md)


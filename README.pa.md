[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · **لہندا پنجابی** · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ہمیشہ اُتے رہن والی ونڈو

نمبر یا عنوان نال ونڈو چُنو تے Enter دباؤ — ونڈو ہمیشہ اُتے رہوے گی۔ بے سرحد فل سکرین وی اے، تے 0.6 s وچ Esc دو وار دبا کے پچھلی ونڈو اُتے مڑ آ سکدے او۔ ونڈوز تے لینکس X11 واسطے۔

## اہم خصوصیتاں

- انڈیکس، عنوان یا ایپ دے ناں نال چُنائی؛ Ctrl+F لبھن، F5 تازا کرن، ↑/↓ ٹران، لائیو پریویو
- اُتے پن کرن یا نشانے والی سکرین اُتے پھیلیا بے سرحد فل سکرین؛ ہر 200 ms وچ ٹاپ ماسٹ برقرار
- ونڈوز 2.1 پریویو وچ ٹرے وچ لُکاؤن، ٹرے توں مڑ لیاؤن، منائمائز تے سبتوں ہیٹھاں بھیجن شامل
- مددگار ونڈو دکھاؤن/لُکاؤن دا اختیار؛ ونڈو دے عنوان تے پریویو صرف مقامی رہندے نيں، کدے محفوظ یا اپ لوڈ نئیں ہُندے

## جلدی شروعات

ونڈوز: [Releases](https://github.com/ZTOLH/WindowPin/releases) توں `WindowPin.exe` یا انسٹالر ڈاؤن لوڈ کر کے چلاؤ۔
لینکس x86-64 / X11 (GTK 3.24، XComposite، EWMH کمپوزٹنگ WM ضروری):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`۔
پن اُتھاون تے چُنائی اُتے مڑ آؤن واسطے 0.6 s وچ `Esc` دو وار دباؤ؛ ونڈوز وچ ٹرے آئیکن اُتے سجّا کلیک کر کے نکل جاؤ۔

## سسٹم دیاں لوڑاں

.NET Framework 4.x نال ونڈوز 10/11؛ لینکس x86-64، glibc 2.34+، GTK 3.24، X11/XComposite/EWMH تے CJK فونٹ۔

## نوٹس

- ونڈوز بائنری تے انسٹالر اُتے دستخط نئیں؛ SHA-256 تصدیق کرو۔ کوئی سٹارٹ اپ اندراج یا پچھوکڑ سروس نئیں جُڑدی۔
- لینکس صرف X11 سیشنز دی حمایت کردا اے؛ مقامی Wayland ونڈوواں اُتے قابو نئیں پایا جا سکدا۔

---

مکمل تفصیل، سکرین شاٹ تے تکنیکی نوٹس واسطے ویکھو [مکمل چینی دستاویزات](README.md)


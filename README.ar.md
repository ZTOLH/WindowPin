[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · **مصرى** · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — أداة إبقاء النافذة في المقدمة

اختر نافذة بالرقم أو العنوان واضغط Enter لتبقى دائماً في الأعلى. تتضمن ملء الشاشة بلا إطار، والضغط على Esc مرتين خلال 0.6 s للعودة إلى النافذة الأصلية. متوفرة لويندوز ولينكس X11.

## المميزات الرئيسية

- اختيار بالفهرس أو العنوان أو اسم التطبيق؛ Ctrl+F للبحث، F5 للتحديث، ↑/↓ للتنقل، معاينة مباشرة
- تثبيت في الأعلى أو ملء الشاشة بلا إطار يغطي الشاشة المستهدفة؛ الحفاظ على الطبقة العلوية كل 200 ms
- معاينة ويندوز 2.1 تضيف الإخفاء إلى شريط المهام، الاستعادة منه، التصغير والإرسال إلى الأسفل
- خيار إظهار أو إخفاء النوافذ المساعدة؛ عناوين النوافذ والمعاينات تبقى محلية ولا تُحفظ أو تُرفع أبداً

## البدء السريع

ويندوز: حمّل `WindowPin.exe` أو المثبت من [Releases](https://github.com/ZTOLH/WindowPin/releases) وشغّله.
لينكس x86-64 / X11 (يتطلب GTK 3.24 وXComposite ومدير نوافذ يدعم EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
اضغط `Esc` مرتين خلال 0.6 s لإلغاء التثبيت والعودة إلى قائمة الاختيار؛ على ويندوز انقر بالزر الأيمن على أيقونة شريط المهام للخروج.

## متطلبات النظام

ويندوز 10/11 مع .NET Framework 4.x؛ لينكس x86-64، glibc 2.34+، GTK 3.24، X11/XComposite/EWMH وخطوط CJK.

## ملاحظات

- ملفات ويندوز والمثبت غير موقّعة؛ تحقق من SHA-256. لا يُضاف أي إقلاع تلقائي أو خدمة في الخلفية.
- يدعم لينكس جلسات X11 فقط؛ لا يمكن التحكم بنوافذ Wayland الأصلية.

---

للتفاصيل الكاملة واللقطات والملاحظات التقنية، راجع [التوثيق الصيني الكامل](README.md)


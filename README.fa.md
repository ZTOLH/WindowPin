[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · **فارسی (ایران)** · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ابزار نگه‌داشتن پنجره در بالا

پنجره را با شماره یا عنوان انتخاب کنید و Enter بزنید تا همیشه در بالا بماند. حالت تمام‌صفحه بدون حاشیه دارد و با دو بار فشار Esc در 0.6 s به پنجره پیشین بازمی‌گردد. برای ویندوز و لینوکس X11.

## ویژگی‌های اصلی

- انتخاب با شماره، عنوان یا نام برنامه؛ Ctrl+F جستجو، F5 به‌روزرسانی، ↑/↓ پیمایش، پیش‌نمایش زنده
- سنجاق به بالا یا تمام‌صفحه بدون حاشیه پوشاننده مانیتور هدف؛ حفظ بالاترین لایه هر 200 ms
- پیش‌نمایش ویندوز 2.1 دارای پنهان‌سازی به سینی، بازیابی از سینی، کوچک‌سازی و ارسال به پایین‌ترین لایه
- گزینه نمایش/پنهان‌سازی پنجره‌های کمکی؛ عناوین و پیش‌نمایش‌ها محلی می‌مانند و هرگز ذخیره یا بارگذاری نمی‌شوند

## شروع سریع

ویندوز: `WindowPin.exe` یا نصب‌کننده را از [Releases](https://github.com/ZTOLH/WindowPin/releases) دانلود و اجرا کنید.
لینوکس x86-64 / X11 (نیازمند GTK 3.24، XComposite و مدیر پنجره با پشتیبانی EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
برای برداشتن سنجاق و بازگشت به فهرست، 0.6 s دو بار `Esc` بزنید؛ در ویندوز روی آیکون سینی راست‌کلیک و خارج شوید.

## نیازمندی‌های سیستم

ویندوز 10/11 با .NET Framework 4.x؛ لینوکس x86-64، glibc 2.34+، GTK 3.24، X11/XComposite/EWMH و فونت‌های CJK.

## نکات

- فایل اجرایی و نصب‌کننده ویندوز امضا نشده‌اند؛ SHA-256 را بررسی کنید. هیچ ورودی استارتاپ یا سرویس پس‌زمینه اضافه نمی‌شود.
- لینوکس تنها نشست‌های X11 را پشتیبانی می‌کند؛ پنجره‌های بومی Wayland قابل کنترل نیستند.

---

برای جزئیات کامل، تصاویر و نکات فنی به [مستندات کامل چینی](README.md)


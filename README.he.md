[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · **עברית** · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — כלי לשמירת חלון בחזית

בחרו חלון לפי מספר או כותרת ולחצו Enter כדי להשאיר אותו בחזית. כולל מסך מלא ללא מסגרת ושחזור בלחיצה כפולה על Esc תוך 0,6 שנ׳. זמין ל־Windows ול־Linux X11.

## תכונות עיקריות

- בחירה לפי אינדקס, כותרת או שם אפליקציה; Ctrl+F חיפוש, F5 רענון, ↑/↓ ניווט, תצוגה מקדימה חיה
- הצמדה בחזית או מעבר למסך מלא ללא מסגרת על המסך היעד; מצב העליון נשמר כל 200 מ״ש
- תצוגה מקדימה של Windows 2.1 מוסיפה הסתרה למגש, שחזור מהמגש, מזעור ושליחה לרקע
- ניתן להציג או להסתיר חלונות עזר; כותרות ותצוגות מקדימות נשארות מקומיות ואינן נשמרות או מועלות

## התחלה מהירה

Windows: הורידו את `WindowPin.exe` או את חבילת ההתקנה מ־[Releases](https://github.com/ZTOLH/WindowPin/releases) והפעילו.
Linux x86-64 / X11 (נדרשים GTK 3.24, XComposite, מנהל חלונות עם הרכבת EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
לחצו פעמיים על `Esc` תוך 0,6 שנ׳ כדי לבטל את ההצמדה ולחזור לבחירה; ב־Windows לחצו לחיצה ימנית על סמל המגש ליציאה.

## דרישות מערכת

Windows 10/11 עם .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH וגופני CJK.

## הערות

- קבצי הבינארי וחבילת ההתקנה של Windows אינם חתומים; בדקו SHA-256. אין הוספת רשומת הפעלה או שירות רקע.
- Linux תומך רק בהפעלות X11; לא ניתן לשלוט בחלונות Wayland מקומיים.

## רישיון וקרדיטים

ראו את ההערות במאגר; סקריפטי בנייה ובדיקות: `build-windows.ps1`, `build-linux.sh`.

---

לכל הפרטים, צילומי מסך והערות טכניות ראו ב [תיעוד מלא בסינית](README.md)


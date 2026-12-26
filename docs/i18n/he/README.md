[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

לכל הפרטים, צילומי מסך והערות טכניות ראו ב [תיעוד מלא בסינית](../../../README.md)


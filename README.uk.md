[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · **Українська** · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Інструмент закріплення вікна поверх інших

Виберіть вікно за номером або назвою та натисніть Enter, щоб утримувати його поверх інших. Включає безрамковий повноекранний режим і повернення подвійним натисканням Esc протягом 0,6 с. Доступно для Windows і Linux X11.

## Ключові можливості

- Вибір за індексом, назвою чи ім'ям застосунку; Ctrl+F пошук, F5 оновлення, ↑/↓ навігація, живий попередній перегляд
- Закріплення поверх інших або перемикання на безрамковий повний екран цільового монітора; стан закріплення підтримується кожні 200 мс
- Попередній перегляд Windows 2.1 додає приховування в трей, відновлення з трею, згортання та переміщення на задній план
- Допоміжні вікна можна показувати чи ховати; назви й попередні перегляди вікон залишаються локальними та ніколи не зберігаються чи не завантажуються

## Швидкий старт

Windows: завантажте `WindowPin.exe` або інсталятор із [Releases](https://github.com/ZTOLH/WindowPin/releases) і запустіть.
Linux x86-64 / X11 (потрібні GTK 3.24, XComposite, WM із композицією EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Двічі натисніть `Esc` протягом 0,6 с, щоб відкріпити вікно й повернутися до вибору; у Windows клацніть правою кнопкою піктограму в треї для виходу.

## Системні вимоги

Windows 10/11 із .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH і шрифти CJK.

## Примітки

- Бінарні файли й інсталятор Windows не підписані; перевірте SHA-256. Запис у автозапуск і фонова служба не додаються.
- Linux підтримує лише сеанси X11; нативні вікна Wayland не можуть керуватися.

## Ліцензія та авторство

Див. відомості в репозиторії; скрипти збірки й тести: `build-windows.ps1`, `build-linux.sh`.

---

Усі деталі, скріншоти та технічні примітки див. у [Повна документація китайською](README.md)


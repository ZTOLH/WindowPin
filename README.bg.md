[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · **Български** · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Инструмент за задържане на прозорец отгоре

Изберете прозорец по номер или заглавие и натиснете Enter, за да го задържите отгоре. Включва безрамков цял екран и възстановяване с двойно Esc в рамките на 0,6 s. Достъпен за Windows и Linux X11.

## Основни функции

- Избор по индекс, заглавие или име на приложение; Ctrl+F търсене, F5 опресняване, ↑/↓ навигация, жив преглед
- Закачане отгоре или превключване към безрамков цял екран на целевия монитор; състоянието се поддържа на всеки 200 ms
- Предварителният преглед на Windows 2.1 добавя скриване в таблата, възстановяване, минимизиране и изпращане на заден план
- Спомагателните прозорци могат да се показват или скриват; заглавията и прегледите остават локални и никога не се запазват или качват

## Бърз старт

Windows: изтеглете `WindowPin.exe` или инсталационния пакет от [Releases](https://github.com/ZTOLH/WindowPin/releases) и стартирайте.
Linux x86-64 / X11 (изискват се GTK 3.24, XComposite, WM с композиция EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Натиснете `Esc` два пъти в рамките на 0,6 s за откачане и връщане към избора; на Windows щракнете с десен бутон върху иконата в таблата за изход.

## Системни изисквания

Windows 10/11 с .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH и CJK шрифтове.

## Бележки

- Бинарните файлове и инсталационният пакет за Windows не са подписани; проверете SHA-256. Не се добавя запис при стартиране или фонова услуга.
- Linux поддържа само X11 сесии; родните Wayland прозорци не могат да се управляват.

## Лиценз и признание

Вижте бележките в хранилището; скриптове за компилация и тестове: `build-windows.ps1`, `build-linux.sh`.

---

За всички подробности, екранни снимки и технически бележки вижте [Пълна документация на китайски](README.md)


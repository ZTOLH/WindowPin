[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · **Polski** · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Narzędzie do utrzymywania okna na wierzchu

Wybierz okno po numerze lub tytule i naciśnij Enter, aby utrzymać je na wierzchu. Obsługuje też pełny ekran bez ramki oraz przywrócenie podwójnym naciśnięciem Esc w ciągu 0,6 s. Dostępne dla Windows i Linux X11.

## Główne funkcje

- Wybór po indeksie, tytule lub nazwie aplikacji; Ctrl+F wyszukiwanie, F5 odświeżanie, ↑/↓ nawigacja, podgląd na żywo
- Przypięcie na wierzchu lub przełączenie w pełny ekran bez ramki na docelowym monitorze; stan najwyższego okna utrzymywany co 200 ms
- Wersja zapoznawcza Windows 2.1 dodaje ukrywanie do zasobnika, przywracanie z zasobnika, minimalizację i przenoszenie na spód
- Opcjonalne pokazywanie/ukrywanie okien pomocniczych; tytuły i podglądy okien pozostają lokalne i nigdy nie są zapisywane ani wysyłane

## Szybki start

Windows: pobierz `WindowPin.exe` lub instalator z [Releases](https://github.com/ZTOLH/WindowPin/releases) i uruchom.
Linux x86-64 / X11 (wymagane GTK 3.24, XComposite, WM z kompozycją EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Naciśnij dwukrotnie `Esc` w ciągu 0,6 s, aby odpiąć okno i wrócić do wyboru; w Windows kliknij prawym przyciskiem ikonę w zasobniku, aby zakończyć.

## Wymagania systemowe

Windows 10/11 z .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i czcionki CJK.

## Uwagi

- Pliki binarne i instalator Windows nie są podpisane; zweryfikuj SHA-256. Nie dodawany jest wpis autostartu ani usługa w tle.
- Linux obsługuje wyłącznie sesje X11; natywne okna Wayland nie mogą być sterowane.

## Licencja i autorstwo

Zobacz informacje w repozytorium; skrypty budowania i testy: `build-windows.ps1`, `build-linux.sh`.

---

Szczegóły, zrzuty ekranu i uwagi techniczne znajdziesz w [Pełna dokumentacja po chińsku](README.md)


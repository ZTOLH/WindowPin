[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

Szczegóły, zrzuty ekranu i uwagi techniczne znajdziesz w [Pełna dokumentacja po chińsku](../../../README.md)


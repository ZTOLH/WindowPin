[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Пенжере виниз кь grind

Пенжередин номер яки ugly заголовок йаз ва Enter ягъиз, пенжере виниз кьзаwa; 0.6 с ичидӏе кьве Esc ягъиз эл.changed. Windows ва Linux X11 версиялар ава.

## Функциялар

- Номер, заголовок яки app патал; Ctrl+F, F5, ↑/↓, live preview
- Виниз кьун яки рамкасуз fullscreen; 200 ms чине кьун
- Windows 2.1: tray-диз, эл.changed, minimized, лад-диз
- Кумягчи пенжере; заголовокар ва preview тек локальный, садни save/ upload ийизвач

## Ваддик Башлаву

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases)Distance `WindowPin.exe` клик.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Кьве `Esc` (0.6 с ичидӏе) виниз кьун акъудда.

## Талабар

Windows.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH.

## Кьетӏен ахвар

- Windows installer ва программа код-sign ийизвач; SHA-256 тест ийиз; автозапуск ва фон service авач.
- Linux тек X11; Waylandда window патал ишлемейда.

## Лицензия ва рахмет

Репозиторийда авай declaration; `build-windows.ps1`, `build-linux.sh`.

---

Вириrolysis Details, сиретар ва тафсифат патал [Китай чӏалдин сад-сад README](../../../README.md)


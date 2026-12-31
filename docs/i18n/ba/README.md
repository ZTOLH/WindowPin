[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Һәр ваҡыт өҫтә тәҙрә ҡоралы

Һан йәки исем буйынса тәҙрәне һайлағыҙ һәм уны өҫтән ҡалдырыу өсөн Enter төймәһенә баҫығыҙ.

## Ҡалыптар

- Индекс, атама йәки ҡушымта исеме буйынса һайларға; Ctrl+F эҙләү өсөн, F5 яңыртыу өсөн, ↑/↓ навигация өсөн, тере күреү
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms. өҫкө экранда йәбештерергә йәки ситкеһеҙ экранға күсергә
- Windows 2.1 превьюһында йәшеренде-һабаҡҡа, тергеҙеүҙе табаҡтан, минимизациялауҙы һәм аҫҡа ебәреүҙе өҫтәй
- Ярҙамсы тәҙрәләрҙе күрһәтеү йәки йәшереү; тәҙрә атамалары һәм алдан ҡарауҙар урында һаҡланалар һәм бер ҡасан да һаҡланмайҙар йәки йөкләтелмәйҙәр

## Тиҙҙән башлау

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) сайтынан `WindowPin.exe` йәки инсталляторҙы күсереп алырға һәм уны эшләтеп ебәрергә.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH WM композицияһын талап итә):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` төймәһенә 0,6 секунд эсендә ике тапҡыр баҫып, төймәгә кире ҡайтырға; Windows системаһында тышҡа сығыу өсөн тәрилкә иконаһын уңдан төймәгә баҫығыҙ.

## Талаптар

Windows 10/11 менән.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH һәм CJK шрифттары.

## Иҫкәрмәләр

- Windows бинар файлдары һәм инсталлятор ҡултамғаһыҙ; SHA-256 тикшерегеҙ.
- Linux тик X11 сессияларын ғына хуплай; Wayland тәҙрәләре менән идара итеү мөмкин түгел.

## Лицензия һәм кредит

Репозиторий тураһында белдереүҙәрҙе ҡарағыҙ; скрипттар һәм һынауҙар төҙөү: `build-windows.ps1`, `build-linux.sh`.

---

Тулыраҡ мәғлүмәт, скриншоттар һәм тулы документация өсөн [Төп ябайлаштырылған ҡытай уҡытыу](../../../README.md)


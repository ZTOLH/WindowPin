[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Алл-он-топ термосин келмш

Нүдн цонхн нөмрәр болн титмләр, эннь энүг икдҗ өгх. Эннь оньган-нүүрнә дүрвүлг биш болhад, тер мет 0.6 секнд Esc туглахад, тернь бәәдлиг эргҗ өгдг. Тегәд Windows hәм Linux X11-д келтн.

## Хоhн

- Сүлҗнә index, title or app name; Ctrl+F to search, F5 to refresh, ↑/↓ to navigate, live preview
- җүлнд хадһллһн or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms
- Windows 2.1 превьюд әәмшг-хаҗад, сэргэх-хаҗәд, минимизациерь и отправка-вниз
- Үтәгнә бәәдлд үүлн болн нег-негн өгҗ чадх; үүдән тускар келж, өмн үзсн зургуд хадҗлгдв

## Хоhн-хаҗа

Windows: дөн-дүлҗ `WindowPin.exe` or the installer from [Releases](https://github.com/ZTOLH/WindowPin/releases) болн йовад.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Ubuntu (Убунту) — 10.2-д `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin` базлгдсн.
-г 12 `Esc` секундин дотор ик удаад даҗад, эннь пинчн кеһәд, эргәд ирхнә; Windows-т, баруун клацахн тугта icon-игсн болhар.

## Нууцла

Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH and CJK fonts.

## Нууц

- Windows binary болн виндовс-инсталляторнь энсигнләгдҗән биш; харһ SHA-256. Нүүрд кергүллһнә неигәнә бәәдлтә, чигн негнь нэмж өгнә.
- Linux энүг үүлдврт йовҗахд, X11-н сесснь чигн эс чадна.

## Лицензь

Нүүрн репозиториин тускар келх; бичҗ авх скриптс болн тест: `build-windows.ps1`, `build-linux.sh`.

---

Хальмг улсин нерн болҗ, эннь хальмг келн-улсин гермүдин тускар келх. [Бүтэн Хялбаршуулсан Хятад README](../../../README.md)


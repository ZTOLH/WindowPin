[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Da-so-wɔn-anim Window Dwumadie

Yi window bi fa number anaa title so na mia Enter to ma no ntena anim. Ɛne fullscreen a enni border na ɛsan de target no si hɔ wɔ 0.6 s mu. Ɛwɔ hɔ ma Windows ne Linux X11.

## Nneɛma a ɛwɔ hɔ

- Yi firi index, title anaa app din; Ctrl+F hwehwɛ, F5 yɛ refresh, ↑/↓ kɔ navigate, live preview
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms
- Windows 2.1 nhwehwԑmu de hid-to-tray, restore from tray, minimize ne send-to-bottom ka ho
- Wobɛtumi ayi paneɛ a ɛboa no adi anaa wode asie; paneɛ titire ne nhyehyeɛ no kɔ so wɔ baabiara na wɔnkora so anaa wɔmmɔ so da

## Ahyɛase a Ɛtwa Ntɛm

Windows: twe `WindowPin.exe` anaa installer no firi [Releases](https://github.com/ZTOLH/WindowPin/releases) hɔ na fa di dwuma.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM ho hia):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Mia `Esc` mprenu wɔ anibu 0.6 mu ma no nhyia na san kɔ ɔpawfoɔ hɔ; wɔ Windows so no, mia wo nifa so wɔ tray icon no so na yi firi hɔ.

## Nsεm a wɔde di dwuma

Windows 10/11 ne.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ne CJK nkyerɛwde.

## Nkrataa ahodoɔ a etwa sɛ yɛhyehyɛ

- Windows binaries ne installer no nni nsaano; hwɛ SHA-256. Wɔmfa nhyɛase anaa mfitiase dwumadie biara nka ho.
- Linux boa X11 nhyiamu nkoara; wontumi nni Wayland mfɛnsere no so.

## Adwumayɛ ho agyinatuo ne nkontaabu

See repository notices; build scripts and tests: `build-windows.ps1`, `build-linux.sh`.

---

Sɛ wopɛ nsɛm pii a ɛfa screenshots ne documentation nyinaa ho a, hwɛ [Chinafo Akenkan a Wɔahyɛ no Fɛ](../../../README.md)


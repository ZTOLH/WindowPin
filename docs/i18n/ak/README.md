[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Bere nyinaa-wɔ-Top Mfɛnsere Adwinnade

Yi window bi fa ne din anaa n'abodin so na to Enter so ma no ntena anim. Ɛne nea enni hyeɛ mu wɔ afidie no nyinaa so, na ɛde nea ɛrepɛ no san ba bere a woabobɔ Esc mprenu so wɔ anibu 0.6 mu. Ɛwɔ hɔ ma Windows ne Linux X11.

## Nneɛma a ɛwɔ hɔ

- Yi ne din, title anaa app din; Ctrl+F hwehwɛ, F5 yɛ foforo, ↑/↓ kɔ navigate, live preview
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost maintained every 200 ms (Ɛwɔ mfoni no so a, fa yɛ no sɛ ɛrekata anim)
- Windows 2.1 nhwehwԑmu de hid-to-tray, restore from tray, minimize na send-to-bottom ka ho
- Worepɛ a, kyerɛ anaa fa mmoa mfɛnsere sie; mpuntuo din ne nhwehwԑmu no ntena hɔ na wɔnkora so anaa wɔmmɔ so da

## Ahyɛase a Ɛtwa Ntɛm

Windows: twe `WindowPin.exe` anaa nea wɔde siesie firi [Releases](https://github.com/ZTOLH/WindowPin/releases) na yɛ no.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH a ɛhia sɛ w'ɔde yɛ adwuma wɔ WM mu):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Twetwe `Esc` mprenu wɔ 0.6 s mu na woayi no afi hɔ asan akɔ paw no; w'ahwε Windows so a, mia nifa so fa tray icon no so na twe afiri no mu.

## Nsεm a wɔde di dwuma

Windows 10/11 a.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ne CJK nkyerɛwee.

## Nkrataa ahodoɔ a etwa sɛ yɛhyehyɛ

- Windows binaries ne installer no nni nsaano; hwɛ SHA-256. Wɔmfa nhyɛase anaa mfidie a ɛwɔ akyi ho nka ho.
- Linux boa X11 nhyiamu nkoara; wontumi nni Wayland windows a w'adi so.

## Adwumayɛ ho agyinatuo ne nkontaabu

Hwɛ nkorahodie nnwoma; yɛ scripts ne nsɔhwɛ: `build-windows.ps1`, `build-linux.sh`.

---

Sɛ wopɛ nsɛm pii a ɛfa screenshots ne documentation nyinaa ho a, hwɛ [Chinafo Akenkan a Wɔahyɛ no Fɛ](../../../README.md)


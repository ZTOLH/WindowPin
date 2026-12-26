[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Tool para panatilihing nasa itaas ang window

Pumili ng window ayon sa numero o pamagat at pindutin ang Enter para panatilihin itong nasa itaas. May kasamang borderless fullscreen at pagbabalik gamit ang dobleng Esc sa loob ng 0,6 s. Magagamit para sa Windows at Linux X11.

## Mga Pangunahing Tampok

- Pumili ayon sa index, pamagat o pangalan ng app; Ctrl+F paghahanap, F5 refresh, ↑/↓ pag-navigate, live preview
- I-pin sa itaas o lumipat sa borderless fullscreen sa target monitor; pinapanatili ang topmost bawat 200 ms
- Ang Windows 2.1 preview ay nagdaragdag ng hide-to-tray, restore mula sa tray, minimize at send-to-bottom
- Maaaring ipakita o itago ang helper windows; ang mga pamagat at preview ay nananatiling lokal at hindi kailanman sine-save o ina-upload

## Mabilis na Pagsisimula

Windows: i-download ang `WindowPin.exe` o installer mula sa [Releases](https://github.com/ZTOLH/WindowPin/releases) at patakbuhin.
Linux x86-64 / X11 (kailangan ang GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pindutin ang `Esc` nang dalawang beses sa loob ng 0,6 s para i-unpin at bumalik sa picker; sa Windows i-right click ang tray icon para lumabas.

## Mga Kinakailangan sa System

Windows 10/11 na may .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH at CJK fonts.

## Mga Tala

- Ang mga binary at installer ng Windows ay hindi signed; i-verify ang SHA-256. Walang idinadagdag na startup entry o background service.
- Sinusuportahan ng Linux ang X11 sessions lamang; hindi makokontrol ang native Wayland windows.

## Lisensya at Kredito

Tingnan ang mga notice sa repository; build scripts at tests: `build-windows.ps1`, `build-linux.sh`.

---

Para sa buong detalye, screenshot at teknikal na tala, tingnan ang [Buong dokumentasyong Tsino](../../../README.md)


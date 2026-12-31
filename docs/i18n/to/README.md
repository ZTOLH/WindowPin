[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - 'Oku-'ikai-fakakau ki he Tauhi Fakafuofua

Faka'aonga'i ha fika 'e he ngaahi me'a lahi pe e hingoa pea fakasiaki Enter ke tau'i ia ki he pito. Ko hono aofia ai mo e sipinga katoa kuo pau ke mavahe mei he Esc, ka tuku mai ia ki ha taha 'o e 0.6 s. Ke lava ki he Windows mo Linux X11.

## Faka'aonga'i

- 10.2 'Oku faka'aonga'i e ngaahi founga ke fai ai ha fakamatala lahi ange ki he polokalama, hange ko e Ctrl+F ke fokotu'u pe F5 ke fakalelei'i
- Faka'aonga'i 'a e ngaahi me'a fakangatangata ki he monitor; ke ma'u ia kotoa pe 200 ms
- Windows 2.1 faka'ata 'o e ngaahi me'a ko ia, ke toe fokotu'u mai mei he tray, lahi ange mo e tuku-ki-e taha
- Fakatū mai pe fakatupu e ngaahi fuʻu tokoni; ko e ngaahi hingoa 'o e fuʻe mo'ui ki he fonua pea ʻikai te nau toenga pe tukuaki'i

## Fakahingoa ʻo e Faʻahinga

Windows: download `WindowPin.exe` pe ko e installer mei he [Releases] (https://github.com/ZTOLH/WindowPin/releases) pea ne lava ke fakahoko ia.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Ko e ngaahi fakangatangata 'o Debian/Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` ʻe ua he 0.6 s ke fakaʻaongaʻi mo haʻu ki he picker; ki Windows, te ke kaunga 'a e ngaahi me'angaue ki hono hoko atu.

## Requirements

Windows 10/11 mo e.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH pea mo e ngaahi me'a 'o e CJK.

## Fakahinohino

- ʻOku faka'aongaʻi e ngaahi me'angaue Windows mo e polokalama fakakomipiuta; vakai ki he SHA-256. 'E ʻikai toe tānaki ha fakamatala fekau'aki mo e fokotu'u pe ha ngāue fakakaume'a.
- ʻOku tokoniʻi e Linux ki he ngaahi fakataha X11 ia; 'oku fakangatangata ai e fungani Wayland.

## Laiseni mo e ngaahi totongi

Kainga ki he ngaahi fakamatala fakaikiiki; fokotu'u scripts mo e ngaahi sipinga: `build-windows.ps1`, `build-linux.sh`.

---

ʻI he ngaahi fakamatala lahi ange, screenshots mo e ngaahi tohi ngāue kotoa pē, vakai ki [Full Simplified Chinese README](../../../README.md)


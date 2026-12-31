[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Always-on-Top Windows cuab yeej

Xaiv ib lub qhov rais los ntawm tus lej lossis npe thiab nias Enter kom cia nws nyob saum toj. Ntxiv rau borderless fullscreen thiab rov qab tau cov hom phiaj nrog ob zaug Esc nyem hauv 0,6 s. Muaj rau Windows thiab Linux X11.

## Cov yam ntxwv

- Xaiv los ntawm index, lub npe lossis app lub npe; Ctrl + F mus nrhiav, F5 kom refresh, ↑ / ↓ mus saib, live preview
- Pin rau saum lossis hloov mus rau borderless fullscreen uas npog lub hom phiaj monitor; topmost tau khaws cia txhua 200 ms
- Windows 2.1 preview ntxiv hide-to-tray, rov qab los ntawm tray, txo thiab xa mus rau hauv qab
- Qhia lossis zais cov qhov rai pab; lub npe thiab kev saib ua ntej ntawm cov qhov rais nyob hauv zos thiab tsis tau khaws cia los yog upload

## Ntxiv mus

Windows: download tau `WindowPin.exe` los yog tus neeg nruab ntawm [Tshaj tawm] (https://github.com/ZTOLH/WindowPin/releases) thiab khiav nws.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM xav tau):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` ob zaug hauv 0.6 s mus unpin thiab rov qab rau lub picker; nyob rau hauv Windows, right-click the tray icon to exit.

## Cov kev xav tau

Windows 10/11 nrog.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH thiab CJK fonts.

## Nqe

- Windows cov ntaub ntawv binary thiab kev nruab tsis tau raug sau npe; xyuas SHA-256. Tsis muaj qhov pib dua los sis lub hauv paus kev pab cuam yuav ntxiv rau.
- Linux tsuas txhawb X11 session xwb; Wayland windows tsis tuaj yeem tswj tau.

## Daim ntawv tso cai & Credits

Saib cov ntawv ceeb toom ntawm lub chaw khaws ntaub ntawv; tsim cov lus sau thiab kev kuaj: `build-windows.ps1`, `build-linux.sh`.

---

Rau ntau yam ntxiv, screenshots thiab tag nrho cov ntaub ntawv, saib [Full Simplified Chinese README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Tool (Ohun tí ó máa ń wà ní orí wíńdò)

Yan window nipa nọmba tabi akọle ki o tẹ Enter lati tọju rẹ lori oke. pẹlu borderless fullscreen ati pada si ibi-afẹde pẹlu titẹ meji Esc laarin 0.6 s. wa fun Windows ati Linux X11.

## Àwọn Àmì

- Yan nipasẹ itọka, akọle tabi orukọ ohun elo; Ctrl+F lati wa, F5 lati tunṣe, ↑/↓ lati lọ kiri, awotẹlẹ laaye
- Pin lori oke tabi yipada si iboju kikun ti ko ni aala ti o bo iboju ibi-afẹde; topmost ṣetọju gbogbo 200 ms
- Windows 2.1 preview ń fi ìpamọ́-sí-àpótí, àtúnṣe láti inú àpótí, dínkù àti ránṣẹ́ sí ìsàlẹ̀
- Àyè láti fi àwọn fèrèsé olùrànlọ́wọ́ hàn tàbí pa wọ́n mọ́; àkọlé àti àwòkọ́ṣe fèrèsẹ̀ máa ń wà ládùúgbò, wọn kì í sì í fipamọ́ tàbí gbé e

## Ẹsẹ̀kẹsẹ̀ Yí Iṣẹ́ Dání

Windows: ṣe igbasilẹ `WindowPin.exe` tabi ẹrọ fifi sori ẹrọ lati [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ki o si ṣiṣẹ.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM required):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tẹ `Esc` lẹẹmeji laarin 0.6 s lati tu ati pada si olutọ; lori Windows, tẹ ọtun-tẹ aami tray lati jade.

## Àwọn Ohun Tí A Nílò

Windows 10/11 pẹlu.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ati awọn nkọwe CJK.

## Àwọn àlàyé

- Àwọn ìdìpọ̀ méjì Windows àti olùfi sori ẹrọ kò ní àmì; ṣàyẹ̀wò SHA-256. Kò sí àkọsílẹ̀ ìbẹ̀rẹ̀ tàbí iṣẹ́ àyíká tí a fi kún un.
- Linux n ṣe atilẹyin awọn akoko X11 nikan; a ko le ṣakoso awọn window Wayland abinibi.

## Ètò àti Àǹfààní

Wo awọn akiyesi ibi ipamọ; kọ awọn iwe afọwọkọ ati awọn idanwo: `build-windows.ps1`, `build-linux.sh`.

---

Fún ìsọfúnni síwájú sí i, àwọn àwòrán àpapọ̀ àti ìwé tó kún fún ẹ̀rí, wo [ÀWỌN Ẹ̀SÍ TÓ WÒ DÁKÙTÚ Lórí èdè Ṣáínà](../../../README.md)


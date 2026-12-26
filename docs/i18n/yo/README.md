[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Ohun elo window nigbagbogbo lori oke

Yan window kan nipa nọmba tabi akọle ki o tẹ Enter lati tọju rẹ lori oke. O pẹlu borderless fullscreen ati pada awọn ibi-afẹde pẹlu a double Esc tẹ laarin 0.6 s.

## Àwọn Àmì

- Yan nipa akojọ, akọle tabi orukọ app; Tẹ F lati wa, F5 lati ṣe imudojuiwọn, ↑/↓ lati rin irin-ajo, wiwo iṣaju laaye
- Pin lori oke tabi yipada si iboju kikun ti ko ni aala ti o bo iboju ti ibi-afẹde; a ṣe itọju oke ni gbogbo 200 ms
- Windows 2.1 àtẹ̀lẹ̀ ṣafikun ipamọ sí pẹpẹ, ṣe atunṣe lati pẹpẹ, dín kù ati fi ranṣẹ si isalẹ
- Fún àtinúṣe, fi àwọn ìsọfúnni tó ń ranni lọ́wọ́ hàn tàbí kó o pa wọ́n mọ́; àwọn àkọlé àti ìmúṣẹ ojúewé dúró níbí tí wọn ò sì rí i pé a ti fipamọ̀ wọn tàbí ká gbé e sórí

## Ẹsẹ̀kẹsẹ̀ Yí Iṣẹ́ Dání

Windows: gba `WindowPin.exe` tabi ẹrọ asẹ lati [Releases](https://github.com/ZTOLH/WindowPin/releases) ki o si run rẹ.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kọkọ WM nilo):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tẹ `Esc` lẹ́ẹ̀mejì láàárín ìṣẹ́jú mẹ́fà kí o lè ṣí àpáta kúrò kó o sì padà sí ohun tó ń yan àwọn nǹkan; lórí Windows, tẹ àmì ìlà tòsì láti jáde.

## Àwọn Ohun Tí A Nílò

Windows 10/11 pẹlu.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH ati CJK awọn fonti.

## Àwọn àlàyé

- Àwọn ìsọfúnni tó ń wọlé fún Windows àti àwọn ohun èlò tí a fi ń ṣe àfikún kò sí láàmú; ṣayẹwo SHA-256. Kò sí ìsọfún àkọsílẹ ìfilọ tàbí iṣẹ ìsàlẹ̀.
- Linux ń ṣe atilẹyin fún ìjíròrò X11 nìkan; a kò lè ṣàkóso àwọn windows Wayland tó ti wá láti abúlé.

## Ètò àti Àǹfààní

Wo awọn ifiranṣẹ ibi ipamọ; kọ awọn iwe afọwọkọ ati awọn idanwo: `build-windows.ps1`, `build-linux.sh`.

---

Fún ìsọfúnni síwájú sí i, àwọn àwòrán àpapọ̀ àti ìwé tó kún fún ẹ̀rí, wo [ÀWỌN Ẹ̀SÍ TÓ WÒ DÁKÙTÚ Lórí èdè Ṣáínà](../../../README.md)


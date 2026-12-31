[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Jumtukaayu palanteer bu nekk ci kaw saa yu nekk

tànn ab tëriin ci lim walla tur te di ko dugal Enter ngir mu nekk ca kaw. Dafa ànd ak màndiŋ bu mat sëkk te dafay delloo li nga bëgg ci 0.6s, boo duggee ñaari yoon Esc.

## Xët yi ci wàll gi

- tànn ci wàllu indèks, tur walla turu app bi; Ctrl+F ngir seetlu, F5 ngir refresh, ↑/↓ ngir jaar-jaar, preview bu sax
- Pin ci kaw mbaa soppi ko ci màndiŋ bu mat sëkk bi, muy wëñ màndarga gi; topmost di ko topp 200ms
- Windows 2.1 preview dañ koy yokk ci mbëj, delloo ko ci mbëjj, gën a tuuti ak yónnee-lu-bottom
- Yëfandikoo ay xët yuy dénk walla nëbb; téere yi ak preview yi dañuy sax ci seen biir te duñu ko sàmm mbaa mujj

## Jëfandikukat bu mucc

Windows: dajale `WindowPin.exe` walla installer bi ci [Releases] (((https://github.com/ZTOLH/WindowPin/releases) te tàmbalee ko.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH di bind WM la soxla):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Près `Esc` ñaari yoon ci 0.6s ngir bàyyi ko te dellu ca picker bi; ci Windows, klik-oor ci icon bu tàkk bi ngir génn.

## Yëfandikukat yi

Windows 10/11 ak.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ak ay mbind yu CJK.

## Xët yi ci wàll gi

- Binariy Windows ak installateur bi ñuul nañu; seetal SHA-256. amul benn dugg ci tàmbalee walla ab liggéeyu mbëj.
- Linux daal di jàpple ay séances X11 rekk; fenn yu Wayland yi mënatuñu leen a toppatoo.

## Lisans ak cox-cox

Xoolal xamle yi jëm ci dencukaay bi; sàkk ay bind ak ay nattu: `build-windows.ps1`, `build-linux.sh`.

---

Ci yeneen xët, foto yi ak wàll gi, xool [Kàddu ci Chinéen wu bare](../../../README.md)


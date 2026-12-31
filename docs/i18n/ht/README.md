[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Toujou-sou-Top Zouti Fenèt

Chwazi yon fenèt pa nimewo oswa tit epi peze antre nan kenbe li sou tèt. Gen ladan fwontyè plen ekran ak retabli sib la ak yon doub Esc laprès nan 0.6 s. Disponib pou Windows ak Linux X11.

## Karakteristik

- Chwazi pa endèks, tit oswa non app; Ctrl+F pou rechèch, F5 pou rafrechi, ↑/↓ pou navige, ap viv preview
- Pin sou tèt oswa chanje nan bor plen ekran ki kouvri monitè a sib; topmost kenbe chak 200 ms
- Windows 2.1 preview ajoute kache-a-tray, retabli soti nan plato, minimize ak voye-a-desann
- Optionally montre oswa kache fenèt èd; fenèt tit ak preview rete lokal yo epi yo pa janm sove oswa Uploaded

## Kòmanse rapid

Windows: download `WindowPin.exe` oswa enstalatè a soti nan [Releases] (((https://github.com/ZTOLH/WindowPin/releases)) epi kouri li.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH konpoze WM obligatwa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Peze `Esc` de fwa nan 0.6 s pou unpin epi retounen nan selektè a; sou Windows, klike dwat sou icon plato a pou sòti.

## Rechèch

Windows 10/11 ak.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ak CJK sous-fon.

## Nòt

- Windows binè ak enstalatè yo se unsigned; verifye SHA-256. pa gen okenn antre demaraj oswa background sèvis te ajoute.
- Linux sipòte X11 sesyon sèlman; fenèt Wayland natif natal pa ka kontwole.

## Lisans & Kredi

Gade avi depo; bati Scripts ak tès: `build-windows.ps1`, `build-linux.sh`.

---

Pou plis detay, ekran ak dokiman konplè, gade [README Chinwa Senplifye konplè](../../../README.md)


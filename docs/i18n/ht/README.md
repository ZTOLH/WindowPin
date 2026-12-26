[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Toujou sou-wout zouti fenèt

Chwazi yon fenèt pa nimewo oswa tit epi peze Enter pou kenbe li sou tèt la. Gen ladan plen ekran san limit ak retabli sib la ak yon doub Esc peze nan 0.6s. Disponib pou Windows ak Linux X11.

## Karakteristik

- Chwazi pa endèks, tit oswa app non; Ctrl + F pou rechèch, F5 pou refresh, ↑/↓ navige, preview ap viv
- Pin sou tèt la oswa chanje nan plen ekran san fwontyè ki kouvri monitè sib la; maksimòm kenbe chak 200 ms
- Windows 2.1 preview ajoute kache nan tab, retabli soti nan tab, minimize ak voye-a-tèt
- Opsyonèlman montre oswa kache fenèt èd; tit fenèt ak preview rete lokal epi yo pa janm sove oswa telechaje

## Kòmanse rapid

Windows: telechaje `WindowPin.exe` oswa enstale a soti nan [Releases](https://github.com/ZTOLH/WindowPin/releases) epi kouri li.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH konpoze WM mande):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Prese `Esc` de fwa nan 0.6 segonn pou retire epi retounen nan chwazi a; sou Windows, klike dwa sou icon la tray yo kite.

## Rechèch

Windows 10/11 ak.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH ak CJK fon.

## Nòt

- Windows binè ak enstale yo se san siyen; tcheke SHA-256. Pa gen okenn antre kòmanse oswa sèvis background te ajoute.
- Linux sipòte sesyon X11 sèlman; fenèt natif natal Wayland pa ka kontwole.

## Lisans & Kredi

Gade avi depo; bati script ak tès: `build-windows.ps1`, `build-linux.sh`.

---

Pou plis detay, ekran ak dokiman konplè, gade [README Chinwa Senplifye konplè](../../../README.md)


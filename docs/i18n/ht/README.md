[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Zouti pou fenèt toujou sou tèt

Chwazi yon fenèt pa nimewo oswa tit epi peze Antre pou kenbe li anlè. Gen ladann plen ekran san fwontyè ak restore sib la ak yon laprès Esc doub nan 0.6 s. Disponib pou Windows ak Linux X11.

## Karakteristik

- Chwazi pa endèks, tit oswa non aplikasyon an; Ctrl+F pou fè rechèch, F5 pou rafrechi, ↑/↓ pou navige, aperçu live
- Pin sou tèt oswa chanje nan ekran plen san fwontyè ki kouvri monitè sib la; pi wo kenbe chak 200 ms
- Aperçu Windows 2.1 ajoute kache-a-plato, restore soti nan plato, minimize ak voye-nan-anba.
- Si ou vle montre oswa kache fenèt asistan yo; tit fenèt yo ak aperçu yo rete lokal epi yo pa janm sove oswa telechaje

## Kòmanse rapid

Windows: telechaje `WindowPin.exe` oswa enstale a soti nan [Releases](https://github.com/ZTOLH/WindowPin/releases) epi kouri li.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH konpoze WM obligatwa):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Peze `Esc` de fwa nan 0.6 s pou dekole epi retounen nan picker la; sou Windows, klike sou ikòn plato a dwat pou sòti.

## Rechèch

Windows 10/11 ak.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ak polis CJK.

## Nòt

- Windows binè ak enstale yo pa siyen; verifye SHA-256. Pa gen okenn antre demaraj oswa sèvis background ajoute.
- Linux sipòte sesyon X11 sèlman; fenèt Wayland natif natal pa ka kontwole.

## Lisans & Kredi

Gade avi depo; bati scripts ak tès: `build-windows.ps1`, `build-linux.sh`.

---

Pou plis detay, ekran ak dokiman konplè, gade [README Chinwa Senplifye konplè](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Uidheam uinneig an-còmhnaidh air a ' mhullach

Tagh uinneag le àireamh no tiotal agus brùth Enter gus a chumail air mullach. A 'toirt a-steach làn-sgrìn gun chrìochan agus ath-thòiseachadh an targaid le dùbailte Esc press taobh a-staigh 0.6 s. Ri fhaighinn airson Windows agus Linux X11.

## Feartan

- Tagh a rèir clàr-amais, tiotal no ainm app; Ctrl+F airson rannsachadh, F5 airson ùrachadh, ↑/↓ airson seòladh, ro-shealladh beò
- Pin air a 'mhullach no gluasad gu làn-sgrìn gun chrann a' còmhdach an sgrùdair targaid; tha am mullach air a chumail gach 200 ms
- Tha ro-shealladh Windows 2.1 a 'cur falach gu tràigh, ath-nuadhachadh bho tràigh, cuimsichte agus cuir gu bonn
- Le roghainneil, seall no falach uinneagan cuideachaidh; bidh tiotalan agus ro-sheallaidhean uinneag a ' fuireach ionadail agus cha tèid an sàbhaladh no an luchdachadh suas gu bràth

## Tòisich luath

Windows: luchdaich sìos `WindowPin.exe` no an stàlaichear bho [Releases] ((https://github.com/ZTOLH/WindowPin/releases) agus ruith e.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH a 'cromadh WM air a dhìth):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Brùth `Esc` dà uair taobh a-staigh 0.6 s gus unpin agus tilleadh chun neach-taghadh; air Windows, cliog deas air an ìomhaigh tray gus falbh.

## Riatanasan

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus CJK fonts.

## Notaichean

- Chan eil dà-bhualaidhean agus stàlaichear Windows gun ainm-sgrìobhadh; dearbhaich SHA-256. Chan eil inntrigeadh tòiseachaidh no seirbheis cùil air a chur ris.
- Chan eil Linux a' toirt taic do sheiseanan X11 a-mhàin; chan urrainnear uinneagan Wayland dùthchasach a riaghladh.

## Cead & Crìdean

Faic na h-aithisgean stòraidh; sgrìobhainnean togail agus deuchainnean: `build-windows.ps1`, `build-linux.sh`.

---

Airson tuilleadh mionaideach, dealbh-sgrìn agus sgrìobhainn iomlan, faic an [Còmhlan le bhith a 'leughadh Sìneach sìmplidh](../../../README.md)


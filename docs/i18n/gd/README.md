[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Inneal uinneig an-còmhnaidh air mullach

Tagh uinneag a rèir àireamh no tiotal agus brùth Enter gus a chumail air a’ mhullach. A’ toirt a-steach làn-sgrìn gun chrìoch agus ag ath-nuadhachadh an targaid le preas dùbailte Esc taobh a-staigh 0.6 s. Ri fhaighinn airson Windows agus Linux X11.

## Feartan

- Tagh le clàr-amais, tiotal no ainm app; Ctrl+F ri rannsachadh, F5 ri ùrachadh, ↑/↓ ri sheòladh, ro-shealladh beò
- Pin air a mhullach no tionndaidh gu làn-sgrìn gun chrìoch a’ còmhdach an monitor targaid; air a chumail suas gach 200 ms
- Bidh ro-shealladh Windows 2.1 a’ cur seiche-gu-trèana, ath-nuadhachadh bhon treidhe, a’ lughdachadh agus a’ cur gu bonn
- Roghainneil seall no falaich uinneagan cuideachaidh; bidh tiotalan uinneig agus ro-sheallaidhean a’ fuireach ionadail agus cha tèid an sàbhaladh no an luchdachadh suas gu bràth

## Tòisich luath

Windows: luchdaich sìos `WindowPin.exe` no an stàlaichear bho [Releases] (https://github.com/ZTOLH/WindowPin/releases) agus ruith e.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM a dhìth):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Brùth `Esc` dà uair taobh a-staigh 0.6 s gus unpin agus tilleadh chun neach-togail; air Windows, cliog deas air ìomhaigh an treidhe gus fàgail.

## Riatanasan

Windows 10/11 le.NET Framework 4.x; Clò-bhualaidhean Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus CJK.

## Notaichean

- Tha binaries agus stàlaichear Windows gun ainm sgrìobhte; dearbhaich SHA-256. Chan eil inntrigeadh tòiseachaidh no seirbheis cùl-fhiosrachaidh air a chur ris.
- Tha Linux a’ toirt taic do sheiseanan X11 a-mhàin; chan urrainnear smachd a chumail air uinneagan dùthchasach Wayland.

## Cead & Crìdean

Faic sanasan tasgaidh; togail sgriobtaichean agus deuchainnean: `build-windows.ps1`, `build-linux.sh`.

---

Airson tuilleadh mionaideach, dealbh-sgrìn agus sgrìobhainn iomlan, faic an [Còmhlan le bhith a 'leughadh Sìneach sìmplidh](../../../README.md)


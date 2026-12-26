[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Tool uinneag

Tagh uinneag le àireamh no teideal agus briog Enter gus a chumail air mullach. Tha làn-sgrìn gun chrìoch a 'toirt a-steach agus bidh e a' ath-nuadhachadh an targaid le brùthadh Esc dùbailte taobh a-staigh 0.6 s. Ri fhaighinn airson Windows agus Linux X11.

## Feartan

- Tagh le index, tiotal no ainm app; Ctrl+F airson rannsachadh, F5 gus ùrachadh, ↑/↓ airson seòladh, sealladh-suidheachadh beò
- Pin air a 'mhullach no atharrachadh gu làn-sgrìn gun chrìoch a' còmhdach an t-siostam-smòran amas; co-dhiù air a chumail suas gach 200 ms
- Bidh ro-shealladh Windows 2.1 a 'cur cuibheadh gu tray, ath-bheothachadh bho tray, a' lùghdachadh agus a 'sgaoileadh gu bonn
- A 'taisbeanadh no a' falachadh uinneagan cuideachadh; bidh tiotalan uinneagan agus ro-shealladh aca ann an àite agus cha tèid an sàbhaladh no a luchdachadh suas

## Tòisich luath

Windows: luchdachadh a-nuas `WindowPin.exe` no an stàlaiche bho [Releases](https://github.com/ZTOLH/WindowPin/releases) agus ruith e.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM a dhìth):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc` dà uair taobh a-staigh 0.6 s gus a 'deas agus tilleadh gu picker; air Windows, cliog air an ìomhaigh tray gus falbh.

## Riatanasan

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH agus CJK fonts.

## Notaichean

- Tha binaries Windows agus stàlaiche neo-sgrìobhadh; dearbhaich SHA-256. Chan eil clàr tòiseachaidh no seirbheis cùl-bhunaidh air a chuir ris.
- Tha Linux a 'toirt taic do seisean X11 a-mhàin; chan urrainnear uinneagan Wayland dùthchasach a riaghladh.

## Cead & Crìdean

Faic aithisgean stòr; sgrìobhainnean togail agus deuchainnean: `build-windows.ps1`, `build-linux.sh`.

---

Airson tuilleadh mionaideach, dealbh-sgrìn agus sgrìobhainn iomlan, faic an [Còmhlan le bhith a 'leughadh Sìneach sìmplidh](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Sesebelisoa sa Lifensetere se lulang se le holimo

Khetha fensetere ka nomoro kapa sehlooho le tobetsa Enter ho boloka e ka holimo. Akarelletsa feletseng skrine se nang moeli 'me a tsosolosa shebiloeng le habeli Esc phehella ka hare 0.6 s. Available for Windows and Linux X11.

## Likarolo

- Khetha ka index, sehlooho kapa app e lebitso; Ctrl + F ho batla, F5 ho khatholla, ↑/↓ ho tsamaea, phele pele
- Pin ka holimo kapa switjha ho feletseng skrine se nang le moeli koahela shebiloeng ho hlokomela; topmost a lula mong le e mong 200 ms
- Windows 2.1 preview e eketsa ho pata-ho-tray, ho khutlisa ho tloha ka tray, fokotsa le ho romela tlase
- Khetho e 'ngoe ke ho bontša kapa ho pata lifensetere tsa mothusi; lihlooho tsa lifensetere le litlhahlobo tse fetileng li lula sebakeng sa heno 'me ha ho mohla li bolokiloeng kapa li laetsoeng

## Qala ka Potlako

Windows: jarolla `WindowPin.exe` kapa sesebelisoa sa ho kenya ho [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ebe oa e sebelisa.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH e kopanyang WM e hlokahalang):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tobetsa `Esc` habeli ka hare ho 0.6 s ho unpin le khutlela picker; ka Windows, tobetsa-le letona la sekontiri se sethala sa ho tsoa.

## Litlhoko

Windows 10/11 e nang le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH le CJK.

## Litokomane

- Li-binary tsa Windows le setsi sa li-installer ha lia saena; netefatsa SHA-256. Ha ho na kenyelletso ea ho qala kapa tšebeletso ea morao-rao e kenyellelitsoeng.
- Linux e tšehetsa mananeo a X11 feela; lifensetere tsa Wayland tse hlahang ha li laoloe.

## Laesense & Likoloto

Bona litsebiso tsa polokelo; haha li-script le liteko: `build-windows.ps1`, `build-linux.sh`.

---

Bakeng sa lintlha tse eketsehileng, litšoantšo tsa skrini le litokomane tse feletseng, sheba [README e Feletseng ea Sechaena se Bonolo](../../../README.md)


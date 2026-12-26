[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Sesebelisoa sa Window se lulang se le holimo

Khetha fensetere ka nomoro kapa sehlooho ebe u tobetsa Enter ho e boloka holimo. E kenyelletsa skrine se felletseng se se nang moeli mme e khutlisa sepheo ka ho hatisa Esc habeli nakong ea metsotsoana e 0.6. E fumaneha bakeng sa Windows le Linux X11.

## Likarolo

- Khetha ka index, sehlooho kapa app lebitso; Ctrl+F ho batla, F5 ho nchafatsa, ↑/↓ ho tsamaea, phele ponelopele
- Tšoara ka holimo kapa u fetole skrine e felletseng e se nang meeli e koahelang mochini o shebileng; e bolokiloe kaholimo ho 200 ms
- Windows 2.1 preview eketsa pata-to-tray, tsosolosa ho tloha tray, fokotsa le romela-to-bottom
- Ka boikhethelo bonts'a kapa u pate lifensetere tsa mothusi; lihlooho tsa fensetere le litlhahlobo tsa pele li lula li le teng 'me ha ho mohla li bolokiloeng kapa li kentsoeng

## Qala ka Potlako

Windows: jarolla `WindowPin.exe` kapa installer ho tloha [Liphatlalatso](https://github.com/ZTOLH/WindowPin/releases) ebe u e sebelisa.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composing WM e hlokahalang):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tobetsa `Esc` habeli ka metsotsoana e 0,6 ho tlosa le ho khutlela ho se khethang; ka Windows, tobetsa ka ho le letona letšoao la tray ho tsoa.

## Litlhoko

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH le CJK fonte.

## Litokomane

- Li-binary tsa Windows le sesebelisoa ha li saennoe; netefatsa SHA-256. Ha ho kenyelletso ea ho qala kapa tšebeletso ea morao e eketsoang.
- Linux e tšehetsa li-sessions tsa X11 feela; lifensetere tsa Wayland tse tsoang linaheng tse ling li ke ke tsa laoloa.

## Laesense & Likoloto

Sheba litsebiso tsa polokelo; ho etsa li-scripts le liteko: `build-windows.ps1`, `build-linux.sh`.

---

Bakeng sa lintlha tse eketsehileng, litšoantšo tsa skrini le litokomane tse feletseng, sheba [README e Feletseng ea Sechaena se Bonolo](../../../README.md)


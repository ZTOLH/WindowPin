[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Lisalisi ya fenetre oyo ezali na likoló

Poná fenetre na kolanda nimero to titre mpe tyá Enter mpo na kobatela yango na likoló. Ekɔtisi ekrame mobimba oyo ezangi ndelo mpe ezongisaka mokano na kopesáká double Esc press na kati ya 0,6s. Ezali na Windows mpe Linux X11.

## Bizaleli

- Poná na index, titre to nkombo ya app; cliquer na Ctrl+F mpo na koluka, F5 mpo na kobakisa, ↑/↓ mpo na kotambola, botala yango liboso
- Kotia yango na likoló to kobongwana na ekrame mobimba oyo ezali na ndelo te mpe ezali kozipa monima ya mokano; eleki nyonso, esengeli kotambolatambola nsima ya 200 ms
- Na ebandeli ya Windows 2.1, bakómaka na esika oyo babombaka biloko, bazongisaka yango na esika oyo batyaka biloko, mpe batindaka yango na nse
- Na ndenge ya kopona, lakisá to omibomba fenetre ya mosungi; batitre mpe ba prévisualisations ya fenetre etikalaka na esika oyo esengeli mpe ebombamaka te

## Kobanda mbangu

Windows: télécharger `WindowPin.exe` to installer na [Releases](https://github.com/ZTOLH/WindowPin/releases) mpe kobenda yango.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composition WM esɛngami):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Na kati ya 0,6 s, tyá `Esc` mbala mibale mpo na kolongola mpe kozonga na esika oyo batyaka biloko; na Windows, tyá na lobɔkɔ ya mobali na elembo ya tray mpo na kobima.

## Masɛngami

Windows 10/11 na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH mpe CJK fonts.

## Ba notes

- Ba binaries ya Windows mpe installer ezali na signé te; talela SHA-256.
- Linux ezali kopesa maboko bobele na ba sessions ya X11; windows ya Wayland ekoki te kokokisama.

## Licence & Credits

Talá ba notes ya référentiel; bamaniskripe ya kotonga mpe ba essais: `build-windows.ps1`, `build-linux.sh`.

---

Mpo na koyeba makambo mosusu, ba screenshots mpe mikanda nyonso, talá [LITEYA ya ordinatɛrɛ mobimba na monɔkɔ ya Chinois](../../../README.md)


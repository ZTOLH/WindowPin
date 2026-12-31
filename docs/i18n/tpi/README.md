[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Oltaim-Long-Top Windo Tool

Makim wanpela windo long namba o het tok na putim ent bilong holim antap. Involve no gat border long fullecreen na restore target wantaim double Esc press insait 0.6 s. I stap long Windows na Linux X11.

## Ol samting

- Makim long indeks, het tok o nem bilong app; Ctrl+F bilong painim, F5 bilong refresh, ↑/↓ bilong naviget, live preview
- Pinim antap o senisim long foldisken i karamapim target monitor; topmost i save stap olgeta 200 ms
- Windows 2.1 preview i save putim hide-to-tray, restore from tray, minimise na send-to-bottom
- Opsional soim o haitim ol window bilong helpim; ol windo titol na preview i stap long ples na i no save seivim o upload

## Kisim Wok hariap

Windows: Daunlod `WindowPin.exe` o instol bilong [Releases] (((https://github.com/ZTOLH/WindowPin/releases) na ronim.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH i mas wokim WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Putim `Esc` tupela taim insait long 0.6 seken bilong rausim pin na go bek long piker; long Windows, rait klikim tray ikon bilong lusim.

## Ol samting ol i mas mekim

Windows 10/11 wantaim.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH na CJK fon.

## Ol not

- Windows binaries na installer i no sainim; verify SHA-256. No gat start entry o background sevis i stap.
- Linux i save sapotim ol X11 sesen tasol; ol windo bilong Wayland i no inap kontrolim.

## Tok Pisin na Ol Kredit

Lukim ol toksave bilong ol buk; wokim ol skrip na traim: `build-windows.ps1`, `build-linux.sh`.

---

Bilong kisim sampela save moa, piksa bilong skrin na olgeta toksave, lukim [Finim olgeta tok bilong Tok Saina i Stap Oltaim](../../../README.md)


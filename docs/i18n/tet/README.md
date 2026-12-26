[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ferramenta Janela Sempre-iha-Topu

Selesiona janela tuir númeru ka títulu no preme Enter atu mantein iha leten. Inklui ekraun-todan la'o ho mudansa fronteiras no restabelese alvu ho Esc dupla preme dentro de 0,6 s. Disponivel ba Windows no Linux X11.

## Karakterístika

- Selesiona tuir índice, títulu ka naran aplikasaun; Ctrl+F atu troka, F5 atu refreska, ↑/↓ ba navegasaun, previzu diretu
- Fixa ba leten ka muda ba ekraun-total la'o ho bordu ne'ebé kobre monitor nia laran; totál mantein kada 200 ms
- Previzualizasaun Windows 2.1 adiciona soe-ba-tabela, restabelese husi tabela, minimiza no haruka ba leten
- Opsionál hatudu ka soe janela ajudante; títulu no previzualizasaun janela sei hela lokál no la'ós salva ka upload

## Inísiu Rápidu

Windows: download `WindowPin.exe` ka instaladór husi [Releases](https://github.com/ZTOLH/WindowPin/releases) no hala'o.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositioning WM necessary):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Preke `Esc` dala rua iha 0.6 s atu de-pin no fila ba seletór; iha Windows, preke botão direito do mouse na bandeja para sair.

## Requirements

Windows 10/11 ho.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH no fonte CJK.

## Nota

- Bináriu Windows no instaladór la asina; konfirma SHA-256. La iha entrada inicializasaun ka servisu ba kotuk ne'ebé adiciona.
- Linux suporta deit sessaun X11; janela Wayland nativu la bele kontrola.

## Lisensiamentu & Kreditu

Haree notifikasaun repositoriu; konstrui scripts no teste: `build-windows.ps1`, `build-linux.sh`.

---

Para hetan de'it detalhes, screenshots no documentasaun kompletu, hare [Full Simplified Chinese README](../../../README.md)


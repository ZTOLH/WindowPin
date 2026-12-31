[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Cóir leis an t-áit agus an t-éad

Cuir in iomdhaí an t-áit agus baint ar an t-éad chun a bhaint ar an t-éad. Baint ar an t-éad agus ceart ar an t-éad le díreach ar 0.6 s. Dáta ar Windows agus Linux X11.

## Features

- Cuir in iomdhaí, t-éad nó nádúr; Ctrl+F chun a bheith in iomdhaí, F5 chun a bheith in iomdhaí, ↑/↓ chun a bheith in iomdhaí, príos agus príos
- Cuir in iomdhaí ar an t-éad nó baint ar an t-éad leis an t-éad; an t-éad in iomdhaí ar 200 ms
- Windows 2.1 - cinn agus baint ar an t-éad, baint ar an t-éad, ceart ar an t-éad agus baint ar an t-éad
- Baint ar an t-éad nó baint ar an t-éad; an t-éad agus an t-éad in iomdhaí chun a bheith in iomdhaí agus níor bheith in iomdhaí

## Tosaíocht Ceart

Windows: cearr `WindowPin.exe` nó an t-éad chun a bhaint ar an t-éad ó [Releases](https://github.com/ZTOLH/WindowPin/releases) agus baint ar an t-éad
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM níos mó):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Baint ar `Esc` díreach ar 0.6 s chun a bheith in iomdhaí agus ceart ar an t-éad; ar Windows, baint ar an t-éad agus baint ar an t-éad

## Requirements

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus CJK fonts

## Nótaí

- Binníochtaí agus an t-óspidh de Windows agus bainimhíocht; táim sé ar fáil i nGháirde. Níor bhfearr an t-éad agus an t-séasamh in éimeád.
- Tá Liosán agus X11 sessions do bheith i gceart; níorbh fháil a chur in iomdhaíocht ar fáil.

## Ceadúnas & Creidtí

Tá an t-óspidh agus an t-óspidh de Liosán: `build-windows.ps1`, `build-linux.sh`.

---

Le haghaidh tuilleadh sonraí, grianghraifí scáileán agus doiciméadú iomlán, féach an [Cluiche Aistriúcháin Shínis Simplified README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Uirlis Fuinneog i gcónaí ar an mBarr

Roghnaigh fuinneog de réir uimhreach nó teidil agus brúigh Iontráil chun é a choinneáil ar an mbarr. Áirítear lánscáileán gan teorainn agus athchóiríonn sé an sprioc le preas Esc dúbailte laistigh de 0.6 s. Ar fáil le haghaidh Windows agus Linux X11.

## Features

- Roghnaigh de réir innéacs, teideal nó ainm app; Ctrl+F le cuardach, F5 le hathnuachan, ↑/↓ le nascleanúint a dhéanamh, réamhamharc beo
- PIN ar a bharr nó aistrigh go lánscáileán gan teorainn a chlúdaíonn an monatóir sprice; topmost chothabháil gach 200 ms
- Cuireann réamhamharc Windows 2.1 ceilt go tráidire leis, aischuir ón tráidire, íoslaghdaíonn sé agus seol go dtí an bun
- Taispeáin nó folaigh fuinneoga cúntóir go roghnach; fanann teidil agus réamhamhairc fuinneoige áitiúil agus ní shábháiltear ná ní uaslódáiltear iad

## Tosaíocht Ceart

Windows: íoslódáil `WindowPin.exe` nó an suiteálaí ó [Eisiúintí] (https://github.com/ZTOLH/WindowPin/releases) agus rith é.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH comhdhéanta WM ag teastáil):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Brúigh `Esc` faoi dhó laistigh de 0.6 s chun díphionnáil agus filleadh ar an roghnóir; ar Windows, deaschliceáil ar dheilbhín an tráidire chun imeacht.

## Requirements

Windows 10/11 le.NET Framework 4.x; Clónna Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus CJK.

## Nótaí

- Tá dénártha Windows agus suiteálaí gan síniú; SHA-256 a fhíorú. Ní chuirtear aon iontráil tosaithe nó seirbhís chúlra leis.
- Tacaíonn Linux le seisiúin X11 amháin; ní féidir rialú a dhéanamh ar fhuinneoga dúchasacha Wayland.

## Ceadúnas & Creidtí

Féach fógraí stórtha; scripteanna agus tástálacha a thógáil: `build-windows.ps1`, `build-linux.sh`.

---

Le haghaidh tuilleadh sonraí, grianghraifí scáileán agus doiciméadú iomlán, féach an [Cluiche Aistriúcháin Shínis Simplified README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Uirlis Fuinneog i gcónaí ar an Mhullach

Roghnaigh fuinneog de réir uimhir nó teideal agus brúigh Enter chun é a choinneáil ar an mbarr. Cuimsíonn sé scáileán iomlán gan teorainn agus athchóiríonn sé an sprioc le brú dúbailte Esc laistigh de 0.6 s. Ar fáil do Windows agus Linux X11.

## Features

- Roghnaigh de réir innéacs, teideal nó ainm feidhmchlár; Ctrl+F chun cuardach a dhéanamh, F5 chun nuashonrú a dhéanamh, ↑/↓ chun nascleanúint a dhéanamh, réamhamharc beo
- Pin ar an mbarr nó aistriú go scáileán iomlán gan imeall a chlúdaíonn monatóireacht sprioc; coinnítear an barr gach 200 ms
- Leagann réamhamharc Windows 2.1 cúl-go-trá, aisghabháil ó thrá, íoslaghdú agus seoladh go bun
- Is féidir leat na fuinneoga cabhrach a thaispeáint nó a cheilt; fanann teidil agus réamhamharc fuinneog áitiúla agus ní shábhálfar ná ní uaslódálfar iad riamh

## Tosaíocht Ceart

Windows: `WindowPin.exe` nó an suiteálaí a íoslódáil ó [Releases] ((https://github.com/ZTOLH/WindowPin/releases) agus é a reáchtáil.
Linux x86-64 / X11 (GTK 3.24, XComposite, teastaíonn WM comhdhéanta EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Cliceáil ar `Esc` dhá uair laistigh de 0.6 s chun an píbín a bhaint agus filleadh ar an roghnaitheoir; i Windows, cliceáil ar dheis ar an íomhá tráidire chun imeacht.

## Requirements

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus CJK.

## Nótaí

- Níl binaries Windows agus suiteálaí sínithe; seiceáil SHA-256. Ní chuirtear aon iontráil tosaithe nó seirbhís cúlra leis.
- Ní thacaíonn Linux le seisiúin X11 amháin; ní féidir fuinneoga dúchasacha Wayland a rialú.

## Ceadúnas & Creidtí

Féach fógraí stórála; scripteanna agus tástálacha tógála: `build-windows.ps1`, `build-linux.sh`.

---

Le haghaidh tuilleadh sonraí, grianghraifí scáileán agus doiciméadú iomlán, féach an [Cluiche Aistriúcháin Shínis Simplified README](../../../README.md)


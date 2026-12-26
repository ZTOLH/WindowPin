[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ uirlis uasteorainne i gcónaí ar bharr uasteoraine

Roghnaigh uinneag de réir uimhir nó teideal agus brúigh Enter chun é a choinneáil ar bharr. Cuimsíonn sé scáileán iomlán gan teorainn agus athshlánann an sprioc le brú dúbailte Esc laistigh de 0.6 s. Lorgtar do Windows agus Linux X11.

## Features

- Roghnaigh de réir na hionstraimí, teideal nó ainm an aip; Ctrl+F chun cuardach a dhéanamh, F5 chun athnuachan a dhéanamh, ↑/↓ chun dul ar aghaidh, réamhshocrú beo
- Cinn ar bharr nó aistriú go scáileán iomlán gan teorainneacha a chlúdaíonn an monatóir sprioc; coimeádtar an barr gach 200 ms
- Windows 2.1 réamhshocraíocht a chur le hide-to-tray, athnuachan ó tray, a laghdú agus a sheoladh go dtí an bonn
- Taispeánann nó cuireann uinneacha cúntóir ar fáil; tá teideal na uinneacha agus réamhsheiceáil áitiúla agus ní stóráiltear iad ná nach n-áoslódfar riamh

## Tosaíocht Ceart

Windows: íoslódáil `WindowPin.exe` nó an t-instiolair ó [Releases](https://github.com/ZTOLH/WindowPin/releases) agus é a chur i bhfeidhm.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH comhoibriú WM riachtanach):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Brúigh `Esc` dhá uair laistigh de 0.6 seacán chun an píosa a dhíol agus filleadh ar an picker; ar Windows, cliceáil le lámh dheis ar an íomhá tray chun éirí as.

## Requirements

Windows 10/11 le.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH agus foinsí CJK.

## Nótaí

- Níl sínithe ar bhinéarí agus ar an suiteálaí Windows; déan cinnte SHA-256. Ní chuireann aon iontráil tosaíochta nó seirbhís chruthála leis.
- Tacaíonn Linux le seisiún X11 amháin; ní féidir uinneacha náisiúla Wayland a rialú.

## Ceadúnas & Creidtí

Féach fógraí repository; scripts agus tástálacha tógála: `build-windows.ps1`, `build-linux.sh`.

---

Le haghaidh tuilleadh sonraí, grianghraifí scáileán agus doiciméadú iomlán, féach an [Cluiche Aistriúcháin Shínis Simplified README](../../../README.md)


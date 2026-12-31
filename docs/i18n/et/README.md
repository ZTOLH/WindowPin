[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ alati ülemisel aknatool

Võtke aken numbrite või pealkirjade järgi ja vajuta sisse, et see püsivalt pea kohal. Sisaldub piirivalge täiskraan ja taastab sihtmärgi kaks korda Esc-i vajutamisega 0,6 sekundi jooksul.

## Eesmärgid

- Võtke indeks, pealkiri või rakenduse nimi; otsida F+F, värskendada F5, navigeerida ↑/↓, eelseisvat vaatamist
- Pinna üles või vahetada piiritavat täiskraan, mis katab sihtmonitorit; maksimaalselt säilitatakse iga 200 ms järel
- Windows 2.1 eelvaate lisatakse peitumine tray, taastamine tray, minimeerimine ja saatmine alla
- Võimaliselt näita või varjata abisaatja aknad; akna pealkirjad ja eelvaateid jäävad kohalikuks ning neid ei salvestata ega üles laadida

## Kiire algus

Windows: alla laadida `WindowPin.exe` või installatori [Releases](https://github.com/ZTOLH/WindowPin/releases) ja käivita see.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH koostamine WM nõutav):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pinge `Esc` kaks korda 0,6 sekundi jooksul, et eemaldada ja tagasi validaja; Windowsis vajuta paremal klõpsel tray ikone välja.

## Nõuded

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ja CJK-i leheküljed.

## Märkused

- Windows binäärid ja installator on allkirjastamata; kontrollige SHA-256.
- Linux toetab ainult X11-ist; päritolu Waylandi aknad ei saa kontrollida.

## Litsents ja krediidid

Vt hoiatusteabe; ehitusskriptid ja katsed: `build-windows.ps1`, `build-linux.sh`.

---

Täiendava teabe, ekraanilõpe ja täieliku dokumentaatsiooni saamiseks [Kinnakeelne lihtsustatud lugemine](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Alati ülaosas olev akna tööriist

Vali aken numbri või pealkirja järgi ja vajuta Enterit, et see jääks ülaosas. Sisaldab piirideta täisekraani ja taastab sihtmärgi kahekordse Esc-vajutusega 0,6 s jooksul.

## Eesmärgid

- Valige indeksi, pealkirja või rakenduse nime järgi; otsimiseks Ctrl+F, värskendamiseks F5, navigeerimiseks ↑/↓, live preview
- Pin on peal või vahetada piirideta täisekraan, mis katab sihtmonitor; topmost säilitatakse iga 200 ms
- Windows 2.1 eelvaade lisab varjata-trüki, taastada plaadi, minimeerida ja saata alla
- Võimalus näidata või varjata abiaknad; akna pealkirjad ja eelvaated jäävad paika ning neid ei salvestata ega laadita kunagi üles

## Kiire algus

Windows: laadi `WindowPin.exe` või installitaja alla [Releases](https://github.com/ZTOLH/WindowPin/releases) ja käivita see.
Linux x86-64 / X11 (vajalik GTK 3.24, XComposite, EWMH kompositsioon WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Vajutage `Esc` kaks korda 0,6 sekundi jooksul, et lahti pillida ja minna tagasi valija juurde; Windowsis vajuta paremale nuppuga tray ikooni, et väljuda.

## Nõuded

Windows 10/11 koos.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ja CJK kirjastikke.

## Märkused

- Windows'i binaarprogrammid ja installija ei ole allkirjastatud; kontrollige SHA-256.
- Linux toetab ainult X11 istungeid; Waylandi aknaid ei saa kontrollida.

## Litsents ja krediidid

Vt andmebaasi teated; koostada skripte ja teste: `build-windows.ps1`, `build-linux.sh`.

---

Täiendava teabe, ekraanilõpe ja täieliku dokumentaatsiooni saamiseks [Kinnakeelne lihtsustatud lugemine](../../../README.md)


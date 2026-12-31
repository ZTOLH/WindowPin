[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin – alati üleval aknatööriist

Valige aken numbri või pealkirja järgi ja vajutage sisestusklahvi, et see üleval hoida. Sisaldab ääristeta täisekraani ja taastab sihtmärgi topelt Esc-vajutusega 0,6 sekundi jooksul. Saadaval Windowsi ja Linux X11 jaoks.

## Eesmärgid

- Valige indeksi, pealkirja või rakenduse nime järgi; Ctrl+F otsimiseks, F5 värskendamiseks, ↑/↓ navigeerimiseks, reaalajas eelvaade
- Kinnitage ülaosas või lülitage sihtkuvarit ääristeta täisekraanile; ülemist hooldatud iga 200 ms järel
- Windows 2.1 eelvaade lisab salve peitmise, salvest taastamise, minimeerimise ja alla saatmise
- Soovi korral kuvada või peita abiaknad; akende pealkirjad ja eelvaated jäävad lokaalseks ning neid ei salvestata ega laadita kunagi üles

## Kiire algus

Windows: laadige alla `WindowPin.exe` või installiprogramm jaotisest [Releases] (https://github.com/ZTOLH/WindowPin/releases) ja käivitage see.
Linux x86-64 / X11 (vajalik on GTK 3.24, XComposite, EWMH komposiit-WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Vabastamiseks ja korjaja juurde naasmiseks vajutage 0,6 sekundi jooksul kaks korda nuppu `Esc`; Windowsis paremklõpsake väljumiseks salveikoonil.

## Nõuded

Windows 10/11 koos.NET Framework 4.x-ga; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ja CJK fondid.

## Märkused

- Windowsi kahendfailid ja installiprogramm on allkirjastamata; kontrollige SHA-256. Käivituskirjet ega taustateenust ei lisata.
- Linux toetab ainult X11 seansse; kohalikke Waylandi aknaid ei saa juhtida.

## Litsents ja krediidid

Vaata hoidla teateid; ehitada skripte ja teste: `build-windows.ps1`, `build-linux.sh`.

---

Täiendava teabe, ekraanilõpe ja täieliku dokumentaatsiooni saamiseks [Kinnakeelne lihtsustatud lugemine](../../../README.md)


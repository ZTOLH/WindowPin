[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Aseta akna kõrgusse kõrval

Vali akna number või pealkiri ja vajuta Enter, et säilitada see kõrval. Sisaldab piirita täielikku ekraani ja tagastab eelkäijat double Esc vajutusega 0,6 s pärast. Saadaval Windows ja Linux X11 jaoks.

## Eesmärgid

- Vali indeks, pealkiri või toote nimi; Ctrl+F leida, F5 uuesti loetle, ↑/↓ liiguta, eluvaade
- Aseta kõrval või vaheta piirita täielikku ekraani, mis kattub eelkäijate ekraanile; kõrval tuleb säilitatud iga 200 ms
- Windows 2.1 esitus lisab peidetud kõrval, tagastamise kõrval, vähendamise ja saatmise ala
- Valikult näita või peida abivälju; akna pealkirjad ja vaated jätkuvad kohtu ja ei salvestata ega ülejäta

## Kiire algus

Windows: laadi `WindowPin.exe` või installaatort [Lõppkäigust](https://github.com/ZTOLH/WindowPin/releases) ning käivita see.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompositsev WM vajalik):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Vajuta `Esc` kahel korduvalt 0,6 s pärast, et eemaldada ja tagasi tagasi; Windowsis klõpsa kõrvalkäigus, et välja tulla.

## Nõuded

Windows 10/11.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ja CJK tõlge.

## Märkused

- Windowsi binärifailid ja installer on allustatud; kontrolli SHA-256. Alustusseade või taustaservi ei lisata.
- Linux toetab X11-sessioone ainult; originaalne Wayland-ekraan ei saa olema kontrollitud.

## Litsents ja krediidid

Vaata repository kohustusi; koodi loomine ja testid: `build-windows.ps1`, `build-linux.sh`.

---

Täiendava teabe, ekraanilõpe ja täieliku dokumentaatsiooni saamiseks [Kinnakeelne lihtsustatud lugemine](../../../README.md)


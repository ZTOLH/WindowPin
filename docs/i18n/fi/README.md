[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Aina päällimmäisenä pidetyn ikkunan työkalu

Valitse ikkuno numero tai otsikon perusteella ja paina Enter pitääksesi sen päällimmäisenä. Sisältää reunattoman koko näytön tilan ja palautuksen kaksois-Escillä 0,6 s sisällä. Saatavilla Windowsille ja Linux X11:lle.

## Pääominaisuudet

- Valinta indeksin, otsikon tai sovelluksen nimen mukaan; Ctrl+F haku, F5 päivitys, ↑/↓ selaaminen, reaaliaikainen esikatselu
- Kiinnitä päällimmäiseksi tai vaihda reunattomaan koko näytön tilaan kohdenäytöllä; päällimmäisyys ylläpidetään 200 ms välein
- Windows 2.1 -esikatselu lisää piilotuksen tehtäväpalkkiin, palautuksen sieltä, minimoinnin ja taakse lähettämisen
- Apuikkunat voi näyttää tai piilottaa; ikkunoiden otsikot ja esikatselut pysyvät paikallisina eikä niitä tallenneta tai lähetetä

## Pikakäynnistys

Windows: lataa `WindowPin.exe` tai asennuspaketti osoitteesta [Releases](https://github.com/ZTOLH/WindowPin/releases) ja käynnistä.
Linux x86-64 / X11 (vaatii GTK 3.24, XComposite, EWMH-yhdistävän WM:n):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Paina `Esc` kahdesti 0,6 s sisällä irottaaksesi ja palataksesi valintaan; Windowsissa sulje oikeaksi napsauttamalla tehtäväpalkin kuvaketta.

## Järjestelmävaatimukset

Windows 10/11 ja .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ja CJK-fontit.

## Huomautukset

- Windowsin binäärit ja asennuspaketti eivät ole allekirjoitettuja; tarkista SHA-256. Käynnistysmerkintää tai taustapalvelua ei lisätä.
- Linux tukee vain X11-istuntoja; natiiveja Wayland-ikkunoita ei voi hallita.

## Lisenssi ja kiitokset

Katso repositorion tiedot; rakennusskriptit ja testit: `build-windows.ps1`, `build-linux.sh`.

---

Kaikki yksityiskohdat, kuvakaappaukset ja tekniset muistiinpanot löytyvät tiedostosta [Täydellinen kiinankielinen dokumentaatio](../../../README.md)


[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · **Suomi** · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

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

Kaikki yksityiskohdat, kuvakaappaukset ja tekniset muistiinpanot löytyvät tiedostosta [Täydellinen kiinankielinen dokumentaatio](README.md)


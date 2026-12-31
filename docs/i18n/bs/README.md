[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Always-on-top Window Tool

Odaberite prozor prema broju ili naslovu i pritisnite Enter da ostane na vrhu. Uključuje puni ekran bez okvira i vraća cilj dvostrukim pritiskom na Esc u roku od 0,6 s. Dostupno za Windows i Linux X11.

## Karakteristike

- Odaberite prema indeksu, naslovu ili nazivu aplikacije; Ctrl+F za pretraživanje, F5 za osvježavanje, ↑/↓ za navigaciju, pregled uživo
- Zakačite na vrhu ili prebacite na cijeli ekran bez ivica koji pokriva ciljni monitor; najviše održava svakih 200 ms
- Windows 2.1 pregled dodaje sakrivanje u ladicu, vraćanje iz ladice, minimiziranje i slanje na dno
- Po želji prikažite ili sakrijte pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikada se ne spremaju ili učitavaju

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalacioni program sa [Izdanja](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (potreban je GTK 3.24, XComposite, EWMH kompozitni WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dvaput u roku od 0,6 s da otkačite i vratite se u birač; na Windows-u, kliknite desnim tasterom miša na ikonu u traci da izađete.

## Zahtjevi

Windows 10/11 sa.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi.

## Uznake

- Windows binarni fajlovi i instalater su nepotpisani; provjerite SHA-256. Nije dodan unos za pokretanje ili pozadinska usluga.
- Linux podržava samo X11 sesije; izvorni Wayland prozori se ne mogu kontrolisati.

## Licencje i krediti

Pogledajte napomene o spremištu; build skripte i testovi: `build-windows.ps1`, `build-linux.sh`.

---

Za više detalja, snimaka ekrana i kompletnu dokumentaciju pogledajte [Cjelokupna pojednostavljena kineska README](../../../README.md)


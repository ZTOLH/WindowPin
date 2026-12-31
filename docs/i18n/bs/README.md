[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ alat za prozor koji je uvek na vrhu

Odaberi prozor po broju ili nazivu i pritisni Enter da bi ga zadržao na vrhu.

## Karakteristike

- Odaberite po indeksu, naslovu ili imenu aplikacije; Ctrl+F za pretragu, F5 za osvežavanje, ↑/↓ za navigaciju, uživo pregled
- Pin na vrhu ili prebaciti na bezgranični pun ekran koji pokriva ciljani monitor; topmost održava svakih 200 ms
- Windows 2.1 preview dodaje hide-to-tray, restore from tray, minimize i send-to-bottom
- Opcionalno prikazati ili sakriti pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikada se ne čuvaju ili učitavaju

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalator sa [Releases] ((https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, potreban je EWMH kompozit WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dva puta u roku od 0,6 s da biste otkopčali i vratili se na odabir; na Windowsima, kliknite desnim tasterom ikone za izlazak.

## Zahtjevi

Windows 10/11 sa.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovima.

## Uznake

- Windows binarne datoteke i instalator nisu potpisani; provjerite SHA-256.
- Linux podržava samo X11 sesije; izvorni Wayland prozori se ne mogu kontrolisati.

## Licencje i krediti

Za potrebe ovog poglavlja, primjenjuju se sljedeće odredbe:

---

Za više detalja, snimaka ekrana i kompletnu dokumentaciju pogledajte [Cjelokupna pojednostavljena kineska README](../../../README.md)


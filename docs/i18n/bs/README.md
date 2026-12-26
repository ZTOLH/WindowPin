[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ alati za prozore uvek na vrhu

Izberite prozor po broju ili nazivu i pritisnite Enter da ga zadržite na vrhu.

## Karakteristike

- Izberite po indeksu, nazivu ili imenu aplikacije; kliknite na F+F za pretragu, F5 za osvežavanje, ↑/↓ za navigaciju, pregled uživo
- Ugrađen na vrh ili prebačen na beskrajni pun ekran koji pokriva ciljan monitor; najviši održavanje svakih 200 ms
- Windows 2.1 preview dodava skrivanje na tablicu, vraća iz tablice, minimizira i šalje do donjeg
- Opcionalno prikazati ili sakriti prozore pomoca; naslovi i preuzimanje prozora ostaju lokalni i nikada se ne čuvaju ili učitavaju

## Brz početak

Windows: preuzmi `WindowPin.exe` ili instalator sa [Releases](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH komponiranje WM potrebno):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dva puta u roku od 0,6 sekundi da se otkloni i vratite na odabirnik; na Windows, desno kliknite ikonu poklopca za izlazak.

## Zahtjevi

Windows 10/11 sa.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi.

## Uznake

- Windows binari i instalator nisu potpisani; proveri SHA-256.
- Linux podržava samo X11 sesije; native Wayland prozori ne mogu se kontrolisati.

## Licencje i krediti

U skladu sa člankom 1. stavkom 2.

---

Za više detalja, snimaka ekrana i kompletnu dokumentaciju pogledajte [Cjelokupna pojednostavljena kineska README](../../../README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ alati za prozore uvijek na vrhu

Izaberite prozor po broju ili naslovu i pritisnite Enter da ga zadržite na vrhu.

## Označenja

- Izberite po indeksu, naslovu ili imenu aplikacije; kliknite na F+F za pretragu, F5 za osvežavanje, ↑/↓ za navigaciju, pregled uživo
- Uložite ili prebacite na beskrajni puni ekran koji pokriva ciljan monitor; najviše održava se svakih 200 ms
- Windows 2.1 preview dodava skrivanje na tablicu, vraća iz tablice, minimizira i šalje do donjeg
- Opcionalno prikazati ili sakriti pomoćni prozori; naslovovi i preuzor prozora ostaju lokalni i nikada se ne čuvaju ili uplaćuju

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalator iz [Releases](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH komponiranje WM potrebno):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dva puta u roku od 0,6 sekundi da se otkloni i vratite na odabirnik; na Windows-u, desno kliknite ikonu popisa za izlazak.

## Zahtjevi

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi.

## Unimka

- Windows binari i instalator nisu potpisani; provjerite SHA-256.
- Linux podržava samo X11 sesije; izvorni Wayland prozori ne mogu se kontrolirati.

## Licencje i krediti

U skladu s člankom 4. stavkom 1. točka 3.

---

Za više detalja, snimaka zaslona i potpune dokumentacije pogledajte [Potpuni pojednostavljeni kineski README](../../../README.md)


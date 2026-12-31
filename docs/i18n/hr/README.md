[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat za prozore uvijek na vrhu

Odaberite prozor prema broju ili naslovu i pritisnite Enter kako biste ga zadržali na vrhu. Uključuje puni zaslon bez obruba i vraća cilj dvostrukim pritiskom na Esc unutar 0,6 s. Dostupno za Windows i Linux X11.

## Označenja

- Odaberite prema indeksu, naslovu ili nazivu aplikacije; Ctrl+F za pretraživanje, F5 za osvježavanje, ↑/↓ za navigaciju, pregled uživo
- Prikvačite na vrhu ili se prebacite na cijeli zaslon bez obruba koji pokriva ciljni monitor; najviši održava svakih 200 ms
- Windows 2.1 pregled dodaje skrivanje u ladicu, vraćanje iz ladice, minimiziranje i slanje na dno
- Opcionalno prikažite ili sakrijte pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikada se ne spremaju niti učitavaju

## Brz početak

Windows: preuzmite `WindowPin.exe` ili program za instalaciju iz [Izdanja](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozitni WM potreban):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dvaput unutar 0,6 s za otkvačivanje i povratak na birač; u sustavu Windows desnom tipkom miša kliknite ikonu na traci za izlaz.

## Zahtjevi

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi.

## Unimka

- Windows binarne datoteke i instalacijski program nisu potpisani; potvrdite SHA-256. Nije dodan unos za pokretanje ili pozadinska usluga.
- Linux podržava samo X11 sesije; izvorni Wayland prozori ne mogu se kontrolirati.

## Licencje i krediti

Vidi obavijesti o spremištu; izgraditi skripte i testove: `build-windows.ps1`, `build-linux.sh`.

---

Za više detalja, snimaka zaslona i potpune dokumentacije pogledajte [Potpuni pojednostavljeni kineski README](../../../README.md)


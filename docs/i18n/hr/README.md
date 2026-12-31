[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ alat za prozor koji je uvijek na vrhu

Odaberite prozor po broju ili naslovu i pritisnite Enter da bi ga zadržali na vrhu. Uključuje bezgranični pun zaslon i vraća cilj dvostrukim pritiskom na Esc u roku od 0,6 s. Dostupan za Windows i Linux X11.

## Označenja

- Odaberite po indeksu, naslovu ili imenu aplikacije; Ctrl+F za pretraživanje, F5 za osvježavanje, ↑/↓ za navigaciju, uživo pregled
- Priključivanje na vrh ili prebacivanje na pun ekran bez ruba koji pokriva ciljni monitor; najviši se održava svakih 200 ms
- Windows 2.1 preview dodaje skrivanje u ladicu, vraćanje iz ladice, minimiziranje i slanje na dno
- Opcionalno prikazati ili sakriti pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikada se ne čuvaju ili učitavaju

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalacijski program sa [Releases] ((https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, potreban je EWMH WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pritisnite `Esc` dvaput u roku od 0,6 s da biste se otključali i vratili na odabirnik; u operativnom sustavu Windows kliknite desnim tipkom miša na ikonu pladnja kako biste izašli.

## Zahtjevi

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovima.

## Unimka

- Windows binarne datoteke i instalacijski program nisu potpisani; provjerite SHA-256.
- Linux podržava samo X11 sesije; izvorni Wayland prozori se ne mogu kontrolirati.

## Licencje i krediti

Za potrebe ovog priloga, primjenjuje se sljedeće:

---

Za više detalja, snimaka zaslona i potpune dokumentacije pogledajte [Potpuni pojednostavljeni kineski README](../../../README.md)


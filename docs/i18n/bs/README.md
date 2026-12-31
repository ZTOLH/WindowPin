[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat za prozor koji ostaje uvek na vrhu

Izaberi prozor prema broju ili naslovu i pritisni Enter da ga ostavi na vrhu. Uključuje bezgranice puno ekran i vraća ciljani prozor sa dvostrukim Esc u roku od 0,6 s. Dostupan za Windows i Linux X11.

## Karakteristike

- Izaberi prema indeksu, naslovu ili imenu aplikacije; Ctrl+F za pretraživanje, F5 za osvježavanje, ↑/↓ za navigaciju, live pregled
- Poveži na vrhu ili pređi na bezgranice puno ekran koji pokriva ciljani monitor; najviši položaj se održava svakih 200 ms
- Pregled 2.1 za Windows dodaje funkciju sakrivanja u traku, vraćanje iz trake, minimalizaciju i slanje na dno
- Opcionalno prikazati ili sakriti pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikad se ne čuvaju ni ne prelažu

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalator sa [Isporuke](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozitni WM potreban):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Pritisnite `Esc` dvije puta u roku od 0,6 s da se prozor odbacuje i vraća na izbor; na Windowsu, pritisnite desni klik na ikonu trake da izađete.

## Zahtjevi

Windows 10/11 sa.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi

## Uznake

- Windows binarne i instalatori nisu potpisani; provjerite SHA-256. Ni jedan početni unos ni pozadinski servis nije dodat.
- Linux podržava samo X11 sesije; nativne Wayland prozore ne mogu biti upravljane.

## Licencje i krediti

Pogledajte obaveze repozitorija; skripte za izradu i testove: `build-windows.ps1`, `build-linux.sh`.

---

Za više detalja, snimaka ekrana i kompletnu dokumentaciju pogledajte [Cjelokupna pojednostavljena kineska README](../../../README.md)


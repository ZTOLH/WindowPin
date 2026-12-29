[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Alat za okvir koji ostaje na vrhu

Izaberi prozor prema broju ili naslovu i pritisni Enter da ga održi na vrhu. Uključuje bezokvirnu punu ekranu i vraća ciljani prozor nakon dvostrog pritiska Esc u roku od 0,6 s. Dostupan za Windows i Linux X11.

## Označenja

- Izaberi prema indeksu, naslovu ili imenu aplikacije; Ctrl+F za pretraživanje, F5 za osvježavanje, ↑/↓ za navigaciju, živ preview
- Poveži na vrhu ili pređi na bezokvirnu punu ekranu koji pokriva ciljani monitor; najviši položaj se održava svakih 200 ms
- Pregled 2.1 za Windows dodaje funkciju sakrivanja u traku, vraćanje iz trake, minimalizaciju i slanje na dno
- Opcionalno prikazati ili skriti pomoćne prozore; naslovi prozora i pregledi ostaju lokalni i nikad se ne čuvaju ni prelažu

## Brz početak

Windows: preuzmite `WindowPin.exe` ili instalator s [Ispuštanja](https://github.com/ZTOLH/WindowPin/releases) i pokrenite ga.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM potrebno):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Pritisnite `Esc` dvije puta u roku od 0,6 s da se prozor ne poveže i vratite na izbor; na Windowsu, pritisnite desni klik na ikonu trake da izlaze.

## Zahtjevi

Windows 10/11 s.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH i CJK fontovi

## Unimka

- Windows binarci i instalator nisu potpisani; provjerite SHA-256. Ni jedan početni unos ni pozadinski servis nije dodat.
- Linux podržava samo X11 sesije; nativne Wayland prozore ne mogu biti upravljane.

## Licencje i krediti

Pogledajte obavijesti u repozitoriju; skripte za izradu i testove: `build-windows.ps1`, `build-linux.sh`.

---

Za više detalja, snimaka zaslona i potpune dokumentacije pogledajte [Potpuni pojednostavljeni kineski README](../../../README.md)


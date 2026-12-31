[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Viens no visiem, kas palīdz izvēlēties logu un to saglabāt virs augšējās

Izejiet logu pēc numura vai nosaukuma un spiediet Enter, lai tas būtu augšējā. Iekļauj tiek bezmargām pilnīgai ekranam un atjaunina mērķa ar diviem Esc spiedieniem 0,6 sekundēs. Pieejams Windows un Linux X11

## Īpaši

- Izvēlieties pēc indeksa, nosaukuma vai programmas nosaukuma; Ctrl+F lai meklētu, F5 lai atjauninātu, ↑/↓ lai navigētu, dzīvās priekšskatīšanas
- Izmantojiet logu virs augšējā vai pārveidojiet to bezmargām pilnīgai ekranam, kas apverš mērķa ekrānu; augšējā pozīcija tiek saglabāta katru 200 ms
- Windows 2.1 izmaiņas pievieno slēpt uz trauka, atjaunināt no trauka, minimizēt un nosūtīt uz apakšējo
- Iespējams parādīt vai noslēpt palīdzības logus; logu nosaukumi un priekšskatījumi paliek vietēji un nekad nav saglabāti vai augšupielādēti

## Spiediet ātri

Windows: lejupielādējiet `WindowPin.exe` vai instalatoru no [Releases](https://github.com/ZTOLH/WindowPin/releases) un to izpildiet
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM nepieciešams):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Spiediet `Esc` divi reizes 0,6 sekundēs, lai atgrieztos uz izvēlnes un atgrieztos uz izvēlnes; Windows kā trauka ikona, lai izietu

## Prasības

Windows 10/11 ar.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH un CJK fonti

## Piezīmes

- Windows bināri un instalētājs nav zīmēti; pārbaudiet SHA-255. Nav pievienoti sākuma ievades vai fona pakalpojumi.
- Linux atbalsta tikai X11 sesijas; natīvās Wayland logu nevar kontrolēt.

## Licences & Kredīti

Skatīt repozitāra uzņēmumus; izveidošanas skripti un testi: `build-windows.ps1`, `build-linux.sh`.

---

Vairāk informācijas, ekrāna attēlus un pilnu dokumentāciju [Vispārējais vienkāršots ķīniešu skaitlis](../../../README.md)


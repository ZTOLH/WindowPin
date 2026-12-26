[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Vispārējā pārklājuma rīks

Izvēliet akmens pēc numura vai titulu un pielietot Enter, lai saglabātu to virsmas.

## Īpaši

- Izvēli pēc indeksa, titulu vai aplikācijas nosaukuma; Ctrl+F meklēt, F5 atjaunināt, ↑/↓ navigēt, dzīva priekšskatīšana
- Uz augšu uzklāta vai pārvērsta uz bez robežas pilnu ekrānu, kas aptver mērķa monitoru; maksimāli uzturēta katru 200 ms
- Windows 2.1 priekšizskats pievieno hide-to-tray, atjaunina no trays, samazinās un sūtīs uz zemāko
- Vai vari parādīt vai slēpt aizstāvēju akmens; akmens titulu un priekšizrādījumu saglabā vietējā vietā un nekad netiek uzglabāti vai iekļūst

## Spiediet ātri

Windows: lejupielādēt `WindowPin.exe` vai instalētāju no [Releases](https://github.com/ZTOLH/WindowPin/releases) un paātrināt to.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompositora WM nepieciešams):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ja jūs vēlaties, lai jūsu personai būtu iespēja izmantot šo ierīci, uzlabojot `Esc` ar zonu vai palikt pie tā.

## Prasības

Windows 10/11 ar.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH un CJK rakstveida.

## Piezīmes

- Windows bināri un instalētājs nav parakstīti; pārbaudiet SHA-256.
- Linux atbalsta tikai X11 sesijas; nav iespējams kontrolēt vietējos Wayland okpusus.

## Licences & Kredīti

Skatīt reģistrācijas paziņojumus; konstruēt skripti un testi: `build-windows.ps1`, `build-linux.sh`.

---

Vairāk informācijas, ekrāna attēlus un pilnu dokumentāciju [Vispārējais vienkāršots ķīniešu skaitlis](../../../README.md)


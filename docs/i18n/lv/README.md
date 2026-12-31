[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Vienmēr augšā esošais logu rīks

Izvēlies logu pēc numura vai nosaukuma un nospiediet Enter, lai saglabātu to augšējā daļā. Iekļauj bez robežām pilns ekrāns un atjaunina mērķi ar dubultu Esc spiedienu 0,6 s laikā.

## Īpaši

- Izvēloties pēc indeksa, nosaukuma vai lietotnes nosaukuma; Ctrl+F meklēt, F5 atjaunināt, ↑/↓ navigēt, tiešs priekšskats
- Pin uz augšas vai pārvietot bez robežām pilnskrāna, kas aptver mērķa monitoru; topmost saglabāts katru 200 ms
- Windows 2.1 priekšskats papildina paslēpšanu uz tvertni, atgūšanu no tvertnes, samazināšanu un nosūtīšanu uz leju
- Nepieciešamības gadījumā parādīt vai paslēpt palīgierīces; logu nosaukumi un priekšraksti paliek vietējie un nekad netiek saglabāti vai uzlādēti

## Spiediet ātri

Windows: lejupielādēt `WindowPin.exe` vai instalācijas programmu no [Releases](https://github.com/ZTOLH/WindowPin/releases) un to iesākt.
Linux x86-64 / X11 (GTK 3.24, XComposite, nepieciešama EWMH WM kompozīcija):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Apspiediet `Esc` divreiz 0,6 s laikā, lai atvilkt un atgriezties pie izvēlētāja; Windows režīmā pa kreisi noklikšķiniet uz tvertnes ikonu, lai izkāptu.

## Prasības

Windows 10/11 ar.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH un CJK fontiem.

## Piezīmes

- Windows binārie datori un instalētājs nav parakstīti; pārbaudiet SHA-256. Nav pievienots starta ieraksts vai fona pakalpojums.
- Linux atbalsta tikai X11 sesijas; vietējo Wayland logu nevar kontrolēt.

## Licences & Kredīti

Skatīt repozitorijas paziņojumus; izstrādāt skriptus un testus: `build-windows.ps1`, `build-linux.sh`.

---

Vairāk informācijas, ekrāna attēlus un pilnu dokumentāciju [Vispārējais vienkāršots ķīniešu skaitlis](../../../README.md)


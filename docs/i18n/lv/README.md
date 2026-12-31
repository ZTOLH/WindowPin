[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — vienmēr augšpusē esoša loga rīks

Izvēlieties logu pēc numura vai nosaukuma un nospiediet taustiņu Enter, lai tas būtu augšpusē. Ietver bezmalu pilnekrāna režīmu un atjauno mērķi, divreiz nospiežot Esc 0,6 s laikā. Pieejams operētājsistēmām Windows un Linux X11.

## Īpaši

- Atlasiet pēc indeksa, nosaukuma vai lietotnes nosaukuma; Ctrl+F, lai meklētu, F5, lai atsvaidzinātu, ↑/↓ lai pārvietotos, tiešraides priekšskatījums
- Piespraudiet augšpusē vai pārslēdzieties uz pilnekrāna režīmu bez malām, kas aptver mērķa monitoru; augšējais tiek uzturēts ik pēc 200 ms
- Windows 2.1 priekšskatījums pievieno paslēpšanu paplātē, atjauno no teknes, samazina un nosūta uz leju
- Pēc izvēles rādīt vai paslēpt palīglogus; logu virsraksti un priekšskatījumi paliek lokāli un nekad netiek saglabāti vai augšupielādēti

## Spiediet ātri

Windows: lejupielādējiet `WindowPin.exe` vai instalēšanas programmu no [Releases] (https://github.com/ZTOLH/WindowPin/releases) un palaidiet to.
Linux x86-64 / X11 (nepieciešams GTK 3.24, XComposite, EWMH kompozīcijas WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Divreiz nospiediet `Esc` 0,6 s laikā, lai atspraustu un atgrieztos savācējā; operētājsistēmā Windows ar peles labo pogu noklikšķiniet uz teknes ikonas, lai izietu.

## Prasības

Windows 10/11 ar.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH un CJK fonti.

## Piezīmes

- Windows binārie faili un instalētājs ir neparakstīti; pārbaudiet SHA-256. Nav pievienots starta ieraksts vai fona pakalpojums.
- Linux atbalsta tikai X11 sesijas; vietējos Wayland logus nevar kontrolēt.

## Licences & Kredīti

Skatīt repozitorija paziņojumus; veidot skriptus un testus: `build-windows.ps1`, `build-linux.sh`.

---

Vairāk informācijas, ekrāna attēlus un pilnu dokumentāciju [Vispārējais vienkāršots ķīniešu skaitlis](../../../README.md)


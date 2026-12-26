[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Venster altijd bovenaan houden

Kies een venster op nummer of titel en druk op Enter om het bovenaan te houden. Inclusief randloze volledige schermweergave en herstel met dubbele Esc binnen 0,6 s. Beschikbaar voor Windows en Linux X11.

## Belangrijkste functies

- Selecteer op index, titel of app-naam; Ctrl+F om te zoeken, F5 om te verversen, ↑/↓ om te navigeren, live voorbeeld
- Vastmaken bovenaan of overschakelen naar randloos volledig scherm over de doelmonitor; bovenaanstatus elke 200 ms gehandhaafd
- Windows 2.1-preview voegt verbergen naar sysemvak, herstellen vanuit vak, minimaliseren en naar onderen sturen toe
- Hulpvensters desgewenst tonen of verbergen; venstertitels en voorbeelden blijven lokaal en worden nooit opgeslagen of geüpload

## Snel aan de slag

Windows: download `WindowPin.exe` of het installatiepakket via [Releases](https://github.com/ZTOLH/WindowPin/releases) en start het.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH-compositing WM vereist):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Druk tweemaal op `Esc` binnen 0,6 s om los te maken en terug te keren naar de kiezer; op Windows klik met de rechtermuisknop op het systeemvakpictogram om af te sluiten.

## Systeemvereisten

Windows 10/11 met .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH en CJK-lettertypen.

## Opmerkingen

- Windows-binaire bestanden en het installatiepakket zijn niet ondertekend; controleer SHA-256. Er wordt geen opstartitem of achtergrondservice toegevoegd.
- Linux ondersteunt uitsluitend X11-sessies; native Wayland-vensters kunnen niet worden bediend.

## Licentie & bronvermelding

Zie de repository-meldingen; bouwscripts en tests: `build-windows.ps1`, `build-linux.sh`.

---

Alle details, schermafbeeldingen en technische notities vindt u in [Volledige Chinese documentatie](../../../README.md)


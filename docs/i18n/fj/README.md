[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Na iyaya ni cakacaka ni katubaleka e dau toka ena dela

Digitaka e dua na katubaleka ena naba se ulutaga ka tabaka Enter me maroroi kina. E okati kina na iyaloyalo taucoko ni taya ka vakalesui tale na inaki ena dua na Esc press ena loma ni 0.6 s.

## iTuvatuva

- Digitaka na idusidusi, ulutaga se yaca ni app; Ctrl+F mo vakasaqara, F5 mo vakavoui, ↑/↓ mo veilakoyaki kina, rai ena bula
- Vakarautaka na iyaloyalo ena dua na vanua se me vaka e dua na mata ni iyaloyalo e sega ni tiko kina na iyalayala, ka dau taqomaki vinaka tu ga ena 200 ms
- Na railesu ni Windows 2.1 e vakuria na vuni ki na tray, vakalesui mai na tray, vakalailaitaka ka vakauta ki na boto
- Vakaraitaka se vunia na katubaleka ni veivuke; e dau maroroi se vakau ena vanua ga na ulutaga kei na rai taumada ni katubaleka

## Tekivu totolo

Windows: lavetaka na `WindowPin.exe` se installer mai [Releases](https://github.com/ZTOLH/WindowPin/releases) qai ciciva.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH ni compositing WM gadrevi):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Kiliki `Esc` vakarua ena loma ni 0.6 na sekodi mo qai biuta tani na icolacola ka lesu tale ki na dauqara; ena Windows, kiliki ena imatau na icurucuru ni tray me biubiu.

## Na ka e gadrevi

Windows 10/11 kei na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH kei na CJK fonts.

## iVakamacala

- E sega ni saini na binaries kei na installer ni Windows; vakadeitaka na SHA-256. Sega ni vakuria e dua na kena curu se veiqaravi ni ivakaraitaki.
- E tokona ga na X11 sessions na Linux; e sega ni rawa ni lewai na katubaleka ni Wayland.

## Laivani & iTaukei

Raica na itukutuku ni vakau; tara na tikinivolatabu kei na veivakatovolei: `build-windows.ps1`, `build-linux.sh`.

---

Me ikuri ni ivakamacala, iyaloyalo kei na ivolatukutuku taucoko, raica na [WASE VAKARUA NI VOSA VAKAIVOLATABU](../../../README.md)


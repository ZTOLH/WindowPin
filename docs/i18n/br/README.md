[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Ostilh prenestr bepred war-c'horre

Dibabit ur prenestr dre niverenn pe titl ha pouezit war Enter evit e chom war-zu an nec'h. Ennañ ez eus skramm a-bezh hep bordoù ha adtapout a ra ar pal gant ur pouezadenn Esc doubl e-barzh 0,6 s. Hegerz evit Windows ha Linux X11.

## Perzhioù

- Dibabit dre indez, titl pe anv an arload; Ctrl+F evit klask, F5 evit nevesaat, ↑/↓ evit merdeiñ, rakweledenn war-eeun
- Lakaat war-zu an nec'h pe tremen d'ur skramm leun hep bordoù o c'holoiñ ar skramm tarzh; uhelañ miret bep 200 ms
- Rakwelet Windows 2.1 a ouzhpenn kuzhat d'ar bladenn, adderaouekaat diouzh ar bladenn, bihanaat ha kas d'an traoñ
- Diskouez pe kuzhat prenestroù skoazell mar plij; titloù ar prenestroù hag ar rakweledennoù a chom lec'hel ha ne vezont ket enrollet pe pellgarget morse

## Loc' hañ buan

Windows: pellgargit `WindowPin.exe` pe ar staliadur eus [Releases](https://github.com/ZTOLH/WindowPin/releases) ha lakait anezhañ da vont en-dro.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM rekis):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pouezit war `Esc` div wech e-barzh 0,6 s evit digeriñ ha distreiñ d'an dibaber; war Windows, klikit gant ar stokell dehou war arlun ar bladenn evit mont er-maez.

## Reoù ret

Windows 10/11 gant.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ha fontoù CJK.

## Notenn

- N'eo ket sinet ar binvioù hag ar staliadur Windows; gwiriañ SHA-256. N'eus bet ouzhpennet mont e-barzh loc'hañ pe servij dre ziouer ebet.
- Skoazellañ a ra Linux ar prantadoù X11 hepken; prenestroù Wayland orin n'hallont ket bezañ mestroniet.

## Aotre & titouroù

Gwelet kemennadennoù ar sanailh; sevel skriptoù ha testennoù: `build-windows.ps1`, `build-linux.sh`.

---

Evit muioc'h a munudoù, skramm-lastez ha teuliadur leun, gwelit ar [README Sinaek eeunaet](../../../README.md)


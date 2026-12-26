[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Qalabka daaqadaha ee mar walba kor ku xusan

Dooro daaqad tirada ama cinwaanka ka dibna riix Enter si aad u sii haysato kor. Waxay ku jirtaa shaashad buuxda oo aan xuduud lahayn waxayna ku soo celisaa bartilmaameedka iyadoo la riixayo Esc laba jeer 0.6 ilbiriqsi gudahood.

## Muuqaalada

- Xulo koodhka, cinwaanka ama magaca barnaamijka; Ctrl+F si aad u raadiso, F5 si aad u cusbooneysiiso, ↑/↓ si aad u guurto, aragtida hore ee tooska ah
- Ku xir kor ama u guji shaashad buuxda oo aan xuduud lahayn oo daboolaysa muuqaalka bartilmaameedka; ugu badnaan 200 ms kasta la ilaaliyo
- Windows 2.1 preview waxay ku dartaa qarsoodiga saxanka, soo celinta saxanka, yareynta iyo dirista hoose
- Si ikhtiyaari ah u muuji ama qarin daaqadaha kaaliye; cinwaanada daaqadaha iyo aragtida hore waxay joogaan meel gaar ah oo marnaba lama badbaadinayo ama looma soo dejisanayo

## Bilowga degdegga ah

Windows: kala soo bax `WindowPin.exe` ama rakibidda ka [Releases](https://github.com/ZTOLH/WindowPin/releases) oo ku shaqee.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composing WM loo baahan yahay):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`
Ku riix `Esc` laba jeer 0.6 seconds si aad u furto oo dib ugu noqoto xulashada; Windows, guji midig calaamadda saxan si aad uga baxdo.

## Shuruudaha

Windows 10/11 oo leh.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH iyo CJK font.

## Xogta

- Windows binaries iyo rakibayaasha waa la saxiixay; xaqiiji SHA-256. ma jiro wax soo gal bilowga ama adeeg asal ah lagu daray.
- Linux waxay taageertaa xulashooyinka X11 oo keliya; daaqadaha Wayland ee asalka ah lama xakameyn karo.

## Liisanka & Lacagta

Eeg ogeysiisyada kaydinta; qoraallada dhismaha iyo tijaabooyinka: `build-windows.ps1`, `build-linux.sh`.

---

Wixii faahfaahin dheeraad ah, sawirada shaashadda iyo dukumiintiyada buuxa ka eeg [QAADDIIQKA Shiinaha oo Fududahay](../../../README.md)


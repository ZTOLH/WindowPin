[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Qalabka daaqadda ee had iyo jeer kor ku xusan

Dooro daaqad lambarka ama cinwaanka kadibna riix Enter si aad ugu hayso dusha sare. Waxaa ku jira shaashad buuxda oo aan xuduud lahayn waxayna dib u soo celineysaa bartilmaameedka adigoo riixaya Esc laba jeer gudahood 0.6 s. Waxaa loo heli karaa Windows iyo Linux X11.

## Muuqaalada

- Dooro by index, horyaalka ama magaca app; Ctrl+F si aad u raadiso, F5 in la cusbooneysiiyo, ↑/↓ in ay maraan, eegis nool
- Pin on top or switch to borderless fullscreen covering the target monitor; topmost waxaa lagu hayaa 200 ms kasta
- Windows 2.1 wuxuu ku darayaa qarin-to-tray, dib u soo celinta tray, yareynta iyo dirista hoose
- Muujinta ama qarinida daaqadaha caawimaadda; cinwaanada daaqadaha iyo muuqaalada horudhaca ah waxay ku jiraan deegaanka oo marnaba lama kaydinayo ama lama soo dejinayo

## Bilowga degdegga ah

Windows: ka soo degso `WindowPin.exe` ama qalabka rakibida [Releases](https://github.com/ZTOLH/WindowPin/releases) oo ku ordo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH oo loo baahan yahay WM):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Riix `Esc` laba jeer 0.6 s gudahood si aad u furto oo aad ugu noqoto xulashada; Windows, guji midig barta calaamadda saxaaradda si aad uga baxdo.

## Shuruudaha

Windows 10/11 oo leh.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH iyo CJK.

## Xogta

- Windows binaries iyo rakibayaashu ma saxiixan; xaqiiji SHA-256. Ma jiro wax bilaabid ah ama adeeg asal ah oo lagu daray.
- Linux waxay taageertaa kalfadhiyada X11 oo keliya; daaqadaha asalka ah ee Wayland lama xakamayn karo.

## Liisanka & Lacagta

Eeg ogeysiisyada keydka; samee qoraallada iyo tijaabooyinka: `build-windows.ps1`, `build-linux.sh`.

---

Wixii faahfaahin dheeraad ah, sawirada shaashadda iyo dukumiintiyada buuxa ka eeg [QAADDIIQKA Shiinaha oo Fududahay](../../../README.md)


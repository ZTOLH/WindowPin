[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Chida cha Mawindo Oyenera Nthawi Zonse

Sankhani zenera ndi nambala kapena mutu ndi kumadula Enter kuti izo pamwamba. zikuphatikizapo malire opanda screen zonse ndi kubwezeretsa chandamale ndi awiri Esc atolankhani mkati 0.6 masekondi.

## Zinthu Zake

- Sankhani ndi index, mutu kapena app dzina; Ctrl+F kufufuza, F5 kusinthitsa, ↑/↓ kuyenda, moyo zisanachitike
- Pindani pamwamba kapena sinthani ku screen yonse yopanda malire yomwe imakhudza monitor; pamwamba kumasungidwa 200 ms iliyonse
- Windows 2.1 kuwonetseratu anawonjezera kubisa kwa tray, kubwezeretsa kuchokera tray, kuchepetsa ndi kutumiza pansi
- Onetsani kapena kubisa mawindo othandizira; mutu wa mawindo ndi mawonetsero am'mbuyomu amakhalabe am'deralo ndipo samapulumutsidwa kapena kutumiza

## Yambani Mwamsanga

Mawindo: kukopera `WindowPin.exe` kapena okhazikitsa kuchokera [Kumasulidwa](https://github.com/ZTOLH/WindowPin/releases) ndi kuyendetsa.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH composing WM chofunika):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dinani `Esc` kawiri mkati 0.6 masekondi kuti unpin ndi kubwerera kwa chojambula; pa Windows, dinani kumanja pa thireyi chithunzi kutuluka.

## Zofunika

Mawindo 10/11 ndi.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH ndi CJK zilembo.

## Zosonyeza

- Ma binary a Windows ndi installer sizinalembedwe; onetsetsani SHA-256. Palibe kulowa koyambitsa kapena ntchito yakumbuyo yowonjezeredwa.
- Linux imathandizira magawo a X11 okha; mawindo achilengedwe a Wayland sangathe kuwongoleredwa.

## Chilolezo & Zopatsidwa

Onani zidziwitso za repository; kumanga zolemba ndi mayeso: `build-windows.ps1`, `build-linux.sh`.

---

Kuti mudziwe zambiri, zithunzi ndi zolemba zonse, onani [Kuwerenga Kachichepere Kokwanira](../../../README.md)


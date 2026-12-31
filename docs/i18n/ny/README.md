[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin - Chida Chowonekera Pazenera Nthawi Zonse

Sankhani zenera ndi nambala kapena mutu ndi atolankhani kulowa kusunga pamwamba. Zikuphatikizapo borderless zonse chophimba ndipo akubwezeretsa chandamale ndi kawiri Esc atolankhani mkati 0.6 s. Mukhozanso Mawindo ndi Linux X11.

## Zinthu Zake

- Sankhani ndi index, mutu kapena app dzina; Ctrl + F kufufuza, F5 kutsitsimutsa, ↑ / ↓ kuyenda, moyo chithunzithunzi
- Pin pamwamba kapena kusinthana kwa borderless zonse chophimba kuphimba chandamale polojekiti; topmost anakhalabe 200 ms iliyonse
- Windows 2.1 chithunzithunzi akuwonjezera kubisa-kwa thireyi, kubwezeretsa kwa thireyi ndi kutumiza pansi
- Posankha onetsani kapena kubisa mawindo othandizira; maudindo a zenera ndi mawonedwe amakhalabe m'deralo ndipo samasungidwa kapena kutumizidwa

## Yambani Mwamsanga

Mawindo: kukopera `WindowPin.exe` kapena okhazikitsa ku [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ndi kuthamanga izo.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM chofunika):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Dinani `Esc` kawiri mkati 0.6 s kuti unpin ndi kubwerera ku chosankha; pa Mawindo, dinani pomwepo pa thireyi mafano kutuluka.

## Zofunika

Windows 10/11 ndi.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH ndi CJK zilembo.

## Zosonyeza

- Windows binaries ndi installer ali unsigned; kutsimikizira SHA-256. palibe oyambitsa kulowa kapena maziko utumiki anawonjezera.
- Linux imathandizira magawo a X11 okha; mawindo achilengedwe a Wayland sangathe kuwongoleredwa.

## Chilolezo & Zopatsidwa

Onani zidziwitso za malo osungira; pangani zolemba ndi mayeso: `build-windows.ps1`, `build-linux.sh`.

---

Kuti mudziwe zambiri, zithunzi ndi zolemba zonse, onani [Kuwerenga Kachichepere Kokwanira](../../../README.md)


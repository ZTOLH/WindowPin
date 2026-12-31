[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Tembipuru Ventana rehegua akóinte oĩva yvate gotyo

Eiporavo peteĩ ovetã papapy térã téra rupive ha eñapytĩ Enter embojuaju hag̃ua yvate gotyo. Oikehápe pantalla completa sin borde ha omyatyrõ jehaipyre ojaposéva eñapytýramo Esc mokõi jey 0,6 s ryepýpe. Ojeipuru Windows ha Linux X11-pe g̃uarã.

## Mba'eporã

- Eiporavo index, título térã app réra rupive; Ctrl+F eheka hag̃ua, F5 embohekopyahu hag̃ua. ↑/↓ eike hag̃ua ha ehecha tenonde gotyo
- Eipyso yvate gotyo térã emoambue pantalla henyhẽ'ỹva ijyképe omo'ãva monitor objetivo; yvateve oñemantene 200 ms-pe
- Windows 2.1 preview ombojoapy ñemigua tray-pe, omyatyrõ tray guive, omboveve ha omondo ypykatu gotyo
- Oiporavo ojehechauka térã oñemokañy hag̃ua ovetã pytyvõha; ovetã téra ha jehecha mboyvegua opyta tendaguápe ha araka'eve noñongatúi térã ndojehupi

## Oñepyrũ pya'e

Windows: emboguejy `WindowPin.exe` térã pe installador [Releases](https://github.com/ZTOLH/WindowPin/releases) ha ejeporu.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH omoñepyrũva WM oñeikotevẽva):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Ejapo `Esc` mokõi jey 0.6 seg. ryepýpe emo'ã hag̃ua ha eju jevy pe oiporavóva-pe; Windows-pe, eikutu akatúa eiporavo hag̃ua.

## Requisitos

Windows 10/11.NET Framework 4.x ndive; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ha CJK techaukaha.

## Ñemohenda:

- Windows binarios ha instalador ndoguerekói firma; ehecha SHA-256. Ndaipóri entrada de inicio térã servicio de fondo oñemoĩva.
- Linux oipytyvõ sesión X11 añónte; umi ovetã Wayland nativo ndaikatúi ojejoko.

## Licencia & Créditos rehegua

Ehecha umi maranduñemurã; ejapo script ha prueba: `build-windows.ps1`, `build-linux.sh`.

---

Jehechakuaa, jehechauka ha documentación completa rehecha [LEED China Simplified Complete README](../../../README.md)


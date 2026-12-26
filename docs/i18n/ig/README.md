[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Window Ngwá Ọrụ

Họrọ windo site na nọmba ma ọ bụ aha wee pịa Tinye iji mee ka ọ dị n'elu. Gụnyere ihuenyo zuru oke na-enweghị njedebe ma weghachite ihe mgbaru ọsọ ahụ site na ịpị Esc abụọ n'ime 0.6 s. Dị maka Windows na Linux X11.

## Ihe Ndị Dị Mkpa

- Họrọ site na ndeksi, aha ma ọ bụ aha ngwa; Ctrl + F ịchọ, F5 imelite, ↑/↓ igodo, ndụ preview
- Pin na n'elu ma ọ bụ ịgbanwee na fullscreen enweghị ókè nke na-ekpuchi ihe nlele lekwasịrị anya; kachasị na-enwe ike idozi ya kwa 200 ms
- Windows 2.1 preview na-agbakwunye zoo ka tray, weghachite site tray, belata ma zipu-na-ala
- Nhọrọ na-egosi ma ọ bụ zoo window inyeaka; aha windo na nlele anya na-anọgide na mpaghara ma ghara ịchekwa ma ọ bụ bulite

## Malite Ngwa ngwa

Windows: budata `WindowPin.exe` ma ọ bụ installer site na [Releases](https://github.com/ZTOLH/WindowPin/releases) ma gbaa ya.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM chọrọ):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pịa `Esc` ugboro abụọ n'ime 0.6 s iji wepụ ma laghachi na nchịkọta; na Windows, pịa akara ngosi tray aka nri iji pụọ.

## Ihe Ndị A Chọrọ

Windows 10/11 na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH na CJK font.

## Ihe odide

- Windows binaries na installer bụ unsigned; nyochaa SHA-256. Ọ dịghị mmalite ntinye ma ọ bụ ndabere ọrụ na-agbakwunye.
- Linux na-akwado naanị nnọkọ X11; enweghị ike ịchịkwa windo Wayland.

## Akwụkwọ ikike & Ebe E Si Nweta

Lee akwụkwọ ndekọ; mepụta edemede na ule: `build-windows.ps1`, `build-linux.sh`.

---

Maka nkọwa ndị ọzọ, nseta ihuenyo na akwụkwọ zuru ezu, lee [Ịgụ Ihe Ndị Dịịrị Ọgụgụ Chinese](../../../README.md)


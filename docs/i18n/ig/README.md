[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Ngwaọrụ windo mgbe niile

Họrọ windo site na nọmba ma ọ bụ aha wee pịa Tinye iji debe ya n'elu. Gụnyere ihuenyo zuru oke na-enweghị oke ma weghachite ihe mgbaru ọsọ ahụ na okpukpu abụọ Esc pịa n'ime 0.6 s. Dị maka Windows na Linux X11.

## Ihe Ndị Dị Mkpa

- Họrọ site na ndeksi, aha ma ọ bụ aha ngwa; Ctrl+F ịchọ, F5 imelite, ↑/↓ ịnyagharịa, ndụ preview
- Pin n'elu ma ọ bụ gbanwee na ihuenyo zuru oke nke na-ekpuchi ihe nyocha ahụ; a na-echekwa elu kachasị elu kwa 200 ms
- Windows 2.1 preview na-agbakwụnye zoo-na tray, weghachite site na tray, belata ma zipụ ala
- Ị nwere ike igosi ma ọ bụ zoo windo enyemaka; aha windo na previews na-anọ n'ebe ahụ ma ghara ịchekwa ma ọ bụ bulite

## Malite Ngwa ngwa

Windows: budata `WindowPin.exe` ma ọ bụ onye nrụnye site na [Releases] ((https://github.com/ZTOLH/WindowPin/releases) wee gbaa ya.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH compositing WM chọrọ):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Pịa `Esc` ugboro abụọ n'ime 0.6 s iji wepụ ma laghachi na onye na-ahọrọ; na Windows, pịa aka nri akara ngosi tray ka ị pụọ.

## Ihe Ndị A Chọrọ

Windows 10/11 na.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH na CJK.

## Ihe odide

- Windows binaries na installer bụ unsigned; nyochaa SHA-256. Enweghị ntinye mmalite ma ọ bụ ọrụ ndabere agbakwunyere.
- Linux na-akwado naanị nnọkọ X11; enweghị ike ịchịkwa windo Wayland.

## Akwụkwọ ikike & Ebe E Si Nweta

Hụ ọkwa nchekwa; mepụta edemede na ule: `build-windows.ps1`, `build-linux.sh`.

---

Maka nkọwa ndị ọzọ, nseta ihuenyo na akwụkwọ zuru ezu, lee [Ịgụ Ihe Ndị Dịịrị Ọgụgụ Chinese](../../../README.md)


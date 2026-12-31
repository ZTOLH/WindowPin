[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Hana-i-ka-papa o ka'ōnaehana

E koho i kahi papahele e ka helu a i ʻole ka inoa, a kaomi Enter e mālama iā ia ma luna. Hāʻawi pū me ke kiʻi piha borderless a ho'ōla i ka pahuhopu me ka pae Esc lua i loko o nā s 0.6. Loaʻa no Windows a me Linux X11.

## Nā Hiʻohiʻona

- Kaomi i ka Ctrl+F e huli, F5 e hoʻohou hou ai, ↑/↓ e lele ana, hōʻike mua ola
- Pihi i luna a hoʻololi paha i ka papahele piha me nā'āpana e uhi ana i ke kiʻiona pahu; mālama ʻia ka nui loa ma kēlā me kēia 200 ms
- Hoʻohui ʻo Windows 2.1 preview i ka hōʻike-i-ka pahu, hoʻihoʻi mai i ka pahu, e hoʻonui a haʻalele i ke kumu
- Hōʻike a i ʻole hōʻino paha i nā wiwo kōkua; e noho ana ka inoa o ka papahele me nā kiʻi ma waho, a ʻaʻohe mea hoʻouna

## Ka hoʻomaka wikiwiki

Windows: download `WindowPin.exe` a i ʻole ka mea hoʻonohonoho mai [Releases] (https://github.com/ZTOLH/WindowPin/releases) a lawe iā ia.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH hoʻohui i ka WM e pono ai):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Press `Esc`ʻelua manawa i loko o 0.6 s e unpin a ho'āʻo hou i ka picker; ma Windows, kaomi-ka mana i ke kiʻi hōʻailona pākaukau e hele mai ai.

## Nā pono

Windows 10/11 me ka.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH a me nā fonts CJK.

## Nā Mana

- ʻAʻole i hoʻohana ʻia nā binary a me ka mea hoʻonohonoho o Windows; e hōʻoia SHA-256. ʻAe, ʻaʻohe helu hoʻomaka a lawelawe papa inoa paha i ho'ohui ʻia.
- Hoʻohana wale ʻia nā hoʻonohonoho X11 e Linux; ʻaʻole hiki ke kāohi i nā wiwo Wayland native.

## Kaʻana like & Credits

E nānā i nā hōʻike waihona; hana i nā scripts a me nā hoʻāʻo: `build-windows.ps1`, `build-linux.sh`.

---

No nā kiko'ī hou aʻe, screenshots a me ka palapala piha, e nānā i [Full Chinese hoʻohālike README](../../../README.md)


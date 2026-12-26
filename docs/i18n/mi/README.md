[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Te taputapu Matapihi-i runga tonu

Tīpakohia he matapihi i te tau, i te taitara ranei ka paatohia Enter kia mau ai ki runga. Kei roto he mata tonu kore rohe me te whakahoki mai i te whaainga ma te pahua Esc i roto i te 0.6 h. E wātea ana mo Windows me Linux X11.

## Ngā āhuatanga

- Tīpakohia mā te tohu, te taitara ingoa taupānga ranei; Ctrl+F ki te rapu, F5 ki te whakahou, ↑/↓ ki te whakatere, tirohanga ā-motu
- Whakapai i te tihi, ka huri ranei ki te mata tonu kore rohe e hipoki ana i te kaitirotiro whaainga; kei te pupurihia te tihi ia 200 ms
- Ko te tirohanga o mua o Windows 2.1 ka taapiri i te huna ki te rihi, ka whakahoki mai i te rihi, te whakaiti me te tuku-ki- raro
- Whakaatuhia te kōwhiringa, huna ranei nga matapihi awhina; ka noho tonu nga taitara matapihi me nga tirohanga tuatahi a kaore e tiakina, kaore ano hoki e whakairihia

## Te Tīmata Tere

Windows: tikiake `WindowPin.exe` ranei te tāuta i [Releases](https://github.com/ZTOLH/WindowPin/releases) ka rere.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH te whakatakoto WM hiahiatia):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Tuhia `Esc` rua i roto i te 0.6 hēkona ki te whakakore me te hoki ki te kaiwhakamahi; i runga i Windows, pāwhiri matau i te tohu papa ki te putanga.

## Ngā whakaritenga

Windows 10/11 me te.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite / EWMH me CJK reta.

## Ngā mōhiohio

- Ko nga pūkete taarua o te Matapihi me te kaiwhakangungu kaore i tohua; tirohia te SHA-256. Kaore he whakauru tiimata, ratonga hoki e taapirihia ana.
- Ka tautokohia e Linux nga huihuinga X11 anake; kaore e taea te whakahaere i nga matapihi o Wayland taketake.

## Raihana & Ngā Kaupapa

Tirohia nga panui o te whare putunga; hanga tuhinga me nga whakamatautau: `build-windows.ps1`, `build-linux.sh`.

---

Mō ētahi atu taipitopito, pikitia me te tuhinga katoa, tirohia te [TE Pānui Kīngari Whakapaipai](../../../README.md)


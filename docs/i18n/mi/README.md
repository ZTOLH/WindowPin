[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin ⁇ Always-on-Top Tool Matapihi

Tīpakohia he matapihi i te tau, taitara ranei ka pēhi i te tomo ki te pupuri i runga ake. Kei roto i te mata tonu kore rohe me te whakahoki mai i te whaainga ki te pēhi Esc rua i roto i 0.6 s. E wātea ana mo Windows me Linux X11.

## Ngā āhuatanga

- Tīpakohia e te taupū, taitara ingoa taupānga ranei; Ctrl + F ki te rapu, F5 ki te whakahou, ↑ / ↓ ki te whakatere, ora arokite
- Pini i runga ake ranei whakawhiti ki te mata katoa rohe-kore hipoki i te aroturuki ūnga; topmost puritia ia 200 ms
- Windows 2.1 arokite tāpiri huna-ki-whakatau, whakahoki i te whata, whakaiti me te tuku ki raro
- Ka taea te whakaatu, te huna rānei i ngā matapihi āwhina; ka noho ngā taitara matapihi me ngā tirohanga arokite ki te rohe, ā, kāore e tiakina, e utaina rānei

## Te Tīmata Tere

Matapihi: tikiake `WindowPin.exe` te kaiwhakanoho i [Releases] ((https://github.com/ZTOLH/WindowPin/releases) ka rere.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH whakahiato WM e hiahiatia ana):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Patohia te `Esc` kia rua i roto i te 0.6 hei whakakore me te hoki ki te kaitono; i runga i Windows, paatohia te tohu papa ki te puta.

## Ngā whakaritenga

Windows 10/11 me te.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11 / XComposite / EWMH me nga momotuhi CJK.

## Ngā mōhiohio

- Windows kōrua me te kaiwhakanoho e unsigned; tirohia SHA-256. kahore tāpiri i te tomokanga whakaoho ratonga papamuri ranei.
- Ka tautoko a Linux i nga huihuinga X11 anake; kaore e taea te whakahaere i nga matapihi Wayland taketake.

## Raihana & Ngā Kaupapa

Tirohia ngā whakamōhiotanga putunga raraunga; hanga i ngā tuhinga me ngā whakamātautau: `build-windows.ps1`, `build-linux.sh`.

---

Mō ētahi atu taipitopito, pikitia me te tuhinga katoa, tirohia te [TE Pānui Kīngari Whakapaipai](../../../README.md)


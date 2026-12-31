[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin — Fenɛtiri baarakɛminɛn min bɛ sanfɛ tuma bɛɛ

I bɛ fenɛtiri dɔ sugandi ni nimɔrɔ ye walima tɔgɔ ani ka Enter digi walasa k'a to sanfɛ. A bɛ farafinna fan bɛɛ ɲɛgɛn kan, a tɛ danbe bɔ ani a bɛ segin ka taa fɛn na ni Esc daɲɛ fila ye lɛri 0.6 kɔnɔ. A bɛ sɔrɔ Windows ni Linux X11 kama.

## Fɛɛrɛw

- I bɛ sugandi ka kɛɲɛ ni index, tɔgɔ walima app tɔgɔ ye; Ctrl+F walasa ka ɲinini kɛ, F5 walasa ka kuran kuraw labɛn, ↑/↓ walasa ka taama kɛ, ɲɔgon ɲɛjirali
- Pin kan sanfɛ walima yɛlɛma ka kɛ filɛli fanba ye ni dan tɛ min bɛ ɲɛgɛn filɛ; a sanfɛla bɛ to yen sekɔndi 200 o sekɔndi 200
- Windows 2.1 ɲɛjirali bɛ fara dogokun dogo-ni-da, segin ka bɔ da la, dɔgɔya ani ci-ni-dɔgɔ
- Yɛlɛma bɛ se ka dɛmɛ fenɛtiriw jira walima ka u dogo; fenɛtiri tɔgɔw ni ɲɛjiraliw bɛ to yɔrɔ la wa u tɛ mara walima ka ci

## Aw bɛ aw ka baara daminɛ joona

Windows: `WindowPin.exe` walima a sigibaa ka kan ka bɔ [Releases](https://github.com/ZTOLH/WindowPin/releases) ani k'a boli.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH min bɛ WM labɛn):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
`Esc` daɲɛ fila la 0.6 sɛkiyɔn kɔnɔ walasa ka a bɔli kɛ ani ka segin a ma; Windows kan, i bɛ kiniyanfan digi tabali ja kan ka bɔ.

## Kanw ni kanw

Windows 10/11 ni.NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ani CJK sɛbɛniw.

## Fɛɛrɛ min bɛ fɔ

- Windows binaries ni installer ma signé; SHA-256 ka jateminɛ. Startup entry wala background service ma fara a kan.
- Linux bɛ X11 sigiliw dɔrɔn dɛmɛ; Wayland fenɛtiriw tɛ se ka mara.

## Lisiɛnsi ni juruw

Ka ɲɛsin fɛn marali kunnafoniw ma; ka sɛbɛnni kɛ ani ka sɛgɛsɛgɛli kɛ: `build-windows.ps1`, `build-linux.sh`.

---

Walasa ka kunnafoni wɛrɛw sɔrɔ, screenshots ani sɛbɛn ɲɛ K'a lajɛ [Kɛnɛya kalancogo nɔgɔman](../../../README.md)


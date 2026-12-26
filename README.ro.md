[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · **Română** · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Instrument pentru menținerea ferestrei în prim-plan

Alege o fereastră după număr sau titlu și apasă Enter pentru a o menține în prim-plan. Include ecran complet fără chenar și restaurare prin dublu Esc în 0,6 s. Disponibil pentru Windows și Linux X11.

## Funcții principale

- Selectare după index, titlu sau nume de aplicație; Ctrl+F căutare, F5 reîmprospătare, ↑/↓ navigare, previzualizare live
- Fixare în prim-plan sau trecere la ecran complet fără chenar pe monitorul țintă; starea de prim-plan menținută la fiecare 200 ms
- Previzualizarea Windows 2.1 adaugă ascundere în bara de sistem, restaurare, minimizare și trimitere în fundal
- Ferestrele ajutătoare pot fi afișate sau ascunse; titlurile și previzualizările rămân locale și nu sunt niciodată salvate sau încărcate

## Pornire rapidă

Windows: descarcă `WindowPin.exe` sau pachetul de instalare de la [Releases](https://github.com/ZTOLH/WindowPin/releases) și rulează.
Linux x86-64 / X11 (necesită GTK 3.24, XComposite, WM cu compoziție EWMH):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Apasă `Esc` de două ori în 0,6 s pentru a defixa și a reveni la selector; pe Windows click dreapta pe iconița din bara de sistem pentru ieșire.

## Cerințe de sistem

Windows 10/11 cu .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH și fonturi CJK.

## Note

- Binarele și pachetul de instalare Windows nu sunt semnate; verifică SHA-256. Nu se adaugă intrare la pornire sau serviciu în fundal.
- Linux acceptă doar sesiuni X11; ferestrele native Wayland nu pot fi controlate.

## Licență și credite

Vezi notele din depozit; scripturi de compilare și teste: `build-windows.ps1`, `build-linux.sh`.

---

Pentru detalii complete, capturi de ecran și note tehnice, consultați [Documentație completă în chineză](README.md)


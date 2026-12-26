[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · **ગુજરાતી** · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — હંમેશાં ઉપર રહેતી વિન્ડો

નંબર અથવા શીર્ષકથી વિન્ડો પસંદ કરો અને Enter દબાવો — વિન્ડો હંમેશાં ઉપર રહેશે. બોર્ડરવિહીન ફુલસ્ક્રીન છે અને 0.6 s માં Esc બે વાર દબાવવાથી પાછલી વિન્ડો પર પાછી આવે છે. Windows અને Linux X11 માટે.

## મુખ્ય સુવિધાઓ

- ઇન્ડેક્સ, શીર્ષક કે એપના નામથી પસંદગી; Ctrl+F શોધ, F5 અપડેટ, ↑/↓ નેવિગેશન, લાઇવ પ્રિવ્યૂ
- ઉપર પિન અથવા લક્ષ્ય મોનિટર આવરી લેતી બોર્ડરવિહીન ફુલસ્ક્રીન; દર 200 ms એ ટોપમોસ્ટ જાળવી રાખે
- Windows 2.1 પ્રિવ્યૂમાં ટ્રેમાં છુપાવવું, ટ્રેમાંથી પાછું લાવવું, મિનિમાઇઝ અને સૌથી નીચે મોકલવું ઉમેરાયું
- સહાયક વિન્ડો બતાવવા/છુપાવવાનો વિકલ્પ; વિન્ડો શીર્ષકો અને પ્રિવ્યૂ સ્થાનિક રહે છે, ક્યારેય સાચવાતા કે અપલોડ થતા નથી

## ઝડપી શરૂઆત

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) પરથી `WindowPin.exe` અથવા ઇન્સ્ટોલર ડાઉનલોડ કરી ચલાવો.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH કમ્પોઝિટિંગ WM જરૂરી):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
પિન દૂર કરી પસંદગી પર પાછા જવા 0.6 s માં `Esc` બે વાર દબાવો; Windows પર ટ્રે આઇકોન પર જમણું-ક્લિક કરી બહાર નીકળો.

## સિસ્ટમ આવશ્યકતાઓ

.NET Framework 4.x સાથે Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH અને CJK ફોન્ટ.

## નોંધો

- Windows બાઈનરી અને ઇન્સ્ટોલર પર સહી નથી; SHA-256 ચકાસો. કોઈ સ્ટાર્ટઅપ એન્ટ્રી કે પૃષ્ઠભૂમિ સેવા ઉમેરાતી નથી.
- Linux ફક્ત X11 સત્રોને supported આપે છે; મૂળ Wayland વિન્ડો નિયંત્રિત કરી શકાતી નથી.

---

સંપૂર્ણ વિગતો, સ્ક્રીનશોટ અને તકનીકી ટિપ્પણીઓ માટે જુઓ [સંપૂર્ણ ચીની દસ્તાવેજીકરણ](README.md)


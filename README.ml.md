[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · **മലയാളം** · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ജാലകം എപ്പോഴും മുകളിൽ നിർത്താനുള്ള ഉപകരണം

നമ്പർ അല്ലെങ്കിൽ തലക്കെട്ട് ഉപയോഗിച്ച് ജാലകം തിരഞ്ഞെടുത്ത് Enter അമർത്തിയാൽ അത് മുകളിൽ നിൽക്കും. ബോർഡർ ഇല്ലാത്ത ഫുൾസ്ക്രീൻ, 0,6 s-നുള്ളിൽ ഇരട്ട Esc ഉപയോഗിച്ച് തിരിച്ചെടുക്കൽ എന്നിവ ഉൾപ്പെടുന്നു. Windows, Linux X11 എന്നിവയ്ക്ക് ലഭ്യം.

## പ്രധാന സവിശേഷതകൾ

- ഇൻഡെക്സ്, തലക്കെട്ട് അല്ലെങ്കിൽ ആപ്പ് പേര് ഉപയോഗിച്ച് തിരഞ്ഞെടുക്കുക; Ctrl+F തിരയൽ, F5 പുതുക്കൽ, ↑/↓ നാവിഗേഷൻ, തത്സമയ പ്രിവ്യൂ
- മുകളിൽ ഉറപ്പിക്കുകയോ ലക്ഷ്യ മോണിറ്ററിൽ ബോർഡർ ഇല്ലാത്ത ഫുൾസ്ക്രീനിലേക്ക് മാറുകയോ ചെയ്യാം; 200 ms ഓരോന്നായി ഉപരിസ്ഥിതി നിലനിർത്തുന്നു
- Windows 2.1 പ്രിവ്യൂ ട്രേയിലേക്ക് മറയ്ക്കൽ, ട്രേയിൽ നിന്ന് തിരിച്ചെടുക്കൽ, ചുരുക്കൽ, പിന്നിലേക്ക് അയയ്ക്കൽ എന്നിവ ചേർക്കുന്നു
- സഹായ ജാലകങ്ങൾ കാണിക്കാനോ മറയ്ക്കാനോ സാധിക്കും; ജാലക തലക്കെട്ടുകളും പ്രിവ്യൂകളും പ്രാദേശികമായി തുടരുകയും ഒരിക്കലും സംരക്ഷിക്കുകയോ അപ്‌ലോഡ് ചെയ്യുകയോ ഇല്ല

## വേഗത്തിലുള്ള തുടക്കം

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) നിന്ന് `WindowPin.exe` അല്ലെങ്കിൽ ഇൻസ്റ്റാളർ ഡൗൺലോഡ് ചെയ്ത് പ്രവർത്തിപ്പിക്കുക.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH കമ്പോസിറ്റിംഗ് WM ആവശ്യം):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
ഉറപ്പ് നീക്കി തിരഞ്ഞെടുപ്പിലേക്ക് മടങ്ങാൻ 0,6 s-നുള്ളിൽ `Esc` രണ്ടുതവണ അമർത്തുക; Windows-ൽ ട്രേ ഐക്കണിൽ വലത് ക്ലിക്ക് ചെയ്ത് പുറത്തിറങ്ങാം.

## സിസ്റ്റം ആവശ്യകതകൾ

.NET Framework 4.x ഉള്ള Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH, CJK ഫോണ്ടുകൾ.

## കുറിപ്പുകൾ

- Windows ബൈനറികളും ഇൻസ്റ്റാളറും ഒപ്പിട്ടിട്ടില്ല; SHA-256 പരിശോധിക്കുക. സ്റ്റാർട്ടപ് എൻട്രിയോ പശ്ചാത്തല സേവനമോ ചേർക്കുന്നില്ല.
- Linux X11 സെഷനുകൾ മാത്രമേ പിന്തുണയ്ക്കൂ; നേറ്റീവ് Wayland ജാലകങ്ങൾ നിയന്ത്രിക്കാനാവില്ല.

## ലൈസൻസും അംഗീകാരവും

റിപ്പോസിറ്ററി കുറിപ്പുകൾ കാണുക; ബിൽഡ് സ്ക്രിപ്റ്റുകളും പരിശോധനകളും: `build-windows.ps1`, `build-linux.sh`.

---

പൂർണ്ണ വിവരങ്ങൾ, സ്ക്രീൻഷോട്ടുകൾ, സാങ്കേതിക കുറിപ്പുകൾ എന്നിവയ്ക്കായി കാണുക [പൂർണ്ണ ചൈനീസ് ഡോക്യുമെന്റേഷൻ](README.md)


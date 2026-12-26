[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · **ភាសាខ្មែរ** · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — ឧបករណ៍រក្សាបង្អួចឱ្យនៅលើគេ

ជ្រើសបង្អួចតាមលេខ ឬចំណងជើង ហើយចុច Enter ដើម្បីរក្សាវាឱ្យនៅលើគេ។ មានមុខងារពេញអេក្រង់គ្មានស៊ុម និងស្ដារវិញដោយចុច Esc ពីរដងក្នុងរយៈពេល 0,6 s។ មានសម្រាប់ Windows និង Linux X11។

## មុខងារសំខាន់ៗ

- ជ្រើសតាមលេខរៀង ចំណងជើង ឬឈ្មោះកម្មវិធី; Ctrl+F ស្វែងរក, F5 ផ្ទុកឡើងវិញ, ↑/↓ រុករក, មើលជាមុនផ្ទាល់
- ភ្ជាប់ឱ្យនៅលើគេ ឬប្ដូរទៅពេញអេក្រង់គ្មានស៊ុមលើអេក្រង់គោលដៅ; ស្ថានភាពលើគេរក្សារៀងរាល់ 200 ms
- កំណែសាកល្បង Windows 2.1 បន្ថែមការលាក់ចូលថាស ស្ដារពីថាស បង្រួម និងបញ្ជូនទៅក្រោម
- អាចបង្ហាញ ឬលាក់បង្អួចជំនួយ; ចំណងជើង និងការមើលជាមុននៅរក្សាក្នុងម៉ាស៊ីន មិនដែលរក្សាទុក ឬផ្ទុកឡើងទេ

## ចាប់ផ្តើមរហ័ស

Windows: ទាញយក `WindowPin.exe` ឬកញ្ចប់ដំឡើងពី [Releases](https://github.com/ZTOLH/WindowPin/releases) ហើយដំណើរការ។
Linux x86-64 / X11 (ត្រូវការ GTK 3.24, XComposite, WM ដែលមាន EWMH compositing):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`។
ចុច `Esc` ពីរដងក្នុងរយៈពេល 0,6 s ដើម្បីដោះភ្ជាប់ ហើយត្រឡប់ទៅអ្នកជ្រើសវិញ។ លើ Windows ចុចកណ្ដុរស្ដាំលើរូបភាពក្នុងថាសដើម្បីចេញ។

## តម្រូវការប្រព័ន្ធ

Windows 10/11 ជាមួយ .NET Framework 4.x; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH និងពុម្ពអក្សរ CJK។

## កំណត់ចំណាំ

- ឯកសារប្រតិបត្តិ និងកញ្ចប់ដំឡើងរបស់ Windows មិនបានចុះហត្ថលេខាទេ។ សូមពិនិត្យ SHA-256។ គ្មានធាតុចាប់ផ្ដើម ឬសេវាកម្មផ្ទៃខាងក្រោយត្រូវបន្ថែមទេ។
- Linux គាំទ្រតែវគ្គ X11 ប៉ុណ្ណោះ។ មិនអាចគ្រប់គ្រងបង្អួច Wayland ដើមបានទេ។

## អាជ្ញាប័ណ្ណ និងការទទួលស្គាល់

សូមមើលកំណត់ចំណាំក្នុងឃ្លាំង; ស្គ្រីបបង្កើត និងសាកល្បង: `build-windows.ps1`, `build-linux.sh`។

---

សម្រាប់ព័ត៌មានលម្អិត រូបភាពអេក្រង់ និងកំណត់ចំណាំបច្ចេកទេស សូមមើល [ឯកសារភាសាចិនពេញលេញ](README.md)


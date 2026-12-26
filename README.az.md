[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · **Azərbaycan** · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Pəncərəni həmişə üstə saxlayan alət

Nömrə və ya başlığa görə pəncərə seçib Enter basın ki, üstə qalsın. Çərçivəsiz tam ekran və 0,6 s ərzində iki dəfə Esc ilə bərpa daxildir. Windows və Linux X11 üçün mövcuddur.

## Əsas Xüsusiyyətlər

- İndeks, başlıq və ya tətbiq adına görə seçim; Ctrl+F axtarış, F5 yeniləmə, ↑/↓ naviqasiya, canlı önizləmə
- Üstə bərkitmək və ya hədəf monitor üzərində çərçivəsiz tam ekrana keçmək; üstə olma vəziyyəti hər 200 ms qorunur
- Windows 2.1 önizləməsi panelə gizlətmə, panelden bərpa, kiçiltmə və arxaya göndərmə əlavə edir
- Köməkçi pəncərələri göstərmək və ya gizlətmək olar; pəncərə başlıqları və önizləmələr yerlidir, heç vaxt saxlanılmır və yüklənmir

## Sürətli Başlanğıc

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) səhifəsindən `WindowPin.exe` və ya quraşdırıcını yükləyib işə salın.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH kompozisiyalı WM tələb olunur):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Bərkitməni açıb seçiciyə qayıtmaq üçün 0,6 s ərzində `Esc` düyməsini iki dəfə basın; Windows-da çıxmaq üçün panel ikonasına sağ klikləyin.

## Sistem Tələbləri

.NET Framework 4.x olan Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH və CJK şriftləri.

## Qeydlər

- Windows binar faylları və quraşdırıcı imzalanmamışdır; SHA-256 yoxlayın. Avtobaşlatma qeydi və ya fon xidməti əlavə edilmir.
- Linux yalnız X11 sessiyalarını dəstəkləyir; yerli Wayland pəncərələrinə nəzarət edilə bilməz.

## Lisenziya və Kreditlər

Repozitori qeydlərinə baxın; qurma skriptləri və testlər: `build-windows.ps1`, `build-linux.sh`.

---

Bütün detallar, ekran görüntüləri və texniki qeydlər üçün baxın [Tam Çin sənədləri](README.md)


[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

Bütün detallar, ekran görüntüləri və texniki qeydlər üçün baxın [Tam Çin sənədləri](../../../README.md)


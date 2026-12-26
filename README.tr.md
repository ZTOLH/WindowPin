[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · **Türkçe** · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — Pencereyi Her Zaman Üstte Tutma Aracı

Numara veya başlıkla bir pencere seçip Enter'a basın; pencere her zaman üstte kalsın. Çerçevesiz tam ekran içerir ve 0,6 s içinde iki kez Esc'ye basarak önceki pencereye dönersiniz. Windows ve Linux X11 için kullanılabilir.

## Ana Özellikler

- Dizin, başlık veya uygulama adıyla seçim; Ctrl+F arama, F5 yenileme, ↑/↓ gezinme, canlı önizleme
- Üste sabitle veya hedef monitörü kaplayan çerçevesiz tam ekran; her 200 ms'de en üstte kalmayı korur
- Windows 2.1 önizlemesine tepsiz gizleme, tepsiaden geri getirme, küçültme ve en alta gönderme eklendi
- Yardımcı pencereleri gösterme/gizleme seçeneği; pencere başlıkları ve önizlemeler yalnızca yerel kalır, asla kaydedilmez veya yüklenmez

## Hızlı Başlangıç

Windows: [Releases](https://github.com/ZTOLH/WindowPin/releases) sayfasından `WindowPin.exe` veya kurulum dosyasını indirip çalıştırın.
Linux x86-64 / X11 (GTK 3.24, XComposite, EWMH destekli pencere yöneticisi gerekir):
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu: `sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`.
Sabitlemeyi kaldırıp seçiciye dönmek için 0,6 s içinde `Esc` tuşuna iki kez basın; Windows'ta tepsi simgesine sağ tıklayıp çıkın.

## Sistem Gereksinimleri

.NET Framework 4.x ile Windows 10/11; Linux x86-64, glibc 2.34+, GTK 3.24, X11/XComposite/EWMH ve CJK yazı tipleri.

## Notlar

- Windows ikili dosyası ve kurulum dosyası imzasızdır; SHA-256 doğrulayın. Başlangıç kaydı veya arka plan hizmeti eklenmez.
- Linux yalnızca X11 oturumlarını destekler; yerel Wayland pencereleri kontrol edilemez.

---

Tüm ayrıntılar, ekran görüntüleri ve teknik notlar için bkz. [Tam Çince Belgeler](README.md)


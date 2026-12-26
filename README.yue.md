[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · **粵語** · [吳語](README.wuu.md) · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — 視窗恆置頂工具

用編號或者標題揀視窗，撳 Enter 就將佢釘喺最上面。包埋無邊框全螢幕，0.6 s 內撳兩次 Esc 可以返去原本個視窗。Windows 同 Linux X11 都用得。

## 主要特色

- 按編號、標題或者程式名揀；Ctrl+F 搜尋、F5 更新、↑/↓ 選 navigation、即時預覽
- 置頂或者切去蓋住目標顯示器嘅無邊框全螢幕；每 200 ms 維持置頂
- Windows 2.1 預覽加入收去工作列托盤、由托盤還原、縮細同送到最底
- 可以揀顯示／隱藏輔助視窗；視窗標題同預覽只留喺本機，唔會儲存或者上載

## 快速開始

Windows：去 [Releases](https://github.com/ZTOLH/WindowPin/releases) 下載 `WindowPin.exe` 或安裝檔然後執行。
Linux x86-64 / X11（需要 GTK 3.24、XComposite、支援 EWMH 嘅視窗管理器）：
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu：`sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`。
0.6 s 內撳兩次 `Esc` 就解除置頂返去揀視窗；Windows 可以喺托盤圖示撳右鍵退出。

## 系統要求

.NET Framework 4.x 嘅 Windows 10/11；Linux x86-64、glibc 2.34+、GTK 3.24、X11/XComposite/EWMH 同 CJK 字型。

## 注意事項

- Windows 執行檔同安裝檔無數碼簽章，請核對 SHA-256。唔會加開機啟動或者背景服務。
- Linux 只支援 X11 工作階段，原生 Wayland 視窗控制唔到。

---

更多詳情、截圖同技術說明，請睇 [完整中文文件](README.md)


[简体中文](README.md) · [English](README.en.md) · [한국어](README.ko.md) · [日本語](README.ja.md) · [Русский](README.ru.md) · [Español](README.es.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [हिन्दी](README.hi.md) · [বাংলা](README.bn.md) · [Bahasa Indonesia](README.id.md) · [اردو](README.ur.md) · [Nigerian Pidgin](README.pcm.md) · [مصرى](README.ar.md) · [मराठी](README.mr.md) · [Tiếng Việt](README.vi.md) · [తెలుగు](README.te.md) · [Kiswahili](README.sw.md) · [Hausa](README.ha.md) · [Türkçe](README.tr.md) · [لہندا پنجابی](README.pa.md) · [தமிழ்](README.ta.md) · [粵語](README.yue.md) · **吳語** · [فارسی (ایران)](README.fa.md) · [ไทย](README.th.md) · [ગુજરાતી](README.gu.md) · [ಕನ್ನಡ](README.kn.md) · [Nederlands](README.nl.md) · [Polski](README.pl.md) · [Українська](README.uk.md) · [Čeština](README.cs.md) · [Svenska](README.sv.md) · [Dansk](README.da.md) · [Suomi](README.fi.md) · [Norsk bokmål](README.nb.md) · [Ελληνικά](README.el.md) · [עברית](README.he.md) · [Română](README.ro.md) · [Magyar](README.hu.md) · [Български](README.bg.md) · [Bahasa Melayu](README.ms.md) · [Filipino](README.tl.md) · [မြန်မာဘာသာ](README.my.md) · [ភាសាខ្មែរ](README.km.md) · [नेपाली](README.ne.md) · [മലയാളം](README.ml.md) · [Azərbaycan](README.az.md) · [Oʻzbekcha](README.uz.md) · [繁體中文](README.zh-TW.md)

# WindowPin — 窗口一直摆勒最上头个工具

用编号或者标题选窗口，揿 Enter 就拨伊钉勒最上头。还有无边框全屏，0.6 秒里向揿两记 Esc 可以转回原来个窗口。Windows 搭 Linux X11 都好用。

## 主要特點

- 按编号、标题或者应用名字选；Ctrl+F 寻、F5 刷新、↑/↓ 移、即时预览
- 钉勒上头或者切到盖牢目标显示器个无边框全屏；每 200 ms 维持置顶
- Windows 2.1 预览加仔收进托盘、从托盘恢复、缩小搭送到底
- 可以选显示／藏起辅助窗口；窗口标题搭预览只勒本地，勿会得存起来或者传上去

## 快點開始

Windows：到 [Releases](https://github.com/ZTOLH/WindowPin/releases) 下 `WindowPin.exe` 或者安装包来运行。
Linux x86-64 / X11（要 GTK 3.24、XComposite、支持 EWMH 个窗口管理器）：
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu：`sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`。
0.6 秒里向揿两记 `Esc` 就取消置顶转回选窗口；Windows 勒托盘图标上揿右键退出。

## 系統要求

带 .NET Framework 4.x 个 Windows 10/11；Linux x86-64、glibc 2.34+、GTK 3.24、X11/XComposite/EWMH 搭 CJK 字体。

## 當心點

- Windows 程序搭安装包呒数字签名，请核一核 SHA-256。勿会加开机启动或者后台服务。
- Linux 只支持 X11 会话；原生 Wayland 窗口管勿了。

---

再詳細點、截圖搭技術說明，請看 [完整個中文文檔](README.md)


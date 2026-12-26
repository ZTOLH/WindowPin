[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

再詳細點、截圖搭技術說明，請看 [完整個中文文檔](../../../README.md)


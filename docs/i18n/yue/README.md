[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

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

更多詳情、截圖同技術說明，請睇 [完整中文文件](../../../README.md)


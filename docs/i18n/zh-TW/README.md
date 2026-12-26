[简体中文](../../../README.md) · [English](../en/README.md) · [한국어](../ko/README.md) · [日本語](../ja/README.md) · [Русский](../ru/README.md) · [Español](../es/README.md) · [Français](../fr/README.md) · [Deutsch](../de/README.md) · [Português](../pt/README.md) · [Italiano](../it/README.md) · [全部 149 种语言 →](../LANGUAGES.md)

# WindowPin · 視窗置頂

輸入視窗編號或按標題篩選，按 Enter 將目標視窗置頂；支援無邊框全屏，0.6 秒內連按兩次 Esc 還原並重新開啟選窗介面。提供 Windows 與 Linux X11 版本。

## 核心功能

- 按編號、標題或應用名選擇視窗，Ctrl+F 搜尋，F5 重新列舉，↑/↓ 切換，右側實時預覽
- 僅置頂或開啟無邊框全屏（覆蓋該視窗所在顯示器），每 200 ms 維持置頂
- Windows 2.1 預覽版支援收起到托盤、恢復視窗、最小化與視窗置底
- 可顯示/收起輔助視窗；視窗標題與預覽僅本地使用，不儲存不上傳

## 快速開始

Windows：從 [Releases](https://github.com/ZTOLH/WindowPin/releases) 下載 `WindowPin.exe` 或安裝版，雙擊執行。
Linux x86-64 / X11（需 GTK 3.24、XComposite 及支援 EWMH 的視窗管理器）：
```sh
chmod +x ./windowpin && ./windowpin
```
Debian / Ubuntu：`sudo apt install ./windowpin_2.0.0~rc2_amd64.deb && windowpin`。
連按兩次 `Esc`（0.6 秒內）解除置頂並返回選窗列表；Windows 版請右鍵托盤圖示選「退出」。

## 系統需求

Windows 10/11 需 .NET Framework 4.x；Linux 需 x86-64、glibc 2.34+、GTK 3.24、X11/XComposite/EWMH 與中文字型。

## 注意事項

- Windows 安裝器與程式未做程式碼簽名，請核對 SHA-256；不會新增開機自啟或後臺服務。
- Linux 版僅支援 X11 會話；Wayland 下無法控制原生 Wayland 視窗。

## 授權與致謝

見倉庫內宣告；Windows/Linux 構建指令碼與測試見 `build-windows.ps1`、`build-linux.sh`。

---

更多細節、螢幕截圖與完整說明請見 [完整簡體中文文件](../../../README.md)


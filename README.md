# WindowPin · 窗口置顶

输入窗口编号，按 `Enter` 让它保持在最上层。打开「无边框全屏」即可覆盖该窗口所在的整个显示器；关闭后只置顶，不改变尺寸。**在 0.6 秒内连按两次 `Esc` 还原目标，并重新打开选窗界面。**

![Windows 版界面，使用演示窗口](assets/preview-windows.png)

## 选择版本

| 系统 | 便携版 | 安装版 |
| --- | --- | --- |
| Windows 10 / 11 | `WindowPin.exe`，双击运行 | `WindowPin-Setup.exe`，仅为当前用户安装 |
| Linux x86-64 / X11 | `windowpin`，原生 ELF 单文件 | `windowpin_2.0.0~rc2_amd64.deb`，适用于兼容的 Debian / Ubuntu 桌面 |

### Windows

- 使用 .NET Framework 4.x 和 Windows 桌面 API。程序不依赖 BAT、PowerShell 或额外的 .NET SDK。便携版不创建安装注册表项或快捷方式。
- 安装器写入 `%LOCALAPPDATA%\Programs\WindowPin`，创建桌面、开始菜单快捷方式，在 `HKCU\Software\ZTOLH\WindowPin` 和 `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZTOLH.WindowPin` 登记版本和卸载信息。不会添加开机启动项或后台服务。卸载前先退出程序，再从 Windows「设置 → 应用」卸载。
- Windows 安装器和程序均未做代码签名。请核对交付的 SHA-256；本候选版本不包含自动更新功能。

### Linux

![Linux X11 桌面截图，使用演示窗口](assets/preview-linux.png)

本次二进制面向 x86-64、glibc 2.34+，需要 GTK 3.24、GLib、GdkPixbuf、Cairo、X11、XComposite 和支持 EWMH 的窗口管理器。需有中文字体。便携文件包含图标与样式，但使用系统图形库。在 Linux 文件系统上执行：

```sh
chmod +x ./windowpin
./windowpin
```

Debian / Ubuntu 也可在安装包所在目录执行：

```sh
sudo apt install ./windowpin_2.0.0~rc2_amd64.deb
windowpin
```

安装后从应用菜单的「WindowPin 窗口置顶」启动。使用 `sudo apt remove windowpin` 卸载。Linux 使用软件包数据库与 `.desktop` 应用菜单入口，不写 Windows 注册表。不要以 root 身份启动图形程序。

**会话限制：** 本版支持 X11。使用 `echo "$XDG_SESSION_TYPE"` 查看会话类型。Wayland 下仅尝试列出 XWayland 应用，不控制原生 Wayland 窗口；在 XWayland 中，置顶和全局 Esc 可能受桌面环境限制。可用 `Alt` + `Tab` 切回 WindowPin，点击「解除置顶并返回」。需要完整功能时请选择 X11 会话。

## 显示或收起辅助窗口

默认收起不参与常规选窗的覆盖层、工具窗和部分不可见的辅助窗口，普通最小化应用仍然保留。左下角显示收起的数量。点击右上角「显示隐藏窗口」将辅助项追加到列表末尾，再点「收起隐藏窗口」即可恢复。切换时保留搜索内容和普通窗口的编号。`F5` 会重新获取窗口并编号。

该按钮仅影响选窗列表，不会强制显示其他程序真正隐藏的系统窗口，也不修改第三方应用的可见性。若某个浮动工具被误收起，可展开或搜索。隐身覆盖层本身可能不显示可视内容。

## 使用与还原

1. 打开目标窗口后启动 WindowPin。输入 `1`、`01` 等编号，或按标题、应用名过滤。`Ctrl` + `F` 聚焦搜索，`↑` / `↓` 在结果间切换。`F5` 重新枚举窗口和编号。
2. 根据右侧预览确认目标，选择全屏或仅置顶，按 `Enter` 或双击列表项。工具将最小化，每 200 毫秒检查并维持置顶。移动鼠标只改变行高亮，不切换预览。
3. 连按两次 `Esc`，或从任务栏切回工具使用「解除置顶并返回」。工具会还原本次更改并弹出列表，保留全屏开关和隐藏窗口开关，清空搜索框，优先选中刚才的目标。目标窗口关闭也会回到列表。
4. 在列表中双按 `Esc` 不会退出。要退出程序，请点击右上角的关闭按钮或按 `Alt` + `F4` 关闭 WindowPin。请勿强制结束进程，否则可能来不及还原。

全屏改变外层窗口，不会移除应用内部工具栏或视频自身的黑边。最小化、受保护的内容或缺少合成能力时，预览可能不可用。固定尺寸、独占全屏、权限更高的窗口或拒绝请求的窗口管理器可能无法调整。Linux 预览在选择时获取，不持续录屏。

窗口标题和预览仅在本地使用，不保存、不上传。快捷键逻辑只判断 `Esc` 的按下与松开，不记录文本，不阻止前台应用响应 `Esc`。

## 从源码构建

**Windows：** 使用 .NET Framework 自带的 C# 编译器及 NSIS 3.11。安装器源码为 `packaging/windows.nsi`。在项目根目录运行：

```powershell
.\build-windows.ps1 -MakeNSIS 'C:\Program Files (x86)\NSIS\makensis.exe' -Test
.\tests\Setup-Test.ps1 -MakeNSIS 'C:\Program Files (x86)\NSIS\makensis.exe'
```

只需单文件 EXE 时，可执行 `.\build-windows.ps1 -SkipSetup`。`-Test` 在独立桌面启动合成窗口，测试前请退出已有实例。安装测试使用独立的临时注册表键和项目内的快捷方式。构建产物位于 `build/windows/`。

**Linux：** 在 Debian 12 安装 `build-essential pkg-config libgtk-3-dev libx11-dev libxcomposite-dev libglib2.0-bin dpkg-dev`。执行 `sh build-linux.sh`，或 `sh build-linux.sh --portable` 只生成单文件。产物位于 `build/linux/`。使用独立 Xvfb + Openbox 桌面进行交互测试时，另需 `xdotool wmctrl x11-utils`；仅在该隔离显示器中运行 `WINDOWPIN_TEST_XVFB=1 sh tests/linux-x11.sh`，不要在日常桌面运行模拟按键测试。

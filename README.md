**简体中文** · [English](docs/i18n/en/README.md) · [한국어](docs/i18n/ko/README.md) · [日本語](docs/i18n/ja/README.md) · [Русский](docs/i18n/ru/README.md) · [Español](docs/i18n/es/README.md) · [Français](docs/i18n/fr/README.md) · [Deutsch](docs/i18n/de/README.md) · [Português](docs/i18n/pt/README.md) · [Italiano](docs/i18n/it/README.md) · [全部 149 种语言 →](docs/i18n/LANGUAGES.md)

# WindowPin · 窗口置顶

输入窗口编号，按 `Enter` 让它保持在最上层。打开「无边框全屏」即可覆盖该窗口所在的整个显示器；关闭后只置顶，不改变尺寸。**在 0.6 秒内连按两次 `Esc` 还原目标，并重新打开选窗界面。**

![Windows 版界面，使用演示窗口](assets/preview-windows.png)

许可证：[MIT](LICENSE)。

## 下载与版本

- **[2.1.0 正式版](https://github.com/ZTOLH/WindowPin/releases/tag/v2.1.0)**（Windows / Linux X11）：Windows 支持已登记应用关闭到托盘，优先恢复原窗口，原进程退出后可手动重新启动；管理面板改为支持高 DPI 的圆角界面。Linux 延续 X11 置顶、全屏和自动刷新。

- **[2.1.0 Preview 12](https://github.com/ZTOLH/WindowPin/releases/tag/v2.1.0-preview.12)**（Windows / Linux X11）：窗口列表每 5 秒自动刷新，保留搜索、编号和选中的窗口；列表没有变化则不重绘。可按 `F5` 立即刷新，置顶中或主窗口收起时暂停自动刷新。
- **Preview 11**：WindowPin 托盘图标空闲时为蓝色，正在置顶或确实还有第三方应用窗口收在托盘时变红（第三方收起仅 Windows）。WindowPin 自己收进托盘不变色。安装器、程序和主窗口保持蓝色。Windows 的应用托盘图标左键直接恢复窗口，右键在通知区域旁打开独立管理小窗。
- GitHub 上的早期构建：[v2.1.0-preview.6（仅 Windows）](https://github.com/ZTOLH/WindowPin/releases/tag/v2.1.0-preview.6)、[v2.0.0（Windows / Linux）](https://github.com/ZTOLH/WindowPin/releases/tag/v2.0.0)。

| 系统 | 便携版 | 安装版 |
| --- | --- | --- |
| Windows 10 / 11 | `WindowPin-2.1.0-Windows-Portable.zip`，解压后运行 `WindowPin.exe` | `WindowPin-Setup.exe`，仅为当前用户安装 |
| Linux x86-64 / X11 | `windowpin`，原生 ELF 单文件 | `windowpin_2.1.0_amd64.deb`，适用于兼容的 Debian / Ubuntu 桌面 |

### Windows

- 使用 .NET Framework 4.x 和 Windows 桌面 API。程序不依赖 BAT、PowerShell 或额外的 .NET SDK。请完整解压便携版，保留 EXE 与配套 DLL 在同一目录。便携版不创建安装注册表项或快捷方式。
- 安装器写入 `%LOCALAPPDATA%\Programs\WindowPin`，创建桌面、开始菜单快捷方式，在 `HKCU\Software\ZTOLH\WindowPin` 和 `HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\ZTOLH.WindowPin` 登记版本和卸载信息。不会添加开机启动项或后台服务。卸载前先退出程序，再从 Windows「设置 → 应用」卸载。
- Windows 安装器和程序均未做代码签名。可用发布页的 `SHA256SUMS.txt` 核对下载文件；本版本不包含自动更新功能。

### Linux

![Linux X11 桌面截图，使用演示窗口](assets/preview-linux.png)

本次二进制面向 x86-64、glibc 2.34+，需要 GTK 3.24、GLib、GdkPixbuf、Cairo、X11、XComposite 和支持 EWMH 的窗口管理器。需有中文字体。便携文件包含图标与样式，但使用系统图形库。在 Linux 文件系统上执行：

```sh
chmod +x ./windowpin
./windowpin
```

Debian / Ubuntu 也可在安装包所在目录执行：

```sh
sudo apt install ./windowpin_2.1.0_amd64.deb
windowpin
```

安装后从应用菜单的「WindowPin 窗口置顶」启动。使用 `sudo apt remove windowpin` 卸载。Linux 使用软件包数据库与 `.desktop` 应用菜单入口，不写 Windows 注册表。不要以 root 身份启动图形程序。

**会话限制：** 本版支持 X11。使用 `echo "$XDG_SESSION_TYPE"` 查看会话类型。Wayland 下仅尝试列出 XWayland 应用，不控制原生 Wayland 窗口；在 XWayland 中，置顶和全局 Esc 可能受桌面环境限制。可用 `Alt` + `Tab` 切回 WindowPin，点击「解除置顶并返回」。需要完整功能时请选择 X11 会话。

## 显示或收起辅助窗口

默认收起不参与常规选窗的覆盖层、工具窗和部分不可见的辅助窗口，普通最小化应用仍然保留。左下角显示收起的数量。点击右上角「显示隐藏窗口」将辅助项追加到列表末尾，再点「收起隐藏窗口」即可恢复。切换时保留搜索内容和普通窗口的编号。`F5` 会重新获取窗口并编号。

该按钮仅影响选窗列表，不会强制显示其他程序真正隐藏的系统窗口，也不修改第三方应用的可见性。若某个浮动工具被误收起，可展开或搜索。隐身覆盖层本身可能不显示可视内容。

## 后台操作（Windows 2.1 预览）

在选窗界面选中一个窗口，点击右侧的「更多操作」：

- **收起应用到托盘**：收起所选窗口及同一进程的其他普通窗口，不结束应用。工具窗、无响应窗口及其他进程不参与。通知区域优先显示所选窗口的原图标；取不到时，显示蓝色的「隐藏窗口」占位图标。左键单击应用图标或蓝色占位图标优先恢复原窗口，并保留托盘图标。右键才在点击位置旁打开该应用独立的管理小窗。主按钮和左键单击图标效果相同；点「移除托盘图标」会先恢复窗口再移除当前图标，不结束目标应用或 WindowPin。关闭小窗本身不改变托盘状态。图标可能在 `^` 折叠菜单里；如果想让它常显，可以从折叠菜单拖到通知区域。悬停提示会显示应用名。
- **恢复全部托盘窗口**：如果找不到通知区域图标，从「更多操作」恢复。恢复后会重新列出窗口。
- **最小化窗口 / 窗口置底**：只操作选中的窗口，不创建托盘图标。置底仅调整当次叠放顺序，不会持续锁在底层。

主窗口的 ×（或 `Alt` + `F4`）只把 WindowPin 收到托盘。左键点击 WindowPin 的托盘图钉可以重新打开主界面。右键托盘图钉并选择「退出 WindowPin」（或通过主界面的「更多操作 → 退出」）才会关闭程序。退出会先尝试恢复所收起的窗口，但不会结束目标应用。若尚未恢复，界面会提示等待或重试，不会立即退出。请不要从任务管理器强制结束 WindowPin；异常终止可能让窗口继续隐藏。权限更高或拒绝调整的应用也可能无法操作。

**关闭到托盘（Windows）：** 应用无需自带托盘功能，但至少要通过 WindowPin 的「更多操作 → 收起应用到托盘」登记一次。登记后，支持的窗口点 × 或收到 Windows 标准关闭命令时只会隐藏；左键点通知区域里的应用图标，恢复原窗口和原进程。未登记的应用不受影响；「移除托盘图标」或退出 WindowPin 会解除拦截。

这项功能不拦截应用内部的退出命令或任务管理器强制结束；不同位数、权限更高的应用，以及不使用系统关闭按钮或标准关闭命令的自绘窗口可能不受支持。如果无法确认保护已安装，WindowPin 会拒绝登记并保持窗口可见。若原进程确实退出且原可执行文件仍可用，左键点 WindowPin 创建的应用托盘图标，或点击右键面板中的红色「重新启动应用」按钮，才会启动新实例。等待新窗口时不会重复启动；重启不恢复原窗口状态，也不重放原启动参数。「恢复全部托盘窗口」只恢复窗口，不启动应用。

**T3 Code (Beta)：** 如果 T3 Code 用内部退出流程关闭了进程，WindowPin 无法将已退出的原进程保活。可额外启用 T3 Code 自带的「在托盘中继续运行」，或在退出后使用 WindowPin 应用托盘图标手动重新启动。

再次启动 WindowPin（例如点击它固定在任务栏的图标）会唤回原来的窗口，不会打开第二份，也不会移除托盘图标。对于其他应用，任务栏快捷方式由应用自己处理；如果它自行恢复了被收起的原窗口，WindowPin 的托盘图标仍会保留。若该快捷方式没有恢复原窗口，可以左键单击托盘里的应用图标，直接恢复。

以上第三方窗口操作仅用于 Windows。Linux 版能把 WindowPin 自己收起到托盘，但不会为第三方应用创建托盘图标。双按 Esc 仍用于解除置顶并返回，不用于恢复托盘窗口。

## 使用与还原

1. 打开目标窗口后启动 WindowPin。输入 `1`、`01` 等编号，或按标题、应用名过滤。`Ctrl` + `F` 聚焦搜索，`↑` / `↓` 在结果间切换。`F5` 重新枚举窗口和编号。
2. 根据右侧预览确认目标，选择全屏或仅置顶，按 `Enter` 或双击列表项。工具将最小化，每 200 毫秒检查并维持置顶。移动鼠标只改变行高亮，不切换预览。
3. 连按两次 `Esc`，或从任务栏切回工具使用「解除置顶并返回」。工具会还原本次更改并弹出列表，保留全屏开关和隐藏窗口开关，清空搜索框，优先选中刚才的目标。目标窗口关闭也会回到列表。
4. 在列表中双按 `Esc` 不会退出。点右上角 × 不会退出：Windows 收到通知区域，Linux X11 有 XEmbed 托盘时也会收起，没有托盘时最小化。点击托盘图标或再次启动可唤回；彻底退出请用托盘右键菜单中的「退出」，或使用窗口里的「退出」（Windows 位于「更多操作」）。请勿强制结束进程，否则可能来不及还原。

全屏改变外层窗口，不会移除应用内部工具栏或视频自身的黑边。最小化、受保护的内容或缺少合成能力时，预览可能不可用。固定尺寸、独占全屏、权限更高的窗口或拒绝请求的窗口管理器可能无法调整。Linux 预览在选择时获取，不持续录屏。

窗口标题和预览仅在本地使用，不保存、不上传。快捷键逻辑只判断 `Esc` 的按下与松开，不记录文本，不阻止前台应用响应 `Esc`。

## 从源码构建

**Windows：** 使用 .NET Framework 自带的 C# 编译器、Visual Studio C++ Build Tools（x86/x64）、Windows 10 或 11 SDK，以及 NSIS 3.11。安装器源码为 `packaging/windows.nsi`。在项目根目录运行：

```powershell
.\build-windows.ps1 -MakeNSIS 'C:\Program Files (x86)\NSIS\makensis.exe' -Test
.\tests\Setup-Test.ps1 -MakeNSIS 'C:\Program Files (x86)\NSIS\makensis.exe'
```

只构建便携版时，可执行 `.\build-windows.ps1 -SkipSetup`。便携版须将 `WindowPin.exe`、`WindowPin-Close-x64.dll` 和 `WindowPin-Close-x86.dll` 放在同一目录。`-Test` 在独立桌面使用专用测试进程启动合成窗口，不会关闭正在运行的 WindowPin。安装测试使用独立的临时注册表键和项目内的快捷方式。构建产物位于 `build/windows/`。

**Linux：** 在 Debian 12 安装 `build-essential pkg-config libgtk-3-dev libx11-dev libxcomposite-dev libglib2.0-bin dpkg-dev`。执行 `sh build-linux.sh`，或 `sh build-linux.sh --portable` 只生成单文件。产物位于 `build/linux/`。使用独立 Xvfb + Openbox 桌面进行交互测试（含模拟 XEmbed 托盘）时，另需 `xdotool wmctrl x11-utils`；仅在该隔离显示器中运行 `WINDOWPIN_TEST_XVFB=1 sh tests/linux-x11.sh`，不要在日常桌面运行模拟按键测试。

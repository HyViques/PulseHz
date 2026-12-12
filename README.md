# PulseHz

Windows 刷新率助手 · Per-monitor refresh rate switching for selected Windows apps

**1.3.0 预览版** · [下载与版本说明](https://github.com/HyViques/PulseHz/releases/tag/v1.3.0-preview.2)

在双屏电脑上运行指定程序时，可以让主屏保持 144 Hz，副屏临时降至 60 Hz。最后一个指定程序退出后，PulseHz 会恢复原来的刷新率。

![PulseHz monitor layout and refresh rates](screenshot.png)

## 使用

1. 在「指定程序列表」中选择正在运行的程序，或浏览本地 EXE 文件。
2. 对照显示器方位图，为每块屏幕选择目标刷新率或「保持原样」。
3. 打开「自动调节」。关闭窗口后，程序会在系统托盘继续运行。右键托盘图标可恢复刷新率并退出。

支持简体中文、繁體中文和 English。PulseHz 按完整路径识别指定程序，最后一个指定程序退出约 4 秒后恢复刷新率。切换显示模式时，部分显示器可能短暂黑屏。

## 安装状态

面向 Windows 11 24H2 或更高版本的 x64 系统。主程序和 PowerToys 命令面板扩展打包在同一个 MSIX 中。扩展可以显示各屏幕刷新率并打开主程序。

当前 MSIX 是供开发者检查和签名的未签名构建。普通 Windows 环境需要受信任的签名才能安装。商店签名版待发布。

## English

Choose an application executable and set a lower refresh rate for each display you want to adjust. Enable **Auto switch**. PulseHz runs in the tray and restores the original rates when the last selected app exits. Display mode changes may briefly blank a screen.

The x64 preview targets Windows 11 24H2 or later. It includes the PowerToys Command Palette extension. **The preview MSIX is unsigned and requires trusted signing before normal installation.**

## Build

Use Windows x64, PowerShell, the .NET 10 SDK and the Windows SDK. From the repository root, run the following with MakeAppx on PATH, or pass its full path using the -MakeAppx parameter.

    .\Build.ps1

The script publishes both projects with the x64 runtime and produces PulseHz.msix. For Store submission, replace the development identity in Assets/AppxManifest.xml with the values assigned by Partner Center before building.


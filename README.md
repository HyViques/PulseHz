# PulseHz

· Per-monitor refresh rate switching for selected Windows apps

Choose an application executable and set a lower refresh rate for each display you want to adjust. Enable **Auto switch**. PulseHz runs in the tray and restores the original rates when the last selected app exits. Display mode changes may briefly blank a screen.

The x64 preview targets Windows 11 24H2 or later. It includes the PowerToys Command Palette extension. **The preview MSIX is unsigned and requires trusted signing before normal installation.**

## Settings and recovery

[Download PulseHz 1.4.0](https://github.com/HyViques/PulseHz/releases/tag/v1.4.0). The EXE installs the desktop app. The combined MSIX includes the PowerToys Command Palette extension.

Use **Export** to save selected executable paths, display rates, language and automatic switching to a .pulsehz file. Paths can include your username. **Import** validates the file and asks before replacing settings. Sign-in startup is device-specific.

PulseHz reads existing settings.txt files. If the file is missing or damaged, it tries settings.txt.bak and then settings.txt.previous. To undo an import, copy settings.txt.before-import to a .pulsehz file and import it.

## Build

Use Windows x64, PowerShell, the .NET 10 SDK and the Windows SDK. From the repository root, run the following with MakeAppx on PATH, or pass its full path using the -MakeAppx parameter.

    .\Build.ps1

The script publishes both projects with the x64 runtime and produces PulseHz.msix. For Store submission, replace the development identity in Assets/AppxManifest.xml with the values assigned by Partner Center before building.


![PulseHz monitor layout and refresh rates](screenshot.png)

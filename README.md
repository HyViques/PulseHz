# PulseHz

**Per-monitor refresh rate switching for selected Windows applications.**

PulseHz automatically adjusts the refresh rates of your displays while selected applications are running, then restores the original refresh rates when those applications close.

## Download

<p align="center">
  <a href="https://apps.microsoft.com/detail/9pp1gqz1hfml?hl=zh-CN&gl=US">
    <strong>Get PulseHz from Microsoft Store</strong>
  </a>
</p>

The Microsoft Store is the recommended way to install PulseHz.

[GitHub Releases](https://github.com/HyViques/PulseHz/releases) · [Report an Issue](https://github.com/HyViques/PulseHz/issues)

## Features

- **Per-monitor refresh rate control** — Configure refresh rates independently for each display.
- **Application-based switching** — Choose which applications trigger automatic refresh rate changes.
- **Automatic restoration** — Restore the original display refresh rates when the last selected application exits.
- **System tray integration** — Keep PulseHz running quietly in the background.
- **PowerToys Command Palette integration** — Access PulseHz through the PowerToys Command Palette.
- **Settings import and export** — Back up and transfer your configuration using `.pulsehz` files.
- **Automatic settings recovery** — Recover configuration from backup files if the primary settings file is missing or damaged.

## How It Works

1. Add the application executables you want PulseHz to monitor.
2. Set the target refresh rate for each display you want to adjust.
3. Enable **Auto switch**.
4. PulseHz monitors the selected applications and applies your configured display refresh rates.
5. When the last selected application exits, PulseHz restores the original refresh rates.

**Note:** Changing a display mode may briefly cause the screen to go black.

## System Requirements

- Windows 11, version 24H2 or later.
- x64 architecture.

## Settings and Recovery

PulseHz can export and import application selections, display refresh rates, language preferences, and automatic switching settings.

- Export your configuration to a `.pulsehz` file.
- Import a configuration after validation and confirmation before existing settings are replaced.
- Recover settings from backup files if the primary configuration is missing or damaged.

Sign-in startup settings are specific to each device.

## Building from Source

### Requirements

- Windows x64
- PowerShell
- .NET 10 SDK
- Windows SDK

### Build

Run the following command from the repository root:

```powershell
.\Build.ps1
```

Make sure `MakeAppx` is available on `PATH`, or specify its location using the `-MakeAppx` parameter.

The script publishes both projects for x64 and produces the MSIX package.

For Microsoft Store packaging, configure the application identity in `Assets/AppxManifest.xml` using the values assigned by Partner Center.

## Screenshot

![PulseHz monitor layout and refresh rates](screenshot.png)

---

**PulseHz** · Built by [HyViques](https://github.com/HyViques)

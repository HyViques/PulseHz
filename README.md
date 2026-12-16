# PulseHz

**Per-monitor refresh rate switching for selected Windows applications.**

PulseHz automatically adjusts the refresh rates of your displays when selected applications are running, and restores their original refresh rates when those applications close.

## Download

**[Get PulseHz from Microsoft Store](MICROSOFT_STORE_URL)**

The Microsoft Store is the recommended way to install PulseHz and receive official app updates.

[GitHub Releases](https://github.com/HyViques/PulseHz/releases) · [Report an Issue](https://github.com/HyViques/PulseHz/issues)

## Features

- **Per-monitor refresh rate control** — Configure refresh rates independently for each display.
- **Application-based switching** — Select the applications that trigger automatic refresh rate changes.
- **Automatic restoration** — Restore original display refresh rates when the last selected application exits.
- **System tray integration** — Run quietly in the background.
- **PowerToys Command Palette integration** — Access PulseHz through Command Palette.
- **Settings import and export** — Back up and transfer your configuration using `.pulsehz` files.
- **Automatic settings recovery** — Recover configuration from backup files if the primary settings file is missing or damaged.

## How It Works

1. Select the application executables you want PulseHz to monitor.
2. Configure the target refresh rate for each display.
3. Enable **Auto switch**.
4. PulseHz monitors the selected applications and adjusts display refresh rates automatically.
5. When the last selected application exits, PulseHz restores the original refresh rates.

**Note:** Display mode changes may briefly cause a screen to go black while the refresh rate is being changed.

## Requirements

- Windows 11 (24H2 or later for the currently documented build).
- x64 architecture.

## Settings and Recovery

PulseHz supports exporting and importing application profiles, display refresh rates, language preferences, and automatic switching settings.

- Export your configuration to a `.pulsehz` file.
- Import a configuration with validation and confirmation before replacing existing settings.
- Automatically recover settings from backup files if the primary configuration is unavailable.

Sign-in startup settings are device-specific.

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

## Screenshots

![PulseHz monitor layout and refresh rates](screenshot.png)

---

**PulseHz** · Built by [HyViques](https://github.com/HyViques)

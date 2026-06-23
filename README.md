# TypeHeat

[中文](README.zh-CN.md) | English

TypeHeat is a privacy-first Windows keyboard heatmap app. It runs locally, counts key press frequency, and visualizes your typing habits as a keyboard heatmap.

It is designed for people who want to understand their keyboard usage patterns without recording what they type.

## Features

- Keyboard heatmap visualization
- Total key count and daily key count statistics
- 24-hour typing activity distribution
- Multiple keyboard layouts, including 104 ANSI, TKL 87, 75%, 65%, and 60%
- System tray background mode
- Optional startup with Windows
- Pause and resume recording
- Local data storage only
- Multilingual UI: English, Simplified Chinese, Traditional Chinese
- Microsoft Store / MSIX packaging support

## Privacy Design

TypeHeat is designed to avoid collecting sensitive typing content.

TypeHeat records:

- Virtual key code
- Press count
- Aggregated daily and hourly statistics

TypeHeat does not record:

- Typed text
- Key sequence
- Passwords
- Clipboard content
- Window titles
- Website addresses
- Cloud account data
- Raw typing logs

All data is stored locally on the user's device.

## Tech Stack

- C#
- .NET 8
- WinUI 3
- Windows App SDK
- MSIX packaging

## Build

Requirements:

- Windows 10/11
- Visual Studio 2022
- .NET 8 SDK
- Windows App SDK workload

Build x64 Debug:

```powershell
msbuild TypeHeat.csproj /p:Configuration=Debug /p:Platform=x64 /t:Build /restore
```

Build x64 Release MSIX:

```powershell
msbuild TypeHeat.csproj `
  /p:Configuration=Release `
  /p:Platform=x64 `
  /p:GenerateAppxPackageOnBuild=true `
  /p:AppxBundle=Never `
  /t:Rebuild `
  /restore
```

## Repository Notes

Generated build artifacts are intentionally excluded from Git:

- `bin/`
- `obj/`
- `AppPackages/`
- `*.msix`
- `*.appx`
- `*.pfx`
- `*.cer`

Do not upload private signing certificates such as `.pfx` files.

## License

This project uses a custom source-available, non-commercial license.

You may view and learn from the source code for personal and educational purposes. You may not sell, repackage, redistribute, publish, or commercially use this project or derivative works without explicit written permission from the copyright holder.

See [LICENSE](LICENSE) for details.

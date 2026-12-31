# BlackScreen (Windows One-Click Screen Off & Privacy Blackout)

**[中文](./README.md) | [English](./README.en.md)**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?logo=windows)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![License](https://img.shields.io/badge/License-MIT-green)
![Release](https://img.shields.io/github/v/release/chinesechenyu/BlackScreen)

A portable, zero-dependency Windows utility designed for **remote desktop, Sunshine/Moonlight streaming, and macro decks**: **black out your physical monitors instantly while keeping the PC awake and remote sessions crystal clear.**

---

## UI Preview

![BlackScreen Settings](./docs/screenshots/ui-settings.png)

## Two Modes

1. **Remote Privacy Blackout (Default — ideal for remote desktop & Sunshine/Moonlight)**
   - Covers every display (multi-monitor & high-DPI aware) with a click-through blackout overlay marked `WDA_EXCLUDEFROMCAPTURE`.
   - Remote viewers (Parsec, RustDesk, TeamViewer, AnyDesk, Sunshine/Moonlight) still see the full, normal desktop — and remote keystrokes won't wake your physical screens.
   - Optionally enables Windows Do Not Disturb during blackout to prevent toast popups from peeking through.
2. **True Monitor Power-Off (Ideal for SSH / idling / saving power)**
   - Keeps the host awake, then powers down physical monitors after a 0.6s delay.

## Wake Controls & Safety

- Wake via **holding `Win` for 0.4s** (swallows the Start Menu trigger), **a custom recorded key**, or **any local physical key** (ignores injected remote input).
- **Emergency escape**: Double-press `Esc` within 3 seconds (or run `一键黑屏.exe` again) to force-restore immediately.
- **Dark settings UI** (`黑屏设置.exe`): switch modes, record wake keys, copy macro commands, and run an **8-second auto-restore safe test**.
- **CLI flags**: `--switch`, `--privacy`, `--poweroff`, `--wake`, `--ui`.

## Quick Start & Build

Download prebuilt executables from **[Releases](https://github.com/chinesechenyu/BlackScreen/releases)**, or compile using PowerShell + built-in Windows .NET compiler:

```powershell
powershell -ExecutionPolicy Bypass -File .\src\build.ps1
```

## License

[MIT License](./LICENSE)

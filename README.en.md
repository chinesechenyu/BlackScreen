# BlackScreen (Windows One-Click Screen Off & Privacy Blackout)

**[中文](./README.md) | [English](./README.en.md)**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?logo=windows)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![License](https://img.shields.io/badge/License-MIT-green)
![Release](https://img.shields.io/github/v/release/chinesechenyu/BlackScreen)

A portable, zero-daemon Windows utility for **remote desktop, Sunshine/Moonlight streaming, and macro decks**.

> **What it does in 15 seconds:**
> Black out your physical monitors **instantly** while keeping the PC awake. Remote viewers (Parsec, RustDesk, TeamViewer, Sunshine/Moonlight) still see your **normal desktop** — and remote keystrokes will never wake your physical screens.

---

## UI Preview

![BlackScreen Settings](./docs/screenshots/ui-settings.png)

## Section-by-Section Guide

### 1. Choose Blackout Mode

![Mode cards](./docs/screenshots/section1-modes.png)

- **Remote Privacy Blackout (Default — ideal for remote desktop & streaming)**:
  - Places a click-through, non-activating WDA_EXCLUDEFROMCAPTURE blackout overlay on every monitor (multi-monitor & high-DPI aware).
  - Remote sessions stay crystal clear and never freeze; remote typing won't turn the local screens back on.
  - *Note*: True pure black on OLED; faint backlight may remain on LCD/IPS.
- **True Monitor Power-Off (Ideal for SSH / idling / max power saving)**:
  - Keeps the PC awake and powers down physical displays after a 0.6s delay.
  - *Note*: Any keyboard/mouse input (including remote input) wakes powered-off displays per Windows power management.

### 2. Wake Key Settings (Privacy Mode)

![Wake key settings](./docs/screenshots/section2-wake.png)

- **Hold Win for 0.4s (Default)**: Prevents accidental wakes and swallows the Start Menu trigger.
- **Custom Recorded Key**: Bind any key (e.g., F12, Pause, ScrollLock) with optional 0.4s hold protection.
- **Any Local Physical Key**: Still ignores injected remote input so remote typing stays dark.
- **Auto Do Not Disturb**: Suppresses Windows toast notifications during blackout and restores your prior setting on exit.
- **Emergency escape**: Double-press Esc within 3 seconds (or re-run 一键黑屏.exe) to force-restore immediately.

### 3. Macro Binding & Safe Test

![Macro commands and safe test](./docs/screenshots/section3-macro.png)

- **One-click macro copy**: Copy paths/flags for Stream Deck, Ulanzi Studio, or hotkeys (--switch, --privacy, --poweroff, --wake, --ui).
- **Safe Test (8s auto-restore)**: Test blackout safely with automatic restore after 8 seconds.
- **Zero idle footprint**: All settings auto-save; 0 background processes when not actively blacked out.

---

## Download & Build

Download 一键黑屏.exe and 黑屏设置.exe from **[Releases](https://github.com/chinesechenyu/BlackScreen/releases)**, or compile from source with powershell -ExecutionPolicy Bypass -File .\src\build.ps1.

## License

[MIT License](./LICENSE)
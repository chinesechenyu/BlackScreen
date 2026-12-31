# BlackScreen (Windows One-Click Screen Off & Privacy Blackout)

> [!IMPORTANT]
> **⌨️ Global Keyboard Hotkey Binding (v1.1.0 New · Off by Default)**
> No macro deck required! Bind **`Menu / AppsKey`**, `F1–F24`, `Pause`, or any non-alphanumeric single key, plus any `Ctrl / Alt / Shift / Win / Menu + key` combo. **Off by default (0 MB RAM / 0% CPU)** with an instant kill switch; existing macro/CLI usage stays 100% unchanged.
> Settings: Click **全局快捷键** in the bottom bar of `黑屏设置.exe` · CLI: `--hotkey-daemon` / `--hotkey-stop`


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

---

## ⌨️ Optional Global Hotkey Binding (New · Off by Default)

For users **without a macro deck or hardware console**, this release adds an **optional global hotkey binding** feature:

- **Off by default · Zero background footprint**: When disabled, **no resident process runs and no system hook is installed (0 MB RAM / 0% CPU)**. Existing macro/CLI usage remains **100% unchanged**.
- **Instant kill switch**: Uncheck and click **Save & Apply** in settings (or run `--hotkey-stop`) to immediately stop the listener and remove any auto-start entry.
- **Ultra-lightweight & event-driven**: Uses a native Win32 `WH_KEYBOARD_LL` hook with a blocking message loop (**0.0% idle CPU**, minimal memory).
- **Flexible key rules**:
  - **Single key**: Allows every key **except** bare letters (`A–Z`) and digits (`0–9`) — e.g. **Menu (`AppsKey`)**, `F1–F24`, `Pause`, `ScrollLock`, `Insert/Delete/Home/End/PageUp/PageDown`, arrows, punctuation, etc.
  - **Key combos**: With any modifier (`Ctrl` / `Alt` / `Shift` / `Win` / `Menu`), **all keys including letters and digits are allowed** (e.g. `Menu + Q`, `Ctrl + Alt + 1`).
- **Smart `Menu (AppsKey)` handling**: Works both as a standalone trigger (fires on release without popping up the context menu) and as a custom modifier prefix.
- **Optional auto-start**: Only active while hotkey listening is enabled; automatically cleaned up when disabled.

> **CLI flags**: `--hotkey-daemon` (start lightweight listener) / `--hotkey-stop` (stop listener & remove auto-start).

> **Settings entry**: Click **全局快捷键 (Global Hotkey)** in the bottom bar of `黑屏设置.exe`.

> **Latest version**: `v1.1.0`

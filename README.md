# BlackScreen（Windows 一键熄屏 / 远程防窥黑屏工具）

> [!IMPORTANT]
> **⌨️ 支持普通键盘全局快捷键绑定（v1.1.0 新特性 · 默认关闭）**
> 无需宏控制台！可绑定 **`Menu / AppsKey` 菜单键**、`F1–F24`、`Pause` 等所有非字母/数字单键，以及任意 `Ctrl / Alt / Shift / Win / Menu + 按键` 组合键。**默认关闭（0 内存 / 0 CPU 占用）**，可随时彻底关闭，原有宏/命令行调用 100% 保持不变。
> 设置入口：在 `黑屏设置.exe` 底部操作栏点击「全局快捷键」 · 参数：`--hotkey-daemon` / `--hotkey-stop`


**[中文](./README.md) | [English](./README.en.md)**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?logo=windows)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![License](https://img.shields.io/badge/License-MIT-green)
![Release](https://img.shields.io/github/v/release/chinesechenyu/BlackScreen)

一款专为 **Windows 10/11 + 远程桌面 / 游戏串流 + 控制台宏按键** 打造的免安装、零常驻黑屏工具。

> **15 秒看懂它能干什么：**
> 让你的物理显示器**立刻纯黑**，但**电脑主机保持唤醒不休眠**；使用 **ToDesk / 向日葵 / RustDesk / Parsec / Sunshine + Moonlight** 远程控制时，远程端画面完全正常、打字也不会点亮本地屏幕。

---

## 界面预览

![BlackScreen 配置中心](./docs/screenshots/ui-settings.png)

## 各区域功能详解（特写图解）

### 1. 选择黑屏模式（点击卡片自由切换）

![黑屏模式卡片](./docs/screenshots/section1-modes.png)

- **远程防窥黑屏（默认，推荐用于远程桌面 / 串流）**：
  - 在所有显示器（支持多屏与高 DPI 缩放）铺设系统级防采集纯黑幕布（WDA_EXCLUDEFROMCAPTURE），鼠标穿透、不抢焦点。
  - 远程端看到的桌面画面完全正常且不会黑屏冻结，远程键鼠操作也不会唤醒本地屏幕。
  - *注意*：OLED 屏幕彻底纯黑；LCD/IPS 会保留轻微背光。
- **真关显示器电源（推荐用于彻底省电 / SSH / 挂机）**：
  - 先锁定主机电源不休眠，延迟 0.6 秒向显示器发送硬件断电指令，彻底无背光最省电。
  - *注意*：受 Windows 电源机制限制，任意键鼠输入（含远程模拟输入）都会重新点亮显示器。

### 2. 亮屏唤醒按键设置（远程防窥模式生效）

![亮屏唤醒按键设置](./docs/screenshots/section2-wake.png)

- **按住 Windows 键（Win）0.4 秒亮屏（默认推荐）**：防误触，且自动拦截此次 Win 信号，亮屏时**不会弹出开始菜单**。
- **自定义指定按键亮屏**：支持录制任意单键（如 F12、Pause、ScrollLock 等），可选是否启用 0.4 秒长按防误触。
- **任意本地物理键盘按键亮屏**：自动忽略远程软件注入的输入，确保远程打字不亮屏。
- **防通知穿透（自动勿扰）**：勾选后，黑屏期间自动开启 Windows「请勿打扰」，拦截右下角通知弹窗，退出黑屏自动恢复原状态。
- **防呆紧急逃生**：任何情况下 **3 秒内连按 2 次 Esc**，或再次触发 一键黑屏.exe，均可强制立即亮屏。

### 3. 控制台宏绑定参考 & 安全测试

![控制台宏绑定与安全测试](./docs/screenshots/section3-macro.png)

- **一键复制宏命令**：点击按钮即可复制主程序路径、盲切模式命令（--switch）、防窥直达命令（--privacy）、关屏直达命令（--poweroff），直接粘贴到 Stream Deck / Ulanzi Studio 等控制台即可使用。
- **安全测试（8 秒自动亮）**：点击后进入防窥黑屏预览，即使忘记唤醒键，8 秒后也会自动恢复亮屏，绝不怕卡死。
- **零后台常驻**：所有更改自动保存，平时 0 进程 / 0 CPU / 0 内存；仅在黑屏期间运行，亮屏瞬间立即完全退出。

---

## 快速下载与编译

1. 前往 **[Releases](https://github.com/chinesechenyu/BlackScreen/releases)** 下载 一键黑屏.exe 与 黑屏设置.exe。
2. 完整图文指南（含 Sunshine / Moonlight 串流搭配建议）见 [docs/GUIDE.zh-CN.md](./docs/GUIDE.zh-CN.md)。
3. 从源码编译：无需安装 Visual Studio，直接运行 powershell -ExecutionPolicy Bypass -File .\src\build.ps1。

## License

[MIT License](./LICENSE)（完全开源，无任何限制）

---

## ⌨️ 可选全局快捷键绑定（新特性 · 默认关闭）

为照顾**没有宏控制台 / 不想绑定硬件宏**的普通键盘用户，本版本新增**可选的全局快捷键绑定**功能：

- **默认关闭 · 零后台驻留**：不开启时**没有任何常驻进程、不安装系统钩子、0 内存 / 0 CPU 占用**；原有宏/控制台/命令行调用方式 **100% 保持不变**。
- **随时彻底关闭**：在设置界面取消勾选并点击「保存并应用」（或运行 `--hotkey-stop`）即可立即退出后台监听并清理自启项。
- **超轻量事件驱动**：启用后仅使用原生 Win32 `WH_KEYBOARD_LL` 钩子与阻塞消息循环（**空闲 CPU 0.0%**，低内存占用）。
- **灵活按键规则**：
  - **单键绑定**：允许绑定除纯字母（`A–Z`）和纯数字（`0–9`）以外的所有按键（例如 **菜单键 `Menu / AppsKey`**、`F1–F24`、`Pause`、`ScrollLock`、`Insert/Delete/Home/End/PageUp/PageDown`、方向键、标点键等）。
  - **组合键绑定**：搭配 `Ctrl` / `Alt` / `Shift` / `Win` / `Menu (AppsKey)` 时**不限制主按键**（可自由组合 `Menu + 字母/数字`、`Ctrl + Alt + 字母` 等）。
- **智能 `Menu (AppsKey)` 处理**：支持将 `Menu` 键既作为单键触发（松开时触发并抑制默认右键菜单），也作为自定义修饰键与其它键组合使用。
- **可选开机自启**：仅在启用快捷键时生效，关闭快捷键自动移除启动项。

> **命令行参数**：`--hotkey-daemon`（启动轻量监听进程）/ `--hotkey-stop`（立即停止监听并移除自启）。

> **入口**：在 `黑屏设置.exe` 底部操作栏点击「全局快捷键」打开设置窗口。

> **当前最新版本**：`v1.1.0`

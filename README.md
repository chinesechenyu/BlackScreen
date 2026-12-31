# BlackScreen（Windows 一键熄屏 / 远程防窥黑屏工具）

**[中文](./README.md) | [English](./README.en.md)**

![Platform](https://img.shields.io/badge/Platform-Windows%2010%2F11-0078D4?logo=windows)
![Language](https://img.shields.io/badge/Language-C%23-239120)
![License](https://img.shields.io/badge/License-MIT-green)
![Release](https://img.shields.io/github/v/release/chinesechenyu/BlackScreen)

一款专为 **Windows 10/11 + 远程桌面/串流 + 控制台宏按键** 打造的免安装黑屏工具：**本地屏幕立刻变黑，但主机保持唤醒不休眠，远程画面与后台任务照常运行。**

---

## 界面预览

![BlackScreen 配置中心](./docs/screenshots/ui-settings.png)

## 两种黑屏模式

1. **远程防窥黑屏（默认，推荐用于远程桌面 / Sunshine+Moonlight）**
   - 在所有显示器铺设系统级防采集纯黑幕布（`WDA_EXCLUDEFROMCAPTURE`），鼠标穿透、不抢焦点。
   - **ToDesk / 向日葵 / RustDesk / Parsec / Sunshine** 等远程端看到的画面完全正常、不受影响，且远程打字不会点亮本地屏幕。
   - 可选黑屏期间自动开启 Windows「请勿打扰」，防止右下角弹窗穿透。
2. **真关显示器电源（推荐用于彻底省电 / SSH / 挂机）**
   - 锁定主机电源不休眠，延迟 0.6 秒向显示器发送硬件断电指令。

## 唤醒与防呆机制

- 支持 **按住 Win 键 0.4 秒**（拦截开始菜单）、**自定义任意按键**、或 **任意本地物理键** 唤醒（自动忽略远程注入输入）。
- **紧急逃生**：任何情况下 **3 秒内连按 2 次 `Esc`** 或再次触发 `一键黑屏.exe` 均可立刻亮屏。
- **暗色配置中心**（`黑屏设置.exe`）：切换模式、录制唤醒键、一键复制宏命令、8 秒安全测试。
- **常用命令行参数**：`--switch`（切换模式）、`--privacy`、`--poweroff`、`--wake`、`--ui`。

## 快速使用

1. 前往 **[Releases](https://github.com/chinesechenyu/BlackScreen/releases)** 下载 `一键黑屏.exe` 与 `黑屏设置.exe`。
2. 详细使用指南（含 Sunshine / Moonlight 串流搭配建议）见 [docs/GUIDE.zh-CN.md](./docs/GUIDE.zh-CN.md)。

## 从源码编译

无需安装 Visual Studio，直接运行：

```powershell
powershell -ExecutionPolicy Bypass -File .\src\build.ps1
```

## License

[MIT License](./LICENSE)

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

namespace BlackScreenToggle
{
    internal static class NativeMethods
    {
        public const int WS_EX_TOPMOST = 0x00000008;
        public const int WS_EX_TRANSPARENT = 0x00000020;
        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_LAYERED = 0x00080000;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint LWA_ALPHA = 0x00000002;
        public const uint WDA_EXCLUDEFROMCAPTURE = 0x00000011;

        public const int SM_XVIRTUALSCREEN = 76;
        public const int SM_YVIRTUALSCREEN = 77;
        public const int SM_CXVIRTUALSCREEN = 78;
        public const int SM_CYVIRTUALSCREEN = 79;

        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);

        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;
        public const uint SWP_SHOWWINDOW = 0x0040;

        public const int WH_KEYBOARD_LL = 13;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_KEYUP = 0x0101;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_SYSKEYUP = 0x0105;
        public const uint LLKHF_LOWER_IL_INJECTED = 0x00000002;
        public const uint LLKHF_INJECTED = 0x00000010;

        public const int WM_INPUT = 0x00FF;
        public const uint RID_INPUT = 0x10000003;
        public const uint RIM_TYPEKEYBOARD = 1;
        public const uint RIDEV_INPUTSINK = 0x00000100;
        public const ushort RI_KEY_BREAK = 0x0001;
        public const ushort RI_KEY_E0 = 0x0002;

        public const uint VK_SHIFT = 0x10;
        public const uint VK_CONTROL = 0x11;
        public const uint VK_MENU = 0x12;
        public const uint VK_ESCAPE = 0x1B;
        public const uint VK_LWIN = 0x5B;
        public const uint VK_RWIN = 0x5C;
        public const uint VK_LSHIFT = 0xA0;
        public const uint VK_RSHIFT = 0xA1;
        public const uint VK_LCONTROL = 0xA2;
        public const uint VK_RCONTROL = 0xA3;
        public const uint VK_LMENU = 0xA4;
        public const uint VK_RMENU = 0xA5;
        public const uint MAPVK_VSC_TO_VK_EX = 3;

        public const int SW_RESTORE = 9;

        public const uint WM_SYSCOMMAND = 0x0112;
        public const int SC_MONITORPOWER = 0xF170;

        public const int WM_POWERBROADCAST = 0x0218;
        public const int PBT_POWERSETTINGCHANGE = 0x8013;
        public const int DEVICE_NOTIFY_WINDOW_HANDLE = 0x00000000;

        public const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        public static Guid GUID_CONSOLE_DISPLAY_STATE = new Guid("6FE69556-704A-47A0-8F24-C28D936FDA47");

        [Flags]
        public enum EXECUTION_STATE : uint
        {
            ES_SYSTEM_REQUIRED = 0x00000001,
            ES_DISPLAY_REQUIRED = 0x00000002,
            ES_CONTINUOUS = 0x80000000
        }

        public const uint MOUSEEVENTF_MOVE = 0x0001;

        public delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTHEADER
        {
            public uint dwType;
            public uint dwSize;
            public IntPtr hDevice;
            public IntPtr wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWKEYBOARD
        {
            public ushort MakeCode;
            public ushort Flags;
            public ushort Reserved;
            public ushort VKey;
            public uint Message;
            public uint ExtraInformation;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUT_KEYBOARD
        {
            public RAWINPUTHEADER header;
            public RAWKEYBOARD keyboard;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct POWERBROADCAST_SETTING
        {
            public Guid PowerSetting;
            public uint DataLength;
            public uint Data;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern EXECUTION_STATE SetThreadExecutionState(EXECUTION_STATE esFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr RegisterPowerSettingNotification(IntPtr hRecipient, ref Guid PowerSettingGuid, int Flags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterPowerSettingNotification(IntPtr Handle);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, UIntPtr dwExtraInfo);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);

        [DllImport("user32.dll")]
        public static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [StructLayout(LayoutKind.Sequential)]
        public struct WNF_STATE_NAME
        {
            public uint Data0;
            public uint Data1;
        }

        [DllImport("ntdll.dll")]
        public static extern int NtQueryWnfStateData(
            ref WNF_STATE_NAME stateName,
            IntPtr typeId,
            IntPtr explicitScope,
            out uint changeStamp,
            out uint buffer,
            ref uint bufferSize);

        [DllImport("ntdll.dll")]
        public static extern int NtUpdateWnfStateData(
            ref WNF_STATE_NAME stateName,
            ref uint buffer,
            uint length,
            IntPtr typeId,
            IntPtr explicitScope,
            uint matchingChangeStamp,
            int checkStamp);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static bool TryGetQuietHoursProfile(out uint profile)
        {
            profile = 0;
            try
            {
                // WNF_SHEL_QUIETHOURS_ACTIVE_PROFILE_CHANGED
                var name = new WNF_STATE_NAME { Data0 = 0xA3BF1C75, Data1 = 0x0D83063E };
                uint stamp = 0;
                uint val = 0;
                uint size = 4;
                int status = NtQueryWnfStateData(ref name, IntPtr.Zero, IntPtr.Zero, out stamp, out val, ref size);
                if (status == 0)
                {
                    profile = val;
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static bool TrySetQuietHoursProfile(uint profile)
        {
            try
            {
                // 0 = Off, 1 = Priority Only, 2 = Alarms Only (Do Not Disturb)
                var name = new WNF_STATE_NAME { Data0 = 0xA3BF1C75, Data1 = 0x0D83063E };
                int status = NtUpdateWnfStateData(ref name, ref profile, 4, IntPtr.Zero, IntPtr.Zero, 0, 0);
                return status == 0;
            }
            catch { }
            return false;
        }

        public static void EnablePerMonitorDpiAwareness()
        {
            try
            {
                if (!SetProcessDpiAwarenessContext(new IntPtr(-4)))
                {
                    SetProcessDPIAware();
                }
            }
            catch
            {
                try { SetProcessDPIAware(); } catch { }
            }
        }

        public static void EnableDarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int val = 1;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref val, sizeof(int));
            }
            catch { }
        }

        public static bool TryGetLastInputTick(out uint tick)
        {
            var info = new LASTINPUTINFO();
            info.cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO));
            if (GetLastInputInfo(ref info))
            {
                tick = info.dwTime;
                return true;
            }
            tick = 0;
            return false;
        }

        public static void WakeMonitorHardware(IntPtr targetHwnd)
        {
            SetThreadExecutionState(EXECUTION_STATE.ES_DISPLAY_REQUIRED | EXECUTION_STATE.ES_SYSTEM_REQUIRED);
            if (targetHwnd != IntPtr.Zero)
            {
                PostMessage(targetHwnd, WM_SYSCOMMAND, new IntPtr(SC_MONITORPOWER), new IntPtr(-1));
            }
            mouse_event(MOUSEEVENTF_MOVE, 0, 1, 0, UIntPtr.Zero);
            mouse_event(MOUSEEVENTF_MOVE, 0, -1, 0, UIntPtr.Zero);
        }

        public static void TurnOffMonitorHardware(IntPtr targetHwnd)
        {
            IntPtr hwnd = (targetHwnd != IntPtr.Zero) ? targetHwnd : HWND_BROADCAST;
            PostMessage(hwnd, WM_SYSCOMMAND, new IntPtr(SC_MONITORPOWER), new IntPtr(2));
        }

        public static string GetFriendlyKeyName(uint vkCode)
        {
            switch (vkCode)
            {
                case 0x5B: return "左 Windows 键 (LWin)";
                case 0x5C: return "右 Windows 键 (RWin)";
                case 0x1B: return "Esc";
                case 0x20: return "Space (空格)";
                case 0x0D: return "Enter (回车)";
                case 0x09: return "Tab";
                case 0x08: return "Backspace";
                case 0x14: return "CapsLock";
                case 0x13: return "Pause / Break";
                case 0x91: return "ScrollLock";
                case 0x2C: return "PrintScreen";
                case 0x2D: return "Insert";
                case 0x2E: return "Delete";
                case 0x24: return "Home";
                case 0x23: return "End";
                case 0x21: return "PageUp";
                case 0x22: return "PageDown";
                case 0xA0: return "左 Shift";
                case 0xA1: return "右 Shift";
                case 0xA2: return "左 Ctrl";
                case 0xA3: return "右 Ctrl";
                case 0xA4: return "左 Alt";
                case 0xA5: return "右 Alt";
                case 0xC0: return "` / ~";
                default:
                    try
                    {
                        Keys k = (Keys)vkCode;
                        return k.ToString();
                    }
                    catch
                    {
                        return string.Format("VK_0x{0:X2}", vkCode);
                    }
            }
        }
    }

    internal enum ScreenMode
    {
        PrivacyOverlay,
        MonitorPowerOff
    }

    internal enum WakeKeyMode
    {
        HoldWinKey,
        CustomKey,
        AnyPhysicalKey
    }

    internal sealed class AppConfig
    {
        public ScreenMode Mode = ScreenMode.PrivacyOverlay;
        public WakeKeyMode WakeMode = WakeKeyMode.HoldWinKey;
        public uint CustomVkCode = 0x7B; // F12
        public string CustomKeyName = "F12";
        public bool CustomRequireHold = true;
        public int HoldDurationMs = 400;
        public bool AutoDnd = true;

        public static string ConfigPath
        {
            get
            {
                string dir = Path.GetDirectoryName(Application.ExecutablePath);
                if (string.IsNullOrEmpty(dir)) dir = AppDomain.CurrentDomain.BaseDirectory;
                return Path.Combine(dir, "config.ini");
            }
        }

        public static AppConfig Load()
        {
            var cfg = new AppConfig();
            try
            {
                string path = ConfigPath;
                if (!File.Exists(path)) return cfg;

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                foreach (string rawLine in lines)
                {
                    string line = rawLine.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";") || line.StartsWith("["))
                        continue;

                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;

                    string key = line.Substring(0, eq).Trim().ToLowerInvariant();
                    string val = line.Substring(eq + 1).Trim();

                    if (key == "mode")
                    {
                        if (val.Equals("poweroff", StringComparison.OrdinalIgnoreCase))
                            cfg.Mode = ScreenMode.MonitorPowerOff;
                        else
                            cfg.Mode = ScreenMode.PrivacyOverlay;
                    }
                    else if (key == "wake_mode")
                    {
                        if (val.Equals("custom", StringComparison.OrdinalIgnoreCase))
                            cfg.WakeMode = WakeKeyMode.CustomKey;
                        else if (val.Equals("any", StringComparison.OrdinalIgnoreCase))
                            cfg.WakeMode = WakeKeyMode.AnyPhysicalKey;
                        else
                            cfg.WakeMode = WakeKeyMode.HoldWinKey;
                    }
                    else if (key == "custom_vk")
                    {
                        uint parsed;
                        if (uint.TryParse(val, out parsed) && parsed > 0)
                            cfg.CustomVkCode = parsed;
                    }
                    else if (key == "custom_key_name")
                    {
                        if (!string.IsNullOrEmpty(val))
                            cfg.CustomKeyName = val;
                    }
                    else if (key == "custom_require_hold")
                    {
                        cfg.CustomRequireHold = val.Equals("true", StringComparison.OrdinalIgnoreCase) || val == "1";
                    }
                    else if (key == "hold_ms")
                    {
                        int ms;
                        if (int.TryParse(val, out ms) && ms >= 150 && ms <= 3000)
                            cfg.HoldDurationMs = ms;
                    }
                    else if (key == "auto_dnd")
                    {
                        cfg.AutoDnd = val.Equals("true", StringComparison.OrdinalIgnoreCase) || val == "1";
                    }
                }
            }
            catch { }
            return cfg;
        }

        public bool Save(out string errorMessage)
        {
            errorMessage = null;
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("# 一键黑屏配置文件 (自动生成，可在 黑屏设置.exe 中修改)");
                sb.AppendLine("mode=" + (Mode == ScreenMode.MonitorPowerOff ? "poweroff" : "privacy"));
                string wakeStr = "win_hold";
                if (WakeMode == WakeKeyMode.CustomKey) wakeStr = "custom";
                else if (WakeMode == WakeKeyMode.AnyPhysicalKey) wakeStr = "any";
                sb.AppendLine("wake_mode=" + wakeStr);
                sb.AppendLine("custom_vk=" + CustomVkCode);
                sb.AppendLine("custom_key_name=" + (string.IsNullOrEmpty(CustomKeyName) ? NativeMethods.GetFriendlyKeyName(CustomVkCode) : CustomKeyName));
                sb.AppendLine("custom_require_hold=" + (CustomRequireHold ? "true" : "false"));
                sb.AppendLine("hold_ms=" + HoldDurationMs);
                sb.AppendLine("auto_dnd=" + (AutoDnd ? "true" : "false"));
                File.WriteAllText(ConfigPath, sb.ToString(), new UTF8Encoding(false));
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                return false;
            }
        }

        public bool Save()
        {
            string ignored;
            return Save(out ignored);
        }
    }

    internal sealed class HudToastForm : Form
    {
        private readonly string _title;
        private readonly string _subtitle;
        private readonly Color _accent;
        private readonly System.Windows.Forms.Timer _timer;
        private float _scale = 1f;

        public HudToastForm(string title, string subtitle, Color accent, int durationMs)
        {
            _title = title;
            _subtitle = subtitle;
            _accent = accent;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;
            BackColor = Color.FromArgb(20, 24, 34);

            using (Graphics g = CreateGraphics())
            {
                _scale = g.DpiX / 96f;
            }

            int w = (int)(320 * _scale);
            int h = (int)(76 * _scale);
            Size = new Size(w, h);

            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            int margin = (int)(24 * _scale);
            Location = new Point(wa.Right - w - margin, wa.Bottom - h - margin);

            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = durationMs;
            _timer.Tick += (s, e) =>
            {
                _timer.Stop();
                Close();
            };
            _timer.Start();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.OnFormClosed(e);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE | NativeMethods.WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var bg = new SolidBrush(Color.FromArgb(22, 26, 36)))
            {
                g.FillRectangle(bg, rect);
            }
            using (var accentBrush = new SolidBrush(_accent))
            {
                g.FillRectangle(accentBrush, 0, 0, (int)(5 * _scale), Height);
            }
            using (var border = new Pen(Color.FromArgb(65, 148, 163, 184), 1f))
            {
                g.DrawRectangle(border, rect);
            }

            using (var titleFont = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold))
            using (var subFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular))
            using (var titleBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
            using (var subBrush = new SolidBrush(Color.FromArgb(148, 163, 184)))
            {
                g.DrawString(_title, titleFont, titleBrush, (int)(18 * _scale), (int)(14 * _scale));
                g.DrawString(_subtitle, subFont, subBrush, (int)(18 * _scale), (int)(42 * _scale));
            }
        }
    }

    internal sealed class BlackScreenForm : Form
    {
        private readonly ScreenMode _mode;
        private readonly AppConfig _config;
        private readonly EventWaitHandle _wakeEvent;
        private readonly int _autoExitSeconds;
        private readonly Stopwatch _uptime = Stopwatch.StartNew();

        private NativeMethods.LowLevelKeyboardProc _kbProc;
        private IntPtr _kbHook = IntPtr.Zero;
        private IntPtr _powerNotifyHandle = IntPtr.Zero;

        private System.Windows.Forms.Timer _topmostTimer;
        private System.Windows.Forms.Timer _holdCheckTimer;
        private System.Windows.Forms.Timer _powerOffDelayTimer;
        private System.Windows.Forms.Timer _powerInputWatchTimer;
        private System.Windows.Forms.Timer _hintHideTimer;
        private System.Windows.Forms.Timer _autoExitTimer;
        private Thread _wakeListenerThread;

        private bool _showHint = false;
        private string _hintText = string.Empty;
        private float _scale = 1f;

        private int _closingFlag = 0;
        private bool _sawDisplayOff = false;
        private bool _sentPowerOff = false;
        private long _sentPowerOffAt = 0;
        private bool _powerInputBaselineCaptured = false;
        private uint _powerOffInputTick = 0;
        private bool _didEnableQuietHours = false;
        private uint _prevQuietHoursProfile = 0;

        private bool _targetKeyDown = false;
        private long _targetKeyDownAt = 0;
        private bool _escDown = false;
        private int _escTapCount = 0;
        private long _escFirstTapAt = 0;

        private bool IsClosing
        {
            get { return Interlocked.CompareExchange(ref _closingFlag, 0, 0) != 0; }
        }

        public BlackScreenForm(ScreenMode mode, AppConfig config, EventWaitHandle wakeEvent, int autoExitSeconds)
        {
            _mode = mode;
            _config = config;
            _wakeEvent = wakeEvent;
            _autoExitSeconds = autoExitSeconds;

            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            BackColor = Color.Black;
            DoubleBuffered = true;
            TopMost = (_mode == ScreenMode.PrivacyOverlay);

            if (_mode == ScreenMode.PrivacyOverlay)
            {
                using (Graphics g = CreateGraphics())
                {
                    _scale = g.DpiX / 96f;
                }
                SetBoundsToVirtualScreen();
                _showHint = true;
                _hintText = BuildHintText();
            }
            else
            {
                Bounds = new Rectangle(-32000, -32000, 1, 1);
                Opacity = 0;
            }
        }

        private string BuildHintText()
        {
            string wakeDesc;
            if (_config.WakeMode == WakeKeyMode.HoldWinKey)
                wakeDesc = "按住 Win 键 0.4 秒";
            else if (_config.WakeMode == WakeKeyMode.CustomKey)
                wakeDesc = (_config.CustomRequireHold ? "按住 " : "按下 ") + _config.CustomKeyName;
            else
                wakeDesc = "按本地键盘任意键";

            string suffix = (_autoExitSeconds > 0)
                ? string.Format("  |  安全测试模式：{0} 秒后自动亮屏", _autoExitSeconds)
                : "";
            return string.Format("防窥黑屏已开启  ·  {0} / 连按2次 Esc 亮屏{1}", wakeDesc, suffix);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_mode == ScreenMode.PrivacyOverlay && _showHint && !string.IsNullOrEmpty(_hintText))
            {
                Rectangle primary = Screen.PrimaryScreen.Bounds;
                int localX = primary.X - Bounds.X;
                int localY = primary.Y - Bounds.Y;
                using (var font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular))
                using (var brush = new SolidBrush(Color.FromArgb(110, 148, 163, 184)))
                {
                    SizeF sz = e.Graphics.MeasureString(_hintText, font);
                    float tx = localX + (primary.Width - sz.Width) / 2f;
                    float ty = localY + primary.Height - sz.Height - (56f * _scale);
                    e.Graphics.DrawString(_hintText, font, brush, tx, ty);
                }
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE;
                if (_mode == ScreenMode.PrivacyOverlay)
                {
                    cp.ExStyle |= NativeMethods.WS_EX_TOPMOST
                                | NativeMethods.WS_EX_TRANSPARENT
                                | NativeMethods.WS_EX_LAYERED;
                }
                return cp;
            }
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Keep PC awake (network, remote desktop, SSH, downloads all stay alive)
            NativeMethods.SetThreadExecutionState(
                NativeMethods.EXECUTION_STATE.ES_CONTINUOUS |
                NativeMethods.EXECUTION_STATE.ES_SYSTEM_REQUIRED);

            if (_mode == ScreenMode.PrivacyOverlay)
            {
                NativeMethods.SetLayeredWindowAttributes(Handle, 0, 255, NativeMethods.LWA_ALPHA);
                NativeMethods.SetWindowDisplayAffinity(Handle, NativeMethods.WDA_EXCLUDEFROMCAPTURE);
                UpdateVirtualScreenBounds();

                SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
                SystemEvents.SessionEnding += OnSessionEnding;

                _topmostTimer = new System.Windows.Forms.Timer();
                _topmostTimer.Interval = 250;
                _topmostTimer.Tick += (s, args) =>
                {
                    if (!IsClosing)
                    {
                        KeepTopMost();
                    }
                };
                _topmostTimer.Start();

                if (_config.AutoDnd)
                {
                    uint prevProfile;
                    if (NativeMethods.TryGetQuietHoursProfile(out prevProfile))
                    {
                        _prevQuietHoursProfile = prevProfile;
                        if (prevProfile != 2)
                        {
                            if (NativeMethods.TrySetQuietHoursProfile(2))
                            {
                                _didEnableQuietHours = true;
                            }
                        }
                    }
                }

                _holdCheckTimer = new System.Windows.Forms.Timer();
                _holdCheckTimer.Interval = 40;
                _holdCheckTimer.Tick += (s, args) =>
                {
                    if (IsClosing) return;

                    if (_targetKeyDown)
                    {
                        long held = _uptime.ElapsedMilliseconds - _targetKeyDownAt;
                        if (held >= _config.HoldDurationMs)
                        {
                            _targetKeyDown = false;
                            RequestExit(false);
                        }
                    }
                };
                _holdCheckTimer.Start();

                RegisterRawKeyboardInput();

                // Hide the subtle wake hint after 2.2 seconds -> 100% pure black
                _hintHideTimer = new System.Windows.Forms.Timer();
                _hintHideTimer.Interval = 2200;
                _hintHideTimer.Tick += (s, args) =>
                {
                    _hintHideTimer.Stop();
                    _showHint = false;
                    Invalidate();
                };
                _hintHideTimer.Start();
            }
            else
            {
                Guid guid = NativeMethods.GUID_CONSOLE_DISPLAY_STATE;
                _powerNotifyHandle = NativeMethods.RegisterPowerSettingNotification(
                    Handle, ref guid, NativeMethods.DEVICE_NOTIFY_WINDOW_HANDLE);

                _powerOffDelayTimer = new System.Windows.Forms.Timer();
                _powerOffDelayTimer.Interval = 600;
                _powerOffDelayTimer.Tick += (s, args) =>
                {
                    _powerOffDelayTimer.Stop();
                    if (!IsClosing)
                    {
                        _sentPowerOff = true;
                        _sentPowerOffAt = _uptime.ElapsedMilliseconds;
                        NativeMethods.TurnOffMonitorHardware(Handle);
                    }
                };
                _powerOffDelayTimer.Start();

                // Watchdog: if user wakes monitor via mouse/keyboard/remote input and Windows skips
                // GUID_CONSOLE_DISPLAY_STATE 0->1, exit immediately so no background process lingers.
                _powerInputWatchTimer = new System.Windows.Forms.Timer();
                _powerInputWatchTimer.Interval = 250;
                _powerInputWatchTimer.Tick += (s, args) =>
                {
                    if (IsClosing || !_sentPowerOff) return;
                    long sinceOff = _uptime.ElapsedMilliseconds - _sentPowerOffAt;
                    if (sinceOff < 450) return;

                    uint tick;
                    if (!NativeMethods.TryGetLastInputTick(out tick)) return;

                    if (!_powerInputBaselineCaptured)
                    {
                        _powerOffInputTick = tick;
                        _powerInputBaselineCaptured = true;
                    }
                    else if (tick != _powerOffInputTick)
                    {
                        RequestExit(false);
                    }
                };
                _powerInputWatchTimer.Start();
            }

            if (_autoExitSeconds > 0)
            {
                _autoExitTimer = new System.Windows.Forms.Timer();
                _autoExitTimer.Interval = _autoExitSeconds * 1000;
                _autoExitTimer.Tick += (s, args) =>
                {
                    _autoExitTimer.Stop();
                    RequestExit(_mode == ScreenMode.MonitorPowerOff);
                };
                _autoExitTimer.Start();
            }

            InstallKeyboardHook();
            StartWakeListener();
        }

        private void SetBoundsToVirtualScreen()
        {
            int x = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN);
            int y = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN);
            int w = NativeMethods.GetSystemMetrics(NativeMethods.SM_CXVIRTUALSCREEN);
            int h = NativeMethods.GetSystemMetrics(NativeMethods.SM_CYVIRTUALSCREEN);
            if (w <= 0 || h <= 0)
            {
                Rectangle vs = SystemInformation.VirtualScreen;
                x = vs.X; y = vs.Y; w = vs.Width; h = vs.Height;
            }
            Bounds = new Rectangle(x, y, w, h);
        }

        private void UpdateVirtualScreenBounds()
        {
            int x = NativeMethods.GetSystemMetrics(NativeMethods.SM_XVIRTUALSCREEN);
            int y = NativeMethods.GetSystemMetrics(NativeMethods.SM_YVIRTUALSCREEN);
            int w = NativeMethods.GetSystemMetrics(NativeMethods.SM_CXVIRTUALSCREEN);
            int h = NativeMethods.GetSystemMetrics(NativeMethods.SM_CYVIRTUALSCREEN);
            if (w > 0 && h > 0)
            {
                NativeMethods.SetWindowPos(
                    Handle,
                    NativeMethods.HWND_TOPMOST,
                    x, y, w, h,
                    NativeMethods.SWP_NOACTIVATE | NativeMethods.SWP_SHOWWINDOW);
            }
        }

        private void KeepTopMost()
        {
            NativeMethods.SetWindowPos(
                Handle,
                NativeMethods.HWND_TOPMOST,
                0, 0, 0, 0,
                NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE);
        }

        private void OnDisplaySettingsChanged(object sender, EventArgs e)
        {
            if (!IsClosing && IsHandleCreated)
            {
                try { BeginInvoke(new Action(UpdateVirtualScreenBounds)); } catch { }
            }
        }

        private void RestoreQuietHoursIfNeeded()
        {
            if (_didEnableQuietHours)
            {
                _didEnableQuietHours = false;
                NativeMethods.TrySetQuietHoursProfile(_prevQuietHoursProfile);
            }
        }

        private void OnSessionEnding(object sender, SessionEndingEventArgs e)
        {
            RestoreQuietHoursIfNeeded();
        }

        private void InstallKeyboardHook()
        {
            _kbProc = KeyboardHookCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                IntPtr hMod = NativeMethods.GetModuleHandle(curModule != null ? curModule.ModuleName : null);
                _kbHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _kbProc, hMod, 0);
            }
        }

        private bool IsTargetWakeKey(uint vkCode)
        {
            if (_config.WakeMode == WakeKeyMode.HoldWinKey)
            {
                return vkCode == NativeMethods.VK_LWIN || vkCode == NativeMethods.VK_RWIN;
            }
            if (_config.WakeMode == WakeKeyMode.CustomKey)
            {
                // If user picked LWin or RWin as custom key, accept either Win key for convenience
                if (_config.CustomVkCode == NativeMethods.VK_LWIN || _config.CustomVkCode == NativeMethods.VK_RWIN)
                    return vkCode == NativeMethods.VK_LWIN || vkCode == NativeMethods.VK_RWIN;
                return vkCode == _config.CustomVkCode;
            }
            return true;
        }

        private bool RequiresHold()
        {
            if (_config.WakeMode == WakeKeyMode.HoldWinKey) return true;
            if (_config.WakeMode == WakeKeyMode.CustomKey) return _config.CustomRequireHold;
            return false;
        }

        private bool RegisterRawKeyboardInput()
        {
            try
            {
                var rid = new NativeMethods.RAWINPUTDEVICE[1];
                rid[0].usUsagePage = 0x01; // Generic Desktop Controls
                rid[0].usUsage = 0x06;     // Keyboard
                rid[0].dwFlags = NativeMethods.RIDEV_INPUTSINK;
                rid[0].hwndTarget = Handle;
                return NativeMethods.RegisterRawInputDevices(rid, 1, (uint)Marshal.SizeOf(typeof(NativeMethods.RAWINPUTDEVICE)));
            }
            catch
            {
                return false;
            }
        }

        private static uint NormalizeRawVirtualKey(NativeMethods.RAWKEYBOARD kb)
        {
            uint vk = kb.VKey;
            bool isE0 = (kb.Flags & NativeMethods.RI_KEY_E0) != 0;

            if (vk == NativeMethods.VK_SHIFT)
            {
                uint mapped = NativeMethods.MapVirtualKey(kb.MakeCode, NativeMethods.MAPVK_VSC_TO_VK_EX);
                if (mapped == NativeMethods.VK_LSHIFT || mapped == NativeMethods.VK_RSHIFT)
                    return mapped;
                return NativeMethods.VK_LSHIFT;
            }
            if (vk == NativeMethods.VK_CONTROL)
            {
                return isE0 ? NativeMethods.VK_RCONTROL : NativeMethods.VK_LCONTROL;
            }
            if (vk == NativeMethods.VK_MENU)
            {
                return isE0 ? NativeMethods.VK_RMENU : NativeMethods.VK_LMENU;
            }
            return vk;
        }

        private void CheckEmergencyDoubleEsc(uint vkCode, bool isDown, bool isUp)
        {
            if (vkCode != NativeMethods.VK_ESCAPE) return;
            if (isUp)
            {
                _escDown = false;
                return;
            }
            if (!isDown || _escDown) return;
            _escDown = true;

            long now = _uptime.ElapsedMilliseconds;
            if (_escTapCount == 0 || (now - _escFirstTapAt) > 3000)
            {
                _escTapCount = 1;
                _escFirstTapAt = now;
            }
            else
            {
                _escTapCount++;
                if (_escTapCount >= 2)
                {
                    RequestExit(false);
                }
            }
        }

        private void ProcessPhysicalKeyEvent(uint vkCode, bool isDown, bool isUp)
        {
            if (IsClosing || _uptime.ElapsedMilliseconds < 450) return;

            CheckEmergencyDoubleEsc(vkCode, isDown, isUp);
            if (IsClosing) return;

            if (_config.WakeMode == WakeKeyMode.AnyPhysicalKey)
            {
                if (isDown)
                {
                    RequestExit(false);
                }
                return;
            }

            if (IsTargetWakeKey(vkCode))
            {
                if (RequiresHold())
                {
                    if (isDown)
                    {
                        if (!_targetKeyDown)
                        {
                            _targetKeyDown = true;
                            _targetKeyDownAt = _uptime.ElapsedMilliseconds;
                        }
                    }
                    else if (isUp)
                    {
                        _targetKeyDown = false;
                    }
                }
                else
                {
                    if (isDown)
                    {
                        RequestExit(false);
                    }
                }
            }
        }

        private void HandleRawInputMessage(IntPtr lParam)
        {
            uint size = 0;
            uint headerSize = (uint)Marshal.SizeOf(typeof(NativeMethods.RAWINPUTHEADER));
            NativeMethods.GetRawInputData(lParam, NativeMethods.RID_INPUT, IntPtr.Zero, ref size, headerSize);
            if (size == 0 || size < Marshal.SizeOf(typeof(NativeMethods.RAWINPUT_KEYBOARD)))
                return;

            IntPtr buffer = Marshal.AllocHGlobal((int)size);
            try
            {
                if (NativeMethods.GetRawInputData(lParam, NativeMethods.RID_INPUT, buffer, ref size, headerSize) != size)
                    return;

                var raw = (NativeMethods.RAWINPUT_KEYBOARD)Marshal.PtrToStructure(
                    buffer, typeof(NativeMethods.RAWINPUT_KEYBOARD));

                // Only accept physical keyboard hardware (SendInput / remote desktop has hDevice == IntPtr.Zero)
                if (raw.header.dwType != NativeMethods.RIM_TYPEKEYBOARD || raw.header.hDevice == IntPtr.Zero)
                    return;

                // Ignore keyboard overrun / fake keys
                if (raw.keyboard.VKey == 0xFF)
                    return;

                bool isUp = (raw.keyboard.Flags & NativeMethods.RI_KEY_BREAK) != 0;
                bool isDown = !isUp;
                uint vk = NormalizeRawVirtualKey(raw.keyboard);

                ProcessPhysicalKeyEvent(vk, isDown, isUp);
            }
            finally
            {
                Marshal.FreeHGlobal(buffer);
            }
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !IsClosing)
            {
                int msg = wParam.ToInt32();
                bool isDown = (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN);
                bool isUp = (msg == NativeMethods.WM_KEYUP || msg == NativeMethods.WM_SYSKEYUP);

                if (isDown || isUp)
                {
                    var info = (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(
                        lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));

                    bool isInjected = (info.flags & (NativeMethods.LLKHF_INJECTED | NativeMethods.LLKHF_LOWER_IL_INJECTED)) != 0;

                    if (_mode == ScreenMode.PrivacyOverlay)
                    {
                        if (!isInjected && _uptime.ElapsedMilliseconds >= 450)
                        {
                            // Always feed the state machine here: returning (IntPtr)1 below swallows the key
                            // before Windows dispatches WM_INPUT (Raw Input). Duplicate events on unswallowed
                            // keys are safely deduplicated by _targetKeyDown and _escDown edge tracking.
                            ProcessPhysicalKeyEvent(info.vkCode, isDown, isUp);

                            // Swallow physical wake key & Esc so waking never leaks into the foreground app or Start Menu
                            if (IsTargetWakeKey(info.vkCode) || info.vkCode == NativeMethods.VK_ESCAPE)
                            {
                                return new IntPtr(1);
                            }
                        }
                    }
                    else
                    {
                        if (isDown && _uptime.ElapsedMilliseconds >= 1050)
                        {
                            RequestExit(false);
                        }
                    }
                }
            }

            return NativeMethods.CallNextHookEx(_kbHook, nCode, wParam, lParam);
        }

        private void StartWakeListener()
        {
            _wakeListenerThread = new Thread(() =>
            {
                try
                {
                    _wakeEvent.WaitOne();
                    RequestExit(_mode == ScreenMode.MonitorPowerOff);
                }
                catch { }
            });
            _wakeListenerThread.IsBackground = true;
            _wakeListenerThread.Start();
        }

        private void RequestExit(bool wakeMonitorHardware)
        {
            if (Interlocked.CompareExchange(ref _closingFlag, 1, 0) != 0)
                return;

            IntPtr hwnd = IntPtr.Zero;
            try
            {
                if (IsHandleCreated) hwnd = Handle;
            }
            catch { }

            if (wakeMonitorHardware)
            {
                NativeMethods.WakeMonitorHardware(hwnd);
            }

            try
            {
                if (IsHandleCreated)
                {
                    BeginInvoke(new Action(() => Close()));
                }
            }
            catch { }
        }

        protected override void WndProc(ref Message m)
        {
            if (_mode == ScreenMode.PrivacyOverlay && m.Msg == NativeMethods.WM_INPUT)
            {
                try { HandleRawInputMessage(m.LParam); } catch { }
            }
            else if (_mode == ScreenMode.MonitorPowerOff &&
                m.Msg == NativeMethods.WM_POWERBROADCAST &&
                m.WParam.ToInt32() == NativeMethods.PBT_POWERSETTINGCHANGE &&
                m.LParam != IntPtr.Zero)
            {
                var setting = (NativeMethods.POWERBROADCAST_SETTING)Marshal.PtrToStructure(
                    m.LParam, typeof(NativeMethods.POWERBROADCAST_SETTING));

                if (setting.PowerSetting == NativeMethods.GUID_CONSOLE_DISPLAY_STATE && setting.DataLength >= 4)
                {
                    if (setting.Data == 0)
                    {
                        _sawDisplayOff = true;
                    }
                    else if (setting.Data == 1 && _sawDisplayOff && _sentPowerOff)
                    {
                        RequestExit(false);
                    }
                }
            }

            base.WndProc(ref m);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Interlocked.Exchange(ref _closingFlag, 1);

            if (_topmostTimer != null)
            {
                _topmostTimer.Stop();
                _topmostTimer.Dispose();
                _topmostTimer = null;
            }
            if (_holdCheckTimer != null)
            {
                _holdCheckTimer.Stop();
                _holdCheckTimer.Dispose();
                _holdCheckTimer = null;
            }
            if (_powerOffDelayTimer != null)
            {
                _powerOffDelayTimer.Stop();
                _powerOffDelayTimer.Dispose();
                _powerOffDelayTimer = null;
            }
            if (_powerInputWatchTimer != null)
            {
                _powerInputWatchTimer.Stop();
                _powerInputWatchTimer.Dispose();
                _powerInputWatchTimer = null;
            }
            if (_hintHideTimer != null)
            {
                _hintHideTimer.Stop();
                _hintHideTimer.Dispose();
                _hintHideTimer = null;
            }
            if (_autoExitTimer != null)
            {
                _autoExitTimer.Stop();
                _autoExitTimer.Dispose();
                _autoExitTimer = null;
            }

            if (_mode == ScreenMode.PrivacyOverlay)
            {
                SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
                SystemEvents.SessionEnding -= OnSessionEnding;
                RestoreQuietHoursIfNeeded();
            }

            if (_kbHook != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_kbHook);
                _kbHook = IntPtr.Zero;
            }

            if (_powerNotifyHandle != IntPtr.Zero)
            {
                NativeMethods.UnregisterPowerSettingNotification(_powerNotifyHandle);
                _powerNotifyHandle = IntPtr.Zero;
            }

            NativeMethods.SetThreadExecutionState(NativeMethods.EXECUTION_STATE.ES_CONTINUOUS);
            try { _wakeEvent.Set(); } catch { }

            base.OnFormClosed(e);
        }
    }

    internal sealed class ModeCardPanel : Panel
    {
        public bool Selected { get; set; }
        public Color AccentColor { get; set; }

        public ModeCardPanel()
        {
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            AccentColor = Color.FromArgb(56, 189, 248);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = Selected ? Color.FromArgb(24, 34, 48) : Color.FromArgb(22, 26, 35);
            Color border = Selected ? AccentColor : Color.FromArgb(51, 65, 85);
            float borderW = Selected ? 2f : 1f;

            using (var br = new SolidBrush(bg))
            {
                g.FillRectangle(br, ClientRectangle);
            }
            using (var pen = new Pen(border, borderW))
            {
                g.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
            }
        }
    }

    internal sealed class SettingsForm : Form
    {
        private readonly AppConfig _config;
        private float _scale = 1f;

        private ModeCardPanel _cardPrivacy;
        private ModeCardPanel _cardPowerOff;
        private Label _badgePrivacy;
        private Label _badgePowerOff;
        private readonly List<Label> _privacyBullets = new List<Label>();
        private readonly List<Label> _powerOffBullets = new List<Label>();

        private Panel _wakePanel;
        private Panel _macroPanel;
        private Label _lblSec2;
        private Label _lblSec3;
        private Label _lblPath;
        private Button[] _macroButtons;
        private Panel _bottomSpacer;
        private RadioButton _rbWinHold;
        private RadioButton _rbCustomKey;
        private RadioButton _rbAnyKey;
        private Button _btnRecordKey;
        private CheckBox _chkCustomHold;
        private CheckBox _chkAutoDnd;
        private Label _lblStatusPill;
        private Label _lblSaveNotice;
        private Button _btnTest;
        private Button _btnOpenDir;
        private Button _btnHotkey;
        private Icon _ownedIcon;
        private int _statusPillBaseY = 0;
        private int _cardTopY = 0;
        private int _bottomBarY = 0;

        private bool _isRecordingKey = false;
        private NativeMethods.LowLevelKeyboardProc _recordProc;
        private IntPtr _recordHook = IntPtr.Zero;

        private System.Windows.Forms.Timer _statusTimer;
        private bool _suppressEvents = false;

        private int S(int px) { return (int)Math.Round(px * _scale); }

        public SettingsForm()
        {
            _config = AppConfig.Load();

            using (Graphics g = CreateGraphics())
            {
                _scale = g.DpiX / 96f;
            }

            Text = "一键黑屏 · 控制台配置中心";
            BackColor = Color.FromArgb(15, 18, 25);
            ForeColor = Color.FromArgb(226, 232, 240);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            AutoScroll = true;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(S(760), S(812));
            MinimumSize = new Size(S(680), S(540));
            DoubleBuffered = true;

            try
            {
                _ownedIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (_ownedIcon != null) Icon = _ownedIcon;
            }
            catch { }

            BuildUi();
            LayoutResponsive();
            Resize += (s, e) => LayoutResponsive();
            SyncUiFromConfig();

            _statusTimer = new System.Windows.Forms.Timer();
            _statusTimer.Interval = 600;
            _statusTimer.Tick += (s, e) => RefreshLiveStatus();
            _statusTimer.Start();
            RefreshLiveStatus();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.EnableDarkTitleBar(Handle);
        }

        private void BuildUi()
        {
            int pad = S(22);
            int contentW = ClientSize.Width - pad * 2;
            int y = S(18);

            // Header
            var lblTitle = new Label
            {
                Text = "一键黑屏 · 控制台配置中心",
                Font = new Font("Microsoft YaHei UI", 14.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 250, 252),
                AutoSize = true,
                Location = new Point(pad, y)
            };
            Controls.Add(lblTitle);

            _statusPillBaseY = y + S(3);
            _lblStatusPill = new Label
            {
                Text = "● 待机就绪",
                Font = new Font("Microsoft YaHei UI", 9.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 211, 153),
                BackColor = Color.FromArgb(20, 38, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(S(136), S(28)),
                Location = new Point(ClientSize.Width - pad - S(136), _statusPillBaseY)
            };
            Controls.Add(_lblStatusPill);

            y += S(34);
            var lblSub = new Label
            {
                Text = "专为桌面控制台宏设计：点击「一键黑屏.exe」即刻按所选模式黑屏，再点一次或按唤醒键恢复亮屏。",
                Font = new Font("Microsoft YaHei UI", 9f),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(pad, y)
            };
            Controls.Add(lblSub);

            y += S(30);
            Controls.Add(CreateSectionHeader("1. 选择黑屏模式（点击卡片自由切换）", pad, y));
            y += S(28);

            // Two mode cards side-by-side
            int gap = S(14);
            int cardW = (contentW - gap) / 2;
            int cardH = S(238);
            _cardTopY = y;

            _cardPrivacy = BuildModeCard(
                new Rectangle(pad, y, cardW, cardH),
                "远程防窥黑屏",
                "推荐 · 远程桌面",
                Color.FromArgb(56, 189, 248),
                new[]
                {
                    "• 原理：铺设系统级防采集纯黑幕布（本地全黑、远程画面透明穿透）。",
                    "• 远程：ToDesk / 向日葵 / RustDesk / Parsec 正常看画面，远程操作不亮屏。",
                    "• 唤醒：仅响应下方设置的物理唤醒键，或再按一次控制台宏。",
                    "• 注意：主机保持唤醒不休眠；LCD 屏幕会保留轻微背光，OLED 为纯黑。"
                },
                out _badgePrivacy,
                _privacyBullets,
                () =>
                {
                    _config.Mode = ScreenMode.PrivacyOverlay;
                    SaveAndRefresh("已切换为：远程防窥黑屏");
                });
            Controls.Add(_cardPrivacy);

            _cardPowerOff = BuildModeCard(
                new Rectangle(pad + cardW + gap, y, cardW, cardH),
                "真关显示器电源",
                "彻底熄屏 · 省电",
                Color.FromArgb(251, 191, 36),
                new[]
                {
                    "• 原理：锁定主机不休眠后，发送指令关闭显示器硬件电源。",
                    "• 远程：彻底无背光最省电，适合 SSH、下载挂机、后台服务。",
                    "• 唤醒：按键盘、动鼠标，或再按一次控制台宏即可重新点亮。",
                    "• 注意：受 Windows 底层电源机制限制，远程模拟键鼠也会唤醒显示器。"
                },
                out _badgePowerOff,
                _powerOffBullets,
                () =>
                {
                    _config.Mode = ScreenMode.MonitorPowerOff;
                    SaveAndRefresh("已切换为：真关显示器电源");
                });
            Controls.Add(_cardPowerOff);

            y += cardH + S(18);
            _lblSec2 = CreateSectionHeader("2. 亮屏唤醒按键设置（远程防窥黑屏模式生效）", pad, y);
            Controls.Add(_lblSec2);
            y += S(28);

            // Wake Key Panel
            _wakePanel = new Panel
            {
                Location = new Point(pad, y),
                Size = new Size(contentW, S(196)),
                BackColor = Color.FromArgb(22, 26, 35)
            };
            _wakePanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(51, 65, 85), 1f))
                    e.Graphics.DrawRectangle(pen, 0, 0, _wakePanel.Width - 1, _wakePanel.Height - 1);
            };
            Controls.Add(_wakePanel);

            int wy = S(14);
            int wx = S(16);

            _rbWinHold = new RadioButton
            {
                Text = "按住 Windows 键（Win）亮屏（默认推荐 · 按住 0.4 秒防误触，且不会弹出开始菜单）",
                Font = new Font("Microsoft YaHei UI", 9.5f),
                ForeColor = Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Location = new Point(wx, wy),
                Cursor = Cursors.Hand
            };
            _rbWinHold.CheckedChanged += (s, e) =>
            {
                if (!_suppressEvents && _rbWinHold.Checked)
                {
                    _config.WakeMode = WakeKeyMode.HoldWinKey;
                    SaveAndRefresh("唤醒方式已更新：按住 Windows 键");
                }
            };
            _wakePanel.Controls.Add(_rbWinHold);

            wy += S(38);
            _rbCustomKey = new RadioButton
            {
                Text = "自定义指定按键亮屏：",
                Font = new Font("Microsoft YaHei UI", 9.5f),
                ForeColor = Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Location = new Point(wx, wy + S(3)),
                Cursor = Cursors.Hand
            };
            _rbCustomKey.CheckedChanged += (s, e) =>
            {
                if (!_suppressEvents && _rbCustomKey.Checked)
                {
                    _config.WakeMode = WakeKeyMode.CustomKey;
                    SaveAndRefresh("唤醒方式已更新：自定义按键 " + _config.CustomKeyName);
                }
            };
            _wakePanel.Controls.Add(_rbCustomKey);

            _btnRecordKey = CreateDarkButton("当前：F12（点击录制）", wx + S(178), wy - S(1), S(230), S(30), Color.FromArgb(30, 41, 59), Color.FromArgb(56, 189, 248));
            _btnRecordKey.Click += (s, e) => StartKeyRecording();
            _wakePanel.Controls.Add(_btnRecordKey);

            _chkCustomHold = new CheckBox
            {
                Text = "需要按住 0.4 秒（防误触）",
                Font = new Font("Microsoft YaHei UI", 9f),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(wx + S(422), wy + S(4)),
                Cursor = Cursors.Hand
            };
            _chkCustomHold.CheckedChanged += (s, e) =>
            {
                if (!_suppressEvents)
                {
                    _config.CustomRequireHold = _chkCustomHold.Checked;
                    SaveAndRefresh(_config.CustomRequireHold ? "自定义按键：长按 0.4 秒触发" : "自定义按键：轻按立即触发");
                }
            };
            _wakePanel.Controls.Add(_chkCustomHold);

            wy += S(44);
            _rbAnyKey = new RadioButton
            {
                Text = "任意本地物理键盘按键亮屏（按任何键立即亮屏，仍自动忽略远程软件打字）",
                Font = new Font("Microsoft YaHei UI", 9.5f),
                ForeColor = Color.FromArgb(241, 245, 249),
                AutoSize = true,
                Location = new Point(wx, wy),
                Cursor = Cursors.Hand
            };
            _rbAnyKey.CheckedChanged += (s, e) =>
            {
                if (!_suppressEvents && _rbAnyKey.Checked)
                {
                    _config.WakeMode = WakeKeyMode.AnyPhysicalKey;
                    SaveAndRefresh("唤醒方式已更新：任意物理按键");
                }
            };
            _wakePanel.Controls.Add(_rbAnyKey);

            wy += S(34);
            _chkAutoDnd = new CheckBox
            {
                Text = "防窥黑屏期间自动开启 Windows「请勿打扰」（退出后自动恢复，拦截 QQ 等右下角通知）",
                Font = new Font("Microsoft YaHei UI", 9.0f),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(wx + S(2), wy),
                Cursor = Cursors.Hand
            };
            _chkAutoDnd.CheckedChanged += (s, e) =>
            {
                if (!_suppressEvents)
                {
                    _config.AutoDnd = _chkAutoDnd.Checked;
                    SaveAndRefresh(_config.AutoDnd ? "已开启：黑屏期间自动勿扰" : "已关闭：黑屏期间保持系统通知状态");
                }
            };
            _wakePanel.Controls.Add(_chkAutoDnd);

            wy += S(30);
            var lblWakeTip = new Label
            {
                Text = "防呆兜底：3 秒内连按 2 次 Esc，或再点一次「一键黑屏.exe」均可强制亮屏。",
                Font = new Font("Microsoft YaHei UI", 8.5f),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(wx + S(2), wy)
            };
            _wakePanel.Controls.Add(lblWakeTip);

            y += S(196) + S(18);
            _lblSec3 = CreateSectionHeader("3. 控制台宏绑定参考（一键复制）", pad, y);
            Controls.Add(_lblSec3);
            y += S(28);

            // Macro reference box
            _macroPanel = new Panel
            {
                Location = new Point(pad, y),
                Size = new Size(contentW, S(78)),
                BackColor = Color.FromArgb(22, 26, 35)
            };
            _macroPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(51, 65, 85), 1f))
                    e.Graphics.DrawRectangle(pen, 0, 0, _macroPanel.Width - 1, _macroPanel.Height - 1);
            };
            Controls.Add(_macroPanel);

            string mainExePath = GetMainExePath();
            _lblPath = new Label
            {
                Text = "主程序路径：" + mainExePath,
                Font = new Font("Microsoft YaHei UI", 8.8f),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoEllipsis = true,
                Size = new Size(contentW - S(28), S(22)),
                Location = new Point(S(14), S(10))
            };
            _macroPanel.Controls.Add(_lblPath);

            int bx = S(14);
            int by = S(38);
            var btnCopyMain = CreateDarkButton("复制主程序路径", bx, by, S(136), S(28), Color.FromArgb(30, 41, 59), Color.FromArgb(226, 232, 240));
            btnCopyMain.Click += (s, e) => CopyToClipboard(mainExePath, "已复制「一键黑屏.exe」路径");
            _macroPanel.Controls.Add(btnCopyMain);

            var btnCopySwitch = CreateDarkButton("复制盲切模式命令", bx + S(146), by, S(150), S(28), Color.FromArgb(30, 41, 59), Color.FromArgb(226, 232, 240));
            btnCopySwitch.Click += (s, e) => CopyToClipboard("\"" + mainExePath + "\" --switch", "已复制 --switch 模式切换命令");
            _macroPanel.Controls.Add(btnCopySwitch);

            var btnCopyPriv = CreateDarkButton("复制防窥直达命令", bx + S(306), by, S(150), S(28), Color.FromArgb(30, 41, 59), Color.FromArgb(226, 232, 240));
            btnCopyPriv.Click += (s, e) => CopyToClipboard("\"" + mainExePath + "\" --privacy", "已复制 --privacy 直达命令");
            _macroPanel.Controls.Add(btnCopyPriv);

            var btnCopyOff = CreateDarkButton("复制关屏直达命令", bx + S(466), by, S(150), S(28), Color.FromArgb(30, 41, 59), Color.FromArgb(226, 232, 240));
            btnCopyOff.Click += (s, e) => CopyToClipboard("\"" + mainExePath + "\" --poweroff", "已复制 --poweroff 直达命令");
            _macroPanel.Controls.Add(btnCopyOff);

            _macroButtons = new Button[] { btnCopyMain, btnCopySwitch, btnCopyPriv, btnCopyOff };

            y += S(78) + S(20);
            _bottomBarY = y;

            // Bottom action bar
            _lblSaveNotice = new Label
            {
                Text = "✓ 所有更改均自动保存",
                Font = new Font("Microsoft YaHei UI", 9f),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(pad, y + S(10))
            };
            Controls.Add(_lblSaveNotice);

            _btnTest = CreateDarkButton(
                "安全测试 (8秒自动亮)",
                ClientSize.Width - pad - S(182),
                y,
                S(182),
                S(38),
                Color.FromArgb(14, 165, 233),
                Color.FromArgb(255, 255, 255));
            _btnTest.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            _btnTest.Click += (s, e) => LaunchMainExe("--test");
            Controls.Add(_btnTest);

            _btnOpenDir = CreateDarkButton(
                "打开程序目录",
                ClientSize.Width - pad - S(182) - S(12) - S(126),
                y,
                S(126),
                S(38),
                Color.FromArgb(30, 41, 59),
                Color.FromArgb(226, 232, 240));
            _btnOpenDir.Click += (s, e) =>
            {
                try { Process.Start("explorer.exe", Path.GetDirectoryName(Application.ExecutablePath)); } catch { }
            };
            Controls.Add(_btnOpenDir);

            _btnHotkey = CreateDarkButton(
                "全局快捷键",
                ClientSize.Width - pad - S(182) - S(12) - S(126) - S(12) - S(116),
                y,
                S(116),
                S(38),
                Color.FromArgb(30, 41, 59),
                Color.FromArgb(125, 211, 252));
            _btnHotkey.Click += (s, e) =>
            {
                using (var dlg = new HotkeySettingsForm())
                    dlg.ShowDialog(this);
            };
            Controls.Add(_btnHotkey);

            // Bottom spacer so AutoScroll always leaves clean padding below buttons
            _bottomSpacer = new Panel
            {
                Location = new Point(0, y + S(56)),
                Size = new Size(1, S(6)),
                BackColor = Color.Transparent
            };
            Controls.Add(_bottomSpacer);
        }

        private void LayoutResponsive()
        {
            if (_cardPrivacy == null || _cardPowerOff == null || _wakePanel == null || _macroPanel == null)
                return;

            int pad = S(22);
            int availW = Math.Max(S(620), ClientSize.Width);
            int contentW = availW - pad * 2;
            int gap = S(14);
            int cardW = (contentW - gap) / 2;
            int scrollY = AutoScrollPosition.Y;

            _lblStatusPill.Location = new Point(availW - pad - _lblStatusPill.Width, _statusPillBaseY + scrollY);

            _cardPrivacy.Location = new Point(pad, _cardTopY + scrollY);
            _cardPrivacy.Width = cardW;
            _cardPowerOff.Location = new Point(pad + cardW + gap, _cardTopY + scrollY);
            _cardPowerOff.Width = contentW - cardW - gap;

            int h1 = ReflowCard(_cardPrivacy, _badgePrivacy, _privacyBullets);
            int h2 = ReflowCard(_cardPowerOff, _badgePowerOff, _powerOffBullets);
            int cardH = Math.Max(S(238), Math.Max(h1, h2));
            _cardPrivacy.Height = cardH;
            _cardPowerOff.Height = cardH;

            int curY = _cardTopY + cardH + S(18);
            if (_lblSec2 != null) _lblSec2.Location = new Point(pad, curY + scrollY);
            curY += S(28);
            _wakePanel.Location = new Point(pad, curY + scrollY);
            _wakePanel.Width = contentW;

            curY += _wakePanel.Height + S(18);
            if (_lblSec3 != null) _lblSec3.Location = new Point(pad, curY + scrollY);
            curY += S(28);
            _macroPanel.Location = new Point(pad, curY + scrollY);
            _macroPanel.Width = contentW;
            _lblPath.Width = contentW - S(28);

            if (_macroButtons != null && _macroButtons.Length == 4)
            {
                int bx = S(14);
                int by = S(38);
                int btnGap = S(10);
                int btnW = Math.Max(S(110), (contentW - bx * 2 - btnGap * 3) / 4);
                for (int i = 0; i < 4; i++)
                {
                    _macroButtons[i].Location = new Point(bx + i * (btnW + btnGap), by);
                    _macroButtons[i].Width = btnW;
                }
            }

            curY += _macroPanel.Height + S(20);
            _bottomBarY = curY;

            int barY = _bottomBarY + scrollY;
            _lblSaveNotice.Location = new Point(pad, barY + S(10));
            _btnTest.Location = new Point(availW - pad - _btnTest.Width, barY);
            _btnOpenDir.Location = new Point(_btnTest.Left - S(12) - _btnOpenDir.Width, barY);
            if (_btnHotkey != null) _btnHotkey.Location = new Point(_btnOpenDir.Left - S(12) - _btnHotkey.Width, barY);
            if (_bottomSpacer != null)
            {
                _bottomSpacer.Location = new Point(0, barY + S(56));
            }

            _cardPrivacy.Invalidate();
            _cardPowerOff.Invalidate();
            _wakePanel.Invalidate();
            _macroPanel.Invalidate();
        }

        private int ReflowCard(ModeCardPanel card, Label badge, List<Label> bullets)
        {
            int px = S(16);
            badge.Location = new Point(card.Width - px - badge.Width, badge.Location.Y);
            int textW = Math.Max(S(160), card.Width - px * 2);
            int py = S(68);
            foreach (Label lbl in bullets)
            {
                lbl.MaximumSize = new Size(textW, 0);
                lbl.Location = new Point(px, py);
                py += lbl.PreferredHeight + S(7);
            }
            return py + S(10);
        }

        private Label CreateSectionHeader(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(x, y)
            };
        }

        private Button CreateDarkButton(string text, int x, int y, int w, int h, Color bg, Color fg)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = bg,
                ForeColor = fg,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Microsoft YaHei UI", 8.8f),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
            return btn;
        }

        private ModeCardPanel BuildModeCard(
            Rectangle bounds,
            string title,
            string tagText,
            Color accent,
            string[] bullets,
            out Label badgeLabel,
            List<Label> bulletList,
            Action onSelect)
        {
            var card = new ModeCardPanel
            {
                Bounds = bounds,
                AccentColor = accent
            };

            int px = S(16);
            int py = S(14);

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(248, 250, 252),
                AutoSize = true,
                Location = new Point(px, py),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            card.Controls.Add(lblTitle);

            badgeLabel = new Label
            {
                Text = "未选中",
                Font = new Font("Microsoft YaHei UI", 8.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = Color.FromArgb(30, 41, 59),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(S(68), S(22)),
                Location = new Point(bounds.Width - px - S(68), py + S(1)),
                Cursor = Cursors.Hand
            };
            card.Controls.Add(badgeLabel);

            py += S(28);
            var lblTag = new Label
            {
                Text = tagText,
                Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold),
                ForeColor = accent,
                AutoSize = true,
                Location = new Point(px, py),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
            card.Controls.Add(lblTag);

            py += S(26);
            int textW = bounds.Width - px * 2;
            foreach (string bullet in bullets)
            {
                var lbl = new Label
                {
                    Text = bullet,
                    Font = new Font("Microsoft YaHei UI", 8.6f),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    MaximumSize = new Size(textW, 0),
                    AutoSize = true,
                    Location = new Point(px, py),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };
                card.Controls.Add(lbl);
                bulletList.Add(lbl);
                lbl.Click += (s, e) => onSelect();
                py += lbl.PreferredHeight + S(7);
            }

            card.Click += (s, e) => onSelect();
            lblTitle.Click += (s, e) => onSelect();
            lblTag.Click += (s, e) => onSelect();
            badgeLabel.Click += (s, e) => onSelect();

            return card;
        }

        private void SyncUiFromConfig()
        {
            _suppressEvents = true;
            try
            {
                bool isPrivacy = (_config.Mode == ScreenMode.PrivacyOverlay);
                _cardPrivacy.Selected = isPrivacy;
                _cardPowerOff.Selected = !isPrivacy;

                _badgePrivacy.Text = isPrivacy ? "✓ 当前模式" : "点击选用";
                _badgePrivacy.ForeColor = isPrivacy ? Color.FromArgb(15, 23, 42) : Color.FromArgb(148, 163, 184);
                _badgePrivacy.BackColor = isPrivacy ? Color.FromArgb(56, 189, 248) : Color.FromArgb(30, 41, 59);

                _badgePowerOff.Text = !isPrivacy ? "✓ 当前模式" : "点击选用";
                _badgePowerOff.ForeColor = !isPrivacy ? Color.FromArgb(15, 23, 42) : Color.FromArgb(148, 163, 184);
                _badgePowerOff.BackColor = !isPrivacy ? Color.FromArgb(251, 191, 36) : Color.FromArgb(30, 41, 59);

                _cardPrivacy.Invalidate();
                _cardPowerOff.Invalidate();

                _rbWinHold.Checked = (_config.WakeMode == WakeKeyMode.HoldWinKey);
                _rbCustomKey.Checked = (_config.WakeMode == WakeKeyMode.CustomKey);
                _rbAnyKey.Checked = (_config.WakeMode == WakeKeyMode.AnyPhysicalKey);

                if (!_isRecordingKey)
                {
                    _btnRecordKey.Text = "当前：" + _config.CustomKeyName + "（点击录制）";
                }
                _chkCustomHold.Checked = _config.CustomRequireHold;
                if (_chkAutoDnd != null)
                {
                    _chkAutoDnd.Checked = _config.AutoDnd;
                }
            }
            finally
            {
                _suppressEvents = false;
            }
        }

        private void SaveAndRefresh(string notice)
        {
            string err;
            bool ok = _config.Save(out err);
            SyncUiFromConfig();
            if (ok)
            {
                _lblSaveNotice.Text = "✓ " + notice;
                _lblSaveNotice.ForeColor = Color.FromArgb(56, 189, 248);
            }
            else
            {
                _lblSaveNotice.Text = "✗ 配置保存失败：" + (err ?? "无写入权限");
                _lblSaveNotice.ForeColor = Color.FromArgb(248, 113, 113);
            }
        }

        private void CopyToClipboard(string text, string notice)
        {
            try
            {
                Clipboard.SetText(text);
                _lblSaveNotice.Text = "✓ " + notice;
                _lblSaveNotice.ForeColor = Color.FromArgb(52, 211, 153);
            }
            catch { }
        }

        private void StartKeyRecording()
        {
            if (_isRecordingKey)
            {
                StopKeyRecording();
                return;
            }

            _isRecordingKey = true;
            _btnRecordKey.Text = "请按任意键 (Esc取消)...";
            _btnRecordKey.BackColor = Color.FromArgb(14, 116, 144);
            _btnRecordKey.ForeColor = Color.White;

            _recordProc = RecordHookCallback;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                IntPtr hMod = NativeMethods.GetModuleHandle(curModule != null ? curModule.ModuleName : null);
                _recordHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _recordProc, hMod, 0);
            }
        }

        private void StopKeyRecording()
        {
            _isRecordingKey = false;
            if (_recordHook != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_recordHook);
                _recordHook = IntPtr.Zero;
            }
            _btnRecordKey.BackColor = Color.FromArgb(30, 41, 59);
            _btnRecordKey.ForeColor = Color.FromArgb(56, 189, 248);
            SyncUiFromConfig();
        }

        private IntPtr RecordHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && _isRecordingKey)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN)
                {
                    var info = (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(
                        lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));

                    uint vk = info.vkCode;
                    if (vk == NativeMethods.VK_ESCAPE)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            StopKeyRecording();
                            _lblSaveNotice.Text = "已取消录制唤醒键";
                            _lblSaveNotice.ForeColor = Color.FromArgb(148, 163, 184);
                        }));
                        return new IntPtr(1);
                    }

                    string friendly = NativeMethods.GetFriendlyKeyName(vk);

                    BeginInvoke(new Action(() =>
                    {
                        _config.CustomVkCode = vk;
                        _config.CustomKeyName = friendly;
                        _config.WakeMode = WakeKeyMode.CustomKey;
                        StopKeyRecording();
                        SaveAndRefresh("已录制自定义唤醒键：" + friendly);
                    }));

                    return new IntPtr(1);
                }
            }
            return NativeMethods.CallNextHookEx(_recordHook, nCode, wParam, lParam);
        }

        private string GetMainExePath()
        {
            string dir = Path.GetDirectoryName(Application.ExecutablePath);
            string preferred = Path.Combine(dir, "一键黑屏.exe");
            if (File.Exists(preferred)) return preferred;
            return Application.ExecutablePath;
        }

        private void LaunchMainExe(string args)
        {
            try
            {
                var psi = new ProcessStartInfo(GetMainExePath(), args);
                psi.UseShellExecute = false;
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("启动失败：" + ex.Message, "一键黑屏", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void RefreshLiveStatus()
        {
            bool running = Program.IsBlackScreenRunning();
            if (running)
            {
                _lblStatusPill.Text = "● 黑屏运行中";
                _lblStatusPill.ForeColor = Color.FromArgb(56, 189, 248);
                _lblStatusPill.BackColor = Color.FromArgb(20, 42, 58);
            }
            else
            {
                _lblStatusPill.Text = "● 待机就绪";
                _lblStatusPill.ForeColor = Color.FromArgb(52, 211, 153);
                _lblStatusPill.BackColor = Color.FromArgb(20, 38, 36);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            StopKeyRecording();
            if (_statusTimer != null)
            {
                _statusTimer.Stop();
                _statusTimer.Dispose();
                _statusTimer = null;
            }
            if (_ownedIcon != null)
            {
                _ownedIcon.Dispose();
                _ownedIcon = null;
            }
            base.OnFormClosed(e);
        }
    }

    internal static class Program
    {
        private const string MutexName = @"Local\Antigravity_BlackScreenToggle_Mutex_v1";
        private const string WakeEventName = @"Local\Antigravity_BlackScreenToggle_WakeEvent_v1";
        private const string SettingsMutexName = @"Local\Antigravity_BlackScreenToggle_Settings_v1";
        private const string SettingsWindowTitle = "一键黑屏 · 控制台配置中心";

        public static bool IsBlackScreenRunning()
        {
            try
            {
                using (Mutex m = Mutex.OpenExisting(MutexName))
                {
                    return m != null;
                }
            }
            catch
            {
                return false;
            }
        }

        [STAThread]
        private static int Main(string[] args)
        {
            NativeMethods.EnablePerMonitorDpiAwareness();

            bool forceWake = false;
            bool openUi = false;
            bool switchMode = false;
            int autoExitSeconds = 0;
            ScreenMode? explicitMode = null;

            foreach (string rawArg in args)
            {
                string arg = (rawArg ?? string.Empty).Trim().ToLowerInvariant();
                if (arg == "--privacy" || arg == "-p" || arg == "/privacy")
                {
                    explicitMode = ScreenMode.PrivacyOverlay;
                }
                else if (arg == "--poweroff" || arg == "--off" || arg == "-o" || arg == "/poweroff")
                {
                    explicitMode = ScreenMode.MonitorPowerOff;
                }
                else if (arg == "--wake" || arg == "-w" || arg == "/wake")
                {
                    forceWake = true;
                }
                else if (arg == "--ui" || arg == "--config" || arg == "--settings" || arg == "-u")
                {
                    openUi = true;
                }
                else if (arg == "--switch" || arg == "-s" || arg == "/switch")
                {
                    switchMode = true;
                }
                else if (arg == "--test" || arg == "-t")
                {
                    autoExitSeconds = 8;
                }
                else if (arg == "--hotkey-daemon")
                {
                    return HotkeyService.RunDaemon();
                }
                else if (arg == "--hotkey-stop")
                {
                    HotkeyService.StopDaemon();
                    HotkeyService.SetAutoStart(false);
                    return 0;
                }
            }

            string exeName = Path.GetFileNameWithoutExtension(Application.ExecutablePath) ?? string.Empty;
            if (!openUi && !switchMode && !forceWake && !explicitMode.HasValue)
            {
                if (exeName.IndexOf("设置", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    exeName.IndexOf("Config", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    exeName.IndexOf("UI", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    exeName.IndexOf("Switch", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    openUi = true;
                }
            }

            if (openUi)
            {
                bool settingsCreated;
                using (var settingsMutex = new Mutex(true, SettingsMutexName, out settingsCreated))
                {
                    if (!settingsCreated)
                    {
                        IntPtr existingHwnd = NativeMethods.FindWindow(null, SettingsWindowTitle);
                        if (existingHwnd != IntPtr.Zero)
                        {
                            NativeMethods.ShowWindow(existingHwnd, NativeMethods.SW_RESTORE);
                            NativeMethods.SetForegroundWindow(existingHwnd);
                        }
                        return 0;
                    }
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new SettingsForm());
                }
                return 0;
            }

            if (switchMode)
            {
                AppConfig cfg = AppConfig.Load();
                cfg.Mode = (cfg.Mode == ScreenMode.PrivacyOverlay)
                    ? ScreenMode.MonitorPowerOff
                    : ScreenMode.PrivacyOverlay;
                cfg.Save();

                string title = (cfg.Mode == ScreenMode.PrivacyOverlay)
                    ? "已切换：远程防窥黑屏"
                    : "已切换：真关显示器电源";
                string sub = (cfg.Mode == ScreenMode.PrivacyOverlay)
                    ? "本地全黑 · 远程正常操作且不亮屏"
                    : "关闭显示器硬件电源 · 主机保持唤醒";
                Color accent = (cfg.Mode == ScreenMode.PrivacyOverlay)
                    ? Color.FromArgb(56, 189, 248)
                    : Color.FromArgb(251, 191, 36);

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new HudToastForm(title, sub, accent, 1800));
                return 0;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, MutexName, out createdNew))
            {
                if (!createdNew)
                {
                    // Already active -> toggle OFF! Retry briefly in case first instance is still creating WakeEvent.
                    bool signaled = false;
                    for (int attempt = 0; attempt < 10; attempt++)
                    {
                        try
                        {
                            using (var existingWakeEvent = EventWaitHandle.OpenExisting(WakeEventName))
                            {
                                existingWakeEvent.Set();
                                signaled = true;
                                break;
                            }
                        }
                        catch
                        {
                            Thread.Sleep(15);
                        }
                    }
                    if (!signaled)
                    {
                        NativeMethods.WakeMonitorHardware(IntPtr.Zero);
                    }
                    return 0;
                }

                if (forceWake)
                {
                    NativeMethods.WakeMonitorHardware(IntPtr.Zero);
                    return 0;
                }

                AppConfig cfg = AppConfig.Load();
                ScreenMode mode = explicitMode.HasValue ? explicitMode.Value : cfg.Mode;

                bool eventCreated;
                using (var wakeEvent = new EventWaitHandle(false, EventResetMode.ManualReset, WakeEventName, out eventCreated))
                {
                    wakeEvent.Reset();
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new BlackScreenForm(mode, cfg, wakeEvent, autoExitSeconds));
                }
            }

            return 0;
        }
    }
}

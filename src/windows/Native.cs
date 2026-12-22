using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace WindowPin
{
    internal sealed class WindowEntry
    {
        internal readonly IntPtr Handle;
        internal int Number { get; set; }
        internal readonly bool Auxiliary;
        internal readonly string Caption, App;
        readonly uint tid, pid;

        internal WindowEntry(IntPtr handle, int number, string caption, string app, uint tid, uint pid, bool auxiliary = false)
        {
            Handle = handle;
            Number = number;
            Auxiliary = auxiliary;
            Caption = caption;
            App = app;
            this.tid = tid;
            this.pid = pid;
        }

        public override string ToString() { return Number + ".  " + Caption; }
        internal bool StillExists()
        {
            uint current;
            return Native.GetWindowThreadProcessId(Handle, out current) == tid && current == pid;
        }
    }

    internal static class Native
    {
        internal const int Style = -16, ExStyle = -20;
        internal const int Frame = 0x00C40000;  // WS_CAPTION | WS_THICKFRAME
        internal const int Edges = 0x00020301;  // modal, window, client and static edges
        internal const uint NoActivate = 0x0010 | 0x0200; // also SWP_NOOWNERZORDER
        internal const uint Async = 0x4000, FrameChanged = 0x0020, KeepBounds = 0x0003;
        [StructLayout(LayoutKind.Sequential)]
        internal struct Rect
        {
            internal int Left, Top, Right, Bottom;
            internal Rect(Rectangle r) { Left = r.Left; Top = r.Top; Right = r.Right; Bottom = r.Bottom; }
            internal Rectangle Bounds { get { return Rectangle.FromLTRB(Left, Top, Right, Bottom); } }
        }
        [StructLayout(LayoutKind.Sequential)]
        internal struct Placement
        {
            internal int Length, Flags, Show;
            internal Point Min, Max;
            internal Rect Normal;
        }
        [StructLayout(LayoutKind.Sequential)]
        internal struct Thumbnail
        {
            internal uint Flags;
            internal Rect Destination, Source;
            internal byte Opacity;
            internal int Visible, ClientOnly;
        }

        internal delegate bool EnumProc(IntPtr hwnd, IntPtr data);
        internal delegate IntPtr KeyProc(int code, IntPtr message, IntPtr data);
        [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
        [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc callback, IntPtr data);
        [DllImport("user32.dll")] static extern IntPtr GetShellWindow();
        [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr hwnd, uint cmd);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromRect(ref Rect rect, uint flags);
        [DllImport("user32.dll")] static extern bool GetLayeredWindowAttributes(IntPtr hwnd, out uint key, out byte alpha, out uint flags);
        [DllImport("user32.dll")] internal static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool IsIconic(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool IsZoomed(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool IsHungAppWindow(IntPtr hwnd);
        [DllImport("user32.dll")] internal static extern bool GetWindowRect(IntPtr hwnd, out Rect rect);
        [DllImport("user32.dll")] internal static extern bool GetWindowPlacement(IntPtr hwnd, ref Placement placement);
        [DllImport("user32.dll")] internal static extern bool SetWindowPlacement(IntPtr hwnd, ref Placement placement);
        [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint pid);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr hwnd, StringBuilder buffer, int size);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern int SetWindowLong(IntPtr hwnd, int index, int bits);
        [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int width, int height, uint flags);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr w, string value);
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern IntPtr SetWindowsHookEx(int id, KeyProc callback, IntPtr module, uint thread);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr GetModuleHandle(string name);
        [DllImport("user32.dll")] internal static extern bool UnhookWindowsHookEx(IntPtr hook);
        [DllImport("user32.dll")] internal static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr message, IntPtr data);
        [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr hwnd, int attribute, out int value, int size);
        [DllImport("dwmapi.dll")] internal static extern int DwmRegisterThumbnail(IntPtr dest, IntPtr source, out IntPtr thumbnail);
        [DllImport("dwmapi.dll")] internal static extern int DwmUnregisterThumbnail(IntPtr thumbnail);
        [DllImport("dwmapi.dll")] internal static extern int DwmQueryThumbnailSourceSize(IntPtr thumbnail, out Size size);
        [DllImport("dwmapi.dll")] internal static extern int DwmUpdateThumbnailProperties(IntPtr thumbnail, ref Thumbnail properties);

        internal static void UsePhysicalPixels()
        {
            try
            {
                if (SetThreadDpiAwarenessContext(new IntPtr(-4)) == IntPtr.Zero)
                    SetThreadDpiAwarenessContext(new IntPtr(-3));
            }
            catch (EntryPointNotFoundException) { SetProcessDPIAware(); }
        }

        // WS_VISIBLE also covers non-activating overlays and tiny IPC helpers.
        // Classify those by behavior, never by an application's title or process name.
        static bool IsAuxiliary(IntPtr hwnd)
        {
            const int Tool = 0x80, NoActivateWindow = 0x08000000, AppWindow = 0x40000;
            const int Layered = 0x80000, Transparent = 0x20;
            const uint Owner = 4, Alpha = 2;
            int ex = GetWindowLong(hwnd, ExStyle);
            if ((ex & NoActivateWindow) != 0) return true;
            if ((ex & AppWindow) == 0 && ((ex & Tool) != 0 ||
                (GetWindow(hwnd, Owner) != IntPtr.Zero && (GetWindowLong(hwnd, Style) & 0x00C00000) == 0))) return true;
            if ((ex & Layered) != 0)
            {
                uint key, flags; byte alpha;
                if ((ex & Transparent) != 0 || (GetLayeredWindowAttributes(hwnd, out key, out alpha, out flags) &&
                    (flags & Alpha) != 0 && alpha == 0)) return true;
            }
            // Windows often parks minimized apps far outside the virtual screen.
            if (IsIconic(hwnd)) return false;
            Rect rect;
            return GetWindowRect(hwnd, out rect) && (rect.Right - rect.Left < 24 || rect.Bottom - rect.Top < 24 ||
                MonitorFromRect(ref rect, 0) == IntPtr.Zero);
        }

        internal static List<WindowEntry> ListWindows(IntPtr picker)
        {
            var entries = new List<WindowEntry>();
            var helpers = new List<WindowEntry>();
            var apps = new Dictionary<uint,string>();
            var title = new StringBuilder(2048);
            IntPtr shell = GetShellWindow();
            EnumWindows(delegate(IntPtr hwnd, IntPtr unused) {
                if (hwnd == shell || hwnd == picker || !IsWindowVisible(hwnd)) return true;
                if (GetWindowText(hwnd, title, title.Capacity) == 0) return true;
                int cloaked;
                if (DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && cloaked != 0) return true;
                string caption = title.ToString().Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ').Trim();
                if (caption.Length == 0) return true;
                uint pid;
                uint tid = GetWindowThreadProcessId(hwnd, out pid);
                if (tid == 0) return true;
                string app;
                if (!apps.TryGetValue(pid, out app))
                {
                    try { using (var proc = Process.GetProcessById((int)pid)) app = proc.ProcessName; }
                    catch (Exception) { app = "应用窗口"; }
                    apps[pid] = app;
                }
                bool auxiliary = IsAuxiliary(hwnd);
                (auxiliary ? helpers : entries).Add(new WindowEntry(hwnd, 0, caption, app, tid, pid, auxiliary));
                return true;
            }, IntPtr.Zero);
            // Keep regular window numbers stable when toggling the extra rows.
            entries.AddRange(helpers);
            for (int i = 0; i < entries.Count; ++i) entries[i].Number = i + 1;
            return entries;
        }

        internal static bool IsTopmost(IntPtr hwnd)
        {
            return (GetWindowLong(hwnd, ExStyle) & 8) != 0;
        }

        // Touch only the bits that control window decorations, not other application state.
        internal static bool SetFrameBits(IntPtr hwnd, int index, int mask, int saved)
        {
            int current = GetWindowLong(hwnd, index);
            int value = (current & ~mask) | (saved & mask);
            if (value == current) return true;
            SetWindowLong(hwnd, index, value);
            return (GetWindowLong(hwnd, index) & mask) == (saved & mask);
        }

        internal static bool SetPinned(IntPtr hwnd, bool pin)
        {
            return SetWindowPos(hwnd, new IntPtr(pin ? -1 : -2), 0, 0, 0, 0, NoActivate | KeepBounds | Async);
        }
    }
}

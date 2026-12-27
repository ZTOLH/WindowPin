using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Win32.SafeHandles;

namespace WindowPin
{
    internal sealed class WindowEntry
    {
        internal readonly IntPtr Handle;
        internal int Number { get; set; }
        internal readonly bool Auxiliary, Minimized;
        internal readonly string Caption, App;
        readonly uint tid, pid;
        internal uint Pid { get { return pid; } }
        internal uint ThreadId { get { return tid; } }

        internal WindowEntry(IntPtr handle, int number, string caption, string app, uint tid, uint pid, bool auxiliary = false, bool minimized = false)
        {
            Handle = handle;
            Number = number;
            Auxiliary = auxiliary;
            Minimized = minimized;
            Caption = caption;
            App = app;
            this.tid = tid;
            this.pid = pid;
        }

        internal bool SameWindow(WindowEntry other)
        {
            return other != null && Handle == other.Handle && pid == other.pid && tid == other.tid;
        }
        internal bool SameRow(WindowEntry other)
        {
            return SameWindow(other) && Caption == other.Caption && App == other.App &&
                Auxiliary == other.Auxiliary && Minimized == other.Minimized;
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
        [DllImport("user32.dll")] internal static extern bool ShowWindowAsync(IntPtr hwnd, int command);
        [DllImport("user32.dll")] internal static extern bool SetForegroundWindow(IntPtr hwnd);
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

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessageTimeout(IntPtr hwnd, uint message, IntPtr parameter, IntPtr dpi,
            uint flags, uint milliseconds, out IntPtr value);
        [DllImport("user32.dll", EntryPoint = "GetClassLongPtrW")]
        static extern IntPtr GetClassIcon64(IntPtr hwnd, int index);
        [DllImport("user32.dll", EntryPoint = "GetClassLongW")]
        static extern IntPtr GetClassIcon32(IntPtr hwnd, int index);
        [DllImport("user32.dll", EntryPoint = "LoadIconW")]
        static extern IntPtr LoadSharedIcon(IntPtr module, IntPtr name);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern uint RegisterWindowMessage(string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern bool SetProp(IntPtr hwnd, string name, IntPtr value);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern IntPtr RemoveProp(IntPtr hwnd, string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetProp(IntPtr hwnd, string name);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool PostMessage(IntPtr hwnd, uint message, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] static extern bool AllowSetForegroundWindow(uint pid);

        [DllImport("kernel32.dll")] static extern SafeWaitHandle OpenProcess(uint access, bool inherit, uint pid);
        [DllImport("kernel32.dll")] static extern uint WaitForSingleObject(SafeWaitHandle handle, uint timeout);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        static extern bool QueryFullProcessImageName(SafeWaitHandle process, uint flags, StringBuilder name, ref int length);

        internal static SafeWaitHandle WatchLaunchableProcess(uint pid) { return OpenProcess(0x00101000, false, pid); }

        internal static string ProcessImage(SafeWaitHandle process)
        {
            var name = new StringBuilder(32768);
            int length = name.Capacity;
            return !process.IsInvalid && QueryFullProcessImageName(process, 0, name, ref length) ? name.ToString() : null;
        }

        // Observe the original process, not just its recyclable PID. No process memory access.
        internal static SafeWaitHandle WatchProcess(uint pid) { return OpenProcess(0x00100000, false, pid); } // SYNCHRONIZE
        internal static bool ProcessRunning(SafeWaitHandle process) { return WaitForSingleObject(process, 0) == 258; } // WAIT_TIMEOUT

        internal static bool TryOpenPicker(string marker, uint message)
        {
            if (message == 0) return false;
            bool sent = false;
            EnumWindows(delegate(IntPtr hwnd, IntPtr data) {
                if (GetProp(hwnd, marker) == IntPtr.Zero) return true;
                uint pid;
                if (GetWindowThreadProcessId(hwnd, out pid) == 0) return true;
                // A successful PostMessage can still target an unresponsive message queue.
                // Make a bounded liveness check before telling the new launcher it can exit.
                IntPtr ignored;
                if (SendMessageTimeout(hwnd, 0, IntPtr.Zero, IntPtr.Zero, 3, 150, out ignored) == IntPtr.Zero)
                    return true; // WM_NULL, SMTO_BLOCK | SMTO_ABORTIFHUNG
                // Grant only the WindowPin instance we found permission to come forward.
                AllowSetForegroundWindow(pid);
                sent = PostMessage(hwnd, message, IntPtr.Zero, IntPtr.Zero);
                return !sent;
            }, IntPtr.Zero);
            return sent;
        }

        internal static Icon CopyWindowIcon(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero || IsHungAppWindow(hwnd)) return null;
            IntPtr generic = LoadSharedIcon(IntPtr.Zero, new IntPtr(32512)); // IDI_APPLICATION, not an app-specific icon.
            // Prefer the actual window icon, since windows in the same process may have different icons.
            foreach (int kind in new[] { 2, 0, 1 }) // ICON_SMALL2, ICON_SMALL, ICON_BIG
            {
                IntPtr handle;
                if (SendMessageTimeout(hwnd, 0x007F, new IntPtr(kind), IntPtr.Zero, 3, 40, out handle) == IntPtr.Zero)
                    break; // Don't send repeated requests to an unresponsive GUI thread.
                var copy = CloneIcon(handle, generic);
                if (copy != null) return copy;
            }
            foreach (int field in new[] { -34, -14 }) // GCLP_HICONSM, GCLP_HICON
            {
                var handle = IntPtr.Size == 8 ? GetClassIcon64(hwnd, field) : GetClassIcon32(hwnd, field);
                var copy = CloneIcon(handle, generic);
                if (copy != null) return copy;
            }
            return null;
        }

        static Icon CloneIcon(IntPtr handle, IntPtr generic)
        {
            if (handle == IntPtr.Zero || handle == generic) return null;
            // The HWND owns the original HICON. Keep an independent copy for as long as the tray entry exists.
            try { using (var borrowed = Icon.FromHandle(handle)) return (Icon)borrowed.Clone(); }
            catch (ArgumentException) { return null; }
            catch (ExternalException) { return null; }
        }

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

        internal static List<WindowEntry> ListWindows(IntPtr picker, uint onlyPid = 0)
        {
            var entries = new List<WindowEntry>();
            var helpers = new List<WindowEntry>();
            var apps = new Dictionary<uint,string>();
            var title = new StringBuilder(2048);
            IntPtr shell = GetShellWindow();
            EnumWindows(delegate(IntPtr hwnd, IntPtr unused) {
                if (hwnd == shell || hwnd == picker || !IsWindowVisible(hwnd)) return true;
                uint pid;
                uint tid = GetWindowThreadProcessId(hwnd, out pid);
                if (tid == 0 || (onlyPid != 0 && pid != onlyPid)) return true;
                if (GetWindowText(hwnd, title, title.Capacity) == 0) return true;
                int cloaked;
                if (DwmGetWindowAttribute(hwnd, 14, out cloaked, sizeof(int)) == 0 && cloaked != 0) return true;
                string caption = title.ToString().Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ').Trim();
                if (caption.Length == 0) return true;
                string app;
                if (!apps.TryGetValue(pid, out app))
                {
                    try { using (var proc = Process.GetProcessById((int)pid)) app = proc.ProcessName; }
                    catch (Exception) { app = "应用窗口"; }
                    apps[pid] = app;
                }
                bool auxiliary = IsAuxiliary(hwnd);
                (auxiliary ? helpers : entries).Add(new WindowEntry(hwnd, 0, caption, app, tid, pid, auxiliary, IsIconic(hwnd)));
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

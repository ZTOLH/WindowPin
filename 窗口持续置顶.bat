@echo off
setlocal DisableDelayedExpansion
set "WINDOW_PIN_SOURCE=%~f0"
start "" "%SystemRoot%\System32\WindowsPowerShell\v1.0\powershell.exe" -NoLogo -NoProfile -STA -WindowStyle Hidden -Command "$ErrorActionPreference='Stop'; Add-Type -AssemblyName System.Windows.Forms; try { $text=[IO.File]::ReadAllText($env:WINDOW_PIN_SOURCE,[Text.Encoding]::UTF8); $mark='// BEGIN WINDOW PIN'; $i=$text.LastIndexOf($mark,[StringComparison]::Ordinal); if ($i -lt 0) { throw 'Missing Window Pin source.' }; Add-Type -ReferencedAssemblies System.Windows.Forms,System.Drawing -TypeDefinition ($text.Substring($i+$mark.Length)); [WindowPin.Program]::Run() } catch { [void][System.Windows.Forms.MessageBox]::Show($_.Exception.GetBaseException().Message,'Window Pin'); exit 1 }"
exit /b
// BEGIN WINDOW PIN
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowPin
{
    public static class Program
    {
        public static void Run()
        {
            Native.UsePhysicalPixels();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            bool first;
            using (var instance = new Mutex(true, @"Local\WindowPin.Codex.743390AA", out first))
            {
                if (!first)
                {
                    MessageBox.Show("持续置顶工具已在运行，请先退出已有窗口。", "窗口持续置顶");
                    return;
                }
                try
                {
                    using (var form = new PinForm())
                        Application.Run(form);
                }
                finally { instance.ReleaseMutex(); }
            }
        }
    }


    internal sealed class DoubleEsc
    {
        private bool held;
        private bool primed;
        private long firstPress;

        internal bool Note(bool down, long now)
        {
            if (!down) { held = false; return false; }
            if (held) return false;
            held = true;
            if (primed && now - firstPress <= 600)
            {
                primed = false;
                return true;
            }
            primed = true;
            firstPress = now;
            return false;
        }
    }


    internal sealed class WindowEntry
    {
        internal readonly IntPtr Handle;
        internal readonly int Number;
        internal readonly string Caption, App;
        readonly uint tid, pid;

        internal WindowEntry(IntPtr handle, int number, string caption, string app, uint tid, uint pid)
        {
            Handle = handle;
            Number = number;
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
        [DllImport("user32.dll")] internal static extern bool DestroyIcon(IntPtr icon);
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

        internal static List<WindowEntry> ListWindows(IntPtr picker)
        {
            var entries = new List<WindowEntry>();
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
                entries.Add(new WindowEntry(hwnd, entries.Count + 1, caption, app, tid, pid));
                return true;
            }, IntPtr.Zero);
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

    // A session owns exactly one HWND and rolls back even a partially applied change.
    internal sealed class PinSession : IDisposable
    {
        internal readonly WindowEntry Target;
        internal readonly bool Full;
        readonly bool topmost, restorePlacement;
        readonly int style, extended;
        Native.Placement original;
        bool changed;
        IntPtr H { get { return Target.Handle; } }

        internal PinSession(WindowEntry target, bool full)
        {
            Target = target;
            Full = full;
            topmost = Native.IsTopmost(H);
            restorePlacement = full || Native.IsIconic(H);
            style = Native.GetWindowLong(H, Native.Style);
            extended = Native.GetWindowLong(H, Native.ExStyle);
            original.Length = Marshal.SizeOf(typeof(Native.Placement));
            if (!Native.GetWindowPlacement(H, ref original) || Native.IsHungAppWindow(H))
                throw new InvalidOperationException("该窗口暂时没有响应，请稍后重试。");
        }

        internal bool Apply(bool first)
        {
            if (!Target.StillExists()) return false;
            if (!Native.IsWindowVisible(H)) return !first;
            if (!first && (Native.IsIconic(H) || Native.IsHungAppWindow(H))) return true;
            changed = true;
            if (Native.IsIconic(H) || (Full && Native.IsZoomed(H)))
            {
                var normal = original;
                normal.Flags = 0;
                normal.Show = 4; // SW_SHOWNOACTIVATE, normal rather than maximized
                if (!Native.SetWindowPlacement(H, ref normal)) return false;
            }
            if (Full)
            {
                bool decorations = (Native.GetWindowLong(H, Native.Style) & Native.Frame) != 0 ||
                                   (Native.GetWindowLong(H, Native.ExStyle) & Native.Edges) != 0;
                // Bounds includes the taskbar, unlike WorkingArea. Never span other displays.
                Rectangle screen = Screen.FromHandle(H).Bounds;
                Native.Rect current;
                if (first || decorations || !Native.GetWindowRect(H, out current) || current.Bounds != screen)
                {
                    if (!Native.SetFrameBits(H, Native.Style, Native.Frame, 0) ||
                        !Native.SetFrameBits(H, Native.ExStyle, Native.Edges, 0)) return false;
                    uint flags = Native.NoActivate | Native.FrameChanged;
                    if (!first) flags |= Native.Async;
                    return Native.SetWindowPos(H, new IntPtr(-1), screen.X, screen.Y, screen.Width, screen.Height, flags);
                }
            }
            return Native.SetPinned(H, true);
        }

        public void Dispose()
        {
            if (!changed || !Target.StillExists()) return;
            changed = false;
            if (Full)
            {
                Native.SetFrameBits(H, Native.Style, Native.Frame, style);
                Native.SetFrameBits(H, Native.ExStyle, Native.Edges, extended);
            }
            if (restorePlacement)
            {
                var saved = original;
                if (saved.Show == 1) saved.Show = 4;
                Native.SetWindowPlacement(H, ref saved);
            }
            uint flags = Native.NoActivate | Native.KeepBounds | (Full ? Native.FrameChanged : 0);
            Native.SetWindowPos(H, new IntPtr(topmost ? -1 : -2), 0, 0, 0, 0, flags | Native.Async);
        }
    }

    internal static class Ink
    {
        internal static readonly Color Page = Color.FromArgb(246, 248, 252);
        internal static readonly Color Text = Color.FromArgb(23, 34, 58);
        internal static readonly Color Muted = Color.FromArgb(91, 107, 132);
        internal static readonly Color Line = Color.FromArgb(219, 226, 238);
        internal static readonly Color Blue = Color.FromArgb(41, 89, 223);
        internal static readonly Color Tint = Color.FromArgb(233, 240, 255);
        internal static readonly Color Danger = Color.FromArgb(183, 47, 59);
        internal static float Scale;
        internal static Font Small, Body, Strong, Heading, Key;
        internal static int P(int n) { return (int)Math.Round(n * Scale); }
        internal static Rectangle R(int x, int y, int w, int h) { return new Rectangle(P(x), P(y), P(w), P(h)); }
        internal static Font Face(int size, FontStyle style)
        {
            return new Font("Microsoft YaHei UI", size * Scale, style, GraphicsUnit.Pixel);
        }
        internal static void Init(float scale)
        {
            Scale = scale;
            Body = Face(15, FontStyle.Regular);
            Small = Face(13, FontStyle.Regular);
            Strong = Face(15, FontStyle.Bold);
            Heading = Face(23, FontStyle.Bold);
            Key = new Font("Segoe UI", 13 * scale, FontStyle.Bold, GraphicsUnit.Pixel);
        }
        internal static void Write(Graphics g, string value, Font font, Color color, Rectangle area, bool center = false)
        {
            TextRenderer.DrawText(g, value, font, area, color, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine |
                TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding |
                (center ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left));
        }
        internal static void Box(Graphics g, Rectangle box, int radius, Color fill, Color line)
        {
            int d = Math.Min(Math.Min(box.Width, box.Height) - 1, P(radius * 2));
            if (d <= 0) return;
            using (var path = new GraphicsPath())
            {
                int r = box.Right - 1 - d, b = box.Bottom - 1 - d;
                path.AddArc(box.X, box.Y, d, d, 180, 90);
                path.AddArc(r, box.Y, d, d, 270, 90);
                path.AddArc(r, b, d, d, 0, 90);
                path.AddArc(box.X, b, d, d, 90, 90);
                path.CloseFigure();
                using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (!line.IsEmpty) using (var pen = new Pen(line, Math.Max(1, Scale))) g.DrawPath(pen, path);
            }
        }
        // All symbols use the same 24-unit coordinate system; no icon files or symbol font required.
        internal static void Glyph(Graphics g, string name, Color color, Rectangle rect)
        {
            var state = g.Save();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TranslateTransform(rect.Left, rect.Top);
            g.ScaleTransform(rect.Width / 24f, rect.Height / 24f);
            using (var pen = new Pen(color, 1.9f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                if (name == "pin")
                {
                    g.TranslateTransform(12, 12); g.RotateTransform(34);
                    g.DrawPolygon(pen, new Point[] { new Point(-5,-9), new Point(5,-9), new Point(4,-7),
                        new Point(4,-2), new Point(7,2), new Point(-7,2), new Point(-4,-2), new Point(-4,-7) });
                    g.DrawLine(pen, 0, 2, 0, 10);
                }
                if (name == "find") { g.DrawEllipse(pen, 3, 3, 13, 13); g.DrawLine(pen, 15, 15, 21, 21); }
                if (name == "clear") { g.DrawLine(pen, 6, 6, 18, 18); g.DrawLine(pen, 6, 18, 18, 6); }
                if (name == "tick") { pen.Width = 2.5f; g.DrawLines(pen, new Point[] {new Point(5,12), new Point(10,17), new Point(20,7)}); }
                if (name == "reload")
                {
                    g.DrawArc(pen, 4, 4, 16, 16, 22, 295);
                    g.DrawLines(pen, new Point[] {new Point(19,2), new Point(19,8), new Point(13,8)});
                }
                if (name == "enter")
                {
                    g.DrawLines(pen, new Point[] {new Point(20,5), new Point(20,14), new Point(4,14), new Point(9,9)});
                    g.DrawLine(pen, 4, 14, 9, 19);
                }
                if (name == "screen")
                {
                    g.DrawRectangle(pen, 2, 4, 20, 13); g.DrawLine(pen, 12, 17, 12, 21); g.DrawLine(pen, 8, 21, 16, 21);
                }
            }
            g.Restore(state);
        }
        internal static Icon Logo()
        {
            using (var bitmap = new Bitmap(48,48))
            using (var g = Graphics.FromImage(bitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Box(g, new Rectangle(0,0,48,48), 10, Blue, Color.Empty);
                Glyph(g, "pin", Color.White, new Rectangle(6,6,36,36));
                IntPtr handle = bitmap.GetHicon();
                try { return (Icon)Icon.FromHandle(handle).Clone(); }
                finally { Native.DestroyIcon(handle); }
            }
        }
    }

    // A native list keeps scrolling, keyboard navigation and accessibility. The list
    // has its own HWND, so the form's back buffer alone cannot prevent row flicker.
    internal sealed class WindowList : ListBox
    {
        int hot = -1, previousSelection = -1;
        Point pointer = new Point(-1, -1);

        internal WindowList()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
        }

        void DirtyRow(int index)
        {
            if (!IsHandleCreated || index < 0 || index >= Items.Count) return;
            Rectangle row = GetItemRectangle(index);
            if (row.IntersectsWith(ClientRectangle)) Invalidate(row);
        }

        void Track(Point p)
        {
            pointer = p;
            int next = ClientRectangle.Contains(p) ? IndexFromPoint(p) : -1;
            if (hot == next) return;
            int last = hot;
            hot = next;
            // A selected row always has the same blue background, even on hover.
            if (last != SelectedIndex) DirtyRow(last);
            if (next != SelectedIndex) DirtyRow(next);
        }

        internal void ResetPointer() { Track(new Point(-1, -1)); }
        protected override void OnMouseMove(MouseEventArgs e) { Track(e.Location); base.OnMouseMove(e); }
        protected override void OnMouseLeave(EventArgs e) { ResetPointer(); base.OnMouseLeave(e); }

        protected override void WndProc(ref Message m)
        {
            // The row underneath a stationary pointer changes when the viewport moves.
            const int WM_MOUSEWHEEL = 0x20A, WM_VSCROLL = 0x115, LB_SETTOPINDEX = 0x197, WM_KEYDOWN = 0x100;
            bool scroll = m.Msg == WM_MOUSEWHEEL || m.Msg == WM_VSCROLL || m.Msg == LB_SETTOPINDEX || m.Msg == WM_KEYDOWN;
            base.WndProc(ref m);
            if (scroll && IsHandleCreated) Track(pointer);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            int next = SelectedIndex;
            if (next != previousSelection)
            {
                DirtyRow(previousSelection);
                DirtyRow(next);
                previousSelection = next;
                Track(pointer);
            }
            base.OnSelectedIndexChanged(e);
        }

        // Selection and focus can also trigger immediate native WM_DRAWITEM calls.
        // Defer those draws to the same buffered paint pass as hover and scrolling.
        protected override void OnDrawItem(DrawItemEventArgs e) { DirtyRow(e.Index); }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.FillRectangle(Brushes.White, e.ClipRectangle);
            int selected = SelectedIndex;
            for (int i = Math.Max(0, TopIndex); i < Items.Count; ++i)
            {
                Rectangle row = GetItemRectangle(i);
                if (row.Top >= e.ClipRectangle.Bottom) break;
                if (!row.IntersectsWith(e.ClipRectangle)) continue;
                DrawItemState state = i == selected ? DrawItemState.Selected :
                    (i == hot ? DrawItemState.HotLight : DrawItemState.None);
                base.OnDrawItem(new DrawItemEventArgs(e.Graphics, Font, row, i, state));
            }
        }
    }

    internal sealed class ActionButton : Button
    {
        readonly string symbol;
        readonly bool primary;
        bool hover;
        internal ActionButton(string label, string glyph, bool blue)
        {
            Text = label; symbol = glyph; primary = blue;
            Font = blue ? Ink.Strong : Ink.Body;
            Cursor = Cursors.Hand;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fg = primary ? Color.White : Ink.Text;
            Color fill = primary ? (hover ? Color.FromArgb(28,68,188) : Ink.Blue) : (hover ? Ink.Tint : Color.White);
            bool clear = symbol == "clear";
            if (!Enabled) fill = Color.FromArgb(168,182,207);
            Ink.Box(g, ClientRectangle, 9, fill, clear || primary ? Color.Empty : Ink.Line);
            int icon = Ink.P(18);
            if (clear) Ink.Glyph(g, symbol, Ink.Muted, new Rectangle((Width-icon)/2,(Height-icon)/2,icon,icon));
            else
            {
                int gap = symbol == null ? 0 : icon + Ink.P(8);
                var area = new Rectangle(primary ? 0 : gap, 0, Width - gap, Height);
                Ink.Write(g, Text, Font, fg, area, true);
                if (symbol != null)
                {
                    int w = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
                    int x = primary ? (Width+w+gap)/2-icon : (Width-w-gap)/2;
                    Ink.Glyph(g, symbol, fg, new Rectangle(x, (Height-icon)/2, icon, icon));
                }
            }
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle,-5,-5),fg,fill);
        }
    }

    internal sealed class FullSwitch : CheckBox
    {
        internal FullSwitch()
        {
            Text = "无边框全屏";
            Cursor = Cursors.Hand;
            BackColor = Color.White;
            AutoSize = false;
            Checked = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Ink.Write(g, Text, Ink.Body, Ink.Text, ClientRectangle);
            int h = Ink.P(24), w = Ink.P(44), y = (Height-h)/2;
            int pad = Ink.P(3), d = h - 2*pad;
            Ink.Box(g, new Rectangle(Width-w,y,w,h), 12, Checked ? Ink.Blue : Color.FromArgb(146,158,178), Color.Empty);
            g.FillEllipse(Brushes.White, Checked ? Width-pad-d : Width-w+pad, y+pad, d, d);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, ClientRectangle);
        }
    }

    internal sealed class PinForm : Form
    {
        readonly WindowList list = new WindowList();
        readonly TextBox number = new TextBox();
        readonly ActionButton start, refresh, clear, stop;
        readonly FullSwitch full;
        readonly Label feedback = new Label();
        readonly ToolTip tip = new ToolTip();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly Native.KeyProc keyProc;
        readonly DoubleEsc escape = new DoubleEsc();
        readonly Stopwatch clock = Stopwatch.StartNew();
        List<WindowEntry> entries = new List<WindowEntry>();
        PinSession session;
        bool exitRequested, filtering;
        IntPtr hook, thumbnail;
        WindowEntry previewItem;
        const int RightX = 536, CardWidth = 326;
        WindowEntry Selected { get { return list.SelectedItem as WindowEntry; } }
        Rectangle Preview { get { return Ink.R(RightX+20, 148, CardWidth-40, 161); } }

        internal PinForm()
        {
            Text = "窗口持续置顶";
            AutoScaleMode = AutoScaleMode.None;
            Rectangle screen = Screen.FromPoint(Cursor.Position).WorkingArea;
            using (var g = CreateGraphics())
                Ink.Init(Math.Max(0.65f, Math.Min(g.DpiX / 96f, Math.Min((screen.Width-32)/888f, (screen.Height-55)/586f))));
            Font = Ink.Body;
            Icon = Ink.Logo();
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = Ink.R(0,0,888,586).Size;
            BackColor = Ink.Page;
            DoubleBuffered = true;
            KeyPreview = true;

            refresh = new ActionButton("刷新列表", "reload", false) { Bounds = Ink.R(744,28,118,38), TabIndex = 2 };
            clear = new ActionButton("", "clear", false) { Bounds = Ink.R(477,102,30,28), AccessibleName = "清空搜索", Visible = false, TabStop = false };
            start = new ActionButton("全屏置顶", "enter", true) { Bounds = Ink.R(RightX+20,455,286,48), TabIndex = 4 };
            stop = new ActionButton("还原并退出", null, true) { Bounds = Ink.R(26,153,378,44), Visible = false };
            full = new FullSwitch { Bounds = Ink.R(RightX+20,394,286,42), TabIndex = 3 };
            number.TabIndex = 0;
            number.AccessibleName = "窗口编号、标题或应用名";
            number.BorderStyle = BorderStyle.None;
            number.Font = Ink.Body;
            number.ForeColor = Ink.Text;
            number.MaxLength = 128;
            number.SetBounds(Ink.P(68), Ink.P(116)-number.PreferredHeight/2, Ink.P(404), number.PreferredHeight);
            list.AccessibleName = "可置顶的窗口";
            list.TabIndex = 1;
            list.Font = Ink.Body;
            list.BorderStyle = BorderStyle.None;
            list.IntegralHeight = false;
            list.DrawMode = DrawMode.OwnerDrawFixed;
            list.ItemHeight = Ink.P(60);
            list.SetBounds(Ink.P(33), Ink.P(157), Ink.P(476), list.ItemHeight*6);
            list.Cursor = Cursors.Hand;
            feedback.Bounds = Ink.R(27,535,552,30);
            feedback.TextAlign = ContentAlignment.MiddleLeft;
            feedback.Font = Ink.Small;
            feedback.AutoEllipsis = true;
            feedback.UseMnemonic = false;
            Controls.AddRange(new Control[] { number, list, refresh, full, start, clear, stop, feedback });
            tip.SetToolTip(refresh, "刷新窗口列表 (F5)");
            tip.SetToolTip(full, "开启后覆盖任务栏，关闭后只置顶、不改变大小。");
            AcceptButton = start;

            number.GotFocus += delegate { Invalidate(Ink.R(24,92,494,48)); };
            number.LostFocus += delegate { Invalidate(Ink.R(24,92,494,48)); };
            number.TextChanged += delegate { Filter(); };
            number.KeyDown += delegate(object sender, KeyEventArgs e) {
                if ((e.KeyCode == Keys.Down || e.KeyCode == Keys.Up) && list.Items.Count > 0)
                {
                    list.SelectedIndex = Math.Max(0, Math.Min(list.Items.Count-1, list.SelectedIndex + (e.KeyCode == Keys.Down ? 1 : -1)));
                    e.SuppressKeyPress = true;
                }
            };
            KeyDown += delegate(object sender, KeyEventArgs e) {
                if (session != null) return;
                if (e.KeyCode == Keys.F5) { RefreshList(); e.SuppressKeyPress = true; }
                if (e.Control && e.KeyCode == Keys.F) { number.Focus(); number.SelectAll(); e.SuppressKeyPress = true; }
            };
            list.DrawItem += DrawRow;
            list.SelectedIndexChanged += delegate { if (!filtering) SelectionChanged(); };
            list.MouseDoubleClick += delegate(object sender, MouseEventArgs e) {
                if (e.Button == MouseButtons.Left && list.IndexFromPoint(e.Location) >= 0) StartPin();
            };
            clear.Click += delegate { number.Clear(); number.Focus(); };
            refresh.Click += delegate { RefreshList(); };
            start.Click += delegate { StartPin(); };
            full.CheckedChanged += delegate { start.Text = full.Checked ? "全屏置顶" : "仅置顶"; };
            stop.Click += delegate { Close(); };
            keyProc = OnKey;
            timer.Interval = 200;
            timer.Tick += OnTick;
            Shown += delegate {
                Native.SendMessage(number.Handle, 0x1501, new IntPtr(1), "输入编号，或搜索窗口标题、应用名");
                RefreshList();
                hook = Native.SetWindowsHookEx(13, keyProc, Native.GetModuleHandle(null), 0);
                if (hook == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error(), "无法启用连按两次 Esc 退出的快捷键。");
                timer.Start();
            };
        }

        void DrawRow(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= list.Items.Count) return;
            var item = (WindowEntry)list.Items[e.Index];
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var b = e.Bounds;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            if (selected || (e.State & DrawItemState.HotLight) != 0)
                Ink.Box(g, Rectangle.Inflate(b,-1,-Ink.P(1)), 8, selected ? Ink.Tint : Ink.Page, Color.Empty);
            int x = b.Left+Ink.P(12), y = b.Top;
            var badge = new Rectangle(x, y+Ink.P(14), Ink.P(34), Ink.P(32));
            Ink.Box(g, badge, 8, selected ? Ink.Blue : Color.FromArgb(239,243,249), Color.Empty);
            Ink.Write(g, item.Number.ToString("00"), Ink.Key, selected ? Color.White : Ink.Muted, badge, true);
            int tx = x+Ink.P(48), w = b.Right-tx-Ink.P(40);
            Ink.Write(g, item.Caption, selected ? Ink.Strong : Ink.Body, selected ? Ink.Blue : Ink.Text,
                new Rectangle(tx,y+Ink.P(7),w,Ink.P(25)));
            string app = item.App + (Native.IsIconic(item.Handle) ? "   ·   已最小化" : "");
            Ink.Write(g, app, Ink.Small, Ink.Muted, new Rectangle(tx,y+Ink.P(31),w,Ink.P(22)));
            if (selected) Ink.Glyph(g, "tick", Ink.Blue, new Rectangle(b.Right-Ink.P(34),y+Ink.P(20),Ink.P(20),Ink.P(20)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Ink.Box(g, Ink.R(26,25,44,44), 12, Ink.Blue, Color.Empty);
            Ink.Glyph(g, "pin", Color.White, Ink.R(33,32,30,30));
            if (session != null)
            {
                Ink.Write(g, session.Full ? "正在全屏置顶" : "正在置顶", Ink.Heading, Ink.Text, Ink.R(84,17,320,34));
                Ink.Write(g, session.Target.Caption, Ink.Small, Ink.Muted, Ink.R(84,51,320,23));
                DrawShortcut(g,105,101);
                return;
            }
            Ink.Write(g, "窗口置顶", Ink.Heading, Ink.Text, Ink.R(84,17,460,34));
            Ink.Write(g, "输入编号后按回车，或双击列表中的窗口。", Ink.Small, Ink.Muted, Ink.R(85,51,498,23));
            Ink.Box(g, Ink.R(26,94,490,44), 10, Color.White, number.Focused ? Ink.Blue : Ink.Line);
            Ink.Glyph(g,"find", number.Focused ? Ink.Blue : Ink.Muted, Ink.R(40,106,20,20));
            Ink.Box(g, Ink.R(26,150,490,374), 12, Color.White, Ink.Line);
            if (list.Items.Count == 0)
            {
                Ink.Glyph(g, "find", Ink.Muted, Ink.R(255,292,32,32));
                Ink.Write(g, entries.Count == 0 ? "打开目标窗口后，点击刷新列表" : "没有匹配的窗口，请换个编号或关键词", Ink.Body, Ink.Muted, Ink.R(44,338,454,26), true);
            }
            Ink.Box(g, Ink.R(RightX,94,CardWidth,430), 12, Color.White, Ink.Line);
            int left = RightX+20;
            Ink.Write(g, "窗口预览", Ink.Strong, Ink.Text, Ink.R(left,109,200,26));
            WindowEntry item = Selected;
            if (item != null)
            {
                Ink.Box(g, Ink.R(left+212,109,74,25), 7, Ink.Tint, Color.Empty);
                Ink.Write(g, "已选 " + item.Number.ToString("00"), Ink.Small, Ink.Blue, Ink.R(left+212,109,74,25), true);
            }
            Ink.Box(g, Preview, 8, Color.FromArgb(238,242,249), Color.Empty);
            if (thumbnail == IntPtr.Zero)
            {
                Ink.Glyph(g,"screen", Ink.Muted, Ink.R(left+127,195,32,32));
                string state = item == null ? "请选择一个窗口" : (Native.IsIconic(item.Handle) ? "窗口已最小化" : "此窗口暂时无法预览");
                Ink.Write(g, state, Ink.Small, Ink.Muted, Ink.R(left,234,286,24), true);
            }
            if (item != null)
            {
                Screen display = Screen.FromHandle(item.Handle);
                Rectangle area = display.Bounds;
                string label = (display.Primary ? "主显示器" : "扩展显示器") + "   ·   " + area.Width + " × " + area.Height;
                Ink.Write(g, item.Caption, Ink.Strong, Ink.Text, Ink.R(left,320,286,26));
                Ink.Glyph(g, "screen", Ink.Muted, Ink.R(left,350,16,16));
                Ink.Write(g, label, Ink.Small, Ink.Muted, Ink.R(left+23,345,263,24));
            }
            using (var pen = new Pen(Ink.Line)) g.DrawLine(pen, Ink.P(left), Ink.P(383), Ink.P(left+286), Ink.P(383));
            DrawShortcut(g,656,537);
        }

        static void DrawShortcut(Graphics g, int x, int y)
        {
            Ink.Write(g, "连按", Ink.Small, Ink.Muted, Ink.R(x,y,34,26));
            for (int i = 0; i < 2; ++i)
            {
                Rectangle cap = Ink.R(x+36+42*i,y+1,37,24);
                Ink.Box(g, cap, 5, Color.White, Ink.Line);
                Ink.Write(g, "Esc", Ink.Key, Ink.Muted, cap, true);
            }
            Ink.Write(g, "还原并退出", Ink.Small, Ink.Muted, Ink.R(x+126,y,80,26));
        }
        void Say(string message, bool error)
        {
            feedback.Text = message;
            feedback.ForeColor = error ? Ink.Danger : Ink.Muted;
        }

        void RefreshList()
        {
            entries = Native.ListWindows(Handle);
            if (number.Text.Length != 0) number.Clear(); else Filter();
            number.Focus();
        }

        void Filter()
        {
            string q = number.Text.Trim();
            int n;
            bool byNumber = Int32.TryParse(q, out n);
            clear.Visible = number.Text.Length != 0;
            list.ResetPointer();
            filtering = true;
            list.BeginUpdate();
            try
            {
                list.Items.Clear();
                foreach (var window in entries)
                    if (byNumber ? window.Number == n : (window.Caption.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        window.App.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0)) list.Items.Add(window);
                if (list.Items.Count != 0) list.SelectedIndex = 0;
                list.Visible = list.Items.Count != 0;
            }
            finally { list.EndUpdate(); filtering = false; }
            if (list.Items.Count == 0) Invalidate(Ink.R(27,151,488,372));
            SelectionChanged();
        }

        void SelectionChanged()
        {
            var item = Selected;
            start.Enabled = item != null;
            string count = number.Text.Trim().Length == 0 ? "共 " + entries.Count + " 个窗口" : "匹配 " + list.Items.Count + " 个窗口";
            Say(count + "    ·    F5 刷新列表", false);
            if (item == previewItem && thumbnail != IntPtr.Zero) return;
            // Prepare the replacement before releasing the previous preview. Hover
            // and scrolling never touch either the selection or the DWM thumbnail.
            IntPtr next = MakePreview(item);
            DropPreview();
            thumbnail = next;
            previewItem = item;
            Invalidate(Ink.R(RightX+12,102,CardWidth-24,274));
        }

        IntPtr MakePreview(WindowEntry item)
        {
            IntPtr result;
            if (item == null || !item.StillExists() || Native.IsIconic(item.Handle) ||
                Native.DwmRegisterThumbnail(Handle, item.Handle, out result) != 0) return IntPtr.Zero;
            Size size;
            if (Native.DwmQueryThumbnailSourceSize(result, out size) == 0 && size.Width > 0 && size.Height > 0)
            {
                Rectangle area = Rectangle.Inflate(Preview, -Ink.P(6), -Ink.P(6));
                double s = Math.Min((double)area.Width/size.Width, (double)area.Height/size.Height);
                int w = Math.Max(1, (int)(s*size.Width)), h = Math.Max(1, (int)(s*size.Height));
                var props = new Native.Thumbnail { Flags = 1 | 4 | 8, Opacity = 255, Visible = 1,
                    Destination = new Native.Rect(new Rectangle(area.X + (area.Width-w)/2, area.Y + (area.Height-h)/2, w, h)) };
                if (Native.DwmUpdateThumbnailProperties(result, ref props) == 0) return result;
            }
            Native.DwmUnregisterThumbnail(result);
            return IntPtr.Zero;
        }

        void DropPreview()
        {
            previewItem = null;
            if (thumbnail == IntPtr.Zero) return;
            Native.DwmUnregisterThumbnail(thumbnail);
            thumbnail = IntPtr.Zero;
        }

        void StartPin()
        {
            if (session != null) return;
            var selected = Selected;
            if (selected == null) { Say("请选择列表中已有的窗口编号。", true); number.Focus(); number.SelectAll(); return; }
            if (!selected.StillExists() || !Native.IsWindowVisible(selected.Handle))
            {
                RefreshList();
                Say("该窗口已关闭或隐藏，请重新选择。", true);
                return;
            }
            DropPreview();
            try
            {
                session = new PinSession(selected, full.Checked);
                if (!session.Apply(true)) throw new InvalidOperationException("无法调整这个窗口，请检查权限或关闭全屏后再试。");
            }
            catch (InvalidOperationException ex)
            {
                if (session != null) session.Dispose();
                session = null;
                SelectionChanged();
                Say(ex.Message, true);
                return;
            }
            Text = "窗口持续置顶（运行中）";
            AcceptButton = null;
            SuspendLayout();
            foreach (Control c in Controls) c.Visible = c == stop;
            ClientSize = Ink.R(0,0,430,222).Size;
            CenterToScreen();
            ResumeLayout();
            WindowState = FormWindowState.Minimized;
        }

        IntPtr OnKey(int code, IntPtr message, IntPtr data)
        {
            // Only test for Esc; pass every event on unchanged, including both presses.
            if (code == 0 && Marshal.ReadInt32(data) == 0x1B)
            {
                int kind = message.ToInt32();
                if (kind == 0x100 || kind == 0x104)
                {
                    if (escape.Note(true, clock.ElapsedMilliseconds)) exitRequested = true;
                }
                else if (kind == 0x101 || kind == 0x105) escape.Note(false, clock.ElapsedMilliseconds);
            }
            return Native.CallNextHookEx(hook, code, message, data);
        }

        void OnTick(object sender, EventArgs e)
        {
            if (exitRequested || (session != null && !session.Target.StillExists())) { Close(); return; }
            if (session == null) return;
            // Let the user bring the stop button in front of a full-screen target.
            bool showStop = WindowState != FormWindowState.Minimized && ContainsFocus;
            if (TopMost != showStop) TopMost = showStop;
            if (!showStop && !session.Apply(false)) Close();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                DropPreview();
                if (hook != IntPtr.Zero) { Native.UnhookWindowsHookEx(hook); hook = IntPtr.Zero; }
                if (session != null) { session.Dispose(); session = null; }
                tip.Dispose();
            }
            base.Dispose(disposing);
        }
    }

}

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowPin
{
    // The popup has its own window and never owns or closes the picker or the target app.
    internal sealed class TrayPanel : Form
    {
        const int BaseWidth = 360, BaseHeight = 250;
        static readonly Color Canvas = Color.FromArgb(252, 253, 255);
        static readonly Color Border = Color.FromArgb(216, 225, 238);
        static readonly Color Well = Color.FromArgb(243, 246, 252);
        static readonly Color Tile = Color.FromArgb(233, 239, 251);
        static readonly Color Ready = Color.FromArgb(23, 112, 90);
        static readonly Color Idle = Color.FromArgb(94, 112, 144);
        internal readonly TrayButton RestoreButton;
        internal readonly Button RemoveButton, CloseButton;
        readonly Label appName, description, stateTitle, status, footnote;
        readonly Bitmap appArtwork;
        readonly ToolTip tip = new ToolTip();
        Font headingFont, bodyFont, strongFont, smallFont;
        Color stateInk = Idle;
        float scale;

        internal TrayPanel(string app, string title, Icon icon, Action restore, Action remove)
        {
            Text = "应用托盘";
            AccessibleName = Text;
            Icon = icon;
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Canvas;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MaximizeBox = MinimizeBox = false;
            DoubleBuffered = true;
            appArtwork = icon.ToBitmap();

            appName = Line(app, Ink.Text);
            description = Line(title, Ink.Muted);
            stateTitle = Line("", Ink.Text);
            status = Line("", Ink.Muted);
            footnote = Line("移除图标不会关闭应用或 WindowPin", Ink.Muted);
            footnote.TextAlign = ContentAlignment.MiddleCenter;
            RestoreButton = new TrayButton("恢复窗口", true, false) { TabIndex = 0 };
            RemoveButton = new TrayButton("移除托盘图标", false, false) { TabIndex = 1 };
            CloseButton = new TrayButton("", false, true) { TabIndex = 2, AccessibleName = "关闭托盘管理" };
            RestoreButton.Click += delegate { restore(); };
            RemoveButton.Click += delegate { remove(); };
            CloseButton.Click += delegate { Close(); };
            tip.SetToolTip(CloseButton, "关闭面板（Esc）");
            Controls.AddRange(new Control[] { appName, description, stateTitle, status, footnote, RestoreButton, RemoveButton, CloseButton });
            AcceptButton = RestoreButton;
            LayoutAt(1);
        }

        internal void ShowNear(Point anchor)
        {
            var work = Screen.FromPoint(anchor).WorkingArea;
            Location = NearTray(anchor, Size, work);
            int dpi;
            try { dpi = GetDpiForWindow(Handle); }
            catch (EntryPointNotFoundException) { using (var g = CreateGraphics()) dpi = (int)g.DpiX; }
            LayoutAt(ScaleFor(dpi, work));
            Location = NearTray(anchor, Size, work);
            if (!Visible) Show();
            Activate();
        }

        static float ScaleFor(int dpi, Rectangle work)
        {
            return Math.Min(dpi > 0 ? dpi / 96f : 1f,
                Math.Min((work.Width - 16) / (float)BaseWidth, (work.Height - 16) / (float)BaseHeight));
        }

        internal void LayoutAt(float factor)
        {
            factor = Math.Max(0.5f, factor);
            if (scale == factor) return;
            scale = factor;
            SuspendLayout();
            var oldFonts = new[] { headingFont, bodyFont, strongFont, smallFont };
            headingFont = Face(19, FontStyle.Bold);
            strongFont = Face(13, FontStyle.Bold);
            bodyFont = Face(13, FontStyle.Regular);
            smallFont = Face(12, FontStyle.Regular);
            appName.Font = headingFont;
            description.Font = bodyFont;
            stateTitle.Font = strongFont;
            status.Font = smallFont;
            footnote.Font = smallFont;
            RestoreButton.Font = RemoveButton.Font = strongFont;
            ClientSize = Area(0, 0, BaseWidth, BaseHeight).Size;
            using (var shape = RoundedPath(ClientRectangle, P(19))) Region = new Region(shape);
            appName.Bounds = Area(77, 52, 263, 29);
            description.Bounds = Area(77, 79, 263, 22);
            stateTitle.Bounds = Area(65, 123, 261, 20);
            status.Bounds = Area(65, 142, 261, 20);
            RestoreButton.Bounds = Area(20, 183, 166, 38);
            RemoveButton.Bounds = Area(196, 183, 144, 38);
            CloseButton.Bounds = Area(312, 10, 32, 32);
            footnote.Bounds = Area(20, 226, 320, 18);
            foreach (var button in new[] { RestoreButton, RemoveButton, CloseButton }) ((TrayButton)button).PaintScale = scale;
            ResumeLayout();
            foreach (var old in oldFonts) if (old != null) old.Dispose();
            Invalidate(true);
        }

        Font Face(float size, FontStyle style) { return new Font("Microsoft YaHei UI", size * scale, style, GraphicsUnit.Pixel); }
        int P(float n) { return (int)Math.Round(n * scale); }
        Rectangle Area(int x, int y, int w, int h) { return Rectangle.FromLTRB(P(x), P(y), P(x + w), P(y + h)); }

        static Label Line(string text, Color color)
        {
            return new Label { Text = text, ForeColor = color, BackColor = Color.Transparent, AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft, UseMnemonic = false };
        }

        internal static Point NearTray(Point anchor, Size size, Rectangle work)
        {
            const int gap = 8;
            int x = anchor.X - size.Width + gap, y = anchor.Y - size.Height - gap;
            if (anchor.Y >= work.Bottom) y = work.Bottom - size.Height - gap;
            else if (anchor.Y < work.Top) y = work.Top + gap;
            else if (anchor.X >= work.Right) { x = work.Right - size.Width - gap; y = anchor.Y - size.Height / 2; }
            else if (anchor.X < work.Left) { x = work.Left + gap; y = anchor.Y - size.Height / 2; }
            else if (y < work.Top) y = anchor.Y + gap; // The overflow popup can be inside the work area.
            return new Point(Math.Max(work.Left, Math.Min(x, work.Right - size.Width)),
                Math.Max(work.Top, Math.Min(y, work.Bottom - size.Height)));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (scale == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            PaintShape(g, new Rectangle(0, 0, Width - 1, Height - 1), P(19), Color.Empty, Border, Math.Max(1f, scale));
            Ink.Glyph(g, "tray", Ink.Blue, Area(20, 19, 15, 15));
            Ink.Write(g, "应用托盘", strongFont, Ink.Muted, Area(42, 13, 135, 27));
            PaintShape(g, Area(20, 54, 44, 44), P(13), Tile);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.DrawImage(appArtwork, Area(30, 64, 24, 24));
            PaintShape(g, Area(20, 113, 320, 59), P(13), Well);
            PaintShape(g, Area(33, 130, 24, 24), P(12), Color.FromArgb(22, stateInk));
            PaintShape(g, Area(42, 139, 6, 6), P(3), stateInk);
        }

        internal void UpdateState(int hiddenCount, bool removing, WindowEntry target, bool hasWindow,
                                  bool exited, bool opening, bool failed, bool canRestart, bool restarting, bool waitingForRestart, bool guarded)
        {
            if (appName.Text != target.App) appName.Text = target.App;
            if (description.Text != target.Caption) description.Text = target.Caption;
            SetTip(appName, target.App);
            SetTip(description, target.Caption);
            string heading, detail;
            var tone = Idle;
            if (removing)
            {
                heading = "正在移除图标";
                detail = "先还原已收起的窗口。若无响应，可重试。";
            }
            else if (restarting)
            {
                heading = waitingForRestart ? "已启动，尚无可见窗口" : "正在重新启动应用";
                detail = "正在等待窗口，不会重复启动。";
                tone = Ink.Blue;
            }
            else if (exited)
            {
                heading = failed ? "未能打开应用窗口" : "原应用已退出";
                detail = !canRestart ? "启动文件不可用，请从开始菜单打开。" :
                    failed ? "可重试，或从开始菜单打开。" : "点红色按钮，或左键点托盘图标。";
                tone = Ink.Danger;
            }
            else if (opening)
            {
                heading = "正在恢复窗口";
                detail = "正在等待应用窗口出现…";
                tone = Ink.Blue;
            }
            else if (hiddenCount > 0)
            {
                heading = "已收起 · " + hiddenCount + " 个窗口";
                detail = guarded ? "标准关闭操作会将窗口收进托盘。" : "恢复窗口后，托盘图标会保留。";
                tone = Ink.Blue;
            }
            else if (failed && !hasWindow)
            {
                heading = "未能恢复原窗口";
                detail = "可稍后再试，或移除托盘图标。";
                tone = Ink.Danger;
            }
            else if (hasWindow)
            {
                heading = "可恢复原窗口";
                detail = guarded ? "标准关闭操作会将窗口收进托盘。" : "一般关闭不会收纳；请使用 WindowPin。";
                tone = Ready;
            }
            else
            {
                heading = "窗口暂不可用";
                detail = "托盘图标仍保留，可稍后重试。";
            }
            stateTitle.Text = heading;
            status.Text = detail;
            if (stateInk != tone)
            {
                stateInk = tone;
                Invalidate(Area(32, 129, 26, 26));
            }
            RestoreButton.RestartMode = exited;
            RestoreButton.Text = exited ? "重新启动应用" : "恢复原窗口";
            RestoreButton.Enabled = !removing && !opening && !restarting &&
                (exited ? canRestart : hiddenCount > 0 || hasWindow);
        }

        void SetTip(Control control, string text)
        {
            if (tip.GetToolTip(control) != text) tip.SetToolTip(control, text);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x02E0 && scale > 0 && m.LParam != IntPtr.Zero) // WM_DPICHANGED
            {
                int dpi = (int)(m.WParam.ToInt64() & 0xFFFF);
                var bounds = (Native.Rect)Marshal.PtrToStructure(m.LParam, typeof(Native.Rect));
                LayoutAt(ScaleFor(dpi, Screen.FromRectangle(bounds.Bounds).WorkingArea));
                Location = bounds.Bounds.Location;
                m.Result = IntPtr.Zero;
                return;
            }
            base.WndProc(ref m);
            if (m.Msg == 0x0084 && m.Result == new IntPtr(1) && scale > 0) // WM_NCHITTEST, HTCLIENT
            {
                long coords = m.LParam.ToInt64();
                var p = PointToClient(new Point(unchecked((short)coords), unchecked((short)(coords >> 16))));
                if (p.Y >= 0 && p.Y < P(45) && !CloseButton.Bounds.Contains(p)) m.Result = new IntPtr(2); // HTCAPTION
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape) { Close(); return true; }
            return base.ProcessDialogKey(keyData);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (!disposing) return;
            if (tip != null) tip.Dispose();
            if (appArtwork != null) appArtwork.Dispose();
            foreach (var font in new[] { headingFont, strongFont, bodyFont, smallFont }) if (font != null) font.Dispose();
        }

        [DllImport("user32.dll")] static extern int GetDpiForWindow(IntPtr hwnd);

        static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            float d = Math.Min(radius * 2, Math.Min(rect.Width, rect.Height));
            var path = new GraphicsPath();
            if (d <= 0) { path.AddRectangle(rect); return path; }
            path.AddArc(rect.Left, rect.Top, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.Left, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        static void PaintShape(Graphics g, Rectangle rect, int radius, Color fill, Color line = default(Color), float stroke = 1)
        {
            using (var path = RoundedPath(rect, radius))
            {
                if (!fill.IsEmpty) using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                if (!line.IsEmpty) using (var pen = new Pen(line, stroke)) g.DrawPath(pen, path);
            }
        }

        // Native button behavior (tab, space, Enter, accessibility) with a custom surface.
        internal sealed class TrayButton : Button
        {
            readonly bool primary, close;
            bool hover, pressed, restartMode;
            internal float PaintScale = 1;
            internal bool RestartMode
            {
                get { return restartMode; }
                set { if (restartMode != value) { restartMode = value; Invalidate(); } }
            }

            internal TrayButton(string text, bool primary, bool close)
            {
                Text = text;
                this.primary = primary;
                this.close = close;
                BackColor = Canvas;
                Cursor = Cursors.Hand;
                FlatStyle = FlatStyle.Flat;
                FlatAppearance.BorderSize = 0;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
            }

            protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
            protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); pressed = e.Button == MouseButtons.Left; Invalidate(); }
            protected override void OnMouseCaptureChanged(EventArgs e) { base.OnMouseCaptureChanged(e); pressed = false; Invalidate(); }
            protected override void OnMouseUp(MouseEventArgs e) { pressed = false; base.OnMouseUp(e); Invalidate(); }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Canvas);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool down = hover && pressed;
                var actionFill = restartMode ?
                    (down ? Color.FromArgb(132, 30, 42) : hover ? Color.FromArgb(162, 37, 51) : Ink.Danger) :
                    (down ? Color.FromArgb(26, 56, 159) : hover ? Color.FromArgb(33, 70, 190) : Ink.Blue);
                var fill = close ? (hover ? Tile : Canvas) : primary ? actionFill :
                    (down ? Tile : hover ? Well : Color.White);
                var fg = primary ? Color.White : close ? Ink.Muted : Ink.Text;
                if (!Enabled) { fill = Well; fg = Ink.Muted; }
                bool focus = Focused && ShowFocusCues;
                var border = focus ? (primary && Enabled ? Color.White : Ink.Blue) : (!primary && !close ? Border : Color.Empty);
                var area = new Rectangle(1, 1, Width - 2, Height - 2);
                PaintShape(g, area, (int)Math.Round(11 * PaintScale), fill, !primary ? border : Color.Empty, Math.Max(1, PaintScale));
                if (primary && focus)
                    PaintShape(g, Rectangle.Inflate(area, -3, -3), (int)Math.Round(8 * PaintScale), Color.Empty, border, Math.Max(1, PaintScale));
                if (close)
                {
                    int size = (int)Math.Round(16 * PaintScale);
                    Ink.Glyph(g, "clear", fg, new Rectangle((Width - size) / 2, (Height - size) / 2, size, size));
                }
                else Ink.Write(g, Text, Font, fg, ClientRectangle, true);
            }
        }
    }
}

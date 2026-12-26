using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowPin
{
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
                if (name == "menu") g.DrawLines(pen, new Point[] { new Point(6,9), new Point(12,15), new Point(18,9) });
                if (name == "tray")
                {
                    g.DrawLines(pen, new Point[] { new Point(3,14), new Point(3,20), new Point(21,20), new Point(21,14) });
                    g.DrawLine(pen, 12, 4, 12, 15);
                    g.DrawLines(pen, new Point[] { new Point(8,11), new Point(12,15), new Point(16,11) });
                }
                if (name == "minimize")
                {
                    g.DrawRectangle(pen, 4, 5, 16, 14);
                    g.DrawLine(pen, 8, 14, 16, 14);
                }
                if (name == "lower")
                {
                    g.DrawLines(pen, new Point[] { new Point(6,10), new Point(12,16), new Point(18,10) });
                    g.DrawLine(pen, 5, 20, 19, 20);
                }
                if (name == "exit")
                {
                    g.DrawLines(pen, new Point[] { new Point(11,4), new Point(4,4), new Point(4,20), new Point(11,20) });
                    g.DrawLine(pen, 9, 12, 21, 12);
                    g.DrawLines(pen, new Point[] { new Point(17,8), new Point(21,12), new Point(17,16) });
                }
                if (name == "find") { g.DrawEllipse(pen, 3, 3, 13, 13); g.DrawLine(pen, 15, 15, 21, 21); }
                if (name == "clear") { g.DrawLine(pen, 6, 6, 18, 18); g.DrawLine(pen, 6, 18, 18, 6); }
                if (name == "tick") { pen.Width = 2.5f; g.DrawLines(pen, new Point[] {new Point(5,12), new Point(10,17), new Point(20,7)}); }
                if (name == "eye" || name == "eyeOff")
                {
                    g.DrawBezier(pen, 2,12, 7,2, 17,2, 22,12);
                    g.DrawBezier(pen, 2,12, 7,22, 17,22, 22,12);
                    g.DrawEllipse(pen, 9,9,6,6);
                    if (name == "eyeOff") g.DrawLine(pen, 4,3,20,21);
                }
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
        string symbol;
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
        internal void ShowAuxiliaryState(bool shown)
        {
            symbol = shown ? "eyeOff" : "eye";
            Text = shown ? "收起隐藏窗口" : "显示隐藏窗口";
            Invalidate();
        }
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(symbol == "clear" || symbol == "enter" ? Color.White : Parent.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color fg = primary ? Color.White : Ink.Text;
            Color fill = primary ? (hover ? Color.FromArgb(28,68,188) : Ink.Blue) : (hover ? Ink.Tint : Color.White);
            if (symbol == "eyeOff") { fg = Ink.Blue; fill = hover ? Color.FromArgb(217,228,255) : Ink.Tint; }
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
            UseVisualStyleBackColor = false;
            AutoSize = false;
            Checked = true;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer | ControlStyles.Opaque, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            // A buffered CheckBox can receive an uninitialized (black) surface.
            // Paint the entire opaque card row in the same pass as the switch.
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Ink.Write(g, Text, Ink.Body, Ink.Text, ClientRectangle);
            int h = Ink.P(24), w = Ink.P(44), y = (Height-h)/2;
            int pad = Ink.P(3), d = h - 2*pad;
            Ink.Box(g, new Rectangle(Width-w,y,w,h), 12, Checked ? Ink.Blue : Color.FromArgb(146,158,178), Color.Empty);
            g.FillEllipse(Brushes.White, Checked ? Width-pad-d : Width-w+pad, y+pad, d, d);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -1, -1), Ink.Text, BackColor);
        }
    }
}

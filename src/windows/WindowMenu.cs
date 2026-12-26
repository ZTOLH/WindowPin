using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace WindowPin
{
    // Native ToolStrip navigation and popup placement; only the painting and spacing change.
    internal sealed class WindowMenu : ContextMenuStrip
    {
        readonly float scale;
        readonly Font menuFont;
        readonly bool highContrast;
        readonly int rowWidth;

        internal WindowMenu(int width)
        {
            scale = Ink.Scale > 0 ? Ink.Scale : 1f;
            rowWidth = Px(width);
            highContrast = SystemInformation.HighContrast;
            menuFont = Ink.Face(14, FontStyle.Regular);
            Font = menuFont;
            AutoSize = true;
            MinimumSize = new Size(rowWidth + Px(4), 0);
            ShowImageMargin = false;
            ShowCheckMargin = false;
            Padding = new Padding(Px(6));
            if (!highContrast) BackColor = Color.White;
            Renderer = highContrast ? (ToolStripRenderer)new ToolStripSystemRenderer() : new MenuRenderer(this);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        int Px(int value) { return (int)Math.Round(value * scale); }

        internal ToolStripMenuItem Row(string text, string glyph, EventHandler onClick, bool danger = false)
        {
            var item = new MenuRow(text, glyph, danger) {
                AutoSize = false,
                Font = menuFont,
                Size = new Size(rowWidth, Px(38)),
                Margin = Padding.Empty,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = highContrast ? new Padding(Px(12), 0, Px(12), 0) : Padding.Empty
            };
            item.Click += onClick;
            Items.Add(item);
            return item;
        }

        internal void Divider()
        {
            Items.Add(new ToolStripSeparator { AutoSize = false, Size = new Size(rowWidth, Px(9)), Margin = Padding.Empty });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) menuFont.Dispose();
        }

        sealed class MenuRow : ToolStripMenuItem
        {
            internal readonly string Glyph;
            internal readonly bool Danger;
            internal MenuRow(string text, string glyph, bool danger) : base(text) { Glyph = glyph; Danger = danger; }
        }

        sealed class MenuRenderer : ToolStripRenderer
        {
            readonly WindowMenu menu;
            static readonly Color Disabled = Color.FromArgb(122, 135, 157);
            static readonly Color ExitHover = Color.FromArgb(255, 239, 241);
            internal MenuRenderer(WindowMenu menu) { this.menu = menu; }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            { e.Graphics.Clear(Color.White); }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                var size = e.ToolStrip.ClientSize;
                if (size.Width <= 1 || size.Height <= 1) return;
                using (var pen = new Pen(Ink.Line)) e.Graphics.DrawRectangle(pen, 0, 0, size.Width - 1, size.Height - 1);
            }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var item = e.Item as MenuRow;
                if (item == null) return;
                var g = e.Graphics;
                var state = g.Save();
                try
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    if (item.Enabled && (item.Selected || item.Pressed))
                        Ink.Box(g, Rectangle.Inflate(new Rectangle(Point.Empty, item.Size), -menu.Px(4), -menu.Px(2)),
                            7, item.Danger ? ExitHover : Ink.Tint, Color.Empty);
                    if (!String.IsNullOrEmpty(item.Glyph))
                    {
                        int size = menu.Px(18);
                        Ink.Glyph(g, item.Glyph, !item.Enabled ? Disabled : item.Danger ? Ink.Danger : Ink.Blue,
                            new Rectangle(menu.Px(12), (item.Height - size) / 2, size, size));
                    }
                }
                finally { g.Restore(state); }
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                var item = e.Item as MenuRow;
                if (item == null) { base.OnRenderItemText(e); return; }
                int inset = menu.Px(42);
                var rect = new Rectangle(inset, 0, Math.Max(1, item.Width - inset - menu.Px(12)), item.Height);
                Ink.Write(e.Graphics, e.Text, item.Font,
                    !item.Enabled ? Disabled : item.Danger ? Ink.Danger : Ink.Text, rect);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int y = e.Item.Height / 2;
                using (var pen = new Pen(Ink.Line))
                    e.Graphics.DrawLine(pen, menu.Px(10), y, e.Item.Width - menu.Px(11), y);
            }
        }
    }
}


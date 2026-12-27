using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowPin
{
    // A tool window with an independent lifetime; it is never owned by the picker.
    internal sealed class TrayPanel : Form
    {
        internal readonly Button RestoreButton, RemoveButton;
        readonly Label description, status;
        Point trayAnchor;

        internal TrayPanel(string app, string title, Icon icon, Action restore, Action remove)
        {
            Text = "托盘窗口 · " + app;
            Icon = icon;
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = SystemFonts.MessageBoxFont;
            BackColor = Ink.Page;
            ForeColor = Ink.Text;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            MaximizeBox = MinimizeBox = false;
            ClientSize = new Size(400, 188);

            var table = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 14), ColumnCount = 1, RowCount = 5 };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 23));
            table.Controls.Add(Line("托盘窗口管理", Ink.Text), 0, 0);
            description = Line(app + " · " + title, Ink.Text);
            table.Controls.Add(description, 0, 1);
            status = Line("", Ink.Muted);
            table.Controls.Add(status, 0, 2);
            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            RestoreButton = ButtonFor("恢复应用窗口", Ink.Blue, Color.White, restore);
            RemoveButton = ButtonFor("退出托盘", Color.White, Ink.Danger, remove);
            actions.Controls.Add(RestoreButton, 0, 0);
            actions.Controls.Add(RemoveButton, 1, 0);
            table.Controls.Add(actions, 0, 3);
            table.Controls.Add(Line("只移除此图标，程序继续运行。", Ink.Muted), 0, 4);
            Controls.Add(table);
        }

        internal void ShowNear(Point anchor)
        {
            trayAnchor = anchor;
            PlaceNearTray();
            if (!Visible) Show();
            Activate();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Reposition after autoscaling, using the real size including window chrome.
            PlaceNearTray();
        }

        void PlaceNearTray()
        {
            Location = NearTray(trayAnchor, Size, Screen.FromPoint(trayAnchor).WorkingArea);
        }

        internal static Point NearTray(Point anchor, Size size, Rectangle work)
        {
            const int gap = 8;
            int x = anchor.X - size.Width + gap, y = anchor.Y - size.Height - gap;
            if (anchor.Y >= work.Bottom) y = work.Bottom - size.Height - gap;
            else if (anchor.Y < work.Top) y = work.Top + gap;
            else if (anchor.X >= work.Right) { x = work.Right - size.Width - gap; y = anchor.Y - size.Height / 2; }
            else if (anchor.X < work.Left) { x = work.Left + gap; y = anchor.Y - size.Height / 2; }
            // The tray overflow popup can place the cursor inside the work area.
            else if (y < work.Top) y = anchor.Y + gap;
            return new Point(Math.Max(work.Left, Math.Min(x, work.Right - size.Width)),
                Math.Max(work.Top, Math.Min(y, work.Bottom - size.Height)));
        }

        static Label Line(string text, Color color)
        {
            return new Label { Text = text, ForeColor = color, Dock = DockStyle.Fill, AutoEllipsis = true, Margin = new Padding(3, 0, 3, 0), TextAlign = ContentAlignment.MiddleLeft };
        }

        static Button ButtonFor(string text, Color background, Color foreground, Action action)
        {
            var button = new Button { Text = text, Dock = DockStyle.Fill, FlatStyle = FlatStyle.Flat,
                BackColor = background, ForeColor = foreground, UseVisualStyleBackColor = false };
            button.FlatAppearance.BorderColor = background == Color.White ? Ink.Line : background;
            button.Click += delegate { action(); };
            return button;
        }

        internal void UpdateState(int hiddenCount, bool removing, WindowEntry target, bool canOpen, bool exited)
        {
            string title = target.App + " · " + target.Caption;
            if (description.Text != title) description.Text = title;
            var text = removing ? "正在还原窗口；无响应时可重试。" :
                hiddenCount > 0 ? "已收起 " + hiddenCount + " 个窗口。" :
                exited ? "应用已退出，可点击「退出托盘」移除此图标。" :
                !canOpen ? "暂时没有可恢复的窗口，托盘图标已保留。" :
                "应用窗口已恢复，托盘图标仍保留。";
            if (status.Text != text) status.Text = text;
            RestoreButton.Enabled = !removing && (hiddenCount > 0 || canOpen);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape) { Close(); return true; }
            return base.ProcessDialogKey(keyData);
        }
    }
}

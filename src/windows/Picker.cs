using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowPin
{
    internal sealed class PinForm : Form
    {
        readonly WindowList list = new WindowList();
        readonly TextBox number = new TextBox();
        readonly ActionButton start, refresh, clear, stop, extras, more;
        readonly WindowMenu actions;
        readonly TrayWindows tray;
        NotifyIcon pickerIcon;
        Icon runningTrayIcon;
        ContextMenuStrip pickerMenu;
        bool exitRequested, initialized;
        readonly FullSwitch full;
        readonly Label feedback = new Label();
        readonly ToolTip tip = new ToolTip();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly Native.KeyProc keyProc;
        readonly Timer listTimer = new Timer { Interval = 5000 };
        int lastNumber;
        DoubleEsc escape;
        readonly Stopwatch clock = Stopwatch.StartNew();
        List<WindowEntry> entries = new List<WindowEntry>();
        PinSession session;
        bool returnRequested, filtering, showAuxiliary;
        long revealUntil;
        Rectangle pickerBounds;
        IntPtr hook, thumbnail;
        WindowEntry previewItem;
        const int RightX = 536, CardWidth = 326;
        WindowEntry Selected { get { return list.SelectedItem as WindowEntry; } }
        Rectangle Preview { get { return Ink.R(RightX+20, 148, CardWidth-40, 161); } }

        internal PinForm(bool requireTrayGuard = true)
        {
            Text = "窗口持续置顶";
            AutoScaleMode = AutoScaleMode.None;
            Rectangle screen = Screen.FromPoint(Cursor.Position).WorkingArea;
            using (var g = CreateGraphics())
                Ink.Init(Math.Max(0.65f, Math.Min(g.DpiX / 96f, Math.Min((screen.Width-32)/888f, (screen.Height-55)/586f))));
            Font = Ink.Body;
            actions = new WindowMenu(204);
            Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = Ink.R(0,0,888,586).Size;
            BackColor = Ink.Page;
            DoubleBuffered = true;
            KeyPreview = true;

            extras = new ActionButton("显示隐藏窗口", "eye", false) { Bounds = Ink.R(578,28,154,38), TabIndex = 2 };
            refresh = new ActionButton("刷新列表", "reload", false) { Bounds = Ink.R(744,28,118,38), TabIndex = 3 };
            clear = new ActionButton("", "clear", false) { Bounds = Ink.R(477,102,30,28), AccessibleName = "清空搜索", Visible = false, TabStop = false };
            start = new ActionButton("全屏置顶", "enter", true) { Bounds = Ink.R(RightX+20,455,162,48), TabIndex = 5 };
            more = new ActionButton("更多操作", "menu", false) { Bounds = Ink.R(RightX+192,455,114,48), TabIndex = 6 };
            tray = new TrayWindows(TrayChanged, requireTrayGuard);
            stop = new ActionButton("解除置顶并返回", null, true) { Bounds = Ink.R(26,153,378,44), Visible = false };
            full = new FullSwitch { Bounds = Ink.R(RightX+20,394,286,42), TabIndex = 4 };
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
            Controls.AddRange(new Control[] { number, list, extras, refresh, full, start, more, clear, stop, feedback });
            tip.SetToolTip(extras, "显示或收起覆盖层、工具窗口等辅助项，不会改变其他应用的可见性。");
            tip.SetToolTip(refresh, "立即刷新窗口列表（F5），也会每 5 秒自动刷新");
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
            extras.Click += delegate {
                showAuxiliary = !showAuxiliary;
                extras.ShowAuxiliaryState(showAuxiliary);
                RenderList(Selected);
                number.Focus();
            };
            refresh.Click += delegate { RefreshList(); };
            start.Click += delegate { StartPin(); };
            var hide = actions.Row("收起应用到托盘", "tray", delegate { BackgroundAction(0); });
            var minimize = actions.Row("最小化窗口", "minimize", delegate { BackgroundAction(7); });
            var lower = actions.Row("窗口置底", "lower", delegate { BackgroundAction(-1); });
            actions.Divider();
            var restore = actions.Row("恢复全部托盘窗口", "reload", delegate {
                tray.RestoreAll();
                Say(tray.Any ? "已请求恢复；如仍有未恢复的窗口，可稍后重试。" : "已恢复全部托盘窗口。", false);
            });
            actions.Divider();
            actions.Row("退出", "exit", delegate { ExitWindowPin(); }, true);
            more.Click += delegate {
                var current = Selected;
                hide.Enabled = current != null && !current.Auxiliary;
                minimize.Enabled = lower.Enabled = current != null;
                restore.Enabled = tray.Any;
                actions.Show(more, new Point(more.Width, more.Height + Ink.P(4)), ToolStripDropDownDirection.BelowLeft);
            };
            full.CheckedChanged += delegate { start.Text = full.Checked ? "全屏置顶" : "仅置顶"; };
            stop.Click += delegate { ReturnToPicker(); };
            keyProc = OnKey;
            timer.Interval = 200;
            timer.Tick += OnTick;
            listTimer.Tick += delegate { AutoRefresh(); };
            Shown += delegate {
                EnsurePickerTrayIcon();
                Native.SendMessage(number.Handle, 0x1501, new IntPtr(1), "输入编号，或搜索窗口标题、应用名");
                RefreshList();
                listTimer.Start();
            };
            initialized = true;
            if (IsHandleCreated) Native.SetProp(Handle, Program.PickerMarker, new IntPtr(1));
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
            string app = item.App + (item.Auxiliary ? "   ·   隐藏窗口" : "") + (item.Minimized ? "   ·   已最小化" : "");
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
            Ink.Write(g, "窗口置顶", Ink.Heading, Ink.Text, Ink.R(84,17,120,34));
            var live = Ink.R(210,24,112,23);
            Ink.Box(g, live, 7, Ink.Tint, Color.Empty);
            Ink.Write(g, "每 5 秒自动刷新", Ink.Small, Ink.Blue, live, true);
            Ink.Write(g, "输入编号后按回车，或双击列表中的窗口。", Ink.Small, Ink.Muted, Ink.R(85,51,498,23));
            Ink.Box(g, Ink.R(26,94,490,44), 10, Color.White, number.Focused ? Ink.Blue : Ink.Line);
            Ink.Glyph(g,"find", number.Focused ? Ink.Blue : Ink.Muted, Ink.R(40,106,20,20));
            Ink.Box(g, Ink.R(26,150,490,374), 12, Color.White, Ink.Line);
            if (list.Items.Count == 0)
            {
                Ink.Glyph(g, "find", Ink.Muted, Ink.R(255,292,32,32));
                Ink.Write(g, entries.Count == 0 ? "打开目标窗口后将自动显示，也可按 F5" :
                    (!showAuxiliary && number.Text.Trim().Length == 0 ? "暂无普通窗口，可点击右上角「显示隐藏窗口」" : "没有匹配的窗口，请换个编号或关键词"), Ink.Body, Ink.Muted, Ink.R(44,338,454,26), true);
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
            Ink.Write(g, "解除并返回", Ink.Small, Ink.Muted, Ink.R(x+126,y,80,26));
        }
        void Say(string message, bool error)
        {
            feedback.Text = message;
            feedback.ForeColor = error ? Ink.Danger : Ink.Muted;
        }

        void RefreshList() { Reload(null); }

        void Reload(WindowEntry preferred)
        {
            entries = Native.ListWindows(Handle);
            lastNumber = entries.Count;
            filtering = true;
            try { number.Clear(); } finally { filtering = false; }
            RenderList(preferred);
            number.Focus();
        }

        void AutoRefresh()
        {
            if (session != null || !Visible || WindowState == FormWindowState.Minimized || actions.Visible) return;
            RefreshSnapshot(false);
        }

        void RefreshSnapshot(bool force)
        {
            var previous = Selected;
            var known = new Dictionary<IntPtr, WindowEntry>();
            foreach (var old in entries) known.Add(old.Handle, old);
            var snapshot = Native.ListWindows(Handle);
            for (int i = 0; i < snapshot.Count; ++i)
            {
                var item = snapshot[i];
                WindowEntry old;
                if (known.TryGetValue(item.Handle, out old) && item.SameWindow(old))
                {
                    item.Number = old.Number;
                    if (item.SameRow(old)) snapshot[i] = old;
                }
                else item.Number = ++lastNumber;
            }
            snapshot.Sort((a, b) => a.Number.CompareTo(b.Number));
            bool changed = snapshot.Count != entries.Count;
            for (int i = 0; !changed && i < snapshot.Count; ++i) changed = snapshot[i] != entries[i];
            if (!changed && !force) return;
            var firstVisible = list.Items.Count != 0 ? (WindowEntry)list.Items[list.TopIndex] : null;
            entries = snapshot;
            RenderList(previous, firstVisible);
            Invalidate(Ink.R(27,151,488,372));
        }

        void Filter() { if (!filtering) RenderList(null); }

        void RenderList(WindowEntry preferred, WindowEntry firstVisible = null)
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
                int select = 0, top = -1;
                foreach (var window in entries)
                {
                    if (!showAuxiliary && window.Auxiliary) continue;
                    if (byNumber ? window.Number != n : (window.Caption.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0 &&
                        window.App.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                    if (window.SameWindow(preferred)) select = list.Items.Count;
                    if (window.SameWindow(firstVisible)) top = list.Items.Count;
                    list.Items.Add(window);
                }
                if (list.Items.Count != 0) list.SelectedIndex = select;
                if (top >= 0) list.TopIndex = top;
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
            int hidden = 0;
            foreach (var w in entries) if (w.Auxiliary) ++hidden;
            string count = (number.Text.Trim().Length == 0 ? "共 " : "匹配 ") + list.Items.Count + " 个窗口";
            if (hidden > 0 && !showAuxiliary) count += "    ·    已隐藏 " + hidden + " 个";
            if (tray.Any) count += "    ·    托盘可恢复";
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

        void TrayChanged()
        {
            if (!initialized || Disposing || IsDisposed) return;
            UpdateTrayIcon();
            if (exitRequested && !tray.Any && !Disposing && !IsDisposed && IsHandleCreated)
                BeginInvoke((Action)delegate { if (exitRequested && !IsDisposed) Close(); });
            if (session != null || Disposing || IsDisposed || !IsHandleCreated) return;
            RefreshSnapshot(true);
        }

        internal void BackgroundAction(int command)
        {
            if (session != null) return;
            var current = Selected;
            if (current == null || !current.StillExists() || !Native.IsWindowVisible(current.Handle) ||
                Native.IsHungAppWindow(current.Handle))
            {
                Say("窗口已关闭或没有响应，请刷新后重试。", true);
                return;
            }
            if (command == 0)
            {
                DropPreview();
                int count = current.Auxiliary ? 0 : tray.HideProcess(current, Handle);
                TrayChanged();
                Say(count < 0 ? "无法为此应用启用关闭保活，未收起窗口。" : count == 0 ? "无法收起此应用窗口。" :
                    "已请求收起 " + count + " 个窗口；可点击托盘图标恢复原窗口。", count <= 0);
            }
            else if (command == -1)
            {
                bool ok = Native.SetWindowPos(current.Handle, new IntPtr(1), 0, 0, 0, 0,
                    Native.NoActivate | Native.KeepBounds | Native.Async);
                Say(ok ? "已请求将选中窗口置底。" : "无法将窗口置底。", !ok);
            }
            else
            {
                bool ok = Native.ShowWindowAsync(current.Handle, 7); // SW_SHOWMINNOACTIVE
                Say(ok ? "已请求最小化选中窗口。" : "无法最小化窗口。", !ok);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (initialized) Native.SetProp(Handle, Program.PickerMarker, new IntPtr(1));
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (IsHandleCreated) Native.RemoveProp(Handle, Program.PickerMarker);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (Program.OpenPickerMessage != 0 && m.Msg == (int)Program.OpenPickerMessage)
            {
                if (initialized && !Disposing && !IsDisposed) OpenPicker();
                return;
            }
            base.WndProc(ref m);
        }

        internal void OpenPicker()
        {
            if (Disposing || IsDisposed) return;
            // Recreate the taskbar-facing handle while still hidden, then publish the live window.
            if (!ShowInTaskbar) ShowInTaskbar = true;
            if (session != null)
            {
                // Bring the controls above a pinned full-screen target before attempting activation.
                revealUntil = clock.ElapsedMilliseconds + 500;
                TopMost = true;
            }
            WindowState = FormWindowState.Normal;
            if (!Visible) Show();
            else if (Native.IsIconic(Handle)) Native.ShowWindowAsync(Handle, 9); // SW_RESTORE
            if (!Array.Exists(Screen.AllScreens, s => s.WorkingArea.IntersectsWith(Bounds))) CenterToScreen();
            BringToFront();
            Activate();
            if (session != null) stop.Focus();
            else number.Focus();
            TrayChanged();
        }

        void EnsurePickerTrayIcon()
        {
            if (pickerIcon != null) return;
            using (var resource = typeof(PinForm).Assembly.GetManifestResourceStream("WindowPin.RunningTray.ico"))
                runningTrayIcon = new Icon(resource, SystemInformation.SmallIconSize);
            pickerMenu = TrayWindows.CreatePickerMenu(OpenPicker, ExitWindowPin);
            pickerIcon = new NotifyIcon { Text = "WindowPin — 左键打开，右键退出 WindowPin", ContextMenuStrip = pickerMenu };
            pickerIcon.MouseClick += delegate(object sender, MouseEventArgs e) {
                if (e.Button == MouseButtons.Left) OpenPicker();
            };
            UpdateTrayIcon();
            pickerIcon.Visible = true;
        }

        void UpdateTrayIcon()
        {
            if (pickerIcon == null) return;
            var icon = session != null || tray.HasHiddenWindows ? runningTrayIcon : Icon;
            if (pickerIcon.Icon != icon) pickerIcon.Icon = icon;
            string state = session != null ? "正在置顶" : tray.HasHiddenWindows ? "有应用窗口已收起" : "待命";
            string tip = "WindowPin — " + state + " · 左键打开，右键管理";
            if (pickerIcon.Text != tip) pickerIcon.Text = tip;
        }

        void ParkPicker()
        {
            EnsurePickerTrayIcon();
            if (session != null) ReturnToPicker();
            DropPreview();
            // WinForms can revive an iconic window while recreating its shell handle.
            // Clear the minimized state on the still-visible window before parking it.
            WindowState = FormWindowState.Normal;
            Hide();
            // Close requests keep the process alive for the notification icon, but the shell
            // must not keep an old taskbar HWND for a window that no longer has a visible button.
            ShowInTaskbar = false;
        }

        internal void ExitWindowPin()
        {
            if (IsDisposed) return;
            exitRequested = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!exitRequested && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                ParkPicker();
            }
            else if (tray.Any)
            {
                tray.RestoreAll();
                if (tray.Any && e.CloseReason != CloseReason.WindowsShutDown)
                {
                    e.Cancel = true;
                    OpenPicker();
                    Say("正在恢复托盘窗口。若窗口未响应，请稍后再点「退出」。", true);
                }
            }
            base.OnFormClosing(e);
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
            // Arm the global shortcut only while a target is pinned.
            escape = new DoubleEsc();
            hook = Native.SetWindowsHookEx(13, keyProc, Native.GetModuleHandle(null), 0);
            if (hook == IntPtr.Zero) { Say("无法启用双按 Esc 还原，请稍后重试。", true); return; }
            DropPreview();
            try
            {
                session = new PinSession(selected, full.Checked);
                if (!session.Apply(true)) throw new InvalidOperationException("无法调整这个窗口，请检查权限或关闭全屏后再试。");
            }
            catch (InvalidOperationException ex)
            {
                ReleasePin();
                SelectionChanged();
                Say(ex.Message, true);
                return;
            }
            UpdateTrayIcon();
            pickerBounds = Bounds;
            Text = "窗口持续置顶（运行中）";
            AcceptButton = null;
            SuspendLayout();
            foreach (Control c in Controls) c.Visible = c == stop;
            ClientSize = Ink.R(0,0,430,222).Size;
            CenterToScreen();
            ResumeLayout();
            WindowState = FormWindowState.Minimized;
            timer.Start();
        }

        void ReleasePin()
        {
            timer.Stop();
            if (hook != IntPtr.Zero) { Native.UnhookWindowsHookEx(hook); hook = IntPtr.Zero; }
            escape = null;
            returnRequested = false;
            revealUntil = 0;
            var old = session;
            session = null;
            if (old != null) old.Dispose();
            UpdateTrayIcon();
        }

        void ReturnToPicker()
        {
            if (session == null) return;
            var previous = session.Target;
            ReleasePin();
            SuspendLayout();
            try
            {
                TopMost = false;
                // Restore on the visible HWND. Hiding a minimized WinForms window first
                // can preserve its native iconic placement across the next Show().
                WindowState = FormWindowState.Normal;
                Bounds = pickerBounds;
                if (!Array.Exists(Screen.AllScreens, s => s.WorkingArea.IntersectsWith(pickerBounds))) CenterToScreen();
                Text = "窗口持续置顶";
                foreach (Control c in Controls) c.Visible = c != stop && c != clear;
                AcceptButton = start;
            }
            finally { ResumeLayout(true); }
            Reload(previous.StillExists() ? previous : null);
            BringToFront();
            Activate();
            number.Focus();
            Invalidate(true);
        }

        IntPtr OnKey(int code, IntPtr message, IntPtr data)
        {
            // Only test for Esc; pass every event on unchanged, including both presses.
            if (session != null && !returnRequested && code == 0 && Marshal.ReadInt32(data) == 0x1B)
            {
                int kind = message.ToInt32();
                if (kind == 0x100 || kind == 0x104)
                {
                    if (escape.Note(true, clock.ElapsedMilliseconds))
                    {
                        // Do not resize other windows or enumerate them inside the hook.
                        returnRequested = true;
                        var current = session;
                        BeginInvoke((Action)delegate { if (session == current) ReturnToPicker(); });
                    }
                }
                else if (kind == 0x101 || kind == 0x105) escape.Note(false, clock.ElapsedMilliseconds);
            }
            return Native.CallNextHookEx(hook, code, message, data);
        }

        void OnTick(object sender, EventArgs e)
        {
            if (session == null || returnRequested) return;
            if (!session.Target.StillExists()) { ReturnToPicker(); return; }
            // Let the user bring the stop button in front of a full-screen target.
            bool showStop = Visible && WindowState != FormWindowState.Minimized &&
                (ContainsFocus || clock.ElapsedMilliseconds < revealUntil);
            if (TopMost != showStop) TopMost = showStop;
            if (!showStop && !session.Apply(false)) ReturnToPicker();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                ReleasePin();
                timer.Dispose();
                listTimer.Dispose();
                DropPreview();
                tip.Dispose();
                actions.Dispose();
                if (pickerIcon != null) { pickerIcon.Dispose(); pickerIcon = null; }
                if (pickerMenu != null) pickerMenu.Dispose();
                if (runningTrayIcon != null) runningTrayIcon.Dispose();
                tray.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}




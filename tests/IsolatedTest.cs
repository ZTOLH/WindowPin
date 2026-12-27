using System.Drawing.Drawing2D;
using System.Collections.Generic;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace WindowPin
{
    public static class IsolatedTest
    {
        [STAThread]
        public static int Main(string[] args)
        {
            try
            {
                if ((args.Length == 0 || (args.Length == 1 && args[0] == "--close-pair")) &&
                    Path.GetFileName(Assembly.GetExecutingAssembly().Location) == TrayFixtureExe)
                {
                    string folder = AppDomain.CurrentDomain.BaseDirectory;
                    using (var instance = Process.GetCurrentProcess())
                        File.AppendAllText(Path.Combine(folder, "launches.txt"), instance.Id.ToString(CultureInfo.InvariantCulture) + Environment.NewLine);
                    if (File.Exists(Path.Combine(folder, "slow-start"))) Thread.Sleep(800);
                    using (var icon = new Icon(typeof(TrayWindows).Assembly.GetManifestResourceStream("WindowPin.WindowHidden.ico")))
                    using (var app = new Form { Text = TrayFixtureTitle, Icon = icon })
                    using (var second = new Form { Text = TrayFixtureTitle + " 2", Icon = icon })
                    {
                        if (args.Length == 1) second.Show();
                        Application.Run(app);
                    }
                    return 0;
                }
                if (args.Length == 2 && args[1].StartsWith("WindowPinTest_")) { OnDesktop(args[0], args[1]); return 0; }
                if (args.Length != 1) throw new ArgumentException("Pass the full path of WindowPin.exe");
                Run(Path.GetFullPath(args[0]));
                return 0;
            }
            catch (Exception ex) {
                Console.Error.WriteLine(ex.GetType().FullName + ": " + ex.Message);
                var frames = new StackTrace(ex, false).GetFrames();
                if (frames != null) foreach (var frame in frames) Console.Error.WriteLine(frame.GetMethod());
                return 1;
            }
        }

        public static void Run(string exe)
        {
            TestKeySequence();
            Console.WriteLine("PASS: deliberate double-tap, autorepeat, timeout, and re-arming");
            string desktop = "WindowPinTest_" + Guid.NewGuid().ToString("N");
            IntPtr desk = CreateDesktop(desktop, null, IntPtr.Zero, 0, 0x1ff, IntPtr.Zero);
            if (desk == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error());
            try
            {
                string self = Assembly.GetExecutingAssembly().Location;
                var startup = new Startup { cb = (uint)Marshal.SizeOf(typeof(Startup)), desktop = @"winsta0\" + desktop };
                Info proc;
                var command = new StringBuilder("\"" + self + "\" \"" + exe + "\" " + desktop);
                if (!CreateProcess(self, command, IntPtr.Zero, IntPtr.Zero, true, 0, IntPtr.Zero, Path.GetDirectoryName(exe), ref startup, out proc))
                    throw new Win32Exception(Marshal.GetLastWin32Error());
                CloseHandle(proc.thread);
                try {
                    uint code;
                    Check(WaitForSingleObject(proc.process, 90000) == 0, "isolated test timeout");
                    Check(GetExitCodeProcess(proc.process, out code) && code == 0, "isolated-desktop test failed");
                } finally { CloseHandle(proc.process); }
            }
            finally { CloseDesktop(desk); }
        }

        private static void TestKeySequence()
        {
            var seq = new DoubleEsc();
            Check(!seq.Note(true, 10), "one press does not return");
            Check(!seq.Note(true, 420), "auto-repeat does not return");
            Check(!seq.Note(false, 490), "releasing does not exit");
            Check(seq.Note(true, 610), "second press at 600 ms returns");
            Check(!seq.Note(false, 680), "releasing after a double-tap");
            Check(!seq.Note(true, 900), "fresh first press");
            seq.Note(false, 980);
            Check(!seq.Note(true, 1501), "slow second press does not return");
            seq.Note(false, 1580);
            Check(seq.Note(true, 2000), "slow second press starts the next pair");
        }

        private static void OnDesktop(string exe, string desktop)
        {
            Native.UsePhysicalPixels();
            Application.EnableVisualStyles();
            TestSwitch(exe);
            TestMenus(exe);
            TestTrayPlugin();
            TestTrayRestartsOnlyOnClick(desktop);
            TestManagedClose(desktop, null);
            var chrome = Environment.GetEnvironmentVariable("WINDOWPIN_TEST_CHROME");
            if (!string.IsNullOrEmpty(chrome)) TestManagedClose(desktop, chrome);
            using (var a = new Form { Text = "测试目标 A", StartPosition = FormStartPosition.Manual, Bounds = new Rectangle(100, 100, 360, 250) })
            using (var b = new Form { Text = "测试目标 B", TopMost = true })
            {
                a.Show(); b.Show();
                Check(Native.IsTopmost(b.Handle) && !Native.IsTopmost(a.Handle), "initial topmost states");
                Rectangle bounds = a.Bounds;
                var screen = Screen.FromHandle(a.Handle).Bounds;
                int frame = Native.GetWindowLong(a.Handle, Native.Style) & Native.Frame;
                int edges = Native.GetWindowLong(a.Handle, Native.ExStyle) & Native.Edges;
                Console.WriteLine("Isolated test display: " + screen + "; original target: " + bounds);

                int pid;
                IntPtr picker = Launch(exe, desktop, out pid);
                using (var child = Process.GetProcessById(pid))
                try
                {
                    SelectByNumber(picker, a.Text);
                    Until(delegate { return Native.IsTopmost(a.Handle) && Before(a.Handle, b.Handle); }, "pin took precedence over an already-topmost window");
                    Until(delegate { return a.Bounds == screen; }, "default mode covers the complete monitor including the taskbar, got " + a.Bounds);
                    Check((Native.GetWindowLong(a.Handle, Native.Style) & Native.Frame) == 0, "no title bar or sizing border");
                    Check((Native.GetWindowLong(a.Handle, Native.ExStyle) & Native.Edges) == 0, "no extended border");
                    a.Bounds = new Rectangle(13,31,340,264);
                    Until(delegate { return a.Bounds == screen; }, "full-screen geometry enforced after resize");
                    Native.SetPinned(a.Handle, false);
                    Check(!Native.IsTopmost(a.Handle), "simulated app removing its own topmost status");
                    Until(delegate { return Native.IsTopmost(a.Handle) && Before(a.Handle, b.Handle); }, "timer re-applied topmost status");
                    Native.SetPinned(b.Handle, true);
                    Check(Before(b.Handle, a.Handle), "simulated another topmost window coming forward");
                    Until(delegate { return Before(a.Handle, b.Handle); }, "timer re-raised target without requiring loss of its topmost bit");
                    a.WindowState = FormWindowState.Minimized;
                    Pump(350);
                    Check(a.WindowState == FormWindowState.Minimized, "pin did not force-restore a minimized target");
                    a.WindowState = FormWindowState.Normal;
                    // A desktop launch must expose the controls even with the pinned target covering the screen.
                    LaunchAgain(exe, desktop);
                    Until(delegate { return Native.IsWindowVisible(picker) && !Native.IsIconic(picker) && Native.IsTopmost(picker); },
                        "desktop launch brings the live pin controls above the full-screen target");
                    Check(Before(picker, a.Handle), "pin controls are not obscured by the target");
                    for (int pass = 0; pass < 3; pass++)
                    {
                        IntPtr oldTaskbarWindow = picker;
                        // Exercise the system close command, direct shell-style WM_CLOSE and closing while minimized.
                        if (pass == 2)
                        {
                            Check(Native.ShowWindowAsync(picker, 6), "minimize the taskbar window");
                            Until(delegate { return Native.IsIconic(picker); }, "picker minimized before taskbar close");
                        }
                        Check(PostMessage(picker, pass == 0 ? 0x112u : 0x10u,
                            pass == 0 ? new IntPtr(0xF060) : IntPtr.Zero, IntPtr.Zero), "close request posted to taskbar window");
                        IntPtr parked = IntPtr.Zero;
                        try { Until(delegate {
                            parked = FindWindow(null, "窗口持续置顶");
                            uint retiredPid;
                            return parked != IntPtr.Zero && parked != oldTaskbarWindow && !Native.IsWindowVisible(parked) &&
                                Native.GetWindowThreadProcessId(oldTaskbarWindow, out retiredPid) == 0 && !Native.IsTopmost(a.Handle);
                        }, "close retired the old taskbar HWND and parked WindowPin"); }
                        catch (TimeoutException)
                        {
                            uint oldPid;
                            Native.GetWindowThreadProcessId(oldTaskbarWindow, out oldPid);
                            Console.WriteLine("close pass=" + pass + " old=" + oldTaskbarWindow + " oldPid=" + oldPid +
                                " oldVisible=" + Native.IsWindowVisible(oldTaskbarWindow) + " parked=" + parked +
                                " parkedVisible=" + Native.IsWindowVisible(parked) + " alive=" + !child.HasExited +
                                " targetTopmost=" + Native.IsTopmost(a.Handle) + " oldExStyle=" + Native.GetWindowLong(oldTaskbarWindow, Native.ExStyle));
                            throw;
                        }
                        Check((Native.GetWindowLong(parked, Native.ExStyle) & 0x40000) == 0,
                            "parked HWND does not advertise a taskbar button");
                        Check(!child.HasExited && a.Bounds == bounds, "parking keeps the app resident and restores target placement");
                        Check((Native.GetWindowLong(a.Handle, Native.Style) & Native.Frame) == frame, "normal exit restored frame");
                        Check((Native.GetWindowLong(a.Handle, Native.ExStyle) & Native.Edges) == edges, "normal exit restored edge style");
                        LaunchAgain(exe, desktop);
                        Until(delegate {
                            picker = FindWindow(null, "窗口持续置顶");
                            if (picker == IntPtr.Zero || picker == parked || !Native.IsWindowVisible(picker) || Native.IsIconic(picker)) return false;
                            uint samePid;
                            Native.GetWindowThreadProcessId(picker, out samePid);
                            return samePid == (uint)pid && (Native.GetWindowLong(picker, Native.ExStyle) & 0x40000) != 0;
                        }, "shortcut opens a normal, live taskbar HWND in the original process");
                    }
                    Check(Native.ShowWindowAsync(picker, 6), "minimize reopened window");
                    Until(delegate { return Native.IsIconic(picker); }, "reopened picker minimized");
                    LaunchAgain(exe, desktop);
                    Until(delegate { return Native.IsWindowVisible(picker) && !Native.IsIconic(picker); },
                        "shortcut restores a minimized picker instead of leaving it in the taskbar");
                    SelectByNumber(picker, a.Text);
                    Until(delegate { return Native.IsTopmost(a.Handle) && a.Bounds == screen; }, "controls still work after closing and reopening");
                    Check(PostMessage(picker, 0x10, IntPtr.Zero, IntPtr.Zero), "restore active target before test cleanup");
                    Until(delegate { return a.Bounds == bounds && !Native.IsTopmost(a.Handle); }, "target restored before cleanup");
                }
                finally {
                    // Only the fixture child created by Launch; never signal an existing user instance.
                    if (!child.HasExited) { PostMessage(picker, 0x10, IntPtr.Zero, IntPtr.Zero); Pump(250); }
                    if (!child.HasExited) { child.Kill(); child.WaitForExit(2000); }
                }
                Console.WriteLine("PASS: real executable, full-screen control recovery, taskbar close and close while minimized, repeated shell relaunch, and working controls");

                using (var local = new PinForm(false))
                {
                    local.Show();
                    Until(delegate { return ((ListBox)Field(local, "list")).Items.Count >= 2; }, "picker populated");
                    var text = (TextBox)Field(local, "number");
                    var list = (ListBox)Field(local, "list");
                    var start = (Button)Field(local, "start");
                    var full = (CheckBox)Field(local, "full");
                    Check(full.Checked && start.Text == "全屏置顶", "full screen is the default");
                    text.Text = "目标 B";
                    Check(list.Items.Count == 1 && ((WindowEntry)list.SelectedItem).Handle == b.Handle, "title search filters");
                    text.Text = Process.GetCurrentProcess().ProcessName.ToUpperInvariant();
                    Check(list.Items.Count >= 2, "app names searchable without case");
                    text.Text = "not-a-window-title-123";
                    Check(!start.Enabled && list.Items.Count == 0, "unknown titles cannot accidentally start");
                    full.Checked = false;
                    Check(start.Text == "仅置顶", "toggle switches modes");
                    Rectangle before = b.Bounds;
                    var entries = (System.Collections.Generic.List<WindowEntry>)Field(local, "entries");
                    text.Text = "0";
                    Invoke(local, "StartPin");
                    Check(Field(local, "session") == null && ((Label)Field(local, "feedback")).Text.Contains("编号"), "invalid number rejected");
                    int index = entries.FindIndex(x => x.Handle == b.Handle);
                    Check(index >= 0, "topmost target enumerated");
                    text.Text = (index + 1).ToString(CultureInfo.InvariantCulture);
                    Invoke(local, "StartPin");
                    Check(Field(local, "session") != null, "selected originally topmost target");
                    Check(b.Bounds == before, "topmost-only mode preserved geometry");
                    DoubleTap(local);
                    Check(Native.IsTopmost(b.Handle), "double Esc preserved an originally topmost window");
                    Check(b.Bounds == before, "topmost-only return preserved geometry");
                }
                using (var local = new PinForm(false))
                {
                    local.Show();
                    Until(delegate { return ((ListBox)Field(local, "list")).Items.Count >= 2; }, "picker populated");
                    Rectangle savedPicker = local.Bounds;
                    var search = (TextBox)Field(local, "number");
                    search.Text = "目标 A";
                    Check(local.AcceptButton != null, "Enter default button exists");
                    local.AcceptButton.PerformClick();
                    Pump(100);
                    Check(a.Bounds == screen && Native.IsTopmost(a.Handle), "Enter started full screen");
                    var pinIcon = (NotifyIcon)Field(local, "pickerIcon");
                    Check(HasPinColor(pinIcon.Icon, true), "active pin session turns tray pin red");
                    DoubleTap(local);
                    Check(HasPinColor(pinIcon.Icon, false), "ending pin session turns tray pin blue");
                    Check(!Native.IsTopmost(a.Handle) && a.Bounds == bounds && (Native.GetWindowLong(a.Handle, Native.Style) & Native.Frame) == frame,
                          "full-screen double Esc restored geometry, topmost and frame");
                    Check(local.Bounds == savedPicker && search.Text == "" && local.AcceptButton != null, "full picker restored for reuse");
                    Check(((WindowEntry)((ListBox)Field(local,"list")).SelectedItem).Handle == a.Handle, "reselect restored window");
                    Check((IntPtr)Field(local,"thumbnail") != IntPtr.Zero, "preview restored");
                    var extra = (Button)Field(local,"extras");
                    extra.PerformClick();
                    for (int round=0; round<3; ++round)
                    {
                        var full = (CheckBox)Field(local,"full");
                        full.Checked = round != 1;
                        search.Text = "目标 A";
                        local.AcceptButton.PerformClick();
                        Pump(80);
                        Check(Native.IsTopmost(a.Handle) && (a.Bounds == (full.Checked ? screen : bounds)), "re-pin in reused form");
                        if (round == 2) {
                            local.WindowState = FormWindowState.Normal;
                            Pump(70);
                            ((Button)Field(local, "stop")).PerformClick();
                        } else DoubleTap(local);
                        Pump(250);
                        Check(local.Visible && !local.IsDisposed && !Native.IsTopmost(a.Handle) && a.Bounds == bounds, "normal mode after reuse");
                        Check(local.Bounds == savedPicker && local.AcceptButton != null && search.Text.Length == 0, "layout and input reset");
                        Check(full.Checked == (round != 1) && (bool)Field(local, "showAuxiliary"), "filter and mode persist");
                    }
                    Console.WriteLine("PASS: four pins on one picker, Esc + button return, restored window, selection, focusable input, preview, dimensions, preferences");
                }
                TestAutoRefresh(a);
                TestTray(a, b);
                TestTrayPlaceholder(exe);
                using (var local = new PinForm(false))
                {
                    local.Show();
                    Until(delegate { return ((ListBox)Field(local, "list")).Items.Count >= 2; }, "picker populated");
                    TestFilter(local, a);
                    TestStates(a, screen, bounds);
                    ExerciseList(local, a, b);
                    using (var sample = new Form { FormBorderStyle = FormBorderStyle.None, Bounds = new Rectangle(60,60,960,540), ShowInTaskbar = false, Text = "巡游星河" })
                    {
                        sample.Paint += delegate(object sender, PaintEventArgs e) { DrawSky(e.Graphics); };
                        sample.Show();
                        Preview(local, sample, exe);
                    }
                    Invoke(local, "RefreshList");
                    var entries = (System.Collections.Generic.List<WindowEntry>)Field(local, "entries");
                    int index = entries.FindIndex(x => x.Handle == a.Handle);
                    Check(index >= 0, "enumerated target for target-closure check");
                    ((TextBox)Field(local, "number")).Text = (index + 1).ToString(CultureInfo.InvariantCulture);
                    Invoke(local, "StartPin");
                    Check(Native.IsTopmost(a.Handle), "pin before target close");
                    a.Close();
                    Until(delegate { return Field(local,"session") == null && local.Visible; }, "picker restored on target closure");
                    Check((IntPtr)Field(local, "hook") == IntPtr.Zero && local.WindowState == FormWindowState.Normal, "target close cleared hook and returned");
                }
                Console.WriteLine("PASS: invalid selection, Esc callback and cleanup, original topmost retention, and picker reopened when target closes");
            }
        }

        private sealed class Overlay : Form
        {
            protected override CreateParams CreateParams {
                get {
                    var cp = base.CreateParams;
                    cp.ExStyle = (cp.ExStyle & ~0x40000) | 0x08080080;
                    return cp;
                }
            }
        }
        private static void TestAutoRefresh(Form target)
        {
            using (var local = new PinForm(false))
            {
                string title = target.Text;
                local.Show();
                Until(delegate { return ((ListBox)Field(local, "list")).Items.Count > 0; }, "refresh fixture listed");
                var rows = (ListBox)Field(local, "list");
                var search = (TextBox)Field(local, "number");
                search.Text = title;
                search.Focus();
                search.SelectionStart = 1;
                var original = (WindowEntry)rows.SelectedItem;
                Check(original != null && original.Handle == target.Handle, "refresh fixture selected");
                var before = Field(local, "entries");
                Invoke(local, "AutoRefresh");
                Check(object.ReferenceEquals(before, Field(local, "entries")), "unchanged scan does not rebuild the UI");
                try
                {
                    target.Text = title + " · auto refresh";
                    Until(delegate {
                        var selected = (WindowEntry)rows.SelectedItem;
                        return selected != null && selected.Caption == target.Text;
                    }, "5-second timer updates a renamed window without F5", 6800);
                    var updated = (WindowEntry)rows.SelectedItem;
                    Check(updated.Handle == original.Handle && updated.Number == original.Number && search.Text == title &&
                        search.Focused && search.SelectionStart == 1, "refresh preserves selection, number, search, focus and caret");
                }
                finally { target.Text = title; }
            }
            Console.WriteLine("PASS: automatic five-second refresh preserves search, selection, numbering and focus, and skips unchanged rows");
        }

        private static void TestTray(Form a, Form b)
        {
            using (var local = new PinForm(false))
            using (var other = new Form { Text = "托盘测试 · 最小化窗口" })
            {
                local.Show();
                Until(delegate { return Field(local, "pickerIcon") != null; }, "main tray icon is created on startup");
                var runningIcon = (NotifyIcon)Field(local, "pickerIcon");
                Check(runningIcon.Visible, "running tray icon is visible");
                Check(HasPinColor(runningIcon.Icon, false) && runningIcon.Text.Contains("待命"), "idle tray pin is blue with text");
                Check(HasPinColor(local.Icon, false), "executable/window pin stays blue");
                TestTrayPlacement();
                other.Show();
                a.Icon = SystemIcons.Warning;
                b.Icon = SystemIcons.Information;
                other.WindowState = FormWindowState.Minimized;
                b.WindowState = FormWindowState.Maximized;
                Rectangle bounds = a.Bounds;
                var search = (TextBox)Field(local, "number");
                var tray = (TrayWindows)Field(local, "tray");
                Invoke(local, "RefreshList");
                search.Text = a.Text;
                local.BackgroundAction(0);
                Until(delegate { return !Native.IsWindowVisible(a.Handle) && !Native.IsWindowVisible(b.Handle) &&
                    !Native.IsWindowVisible(other.Handle); }, "tray hid all three normal windows, including minimized window");
                Check(local.Visible && tray.Any, "picker remains available as recovery path");
                Until(delegate { return HasPinColor(runningIcon.Icon, true) && runningIcon.Text.Contains("已收起"); },
                    "hidden application turns tray pin red with text");
                var group = ((System.Collections.IList)PrivateField(tray, "groups"))[0];
                var notification = (NotifyIcon)group.GetType().GetField("Icon", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(group);
                using (var original = a.Icon.ToBitmap())
                using (var sibling = b.Icon.ToBitmap())
                using (var actual = notification.Icon.ToBitmap())
                {
                    Check(actual.GetPixel(actual.Width/2, actual.Height/2) == original.GetPixel(original.Width/2, original.Height/2),
                        "tray uses selected application's window icon");
                    Check(actual.GetPixel(actual.Width/2, actual.Height/2) != sibling.GetPixel(sibling.Width/2, sibling.Height/2),
                        "tray does not use the other window's icon");
                }
                ClickTrayIcon(notification);
                Check(PrivateField(group, "Panel") == null, "one left click does not open a management panel");
                Until(delegate { return Native.IsWindowVisible(a.Handle) && Native.IsWindowVisible(b.Handle) &&
                    Native.IsWindowVisible(other.Handle) && !tray.Any; }, "tray restored all windows");
                Check(notification.Visible && ((System.Collections.IList)PrivateField(tray, "groups")).Count == 1,
                    "one left click restores the app without removing its tray icon");
                Check(HasPinColor(runningIcon.Icon, false), "restored application leaves an idle blue pin even with shortcut retained");
                Check(a.Bounds == bounds && Native.IsZoomed(b.Handle) && Native.IsIconic(other.Handle), "tray restored geometry and display states");
                Invoke(local, "RefreshList");
                search.Text = a.Text;
                local.BackgroundAction(7);
                Until(delegate { return Native.IsIconic(a.Handle); }, "minimize command");
                a.WindowState = FormWindowState.Normal;
                b.WindowState = FormWindowState.Normal;
                local.BackgroundAction(-1);
                Until(delegate { return !Before(a.Handle, local.Handle) && !Native.IsIconic(a.Handle); }, "lower command");
                local.BackgroundAction(0);
                Until(delegate { return !Native.IsWindowVisible(a.Handle); }, "second hide");
                var groups = (System.Collections.IList)PrivateField(tray, "groups");
                Check(groups.Count == 1 && object.ReferenceEquals(groups[0], group), "second hide reuses tray shortcut");
                Pump(260); // Let the tray observe the application's fully hidden state before it opens itself.
                Check(Native.ShowWindowAsync(a.Handle, 4) && Native.ShowWindowAsync(b.Handle, 4) &&
                    Native.ShowWindowAsync(other.Handle, 4), "simulate application restoring its own windows");
                Until(delegate { return Native.IsWindowVisible(a.Handle) && !tray.Any; }, "self-reopened application is no longer marked hidden");
                Check(notification.Visible && groups.Count == 1, "application reopening itself does not remove retained tray icon");
                Invoke(local, "RefreshList");
                search.Text = a.Text;
                local.BackgroundAction(0);
                Until(delegate { return !Native.IsWindowVisible(a.Handle); }, "third hide");
                ClickTrayIcon(notification, MouseButtons.Right);
                var secondPanel = (TrayPanel)PrivateField(group, "Panel");
                Check(secondPanel != null && secondPanel.Visible && !Native.IsWindowVisible(a.Handle),
                    "one right click opens the panel without restoring the target");
                Check(Screen.FromPoint(Cursor.Position).WorkingArea.Contains(secondPanel.Bounds),
                    "management panel stays within the tray monitor's work area");
                ClickTrayIcon(notification, MouseButtons.Right);
                Check(secondPanel == PrivateField(group, "Panel"), "repeated right clicks reuse the same app panel");
                secondPanel.RestoreButton.PerformClick();
                Until(delegate { return Native.IsWindowVisible(a.Handle) && !tray.Any; }, "panel restores application without clearing its tray icon");
                Check(notification.Visible && groups.Count == 1, "restoring keeps tile");
                Invoke(local, "RefreshList");
                search.Text = a.Text;
                local.BackgroundAction(0);
                Until(delegate { return !Native.IsWindowVisible(a.Handle); }, "hide again before explicit exit");
                for (int click = 0; click < 2; click++)
                {
                    // Route the same system command as the title-bar X, not a direct Form.Close().
                    Check(PostMessage(local.Handle, 0x112, new IntPtr(0xF060), IntPtr.Zero), "title-bar close posted");
                    Until(delegate { return !local.Visible; }, "X hid the picker");
                    Check(!local.IsDisposed && tray.Any && !Native.IsWindowVisible(a.Handle),
                        "X does not exit or restore hidden targets");
                    var main = (NotifyIcon)Field(local, "pickerIcon");
                    Check(main != null && main.Visible && notification.Visible && groups.Count == 1,
                        "X leaves both WindowPin and the hidden app in the tray");
                    if (click == 0)
                    {
                        ClickTrayIcon(main);
                        Check(local.Visible && main.Visible, "single click reopens picker without removing its tray icon");
                    }
                }
                ClickTrayIcon(notification, MouseButtons.Right);
                var parkedPanel = (TrayPanel)PrivateField(group, "Panel");
                Check(parkedPanel != null && parkedPanel.Visible && !local.Visible && !local.IsDisposed,
                    "app tray click does not reopen the parked picker");
                parkedPanel.CloseButton.PerformClick();
                Check(groups.Count == 1 && !local.Visible && !Native.IsWindowVisible(a.Handle),
                    "closing the management panel alone keeps the app parked and the picker closed");
                ClickTrayIcon(notification);
                Until(delegate { return Native.IsWindowVisible(a.Handle) && !tray.Any; }, "left click restores target while picker is parked");
                Check(!local.Visible && notification.Visible && PrivateField(group, "Panel") == null,
                    "left click keeps the icon and does not open the parked picker or management panel");
                Check(HasPinColor(runningIcon.Icon, false), "parked picker and retained shortcut alone stay blue");
                var target = (WindowEntry)PrivateField(group, "Target");
                Check(tray.HideProcess(target, local.Handle) > 0, "park target again before removing its tray item");
                Until(delegate { return !Native.IsWindowVisible(a.Handle); }, "target parked before removal");
                ClickTrayIcon(notification, MouseButtons.Right);
                var removePanel = (TrayPanel)PrivateField(group, "Panel");
                Check(removePanel != null && notification.ContextMenuStrip == null, "right-click opens panel directly, without legacy menu");
                removePanel.RemoveButton.PerformClick();
                Until(delegate { return groups.Count == 0 && Native.IsWindowVisible(a.Handle) && Native.IsWindowVisible(b.Handle); },
                    "removing an app from tray restores windows and removes just that icon");
                var mainTray = (NotifyIcon)Field(local, "pickerIcon");
                Check(!local.IsDisposed && !local.Visible && mainTray.Visible, "app tray removal leaves the pin and WindowPin running");
                Check(HasPinColor(mainTray.Icon, false), "WindowPin parked on its own stays blue");
                ClickTrayIcon(mainTray);
                Check(local.Visible && HasPinColor(mainTray.Icon, false), "reopening an idle picker keeps the icon blue");
                Invoke(local, "RefreshList");
                search.Text = a.Text;
                local.BackgroundAction(0);
                Until(delegate { return !Native.IsWindowVisible(a.Handle); }, "hide before explicit WindowPin exit");
                mainTray.ContextMenuStrip.Items[2].PerformClick();
                Until(delegate { return local.IsDisposed && Native.IsWindowVisible(a.Handle) && Native.IsWindowVisible(b.Handle); },
                    "explicit red pin exit restores hidden targets and disposes picker");
            }
            Console.WriteLine("PASS: independent app tray panel, restore/retain icon, remove without opening or exiting picker, red pin opens and explicitly exits WindowPin");
        }

        private static void TestTrayPlugin()
        {
            using (var plugin = new Form { Text = "插件 · 启动窗口", Icon = SystemIcons.Information })
            using (var replacement = new Form { Text = "插件 · 工作窗口" })
            using (var helper = new Overlay { Text = "插件辅助层" })
            using (var local = new PinForm(false))
            {
                plugin.Show();
                local.Show();
                Until(delegate { return Field(local, "pickerIcon") != null; }, "plugin picker ready");
                var tray = (TrayWindows)Field(local, "tray");
                var groups = (System.Collections.IList)PrivateField(tray, "groups");
                var pin = (NotifyIcon)Field(local, "pickerIcon");
                ((TextBox)Field(local, "number")).Text = plugin.Text;
                local.BackgroundAction(0);
                Until(delegate { return tray.HasHiddenWindows && !Native.IsWindowVisible(plugin.Handle); }, "plugin parked");
                var group = groups[0];
                var icon = (NotifyIcon)PrivateField(group, "Icon");
                var artwork = icon.Icon;
                local.Close();
                Check(!local.Visible && !local.IsDisposed, "picker parked independently");
                ClickTrayIcon(icon);
                Until(delegate { return Native.IsWindowVisible(plugin.Handle); }, "plugin opens with a single click");
                plugin.Hide(); // Some apps implement their title-bar X by hiding the same HWND.
                Check(!Native.IsWindowVisible(plugin.Handle) && !tray.Any, "self-hidden target is not a recorded WindowPin hide");
                ClickTrayIcon(icon);
                Until(delegate { return Native.IsWindowVisible(plugin.Handle); }, "left click reopens HWND hidden by the app itself");
                Check(!local.Visible && icon.Visible && groups.Count == 1, "self-hidden target reopens without opening WindowPin");
                // A plug-in may tear down the launcher and only create its real HWND later.
                plugin.Close();
                helper.Show();
                Pump(500); // Cross at least two pruning ticks with no regular window.
                Check(groups.Count == 1 && groups[0] == group && icon.Visible && icon.Icon == artwork,
                    "a plugin replacing its HWND must not lose its tray icon between windows");
                Check(!tray.Any && !tray.HasHiddenWindows && HasPinColor(pin.Icon, false), "no stale hidden window after replacement");
                ClickTrayIcon(icon, MouseButtons.Right);
                var panel = (TrayPanel)PrivateField(group, "Panel");
                Check(panel.Visible && !panel.RestoreButton.Enabled && panel.RemoveButton.Enabled,
                    "no replacement yet: helper and picker are not activatable, removal remains available");
                replacement.Show();
                replacement.WindowState = FormWindowState.Minimized;
                Until(delegate { return panel.RestoreButton.Enabled; }, "management follows the new ordinary window");
                ClickTrayIcon(icon);
                Until(delegate { return !Native.IsIconic(replacement.Handle); }, "existing shortcut opens the replacement window");
                Check(!local.Visible && panel.IsDisposed && icon.Visible && groups.Count == 1, "opening replacement retains icon and parked picker");
                var next = Native.ListWindows(local.Handle).Find(w => w.Handle == replacement.Handle);
                Check(next != null && tray.HideProcess(next, local.Handle) == 1, "re-park only the replacement window");
                Until(delegate { return !Native.IsWindowVisible(replacement.Handle) && tray.HasHiddenWindows; }, "replacement parked");
                Check(groups.Count == 1 && PrivateField(group, "Icon") == icon && icon.Visible && helper.Visible,
                    "re-park reuses the original tray entry and ignores helper windows");
                replacement.Close();
                Pump(450);
                ClickTrayIcon(icon, MouseButtons.Right);
                var pending = (TrayPanel)PrivateField(group, "Panel");
                Check(pending != null && !pending.RestoreButton.Enabled && icon.Visible, "plugin closed while parked retains removable icon");
                pending.RemoveButton.PerformClick();
                Check(groups.Count == 0 && !icon.Visible && pin.Visible && !local.Visible, "only explicit removal drops the plugin icon");
            }
            Console.WriteLine("PASS: plugin HWND replacement, delayed reopen, helper exclusion, icon reuse and explicit-only removal");
        }

        const string TrayFixtureExe = "Focus Notes.exe";
        const string TrayFixtureTitle = "项目笔记 · 工作区";

        private static void TestTrayRestartsOnlyOnClick(string desktop)
        {
            var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "WindowPinTray-" + Guid.NewGuid().ToString("N")));
            string fixture = Path.Combine(folder.FullName, TrayFixtureExe);
            string launches = Path.Combine(folder.FullName, "launches.txt");
            File.Copy(Assembly.GetExecutingAssembly().Location, fixture);
            var original = Spawn(fixture, desktop);
            try
            {
                WindowEntry target = null;
                Until(delegate {
                    target = Native.ListWindows(IntPtr.Zero, original.pid).Find(w => w.Caption == TrayFixtureTitle);
                    return target != null;
                }, "original fixture ready");
                using (var tray = new TrayWindows(delegate { }))
                {
                    Check(tray.HideProcess(target, IntPtr.Zero) == 1, "fixture without its own tray parked and protected");
                    Until(delegate { return tray.HasHiddenWindows; }, "fixture first parked");
                    var groups = (System.Collections.IList)PrivateField(tray, "groups");
                    var group = groups[0];
                    var notification = (NotifyIcon)PrivateField(group, "Icon");
                    ClickTrayIcon(notification, MouseButtons.Right);
                    var livePanel = (TrayPanel)PrivateField(group, "Panel");
                    Check(livePanel.RestoreButton.Enabled && !livePanel.RestoreButton.RestartMode &&
                        livePanel.RestoreButton.Text == "恢复原窗口", "live app offers restore instead of restart");
                    ClickTrayIcon(notification);
                    Until(delegate { return !tray.Any && target.StillExists() && Native.IsWindowVisible(target.Handle); }, "live app restores original window");
                    Check(File.ReadAllLines(launches).Length == 1, "live restore does not start a replacement");
                    File.WriteAllText(Path.Combine(folder.FullName, "slow-start"), "");
                    var current = target;
                    for (int attempt = 0; attempt < 2; ++attempt)
                    {
                        uint oldPid = current.Pid;
                        using (var process = Process.GetProcessById((int)oldPid)) { process.Kill(); Check(process.WaitForExit(3000), "fixture forcibly exited"); }
                        ClickTrayIcon(notification, MouseButtons.Right);
                        var panel = (TrayPanel)PrivateField(group, "Panel");
                        Check(panel.RestoreButton.Enabled && panel.RestoreButton.RestartMode &&
                            panel.RestoreButton.Text == "重新启动应用", "dead app offers explicit restart");
                        if (attempt == 0) TestTrayDesign(panel);
                        tray.RestoreAll();
                        Pump(350);
                        Check(File.ReadAllLines(launches).Length == attempt + 1, "timer, right click and Restore All never start an app");
                        if (attempt == 0) panel.RestoreButton.PerformClick();
                        else ClickTrayIcon(notification);
                        Check(!panel.RestoreButton.Enabled, "restart action stays disabled while waiting for the first window");
                        for (int click = 0; click < 4; ++click) ClickTrayIcon(notification);
                        Until(delegate {
                            current = (WindowEntry)PrivateField(group, "Target");
                            return current.Pid != oldPid && current.StillExists() && Native.IsWindowVisible(current.Handle);
                        }, "tracker follows the process started on click", 8000);
                        Check(groups.Count == 1 && groups[0] == group && notification.Visible, "restart reuses the existing tray icon");
                        Check(File.ReadAllLines(launches).Length == attempt + 2, "rapid clicks start only one new process");
                        using (var process = Process.GetProcessById((int)current.Pid))
                            Check(string.Equals(process.MainModule.FileName, fixture, StringComparison.OrdinalIgnoreCase), "started original executable");
                        SendTestClose(current, 0x10);
                        Until(delegate { return tray.HasHiddenWindows && current.StillExists() && !Native.IsWindowVisible(current.Handle); },
                            "the restarted process is protected against the next standard close");
                    }
                    ClickTrayIcon(notification, MouseButtons.Right);
                    ((TrayPanel)PrivateField(group, "Panel")).RemoveButton.PerformClick();
                    Until(delegate { return groups.Count == 0 && current.StillExists() && Native.IsWindowVisible(current.Handle); }, "removing tray entry restores without closing app");
                }
            }
            finally
            {
                if (WaitForSingleObject(original.process, 0) == 258)
                    using (var process = Process.GetProcessById((int)original.pid)) { process.Kill(); process.WaitForExit(2000); }
                CloseHandle(original.process);
                if (File.Exists(launches)) foreach (string line in File.ReadAllLines(launches))
                {
                    int pid;
                    if (!int.TryParse(line, out pid)) continue;
                    try
                    {
                        using (var process = Process.GetProcessById(pid))
                            if (!process.HasExited && string.Equals(process.MainModule.FileName, fixture, StringComparison.OrdinalIgnoreCase))
                            { process.Kill(); process.WaitForExit(2000); }
                    }
                    catch (ArgumentException) { } // Fixture already exited.
                    catch (Win32Exception) { } // No authority to touch a recycled PID.
                }
                foreach (var file in folder.GetFiles()) file.Delete();
                folder.Delete();
            }
            Console.WriteLine("PASS: live restore, no automatic launch, click-only restart with deduplication, and protection reapplied to the new process");
        }

        private static void TestManagedClose(string desktop, string chrome)
        {
            var folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), "WindowPinClose-" + Guid.NewGuid().ToString("N")));
            string fixture = Path.Combine(folder.FullName, TrayFixtureExe);
            if (string.IsNullOrEmpty(chrome)) File.Copy(Assembly.GetExecutingAssembly().Location, fixture);
            bool pair = string.IsNullOrEmpty(chrome);
            var original = pair ? Spawn(fixture, desktop, " --close-pair") : Spawn(chrome, desktop,
                " --user-data-dir=\"" + folder.FullName + "\" --no-first-run --no-default-browser-check --disable-background-networking about:blank");
            try
            {
                WindowEntry target = null;
                List<WindowEntry> windows = null;
                Until(delegate {
                    windows = Native.ListWindows(IntPtr.Zero, original.pid).FindAll(w => !w.Auxiliary);
                    target = pair ? windows.Find(w => w.Caption == TrayFixtureTitle) : windows.Find(w => true);
                    return target != null && windows.Count >= (pair ? 2 : 1);
                }, "close-to-tray fixture ready", 12000);
                using (var tray = new TrayWindows(delegate { }))
                {
                    Check(tray.HideProcess(target, IntPtr.Zero) != 0, "registered fixture for close-to-tray");
                    Until(delegate { return tray.HasHiddenWindows; }, "fixture first parked");
                    var group = ((System.Collections.IList)PrivateField(tray, "groups"))[0];
                    var guard = (TrayCloseGuard)PrivateField(tray, "closeGuard");
                    Check(guard.Available && ((System.Collections.IList)PrivateField(group, "Guarded")).Count > 0,
                        "fixture close commands were registered");
                    var notification = (NotifyIcon)PrivateField(group, "Icon");
                    foreach (uint command in new uint[] { 0xA2, 0x112, 0x10 })
                    {
                        ClickTrayIcon(notification);
                        Until(delegate { return !tray.Any && Native.IsWindowVisible(target.Handle); }, "tray restored the same window");
                        IntPtr captionPoint = IntPtr.Zero;
                        if (command == 0xA2)
                        {
                            if (!string.IsNullOrEmpty(chrome))
                            {
                                Native.Rect rect;
                                Check(Native.GetWindowRect(target.Handle, out rect), "Chrome has caption bounds");
                                for (int y = 8; y <= 56 && captionPoint == IntPtr.Zero; y += 4)
                                    for (int x = 12; x <= 68 && captionPoint == IntPtr.Zero; x += 4)
                                    {
                                        var point = new IntPtr(((rect.Top + y) << 16) | ((rect.Right - x) & 0xffff));
                                        if (SendMessage(target.Handle, 0x84, IntPtr.Zero, point) == new IntPtr(20)) captionPoint = point;
                                    }
                                Check(captionPoint != IntPtr.Zero, "Chrome reports HTCLOSE at its visible caption button");
                            }
                            Check(PostMessage(target.Handle, 0xA1, new IntPtr(20), captionPoint), "posted caption button press");
                        }
                        if (command == 0xA2)
                            Check(PostMessage(target.Handle, command, new IntPtr(20), captionPoint), "posted caption button release");
                        else SendTestClose(target, command);
                        Until(delegate { return target.StillExists() && tray.HasHiddenWindows && !Native.IsWindowVisible(target.Handle); },
                            "close parked the original window instead of destroying it");
                        foreach (var window in windows) SendTestClose(window, 0x10); // Remaining messages from a taskbar close batch.
                        Check(windows.TrueForAll(w => w.StillExists() && !Native.IsWindowVisible(w.Handle)),
                            "close batch can destroy neither the first nor the other already parked windows");
                        Check(WaitForSingleObject(original.process, 0) == 258, "original process still running");
                    }
                    if (pair)
                    {
                        ClickTrayIcon(notification);
                        Until(delegate { return !tray.Any && Native.IsWindowVisible(target.Handle); }, "restore before stalled-controller close");
                        Thread.Sleep(5600); // No message pumping on WindowPin's UI thread.
                        SendTestClose(target, 0x10);
                        Check(target.StillExists() && WaitForSingleObject(original.process, 0) == 258,
                            "close cannot kill the app while WindowPin's UI is busy");
                        Until(delegate { return tray.HasHiddenWindows && !Native.IsWindowVisible(target.Handle); },
                            "the pending close parks the original once WindowPin resumes");
                        Console.WriteLine("PASS: synchronous close preserves the target while the WindowPin receiver is busy");
                    }
                    ClickTrayIcon(notification, MouseButtons.Right);
                    var panel = (TrayPanel)PrivateField(group, "Panel");
                    panel.RemoveButton.PerformClick();
                    Until(delegate { return !tray.Any && Native.IsWindowVisible(target.Handle); }, "explicit removal restores its window");
                    Check(PostMessage(target.Handle, 0x10, IntPtr.Zero, IntPtr.Zero), "normal close after removal");
                    Until(delegate { return !target.StillExists(); }, "explicit removal returns control to original close handler");
                }
                Console.WriteLine("PASS: close-to-tray keeps the original HWND and PID via caption clicks and synchronous SC_CLOSE / WM_CLOSE batches; removal restores normal close (" +
                    (string.IsNullOrEmpty(chrome) ? "WinForms" : "Chrome isolated profile") + ")");
            }
            finally
            {
                if (WaitForSingleObject(original.process, 1000) == 258)
                {
                    try { using (var process = Process.GetProcessById((int)original.pid)) { process.Kill(); process.WaitForExit(3000); } }
                    catch (ArgumentException) { } // Already exited.
                    catch (System.ComponentModel.Win32Exception) { if (WaitForSingleObject(original.process, 1000) != 0) throw; }
                }
                CloseHandle(original.process);
                if (string.IsNullOrEmpty(chrome))
                {
                    foreach (var file in folder.GetFiles()) file.Delete();
                    folder.Delete();
                }
            }
        }

        private static void SendTestClose(WindowEntry target, uint command)
        {
            IntPtr ignored;
            Check(SendMessageTimeout(target.Handle, command, command == 0x112 ? new IntPtr(0xF060) : IntPtr.Zero,
                IntPtr.Zero, 3, 1000, out ignored) != IntPtr.Zero, "sent cross-process close command synchronously");
        }

        [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
        private static extern IntPtr SendMessageTimeout(IntPtr target, uint msg, IntPtr w, IntPtr l, uint flags, uint ms, out IntPtr result);

        private static void TestTrayDesign(TrayPanel panel)
        {
            var heading = (Label)PrivateField(panel, "appName");
            foreach (float factor in new[] { 1f, 1.25f, 1.5f, 1.75f, 2f })
            {
                panel.LayoutAt(factor);
                Check(heading.Visible && !string.IsNullOrEmpty(heading.Text) && heading.Height >= heading.Font.Height,
                    "app identity has enough height at scale " + factor);
                Check(panel.Region != null && !panel.Region.IsVisible(1, 1) &&
                    panel.Region.IsVisible(panel.Width - 2, panel.Height / 2), "outer window corners are rounded at scale " + factor);
                Check(panel.ClientRectangle.Contains(panel.RemoveButton.Bounds) &&
                    !panel.RestoreButton.Bounds.IntersectsWith(panel.RemoveButton.Bounds), "separated actions at scale " + factor);
                using (var capture = new Bitmap(panel.Width, panel.Height))
                {
                    panel.DrawToBitmap(capture, new Rectangle(Point.Empty, capture.Size));
                    var button = panel.RestoreButton.Bounds;
                    Check(capture.GetPixel(button.Left + 2, button.Top + 2) != Ink.Danger &&
                          capture.GetPixel(button.Left + button.Width / 4, button.Top + button.Height / 2) == Ink.Danger,
                          "red restart action retains a rounded corner and a solid center at scale " + factor);
                    if (factor != 1.5f) continue;
                    // Keep the window silhouette in the review image rather than showing the capture's corner pixels.
                    using (var screenshot = new Bitmap(capture.Width, capture.Height))
                    using (var graphics = Graphics.FromImage(screenshot))
                    {
                        graphics.SetClip(panel.Region, System.Drawing.Drawing2D.CombineMode.Replace);
                        graphics.DrawImageUnscaled(capture, 0, 0);
                        screenshot.Save(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tray-review.png"));
                    }
                }
            }
            Console.WriteLine("PASS: rounded tray window, button artwork, and action layout at 100%, 125%, 150%, 175% and 200%");
        }

        private static void TestTrayPlacement()
        {
            var size = new Size(408, 220);
            var work = new Rectangle(-1920, -20, 1920, 1040);
            Point above = TrayPanel.NearTray(new Point(-20, 1040), size, work);
            Point below = TrayPanel.NearTray(new Point(-20, -40), size, work);
            Point right = TrayPanel.NearTray(new Point(-1940, 300), size, work);
            Point left = TrayPanel.NearTray(new Point(20, 300), size, work);
            Point overflow = TrayPanel.NearTray(new Point(-25, 880), size, work);
            Check(above.Y + size.Height == work.Bottom - 8 && below.Y == work.Top + 8,
                "panel sits directly above bottom tray or below top tray");
            Check(right.X == work.Left + 8 && left.X + size.Width == work.Right - 8,
                "panel opens inward from left and right trays");
            Check(work.Contains(new Rectangle(overflow, size)) && overflow.Y + size.Height == 872,
                "overflow popup anchors the panel to the click on monitors with negative coordinates");
        }

        private static bool HasPinColor(Icon icon, bool red)
        {
            int reds = 0, blues = 0;
            using (var bmp = icon.ToBitmap())
                for (int y = 0; y < bmp.Height; ++y)
                    for (int x = 0; x < bmp.Width; ++x)
                    {
                        var c = bmp.GetPixel(x, y);
                        if (c.A > 128 && c.R - c.B > 70) reds++;
                        if (c.A > 128 && c.B - c.R > 70) blues++;
                    }
            return red ? reds > blues : blues > reds;
        }

        private static void ClickTrayIcon(NotifyIcon icon, MouseButtons button = MouseButtons.Left)
        {
            var handler = typeof(NotifyIcon).GetMethod("OnMouseClick", BindingFlags.Instance | BindingFlags.NonPublic);
            handler.Invoke(icon, new object[] { new MouseEventArgs(button, 1, 0, 0, 0) });
        }

        private static object PrivateField(object instance, string name)
        { return instance.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(instance); }

        private static void TestTrayPlaceholder(string exe)
        {
            var target = new NativeWindow(); // WinForms' bare native class has no custom icon.
            target.CreateHandle(new CreateParams { Caption = "无图标窗口", Style = 0x10CF0000, X = 80, Y = 80, Width = 360, Height = 260 });
            try
            {
                using (var form = new Form())
                using (var supportedOnly = new TrayWindows(delegate { }))
                using (var tray = new TrayWindows(delegate { }, false))
                {
                    form.Show();
                    var entry = Native.ListWindows(form.Handle).Find(w => w.Handle == target.Handle);
                    Check(entry != null && !entry.Auxiliary, "iconless app window appears in list");
                    Check(supportedOnly.HideProcess(entry, form.Handle) == -1 && Native.IsWindowVisible(entry.Handle) &&
                        ((System.Collections.IList)PrivateField(supportedOnly, "groups")).Count == 0, "unsupported target stays visible and no tray icon is created");
                    using (var copy = Native.CopyWindowIcon(target.Handle)) Check(copy == null, "no custom icon in native class");
                    Check(tray.HideProcess(entry, form.Handle) > 0, "hide iconless window");
                    var group = ((System.Collections.IList)PrivateField(tray, "groups"))[0];
                    var notification = (NotifyIcon)group.GetType().GetField("Icon", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(group);
                    Check(object.ReferenceEquals(notification.Icon, PrivateField(tray, "placeholder")), "notification uses explicit placeholder");
                    using (var bmp = notification.Icon.ToBitmap())
                    {
                        var blue = bmp.GetPixel(bmp.Width / 2, 2);
                        Check(blue.B > blue.R + 70, "placeholder is still blue");
                    }
                    ClickTrayIcon(notification, MouseButtons.Right);
                    var panel = (TrayPanel)PrivateField(group, "Panel");
                    Check(panel != null && panel.Visible, "blue placeholder opens the app's management panel");
                    using (var preview = new Bitmap(panel.Width, panel.Height))
                    {
                        panel.DrawToBitmap(preview, new Rectangle(Point.Empty, preview.Size));
                        preview.Save(Path.Combine(Path.GetDirectoryName(exe), "tray-panel-preview.png"), System.Drawing.Imaging.ImageFormat.Png);
                    }
                    panel.RemoveButton.PerformClick();
                    Until(delegate { return Native.IsWindowVisible(target.Handle) && !tray.Any; }, "placeholder panel removes only the tray item and restores the window");
                    Check(form.Visible && !form.IsDisposed && panel.IsDisposed, "placeholder removal closes only its panel");
                }
            }
            finally { target.DestroyHandle(); }
            Console.WriteLine("PASS: iconless window uses crossed-window placeholder and restores normally");
        }

        private static void TestFilter(PinForm form, Form target)
        {
            var rows = (ListBox)Field(form, "list");
            var search = (TextBox)Field(form, "number");
            var extras = (Button)Field(form, "extras");
            Check((IntPtr)Field(form, "hook") == IntPtr.Zero, "no global Escape hook while picking");
            using (var overlay = new Overlay {Text = "演示 HUD", ShowInTaskbar=false, FormBorderStyle = FormBorderStyle.None})
            using (var tool = new Form { Text="演示工具窗", ShowInTaskbar=false, FormBorderStyle=FormBorderStyle.FixedToolWindow })
            using (var mini = new Form { Text="常规最小化" })
            using (var off = new Form { Text="在屏幕外", StartPosition=FormStartPosition.Manual, Location=new Point(-24000,-24000) })
            {
                overlay.Show(); tool.Show(); mini.Show(); mini.WindowState = FormWindowState.Minimized; off.Show();
                Pump(100);
                Invoke(form, "RefreshList");
                var entries = (List<WindowEntry>)Field(form, "entries");
                Check(entries.Exists(x=>x.Handle == overlay.Handle && x.Auxiliary) && entries.Exists(x=>x.Handle == tool.Handle && x.Auxiliary), "helper styles detected");
                Check(entries.Exists(x=>x.Handle == off.Handle && x.Auxiliary), "offscreen helper detected");
                Check(entries.Exists(x=>x.Handle == mini.Handle && !x.Auxiliary), "minimized ordinary window retained");
                int normal = entries.FindAll(x=>!x.Auxiliary).Count;
                Check(rows.Items.Count == normal && extras.Text == "显示隐藏窗口", "hidden by default");
                for (int i = 0; i < normal; i++) Check(((WindowEntry)rows.Items[i]).Number == i+1, "no numbering gaps");
                search.Text = "演示";
                Check(rows.Items.Count == 0 && !((Button)Field(form,"start")).Enabled, "hidden not searchable by default");
                extras.PerformClick();
                Check(rows.Items.Count == 2 && search.Text == "演示" && extras.Text == "收起隐藏窗口", "toggle shows helpers and retains query");
                int hiddenId = ((WindowEntry)rows.SelectedItem).Number;
                search.Text = hiddenId.ToString();
                Check(rows.Items.Count == 1 && hiddenId > normal, "helper number after ordinary windows");
                extras.PerformClick();
                Check(rows.Items.Count == 0, "numeric query cannot reach hidden rows");
                search.Clear();
                int regularId = entries.Find(x => x.Handle == target.Handle).Number;
                rows.SelectedIndex = regularId-1;
                extras.PerformClick(); extras.PerformClick();
                Check(((WindowEntry)rows.SelectedItem).Handle == target.Handle && ((WindowEntry)rows.SelectedItem).Number == regularId, "toggle preserves selection and index");
                Check(overlay.Visible && tool.Visible && mini.WindowState == FormWindowState.Minimized, "list filter never modifies external windows");
            }
            Invoke(form,"RefreshList");
            Console.WriteLine("PASS: nonactivating layered overlay, tool and offscreen helpers filtered; minimized app, numbering, query and selection preserved");
        }

        private static void TestMenus(string exe)
        {
            using (var target = new Form { Text = "测试菜单目标" })
            using (var picker = new PinForm(false))
            {
                target.Show(); picker.Show();
                var list = (ListBox)Field(picker, "list");
                Until(delegate { return list.Items.Count > 0; }, "menu fixture window listed");
                ((TextBox)Field(picker, "number")).Text = target.Text;
                Check(list.SelectedItem != null, "opened actions for a selected window");
                ((Button)Field(picker, "more")).PerformClick();
                var actions = (ContextMenuStrip)Field(picker, "actions");
                Until(delegate { return actions.Visible; }, "actual actions popup opens");
                Check(actions.Items[0].Bounds.Right < actions.ClientSize.Width, "menu width fits the full labels");
                Check(actions.Items.Count == 7 && !actions.Items[4].Enabled && actions.Items[6].Text == "退出",
                    "menu groups, unavailable restore and explicit exit");
                actions.Items[0].Select();
                actions.Update();
                using (var bmp = new Bitmap(actions.Width, actions.Height))
                {
                    actions.DrawToBitmap(bmp, new Rectangle(Point.Empty, bmp.Size));
                    bmp.Save(Path.Combine(Path.GetDirectoryName(exe), "menu-preview.png"), System.Drawing.Imaging.ImageFormat.Png);
                    if (!SystemInformation.HighContrast)
                    {
                        var first = actions.Items[0].Bounds;
                        int x = first.X + Ink.P(8), y = first.Y + first.Height/2;
                        Check(bmp.GetPixel(x,y).ToArgb() == Ink.Tint.ToArgb(), "rounded highlighted row painted with WindowPin tint: " + bmp.GetPixel(x,y) + "; selected=" + actions.Items[0].Selected + "; enabled=" + actions.Items[0].Enabled + "; bounds="+first);
                    }
                }
                actions.Close();
                Check(picker.Visible && !actions.Visible, "menu can dismiss without activating commands");
            }
            foreach (float scale in new float[] {1f, 1.25f, 1.5f, 1.75f, 2f})
            {
                Ink.Init(scale);
                int opens = 0, exits = 0;
                using (var trayMenu = TrayWindows.CreatePickerMenu(delegate { opens++; }, delegate { exits++; }))
                {
                    var open = (ToolStripMenuItem)trayMenu.Items[0];
                    var exit = (ToolStripMenuItem)trayMenu.Items[2];
                    Check(open.Height == Ink.P(38) && exit.Height == Ink.P(38), "DPI-scaled popup targets");
                    Check(TextRenderer.MeasureText(open.Text, open.Font).Width < open.Width - Ink.P(50), "tray menu label fits at DPI " + scale + ": " + TextRenderer.MeasureText(open.Text, open.Font).Width + "/" + open.Width);
                    open.PerformClick();
                    exit.PerformClick();
                    Check(opens == 1 && exits == 1, "styled tray menu preserves native item activation");
                }
            }
            Console.WriteLine("PASS: actual More menu, styled highlight, disabled restore, and tray menu layout/activation at five DPI scales");
        }

        private static void TestSwitch(string exe)
        {
            foreach (float scale in new float[] {1, 1.25f, 1.5f, 1.75f, 2})
            {
                Ink.Init(scale);
                using (var toggle = new FullSwitch { Bounds = Ink.R(0, 0, 286, 42) })
                using (var frame = new Bitmap(toggle.Width, 2 * toggle.Height))
                {
                    var paint = typeof(FullSwitch).GetMethod("OnPaint", BindingFlags.Instance | BindingFlags.NonPublic);
                    for (int step = 0; step < 10; ++step)
                    using (var bmp = new Bitmap(toggle.Width, toggle.Height))
                    using (var g = Graphics.FromImage(bmp))
                    {
                        toggle.Checked = step % 2 == 0;
                        g.Clear(Color.Black);
                        using (var args = new PaintEventArgs(g, toggle.ClientRectangle))
                            paint.Invoke(toggle, new object[]{args});
                        for (int x = Ink.P(92); x < Ink.P(238); x += 3)
                            for (int y = 1; y < toggle.Height - 1; y += 3)
                                Check(bmp.GetPixel(x, y).ToArgb() == Color.White.ToArgb(), "switch background on a black buffer at " + scale);
                        int ink = 0;
                        for (int x = 0; x < Ink.P(90); ++x)
                            for (int y = 1; y < toggle.Height - 1; ++y)
                                if (bmp.GetPixel(x, y).R < 128) ++ink;
                        Check(ink > 50 && ink < Ink.P(90) * toggle.Height / 2, "switch text visible");
                        Color active = toggle.Checked ? Ink.Blue : Color.FromArgb(146,158,178);
                        int sample = toggle.Width - Ink.P(toggle.Checked ? 35 : 9);
                        Check(bmp.GetPixel(sample, toggle.Height/2).ToArgb() == active.ToArgb(), "switch track color");
                        if (step < 2) using (var pg = Graphics.FromImage(frame)) pg.DrawImageUnscaled(bmp, 0, step * bmp.Height);
                    }
                    if (scale == 1.5f) frame.Save(Path.Combine(Path.GetDirectoryName(exe), "switch.png"), System.Drawing.Imaging.ImageFormat.Png);
                }
            }
            Console.WriteLine("PASS: 50 opaque switch paints on black buffers at 100%, 125%, 150%, 175% and 200%, both modes");
        }

        private static void ExerciseList(PinForm picker, Form a, Form b)
        {
            ListBox rows = (ListBox)Field(picker, "list");
            var entries = (List<WindowEntry>)Field(picker, "entries");
            entries.Clear();
            for (int i = 0; i < 24; i++)
            {
                IntPtr h = (i%2 == 0 ? a : b).Handle;
                uint pid;
                uint tid = Native.GetWindowThreadProcessId(h, out pid);
                entries.Add(new WindowEntry(h, i+1, "测试窗口 " + (i+1), "示例应用", tid, pid));
            }
            Invoke(picker, "Filter");
            rows.SelectedIndex = 1;
            Pump(80);
            var preview = (IntPtr)Field(picker, "thumbnail");
            int fullList = 0, fullForm = 0, painted = 0, outside = 0;
            InvalidateEventHandler countList = delegate(object sender, InvalidateEventArgs e) {
                if (e.InvalidRect.Height >= rows.ClientSize.Height) ++fullList;
            };
            InvalidateEventHandler countForm = delegate(object sender, InvalidateEventArgs e) {
                if (e.InvalidRect.Height >= picker.ClientSize.Height) ++fullForm;
            };
            DrawItemEventHandler countPaint = delegate(object sender, DrawItemEventArgs e) {
                painted++;
                if (e.Index > 1) outside++;
            };
            var styleFn = typeof(Control).GetMethod("GetStyle", BindingFlags.NonPublic | BindingFlags.Instance);
            bool buffered = (bool)styleFn.Invoke(rows,new object[]{ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint});
            var move = rows.GetType().GetMethod("OnMouseMove", BindingFlags.Instance | BindingFlags.NonPublic);
            var leave = rows.GetType().GetMethod("OnMouseLeave", BindingFlags.Instance | BindingFlags.NonPublic);
            Action<int> pointAt = delegate(int y) {
                move.Invoke(rows, new object[]{new MouseEventArgs(MouseButtons.None,0, Ink.P(122),y,0)});
                rows.Update();
            };
            int y0 = rows.ItemHeight/2, y1=y0+rows.ItemHeight;
            rows.Invalidated += countList;
            rows.DrawItem += countPaint;
            picker.Invalidated += countForm;
            for (int i=0; i<120; i++) pointAt(i%2 == 0 ? y0 : y1);
            rows.Invalidated -= countList;
            rows.DrawItem -= countPaint;
            Console.WriteLine("Hover 01 <-> 02: count=120, full-list invalidations={0}, rows rendered={1}, unrelated rows={2}, full-form invalidations={3}, buffered={4}",fullList,painted,outside,fullForm,buffered);
            Check(rows.SelectedIndex == 1 && (IntPtr)Field(picker,"thumbnail") == preview, "hover did not change the selection or rebuild the thumbnail");
            Check(buffered && fullList == 0 && fullForm == 0, "double buffering and small hover invalidations");
            Check(painted > 0 && painted <= 240 && outside == 0, "hover draws only the affected rows");
            Check(String.IsNullOrEmpty(((ToolTip)Field(picker,"tip")).GetToolTip(rows)), "no transient window-title tooltip during pointer motion");
            pointAt(y0);
            CheckRowColor(rows,0,Ink.Page,"hovered first row");
            CheckRowColor(rows,1,Ink.Tint,"selected second row");
            pointAt(y1);
            CheckRowColor(rows,0,Color.White,"cleared old hover");
            CheckRowColor(rows,1,Ink.Tint,"selected row stays highlighted");
            pointAt(y0);
            Point cursor = rows.PointToScreen(new Point(Ink.P(122),y0));
            IntPtr pos = new IntPtr((cursor.Y << 16) | (cursor.X & 0xffff));
            for (int i=0; i<40; i++)
            {
                int step = (i%2 == 0 ? -120 : 120);
                SendMessage(rows.Handle,0x20A,new IntPtr(step << 16),pos);
                rows.Update();
                Check(i%2==0 ? rows.TopIndex>0 : rows.TopIndex==0,"wheel scroll moved and returned: top=" + rows.TopIndex);
                if (i<4) CheckRowColor(rows,0,Ink.Page,"hover aligned after wheel scroll");
            }
            Check(rows.SelectedIndex==1 && (IntPtr)Field(picker,"thumbnail")==preview, "wheel did not change selection or rebuild thumbnail");
            leave.Invoke(rows, new object[]{EventArgs.Empty});
            rows.Update();
            CheckRowColor(rows,0,Color.White,"pointer leave clears hover");
            for (int i=0; i<40; i++) { rows.SelectedIndex=i%2; picker.Update(); rows.Update(); }
            for (int n=0; n<6; ++n)
            {
                int y = (n%2==0 ? y0 : y1);
                IntPtr clientPos = new IntPtr((y << 16) | Ink.P(122));
                SendMessage(rows.Handle, 0x201, new IntPtr(1), clientPos);
                SendMessage(rows.Handle, 0x202, IntPtr.Zero, clientPos);
                picker.Update(); rows.Update();
                Check(rows.SelectedIndex == n%2, "left click on row " + ((n%2)+1));
                CheckRowColor(rows,n%2,Ink.Tint,"click updated the active row");
            }
            Console.WriteLine("PASS: six alternating native clicks changed the selected row and its visible highlight");
            picker.Invalidated -= countForm;
            Check(fullForm==0, "selection and scroll avoid invalidating the whole form; got " + fullForm);
            CheckRowColor(rows,1,Ink.Tint,"selected highlight after fast switching");
            Console.WriteLine("PASS: 40 wheel movements, 40 selection changes, no full-form invalidations; hover, selection, tooltip and preview verified");
        }

        private static void CheckRowColor(ListBox list, int visibleRow, Color expected, string description)
        {
            using (var bitmap=new Bitmap(list.Width,list.Height))
            {
                list.DrawToBitmap(bitmap,new Rectangle(0,0,list.Width,list.Height));
                var actual=bitmap.GetPixel(Ink.P(8),visibleRow*list.ItemHeight+list.ItemHeight/2);
                Check(actual.ToArgb()==expected.ToArgb(), description + ": got " + actual + ", expected " + expected);
            }
        }

        private static void DoubleTap(PinForm local)
        {
            Check((IntPtr)Field(local, "hook") != IntPtr.Zero, "active session owns Esc hook");
            IntPtr key = Marshal.AllocHGlobal(4);
            try
            {
                Marshal.WriteInt32(key, 0x1B);
                Invoke(local, "OnKey", 0, new IntPtr(0x100), key);
                Invoke(local, "OnKey", 0, new IntPtr(0x100), key);
                Check(!(bool)Field(local, "returnRequested"), "held Esc did not request return");
                Invoke(local, "OnKey", 0, new IntPtr(0x101), key);
                Invoke(local, "OnKey", 0, new IntPtr(0x100), key);
                Check((bool)Field(local, "returnRequested"), "two Esc key-downs separated by a release requested return");
            }
            finally { Marshal.FreeHGlobal(key); }
            Pump(160);
            Console.WriteLine("after keys: alive={0}, visible={1}, state={2}, session={3}, bounds={4}, pending={5}",!local.IsDisposed,local.Visible,local.WindowState,Field(local,"session")!=null,local.Bounds,Field(local,"returnRequested"));
            Until(delegate { return Field(local, "session") == null && local.Visible && local.WindowState == FormWindowState.Normal; }, "Esc returned to picker");
            Check(!local.IsDisposed && !local.TopMost && (IntPtr)Field(local,"hook") == IntPtr.Zero, "idle form alive and unhooked");
            Check(!((Button)Field(local,"stop")).Visible && ((Button)Field(local,"extras")).Visible && !((Button)Field(local,"clear")).Visible, "picker controls reset");
        }

        private static void TestStates(Form a, Rectangle screen, Rectangle bounds)
        {
            WindowEntry target = Native.ListWindows(IntPtr.Zero).Find(x => x.Handle == a.Handle);
            foreach (FormWindowState initial in new [] {FormWindowState.Maximized, FormWindowState.Minimized, FormWindowState.Normal})
            {
                a.WindowState = initial;
                Pump(50);
                using (var session = new PinSession(target, true))
                {
                    Check(session.Apply(true), "pin from " + initial);
                    Pump(50);
                    Check(a.Bounds == screen, "full-screen from " + initial + ", got " + a.Bounds);
                    Check(Native.IsTopmost(a.Handle), "topmost from " + initial);
                }
                Pump(50);
                Check(a.WindowState == initial, "restored state: expected " + initial + ", got " + a.WindowState);
                Check(!Native.IsTopmost(a.Handle), "removed topmost from " + initial);
                a.WindowState = FormWindowState.Normal;
                Pump(50);
                Check(a.Bounds == bounds, "restored normal placement after " + initial + ", got " + a.Bounds + " expected " + bounds);
            }
            Console.WriteLine("PASS: normal, maximized and minimized windows restore state and normal geometry");
        }

        private static void DrawSky(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var sky = new LinearGradientBrush(new Rectangle(0,0,960,540),Color.FromArgb(9,17,50),Color.FromArgb(252,132,110),90))
            {
                sky.InterpolationColors = new ColorBlend { Positions=new float[]{0,.35f,.62f,.84f,1}, Colors=new Color[]{Color.FromArgb(5,12,42),Color.FromArgb(27,44,103),Color.FromArgb(88,104,203),Color.FromArgb(234,144,145),Color.FromArgb(251,167,132)} };
                g.FillRectangle(sky,0,0,960,540);
            }
            var rnd=new Random(42);
            for (int k=0;k<1600;k++)
            {
                float x=rnd.Next(960), y=rnd.Next(430);
                float r= (float)Math.Pow(rnd.NextDouble(),5)*3f+0.6f;
                using (var b = new SolidBrush(Color.FromArgb(rnd.Next(60,255),214,233,255))) g.FillEllipse(b,x,y,r,r);
            }
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(531,-120,500,500);
                using (var glow = new PathGradientBrush(path))
                {
                    glow.CenterColor=Color.FromArgb(85,187,213,247); glow.SurroundColors=new Color[]{Color.Transparent};
                    g.FillPath(glow,path);
                }
            }
            g.FillEllipse(Brushes.AliceBlue,713,78,105,105);
            using (var brush=new SolidBrush(Color.FromArgb(47,64,126))) g.FillEllipse(brush,692,59,111,111);
            using (var streak = new LinearGradientBrush(new Point(300,213),new Point(476,103),Color.FromArgb(230,237,250,255),Color.Transparent))
            using (var p = new Pen(streak,3)) g.DrawLine(p,300,213,476,103);
            for (int j=0;j<4;j++)
            {
                var ridge = new System.Collections.Generic.List<PointF>();
                for (int x=-4;x<=965;x+=4)
                {
                    double h = 343+53*j+Math.Sin(x*.009+j*1.4)*34+Math.Cos(.021*x+j*.5)*16+Math.Sin(x*.071+j*1.1)*5+rnd.Next(-4,4);
                    ridge.Add(new PointF(x,(float)h));
                }
                ridge.Add(new PointF(965,545)); ridge.Add(new PointF(-4,545));
                using (var b=new SolidBrush(new Color[]{Color.FromArgb(75,80,155),Color.FromArgb(41,49,110),Color.FromArgb(22,27,73),Color.FromArgb(8,14,45)}[j])) g.FillPolygon(b,ridge.ToArray());
            }
        }

        private static void Preview(PinForm picker, Form a, string exe)
        {
            var entries = (System.Collections.Generic.List<WindowEntry>)Field(picker, "entries");
            entries.Clear();
            string[] samples = {"产品演示.pptx - PowerPoint", "项目进度表.xlsx - Excel", "巡游星河  ·  纪录片", "设计参考 - Microsoft Edge", "演讲提纲.txt - 记事本", "屏幕录制 - OBS Studio"};
            string[] apps = {"POWERPNT", "EXCEL", "VLC", "msedge", "Notepad", "obs64"};
            for (int i = 0; i < samples.Length; i++)
            {
                uint pid;
                uint tid = Native.GetWindowThreadProcessId(a.Handle, out pid);
                entries.Add(new WindowEntry(a.Handle,i+1,samples[i],apps[i],tid,pid));
            }
            entries.Add(new WindowEntry(a.Handle, 7, "辅助悬浮层", "Overlay", 1, 1, true));
            entries.Add(new WindowEntry(a.Handle, 8, "屏幕取色工具", "Color Picker", 1, 1, true));
            var query = (TextBox)Field(picker,"number");
            var rows = (ListBox)Field(picker,"list");
            entries.Add(new WindowEntry(a.Handle,12,"第十二项","Example",1,1));
            query.Text = "12";
            Check(rows.Items.Count == 1 && ((WindowEntry)rows.SelectedItem).Number == 12, "selecting multi-digit number");
            entries.RemoveAt(entries.Count-1);
            query.Clear();
            Invoke(picker, "Filter");
            ((ListBox)Field(picker,"list")).SelectedIndex = 2;
            Pump(100);
            Console.WriteLine("DWM thumbnail registered on this desktop: " + ((IntPtr)Field(picker, "thumbnail") != IntPtr.Zero));
            using (var bitmap = new Bitmap(picker.Width, picker.Height))
            {
                picker.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
                bitmap.Save(Path.Combine(Path.GetDirectoryName(exe), "ui-test.png"), System.Drawing.Imaging.ImageFormat.Png);
                // WM_PRINT cannot render a DWM thumbnail: composite the isolated demo form in its assigned area.
                var origin = picker.PointToClient(picker.Bounds.Location);
                using (var result = bitmap.Clone(new Rectangle(-origin.X,-origin.Y,picker.ClientSize.Width,picker.ClientSize.Height),bitmap.PixelFormat))
                using (var image = new Bitmap(a.Width,a.Height))
                {
                    a.DrawToBitmap(image,new Rectangle(Point.Empty, image.Size));
                    var preview = Rectangle.Inflate(Ink.R(556,148,286,161),-Ink.P(6),-Ink.P(6));
                    double factor=Math.Min((double)preview.Width/image.Width,(double)preview.Height/image.Height);
                    int w=(int)(image.Width*factor),h=(int)(image.Height*factor);
                    using (var g = Graphics.FromImage(result))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(image, new Rectangle(preview.X+(preview.Width-w)/2,preview.Y+(preview.Height-h)/2,w,h));
                    }
                    result.Save(Path.Combine(Path.GetDirectoryName(exe), "preview.png"), System.Drawing.Imaging.ImageFormat.Png);
                }
            }
        }

        private static Info Spawn(string path, string desktop, string arguments = "")
        {
            string cmd = path;
            var start = new Startup { cb = (uint)Marshal.SizeOf(typeof(Startup)), desktop = @"winsta0\" + desktop };
            var cmdLine = new StringBuilder("\"" + path + "\"" + arguments);
            Info proc;
            if (!CreateProcess(cmd, cmdLine, IntPtr.Zero, IntPtr.Zero, false, 0x08000000, IntPtr.Zero, Path.GetDirectoryName(path), ref start, out proc))
                throw new Win32Exception(Marshal.GetLastWin32Error());
            CloseHandle(proc.thread);
            return proc;
        }

        private static void LaunchAgain(string path, string desktop)
        {
            var reopen = Spawn(path, desktop);
            try
            {
                Until(delegate { return WaitForSingleObject(reopen.process, 0) == 0; }, "second launch returned without leaving another copy", 7500);
                uint code;
                Check(GetExitCodeProcess(reopen.process, out code) && code == 0, "second launch sent open request");
            }
            finally
            {
                try
                {
                    if (WaitForSingleObject(reopen.process, 0) != 0)
                        using (var fixture = Process.GetProcessById((int)reopen.pid)) fixture.Kill();
                }
                finally { CloseHandle(reopen.process); }
            }
        }

        private static IntPtr Launch(string path, string desktop, out int childPid)
        {
            Info proc = Spawn(path, desktop);
            CloseHandle(proc.process);
            IntPtr picker = IntPtr.Zero;
            Until(delegate {
                picker = FindWindow(null, "窗口持续置顶");
                return picker != IntPtr.Zero;
            }, "launcher showed the window picker", 12000);
            uint pid;
            Native.GetWindowThreadProcessId(picker, out pid);
            Check(pid == proc.pid, "first launcher owns picker HWND");
            childPid = (int)pid;
            return picker;
        }

        private static void SelectByNumber(IntPtr picker, string title)
        {
            IntPtr list = IntPtr.Zero, edit = IntPtr.Zero, button = IntPtr.Zero;
            var subclasses = new System.Collections.Generic.List<string>();
            try { Until(delegate {
            subclasses.Clear();
            EnumChildWindows(picker, delegate(IntPtr h, IntPtr d) {
                var cls = new StringBuilder(260);
                GetClassName(h, cls, cls.Capacity);
                subclasses.Add(cls.ToString());
                if (cls.ToString().StartsWith("WindowsForms10.LISTBOX.")) list = h;
                else if (cls.ToString().StartsWith("WindowsForms10.EDIT.")) edit = h;
                else if (cls.ToString().StartsWith("WindowsForms10.BUTTON."))
                {
                    var caption = new StringBuilder(80);
                    SendText(h, 0x0D, new IntPtr(caption.Capacity), caption);
                    subclasses.Add(caption.ToString());
                    if (caption.ToString() == "全屏置顶") button = h;
                }
                return true;
            }, IntPtr.Zero);
            return list != IntPtr.Zero && edit != IntPtr.Zero && button != IntPtr.Zero;
            }, "picker controls available"); } catch { Console.WriteLine(String.Join(" | ", subclasses)); throw; }
            Until(delegate { return SendMessage(list, 0x18b, IntPtr.Zero, IntPtr.Zero).ToInt32() > 0; }, "numbered entries appeared");
            int count = SendMessage(list, 0x18b, IntPtr.Zero, IntPtr.Zero).ToInt32();
            int selectedNumber = 0;
            for (int i = 0; i < count; i++)
            {
                var item = new StringBuilder(2048);
                SendText(list, 0x189, new IntPtr(i), item);
                if (item.ToString() == (i + 1).ToString(CultureInfo.InvariantCulture) + ".  " + title) selectedNumber = i + 1;
            }
            Check(selectedNumber > 0, "numeric list included the target");
            SendText(edit, 0x0c, IntPtr.Zero, new StringBuilder(selectedNumber.ToString(CultureInfo.InvariantCulture)));
            Check(PostMessage(GetParent(button), 0x111, new IntPtr(GetDlgCtrlID(button) & 0xffff), button), "start button notified");
        }

        private static bool Before(IntPtr first, IntPtr second)
        {
            var entries = Native.ListWindows(IntPtr.Zero);
            int a = entries.FindIndex(x => x.Handle == first);
            int b = entries.FindIndex(x => x.Handle == second);
            return a >= 0 && b >= 0 && a < b;
        }
        private static void Check(bool condition, string description)
        {
            if (!condition) throw new InvalidOperationException(description);
        }
        private static void Pump(int ms)
        {
            Stopwatch clock = Stopwatch.StartNew();
            while (clock.ElapsedMilliseconds < ms) { Application.DoEvents(); Thread.Sleep(10); }
        }
        private static void Until(Func<bool> condition, string description, int ms = 4000)
        {
            var clock = Stopwatch.StartNew();
            while (!condition())
            {
                if (clock.ElapsedMilliseconds >= ms) throw new TimeoutException(description);
                Application.DoEvents();
                Thread.Sleep(12);
            }
        }
        private static object Field(PinForm f, string name)
        { return typeof(PinForm).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(f); }
        private static void Invoke(PinForm f, string name, params object[] args)
        { typeof(PinForm).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(f, args); }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct Startup
        {
            public uint cb;
            public string reserved, desktop, title;
            public uint x, y, w, h, columns, rows, fill, flags;
            public ushort show, cbReserved2;
            public IntPtr reserved2, input, output, error;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct Info { public IntPtr process, thread; public uint pid, tid; }
        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern IntPtr CreateDesktop(string desktop, string device, IntPtr mode, uint flags, uint access, IntPtr sa);
        [DllImport("user32.dll")] private static extern bool CloseDesktop(IntPtr desktop);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool CreateProcess(string image, StringBuilder command, IntPtr pa, IntPtr ta, bool inherit, uint flags, IntPtr env, string dir, ref Startup startup, out Info process);
        [DllImport("kernel32.dll")] private static extern uint WaitForSingleObject(IntPtr h, uint ms);
        [DllImport("kernel32.dll")] private static extern bool GetExitCodeProcess(IntPtr h, out uint code);
        [DllImport("kernel32.dll")] private static extern bool CloseHandle(IntPtr obj);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr FindWindow(string cls, string text);
        [DllImport("user32.dll")] private static extern bool EnumChildWindows(IntPtr h, Native.EnumProc callback, IntPtr data);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(IntPtr h, StringBuilder cls, int len);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern IntPtr SendMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll", EntryPoint = "SendMessageW", CharSet = CharSet.Unicode)] private static extern IntPtr SendText(IntPtr h, uint msg, IntPtr w, StringBuilder l);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern bool PostMessage(IntPtr h, uint msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll")] private static extern IntPtr GetParent(IntPtr h);
        [DllImport("user32.dll")] private static extern int GetDlgCtrlID(IntPtr h);
    }
}









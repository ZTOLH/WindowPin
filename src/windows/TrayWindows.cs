using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowPin
{
    // The picker stays open and provides a second recovery path if Explorer's tray is unavailable.
    internal sealed class TrayWindows : IDisposable
    {
        sealed class Saved
        {
            internal WindowEntry Entry;
            internal Native.Placement Placement;
            internal bool RestoreRequested, RestorePosted;
            internal bool VisibleAfterHide;
        }
        sealed class Group : IDisposable
        {
            internal NotifyIcon Icon;
            internal Icon AppIcon;
            internal WindowEntry Target;
            internal ContextMenuStrip Menu;
            public void Dispose()
            {
                if (Icon != null) Icon.Dispose();
                if (Menu != null) Menu.Dispose();
                if (AppIcon != null) AppIcon.Dispose();
            }
            internal readonly List<Saved> Windows = new List<Saved>();
        }
        readonly List<Group> groups = new List<Group>();
        readonly Timer timer = new Timer { Interval = 200 };
        readonly Icon placeholder;
        readonly Action changed, openPicker, exit;

        internal TrayWindows(Action changed, Action openPicker, Action exit)
        {
            using (Stream resource = typeof(TrayWindows).Assembly.GetManifestResourceStream("WindowPin.WindowHidden.ico"))
                placeholder = new Icon(resource, SystemInformation.SmallIconSize);
            this.changed = changed;
            this.openPicker = openPicker;
            this.exit = exit;
            timer.Tick += delegate { Prune(); };
        }
        internal bool Any { get { return groups.Exists(g => g.Windows.Count != 0); } }

        internal static ContextMenuStrip CreateMenu(Action openPicker, Action exit)
        {
            var menu = new WindowMenu(192);
            menu.Row("打开 WindowPin", "screen", delegate { openPicker(); });
            menu.Divider();
            menu.Row("退出", "exit", delegate { exit(); }, true);
            return menu;
        }

        internal int HideProcess(WindowEntry selected, IntPtr picker)
        {
            var pending = new List<Saved>();
            // Refresh before operating: the original picker snapshot could have gone stale.
            foreach (var entry in Native.ListWindows(picker))
            {
                if (entry.Pid != selected.Pid || entry.Auxiliary || !entry.StillExists() ||
                    !Native.IsWindowVisible(entry.Handle) || Native.IsHungAppWindow(entry.Handle) ||
                    groups.Exists(g => g.Windows.Exists(w => w.Entry.Handle == entry.Handle && w.Entry.StillExists()))) continue;
                var saved = new Saved { Entry = entry };
                saved.Placement.Length = Marshal.SizeOf(typeof(Native.Placement));
                if (Native.GetWindowPlacement(entry.Handle, ref saved.Placement)) pending.Add(saved);
            }
            if (!pending.Exists(w => w.Entry.Handle == selected.Handle)) return 0;
            var group = groups.Find(g => g.Target.Handle == selected.Handle && g.Target.StillExists());
            bool newGroup = group == null;
            if (newGroup)
            {
                group = new Group { Target = selected };
                string caption = selected.App;
                if (caption.Length > 44) caption = caption.Substring(0, 44);
                group.AppIcon = selected.StillExists() ? Native.CopyWindowIcon(selected.Handle) : null;
                group.Menu = CreateMenu(openPicker, exit);
                group.Icon = new NotifyIcon {
                    Icon = group.AppIcon ?? placeholder, Text = caption + " — 点击打开窗口", ContextMenuStrip = group.Menu
                };
                MouseEventHandler open = delegate(object sender, MouseEventArgs e) {
                    if (e.Button == MouseButtons.Left) OpenGroup(group);
                };
                group.Icon.MouseClick += open;
                group.Icon.MouseDoubleClick += open;
                group.Icon.Visible = true;
                groups.Add(group);
            }
            int count = 0;
            foreach (var saved in pending)
            {
                var entry = saved.Entry;
                if (!entry.StillExists() || !Native.IsWindowVisible(entry.Handle) ||
                    !Native.ShowWindowAsync(entry.Handle, 0)) continue;
                group.Windows.Add(saved);
                ++count;
            }
            if (newGroup && count == 0)
            {
                groups.Remove(group);
                group.Dispose();
            }
            Prune();
            if (groups.Count != 0) timer.Start();
            return count;
        }

        void OpenGroup(Group group)
        {
            if (group.Windows.Count != 0)
            {
                Restore(group);
                Prune();
                changed();
            }
            else if (group.Target.StillExists() && Native.IsWindowVisible(group.Target.Handle))
            {
                if (Native.IsIconic(group.Target.Handle)) Native.ShowWindowAsync(group.Target.Handle, 9); // SW_RESTORE
                Native.SetForegroundWindow(group.Target.Handle);
            }
        }

        void Restore(Group group)
        {
            foreach (var saved in group.Windows)
            {
                saved.RestoreRequested = true;
                if (!saved.Entry.StillExists()) continue;
                if (!Native.IsWindowVisible(saved.Entry.Handle)) saved.VisibleAfterHide = true;
                if (saved.VisibleAfterHide && !Native.IsWindowVisible(saved.Entry.Handle)) PostRestore(saved);
            }
        }

        static void PostRestore(Saved saved)
        {
            if (Native.IsHungAppWindow(saved.Entry.Handle)) return;
            var placement = saved.Placement;
            placement.Flags |= 4; // WPF_ASYNCWINDOWPLACEMENT.
            if (placement.Show == 1) placement.Show = 4; // SW_SHOWNOACTIVATE.
            if (Native.SetWindowPlacement(saved.Entry.Handle, ref placement)) saved.RestorePosted = true;
        }

        internal void RestoreAll()
        {
            foreach (var group in groups) Restore(group);
            Prune();
        }

        void Prune()
        {
            bool refresh = false;
            for (int i = groups.Count-1; i >= 0; --i)
            {
                var group = groups[i];
                int removed = group.Windows.RemoveAll(saved => {
                    if (!saved.Entry.StillExists()) return true;
                    bool visible = Native.IsWindowVisible(saved.Entry.Handle);
                    if (!visible && !saved.VisibleAfterHide)
                    {
                        saved.VisibleAfterHide = true;
                        refresh = true;
                    }
                    if (!visible && saved.RestoreRequested && !saved.RestorePosted) PostRestore(saved);
                    // Do not discard a queued hide before it is observed. The restore may
                    // have been queued immediately, so check for the saved display state.
                    if (!visible) return false;
                    if (saved.RestorePosted && saved.VisibleAfterHide)
                        return MatchesDisplayState(saved);
                    return !saved.RestorePosted && saved.VisibleAfterHide;
                });
                refresh |= removed > 0;
                // Leave the shortcut in Explorer after a restore; only a closed target becomes stale.
                if (group.Windows.Count != 0 || group.Target.StillExists()) continue;
                group.Dispose();
                groups.RemoveAt(i);
            }
            if (groups.Count == 0) timer.Stop();
            if (refresh) changed();
        }

        static bool MatchesDisplayState(Saved saved)
        {
            var h = saved.Entry.Handle;
            int show = saved.Placement.Show;
            return Native.IsZoomed(h) == (show == 3) && Native.IsIconic(h) == (show == 2 || show == 6 || show == 7);
        }

        public void Dispose()
        {
            RestoreAll();
            timer.Dispose();
            foreach (var group in groups) group.Dispose();
            groups.Clear();
            placeholder.Dispose();
        }
    }
}


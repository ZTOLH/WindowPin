using System;
using System.Collections.Generic;
using System.Drawing;
using System.Diagnostics;
using Microsoft.Win32.SafeHandles;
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
            internal TrayPanel Panel;
            internal bool RemoveRequested;
            internal readonly Stopwatch Opening = new Stopwatch();
            internal readonly SafeWaitHandle Lifetime;
            internal readonly IntPtr Picker;

            internal Group(WindowEntry selected, IntPtr picker)
            {
                Target = selected;
                Picker = picker;
                Lifetime = Native.WatchProcess(selected.Pid);
            }

            internal bool Exited { get { return !Lifetime.IsInvalid && !Native.ProcessRunning(Lifetime); } }

            internal bool Matches(WindowEntry entry)
            {
                if (entry.Pid != Target.Pid) return false;
                // A restricted process may not allow a lifetime handle. Never guess a replacement then.
                return Lifetime.IsInvalid ? Target.SameWindow(entry) && Target.StillExists() : !Exited;
            }

            public void Dispose()
            {
                if (Panel != null) Panel.Close();
                if (Icon != null) { Icon.Visible = false; Icon.Dispose(); }
                if (AppIcon != null) AppIcon.Dispose();
                Lifetime.Dispose();
            }
            internal readonly List<Saved> Windows = new List<Saved>();
        }
        readonly List<Group> groups = new List<Group>();
        readonly Timer timer = new Timer { Interval = 200 };
        readonly Icon placeholder;
        readonly Action changed;
        internal bool HasHiddenWindows { get; private set; }

        internal TrayWindows(Action changed)
        {
            using (Stream resource = typeof(TrayWindows).Assembly.GetManifestResourceStream("WindowPin.WindowHidden.ico"))
                placeholder = new Icon(resource, SystemInformation.SmallIconSize);
            this.changed = changed;
            timer.Tick += delegate { Prune(); };
        }
        internal bool Any { get { return groups.Exists(g => g.Windows.Count != 0); } }

        internal static ContextMenuStrip CreatePickerMenu(Action openPicker, Action exit)
        {
            var menu = new WindowMenu(192);
            menu.Row("打开 WindowPin", "screen", delegate { openPicker(); });
            menu.Divider();
            menu.Row("退出 WindowPin", "exit", delegate { exit(); }, true);
            return menu;
        }

        internal int HideProcess(WindowEntry selected, IntPtr picker)
        {
            var pending = new List<Saved>();
            // Refresh before operating: the original picker snapshot could have gone stale.
            foreach (var entry in Native.ListWindows(picker, selected.Pid))
            {
                if (entry.Auxiliary || !entry.StillExists() ||
                    !Native.IsWindowVisible(entry.Handle) || Native.IsHungAppWindow(entry.Handle) ||
                    groups.Exists(g => g.Windows.Exists(w => w.Entry.Handle == entry.Handle && w.Entry.StillExists()))) continue;
                var saved = new Saved { Entry = entry };
                saved.Placement.Length = Marshal.SizeOf(typeof(Native.Placement));
                if (Native.GetWindowPlacement(entry.Handle, ref saved.Placement)) pending.Add(saved);
            }
            if (!pending.Exists(w => w.Entry.SameWindow(selected))) return 0;
            var group = groups.Find(g => g.Matches(selected));
            bool newGroup = group == null;
            if (newGroup)
            {
                group = new Group(selected, picker);
                string caption = selected.App;
                if (caption.Length > 44) caption = caption.Substring(0, 44);
                group.AppIcon = selected.StillExists() ? Native.CopyWindowIcon(selected.Handle) : null;
                group.Icon = new NotifyIcon {
                    Icon = group.AppIcon ?? placeholder, Text = caption + " — 左键打开，右键管理"
                };
                group.Icon.MouseClick += delegate(object sender, MouseEventArgs e) {
                    if (e.Button == MouseButtons.Left) OpenGroup(group);
                    else if (e.Button == MouseButtons.Right) OpenPanel(group, Cursor.Position);
                };
                group.Icon.Visible = true;
                groups.Add(group);
            }
            if (group.RemoveRequested) return 0;
            int count = 0;
            foreach (var saved in pending)
            {
                var entry = saved.Entry;
                if (!entry.StillExists() || !Native.IsWindowVisible(entry.Handle) ||
                    !Native.ShowWindowAsync(entry.Handle, 0)) continue;
                group.Windows.Add(saved);
                ++count;
            }
            if (count != 0)
            {
                group.Opening.Reset();
                group.Target = selected;
            }
            else if (newGroup)
            {
                groups.Remove(group);
                group.Dispose();
            }
            Prune();
            return count;
        }

        void OpenPanel(Group group, Point anchor)
        {
            if (!groups.Contains(group)) return;
            if (group.Panel == null)
            {
                var panel = new TrayPanel(group.Target.App, group.Target.Caption, group.AppIcon ?? placeholder,
                    delegate { OpenGroup(group); }, delegate { RemoveGroup(group); });
                panel.FormClosed += delegate { if (group.Panel == panel) group.Panel = null; };
                group.Panel = panel;
            }
            group.Opening.Reset();
            Prune();
            if (group.Panel != null) group.Panel.ShowNear(anchor);
        }

        // A launcher or plug-in can destroy its HWND before the real window appears.
        // Resolve on demand; never copy old placement onto a replacement or launch a process.
        static WindowEntry ResolveTarget(Group group)
        {
            var target = group.Target;
            if (group.Exited) return null;
            if (target.StillExists() && Native.IsWindowVisible(target.Handle)) return target;
            if (group.Windows.Count != 0 || group.Lifetime.IsInvalid) return null;
            var candidates = Native.ListWindows(group.Picker, target.Pid);
            var next = candidates.Find(w => !w.Auxiliary && w.Caption == target.Caption) ??
                       candidates.Find(w => !w.Auxiliary);
            if (next == null || !next.StillExists() || group.Exited) return null;
            group.Target = next;
            return next;
        }

        void RemoveGroup(Group group)
        {
            if (!groups.Contains(group)) return;
            // Keep the icon until all tracked windows have been restored.
            group.RemoveRequested = true;
            group.Opening.Reset();
            Restore(group);
            Prune();
        }

        void OpenGroup(Group group)
        {
            if (!groups.Contains(group) || group.RemoveRequested) return;
            if (group.Panel != null) group.Panel.Close();
            group.Opening.Restart();
            Restore(group);
            Prune();
        }

        static void UpdateShortcut(Group group)
        {
            if (!group.Opening.IsRunning && group.Panel == null) return;
            var target = ResolveTarget(group);
            if (group.Panel != null)
                group.Panel.UpdateState(group.Windows.Count, group.RemoveRequested, group.Target, target != null, group.Exited);
            if (!group.Opening.IsRunning) return;
            // Allow a click during a short gap, but never steal focus on a much later launch.
            if (group.Opening.ElapsedMilliseconds >= 2000 || group.Exited) { group.Opening.Reset(); return; }
            if (target == null || group.Windows.Exists(w => w.Entry.SameWindow(target))) return;
            group.Opening.Reset();
            if (Native.IsHungAppWindow(target.Handle)) return;
            if (Native.IsIconic(target.Handle)) Native.ShowWindowAsync(target.Handle, 9); // SW_RESTORE
            Native.SetForegroundWindow(target.Handle);
        }

        void Restore(Group group)
        {
            if (group.Exited) return;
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
            bool refresh = false, hidden = false;
            for (int i = groups.Count-1; i >= 0; --i)
            {
                var group = groups[i];
                bool exited = group.Exited;
                int removed = group.Windows.RemoveAll(saved => {
                    if (exited || !saved.Entry.StillExists()) return true;
                    bool visible = Native.IsWindowVisible(saved.Entry.Handle);
                    if (!visible && !saved.VisibleAfterHide)
                    {
                        saved.VisibleAfterHide = true;
                        refresh = true;
                    }
                    if (!visible && saved.RestoreRequested && !saved.RestorePosted) PostRestore(saved);
                    // Do not discard a queued hide before it is observed. The restore may
                    // have been queued immediately, so check for the saved display state.
                    if (!visible) { hidden = true; return false; }
                    if (saved.RestorePosted && saved.VisibleAfterHide)
                        return MatchesDisplayState(saved);
                    return !saved.RestorePosted && saved.VisibleAfterHide;
                });
                refresh |= removed > 0;
                // The notification is a user-owned shortcut, not the lifetime of a particular HWND.
                if (!group.RemoveRequested || group.Windows.Count != 0)
                {
                    UpdateShortcut(group);
                    continue;
                }
                groups.RemoveAt(i);
                group.Dispose();
            }
            // Retained shortcuts alone do not need a background polling loop.
            timer.Enabled = groups.Exists(g => g.Windows.Count != 0 || g.Opening.IsRunning || g.Panel != null);
            bool activityChanged = HasHiddenWindows != hidden;
            HasHiddenWindows = hidden;
            if (refresh || activityChanged) changed();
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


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
            internal SafeWaitHandle Lifetime;
            internal readonly string RestartImage;
            internal Process Restarted;
            internal readonly Stopwatch LastRestart = new Stopwatch();
            internal readonly IntPtr Picker;
            internal bool OpenFailed;
            internal IntPtr ShowRequested;
            internal readonly List<WindowEntry> Guarded = new List<WindowEntry>();
            internal readonly Stopwatch Scan = new Stopwatch();

            internal void StopOpening()
            {
                Opening.Reset();
                ShowRequested = IntPtr.Zero;
            }

            internal Group(WindowEntry selected, IntPtr picker)
            {
                Target = selected;
                Picker = picker;
                Lifetime = Native.WatchLaunchableProcess(selected.Pid);
                if (!Lifetime.IsInvalid && Native.ProcessRunning(Lifetime) && selected.StillExists())
                    RestartImage = Native.ProcessImage(Lifetime);
                else if (Lifetime.IsInvalid)
                {
                    Lifetime.Dispose();
                    Lifetime = Native.WatchProcess(selected.Pid);
                }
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
                if (Restarted != null) Restarted.Dispose();
            }
            internal readonly List<Saved> Windows = new List<Saved>();
        }
        readonly List<Group> groups = new List<Group>();
        readonly Timer timer = new Timer { Interval = 200 };
        readonly Icon placeholder;
        readonly Action changed;
        readonly TrayCloseGuard closeGuard;
        readonly bool requireGuard;
        bool pruning, disposed;
        internal bool HasHiddenWindows { get; private set; }

        internal TrayWindows(Action changed, bool requireGuard = true)
        {
            this.requireGuard = requireGuard;
            using (Stream resource = typeof(TrayWindows).Assembly.GetManifestResourceStream("WindowPin.WindowHidden.ico"))
                placeholder = new Icon(resource, SystemInformation.SmallIconSize);
            this.changed = changed;
            if (requireGuard) closeGuard = new TrayCloseGuard(ParkFromClose);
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
            if (disposed) return 0;
            var group = groups.Find(g => g.Matches(selected));
            bool newGroup = group == null;
            var pending = new List<Saved>();
            // Refresh before operating: the original picker snapshot could have gone stale.
            foreach (var entry in Native.ListWindows(picker, selected.Pid))
            {
                if (entry.Auxiliary || !entry.StillExists() ||
                    !Native.IsWindowVisible(entry.Handle) ||
                    groups.Exists(g => g.Windows.Exists(w => w.Entry.Handle == entry.Handle && w.Entry.StillExists()))) continue;
                var saved = new Saved { Entry = entry };
                saved.Placement.Length = Marshal.SizeOf(typeof(Native.Placement));
                if (!Native.IsHungAppWindow(entry.Handle) && Native.GetWindowPlacement(entry.Handle, ref saved.Placement))
                    pending.Add(saved);
                else if (newGroup && requireGuard) return -1;
            }
            if (!pending.Exists(w => w.Entry.SameWindow(selected))) return 0;
            if (newGroup) group = new Group(selected, picker);
            if (group.RemoveRequested) return 0;
            if (newGroup && requireGuard && (group.Lifetime.IsInvalid || !InstallGuards(group, pending)))
            {
                ReleaseGuards(group);
                group.Dispose();
                return -1; // Do not hide windows if close interception could not be established.
            }
            if (newGroup)
            {
                string caption = selected.App;
                if (caption.Length > 36) caption = caption.Substring(0, 36);
                group.AppIcon = selected.StillExists() ? Native.CopyWindowIcon(selected.Handle) : null;
                group.Icon = new NotifyIcon {
                    Icon = group.AppIcon ?? placeholder, Text = caption + " — 左键恢复或重新启动，右键管理"
                };
                group.Icon.MouseClick += delegate(object sender, MouseEventArgs e) {
                    if (e.Button == MouseButtons.Left) OpenGroup(group);
                    else if (e.Button == MouseButtons.Right) OpenPanel(group, Cursor.Position);
                };
                group.Icon.Visible = true;
                groups.Add(group);
            }
            int count = 0;
            foreach (var saved in pending)
            {
                var entry = saved.Entry;
                if (!entry.StillExists() || !Native.IsWindowVisible(entry.Handle) ||
                    (requireGuard && !Guard(group, entry)) || !Native.ShowWindowAsync(entry.Handle, 0)) continue;
                group.Windows.Add(saved);
                ++count;
            }
            if (count != 0)
            {
                group.StopOpening();
                group.OpenFailed = false;
                group.Target = selected;
            }
            else if (newGroup)
            {
                groups.Remove(group);
                ReleaseGuards(group);
                group.Dispose();
            }
            Prune();
            return count;
        }

        void ParkFromClose(WindowEntry target)
        {
            var group = groups.Find(g => !g.RemoveRequested && g.Matches(target) &&
                g.Guarded.Exists(entry => entry.SameWindow(target)));
            if (group != null) HideProcess(target, group.Picker);
        }

        bool InstallGuards(Group group, List<Saved> windows)
        {
            foreach (var window in windows)
                if (window.Entry.StillExists() && !Guard(group, window.Entry)) return false;
            return group.Guarded.Exists(w => w.SameWindow(group.Target) && w.StillExists());
        }

        bool Guard(Group group, WindowEntry entry)
        {
            if (closeGuard == null) return false;
            if (group.Guarded.Exists(w => w.SameWindow(entry))) return true;
            if (!closeGuard.Add(entry)) return false;
            group.Guarded.Add(entry);
            return true;
        }

        void ReleaseGuards(Group group)
        {
            if (closeGuard == null) return;
            foreach (var entry in group.Guarded) closeGuard.Remove(entry);
            group.Guarded.Clear();
        }

        void SyncGuards(Group group)
        {
            if (closeGuard == null || !closeGuard.Available) return;
            if (group.RemoveRequested || group.Exited) { ReleaseGuards(group); return; }
            group.Guarded.RemoveAll(entry => {
                if (entry.StillExists()) return false;
                closeGuard.Remove(entry);
                return true;
            });
            if (group.Lifetime.IsInvalid || (group.Scan.IsRunning && group.Scan.ElapsedMilliseconds < 1000)) return;
            group.Scan.Restart();
            foreach (var window in Native.ListWindows(group.Picker, group.Target.Pid))
                if (!window.Auxiliary) Guard(group, window);
        }

        void OpenPanel(Group group, Point anchor)
        {
            if (disposed || group.RemoveRequested || !groups.Contains(group)) return;
            if (group.Panel == null)
            {
                var panel = new TrayPanel(group.Target.App, group.Target.Caption, group.AppIcon ?? placeholder,
                    delegate { OpenGroup(group); }, delegate { RemoveGroup(group); });
                panel.Disposed += delegate { if (group.Panel == panel) group.Panel = null; };
                group.Panel = panel;
            }
            Prune();
            var currentPanel = group.Panel;
            if (!disposed && currentPanel != null && !currentPanel.IsDisposed) currentPanel.ShowNear(anchor);
        }

        static WindowEntry FindWindow(Group group, uint pid)
        {
            var candidates = Native.ListWindows(group.Picker, pid);
            return candidates.Find(w => !w.Auxiliary && w.Caption == group.Target.Caption) ??
                   candidates.Find(w => !w.Auxiliary);
        }

        // Resolve a window only in the currently watched process.
        static WindowEntry ResolveTarget(Group group)
        {
            if (group.Exited) return null;
            var target = group.Target;
            bool exists = target.StillExists();
            if (exists && (Native.IsWindowVisible(target.Handle) || group.Windows.Count != 0)) return target;
            if (group.Windows.Count != 0) return null;
            if (!group.Lifetime.IsInvalid)
            {
                var next = FindWindow(group, target.Pid);
                if (next != null && (!exists || next.Caption == target.Caption) && next.StillExists() && !group.Exited)
                    return group.Target = next;
            }
            return exists && target.StillExists() ? target : null;
        }

        void RemoveGroup(Group group)
        {
            if (disposed || !groups.Contains(group)) return;
            // Keep the icon until all tracked windows have been restored.
            group.RemoveRequested = true;
            ReleaseGuards(group);
            group.StopOpening();
            Restore(group);
            Prune();
        }

        void OpenGroup(Group group)
        {
            if (disposed || !groups.Contains(group) || group.RemoveRequested) return;
            if (group.Exited)
            {
                // This is the only launch path, reached from a tray click or panel button.
                // A refresh, a right-click, and Restore All never start applications.
                if (group.Restarted != null)
                {
                    if (!group.Opening.IsRunning) group.Opening.Start();
                }
                else if (!group.LastRestart.IsRunning || group.LastRestart.ElapsedMilliseconds >= 2000)
                {
                    group.StopOpening();
                    group.LastRestart.Restart();
                    group.Restarted = TrayAppStart.Start(group.RestartImage);
                    group.OpenFailed = group.Restarted == null;
                    if (!group.OpenFailed) group.Opening.Start();
                }
                Prune();
                if (group.OpenFailed && group.Panel == null) OpenPanel(group, Cursor.Position);
                return;
            }
            if (group.Panel != null) group.Panel.Close();
            if (!group.Opening.IsRunning)
            {
                group.OpenFailed = false;
                group.Opening.Start();
            }
            Restore(group);
            Prune();
        }

        bool TryAdoptRestart(Group group)
        {
            var process = group.Restarted;
            if (process == null) return false;
            if (!process.HasExited)
            {
                uint pid = (uint)process.Id;
                var window = FindWindow(group, pid);
                if (window == null || !window.StillExists()) return false;
                var lifetime = Native.WatchProcess(pid);
                if (!lifetime.IsInvalid && Native.ProcessRunning(lifetime) && window.StillExists() && !process.HasExited)
                {
                    group.Lifetime.Dispose();
                    group.Lifetime = lifetime;
                    group.Target = window;
                    group.Scan.Reset();
                    group.OpenFailed = false;
                    // Do not steal focus if a very slow app appears long after the click.
                    if (group.Opening.IsRunning && group.LastRestart.ElapsedMilliseconds < 10000) group.Opening.Restart();
                    else group.StopOpening();
                    group.LastRestart.Reset();
                    group.Restarted = null;
                    process.Dispose();
                    return true;
                }
                lifetime.Dispose();
                if (!process.HasExited) return false;
            }
            group.Restarted = null;
            group.OpenFailed = true;
            group.StopOpening();
            process.Dispose();
            return false;
        }

        void UpdateShortcut(Group group)
        {
            if (!group.Opening.IsRunning && group.Panel == null) return;
            var target = ResolveTarget(group);
            if (group.Opening.IsRunning && group.Restarted == null) OpenTarget(group, target);
            var panel = group.Panel;
            if (!disposed && panel != null && !panel.IsDisposed)
            {
                panel.UpdateState(group.Windows.Count, group.RemoveRequested, group.Target, target != null,
                    group.Exited, group.Opening.IsRunning, group.OpenFailed,
                    group.Exited && TrayAppStart.CanStart(group.RestartImage), group.Restarted != null,
                    group.Restarted != null && group.LastRestart.ElapsedMilliseconds >= 10000,
                    target != null && group.Guarded.Exists(w => w.SameWindow(target)));
            }
        }

        void OpenTarget(Group group, WindowEntry target)
        {
            long elapsed = group.Opening.ElapsedMilliseconds;
            if (group.Exited || elapsed >= 2000)
            {
                group.OpenFailed = group.Windows.Count == 0;
                group.StopOpening();
                return;
            }
            if (target != null)
            {
                if (group.Windows.Exists(w => w.Entry.SameWindow(target)) || Native.IsHungAppWindow(target.Handle)) return;
                if (!Native.IsWindowVisible(target.Handle))
                {
                    // Some apps handle X themselves and hide the original window instead of closing it.
                    if (group.ShowRequested != target.Handle &&
                        Native.ShowWindowAsync(target.Handle, Native.IsIconic(target.Handle) ? 9 : 5)) // SW_RESTORE / SW_SHOW
                        group.ShowRequested = target.Handle;
                    return;
                }
                if (Native.IsIconic(target.Handle)) Native.ShowWindowAsync(target.Handle, 9); // SW_RESTORE
                Native.SetForegroundWindow(target.Handle);
                group.StopOpening();
                return;
            }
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
            if (disposed) return;
            foreach (var group in groups)
            {
                group.StopOpening();
                Restore(group);
            }
            Prune();
        }

        void Prune()
        {
            if (pruning || disposed) return;
            pruning = true;
            try { PruneCore(); }
            finally { pruning = false; }
        }

        void PruneCore()
        {
            bool refresh = false, hidden = false;
            var snapshot = groups.ToArray();
            for (int i = snapshot.Length-1; i >= 0; --i)
            {
                if (disposed) return;
                var group = snapshot[i];
                if (!groups.Contains(group)) continue;
                bool exited = group.Exited;
                SyncGuards(group);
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
                if (exited && !group.RemoveRequested && TryAdoptRestart(group))
                {
                    SyncGuards(group);
                    refresh = true;
                }
                // The notification is a user-owned shortcut, not the lifetime of a particular HWND.
                if (!group.RemoveRequested || group.Windows.Count != 0)
                {
                    UpdateShortcut(group);
                    continue;
                }
                groups.Remove(group);
                group.Dispose();
            }
            if (disposed) return;
            // Managed processes are checked for replacement or newly opened top-level windows.
            timer.Enabled = groups.Exists(g => g.Windows.Count != 0 || g.Opening.IsRunning || g.Panel != null ||
                g.RemoveRequested || g.Restarted != null || (closeGuard != null && closeGuard.Available && !g.Exited && !g.Lifetime.IsInvalid));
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
            if (disposed) return;
            disposed = true;
            timer.Dispose();
            foreach (var group in groups) Restore(group);
            foreach (var group in groups) { ReleaseGuards(group); group.Dispose(); }
            if (closeGuard != null) closeGuard.Dispose();
            groups.Clear();
            placeholder.Dispose();
        }
    }
}


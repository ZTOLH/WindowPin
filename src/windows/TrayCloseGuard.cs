using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowPin
{
    // A stable receiver independent of the taskbar picker HWND. Standard close
    // messages are handled only on selected windows, not on desktop-wide hooks.
    internal sealed class TrayCloseGuard : NativeWindow, IDisposable
    {
        const string Owner = "ZTOLH.WindowPin.CloseToTray.Owner.v2";
        const string Attached = "ZTOLH.WindowPin.CloseToTray.Attached.v2";
        static readonly uint controlMessage = Native.RegisterWindowMessage("ZTOLH.WindowPin.CloseToTray.Control.v2");
        const string Receiver = "ZTOLH.WindowPin.CloseToTray.Receiver.v2";
        static readonly uint parkMessage = Native.RegisterWindowMessage("ZTOLH.WindowPin.CloseToTray.Park.v2");
        readonly Action<WindowEntry> park;
        readonly Dictionary<IntPtr, WindowEntry> windows = new Dictionary<IntPtr, WindowEntry>();
        readonly Dictionary<uint, HookSet> threads = new Dictionary<uint, HookSet>();
        readonly Installer install;
        static readonly Installer installSidecar = LoadInstaller();

        sealed class HookSet
        {
            internal IntPtr Bootstrap;
            internal int Count;
            internal void Uninstall()
            {
                if (Bootstrap != IntPtr.Zero) Native.UnhookWindowsHookEx(Bootstrap);
            }
        }

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        delegate IntPtr Installer(uint thread);
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern IntPtr LoadLibraryEx(string filename, IntPtr file, uint flags);
        [DllImport("kernel32.dll", ExactSpelling = true)]
        static extern IntPtr GetProcAddress(IntPtr module, string name);
        [DllImport("kernel32.dll")] static extern bool FreeLibrary(IntPtr module);
        [DllImport("user32.dll", EntryPoint = "GetPropW", CharSet = CharSet.Unicode)]
        static extern IntPtr GetProp(IntPtr hwnd, string name);
        [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")]
        static extern IntPtr SendControl(IntPtr hwnd, uint msg, IntPtr owner, IntPtr action, uint flags, uint ms, out IntPtr result);
        [DllImport("kernel32.dll")] static extern IntPtr GetCurrentProcess();
        [DllImport("kernel32.dll")] static extern uint GetCurrentProcessId();
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool IsWow64Process(Microsoft.Win32.SafeHandles.SafeWaitHandle process, out bool wow);
        [DllImport("kernel32.dll", EntryPoint = "IsWow64Process")]
        static extern bool IsCurrentProcessWow64(IntPtr process, out bool wow);

        internal TrayCloseGuard(Action<WindowEntry> park)
        {
            this.park = park;
            if (parkMessage == 0 || controlMessage == 0 || installSidecar == null) return;
            CreateHandle(new CreateParams());
            if (Native.SetProp(Handle, Receiver, new IntPtr(1))) install = installSidecar;
        }

        static Installer LoadInstaller()
        {
            string name = IntPtr.Size == 8 ? "WindowPin-Close-x64.dll" : "WindowPin-Close-x86.dll";
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, name);
            // Keep the local export loaded while this controller process can install hooks.
            IntPtr module = LoadLibraryEx(path, IntPtr.Zero, 0x800);
            if (module == IntPtr.Zero) return null;
            var proc = GetProcAddress(module, "InstallCloseToTrayV2");
            if (proc != IntPtr.Zero) return (Installer)Marshal.GetDelegateForFunctionPointer(proc, typeof(Installer));
            FreeLibrary(module);
            return null;
        }

        bool Configure(WindowEntry entry, bool attach)
        {
            IntPtr ignored;
            return !Native.IsHungAppWindow(entry.Handle) &&
                SendControl(entry.Handle, controlMessage, Handle, attach ? new IntPtr(1) : IntPtr.Zero,
                    0x23, 120, out ignored) != IntPtr.Zero; // BLOCK | ABORTIFHUNG | ERRORONEXIT
        }

        internal bool Available { get { return install != null && Handle != IntPtr.Zero; } }

        internal bool Add(WindowEntry entry)
        {
            if (!Available || entry.Pid == GetCurrentProcessId() || !entry.StillExists()) return false;
            WindowEntry existing;
            if (windows.TryGetValue(entry.Handle, out existing))
            {
                if (existing.SameWindow(entry)) return true;
                Remove(existing);
            }
            HookSet hooks;
            if (!threads.TryGetValue(entry.ThreadId, out hooks))
            {
                using (var process = Native.WatchLaunchableProcess(entry.Pid))
                {
                    bool localWow, remoteWow;
                    if (process.IsInvalid || !IsCurrentProcessWow64(GetCurrentProcess(), out localWow) ||
                        !IsWow64Process(process, out remoteWow) || localWow != remoteWow || !entry.StillExists()) return false;
                }
                hooks = new HookSet { Bootstrap = install(entry.ThreadId) };
                if (hooks.Bootstrap == IntPtr.Zero) return false;
                threads.Add(entry.ThreadId, hooks);
            }
            if (!entry.StillExists() || !Native.SetProp(entry.Handle, Owner, Handle) ||
                !Configure(entry, true) || GetProp(entry.Handle, Attached) != Handle || !entry.StillExists())
            {
                if (entry.StillExists() && GetProp(entry.Handle, Owner) == Handle)
                {
                    Native.RemoveProp(entry.Handle, Owner);
                    if (GetProp(entry.Handle, Attached) == Handle) Configure(entry, false);
                }
                if (hooks.Count == 0) { hooks.Uninstall(); threads.Remove(entry.ThreadId); }
                return false;
            }
            hooks.Count++;
            windows.Add(entry.Handle, entry);
            return true;
        }

        internal void Remove(WindowEntry entry)
        {
            WindowEntry existing;
            if (!windows.TryGetValue(entry.Handle, out existing) || !existing.SameWindow(entry)) return;
            if (entry.StillExists())
            {
                Native.RemoveProp(entry.Handle, Owner);
                Configure(entry, false);
            }
            windows.Remove(entry.Handle);
            var hooks = threads[entry.ThreadId];
            if (--hooks.Count != 0) return;
            hooks.Uninstall();
            threads.Remove(entry.ThreadId);
        }

        protected override void WndProc(ref Message m)
        {
            WindowEntry entry;
            if ((uint)m.Msg == parkMessage && windows.TryGetValue(m.WParam, out entry) && entry.StillExists())
                park(entry);
            else base.WndProc(ref m);
        }

        public void Dispose()
        {
            foreach (var entry in new List<WindowEntry>(windows.Values)) Remove(entry);
            if (Handle != IntPtr.Zero) { Native.RemoveProp(Handle, Receiver); DestroyHandle(); }

        }
    }
}

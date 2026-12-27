using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("WindowPin · 窗口置顶")]
[assembly: AssemblyDescription("窗口持续置顶与无边框全屏")]
[assembly: AssemblyProduct("WindowPin")]
[assembly: AssemblyCompany("ZTOLH")]
[assembly: AssemblyVersion("2.1.0.0")]
[assembly: AssemblyFileVersion("2.1.0.21")]
[assembly: AssemblyInformationalVersion("2.1.0")]

namespace WindowPin
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            try { Run(); }
            catch (Exception ex)
            {
#if ISOLATED_TEST
                System.IO.File.AppendAllText(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "isolated-errors.log"), ex.ToString() + Environment.NewLine);
#else
                string log = SaveError(ex);
                MessageBox.Show(ex.GetBaseException().Message + (log == null ? "" : "\n\n错误记录已保存到：\n" + log),
                    "WindowPin", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
                Environment.ExitCode = 1;
            }
        }

        static string SaveError(Exception error)
        {
            try
            {
                string root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                if (string.IsNullOrEmpty(root)) return null;
                string folder = System.IO.Path.Combine(root, "WindowPin");
                System.IO.Directory.CreateDirectory(folder);
                string path = System.IO.Path.Combine(folder, "last-error.log");
                System.IO.File.WriteAllText(path, DateTimeOffset.Now.ToString("o") + "\n" + error + "\n");
                return path;
            }
            catch (System.IO.IOException) { return null; }
            catch (UnauthorizedAccessException) { return null; }
        }

#if ISOLATED_TEST
        const string InstanceName = "WindowPin.Codex.IsolatedTest.743390AA";
#else
        const string InstanceName = "WindowPin.Codex.743390AA";
#endif
        internal static string PickerMarker { get { return InstanceName + ".Picker"; } }
        internal static readonly uint OpenPickerMessage = Native.RegisterWindowMessage(InstanceName + ".Open");

        static void Run()
        {
            Native.UsePhysicalPixels();
            if (Native.TryOpenPicker(PickerMarker, OpenPickerMessage)) return;
            bool first;
            using (var instance = new Mutex(true, @"Local\" + InstanceName, out first))
            {
                if (!first)
                {
                    // A rapid second click can arrive before the original form has an HWND.
                    var retry = Stopwatch.StartNew();
                    while (retry.ElapsedMilliseconds < 1500)
                    {
                        if (Native.TryOpenPicker(PickerMarker, OpenPickerMessage)) return;
                        Thread.Sleep(50);
                    }
                    MessageBox.Show("未能唤醒正在运行的 WindowPin。请尝试从通知区域打开或退出它，再双击桌面快捷方式。", "窗口持续置顶");
                    return;
                }
                try
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                    using (var form = new PinForm()) Application.Run(form);
                }
                finally { instance.ReleaseMutex(); }
            }
        }
    }


    internal sealed class DoubleEsc
    {
        private bool held;
        private bool primed;
        private long firstPress;

        internal bool Note(bool down, long now)
        {
            if (!down) { held = false; return false; }
            if (held) return false;
            held = true;
            if (primed && now - firstPress <= 600)
            {
                primed = false;
                return true;
            }
            primed = true;
            firstPress = now;
            return false;
        }
    }
}

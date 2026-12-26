using System;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("WindowPin · 窗口置顶")]
[assembly: AssemblyDescription("窗口持续置顶与无边框全屏")]
[assembly: AssemblyProduct("WindowPin")]
[assembly: AssemblyCompany("ZTOLH")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.1.0.6")]
[assembly: AssemblyInformationalVersion("2.1.0-preview.6")]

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
                MessageBox.Show(ex.GetBaseException().Message, "WindowPin", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
                Environment.ExitCode = 1;
            }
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
                    for (int i = 0; i < 20; i++)
                    {
                        if (Native.TryOpenPicker(PickerMarker, OpenPickerMessage)) return;
                        Thread.Sleep(50);
                    }
                    MessageBox.Show("WindowPin 已在运行。可以通过通知区域打开已有窗口；若正在运行旧版，请先退出旧版。", "窗口持续置顶");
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

using System;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("WindowPin · 窗口置顶")]
[assembly: AssemblyDescription("窗口持续置顶与无边框全屏")]
[assembly: AssemblyProduct("WindowPin")]
[assembly: AssemblyCompany("ZTOLH")]
[assembly: AssemblyVersion("2.0.0.0")]
[assembly: AssemblyFileVersion("2.0.0.2")]
[assembly: AssemblyInformationalVersion("2.0.0-rc.2")]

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
                MessageBox.Show(ex.GetBaseException().Message, "WindowPin", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.ExitCode = 1;
            }
        }

        static void Run()
        {
            Native.UsePhysicalPixels();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            bool first;
            using (var instance = new Mutex(true, @"Local\WindowPin.Codex.743390AA", out first))
            {
                if (!first)
                {
                    MessageBox.Show("持续置顶工具已在运行，请先退出已有窗口。", "窗口持续置顶");
                    return;
                }
                try
                {
                    using (var form = new PinForm())
                        Application.Run(form);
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

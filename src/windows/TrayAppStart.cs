using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;

namespace WindowPin
{
    internal static class TrayAppStart
    {
        internal static bool CanStart(string image)
        {
            return !string.IsNullOrEmpty(image) && image.Length > 3 && image[1] == ':' && image[2] == '\\' &&
                string.Equals(Path.GetExtension(image), ".exe", StringComparison.OrdinalIgnoreCase) && File.Exists(image);
        }

        internal static Process Start(string image)
        {
            if (!CanStart(image)) return null;
            // Only the image captured from the registered process. Do not replay arguments,
            // resolve a shortcut, invoke a shell, request elevation or launch a different app.
            try
            {
                return Process.Start(new ProcessStartInfo(image) {
                    UseShellExecute = false, WorkingDirectory = Path.GetDirectoryName(image)
                });
            }
            catch (Win32Exception) { return null; }
            catch (InvalidOperationException) { return null; }
        }
    }
}

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowPin
{
    // A session owns exactly one HWND and rolls back even a partially applied change.
    internal sealed class PinSession : IDisposable
    {
        internal readonly WindowEntry Target;
        internal readonly bool Full;
        readonly bool topmost, restorePlacement;
        readonly int style, extended;
        Native.Placement original;
        bool changed;
        IntPtr H { get { return Target.Handle; } }

        internal PinSession(WindowEntry target, bool full)
        {
            Target = target;
            Full = full;
            topmost = Native.IsTopmost(H);
            restorePlacement = full || Native.IsIconic(H);
            style = Native.GetWindowLong(H, Native.Style);
            extended = Native.GetWindowLong(H, Native.ExStyle);
            original.Length = Marshal.SizeOf(typeof(Native.Placement));
            if (!Native.GetWindowPlacement(H, ref original) || Native.IsHungAppWindow(H))
                throw new InvalidOperationException("该窗口暂时没有响应，请稍后重试。");
        }

        internal bool Apply(bool first)
        {
            if (!Target.StillExists()) return false;
            if (!Native.IsWindowVisible(H)) return !first;
            if (!first && (Native.IsIconic(H) || Native.IsHungAppWindow(H))) return true;
            changed = true;
            if (Native.IsIconic(H) || (Full && Native.IsZoomed(H)))
            {
                var normal = original;
                normal.Flags = 0;
                normal.Show = 4; // SW_SHOWNOACTIVATE, normal rather than maximized
                if (!Native.SetWindowPlacement(H, ref normal)) return false;
            }
            if (Full)
            {
                bool decorations = (Native.GetWindowLong(H, Native.Style) & Native.Frame) != 0 ||
                                   (Native.GetWindowLong(H, Native.ExStyle) & Native.Edges) != 0;
                // Bounds includes the taskbar, unlike WorkingArea. Never span other displays.
                Rectangle screen = Screen.FromHandle(H).Bounds;
                Native.Rect current;
                if (first || decorations || !Native.GetWindowRect(H, out current) || current.Bounds != screen)
                {
                    if (!Native.SetFrameBits(H, Native.Style, Native.Frame, 0) ||
                        !Native.SetFrameBits(H, Native.ExStyle, Native.Edges, 0)) return false;
                    uint flags = Native.NoActivate | Native.FrameChanged;
                    if (!first) flags |= Native.Async;
                    return Native.SetWindowPos(H, new IntPtr(-1), screen.X, screen.Y, screen.Width, screen.Height, flags);
                }
            }
            return Native.SetPinned(H, true);
        }

        public void Dispose()
        {
            if (!changed || !Target.StillExists()) return;
            changed = false;
            if (Full)
            {
                Native.SetFrameBits(H, Native.Style, Native.Frame, style);
                Native.SetFrameBits(H, Native.ExStyle, Native.Edges, extended);
            }
            if (restorePlacement)
            {
                var saved = original;
                if (saved.Show == 1) saved.Show = 4;
                Native.SetWindowPlacement(H, ref saved);
            }
            uint flags = Native.NoActivate | Native.KeepBounds | (Full ? Native.FrameChanged : 0);
            Native.SetWindowPos(H, new IntPtr(topmost ? -1 : -2), 0, 0, 0, 0, flags | Native.Async);
        }
    }
}

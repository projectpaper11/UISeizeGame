using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal static class Desktop
{
    [DllImport("user32", CharSet=CharSet.Unicode)] static extern IntPtr FindWindow(string cls, string title);
    [DllImport("user32", CharSet=CharSet.Unicode)] static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, string cls, string title);
    [DllImport("user32")] static extern IntPtr SendMessageTimeout(IntPtr hwnd, uint msg, IntPtr w, IntPtr l, uint flags, uint timeout, out IntPtr result);
    delegate bool EnumProc(IntPtr hwnd, IntPtr param);
    [DllImport("user32")] static extern bool EnumWindows(EnumProc callback, IntPtr param);
    [DllImport("user32")] internal static extern bool IsWindow(IntPtr hwnd);
    [DllImport("user32")] internal static extern bool ScreenToClient(IntPtr hwnd, ref Point pt);
    [DllImport("user32")] internal static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y, int width, int height, uint flags);
    [DllImport("user32")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr mode);

    public static IntPtr Host(out IntPtr after)
    {
        after = IntPtr.Zero;
        IntPtr progman = FindWindow("Progman", null), result;
        if (progman == IntPtr.Zero) return IntPtr.Zero;
        SendMessageTimeout(progman, 0x052C, new IntPtr(13), IntPtr.Zero, 2, 1000, out result);
        SendMessageTimeout(progman, 0x052C, new IntPtr(13), new IntPtr(1), 2, 1000, out result);
        // Raised desktop: insert between the icon view and the wallpaper child.
        IntPtr icons = FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
        if (icons != IntPtr.Zero && FindWindowEx(progman, IntPtr.Zero, "WorkerW", null) != IntPtr.Zero)
        {
            after = icons;
            return progman;
        }
        IntPtr host = IntPtr.Zero;
        EnumWindows(delegate(IntPtr hwnd, IntPtr unused) {
            if (FindWindowEx(hwnd, IntPtr.Zero, "SHELLDLL_DefView", null) != IntPtr.Zero)
                host = FindWindowEx(IntPtr.Zero, hwnd, "WorkerW", null);
            return host == IntPtr.Zero;
        }, IntPtr.Zero);
        return host;
    }
}

internal sealed class Surface : Control
{
    readonly IntPtr host;
    readonly double[] heights;
    public Surface(IntPtr host, double[] heights)
    {
        this.host = host;
        this.heights = heights;
        BackColor = Color.Black;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
    }
    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            cp.Parent = host;
            cp.Style = 0x50000000; // WS_CHILD | WS_VISIBLE
            cp.ExStyle |= 0x08000020; // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT
            return cp;
        }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        int span = (int)(Width * 0.56), left = (Width - span)/2, bottom = (int)(Height * 0.81);
        e.Graphics.DrawLine(Pens.White, left, bottom, left + span - 1, bottom);
        for (int i = 0; i < heights.Length; i++)
        {
            int x = left + i * span / heights.Length;
            int width = Math.Max(1, span / heights.Length * 2 / 3);
            int height = (int)(heights[i] * Height * 0.21);
            if (height > 0) e.Graphics.FillRectangle(Brushes.White, x, bottom-height, width, height);
        }
    }
    protected override void WndProc(ref Message m)
    {
        if (m.Msg == 0x84) { m.Result = new IntPtr(-1); return; }
        base.WndProc(ref m);
    }
}

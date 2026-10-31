using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

internal static class Audio
{
    internal delegate void Samples(IntPtr data, uint frames);
    [DllImport("SpotifyCapture.dll")] internal static extern uint SpotifyRoot();
    [DllImport("SpotifyCapture.dll")] internal static extern int Capture(uint pid, IntPtr stop, Samples samples);
}

internal sealed class Wallpaper : ApplicationContext
{
    readonly Spectrum spectrum = new Spectrum();
    readonly double[] heights = new double[Spectrum.Bands];
    readonly ManualResetEvent stop = new ManualResetEvent(false);
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly NotifyIcon icon;
    readonly Thread listener;
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    Surface surface;
    IntPtr host, after;
    Rectangle bounds;
    long last, nextAttach;
    volatile string status = "Spotify 대기 중";

    public Wallpaper()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("종료", null, delegate { ExitThread(); });
        icon = new NotifyIcon { Icon = SystemIcons.Application, Text = "Spotify 배경화면", ContextMenuStrip = menu, Visible = true };
        listener = new Thread(Listen) { IsBackground = true };
        listener.Start();
        timer.Interval = 25;
        timer.Tick += Tick;
        timer.Start();
    }
    void Listen()
    {
        while (!stop.WaitOne(0))
        {
            uint pid = Audio.SpotifyRoot();
            status = pid == 0 ? "Spotify 대기 중" : "Spotify 연결 중";
            if (pid != 0)
            {
                int hr = Audio.Capture(pid, stop.SafeWaitHandle.DangerousGetHandle(), delegate(IntPtr data, uint frames) {
                    spectrum.Push(data, frames);
                    status = "Spotify 연결됨";
                });
                if (hr < 0) status = "오디오 재연결 중 (" + hr.ToString("X8") + ")";
            }
            stop.WaitOne(1500);
        }
    }
    void Tick(object sender, EventArgs e)
    {
        long now = clock.ElapsedMilliseconds;
        if (surface != null && (!Desktop.IsWindow(host) || !surface.IsHandleCreated))
        {
            surface.Dispose();
            surface = null;
        }
        if (surface == null && now >= nextAttach)
        {
            nextAttach = now + 2000;
            host = Desktop.Host(out after);
            if (host != IntPtr.Zero)
            {
                surface = new Surface(host, heights);
                bounds = Rectangle.Empty;
            }
        }
        string label = "Spotify 배경화면 · " + (surface == null ? "바탕화면 연결 대기 중" : status);
        if (icon.Text != label) icon.Text = label;
        if (surface != null)
        {
            Rectangle screen = Screen.PrimaryScreen.Bounds;
            Point location = screen.Location;
            Desktop.ScreenToClient(host, ref location);
            Rectangle target = new Rectangle(location, screen.Size);
            if (target != bounds && Desktop.SetWindowPos(surface.Handle, after, target.X, target.Y, target.Width, target.Height, 0x50))
                bounds = target;
            spectrum.Update(heights, (now-last)/1000.0);
            surface.Invalidate();
        }
        last = now;
    }
    protected override void ExitThreadCore()
    {
        timer.Stop();
        stop.Set();
        listener.Join();
        stop.Dispose();
        timer.Dispose();
        if (surface != null) surface.Dispose();
        icon.Visible = false;
        icon.ContextMenuStrip.Dispose();
        icon.Dispose();
        base.ExitThreadCore();
    }
}

internal static class Program
{
    [STAThread] static void Main()
    {
        bool first;
        using (var single = new Mutex(true, @"Local\SpotifySpectrumWallpaper", out first))
        {
            if (!first) return;
            Desktop.SetProcessDpiAwarenessContext(new IntPtr(-4));
            Application.EnableVisualStyles();
            Application.Run(new Wallpaper());
        }
    }
}

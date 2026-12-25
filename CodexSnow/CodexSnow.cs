using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

internal sealed class Snow : Form
{
    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }
    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint { public int X, Y; }

    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr window, out int processId);
    [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr window, out Rect rect);
    [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr window, ref NativePoint point);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr window);
    [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();

    private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    private readonly Stopwatch elapsed = new Stopwatch();
    private readonly NotifyIcon tray = new NotifyIcon();
    private readonly ToolStripMenuItem toggle = new ToolStripMenuItem("启用飘雪");
    private readonly double[] xSeed = new double[32], ySeed = new double[32], speed = new double[32];
    private readonly SolidBrush[] shades = {
        new SolidBrush(Color.FromArgb(168, 190, 207)), new SolidBrush(Color.FromArgb(204, 222, 233)),
        new SolidBrush(Color.FromArgb(238, 246, 251))
    };
    private IntPtr previousWindow;
    private bool isCodex;
    private const string Settings = @"HKEY_CURRENT_USER\Software\CodexSnow";

    protected override bool ShowWithoutActivation { get { return true; } }
    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams p = base.CreateParams;
            // Layered, click-through, hidden from Alt+Tab, and never takes focus.
            p.ExStyle |= 0x80000 | 0x20 | 0x80 | 0x08000000;
            return p;
        }
    }

    private Snow()
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = TransparencyKey = Color.Magenta;
        Random random = new Random();
        for (int i = 0; i < speed.Length; ++i)
        {
            xSeed[i] = random.NextDouble();
            ySeed[i] = random.NextDouble();
            speed[i] = 18 + 22 * random.NextDouble();
        }
        var menu = new ContextMenuStrip();
        toggle.CheckOnClick = true;
        toggle.Checked = Convert.ToInt32(Registry.GetValue(Settings, "Enabled", 1) ?? 1) != 0;
        toggle.CheckedChanged += delegate {
            Registry.SetValue(Settings, "Enabled", toggle.Checked ? 1 : 0);
            ApplySetting();
        };
        menu.Items.Add(toggle);
        menu.Items.Add("退出", null, delegate { Application.ExitThread(); });
        tray.Icon = SystemIcons.Application;
        tray.Text = "Codex 飘雪";
        tray.ContextMenuStrip = menu;
        tray.DoubleClick += delegate { toggle.Checked = !toggle.Checked; };
        tray.Visible = true;
        timer.Tick += delegate { RefreshTarget(); };
        ApplySetting();
    }

    private void ApplySetting()
    {
        timer.Stop();
        if (toggle.Checked) { RefreshTarget(); timer.Start(); }
        else { Hide(); elapsed.Stop(); }
    }

    private static bool IsCodexProcess(Process process)
    {
        if (String.Equals(process.ProcessName, "Codex", StringComparison.OrdinalIgnoreCase))
            return true;
        return String.Equals(process.ProcessName, "ChatGPT", StringComparison.OrdinalIgnoreCase)
            && String.Equals(process.MainModule.FileVersionInfo.ProductName, "Codex", StringComparison.OrdinalIgnoreCase);
    }

    private void RefreshTarget()
    {
        IntPtr window = GetForegroundWindow();
        if (window != previousWindow)
        {
            previousWindow = window;
            isCodex = false;
            int id;
            if (GetWindowThreadProcessId(window, out id) != 0)
            {
                try {
                    using (Process p = Process.GetProcessById(id))
                        isCodex = IsCodexProcess(p);
                }
                catch (System.ComponentModel.Win32Exception) { }
                catch (ArgumentException) { }
                catch (InvalidOperationException) { }
            }
        }
        Rect rect;
        NativePoint origin = new NativePoint();
        if (!isCodex || IsIconic(window) || !GetClientRect(window, out rect) ||
            !ClientToScreen(window, ref origin) || rect.Right <= 0 || rect.Bottom <= 0)
        {
            Hide();
            elapsed.Stop();
            timer.Interval = 250;
            return;
        }
        Rectangle area = new Rectangle(origin.X, origin.Y, rect.Right, rect.Bottom);
        if (Bounds != area) Bounds = area;
        if (!Visible) Show();
        elapsed.Start();
        timer.Interval = 50;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        double t = elapsed.Elapsed.TotalSeconds;
        int count = Math.Min(speed.Length, Math.Max(6, (int)((long)Width * Height / 48000)));
        for (int i = 0; i < count; i++)
        {
            int size = 2 + i % 3;
            int x = (int)(xSeed[i] * Width + 11 * Math.Sin(t * 0.5 + i));
            int y = (int)((ySeed[i] * Height + t * speed[i]) % (Height + size)) - size;
            e.Graphics.FillEllipse(shades[i % 3], x, y, size, size);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) {
            timer.Dispose();
            tray.Visible = false;
            tray.ContextMenuStrip.Dispose();
            tray.Dispose();
            foreach (var shade in shades) shade.Dispose();
        }
        base.Dispose(disposing);
    }

    [STAThread]
    private static void Main()
    {
        bool first;
        using (var mutex = new Mutex(true, @"Local\CodexSnowTray", out first)) {
            if (!first) return;
            SetProcessDPIAware();
            Application.EnableVisualStyles();
            using (var overlay = new Snow()) Application.Run();
        }
    }
}

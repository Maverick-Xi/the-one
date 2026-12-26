using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: System.Reflection.AssemblyVersion("1.2.0.0")]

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

    private const string RunKey = @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run";
    private const string StartupName = "CodexSnow";

    private static string StartupCommand
    {
        get { return "\"" + Application.ExecutablePath + "\""; }
    }

    private static bool StartsAtLogin()
    {
        return String.Equals(Registry.GetValue(RunKey, StartupName, null) as string,
            StartupCommand, StringComparison.OrdinalIgnoreCase);
    }

    private static void SetStartup(bool enable)
    {
        if (enable)
        {
            if (StartupCommand.Length > 260)
                throw new InvalidOperationException("程序路径太长，请移至较短的路径后重试。");
            Registry.SetValue(RunKey, StartupName, StartupCommand);
        }
        else if (StartsAtLogin())
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run", true))
                if (key != null) key.DeleteValue(StartupName, false);
        }
    }

    private static ToolStripMenuItem StartupMenu()
    {
        var item = new ToolStripMenuItem("随 Codex 启动（登录后待命）");
        item.Checked = StartsAtLogin();
        item.Click += delegate {
            try {
                SetStartup(!item.Checked);
                item.Checked = StartsAtLogin();
            }
            catch (Exception error) {
                MessageBox.Show("无法更改自启动设置。\n" + error.Message, "Codex 飘雪");
            }
        };
        return item;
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
        menu.Items.Add(StartupMenu());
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

    private Bitmap snowbank;

    // Cache only the bottom strip. Opaque pixels avoid halos on the color-keyed window.
    private void DrawSnowbank(Graphics graphics)
    {
        int width = ClientSize.Width;
        int depth = Math.Min(18, ClientSize.Height / 36);
        if (width < 1 || depth < 3) return;

        if (snowbank == null || snowbank.Width != width || snowbank.Height != depth)
        {
            if (snowbank != null) snowbank.Dispose();
            snowbank = new Bitmap(width, depth);
            Color powder = Color.FromArgb(240, 248, 253);
            Color ice = Color.FromArgb(193, 215, 233);
            for (int x = 0; x < width; x++)
            {
                double edge = Math.Abs(2.0 * x / width - 1);
                double drift = 0.21 + 0.56 * Math.Pow(edge, 5)
                    + 0.065 * Math.Cos(x / 43.0) + 0.04 * Math.Sin(x / 17.0);
                int height = Math.Max(2, (int)Math.Round(depth * drift));
                int baseHeight = Math.Max(1, (int)(height * (0.52 + 0.16 * Math.Sin(x / 55.0))));
                for (int y = 1; y <= height; y++)
                    snowbank.SetPixel(x, depth - y, y <= baseHeight ? ice : powder);
            }
        }
        graphics.DrawImageUnscaled(snowbank, 0, ClientSize.Height - depth);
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
        DrawSnowbank(e.Graphics);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) {
            timer.Dispose();
            if (snowbank != null) snowbank.Dispose();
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

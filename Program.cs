using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security;
using Microsoft.Win32;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        using var instance = new Mutex(false, @"Local\Petty", out bool firstInstance);
        if (!firstInstance)
        {
            return;
        }

        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        using var pet = new PetWindow();
        using var session = new ApplicationContext();
        pet.FormClosed += (_, _) => session.ExitThread();
        Application.Run(session);
    }
}

sealed class PetWindow : Form
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string AppName = "Petty";
    private const int IdleActionsBetweenWalks = 3;
    private static readonly Color TransparentPixel = Color.Magenta;
    private static readonly PetActivity[] IdleActions =
    [
        PetActivity.TailFlick,
        PetActivity.Grooming,
        PetActivity.Stretching,
        PetActivity.Sleeping,
    ];

    private readonly System.Windows.Forms.Timer timer = new() { Interval = 25 };
    private readonly Stopwatch clock = Stopwatch.StartNew();
    private readonly ContextMenuStrip menu = new();
    private readonly ToolStripMenuItem startupItem = new("Start with Windows");
    private PetActivity activity;
    private double activityTime;
    private double activityDuration;
    private double? position;
    private int nextIdleAction;
    private int idleActionsBeforeWalk = IdleActionsBetweenWalks;
    private int direction = 1;
    private int frame;
    private int pixelSize = 2;

    public PetWindow()
    {
        Text = AppName;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ShowInTaskbar = false;
        TopMost = true;
        DoubleBuffered = true;
        BackColor = TransparentPixel;
        TransparencyKey = TransparentPixel;

        startupItem.Click += (_, _) => ToggleStartup();
        menu.Opening += (_, _) => RefreshStartupItem();
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (_, _) => Close());
        ContextMenuStrip = menu;

        ChangeActivity(PetActivity.Sitting);
        timer.Tick += (_, _) => Tick();
        timer.Start();
    }

    protected override bool ShowWithoutActivation => true;

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left)
        {
            ChangeActivity(PetActivity.Petted);
        }
    }

    private void Tick()
    {
        double elapsed = Math.Min(clock.Elapsed.TotalSeconds, 0.1);
        clock.Restart();

        if (menu.Visible)
        {
            return;
        }

        if (!TryGetTaskbar(out Rectangle taskbar, out int scale))
        {
            if (Visible)
            {
                Hide();
            }

            return;
        }

        activityTime += elapsed;
        if (activityTime >= activityDuration)
        {
            AdvanceActivity();
        }

        int width = PetArt.Width * scale;
        int height = PetArt.Height * scale;
        int right = taskbar.Right - width;
        double x = position ?? taskbar.Left + (right - taskbar.Left) * 0.1;
        int previousDirection = direction;
        if (activity == PetActivity.Walking)
        {
            x += direction * 18 * scale * elapsed;
        }

        x = Math.Clamp(x, taskbar.Left, right);
        if (x == right)
        {
            direction = -1;
        }
        else if (x == taskbar.Left)
        {
            direction = 1;
        }

        position = x;
        int nextFrame = PetArt.FrameAt(activity, activityTime);
        if (nextFrame != frame || scale != pixelSize || direction != previousDirection)
        {
            frame = nextFrame;
            pixelSize = scale;
            Invalidate();
        }

        var bounds = new Rectangle((int)Math.Round(x), taskbar.Top - height, width, height);
        if (bounds != Bounds)
        {
            Bounds = bounds;
        }

        if (!Visible)
        {
            Show();
        }
    }

    private void AdvanceActivity()
    {
        if (activity != PetActivity.Sitting)
        {
            ChangeActivity(PetActivity.Sitting);
            return;
        }

        if (idleActionsBeforeWalk == 0)
        {
            idleActionsBeforeWalk = IdleActionsBetweenWalks;
            ChangeActivity(PetActivity.Walking);
            return;
        }

        ChangeActivity(IdleActions[nextIdleAction]);
        nextIdleAction = (nextIdleAction + 1) % IdleActions.Length;
        idleActionsBeforeWalk--;
    }

    private void ChangeActivity(PetActivity next)
    {
        activity = next;
        activityTime = 0;
        double variation = Random.Shared.NextDouble();
        activityDuration = next switch
        {
            PetActivity.Walking => 1.45 + variation,
            PetActivity.Sitting => 1.1 + variation * 0.7,
            PetActivity.TailFlick => 1.5 + variation * 0.65,
            PetActivity.Grooming => 2 + variation * 0.8,
            PetActivity.Stretching => 1.65 + variation * 0.35,
            PetActivity.Sleeping => 4 + variation * 2.5,
            _ => 0.95,
        };

        frame = 0;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        PetArt.Draw(e.Graphics, activity, frame, direction, pixelSize);
    }

    private void RefreshStartupItem()
    {
        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKey);
            startupItem.Checked = key?.GetValue(AppName) is string { Length: > 0 };
            startupItem.Enabled = true;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException)
        {
            startupItem.Enabled = false;
        }
    }

    private void ToggleStartup()
    {
        bool enable = !startupItem.Checked;

        try
        {
            if (enable)
            {
                using RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey);
                key.SetValue(AppName, $"\"{Application.ExecutablePath}\"", RegistryValueKind.String);
            }
            else
            {
                using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
                key?.DeleteValue(AppName, throwOnMissingValue: false);
            }

            startupItem.Checked = enable;
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or SecurityException or IOException)
        {
            MessageBox.Show(this, "Petty could not change the startup setting.", AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private static bool TryGetTaskbar(out Rectangle taskbar, out int scale)
    {
        taskbar = Rectangle.Empty;
        scale = 2;
        IntPtr handle = FindWindow("Shell_TrayWnd", null);
        if (handle == IntPtr.Zero || !IsWindowVisible(handle) || !GetWindowRect(handle, out NativeRect rect))
        {
            return false;
        }

        Rectangle screen = Screen.FromHandle(handle).Bounds;
        taskbar = Rectangle.Intersect(screen, Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom));
        scale = Math.Max(2, (int)Math.Round(2 * GetDpiForWindow(handle) / 96.0));

        // The auto-hidden taskbar leaves a small strip inside the screen.
        return taskbar.Bottom >= screen.Bottom - 2 && taskbar.Height > 0 &&
            taskbar.Width > Math.Max(taskbar.Height, PetArt.Width * scale);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            timer.Dispose();
            menu.Dispose();
        }

        base.Dispose(disposing);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindow(string className, string? windowName);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr window, out NativeRect rect);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(IntPtr window);
}

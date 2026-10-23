using System.Drawing.Drawing2D;

namespace ColorTilesScreensaver;

public enum ScreensaverMode
{
    Fullscreen,
    Preview
}

/// <summary>
/// Renders the animated tile grid. Used both for real fullscreen activation (/s) and
/// for the small embedded preview thumbnail (/p) in the Windows screen saver settings
/// dialog -- only sizing/parenting and exit-on-input wiring differ between the two.
/// </summary>
public class ScreensaverForm : Form
{
    // Tracks every live instance so ConfigForm can apply new settings immediately
    // instead of requiring the screensaver to be relaunched.
    private static readonly List<ScreensaverForm> _activeInstances = new();

    private const int WS_CHILD = 0x40000000;
    private const int WS_POPUP = unchecked((int)0x80000000);

    private readonly ScreensaverMode _mode;
    private readonly IntPtr _previewParentHandle;
    private readonly System.Windows.Forms.Timer _timer;
    private TileGrid _grid;
    private double _speedFactor;
    private Point _lastCursorPosition;

    public ScreensaverForm(ScreensaverMode mode, IntPtr previewParentHandle = default)
    {
        _mode = mode;
        _previewParentHandle = previewParentHandle;

        var (gridSize, speed) = SettingsStore.Load();
        _grid = new TileGrid(gridSize);
        _speedFactor = speed;

        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        DoubleBuffered = true;

        FormBorderStyle = FormBorderStyle.None;
        BackColor = Color.Black;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;

        if (_mode == ScreensaverMode.Fullscreen)
        {
            TopMost = true;
            KeyPreview = true;
            _lastCursorPosition = Cursor.Position;

            MouseMove += OnMouseMoveExit;
            MouseDown += OnImmediateExit;
            MouseWheel += OnImmediateExit;
            KeyDown += OnImmediateExit;
        }
        else if (_previewParentHandle != IntPtr.Zero)
        {
            // Size to exactly fill the host's preview thumbnail area. The actual
            // reparenting happens in CreateParams below, before the native window
            // is created -- calling SetParent afterward on a WS_POPUP window (the
            // default for FormBorderStyle.None) does not clip/embed correctly.
            NativeMethods.GetClientRect(_previewParentHandle, out NativeMethods.RECT rect);
            Location = new Point(0, 0);
            Size = new Size(Math.Max(rect.Width, 1), Math.Max(rect.Height, 1));
        }

        _timer = new System.Windows.Forms.Timer();
        _timer.Tick += (_, _) =>
        {
            _grid.AnimateOneFrame();
            Invalidate();
        };
        ApplySpeed(_speedFactor);
        _timer.Start();

        _activeInstances.Add(this);
    }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            if (_mode == ScreensaverMode.Preview && _previewParentHandle != IntPtr.Zero)
            {
                cp.Parent = _previewParentHandle;
                cp.Style = (cp.Style | WS_CHILD) & ~WS_POPUP;
            }
            return cp;
        }
    }

    /// <summary>Applies a new grid size / speed to every currently-running screensaver form immediately.</summary>
    public static void ApplySettingsToActiveInstances(int gridSize, double speed)
    {
        foreach (ScreensaverForm form in _activeInstances)
        {
            if (form.IsDisposed) continue;
            form._grid.Resize(gridSize);
            form.ApplySpeed(speed);
        }
    }

    private void ApplySpeed(double speedFactor)
    {
        _speedFactor = speedFactor <= 0 ? 1.0 : speedFactor;
        const double baseIntervalMs = 1000.0 / 33.0;
        _timer.Interval = Math.Max(1, (int)Math.Round(baseIntervalMs / _speedFactor));
    }

    private void OnMouseMoveExit(object? sender, MouseEventArgs e)
    {
        // WinForms can fire a spurious MouseMove right after Show(); only exit on a
        // real movement away from the position recorded at startup.
        if (Cursor.Position != _lastCursorPosition)
        {
            Application.Exit();
        }
    }

    private void OnImmediateExit(object? sender, EventArgs e) => Application.Exit();

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(Color.Black);
        e.Graphics.SmoothingMode = SmoothingMode.None;
        e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

        int gridSize = _grid.GridSize;
        float tileWidth = ClientSize.Width / (float)gridSize;
        float tileHeight = ClientSize.Height / (float)gridSize;

        for (int row = 0; row < gridSize; row++)
        {
            int y0 = (int)Math.Floor(row * tileHeight);
            int y1 = (int)Math.Floor((row + 1) * tileHeight);

            for (int col = 0; col < gridSize; col++)
            {
                int x0 = (int)Math.Floor(col * tileWidth);
                int x1 = (int)Math.Floor((col + 1) * tileWidth);

                using var brush = new SolidBrush(_grid.Tiles[row, col].ToColor());
                e.Graphics.FillRectangle(brush, x0, y0, x1 - x0, y1 - y0);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
            _activeInstances.Remove(this);
        }
        base.Dispose(disposing);
    }
}

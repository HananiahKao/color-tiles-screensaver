using System.Globalization;

namespace ColorTilesScreensaver;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        Application.SetHighDpiMode(HighDpiMode.SystemAware);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        string flag = args.Length > 0 ? args[0].Trim() : string.Empty;
        string flagLower = flag.ToLowerInvariant();

        try
        {
            if (flagLower.StartsWith("/s", StringComparison.Ordinal))
            {
                RunFullscreen();
            }
            else if (flagLower.StartsWith("/p", StringComparison.Ordinal))
            {
                RunPreview(ExtractHandle(flag, args));
            }
            else if (flagLower.StartsWith("/c", StringComparison.Ordinal))
            {
                RunConfig(ExtractHandle(flag, args));
            }
            else
            {
                // No args (e.g. double-clicked directly), or an unrecognized flag:
                // fall back to showing the config dialog rather than crashing.
                RunConfig(null);
            }
        }
        catch
        {
            // A screensaver must never surface a crash dialog to the user, regardless
            // of how Windows invoked it.
        }
    }

    private static void RunFullscreen()
    {
        var forms = new List<ScreensaverForm>();
        foreach (Screen screen in Screen.AllScreens)
        {
            var form = new ScreensaverForm(ScreensaverMode.Fullscreen)
            {
                Bounds = screen.Bounds
            };
            forms.Add(form);
        }

        foreach (ScreensaverForm form in forms)
        {
            form.Show();
        }

        Cursor.Hide();
        try
        {
            Application.Run();
        }
        finally
        {
            Cursor.Show();
        }
    }

    private static void RunPreview(IntPtr? parentHandle)
    {
        IntPtr handle = parentHandle ?? IntPtr.Zero;
        var form = new ScreensaverForm(ScreensaverMode.Preview, handle);

        if (handle != IntPtr.Zero)
        {
            // Exit once the host (the settings dialog's preview control) goes away.
            form.HandleDestroyed += (_, _) => Application.Exit();
        }

        form.Show();
        Application.Run();
    }

    private static void RunConfig(IntPtr? ownerHandle)
    {
        using var form = new ConfigForm();

        if (ownerHandle is { } handle && handle != IntPtr.Zero)
        {
            form.ShowDialog(new Win32WindowHandle(handle));
        }
        else
        {
            form.ShowDialog();
        }
    }

    /// <summary>
    /// Pulls an HWND out of either "/c:12345" / "/p:12345" (colon form) or
    /// "/c 12345" / "/p 12345" (space-separated, the form Windows itself uses).
    /// Returns null if no valid handle is present -- callers must degrade gracefully.
    /// </summary>
    private static IntPtr? ExtractHandle(string flag, string[] args)
    {
        int colonIndex = flag.IndexOf(':');
        if (colonIndex >= 0 && colonIndex < flag.Length - 1)
        {
            return TryParseHandle(flag[(colonIndex + 1)..]);
        }

        if (args.Length > 1)
        {
            return TryParseHandle(args[1]);
        }

        return null;
    }

    private static IntPtr? TryParseHandle(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        token = token.Trim();

        if (token.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
        {
            token = token[2..];
            return long.TryParse(token, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out long hexValue)
                ? (IntPtr)hexValue
                : null;
        }

        return long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value)
            ? (IntPtr)value
            : null;
    }
}

using System.Runtime.InteropServices;

namespace ColorTilesScreensaver;

internal static class NativeMethods
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;

        public int Width => Right - Left;
        public int Height => Bottom - Top;
    }

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool GetClientRect(IntPtr hWnd, out RECT lpRect);
}

/// <summary>Lightweight IWin32Window wrapper so a raw HWND (from /c:&lt;HWND&gt;) can own a dialog.</summary>
internal sealed class Win32WindowHandle : IWin32Window
{
    public IntPtr Handle { get; }

    public Win32WindowHandle(IntPtr handle) => Handle = handle;
}

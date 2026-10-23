using Microsoft.Win32;

namespace ColorTilesScreensaver;

/// <summary>
/// Registry-backed settings persistence, the Windows analogue of the Swift
/// ScreenSaverDefaults-based loadPreferences/savePreferences.
/// AnimationSpeed is stored as an integer tenths value (e.g. 1.5x -> 15) since
/// the registry has no native floating-point value type.
/// </summary>
public static class SettingsStore
{
    private const string RegistryPath = @"Software\ColorTilesScreensaver";
    private const string GridSizeValueName = "GridSize";
    private const string AnimationSpeedValueName = "AnimationSpeed";

    private const int DefaultGridSize = 12;
    private const double DefaultSpeed = 1.0;

    public static (int gridSize, double speed) Load()
    {
        try
        {
            using RegistryKey? key = Registry.CurrentUser.OpenSubKey(RegistryPath);
            if (key is null)
            {
                return (DefaultGridSize, DefaultSpeed);
            }

            int gridSize = key.GetValue(GridSizeValueName) is int gs ? gs : DefaultGridSize;
            double speed = key.GetValue(AnimationSpeedValueName) is int sp ? sp / 10.0 : DefaultSpeed;

            return (gridSize, speed);
        }
        catch
        {
            return (DefaultGridSize, DefaultSpeed);
        }
    }

    public static void Save(int gridSize, double speed)
    {
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath);
        key.SetValue(GridSizeValueName, gridSize, RegistryValueKind.DWord);
        key.SetValue(AnimationSpeedValueName, (int)Math.Round(speed * 10.0), RegistryValueKind.DWord);
    }
}

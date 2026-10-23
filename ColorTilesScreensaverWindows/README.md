# ColorTiles Screensaver (Windows port)

A C#/.NET (WinForms) port of the macOS `ColorTilesScreensaver`, built as a real,
installable Windows screen saver (`.scr`). The animation algorithm and settings
are a line-for-line port of
`ColorTilesScreensaver/ColorTilesScreensaver/ColorTilesScreensaverView.swift`
from the original macOS project.

## Requirements

- Windows 10/11
- .NET 8 SDK (to build) — download from https://dotnet.microsoft.com/download/dotnet/8.0
  (or open the solution in a recent Visual Studio, which can install it for you)

To check whether a machine already has the right runtime installed:

```
dotnet --list-runtimes
```

Look for a line starting with `Microsoft.WindowsDesktop.App 8.`. If `dotnet` isn't
recognized at all, no .NET is installed yet — either install the SDK, or use the
self-contained publish option below so the end user doesn't need to install anything.

## Build

From this folder:

```
dotnet build -c Release
```

or open `ColorTilesScreensaver.sln` in Visual Studio and build the Release configuration.

The output executable is:

```
bin\Release\net8.0-windows\ColorTilesScreensaver.exe
```

### Self-contained build (no .NET install required on the target machine)

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output lands in `bin\Release\net8.0-windows\win-x64\publish\ColorTilesScreensaver.exe`.
This is the safer option to hand to someone else, since it bundles the runtime.

## Package as a screensaver

A `.scr` file is just a renamed `.exe` that understands Windows' screensaver
command-line contract (`/s`, `/p`, `/c`), which this project implements.

1. Copy `ColorTilesScreensaver.exe` and rename the copy to `ColorTilesScreensaver.scr`.
   (Keep the original `.exe` around too — double-clicking it directly opens the
   settings dialog, which is a quick way to test without going through Windows'
   screensaver picker.)
2. Install it either by:
   - Right-clicking `ColorTilesScreensaver.scr` in File Explorer → **Install**
     (this copies it into `C:\Windows\System32` and opens the Screen Saver settings
     dialog with it pre-selected), **or**
   - Manually copying it into `C:\Windows\System32` (requires admin), then opening
     **Settings → Personalization → Lock screen → Screen saver settings** (or run
     `desk.cpl,,1`) and picking "ColorTilesScreensaver" from the dropdown.

## Settings

Click "Settings..." in the Screen Saver dialog (or just double-click the `.exe`) to
adjust:

- **Grid size** — 4×4 to 100×100 (default 12×12)
- **Animation speed** — 0.1x to 4.0x (default 1.0x)

Settings are stored in the registry under `HKEY_CURRENT_USER\Software\ColorTilesScreensaver`.

## Verifying it actually works

- Double-click the `.exe` with no arguments → the settings dialog should open;
  moving either slider should update its value label live; clicking OK and
  reopening should show the values you set.
- Run `ColorTilesScreensaver.exe /s` from a terminal → a fullscreen black window
  with animated tiles should cover every connected monitor, with the cursor
  hidden. Moving the mouse, clicking, or pressing any key should close it
  immediately.
- In Screen Saver settings, selecting "ColorTilesScreensaver" should show live
  animated tiles in the small preview thumbnail (not a blank box), and clicking
  "Settings..." there should open the same dialog as above.
- Try grid sizes at both extremes (4×4 and 100×100) and speeds at both extremes
  (0.1x and 4.0x) to confirm it stays smooth and doesn't show seams between tiles.
- Let Windows' own idle timeout actually trigger the screensaver at least once,
  rather than only testing via manual `/s`, to confirm it's correctly installed.

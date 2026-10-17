# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Color Tiles Screensaver is a native macOS screensaver bundle (`.saver`) built with Swift and the ScreenSaver framework. It displays an animated grid of colorful tiles that continuously shift and morph colors in harmonious and sometimes creatively unexpected ways. The screensaver runs at approximately 33 FPS with smooth color transitions and is designed to be visually engaging while maintaining system performance. Users can customize the grid size (8×8 to 20×20) and animation speed (0.5x to 2.0x) via System Settings.

## Directory Structure

```
color-tiles-screensaver/               (workspace root, kebab-case)
└── ColorTilesScreensaver/             (Xcode project, PascalCase)
    ├── ColorTilesScreensaver.xcodeproj
    ├── ColorTilesScreensaver/          (target folder)
    │   ├── ColorTilesScreensaverView.swift
    │   └── Assets.xcassets
    └── Products/
        └── ColorTilesScreensaver.saver
```

## Architecture

The screensaver is implemented as a single Swift class that inherits from `ScreenSaverView`:

- **ColorTilesScreensaverView.swift** — The entire screensaver implementation
  - `TileColor` struct: HSB color representation (hue, saturation, brightness)
  - `ColorTilesScreensaverView` class: Manages tile grid, animation, and rendering

### Core Components

**Tile Grid System:**
- A 12×12 grid of `TileColor` objects, each with independent HSB color values
- Rendered using Core Graphics (NSBezierPath) on a black background
- Each tile updates independently every frame at ~33 FPS (0.03s interval)

**Color Animation Algorithm:**
- **15% probability per frame:** Tile color changes
  - **20% of changes:** Creative/unexpected colors (full spectrum randomization)
  - **80% of changes:** Harmonic transitions (subtle hue/saturation/brightness shifts)
- **85% of frames:** Subtle drift (minor hue and brightness variations)
- All values are clamped to sensible ranges:
  - Saturation: 0.4–1.0 (avoids desaturated colors)
  - Brightness: 0.3–0.9 (maintains visibility on black background)

**Rendering:**
- Core Graphics rendering with sharp rectangles (seamless grid)
- Full screen resolution support
- Black background for contrast

## User Settings

The screensaver provides a configuration sheet accessible via System Settings:

**Grid Size:** Adjustable from 4×4 to 100×100 tiles
- Default: 12×12
- Stored in `ScreenSaverDefaults` under key `gridSize`
- Larger grids (50×50+) use significantly more CPU; smaller grids (4×4-10×10) have very coarse appearance
- Sweet spot for most systems: 8×8 to 30×30

**Animation Speed:** Adjustable from 0.1x to 4.0x
- Default: 1.0x (33 FPS)
- 0.1x = very slow, meditative animations
- 4.0x = very fast, frenzied color changes
- Modifies the `animationTimeInterval` to speed up or slow down color changes
- Stored in `ScreenSaverDefaults` under key `animationSpeed`

Settings are persisted automatically and loaded when the screensaver starts. Users access settings by:
1. Open System Settings > Screen Saver
2. Select "ColorTiles Screensaver"
3. Click the "Options" button to open the configuration sheet

## Common Commands

### Building
```bash
# Build from command line
xcodebuild -project ColorTilesScreensaver/ColorTilesScreensaver.xcodeproj -scheme ColorTilesScreensaver build

# Or open in Xcode and press Cmd+B
open ColorTilesScreensaver/ColorTilesScreensaver.xcodeproj
```

### Testing the Screensaver
```bash
# Build the .saver bundle
xcodebuild -project ColorTilesScreensaver/ColorTilesScreensaver.xcodeproj -scheme ColorTilesScreensaver build

# Copy to ~/Library/Screen Savers/ to install
cp -r build/Release/ColorTilesScreensaver.saver ~/Library/Screen\ Savers/

# Preview in System Settings > Screen Saver or use open command
open -a ScreenSaverEngine ~/Library/Screen\ Savers/ColorTilesScreensaver.saver
```

### Development in Xcode
- Press **Cmd+B** to build
- Press **Cmd+R** to run in preview mode
- Use **Cmd+Shift+K** to clean the build folder

### Debugging
The screensaver runs as a bundle process. To debug:
1. Build the project
2. Copy the `.saver` to `~/Library/Screen Savers/`
3. Attach Xcode debugger to the `ScreenSaverEngine` process
4. Or check Console.app for logs

## Key Files and Their Roles

| File | Purpose |
|------|---------|
| `ColorTilesScreensaver/ColorTilesScreensaverView.swift` | Complete screensaver implementation: grid initialization, animation loop, color updates, drawing |
| `ColorTilesScreensaver/Assets.xcassets` | Image assets (currently unused) |
| `.xcodeproj/` | Xcode project configuration and build settings |

## Customization Points

**User-Configurable (via System Settings):**
- **Grid size** — 8×8 to 20×20 (default: 12×12)
- **Animation speed** — 0.5x to 2.0x (default: 1.0x)

**Code-Configurable (edit `ColorTilesScreensaverView.swift`):**
- **Default grid size** — Change `private let gridSize: Int = 12` on line 13
- **Color change probabilities** — Modify the 0.15 and 0.2 thresholds in `animateOneFrame()`
- **Color shift ranges** — Adjust the random ranges for hue/saturation/brightness drift
- **Tile appearance** — Colors, background, gap handling, etc.

### Example: Change default grid size to 16×16
Edit line 13: `private var gridSize: Int = 16`

### Example: Adjust color drift speeds
In `animateOneFrame()`, modify lines like:
```swift
tiles[row][col].hue = (tiles[row][col].hue + CGFloat.random(in: 0.01..<0.15))...
```
Change the range (0.01..<0.15) to adjust hue shift speed

## Performance Notes

- **Core Graphics rendering** — NSBezierPath is efficient for simple shapes; scales well with grid size
- **Timer-based animation** — Decoupled from system refresh rate; consistent performance across displays
- **Memory efficient** — Simple struct array; minimal overhead even at 12×12 grid
- **CPU usage** — Minimal; most of the work is simple arithmetic and drawing rounded rectangles

For very large grids (20×20+) or lower-end Macs, consider profiling with Instruments to identify bottlenecks.

## macOS Deployment

- **Minimum macOS:** 12.0+ (configurable in build settings)
- **Supported Architectures:** Apple Silicon (arm64) and Intel (x86_64)
- **Framework:** ScreenSaver framework (requires macOS SDK)
- **Code Signing:** Required for distribution/installation outside ~/Library/Screen Savers/

### Installation
Users can install the built `.saver` bundle by:
```bash
cp ColorTilesScreensaver.saver ~/Library/Screen\ Savers/
```

Then enable in System Settings > Screen Saver.

## Testing

Currently no unit tests are configured. For future test targets:
1. Create a new Unit Testing Bundle target
2. Import `@testable import ColorTilesScreensaver` (may require test bridging)
3. Run with **Cmd+U**

Note: Direct testing of screensaver visuals requires integration tests that preview the output.

## Swift Version

- **SWIFT_VERSION:** 6.0
- Uses modern Swift concurrency patterns (where applicable) and type safety
- No Objective-C interop needed; pure Swift implementation using Swift-imported ScreenSaver framework

import ScreenSaver
import AppKit

struct TileColor {
    var hue: CGFloat
    var saturation: CGFloat
    var brightness: CGFloat
    
    var nsColor: NSColor {
        NSColor(hue: hue, saturation: saturation, brightness: brightness, alpha: 1.0)
    }
}

class ColorTilesScreensaverView: ScreenSaverView {
    private var gridSize: Int = 12
    private var animationSpeedFactor: CGFloat = 1.0
    private var tiles: [[TileColor]] = []
    private var tileWidth: CGFloat = 0
    private var tileHeight: CGFloat = 0
    
    private let defaultsKey = "com.hananiah.ColorTilesScreensaver"
    private let gridSizeKey = "gridSize"
    private let animationSpeedKey = "animationSpeed"
    
    override init?(frame: NSRect, isPreview: Bool) {
        super.init(frame: frame, isPreview: isPreview)
        loadPreferences()
        updateAnimationInterval()
        initializeTiles()
        updateTileDimensions()
    }
    
    required init?(coder decoder: NSCoder) {
        super.init(coder: decoder)
        loadPreferences()
        updateAnimationInterval()
        initializeTiles()
        updateTileDimensions()
    }
    
    override func startAnimation() {
        super.startAnimation()
    }
    
    override func stopAnimation() {
        super.stopAnimation()
    }
    
    override func draw(_ rect: NSRect) {
        NSColor.black.setFill()
        NSBezierPath(rect: bounds).fill()
        
        updateTileDimensions()
        
        for row in 0..<gridSize {
            for col in 0..<gridSize {
                let color = tiles[row][col]
                color.nsColor.set()
                
                let x = CGFloat(col) * tileWidth
                let y = bounds.height - CGFloat(row + 1) * tileHeight
                let tileRect = NSRect(x: x, y: y, width: tileWidth, height: tileHeight)
                let path = NSBezierPath(rect: tileRect)
                path.fill()
            }
        }
    }
    
    override func animateOneFrame() {
        for row in 0..<gridSize {
            for col in 0..<gridSize {
                let randomValue = CGFloat.random(in: 0..<1)
                
                if randomValue < 0.15 {
                    if CGFloat.random(in: 0..<1) < 0.2 {
                        // Creative unexpected colors
                        tiles[row][col].hue = CGFloat.random(in: 0..<1)
                        tiles[row][col].saturation = CGFloat.random(in: 0.3..<1)
                        tiles[row][col].brightness = CGFloat.random(in: 0.2..<1)
                    } else {
                        // Harmonic transitions
                        tiles[row][col].hue = (tiles[row][col].hue + CGFloat.random(in: 0.01..<0.15)).truncatingRemainder(dividingBy: 1.0)
                        tiles[row][col].saturation = clamp(tiles[row][col].saturation + CGFloat.random(in: -0.1..<0.1), min: 0.4, max: 1.0)
                        tiles[row][col].brightness = clamp(tiles[row][col].brightness + CGFloat.random(in: -0.08..<0.08), min: 0.3, max: 0.9)
                    }
                } else {
                    // Subtle drift
                    tiles[row][col].hue = (tiles[row][col].hue + CGFloat.random(in: -0.02..<0.02) + 1.0).truncatingRemainder(dividingBy: 1.0)
                    tiles[row][col].brightness = clamp(tiles[row][col].brightness + CGFloat.random(in: -0.03..<0.03), min: 0.3, max: 0.9)
                }
            }
        }
        
        setNeedsDisplay(bounds)
    }
    
    override var hasConfigureSheet: Bool {
        NSLog("ColorTilesScreensaver: hasConfigureSheet called")
        return true
    }

    override var configureSheet: NSWindow? {
        NSLog("ColorTilesScreensaver: configureSheet called")
        let window = NSWindow(contentRect: NSRect(x: 0, y: 0, width: 420, height: 300),
                             styleMask: [.titled, .closable],
                             backing: .buffered,
                             defer: false)

        window.title = "ColorTiles Settings"
        window.isReleasedWhenClosed = false

        guard let contentView = window.contentView else { return nil }
        let view = NSView(frame: contentView.bounds)
        view.wantsLayer = true
        contentView.addSubview(view)
        
        var yPosition: CGFloat = window.contentView!.bounds.height - 40
        
        // Grid Size Section
        let gridLabel = NSTextField(labelWithString: "Grid Size: 4 × 4 to 100 × 100")
        gridLabel.frame = NSRect(x: 20, y: yPosition, width: 350, height: 20)
        view.addSubview(gridLabel)
        yPosition -= 30

        let gridSlider = NSSlider(value: Double(gridSize), minValue: 4, maxValue: 100, target: self, action: #selector(updateGridSizeLabel))
        gridSlider.frame = NSRect(x: 20, y: yPosition, width: 280, height: 20)
        gridSlider.tag = 1
        view.addSubview(gridSlider)
        
        let gridValueLabel = NSTextField(labelWithString: "\(gridSize)")
        gridValueLabel.frame = NSRect(x: 310, y: yPosition, width: 60, height: 20)
        gridValueLabel.alignment = .center
        gridValueLabel.tag = 10
        view.addSubview(gridValueLabel)
        yPosition -= 40
        
        // Animation Speed Section
        let speedLabel = NSTextField(labelWithString: "Animation Speed: 0.1x to 4.0x")
        speedLabel.frame = NSRect(x: 20, y: yPosition, width: 350, height: 20)
        view.addSubview(speedLabel)
        yPosition -= 30

        let speedSlider = NSSlider(value: Double(animationSpeedFactor), minValue: 0.1, maxValue: 4.0, target: self, action: #selector(updateSpeedLabel))
        speedSlider.frame = NSRect(x: 20, y: yPosition, width: 280, height: 20)
        speedSlider.tag = 2
        view.addSubview(speedSlider)
        
        let speedValueLabel = NSTextField(labelWithString: String(format: "%.1fx", animationSpeedFactor))
        speedValueLabel.frame = NSRect(x: 310, y: yPosition, width: 60, height: 20)
        speedValueLabel.alignment = .center
        speedValueLabel.tag = 11
        view.addSubview(speedValueLabel)
        yPosition -= 40
        
        // Buttons
        let okButton = NSButton(frame: NSRect(x: 220, y: 10, width: 80, height: 25))
        okButton.title = "OK"
        okButton.bezelStyle = .rounded
        okButton.target = self
        okButton.action = #selector(saveSettingsAndClose(_:))
        view.addSubview(okButton)

        let cancelButton = NSButton(frame: NSRect(x: 310, y: 10, width: 80, height: 25))
        cancelButton.title = "Cancel"
        cancelButton.bezelStyle = .rounded
        cancelButton.target = window
        cancelButton.action = #selector(NSWindow.performClose(_:))
        view.addSubview(cancelButton)
        
        window.contentView = view
        return window
    }
    
    @objc private func updateGridSizeLabel(_ sender: NSSlider) {
        let newSize = Int(sender.doubleValue)
        if let window = sender.window,
           let gridValueLabel = window.contentView?.viewWithTag(10) as? NSTextField {
            gridValueLabel.stringValue = "\(newSize)"
        }
    }
    
    @objc private func updateSpeedLabel(_ sender: NSSlider) {
        let newSpeed = CGFloat(sender.doubleValue)
        if let window = sender.window,
           let speedValueLabel = window.contentView?.viewWithTag(11) as? NSTextField {
            speedValueLabel.stringValue = String(format: "%.1fx", newSpeed)
        }
    }
    
    @objc private func saveSettingsAndClose(_ sender: NSButton) {
        guard let window = sender.window else { return }
        let contentView = window.contentView!

        if let gridSlider = contentView.viewWithTag(1) as? NSSlider {
            gridSize = Int(gridSlider.doubleValue)
        }

        if let speedSlider = contentView.viewWithTag(2) as? NSSlider {
            animationSpeedFactor = CGFloat(speedSlider.doubleValue)
        }

        savePreferences()
        updateAnimationInterval()
        initializeTiles()

        DispatchQueue.main.asyncAfter(deadline: .now() + 0.01) {
            if let sheetParent = window.sheetParent {
                sheetParent.endSheet(window)
            } else {
                window.performClose(nil)
            }
        }
    }
    
    private func loadPreferences() {
        if let defaults = ScreenSaverDefaults(forModuleWithName: defaultsKey) {
            if let savedGridSize = defaults.object(forKey: gridSizeKey) as? Int {
                gridSize = savedGridSize
            }
            if let savedSpeed = defaults.object(forKey: animationSpeedKey) as? CGFloat {
                animationSpeedFactor = savedSpeed
            }
        }
    }
    
    private func savePreferences() {
        if let defaults = ScreenSaverDefaults(forModuleWithName: defaultsKey) {
            defaults.set(gridSize, forKey: gridSizeKey)
            defaults.set(animationSpeedFactor, forKey: animationSpeedKey)
            defaults.synchronize()
        }
    }
    
    private func updateAnimationInterval() {
        let baseInterval = 1.0 / 33.0
        animationTimeInterval = baseInterval / Double(animationSpeedFactor)
    }
    
    private func initializeTiles() {
        tiles = (0..<gridSize).map { _ in
            (0..<gridSize).map { _ in
                TileColor(
                    hue: CGFloat.random(in: 0..<1),
                    saturation: CGFloat.random(in: 0.6..<1),
                    brightness: CGFloat.random(in: 0.5..<0.95)
                )
            }
        }
    }
    
    private func updateTileDimensions() {
        tileWidth = bounds.width / CGFloat(gridSize)
        tileHeight = bounds.height / CGFloat(gridSize)
    }
    
    private func clamp(_ value: CGFloat, min: CGFloat, max: CGFloat) -> CGFloat {
        return value < min ? min : (value > max ? max : value)
    }
}

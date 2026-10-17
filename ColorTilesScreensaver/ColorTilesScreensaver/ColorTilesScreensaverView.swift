import ScreenSaver

struct TileColor {
    var hue: CGFloat
    var saturation: CGFloat
    var brightness: CGFloat
    
    var nsColor: NSColor {
        NSColor(hue: hue, saturation: saturation, brightness: brightness, alpha: 1.0)
    }
}

class ColorTilesScreensaverView: ScreenSaverView {
    private let gridSize: Int = 12
    private var tiles: [[TileColor]] = []
    private var tileWidth: CGFloat = 0
    private var tileHeight: CGFloat = 0
    
    override init?(frame: NSRect, isPreview: Bool) {
        super.init(frame: frame, isPreview: isPreview)
        animationTimeInterval = 1.0 / 33.0
        initializeTiles()
        updateTileDimensions()
    }
    
    required init?(coder decoder: NSCoder) {
        super.init(coder: decoder)
        animationTimeInterval = 1.0 / 33.0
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
                let path = NSBezierPath(roundedRect: tileRect, xRadius: 2.0, yRadius: 2.0)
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
        return false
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

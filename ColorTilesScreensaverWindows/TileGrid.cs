namespace ColorTilesScreensaver;

/// <summary>
/// Owns the tile grid and the per-frame color-update algorithm. This is a direct,
/// fidelity-critical port of the probability/range logic in
/// ColorTilesScreensaver/ColorTilesScreensaver/ColorTilesScreensaverView.swift.
/// </summary>
public class TileGrid
{
    private readonly Random _rnd = new();

    public int GridSize { get; private set; }
    public TileColor[,] Tiles { get; private set; }

    public TileGrid(int gridSize)
    {
        GridSize = gridSize;
        Tiles = new TileColor[gridSize, gridSize];
        Initialize();
    }

    public void Resize(int gridSize)
    {
        GridSize = gridSize;
        Tiles = new TileColor[gridSize, gridSize];
        Initialize();
    }

    private double RandomRange(double min, double max) => min + _rnd.NextDouble() * (max - min);

    public void Initialize()
    {
        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                Tiles[row, col] = new TileColor(
                    hue: RandomRange(0, 1),
                    saturation: RandomRange(0.6, 1),
                    brightness: RandomRange(0.5, 0.95));
            }
        }
    }

    public void AnimateOneFrame()
    {
        for (int row = 0; row < GridSize; row++)
        {
            for (int col = 0; col < GridSize; col++)
            {
                ref TileColor tile = ref Tiles[row, col];
                double randomValue = _rnd.NextDouble();

                if (randomValue < 0.15)
                {
                    if (_rnd.NextDouble() < 0.2)
                    {
                        // Creative unexpected colors
                        tile.Hue = RandomRange(0, 1);
                        tile.Saturation = RandomRange(0.3, 1);
                        tile.Brightness = RandomRange(0.2, 1);
                    }
                    else
                    {
                        // Harmonic transitions
                        tile.Hue = (tile.Hue + RandomRange(0.01, 0.15)) % 1.0;
                        tile.Saturation = Clamp(tile.Saturation + RandomRange(-0.1, 0.1), 0.4, 1.0);
                        tile.Brightness = Clamp(tile.Brightness + RandomRange(-0.08, 0.08), 0.3, 0.9);
                    }
                }
                else
                {
                    // Subtle drift
                    tile.Hue = (tile.Hue + RandomRange(-0.02, 0.02) + 1.0) % 1.0;
                    tile.Brightness = Clamp(tile.Brightness + RandomRange(-0.03, 0.03), 0.3, 0.9);
                }
            }
        }
    }

    private static double Clamp(double value, double min, double max) =>
        value < min ? min : (value > max ? max : value);
}

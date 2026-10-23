namespace ColorTilesScreensaver;

/// <summary>
/// Settings dialog -- the WinForms analogue of the Swift configureSheet.
/// Grid size: TrackBar 4-100 (direct). Animation speed: TrackBar 1-40
/// representing tenths of "x" (0.1x-4.0x), since TrackBar only supports integers.
/// </summary>
public class ConfigForm : Form
{
    private readonly TrackBar _gridSizeTrackBar;
    private readonly Label _gridSizeValueLabel;
    private readonly TrackBar _speedTrackBar;
    private readonly Label _speedValueLabel;

    public ConfigForm()
    {
        Text = "ColorTiles Settings";
        ClientSize = new Size(420, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        var (gridSize, speed) = SettingsStore.Load();
        int speedTicks = (int)Math.Round(Math.Clamp(speed, 0.1, 4.0) * 10.0);

        var gridLabel = new Label
        {
            Text = "Grid Size: 4 × 4 to 100 × 100",
            Location = new Point(20, 15),
            Size = new Size(350, 20)
        };
        Controls.Add(gridLabel);

        _gridSizeTrackBar = new TrackBar
        {
            Minimum = 4,
            Maximum = 100,
            TickFrequency = 4,
            Value = Math.Clamp(gridSize, 4, 100),
            Location = new Point(20, 40),
            Size = new Size(280, 45)
        };
        _gridSizeTrackBar.ValueChanged += (_, _) => UpdateGridSizeLabel();
        Controls.Add(_gridSizeTrackBar);

        _gridSizeValueLabel = new Label
        {
            Location = new Point(310, 40),
            Size = new Size(80, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(_gridSizeValueLabel);

        var speedLabel = new Label
        {
            Text = "Animation Speed: 0.1x to 4.0x",
            Location = new Point(20, 95),
            Size = new Size(350, 20)
        };
        Controls.Add(speedLabel);

        _speedTrackBar = new TrackBar
        {
            Minimum = 1,
            Maximum = 40,
            TickFrequency = 4,
            Value = Math.Clamp(speedTicks, 1, 40),
            Location = new Point(20, 120),
            Size = new Size(280, 45)
        };
        _speedTrackBar.ValueChanged += (_, _) => UpdateSpeedLabel();
        Controls.Add(_speedTrackBar);

        _speedValueLabel = new Label
        {
            Location = new Point(310, 120),
            Size = new Size(80, 20),
            TextAlign = ContentAlignment.MiddleCenter
        };
        Controls.Add(_speedValueLabel);

        var okButton = new Button
        {
            Text = "OK",
            DialogResult = DialogResult.OK,
            Location = new Point(220, 175),
            Size = new Size(80, 28)
        };
        okButton.Click += OkButton_Click;
        Controls.Add(okButton);

        var cancelButton = new Button
        {
            Text = "Cancel",
            DialogResult = DialogResult.Cancel,
            Location = new Point(310, 175),
            Size = new Size(80, 28)
        };
        Controls.Add(cancelButton);

        AcceptButton = okButton;
        CancelButton = cancelButton;

        UpdateGridSizeLabel();
        UpdateSpeedLabel();
    }

    private void UpdateGridSizeLabel() =>
        _gridSizeValueLabel.Text = $"{_gridSizeTrackBar.Value}";

    private void UpdateSpeedLabel() =>
        _speedValueLabel.Text = $"{_speedTrackBar.Value / 10.0:0.0}x";

    private void OkButton_Click(object? sender, EventArgs e)
    {
        int gridSize = _gridSizeTrackBar.Value;
        double speed = _speedTrackBar.Value / 10.0;

        SettingsStore.Save(gridSize, speed);
        ScreensaverForm.ApplySettingsToActiveInstances(gridSize, speed);
    }
}

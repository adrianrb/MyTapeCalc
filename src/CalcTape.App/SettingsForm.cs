namespace CalcTape.App;

/// <summary>Settings dialog. Every change is applied and saved immediately.</summary>
public sealed class SettingsForm : Form
{
    private readonly AppSettings _settings;
    private readonly Action _onChanged;
    private readonly string? _path;
    private bool _loading;

    public SettingsForm(AppSettings settings, Action onChanged, string? path = null)
    {
        _settings = settings;
        _onChanged = onChanged;
        _path = path;

        Text = "Settings";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(340, 360);
        Font = new Font("Segoe UI", 9F);
        AutoScaleMode = AutoScaleMode.Dpi;

        BuildControls();
        LoadFromSettings();
    }

    private void BuildControls()
    {
        var theme = MakeGroup("Theme", 12, 12, 316, 96);
        AddRadio(theme, "Theme_System", "System", 14, 24, AppTheme.System);
        AddRadio(theme, "Theme_Light", "Light", 14, 48, AppTheme.Light);
        AddRadio(theme, "Theme_Dark", "Dark", 14, 72, AppTheme.Dark);

        var tape = MakeGroup("Tape", 12, 116, 150, 76);
        AddTapeRadio(tape, "Tape_Left", "Left", 14, 24, TapePlacement.Left);
        AddTapeRadio(tape, "Tape_Top", "Top", 14, 48, TapePlacement.Top);

        var always = new CheckBox
        {
            Name = "AlwaysVisible",
            Text = "Always visible",
            Left = 180,
            Top = 140,
            Width = 148,
            Height = 24
        };
        always.CheckedChanged += (_, _) => Update(s => s.AlwaysVisible = always.Checked);

        var size = MakeGroup("Size", 12, 200, 316, 96);
        AddSizeRadio(size, "Size_Small", "Small", 14, 24, UiSize.Small);
        AddSizeRadio(size, "Size_Medium", "Medium", 14, 48, UiSize.Medium);
        AddSizeRadio(size, "Size_Large", "Large", 14, 72, UiSize.Large);

        var close = new Button
        {
            Name = "CloseSettings",
            Text = "Close",
            DialogResult = DialogResult.OK,
            Left = 253,
            Top = 312,
            Width = 75
        };

        Controls.AddRange(new Control[] { theme, tape, always, size, close });
        AcceptButton = close;
        CancelButton = close;
    }

    private void LoadFromSettings()
    {
        _loading = true;
        ThemeRadio(_settings.Theme).Checked = true;
        TapeRadio(_settings.Tape).Checked = true;
        SizeRadio(_settings.Size).Checked = true;
        ((CheckBox)Controls.Find("AlwaysVisible", true)[0]).Checked = _settings.AlwaysVisible;
        _loading = false;
    }

    private RadioButton ThemeRadio(AppTheme theme) => (RadioButton)Controls.Find($"Theme_{theme}", true)[0];

    private RadioButton TapeRadio(TapePlacement placement) => (RadioButton)Controls.Find($"Tape_{placement}", true)[0];

    private RadioButton SizeRadio(UiSize size) => (RadioButton)Controls.Find($"Size_{size}", true)[0];

    private GroupBox MakeGroup(string text, int left, int top, int width, int height) => new()
    {
        Text = text,
        Left = left,
        Top = top,
        Width = width,
        Height = height
    };

    private void AddRadio(GroupBox group, string name, string text, int left, int top, AppTheme theme)
    {
        var radio = new RadioButton { Name = name, Text = text, Left = left, Top = top, Width = 260, Height = 22 };
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Theme = theme);
        };
        group.Controls.Add(radio);
    }

    private void AddTapeRadio(GroupBox group, string name, string text, int left, int top, TapePlacement placement)
    {
        var radio = new RadioButton { Name = name, Text = text, Left = left, Top = top, Width = 110, Height = 22 };
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Tape = placement);
        };
        group.Controls.Add(radio);
    }

    private void AddSizeRadio(GroupBox group, string name, string text, int left, int top, UiSize size)
    {
        var radio = new RadioButton { Name = name, Text = text, Left = left, Top = top, Width = 260, Height = 22 };
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Size = size);
        };
        group.Controls.Add(radio);
    }

    private void Update(Action<AppSettings> change)
    {
        if (_loading)
            return;

        change(_settings);
        _settings.Save(_path);
        _onChanged();
    }
}

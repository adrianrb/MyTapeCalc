namespace CalcTape.App;

/// <summary>Settings dialog. Every change is applied and saved immediately.</summary>
public sealed class SettingsForm : Form
{
    private readonly AppSettings _settings;
    private readonly Action _onChanged;
    private readonly string? _path;
    private readonly List<(Control Control, string Key)> _localized = new();
    private Localizer _text;
    private ComboBox _language = new();
    private bool _loading;

    public SettingsForm(AppSettings settings, Action onChanged, string? path = null)
    {
        _settings = settings;
        _onChanged = onChanged;
        _path = path;
        _text = Localizer.For(settings.Language);

        Text = _text["settings.title"];
        Icon = AppIcon.Create();
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(360, 448);
        Font = new Font("Segoe UI", 9F);
        AutoScaleMode = AutoScaleMode.Dpi;

        _loading = true;
        BuildControls();
        LoadFromSettings();
    }

    private void BuildControls()
    {
        var theme = MakeGroup("settings.theme", 12, 12, 336, 96);
        AddRadio(theme, "Theme_System", "settings.system", 14, 24, AppTheme.System);
        AddRadio(theme, "Theme_Light", "settings.light", 14, 48, AppTheme.Light);
        AddRadio(theme, "Theme_Dark", "settings.dark", 14, 72, AppTheme.Dark);

        var tape = MakeGroup("settings.tape", 12, 116, 160, 76);
        AddTapeRadio(tape, "Tape_Left", "settings.left", 14, 24, TapePlacement.Left);
        AddTapeRadio(tape, "Tape_Top", "settings.top", 14, 48, TapePlacement.Top);

        var size = MakeGroup("settings.size", 12, 184, 336, 96);
        AddSizeRadio(size, "Size_Small", "settings.small", 14, 24, UiSize.Small);
        AddSizeRadio(size, "Size_Medium", "settings.medium", 14, 48, UiSize.Medium);
        AddSizeRadio(size, "Size_Large", "settings.large", 14, 72, UiSize.Large);

        var always = new CheckBox
        {
            Name = "AlwaysVisible",
            Left = 180,
            Top = 112,
            Width = 168,
            Height = 24
        };
        Register(always, "settings.alwaysVisible");
        always.CheckedChanged += (_, _) => Update(s => s.AlwaysVisible = always.Checked);

        var language = MakeGroup("settings.language", 12, 304, 336, 64);
        _language = new ComboBox
        {
            Name = "Language",
            Left = 14,
            Top = 26,
            Width = 306,
            Height = 24,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        foreach (AppLanguage choice in Localization.Choices)
            _language.Items.Add(LanguageLabel(choice));
        _language.SelectedIndexChanged += (_, _) => ChangeLanguage();
        language.Controls.Add(_language);

        var speak = new CheckBox
        {
            Name = "SpeakResults",
            Left = 14,
            Top = 376,
            Width = 334,
            Height = 24
        };
        Register(speak, "settings.speak");
        speak.CheckedChanged += (_, _) => Update(s => s.SpeakResults = speak.Checked);

        var close = new Button
        {
            Name = "CloseSettings",
            DialogResult = DialogResult.OK,
            Left = 273,
            Top = 408,
            Width = 75
        };
        Register(close, "settings.close");

        Controls.AddRange(new Control[] { theme, tape, always, size, language, speak, close });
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
        ((CheckBox)Controls.Find("SpeakResults", true)[0]).Checked = _settings.SpeakResults;
        int languageIndex = 0;
        for (int i = 0; i < Localization.Choices.Count; i++)
        {
            if (Localization.Choices[i] == _settings.Language)
            {
                languageIndex = i;
                break;
            }
        }

        _language.SelectedIndex = languageIndex;
        _loading = false;
    }

    private RadioButton ThemeRadio(AppTheme theme) => (RadioButton)Controls.Find($"Theme_{theme}", true)[0];

    private RadioButton TapeRadio(TapePlacement placement) => (RadioButton)Controls.Find($"Tape_{placement}", true)[0];

    private RadioButton SizeRadio(UiSize size) => (RadioButton)Controls.Find($"Size_{size}", true)[0];

    private GroupBox MakeGroup(string key, int left, int top, int width, int height)
    {
        var group = new GroupBox
        {
            Left = left,
            Top = top,
            Width = width,
            Height = height
        };
        Register(group, key);
        return group;
    }

    private void Register(Control control, string key)
    {
        control.Text = _text[key];
        _localized.Add((control, key));
    }

    private void AddRadio(GroupBox group, string name, string key, int left, int top, AppTheme theme)
    {
        var radio = new RadioButton { Name = name, Left = left, Top = top, Width = 260, Height = 22 };
        Register(radio, key);
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Theme = theme);
        };
        group.Controls.Add(radio);
    }

    private void AddTapeRadio(GroupBox group, string name, string key, int left, int top, TapePlacement placement)
    {
        var radio = new RadioButton { Name = name, Left = left, Top = top, Width = 110, Height = 22 };
        Register(radio, key);
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Tape = placement);
        };
        group.Controls.Add(radio);
    }

    private void AddSizeRadio(GroupBox group, string name, string key, int left, int top, UiSize size)
    {
        var radio = new RadioButton { Name = name, Left = left, Top = top, Width = 260, Height = 22 };
        Register(radio, key);
        radio.CheckedChanged += (_, _) =>
        {
            if (radio.Checked)
                Update(s => s.Size = size);
        };
        group.Controls.Add(radio);
    }

    private string LanguageLabel(AppLanguage language)
        => language == AppLanguage.Auto ? _text["settings.auto"] : Localization.NativeName(language);

    private void ChangeLanguage()
    {
        if (_loading || _language.SelectedIndex < 0 || _language.SelectedIndex >= Localization.Choices.Count)
            return;

        AppLanguage selected = Localization.Choices[_language.SelectedIndex];
        if (selected == _settings.Language)
            return;

        _settings.Language = selected;
        _text = Localizer.For(selected);
        ApplyTexts();
        _settings.Save(_path);
        _onChanged();
    }

    private void ApplyTexts()
    {
        Text = _text["settings.title"];
        foreach (var (control, key) in _localized)
            control.Text = _text[key];

        if (_language.Items.Count > 0)
            _language.Items[0] = _text["settings.auto"];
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

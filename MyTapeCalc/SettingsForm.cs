namespace CalcTape.App;

/// <summary>Settings dialog. Every change is applied and saved immediately.</summary>
public sealed partial class SettingsForm : Form
{
    private readonly AppSettings _settings;
    private readonly Action _onChanged;
    private readonly string? _path;
    private readonly List<(Control Control, string Key)> _localized = new();
    private Localizer _text;
    private Palette _palette = Palette.Light;
    private bool _loading;

    /// <summary>Designer entry point; the application uses the constructor below.</summary>
    public SettingsForm() : this(new AppSettings(), () => { })
    {
    }

    public SettingsForm(AppSettings settings, Action onChanged, string? path = null)
    {
        _settings = settings;
        _onChanged = onChanged;
        _path = path;

        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime)
            Icon = AppIcon.Create();
        AutoScaleMode = AutoScaleMode.Dpi;

        _text = Localizer.For(settings.Language);
        _loading = true;
        RegisterLocalized();
        ApplyTexts();
        foreach (AppLanguage choice in Localization.Choices)
            _language.Items.Add(LanguageLabel(choice));
        LoadFromSettings();
        ApplyTheme();
    }

    private void RegisterLocalized()
    {
        Register(ThemeGroup, "settings.theme");
        Register(Theme_System, "settings.system");
        Register(Theme_Light, "settings.light");
        Register(Theme_Dark, "settings.dark");

        Register(TapeGroup, "settings.tape");
        Register(Tape_Left, "settings.left");
        Register(Tape_Top, "settings.top");

        Register(SizeGroup, "settings.size");
        Register(Size_Small, "settings.small");
        Register(Size_Medium, "settings.medium");
        Register(Size_Large, "settings.large");

        Register(AlwaysVisible, "settings.alwaysVisible");

        Register(LanguageGroup, "settings.language");

        Register(SpeakResults, "settings.speak");
        Register(CloseSettings, "settings.close");
    }

    private void LoadFromSettings()
    {
        _loading = true;
        ThemeRadio(_settings.Theme).Checked = true;
        TapeRadio(_settings.Tape).Checked = true;
        SizeRadio(_settings.Size).Checked = true;
        AlwaysVisible.Checked = _settings.AlwaysVisible;
        SpeakResults.Checked = _settings.SpeakResults;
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

    private void ThemeCheckedChanged(object? sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } radio)
            return;

        AppTheme theme = radio.Name switch
        {
            "Theme_Light" => AppTheme.Light,
            "Theme_Dark" => AppTheme.Dark,
            _ => AppTheme.System
        };

        Update(s => s.Theme = theme);
    }

    private void TapeCheckedChanged(object? sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } radio)
            return;

        TapePlacement placement = radio.Name == "Tape_Left"
            ? TapePlacement.Left
            : TapePlacement.Top;

        Update(s => s.Tape = placement);
    }

    private void SizeCheckedChanged(object? sender, EventArgs e)
    {
        if (sender is not RadioButton { Checked: true } radio)
            return;

        UiSize size = radio.Name switch
        {
            "Size_Small" => UiSize.Small,
            "Size_Large" => UiSize.Large,
            _ => UiSize.Medium
        };

        Update(s => s.Size = size);
    }

    private void AlwaysVisible_CheckedChanged(object? sender, EventArgs e)
        => Update(s => s.AlwaysVisible = AlwaysVisible.Checked);

    private void SpeakResults_CheckedChanged(object? sender, EventArgs e)
        => Update(s => s.SpeakResults = SpeakResults.Checked);

    private void Language_SelectedIndexChanged(object? sender, EventArgs e) => ChangeLanguage();

    private void Register(Control control, string key)
    {
        control.Text = _text[key];
        _localized.Add((control, key));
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

    private void ApplyTheme()
    {
        _palette = ThemePalette.Resolve(_settings.Theme);
        BackColor = _palette.Form;
        ForeColor = _palette.Text;

        foreach (Control child in Controls)
            ApplyTheme(child, _palette, _palette.Form);
    }

    private static void ApplyTheme(Control control, Palette palette, Color parent)
    {
        switch (control)
        {
            case GroupBox group:
                group.BackColor = palette.Surface;
                group.ForeColor = palette.Text;
                foreach (Control child in group.Controls)
                    ApplyTheme(child, palette, palette.Surface);
                return;

            case Button button:
                button.BackColor = palette.Button;
                button.ForeColor = palette.ButtonText;
                button.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                button.UseVisualStyleBackColor = !palette.IsDark;
                if (palette.IsDark)
                    button.FlatAppearance.BorderColor = palette.Border;
                break;

            case ComboBox combo:
                combo.BackColor = palette.IsDark ? palette.Button : SystemColors.Window;
                combo.ForeColor = palette.IsDark ? palette.Text : SystemColors.WindowText;
                combo.FlatStyle = palette.IsDark ? FlatStyle.Flat : FlatStyle.Standard;
                break;

            default:
                control.BackColor = parent;
                control.ForeColor = palette.Text;
                if (control is RadioButton or CheckBox)
                    ((ButtonBase)control).UseVisualStyleBackColor = !palette.IsDark;
                break;
        }

        foreach (Control child in control.Controls)
            ApplyTheme(child, palette, control.BackColor);
    }

    private void Update(Action<AppSettings> change)
    {
        if (_loading)
            return;

        change(_settings);
        _settings.Save(_path);
        ApplyTheme();
        _onChanged();
    }
}

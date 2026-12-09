using System.ComponentModel;
using System.Media;
using System.Reflection;
using CalcTape.Core;

namespace CalcTape.App;

public sealed partial class MainForm : Form
{
    private static readonly string AppVersion =
        Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "0.0.0";

    private const int BodyPadding = 8;
    private const int SplitGap = 8;
    private const int CalcMinWidth = 250;
    private const int CalcMinHeight = 500;
    private const int TapeMinWidth = 300;
    private const int TapeMinHeight = 150;

    private readonly CalcTapeEngine _engine = new();
    private readonly AppSettings _settings;

    private Palette _palette = Palette.Light;
    private float _scale = 1f;
    private Localizer _text = Localizer.For(AppLanguage.Auto);
    private Font _memoFont = new("Segoe UI", 9F, FontStyle.Italic);

    public MainForm(AppSettings? settings = null)
    {
        _settings = settings ?? AppSettings.Load();

        InitializeComponent();
        if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            Icon = AppIcon.Create();

        ApplySettings();
    }

    public AppSettings Settings => _settings;

    /// <summary>Applies the current settings (theme, language, size, tape placement) to the UI.</summary>
    public void ApplySettings()
    {
        _palette = ResolvePalette();
        _text = Localizer.For(_settings.Language);
        _scale = _settings.Size switch
        {
            UiSize.Small => 0.9f,
            UiSize.Medium => 1f,
            _ => 1.15f
        };

        Text = $"MyTapeCalc {AppVersion}";
        BackColor = _palette.Form;
        ForeColor = _palette.Text;
        MaximizeBox = false;
        TopMost = _settings.AlwaysVisible;
        _memoFont = new Font("Segoe UI", 9F * _scale, FontStyle.Italic);

        ApplyAppearance();
        ApplySizePreset();
        UpdateMinimumSize();
        LayoutBody();
        RefreshUi();
        PerformLayout();
        Update();
    }

    /// <summary>Re-paints the permanent controls with the resolved palette, font scale and language.</summary>
    private void ApplyAppearance()
    {
        SuspendLayout();

        _body.BackColor = _palette.Surface;

        _tapePanel.BackColor = _palette.Surface;
        _tapePanel.ForeColor = _palette.Text;
        _tapePanel.Text = _text["tape.title"];

        _tape.BackColor = _palette.Tape;
        _tape.ForeColor = _palette.Text;
        _tape.Font = new Font("Consolas", 10F * _scale);
        _tapeExpressionColumn.Text = _text["tape.expression"];
        _tapeResultColumn.Text = _text["tape.result"];

        _keypadPanel.BackColor = _palette.Surface;
        _keypadPanel.RowStyles[0].Height = 108F * _scale;

        _displayPanel.BackColor = _palette.Surface;

        _expressionLabel.BackColor = _palette.Surface;
        _expressionLabel.ForeColor = _palette.Muted;
        _expressionLabel.Height = (int)(26 * _scale);
        _expressionLabel.Font = new Font("Consolas", 10F * _scale);

        _display.BackColor = _palette.DisplayBg;
        _display.ForeColor = _palette.DisplayText;
        _display.Font = new Font("Consolas", 26F * _scale, FontStyle.Bold);

        _buttonGrid.BackColor = _palette.Surface;
        foreach (Button button in _buttonGrid.Controls.OfType<Button>())
        {
            bool accent = button.Tag is "div" or "mul" or "sub" or "add" or "equals";
            button.BackColor = accent ? _palette.Accent : _palette.Button;
            button.ForeColor = accent ? _palette.AccentText : _palette.ButtonText;
            button.Font = new Font("Segoe UI", 12F * _scale, FontStyle.Bold);
            button.FlatAppearance.BorderColor = _palette.Border;
            button.UseVisualStyleBackColor = false;
        }

        Key_memo.Text = _text["key.memo"];
        Key_subtotal.Text = _text["key.subtotal"];

        _status.BackColor = _palette.MenuBg;
        _status.ForeColor = _palette.Text;
        _statusLabel.ForeColor = _palette.Text;
        _grandTotalLabel.ForeColor = _palette.Text;

        _menu.BackColor = _palette.MenuBg;
        _menu.ForeColor = _palette.Text;
        _menu.Renderer = IsDark
            ? new ToolStripProfessionalRenderer(new PaletteColorTable(_palette))
            : new ToolStripProfessionalRenderer();

        if (IsDark)
            ApplyMenuColors(_menu);

        ApplyMenuTexts();

        ResumeLayout();
    }

    private void ApplyMenuTexts()
    {
        MenuFile.Text = _text["menu.file"];
        MenuSave.Text = _text["menu.save"];
        MenuCopy.Text = _text["menu.copy"];
        MenuExit.Text = _text["menu.exit"];

        MenuEdit.Text = _text["menu.edit"];
        MenuClearTape.Text = _text["menu.clear"];
        MenuAddMemo.Text = _text["menu.memo"];
        MenuSettings.Text = _text["menu.settings"];

        MenuHelp.Text = _text["menu.help"];
        MenuAbout.Text = _text["menu.about"];
    }

    private void ApplyMenuColors(ToolStrip strip)
    {
        strip.BackColor = _palette.MenuBg;
        strip.ForeColor = _palette.Text;

        foreach (ToolStripItem item in strip.Items)
        {
            item.BackColor = _palette.MenuBg;
            item.ForeColor = _palette.Text;

            if (item is ToolStripMenuItem menuItem)
            {
                foreach (ToolStripItem child in menuItem.DropDownItems)
                {
                    child.BackColor = _palette.MenuBg;
                    child.ForeColor = _palette.Text;
                }
            }
        }
    }

    /// <summary>The Size setting picks the calculator width; its height is always 2× the width.</summary>
    private void ApplySizePreset()
    {
        int calcWidth = _settings.Size switch
        {
            UiSize.Small => CalcMinWidth,
            UiSize.Medium => 300,
            _ => 350
        };
        int calcHeight = calcWidth * 2;
        int chromeHeight = _menu.Height + _status.Height;
        int frame = BodyPadding * 2;

        ClientSize = _settings.Tape == TapePlacement.Top
            ? new Size(frame + calcWidth, frame + TapeMinHeight + SplitGap + calcHeight + chromeHeight)
            : new Size(frame + TapeMinWidth + SplitGap + calcWidth, frame + calcHeight + chromeHeight);
    }

    private void UpdateMinimumSize()
    {
        if (!IsHandleCreated)
            return;

        int chromeHeight = _menu.Height + _status.Height;
        int frame = BodyPadding * 2;
        Size bodyMin = _settings.Tape == TapePlacement.Top
            ? new Size(frame + CalcMinWidth, frame + TapeMinHeight + SplitGap + CalcMinHeight)
            : new Size(frame + TapeMinWidth + SplitGap + CalcMinWidth, frame + CalcMinHeight);
        Size clientMin = new(bodyMin.Width, bodyMin.Height + chromeHeight);

        int borderWidth = Math.Max(0, Width - ClientSize.Width);
        int borderHeight = Math.Max(0, Height - ClientSize.Height);
        MinimumSize = new Size(clientMin.Width + borderWidth, clientMin.Height + borderHeight);

        if (ClientSize.Width < clientMin.Width || ClientSize.Height < clientMin.Height)
        {
            ClientSize = new Size(
                Math.Max(ClientSize.Width, clientMin.Width),
                Math.Max(ClientSize.Height, clientMin.Height));
        }
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        UpdateMinimumSize();
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_SYSCOMMAND = 0x0112;
        const int SC_MAXIMIZE = 0xF030;

        if (m.Msg == WM_SYSCOMMAND && (m.WParam.ToInt32() & 0xFFF0) == SC_MAXIMIZE)
            return;

        base.WndProc(ref m);
    }

    /// <summary>
    /// Places the tape and the calculator. The calculator always keeps a 1:2 width:height
    /// ratio (minimum 250×500); the tape takes the remaining space with a minimum of
    /// 300×calcHeight when on the left, or 150 pixels tall when on top.
    /// </summary>
    private void LayoutBody()
    {
        if (_body is null || _body.IsDisposed)
            return;

        Rectangle area = _body.DisplayRectangle;
        if (area.Width <= 0 || area.Height <= 0)
            return;

        if (_settings.Tape == TapePlacement.Top)
        {
            int fitWidth = (area.Height - TapeMinHeight - SplitGap) / 2;
            int calcWidth = Math.Max(CalcMinWidth, Math.Min(area.Width, fitWidth));
            int calcHeight = calcWidth * 2;
            int tapeHeight = Math.Max(TapeMinHeight, area.Height - calcHeight - SplitGap);
            int left = area.X + Math.Max(0, (area.Width - calcWidth) / 2);
            int top = area.Y + Math.Max(0, (area.Height - tapeHeight - SplitGap - calcHeight) / 2);

            _tapePanel.SetBounds(area.X, top, area.Width, tapeHeight);
            _keypadPanel.SetBounds(left, top + tapeHeight + SplitGap, calcWidth, calcHeight);
            return;
        }

        int height = Math.Max(CalcMinHeight, area.Height);
        int width = height / 2;
        int maxWidth = area.Width - TapeMinWidth - SplitGap;

        if (width > maxWidth)
        {
            width = Math.Max(CalcMinWidth, maxWidth);
            height = width * 2;
        }

        int tapeWidth = Math.Max(TapeMinWidth, area.Width - width - SplitGap);
        int calcTop = area.Y + Math.Max(0, (area.Height - height) / 2);

        _tapePanel.SetBounds(area.X, calcTop, tapeWidth, height);
        _keypadPanel.SetBounds(area.X + tapeWidth + SplitGap, calcTop, width, height);
    }

    private void RootLayout_Resize(object? sender, EventArgs e) => LayoutBody();

    private void TapeList_Resize(object? sender, EventArgs e)
        => _tape.Columns[0].Width = Math.Max(120, _tape.ClientSize.Width - _tape.Columns[1].Width - 4);

    private bool IsDark => _palette.IsDark;

    private Palette ResolvePalette() => ThemePalette.Resolve(_settings.Theme);

    private void KeypadClick(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: string tag })
            Execute(tag);
    }

    /// <summary>Single entry point for keypad buttons and keyboard input.</summary>
    private void Execute(string tag)
    {
        try
        {
            switch (tag)
            {
                case "back": _engine.Backspace(); break;
                case "ce": _engine.ClearEntry(); break;
                case "clear": DoClearAll(); return;
                case "percent": _engine.PressPercent(); break;
                case "equals": _engine.PressEquals(); break;
                case "add": _engine.PressOperator(TapeOperation.Add); break;
                case "sub": _engine.PressOperator(TapeOperation.Subtract); break;
                case "mul": _engine.PressOperator(TapeOperation.Multiply); break;
                case "div": _engine.PressOperator(TapeOperation.Divide); break;
                case "sign": _engine.ToggleSign(); break;
                case "open": _engine.OpenParenthesis(); break;
                case "close": _engine.CloseParenthesis(); break;
                case "memo": AddMemoDialog(); return;
                case "subtotal": _engine.PressSubtotal(); break;
                case "gt": _engine.AddGrandTotal(); break;
                case ".": _engine.InputDecimalSeparator(); break;
                default:
                    if (tag.Length == 1 && char.IsDigit(tag[0]))
                        _engine.InputDigit(tag[0]);
                    else
                        return;
                    break;
            }
        }
        catch (DivideByZeroException)
        {
            SetStatus(_text["status.divideByZero"]);
            SystemSounds.Beep.Play();
            return;
        }
        catch (OverflowException)
        {
            SetStatus(_text["status.tooLarge"]);
            SystemSounds.Beep.Play();
            return;
        }

        RefreshUi();

        if (_settings.SpeakResults && (tag is "equals" or "subtotal" or "gt"))
            Speech.Speak(_engine.Display, _text.Language);
    }

    private void ShowSettings()
    {
        using var dialog = new SettingsForm(_settings, ApplySettings);
        dialog.ShowDialog(this);
        ApplySettings();
    }

    private void MenuSave_Click(object? sender, EventArgs e) => SaveTape();

    private void MenuCopy_Click(object? sender, EventArgs e) => CopyTape();

    private void MenuExit_Click(object? sender, EventArgs e) => Close();

    private void MenuClearTape_Click(object? sender, EventArgs e) => DoClearAll();

    private void MenuAddMemo_Click(object? sender, EventArgs e) => AddMemoDialog();

    private void MenuSettings_Click(object? sender, EventArgs e) => ShowSettings();

    private void MenuAbout_Click(object? sender, EventArgs e) => ShowAbout();

    private void DoClearAll()
    {
        _engine.ClearAll();
        RefreshUi();
        SetStatus(_text["status.tapeCleared"]);
    }

    private void AddMemoDialog()
    {
        string? text = PromptForText(_text["memo.title"], _text["memo.label"]);
        if (text is null || string.IsNullOrWhiteSpace(text))
            return;

        _engine.AddMemo(text);
        RefreshUi();
    }

    private void SaveTape()
    {
        using var dialog = new SaveFileDialog
        {
            Title = _text["save.title"],
            Filter = _text["save.filter"],
            FileName = $"tape-{DateTime.Now:yyyyMMdd-HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            File.WriteAllText(dialog.FileName, BuildTapeText());
            SetStatus(string.Format(_text["status.saved"], Path.GetFileName(dialog.FileName)));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, ex.Message, _text["save.title"], MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void CopyTape()
    {
        if (_engine.Lines.Count == 0)
        {
            SetStatus(_text["status.nothingToCopy"]);
            return;
        }

        Clipboard.SetText(BuildTapeText());
        SetStatus(_text["status.tapeCopied"]);
    }

    private string BuildTapeText()
    {
        var lines = _engine.Lines.Select(line => line.Result is null
            ? line.Expression
            : $"{line.Expression} = {CalcTapeEngine.Format(line.Result.Value)}");

        return string.Join(Environment.NewLine, new[]
        {
            $"MyTapeCalc {AppVersion} - {DateTime.Now:yyyy-MM-dd HH:mm}",
            new string('-', 40)
        }.Concat(lines).Concat(new[]
        {
            new string('-', 40),
            string.Format(_text["tape.grandTotal"], CalcTapeEngine.Format(_engine.GrandTotal))
        }));
    }

    /// <summary>Text shown by Help &gt; About, localized for the current language.</summary>
    public string AboutText => string.Format(_text["about.body"], AppVersion, Environment.Version);

    private void ShowAbout()
    {
        MessageBox.Show(
            this,
            AboutText,
            _text["about.title"],
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private string? PromptForText(string title, string label)
    {
        using var dialog = new Form
        {
            Text = title,
            Icon = AppIcon.Create(),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(360, 110),
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false
        };

        var input = new TextBox { Left = 12, Top = 34, Width = 336, MaxLength = 200 };
        var prompt = new Label { Text = label, Left = 12, Top = 12, AutoSize = true };
        var ok = new Button { Text = _text["dialog.ok"], DialogResult = DialogResult.OK, Left = 192, Top = 70, Width = 75 };
        var cancel = new Button { Text = _text["dialog.cancel"], DialogResult = DialogResult.Cancel, Left = 273, Top = 70, Width = 75 };

        dialog.Controls.AddRange(new Control[] { prompt, input, ok, cancel });
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;

        return dialog.ShowDialog(this) == DialogResult.OK ? input.Text : null;
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        string? tag = e.KeyCode switch
        {
            >= Keys.D0 and <= Keys.D9 => ((char)('0' + (e.KeyCode - Keys.D0))).ToString(),
            >= Keys.NumPad0 and <= Keys.NumPad9 => ((char)('0' + (e.KeyCode - Keys.NumPad0))).ToString(),
            Keys.Add => "add",
            Keys.Subtract or Keys.OemMinus => "sub",
            Keys.Multiply => "mul",
            Keys.Divide or Keys.OemQuestion => "div",
            Keys.Oemplus => e.Shift ? "add" : "equals",
            Keys.Enter => "equals",
            Keys.Back => "back",
            Keys.Delete => "ce",
            Keys.Escape => "clear",
            Keys.OemPeriod or Keys.Oemcomma or Keys.Decimal => ".",
            _ => null
        };

        // ABNT2/US keyboards: "*" is Shift+8, "%" is Shift+5, "(" / ")" are Shift+9 / Shift+0.
        if (e.Shift)
        {
            tag = e.KeyCode switch
            {
                Keys.D8 => "mul",
                Keys.D5 => "percent",
                Keys.D9 => "open",
                Keys.D0 => "close",
                _ => tag
            };
        }

        if (tag is null)
            return;

        if (tag is "equals" or "add" or "sub" or "mul" or "div")
            e.SuppressKeyPress = true;

        Execute(tag);
    }

    private void RefreshUi()
    {
        _display.Text = _engine.Display;
        _expressionLabel.Text = new string('(', _engine.GroupDepth) + _engine.Expression;

        _tape.BeginUpdate();
        _tape.Items.Clear();
        for (int i = 0; i < _engine.Lines.Count; i++)
        {
            TapeLine line = _engine.Lines[i];
            var item = new ListViewItem(line.Expression)
            {
                BackColor = i % 2 == 0 ? _palette.Tape : _palette.TapeAlt,
                ForeColor = _palette.Text,
                UseItemStyleForSubItems = true
            };

            if (line.Result is { } result)
            {
                item.SubItems.Add(CalcTapeEngine.Format(result));
            }
            else
            {
                item.SubItems.Add(string.Empty);
                item.Font = _memoFont;
                item.ForeColor = _palette.Muted;
            }

            _tape.Items.Add(item);
        }

        if (_tape.Items.Count > 0)
            _tape.EnsureVisible(_tape.Items.Count - 1);

        _tape.EndUpdate();
        _grandTotalLabel.Text = $"GT: {CalcTapeEngine.Format(_engine.GrandTotal)}";
        SetStatus(_engine.PendingOperation is { } pending
            ? string.Format(_text["status.pending"], pending.Symbol())
            : _text["status.ready"]);
    }

    private void SetStatus(string text) => _statusLabel.Text = text;

    private sealed class PaletteColorTable : ProfessionalColorTable
    {
        private readonly Palette _palette;

        public PaletteColorTable(Palette palette) => _palette = palette;

        public override Color ToolStripDropDownBackground => _palette.MenuBg;
        public override Color MenuItemSelected => _palette.Accent;
        public override Color MenuItemSelectedGradientBegin => _palette.Accent;
        public override Color MenuItemSelectedGradientEnd => _palette.Accent;
        public override Color MenuItemBorder => _palette.Accent;
        public override Color ToolStripGradientBegin => _palette.MenuBg;
        public override Color ToolStripGradientMiddle => _palette.MenuBg;
        public override Color ToolStripGradientEnd => _palette.MenuBg;
        public override Color ImageMarginGradientBegin => _palette.MenuBg;
        public override Color ImageMarginGradientMiddle => _palette.MenuBg;
        public override Color ImageMarginGradientEnd => _palette.MenuBg;
        public override Color CheckBackground => _palette.Accent;
        public override Color CheckSelectedBackground => _palette.Accent;
    }
}

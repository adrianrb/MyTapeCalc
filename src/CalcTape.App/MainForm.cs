using System.Media;
using System.Reflection;
using CalcTape.Core;
using Microsoft.Win32;

namespace CalcTape.App;

public sealed class MainForm : Form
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

    private Panel? _body;
    private Control? _tapeHost;
    private Control? _keypadHost;
    private MenuStrip? _menu;
    private StatusStrip? _status;

    private ListView _tape = new();
    private TextBox _display = new();
    private Label _expressionLabel = new();
    private ToolStripStatusLabel _statusLabel = new();
    private ToolStripStatusLabel _grandTotalLabel = new();
    private Font _memoFont = new("Segoe UI", 9F, FontStyle.Italic);

    public MainForm(AppSettings? settings = null)
    {
        _settings = settings ?? AppSettings.Load();

        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;
        Font = new Font("Segoe UI", 9F);
        Icon = AppIcon.Create();

        BuildUi();
    }

    public AppSettings Settings => _settings;

    /// <summary>Recreates the UI from the current settings (theme, tape placement, size).</summary>
    public void ApplySettings()
    {
        BuildUi();
        UpdateMinimumSize();
        this.PerformLayout();
        this.Update();
    }

    private void BuildUi()
    {
        SuspendLayout();

        foreach (Control control in Controls.Cast<Control>().ToArray())
        {
            Controls.Remove(control);
            control.Dispose();
        }

        _body = null;
        _tapeHost = null;
        _keypadHost = null;
        _menu = null;
        _status = null;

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

        _body = (Panel)BuildBody();
        Controls.Add(_body);
        _status = (StatusStrip)BuildStatusBar();
        Controls.Add(_status);
        _menu = BuildMenu();
        Controls.Add(_menu);
        MainMenuStrip = _menu;

        ResumeLayout();
        ApplySizePreset();
        UpdateMinimumSize();
        LayoutBody();
        RefreshUi();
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
        int chromeHeight = (_menu?.Height ?? 0) + (_status?.Height ?? 0);
        int frame = BodyPadding * 2;

        ClientSize = _settings.Tape == TapePlacement.Top
            ? new Size(frame + calcWidth, frame + TapeMinHeight + SplitGap + calcHeight + chromeHeight)
            : new Size(frame + TapeMinWidth + SplitGap + calcWidth, frame + calcHeight + chromeHeight);
    }

    private void UpdateMinimumSize()
    {
        if (!IsHandleCreated || _body is null)
            return;

        int chromeHeight = (_menu?.Height ?? 0) + (_status?.Height ?? 0);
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

    private Control BuildBody()
    {
        bool tapeOnTop = _settings.Tape == TapePlacement.Top;

        var root = new Panel
        {
            Name = "RootLayout",
            Dock = DockStyle.Fill,
            BackColor = _palette.Surface,
            Padding = new Padding(BodyPadding)
        };

        _tapeHost = BuildTapePanel(top: tapeOnTop);
        _keypadHost = BuildKeypadPanel();
        root.Controls.Add(_tapeHost);
        root.Controls.Add(_keypadHost);
        root.Resize += (_, _) => LayoutBody();

        return root;
    }

    /// <summary>
    /// Places the tape and the calculator. The calculator always keeps a 1:2 width:height
    /// ratio (minimum 250×500); the tape takes the remaining space with a minimum of
    /// 300×calcHeight when on the left, or 150 pixels tall when on top.
    /// </summary>
    private void LayoutBody()
    {
        if (_body is null || _body.IsDisposed || _tapeHost is null || _keypadHost is null)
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

            _tapeHost.SetBounds(area.X, top, area.Width, tapeHeight);
            _keypadHost.SetBounds(left, top + tapeHeight + SplitGap, calcWidth, calcHeight);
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

        _tapeHost.SetBounds(area.X, calcTop, tapeWidth, height);
        _keypadHost.SetBounds(area.X + tapeWidth + SplitGap, calcTop, width, height);
    }

    private Control BuildTapePanel(bool top)
    {
        var panel = new GroupBox
        {
            Name = "TapePanel",
            Text = _text["tape.title"],
            Padding = new Padding(8),
            BackColor = _palette.Surface,
            ForeColor = _palette.Text
        };

        _tape = new ListView
        {
            Name = "TapeList",
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            GridLines = false,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            MultiSelect = false,
            HideSelection = false,
            BackColor = _palette.Tape,
            ForeColor = _palette.Text,
            Font = new Font("Consolas", 10F * _scale)
        };
        _tape.Columns.Add(_text["tape.expression"], 300);
        _tape.Columns.Add(_text["tape.result"], 120, HorizontalAlignment.Right);
        _tape.Resize += (_, _) =>
        {
            _tape.Columns[0].Width = Math.Max(120, _tape.ClientSize.Width - _tape.Columns[1].Width - 4);
        };

        panel.Controls.Add(_tape);
        return panel;
    }

    private Control BuildKeypadPanel()
    {
        var panel = new TableLayoutPanel
        {
            Name = "KeypadPanel",
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0),
            BackColor = _palette.Surface
        };
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 108f * _scale));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        panel.Controls.Add(BuildDisplayPanel(), 0, 0);
        panel.Controls.Add(BuildButtons(), 0, 1);
        return panel;
    }

    private Control BuildDisplayPanel()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = _palette.Surface,
            Padding = new Padding(0, 0, 0, 8)
        };

        _expressionLabel = new Label
        {
            Name = "ExpressionLabel",
            Dock = DockStyle.Top,
            Height = (int)(26 * _scale),
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = _palette.Muted,
            BackColor = _palette.Surface,
            Font = new Font("Consolas", 10F * _scale)
        };

        _display = new TextBox
        {
            Name = "Display",
            Dock = DockStyle.Fill,
            ReadOnly = true,
            TabStop = false,
            TextAlign = HorizontalAlignment.Right,
            Font = new Font("Consolas", 26F * _scale, FontStyle.Bold),
            ForeColor = _palette.DisplayText,
            BackColor = _palette.DisplayBg,
            BorderStyle = BorderStyle.FixedSingle
        };

        panel.Controls.Add(_display);
        panel.Controls.Add(_expressionLabel);
        return panel;
    }

    private Control BuildButtons()
    {
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 7,
            BackColor = _palette.Surface
        };
        for (int i = 0; i < 4; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        for (int i = 0; i < 7; i++)
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / 7));

        (string Text, string Tag, bool Accent, int Row, int Column, int Span)[] buttons =
        {
            ("\u2190", "back", false, 0, 0, 1), ("CE", "ce", false, 0, 1, 1), ("C", "clear", false, 0, 2, 1), ("%", "percent", false, 0, 3, 1),
            ("(", "open", false, 1, 0, 1), (")", "close", false, 1, 1, 1), ("\u00f7", "div", true, 1, 2, 1), ("\u00d7", "mul", true, 1, 3, 1),
            ("7", "7", false, 2, 0, 1), ("8", "8", false, 2, 1, 1), ("9", "9", false, 2, 2, 1), ("\u2212", "sub", true, 2, 3, 1),
            ("4", "4", false, 3, 0, 1), ("5", "5", false, 3, 1, 1), ("6", "6", false, 3, 2, 1), ("+", "add", true, 3, 3, 1),
            ("1", "1", false, 4, 0, 1), ("2", "2", false, 4, 1, 1), ("3", "3", false, 4, 2, 1), ("=", "equals", true, 4, 3, 1),
            ("0", "0", false, 5, 0, 1), (".", ".", false, 5, 1, 1), ("\u00b1", "sign", false, 5, 2, 1), ("GT", "gt", false, 5, 3, 1),
            (_text["key.memo"], "memo", false, 6, 0, 2), (_text["key.subtotal"], "subtotal", false, 6, 2, 2)
        };

        foreach (var (text, tag, accent, row, column, span) in buttons)
        {
            var button = new Button
            {
                Text = text,
                Tag = tag,
                Name = "Key_" + tag,
                Dock = DockStyle.Fill,
                Margin = new Padding(3),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F * _scale, FontStyle.Bold),
                BackColor = accent ? _palette.Accent : _palette.Button,
                ForeColor = accent ? _palette.AccentText : _palette.ButtonText,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = _palette.Border;
            button.Click += KeypadClick;
            grid.Controls.Add(button, column, row);
            if (span > 1)
                grid.SetColumnSpan(button, span);
        }

        return grid;
    }

    private Control BuildStatusBar()
    {
        var strip = new StatusStrip
        {
            SizingGrip = false,
            BackColor = _palette.MenuBg,
            ForeColor = _palette.Text,
            RenderMode = ToolStripRenderMode.System
        };

        _statusLabel = new ToolStripStatusLabel
        {
            Name = "StatusLabel",
            Spring = true,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = _palette.Text
        };

        _grandTotalLabel = new ToolStripStatusLabel
        {
            Name = "GrandTotalLabel",
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = _palette.Text
        };

        strip.Items.Add(_statusLabel);
        strip.Items.Add(_grandTotalLabel);
        return strip;
    }

    private MenuStrip BuildMenu()
    {
        var menu = new MenuStrip
        {
            BackColor = _palette.MenuBg,
            ForeColor = _palette.Text,
            Renderer = new ToolStripProfessionalRenderer(new PaletteColorTable(_palette))
        };

        var file = new ToolStripMenuItem(_text["menu.file"]) { Name = "MenuFile" };
        file.DropDownItems.Add(new ToolStripMenuItem(_text["menu.save"], null, (_, _) => SaveTape()) { Name = "MenuSave", ShortcutKeys = Keys.Control | Keys.S });
        file.DropDownItems.Add(new ToolStripMenuItem(_text["menu.copy"], null, (_, _) => CopyTape()) { Name = "MenuCopy", ShortcutKeys = Keys.Control | Keys.C });
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(new ToolStripMenuItem(_text["menu.exit"], null, (_, _) => Close()) { Name = "MenuExit" });

        var edit = new ToolStripMenuItem(_text["menu.edit"]) { Name = "MenuEdit" };
        edit.DropDownItems.Add(new ToolStripMenuItem(_text["menu.clear"], null, (_, _) => DoClearAll()) { Name = "MenuClearTape", ShortcutKeys = Keys.Control | Keys.Delete });
        edit.DropDownItems.Add(new ToolStripMenuItem(_text["menu.memo"], null, (_, _) => AddMemoDialog()) { Name = "MenuAddMemo", ShortcutKeys = Keys.Control | Keys.M });
        edit.DropDownItems.Add(new ToolStripSeparator());
        edit.DropDownItems.Add(new ToolStripMenuItem(_text["menu.settings"], null, (_, _) => ShowSettings())
        {
            Name = "MenuSettings",
            ShortcutKeys = Keys.Control | Keys.Oemcomma,
            ShortcutKeyDisplayString = "Ctrl+,"
        });

        var help = new ToolStripMenuItem(_text["menu.help"]) { Name = "MenuHelp" };
        help.DropDownItems.Add(new ToolStripMenuItem(_text["menu.about"], null, (_, _) => ShowAbout()) { Name = "MenuAbout" });

        menu.Items.Add(file);
        menu.Items.Add(edit);
        menu.Items.Add(help);

        if (IsDark)
            ApplyMenuColors(menu);
        else
            menu.Renderer = new ToolStripProfessionalRenderer();

        return menu;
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

    private bool IsDark => _palette.IsDark;

    private Palette ResolvePalette()
    {
        bool dark = _settings.Theme switch
        {
            AppTheme.Dark => true,
            AppTheme.Light => false,
            _ => !SystemUsesLightTheme()
        };

        return dark ? Palette.Dark : Palette.Light;
    }

    private static bool SystemUsesLightTheme()
    {
        try
        {
            object? value = Registry.GetValue(
                @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                "AppsUseLightTheme",
                1);

            return value is not int theme || theme != 0;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
            return true;
        }
    }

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

    private void DoClearAll()
    {
        _engine.ClearAll();
        RefreshUi();
        SetStatus(_text["status.tapeCleared"]);
    }

    private void AddMemoDialog()
    {
        string? text = PromptForText(_text["memo.title"], _text["memo.label"]);
        if (string.IsNullOrWhiteSpace(text))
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

    private sealed record Palette(
        bool IsDark,
        Color Form,
        Color Surface,
        Color Text,
        Color Muted,
        Color Button,
        Color ButtonText,
        Color Accent,
        Color AccentText,
        Color Tape,
        Color TapeAlt,
        Color DisplayBg,
        Color DisplayText,
        Color Border,
        Color MenuBg)
    {
        public static Palette Light { get; } = new(
            IsDark: false,
            Form: Color.White,
            Surface: Color.White,
            Text: Color.FromArgb(40, 40, 40),
            Muted: Color.FromArgb(110, 110, 110),
            Button: Color.FromArgb(245, 245, 245),
            ButtonText: Color.FromArgb(40, 40, 40),
            Accent: Color.FromArgb(43, 93, 138),
            AccentText: Color.White,
            Tape: Color.FromArgb(250, 250, 247),
            TapeAlt: Color.FromArgb(243, 243, 238),
            DisplayBg: Color.FromArgb(245, 249, 252),
            DisplayText: Color.FromArgb(43, 93, 138),
            Border: Color.FromArgb(214, 219, 226),
            MenuBg: Color.FromArgb(247, 247, 247));

        public static Palette Dark { get; } = new(
            IsDark: true,
            Form: Color.FromArgb(30, 31, 34),
            Surface: Color.FromArgb(38, 39, 43),
            Text: Color.FromArgb(233, 234, 236),
            Muted: Color.FromArgb(164, 167, 173),
            Button: Color.FromArgb(52, 54, 60),
            ButtonText: Color.FromArgb(233, 234, 236),
            Accent: Color.FromArgb(63, 124, 173),
            AccentText: Color.White,
            Tape: Color.FromArgb(27, 28, 31),
            TapeAlt: Color.FromArgb(35, 36, 40),
            DisplayBg: Color.FromArgb(18, 19, 22),
            DisplayText: Color.FromArgb(127, 176, 212),
            Border: Color.FromArgb(58, 61, 68),
            MenuBg: Color.FromArgb(38, 39, 43));
    }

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

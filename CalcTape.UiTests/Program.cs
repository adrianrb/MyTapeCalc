using System.Reflection;
using CalcTape.App;

namespace CalcTape.UiTests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    [STAThread]
    private static int Main()
    {
        using var form = new MainForm(new AppSettings { Language = AppLanguage.English, Size = UiSize.Medium });

        VersionInTitle(form);
        AddTwoNumbers(form);
        ClearTape(form);
        Multiply(form);
        DivideByZero(form);
        KeyboardInput(form);
        SubtotalAndGrandTotal(form);
        ChainAfterEquals(form);
        ExpressionLabelHasSingleOperator(form);
        ConsecutiveOperators(form);
        BackspaceOperator(form);
        KeyboardMultiply(form);
        KeyboardComma(form);
        ParenthesesButtons(form);
        ParenthesesKeyboard(form);
        ParenthesesAutoClose(form);
        SettingsPersistence();
        SettingsDialog();
        SettingsDialogThemes();
        DarkThemeApplied();
        TapeOnTopApplied();
        LightThemeApplied();
        LiveSettingsApply();
        LanguageApplied();
        FormIcon(form);
        MaximizeDisabled(form);
        CalcRatioAfterResize();
        MinimumSizes();
        SettingsMenuEntry(form);
        AboutText(form);

        Console.WriteLine();
        Console.WriteLine($"{_passed} passed, {_failed} failed");
        return _failed == 0 ? 0 : 1;
    }

    private static void VersionInTitle(MainForm form)
        => Assert("title contains version", true,
            System.Text.RegularExpressions.Regex.IsMatch(form.Text, @"^MyTapeCalc \d+\.\d+\.\d+$"));

    private static void AddTwoNumbers(MainForm form)
    {
        Click(form, "clear");
        Click(form, "1");
        Click(form, "2");
        Click(form, "add");
        Click(form, "8");
        Click(form, "equals");

        Assert("display 20.00", "20.00", Text(form, "Display"));
        Assert("two tape lines", 2, List(form).Items.Count);
        Assert("last result column", "20.00", List(form).Items[^1].SubItems[1].Text);
        Assert("expression column", "12 + 8", List(form).Items[^1].Text);
    }

    private static void ClearTape(MainForm form)
    {
        Click(form, "clear");
        Assert("clear empties tape", 0, List(form).Items.Count);
        Assert("clear resets display", "0", Text(form, "Display"));
    }

    private static void Multiply(MainForm form)
    {
        Click(form, "4");
        Click(form, "mul");
        Click(form, "5");
        Click(form, "equals");
        Assert("4 x 5", "20.00", Text(form, "Display"));
    }

    private static void DivideByZero(MainForm form)
    {
        Click(form, "clear");
        Click(form, "1");
        Click(form, "div");
        Click(form, "0");
        Click(form, "equals");

        Assert("division by zero is handled", "Cannot divide by zero", Status(form, "StatusLabel"));
        Assert("division by zero keeps the operator line", 1, List(form).Items.Count);
        Assert("division by zero keeps the entry", "0", Text(form, "Display"));
    }

    private static void KeyboardInput(MainForm form)
    {
        Click(form, "clear");
        SendKeys(form, Keys.D9);
        SendKeys(form, Keys.Oemplus, Keys.Shift);
        SendKeys(form, Keys.D1, Keys.Shift);
        SendKeys(form, Keys.Enter);

        Assert("keyboard 9 + =", "10.00", Text(form, "Display"));
    }

    private static void SubtotalAndGrandTotal(MainForm form)
    {
        Click(form, "subtotal");
        Click(form, "gt");

        var items = List(form).Items;
        Assert("subtotal line added", "Subtotal", items[^2].Text);
        Assert("grand total line added", "Grand total", items[^1].Text);
        Assert("grand total value", "10.00", items[^1].SubItems[1].Text);
    }

    private static void ChainAfterEquals(MainForm form)
    {
        Click(form, "clear");
        Click(form, "4");
        Click(form, "mul");
        Click(form, "5");
        Click(form, "equals");
        Click(form, "add");
        ClickDigits(form, "13");
        Click(form, "equals");

        Assert("4*5=+13= display", "33.00", Text(form, "Display"));
        Assert("4*5=+13= tape lines", 4, List(form).Items.Count);
        Assert("4*5=+13= last expression", "20.00 + 13", List(form).Items[^1].Text);
        Assert("4*5=+13= last result", "33.00", List(form).Items[^1].SubItems[1].Text);
        Assert("4*5=+13= expression label", "20.00 + 13", Text(form, "ExpressionLabel"));
        Assert("4*5=+13= grand total", "GT: 53.00", Status(form, "GrandTotalLabel"));
        AssertNoDuplicateOperators(form);
    }

    private static void ExpressionLabelHasSingleOperator(MainForm form)
    {
        Click(form, "clear");
        Click(form, "7");
        Click(form, "add");

        Assert("label after operator", "7 +", Text(form, "ExpressionLabel"));
    }

    private static void ConsecutiveOperators(MainForm form)
    {
        Click(form, "clear");
        Click(form, "2");
        Click(form, "add");
        Click(form, "add");
        Click(form, "3");
        Click(form, "equals");

        Assert("2++3= display", "5.00", Text(form, "Display"));
        Assert("2++3= last expression", "2 + 3", List(form).Items[^1].Text);

        Click(form, "clear");
        Click(form, "2");
        Click(form, "mul");
        Click(form, "mul");
        Click(form, "3");
        Click(form, "equals");

        Assert("2**3= display", "6.00", Text(form, "Display"));
        Assert("2**3= last expression", "2 * 3", List(form).Items[^1].Text);
        AssertNoDuplicateOperators(form);
    }

    private static void BackspaceOperator(MainForm form)
    {
        Click(form, "clear");
        ClickDigits(form, "12");
        Click(form, "add");
        Assert("pending operator status", "Pending: +", Status(form, "StatusLabel"));
        Assert("operator line recorded", "12 +", List(form).Items[^1].Text);

        Click(form, "back");

        Assert("backspace removes pending operator", "12", List(form).Items[^1].Text);
        Assert("backspace clears pending status", "Ready", Status(form, "StatusLabel"));
        Assert("backspace keeps value", "12.00", Text(form, "Display"));
        Assert("backspace keeps expression", "12", Text(form, "ExpressionLabel"));

        Click(form, "3");
        Click(form, "equals");
        Assert("digit after removed operator starts a new value", "3.00", Text(form, "Display"));
    }

    private static void KeyboardMultiply(MainForm form)
    {
        Click(form, "clear");
        SendKeys(form, Keys.D4);
        SendKeys(form, Keys.D8, Keys.Shift);
        SendKeys(form, Keys.D5);
        SendKeys(form, Keys.Enter);

        Assert("keyboard 4*5=", "20.00", Text(form, "Display"));
        Assert("keyboard * recorded", "4 * 5", List(form).Items[^1].Text);
    }

    private static void KeyboardComma(MainForm form)
    {
        Click(form, "clear");
        SendKeys(form, Keys.D1);
        SendKeys(form, Keys.Oemcomma);
        SendKeys(form, Keys.D5);
        SendKeys(form, Keys.Enter);

        Assert("keyboard comma decimal", "1.50", Text(form, "Display"));
    }

    private static void ParenthesesButtons(MainForm form)
    {
        Click(form, "clear");
        Click(form, "open");
        Assert("label shows open group", "(", Text(form, "ExpressionLabel"));
        Click(form, "2");
        Click(form, "add");
        Click(form, "3");
        Click(form, "close");
        Assert("group entry display", "5", Text(form, "Display"));
        Click(form, "mul");
        Click(form, "4");
        Click(form, "equals");

        Assert("(2+3)*4 display", "20.00", Text(form, "Display"));
        Assert("(2+3)*4 expression", "(2 + 3) * 4", List(form).Items[^1].Text);
        AssertNoDuplicateOperators(form);

        Click(form, "clear");
        Click(form, "open");
        Click(form, "open");
        Click(form, "2");
        Click(form, "add");
        Click(form, "3");
        Click(form, "close");
        Click(form, "add");
        Click(form, "4");
        Click(form, "close");
        Click(form, "equals");

        Assert("nested groups display", "9.00", Text(form, "Display"));
        Assert("nested groups expression", "((2 + 3) + 4)", List(form).Items[^1].Text);
    }

    private static void ParenthesesKeyboard(MainForm form)
    {
        Click(form, "clear");
        SendKeys(form, Keys.D9, Keys.Shift);
        SendKeys(form, Keys.D2);
        SendKeys(form, Keys.Oemplus, Keys.Shift);
        SendKeys(form, Keys.D3);
        SendKeys(form, Keys.D0, Keys.Shift);
        SendKeys(form, Keys.D8, Keys.Shift);
        SendKeys(form, Keys.D4);
        SendKeys(form, Keys.Enter);

        Assert("keyboard (2+3)*4", "20.00", Text(form, "Display"));
        Assert("keyboard group expression", "(2 + 3) * 4", List(form).Items[^1].Text);
    }

    private static void ParenthesesAutoClose(MainForm form)
    {
        Click(form, "clear");
        Click(form, "open");
        Click(form, "2");
        Click(form, "add");
        Click(form, "3");
        Click(form, "equals");

        Assert("equals closes open group", "5.00", Text(form, "Display"));
        Assert("auto-closed expression", "(2 + 3)", List(form).Items[^1].Text);
    }

    private static void SettingsPersistence()
    {
        string path = Path.Combine(Path.GetTempPath(), "mytapecalc-settings-" + Guid.NewGuid().ToString("N") + ".ini");
        string legacy = Path.ChangeExtension(path, ".json");

        try
        {
            var saved = new AppSettings
            {
                Language = AppLanguage.Japanese,
                Theme = AppTheme.Dark,
                Tape = TapePlacement.Top,
                AlwaysVisible = true,
                Size = UiSize.Small,
                SpeakResults = true
            };
            saved.Save(path);

            Assert("settings file written", true, File.Exists(path));
            string text = File.ReadAllText(path);
            Assert("settings use ini sections", true, text.Contains("[General]"));
            Assert("settings store enums by name", true, text.Contains("Language=Japanese"));
            Assert("settings store size", true, text.Contains("Size=Small"));

            AppSettings loaded = AppSettings.Load(path);
            Assert("language persisted", AppLanguage.Japanese, loaded.Language);
            Assert("theme persisted", AppTheme.Dark, loaded.Theme);
            Assert("tape persisted", TapePlacement.Top, loaded.Tape);
            Assert("always visible persisted", true, loaded.AlwaysVisible);
            Assert("size persisted", UiSize.Small, loaded.Size);
            Assert("speech persisted", true, loaded.SpeakResults);

            AppSettings missing = AppSettings.Load(path + ".missing");
            Assert("missing file uses defaults", AppTheme.System, missing.Theme);
            Assert("default language is auto", AppLanguage.Auto, missing.Language);
            Assert("default tape is top", TapePlacement.Top, missing.Tape);
            Assert("default size is medium", UiSize.Medium, missing.Size);
            Assert("speech defaults to off", false, missing.SpeakResults);

            Assert("default ini sits beside the executable", true,
                string.Equals(
                    TrimEndSeparator(Path.GetDirectoryName(AppSettings.DefaultPath) ?? string.Empty),
                    TrimEndSeparator(AppContext.BaseDirectory),
                    StringComparison.OrdinalIgnoreCase));
            Assert("default ini file name", "MyTapeCalc.ini", Path.GetFileName(AppSettings.DefaultPath));

            string auto = path + ".auto";
            Assert("plain load does not create ini", false, File.Exists(auto));
            AppSettings generated = AppSettings.Load(auto, createIfMissing: true);
            Assert("startup creates missing ini", true, File.Exists(auto));
            string generatedText = File.ReadAllText(auto);
            Assert("generated ini stores defaults", true,
                generatedText.Contains("Language=Auto") && generatedText.Contains("Size=Medium") &&
                generatedText.Contains("Tape=Top"));
            Assert("generated settings use defaults", UiSize.Medium, generated.Size);
            Assert("generated tape default is top", TapePlacement.Top, generated.Tape);
            File.Delete(auto);

            File.WriteAllText(legacy, "{\n  \"Theme\": \"Dark\",\n  \"Tape\": \"Top\",\n  \"AlwaysVisible\": true,\n  \"Size\": \"Large\"\n}");
            File.Delete(path);
            AppSettings migrated = AppSettings.Load(path, createIfMissing: true);
            Assert("legacy migration creates ini", true, File.Exists(path));
            Assert("legacy json theme migrated", AppTheme.Dark, migrated.Theme);
            Assert("legacy json tape migrated", TapePlacement.Top, migrated.Tape);
            Assert("legacy json size migrated", UiSize.Large, migrated.Size);
            Assert("legacy json always visible migrated", true, migrated.AlwaysVisible);
        }
        finally
        {
            File.Delete(path);
            File.Delete(path + ".auto");
            File.Delete(legacy);
        }
    }

    private static void SettingsDialog()
    {
        string path = Path.Combine(Path.GetTempPath(), "mytapecalc-settings-" + Guid.NewGuid().ToString("N") + ".ini");

        try
        {
            var settings = new AppSettings
            {
                Language = AppLanguage.English,
                Theme = AppTheme.System,
                Tape = TapePlacement.Left,
                Size = UiSize.Large
            };

            int changes = 0;
            using var dialog = new SettingsForm(settings, () => changes++, path);
            var language = Find<ComboBox>(dialog, "Language")
                ?? throw new InvalidOperationException("Language not found");

            Assert("dialog theme system checked", true, Radio(dialog, "Theme_System").Checked);
            Assert("dialog tape left checked", true, Radio(dialog, "Tape_Left").Checked);
            Assert("dialog size large checked", true, Radio(dialog, "Size_Large").Checked);
            Assert("dialog language english selected", AppLanguage.English, Localization.Choices[language.SelectedIndex]);
            Assert("loading does not save", 0, changes);

            Radio(dialog, "Theme_Dark").Checked = true;
            Assert("dialog applies theme", AppTheme.Dark, settings.Theme);

            Radio(dialog, "Tape_Top").Checked = true;
            Assert("dialog applies tape", TapePlacement.Top, settings.Tape);

            Radio(dialog, "Size_Small").Checked = true;
            Assert("dialog applies size", UiSize.Small, settings.Size);

            var always = Find<CheckBox>(dialog, "AlwaysVisible")
                ?? throw new InvalidOperationException("AlwaysVisible not found");
            always.Checked = true;
            Assert("dialog applies always visible", true, settings.AlwaysVisible);

            var speak = Find<CheckBox>(dialog, "SpeakResults")
                ?? throw new InvalidOperationException("SpeakResults not found");
            speak.Checked = true;
            Assert("dialog applies speak results", true, settings.SpeakResults);

            int spanish = 0;
            for (int i = 0; i < Localization.Choices.Count; i++)
            {
                if (Localization.Choices[i] == AppLanguage.Spanish)
                {
                    spanish = i;
                    break;
                }
            }

            language.SelectedIndex = spanish;
            Assert("dialog applies language", AppLanguage.Spanish, settings.Language);
            Assert("dialog relocalizes itself", "Configuración", dialog.Text);

            Assert("dialog change callback count", 6, changes);
            Assert("dialog auto saved", true, File.Exists(path));
            Assert("dialog saves ini", true, File.ReadAllText(path).Contains("[General]"));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void SettingsDialogThemes()
    {
        string path = Path.Combine(Path.GetTempPath(), "mytapecalc-theme-" + Guid.NewGuid().ToString("N") + ".ini");

        try
        {
            var lightSettings = new AppSettings { Language = AppLanguage.English, Theme = AppTheme.Light };
            using (var dialog = new SettingsForm(lightSettings, () => { }, path))
            {
                Assert("settings light form", true, dialog.BackColor.GetBrightness() > 0.9f);
                Assert("settings light group", true, Group(dialog, "ThemeGroup").BackColor.GetBrightness() > 0.9f);
            }

            var darkSettings = new AppSettings { Language = AppLanguage.English, Theme = AppTheme.Dark };
            using (var dialog = new SettingsForm(darkSettings, () => { }, path))
            {
                Assert("settings dark form", true, dialog.BackColor.GetBrightness() < 0.35f);
                Assert("settings dark group", true, Group(dialog, "ThemeGroup").BackColor.GetBrightness() < 0.35f);
                Assert("settings dark button", true, Find<Button>(dialog, "CloseSettings")!.BackColor.GetBrightness() < 0.35f);

                Radio(dialog, "Theme_Light").Checked = true;
                Assert("settings follows live theme change", true, dialog.BackColor.GetBrightness() > 0.9f);
                Assert("settings live group follows", true, Group(dialog, "ThemeGroup").BackColor.GetBrightness() > 0.9f);
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void DarkThemeApplied()
    {
        var settings = new AppSettings
        {
            Theme = AppTheme.Dark,
            Tape = TapePlacement.Top,
            AlwaysVisible = true,
            Size = UiSize.Small
        };

        using var form = new MainForm(settings);
        Control keypad = Part(form, "KeypadPanel");
        Control tape = Part(form, "TapePanel");

        Assert("dark theme background", true, form.BackColor.GetBrightness() < 0.35f);
        Assert("always visible applied", true, form.TopMost);
        Assert("small calculator width", 250, keypad.Width);
        Assert("small calculator height", 500, keypad.Height);
        Assert("small tape is 150 tall", 150, tape.Height);
        Assert("small tape at least calculator width", true, tape.Width >= keypad.Width);
    }

    private static void TapeOnTopApplied()
    {
        var settings = new AppSettings { Theme = AppTheme.Light, Tape = TapePlacement.Top, Size = UiSize.Medium };
        using var form = new MainForm(settings);

        Control keypad = Part(form, "KeypadPanel");
        Control tape = Part(form, "TapePanel");

        Assert("top calculator width", 300, keypad.Width);
        Assert("top calculator height", 600, keypad.Height);
        Assert("top tape height", 150, tape.Height);
        Assert("top tape above calculator", true, tape.Top + tape.Height <= keypad.Top);
        Assert("top tape matches calculator width", keypad.Width, tape.Width);
    }

    private static void LightThemeApplied()
    {
        var settings = new AppSettings { Theme = AppTheme.Light, Tape = TapePlacement.Left, Size = UiSize.Large };
        using var form = new MainForm(settings);

        Control keypad = Part(form, "KeypadPanel");
        Control tape = Part(form, "TapePanel");

        Assert("light theme background", true, form.BackColor.GetBrightness() > 0.9f);
        Assert("left calculator width", 350, keypad.Width);
        Assert("left calculator height", 700, keypad.Height);
        Assert("left tape width", 300, tape.Width);
        Assert("left tape matches calculator height", keypad.Height, tape.Height);
        Assert("left tape before calculator", true, tape.Left + tape.Width <= keypad.Left);
    }

    private static void LiveSettingsApply()
    {
        using var form = new MainForm(new AppSettings { Theme = AppTheme.Light, Size = UiSize.Small });
        Assert("initial small width", 250, Part(form, "KeypadPanel").Width);

        form.Settings.Theme = AppTheme.Dark;
        form.Settings.Size = UiSize.Large;
        form.ApplySettings();

        Assert("live apply large width", 350, Part(form, "KeypadPanel").Width);
        Assert("live apply large height", 700, Part(form, "KeypadPanel").Height);
        Assert("live apply dark theme", true, form.BackColor.GetBrightness() < 0.35f);
        Assert("live apply keeps display", true, Find<TextBox>(form, "Display") is not null);
    }

    private static void LanguageApplied()
    {
        Assert("ten languages supported", 10, Localization.Languages.Count);

        using var form = new MainForm(new AppSettings { Language = AppLanguage.Spanish, Size = UiSize.Medium });

        Assert("spanish tape title", "Cinta", Part(form, "TapePanel").Text);
        Assert("spanish expression header", "Expresión", List(form).Columns[0].Text);
        Assert("spanish result header", "Resultado", List(form).Columns[1].Text);
        Assert("spanish status ready", "Listo", Status(form, "StatusLabel"));
        Assert("spanish memo button", "Memo", Text(form, "Key_memo"));
        Assert("spanish subtotal button", "Subtotal", Text(form, "Key_subtotal"));

        MenuStrip menu = form.MainMenuStrip ?? throw new InvalidOperationException("MainMenuStrip not found");
        ToolStripMenuItem? settings = FindMenuItem(menu.Items, "MenuSettings");
        Assert("spanish settings menu", true, settings?.Text?.IndexOf("Configuraci", StringComparison.Ordinal) >= 0);
    }

    private static void FormIcon(MainForm form)
    {
        Assert("main form has an icon", true, form.Icon is not null);

        using var dialog = new SettingsForm(new AppSettings { Language = AppLanguage.English }, () => { });
        Assert("settings form has an icon", true, dialog.Icon is not null);
    }

    private static void MaximizeDisabled(MainForm form)
    {
        Assert("maximize button disabled", false, form.MaximizeBox);
    }

    private static void CalcRatioAfterResize()
    {
        using var form = new MainForm(new AppSettings { Theme = AppTheme.Light, Tape = TapePlacement.Left, Size = UiSize.Small });

        form.ClientSize = new Size(form.ClientSize.Width, form.ClientSize.Height + 120);
        form.PerformLayout();

        Control keypad = Part(form, "KeypadPanel");
        Assert("calculator stays 1:2 after resize", keypad.Width * 2, keypad.Height);
        Assert("left tape still at least 300 wide", true, Part(form, "TapePanel").Width >= 300);
    }

    private static void MinimumSizes()
    {
        using (var left = new MainForm(new AppSettings { Tape = TapePlacement.Left }))
        {
            _ = left.Handle;
            Assert("left minimum width includes tape and calculator", true, left.MinimumSize.Width >= 574);
            Assert("left minimum height fits 500 calculator", true, left.MinimumSize.Height >= 516);
        }

        using (var top = new MainForm(new AppSettings { Tape = TapePlacement.Top }))
        {
            _ = top.Handle;
            Assert("top minimum width fits 250 calculator", true, top.MinimumSize.Width >= 266);
            Assert("top minimum height includes tape and calculator", true, top.MinimumSize.Height >= 674);
        }
    }

    private static Control Part(MainForm form, string name)
        => Find<Control>(form, name) ?? throw new InvalidOperationException($"{name} not found");

    private static void SettingsMenuEntry(MainForm form)
    {
        MenuStrip menu = form.MainMenuStrip ?? throw new InvalidOperationException("MainMenuStrip not found");
        ToolStripMenuItem? settings = FindMenuItem(menu.Items, "MenuSettings");
        ToolStripMenuItem? about = FindMenuItem(menu.Items, "MenuAbout");

        Assert("settings menu item", true, settings is not null);
        Assert("settings menu shortcut", Keys.Control | Keys.Oemcomma, settings?.ShortcutKeys);
        Assert("settings menu shortcut label", "Ctrl+,", settings?.ShortcutKeyDisplayString);
        Assert("about menu item", true, about is not null);
    }

    private static void AboutText(MainForm form)
    {
        Assert("about shows copyright", true, form.AboutText.Contains("(2026) by adrian.barbosa@gmail.com"));
        Assert("about shows product", true, form.AboutText.StartsWith("MyTapeCalc ", StringComparison.Ordinal));
    }

    private static ToolStripMenuItem? FindMenuItem(ToolStripItemCollection items, string name)
    {
        foreach (ToolStripItem item in items)
        {
            if (item is ToolStripMenuItem menuItem)
            {
                if (menuItem.Name == name)
                    return menuItem;

                var nested = FindMenuItem(menuItem.DropDownItems, name);
                if (nested is not null)
                    return nested;
            }
        }

        return null;
    }

    private static RadioButton Radio(Control root, string name)
        => Find<RadioButton>(root, name) ?? throw new InvalidOperationException($"{name} not found");

    private static GroupBox Group(Control root, string name)
        => Find<GroupBox>(root, name) ?? throw new InvalidOperationException($"{name} not found");

    private static void AssertNoDuplicateOperators(MainForm form)
    {
        foreach (ListViewItem item in List(form).Items)
        {
            string text = item.Text;
            bool duplicated = text.Contains("++") || text.Contains("--") || text.Contains("**") || text.Contains("//");
            Assert($"no duplicated operator in '{text}'", false, duplicated);
        }
    }

    private static void SendKeys(MainForm form, Keys key, Keys modifiers = Keys.None)
    {
        var method = typeof(MainForm).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("OnKeyDown not found");
        method.Invoke(form, new object[] { new KeyEventArgs(key | modifiers) });
    }

    private static Button Button(MainForm form, string tag)
    {
        var found = Find<Button>(form, "Key_" + tag);
        return found ?? throw new InvalidOperationException($"button Key_{tag} not found");
    }

    private static void ClickDigits(MainForm form, string digits)
    {
        foreach (char digit in digits)
            Click(form, digit.ToString());
    }

    private static void Click(MainForm form, string tag)
    {
        var button = Button(form, tag);
        Assert($"button Key_{tag} tag", tag, button.Tag);

        var execute = typeof(MainForm).GetMethod("Execute", BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new InvalidOperationException("Execute not found");
        execute.Invoke(form, new object[] { tag });
    }

    private static ListView List(MainForm form)
        => Find<ListView>(form, "TapeList") ?? throw new InvalidOperationException("TapeList not found");

    private static string Status(MainForm form, string name)
    {
        foreach (Control control in form.Controls)
        {
            if (control is StatusStrip strip)
            {
                foreach (ToolStripItem item in strip.Items)
                {
                    if (item.Name == name)
                        return item.Text ?? string.Empty;
                }
            }
        }

        throw new InvalidOperationException($"{name} not found");
    }

    private static string Text(MainForm form, string name)
        => Find<Control>(form, name)?.Text ?? throw new InvalidOperationException($"{name} not found");

    private static T? Find<T>(Control root, string name) where T : Control
    {
        if (root is T typed && root.Name == name)
            return typed;

        foreach (Control child in root.Controls)
        {
            var match = Find<T>(child, name);
            if (match is not null)
                return match;
        }

        return null;
    }

    private static string TrimEndSeparator(string path)
        => path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

    private static void Assert(string name, object? expected, object? actual)
    {
        if (Equals(expected, actual))
        {
            _passed++;
            return;
        }

        _failed++;
        Console.WriteLine($"FAIL: {name} (expected {expected}, got {actual})");
    }
}

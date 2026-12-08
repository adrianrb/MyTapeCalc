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
        using var form = new MainForm();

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
        KeyboardMultiply(form);
        KeyboardComma(form);
        ParenthesesButtons(form);
        ParenthesesKeyboard(form);
        ParenthesesAutoClose(form);
        SettingsPersistence();
        SettingsDialog();
        DarkThemeApplied();
        TapeOnTopApplied();
        LightThemeApplied();
        LiveSettingsApply();
        SettingsMenuEntry(form);
        AboutText();

        Console.WriteLine();
        Console.WriteLine($"{_passed} passed, {_failed} failed");
        return _failed == 0 ? 0 : 1;
    }

    private static void VersionInTitle(MainForm form)
        => Assert("title contains version", true,
            System.Text.RegularExpressions.Regex.IsMatch(form.Text, @"^MyCalcTape \d+\.\d+\.\d+$"));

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
        string path = Path.Combine(Path.GetTempPath(), "mycalctape-settings-" + Guid.NewGuid().ToString("N") + ".json");

        try
        {
            var saved = new AppSettings
            {
                Theme = AppTheme.Dark,
                Tape = TapePlacement.Top,
                AlwaysVisible = true,
                Size = UiSize.Small
            };
            saved.Save(path);

            Assert("settings file written", true, File.Exists(path));

            AppSettings loaded = AppSettings.Load(path);
            Assert("theme persisted", AppTheme.Dark, loaded.Theme);
            Assert("tape persisted", TapePlacement.Top, loaded.Tape);
            Assert("always visible persisted", true, loaded.AlwaysVisible);
            Assert("size persisted", UiSize.Small, loaded.Size);

            AppSettings missing = AppSettings.Load(path + ".missing");
            Assert("missing file uses defaults", AppTheme.System, missing.Theme);
            Assert("default tape is left", TapePlacement.Left, missing.Tape);
            Assert("default size is large", UiSize.Large, missing.Size);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void SettingsDialog()
    {
        string path = Path.Combine(Path.GetTempPath(), "mycalctape-settings-" + Guid.NewGuid().ToString("N") + ".json");

        try
        {
            var settings = new AppSettings
            {
                Theme = AppTheme.System,
                Tape = TapePlacement.Left,
                Size = UiSize.Large
            };

            int changes = 0;
            using var dialog = new SettingsForm(settings, () => changes++, path);

            Assert("dialog theme system checked", true, Radio(dialog, "Theme_System").Checked);
            Assert("dialog tape left checked", true, Radio(dialog, "Tape_Left").Checked);
            Assert("dialog size large checked", true, Radio(dialog, "Size_Large").Checked);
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

            Assert("dialog change callback count", 4, changes);
            Assert("dialog auto saved", true, File.Exists(path));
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

        Assert("dark theme background", true, form.BackColor.GetBrightness() < 0.35f);
        Assert("always visible applied", true, form.TopMost);
        Assert("small size width", 820, form.ClientSize.Width);
        Assert("small size height", 560, form.ClientSize.Height);
        Assert("small display font scales down", true,
            (Find<TextBox>(form, "Display")?.Font.Size ?? 0f) < 26f);
    }

    private static void TapeOnTopApplied()
    {
        var settings = new AppSettings { Theme = AppTheme.Light, Tape = TapePlacement.Top, Size = UiSize.Medium };
        using var form = new MainForm(settings);

        var root = Find<TableLayoutPanel>(form, "RootLayout")
            ?? throw new InvalidOperationException("RootLayout not found");

        Assert("tape top row count", 2, root.RowCount);
        Assert("tape top column count", 1, root.ColumnCount);
        Assert("tape in first row", "Tape", root.GetControlFromPosition(0, 0)?.Text);
        Assert("keypad in second row", true,
            Find<Button>(root.GetControlFromPosition(0, 1) ?? root, "Key_7") is not null);
        Assert("medium size width", 940, form.ClientSize.Width);
    }

    private static void LightThemeApplied()
    {
        var settings = new AppSettings { Theme = AppTheme.Light, Tape = TapePlacement.Left, Size = UiSize.Large };
        using var form = new MainForm(settings);

        var root = Find<TableLayoutPanel>(form, "RootLayout")
            ?? throw new InvalidOperationException("RootLayout not found");

        Assert("light theme background", true, form.BackColor.GetBrightness() > 0.9f);
        Assert("tape left column count", 2, root.ColumnCount);
        Assert("tape left row count", 1, root.RowCount);
        Assert("tape in first column", "Tape", root.GetControlFromPosition(0, 0)?.Text);
        Assert("large size width", 1120, form.ClientSize.Width);
        Assert("large size height", 760, form.ClientSize.Height);
    }

    private static void LiveSettingsApply()
    {
        using var form = new MainForm(new AppSettings { Theme = AppTheme.Light, Size = UiSize.Small });
        Assert("initial small width", 820, form.ClientSize.Width);

        form.Settings.Theme = AppTheme.Dark;
        form.Settings.Size = UiSize.Large;
        form.ApplySettings();

        Assert("live apply large width", 1120, form.ClientSize.Width);
        Assert("live apply dark theme", true, form.BackColor.GetBrightness() < 0.35f);
        Assert("live apply keeps display", true, Find<TextBox>(form, "Display") is not null);
    }

    private static void SettingsMenuEntry(MainForm form)
    {
        MenuStrip menu = form.MainMenuStrip ?? throw new InvalidOperationException("MainMenuStrip not found");
        ToolStripMenuItem? settings = FindMenuItem(menu.Items, "Settings...");
        ToolStripMenuItem? about = FindMenuItem(menu.Items, "About");

        Assert("settings menu item", true, settings is not null);
        Assert("settings menu shortcut", Keys.Control | Keys.Oemcomma, settings?.ShortcutKeys);
        Assert("about menu item", true, about is not null);
    }

    private static void AboutText()
    {
        Assert("about shows copyright", true, MainForm.AboutText.Contains("(2026) by adrian.barbosa@gmail.com"));
        Assert("about shows product", true, MainForm.AboutText.StartsWith("MyCalcTape 1.0.0", StringComparison.Ordinal));
    }

    private static ToolStripMenuItem? FindMenuItem(ToolStripItemCollection items, string text)
    {
        foreach (ToolStripItem item in items)
        {
            if (item is ToolStripMenuItem menuItem)
            {
                if (menuItem.Text?.EndsWith(text, StringComparison.Ordinal) == true)
                    return menuItem;

                var nested = FindMenuItem(menuItem.DropDownItems, text);
                if (nested is not null)
                    return nested;
            }
        }

        return null;
    }

    private static RadioButton Radio(Control root, string name)
        => Find<RadioButton>(root, name) ?? throw new InvalidOperationException($"{name} not found");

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

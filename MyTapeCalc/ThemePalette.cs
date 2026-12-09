using Microsoft.Win32;

namespace CalcTape.App;

/// <summary>Color set shared by the main window and the settings dialog.</summary>
internal sealed record Palette(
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

internal static class ThemePalette
{
    public static Palette Resolve(AppTheme theme)
    {
        bool dark = theme switch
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
}

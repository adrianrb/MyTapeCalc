using System.Text;

namespace CalcTape.App;

public enum AppTheme
{
    System,
    Light,
    Dark
}

public enum TapePlacement
{
    Left,
    Top
}

public enum UiSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Application preferences. They are stored as an INI file in
/// <c>%APPDATA%\MyTapeCalc\settings.ini</c> and restored on startup.
/// </summary>
public sealed class AppSettings
{
    public AppLanguage Language { get; set; } = AppLanguage.Auto;

    public AppTheme Theme { get; set; } = AppTheme.System;

    public TapePlacement Tape { get; set; } = TapePlacement.Top;

    public bool AlwaysVisible { get; set; }

    public UiSize Size { get; set; } = UiSize.Medium;

    public bool SpeakResults { get; set; }

    /// <summary>Settings live next to the executable, so the app stays portable.</summary>
    public static string DefaultPath => Path.Combine(AppContext.BaseDirectory, "MyTapeCalc.ini");

    private static string LegacyDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MyTapeCalc");

    /// <summary>
    /// Loads the settings. With no path, the INI beside the executable is read and
    /// created (with the defaults) when it does not exist yet. Settings from older
    /// builds in <c>%APPDATA%\MyTapeCalc</c> are imported once.
    /// </summary>
    public static AppSettings Load(string? path = null)
        => Load(path, createIfMissing: path is null);

    public static AppSettings Load(string? path, bool createIfMissing)
    {
        bool isDefaultPath = path is null;
        path ??= DefaultPath;

        try
        {
            if (File.Exists(path))
                return FromIni(File.ReadAllLines(path));

            string legacyIni = Path.Combine(LegacyDirectory, "settings.ini");
            string legacyJsonInAppData = Path.Combine(LegacyDirectory, "settings.json");
            string legacyJson = Path.ChangeExtension(path, ".json");

            AppSettings settings;
            if (isDefaultPath && File.Exists(legacyIni))
                settings = FromIni(File.ReadAllLines(legacyIni));
            else if (isDefaultPath && File.Exists(legacyJsonInAppData))
                settings = LegacyJson.Load(legacyJsonInAppData);
            else if (!string.Equals(legacyJson, path, StringComparison.OrdinalIgnoreCase) && File.Exists(legacyJson))
                settings = LegacyJson.Load(legacyJson);
            else
                settings = new AppSettings();

            if (createIfMissing)
                settings.Save(path);

            return settings;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException)
        {
            return new AppSettings();
        }
    }

    public void Save(string? path = null)
    {
        path ??= DefaultPath;

        try
        {
            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            File.WriteAllText(path, ToIni(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Settings are best-effort: never break the calculator because of the file.
        }
    }

    private string ToIni()
    {
        var builder = new StringBuilder();
        builder.AppendLine("; MyTapeCalc settings");
        builder.AppendLine("[General]");
        builder.AppendLine($"Language={Language}");
        builder.AppendLine($"Theme={Theme}");
        builder.AppendLine($"Tape={Tape}");
        builder.AppendLine($"AlwaysVisible={AlwaysVisible}");
        builder.AppendLine($"Size={Size}");
        builder.AppendLine($"SpeakResults={SpeakResults}");
        return builder.ToString();
    }

    private static AppSettings FromIni(IEnumerable<string> lines)
    {
        var settings = new AppSettings();
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (string raw in lines)
        {
            string line = raw.Trim();
            if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#"))
                continue;
            if (line.StartsWith("[") && line.EndsWith("]"))
                continue;

            int equals = line.IndexOf('=');
            if (equals <= 0)
                continue;

            values[line.Substring(0, equals).Trim()] = line.Substring(equals + 1).Trim();
        }

        if (TryEnum(values, "Language", out AppLanguage language))
            settings.Language = language;
        if (TryEnum(values, "Theme", out AppTheme theme))
            settings.Theme = theme;
        if (TryEnum(values, "Tape", out TapePlacement tape))
            settings.Tape = tape;
        if (TryEnum(values, "Size", out UiSize size))
            settings.Size = size;
        if (TryBool(values, "AlwaysVisible", out bool alwaysVisible))
            settings.AlwaysVisible = alwaysVisible;
        if (TryBool(values, "SpeakResults", out bool speak))
            settings.SpeakResults = speak;

        return settings;
    }

    private static bool TryEnum<TEnum>(Dictionary<string, string> values, string key, out TEnum result)
        where TEnum : struct, Enum
    {
        result = default;
        return values.TryGetValue(key, out string? raw) &&
               Enum.TryParse(raw, ignoreCase: true, out result) &&
               Enum.IsDefined(typeof(TEnum), result);
    }

    private static bool TryBool(Dictionary<string, string> values, string key, out bool result)
    {
        result = false;
        if (!values.TryGetValue(key, out string? raw))
            return false;

        if (bool.TryParse(raw, out result))
            return true;

        if (raw == "1" || raw.Equals("yes", StringComparison.OrdinalIgnoreCase))
        {
            result = true;
            return true;
        }

        if (raw == "0" || raw.Equals("no", StringComparison.OrdinalIgnoreCase))
        {
            result = false;
            return true;
        }

        return false;
    }

    /// <summary>Minimal reader for the JSON file written by versions up to 1.0.1.</summary>
    private static class LegacyJson
    {
        public static AppSettings Load(string path)
        {
            var settings = new AppSettings();
            string json = File.ReadAllText(path);

            if (TryString(json, "Language", out string? language) &&
                Enum.TryParse(language, ignoreCase: true, out AppLanguage parsedLanguage) &&
                Enum.IsDefined(typeof(AppLanguage), parsedLanguage))
            {
                settings.Language = parsedLanguage;
            }

            if (TryString(json, "Theme", out string? theme) &&
                Enum.TryParse(theme, ignoreCase: true, out AppTheme parsedTheme) &&
                Enum.IsDefined(typeof(AppTheme), parsedTheme))
            {
                settings.Theme = parsedTheme;
            }

            if (TryString(json, "Tape", out string? tape) &&
                Enum.TryParse(tape, ignoreCase: true, out TapePlacement parsedTape) &&
                Enum.IsDefined(typeof(TapePlacement), parsedTape))
            {
                settings.Tape = parsedTape;
            }

            if (TryString(json, "Size", out string? size) &&
                Enum.TryParse(size, ignoreCase: true, out UiSize parsedSize) &&
                Enum.IsDefined(typeof(UiSize), parsedSize))
            {
                settings.Size = parsedSize;
            }

            if (TryString(json, "AlwaysVisible", out string? alwaysVisible))
                settings.AlwaysVisible = bool.TryParse(alwaysVisible, out bool parsedAlways) && parsedAlways;

            if (TryString(json, "SpeakResults", out string? speak))
                settings.SpeakResults = bool.TryParse(speak, out bool parsedSpeak) && parsedSpeak;

            return settings;
        }

        private static bool TryString(string json, string key, out string? value)
        {
            value = null;
            int index = json.IndexOf($"\"{key}\"", StringComparison.OrdinalIgnoreCase);
            if (index < 0)
                return false;

            int colon = json.IndexOf(':', index);
            if (colon < 0)
                return false;

            int start = colon + 1;
            while (start < json.Length && char.IsWhiteSpace(json[start]))
                start++;

            if (start < json.Length && json[start] == '"')
            {
                int end = json.IndexOf('"', start + 1);
                if (end < 0)
                    return false;

                value = json.Substring(start + 1, end - start - 1);
                return true;
            }

            int stop = start;
            while (stop < json.Length && json[stop] != ',' && json[stop] != '}' && json[stop] != '\n' && json[stop] != '\r')
                stop++;

            value = json.Substring(start, stop - start).Trim().Trim('"');
            return value.Length > 0;
        }
    }
}

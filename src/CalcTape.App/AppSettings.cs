using System.Text.Json;
using System.Text.Json.Serialization;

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

public sealed class AppSettings
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public AppTheme Theme { get; set; } = AppTheme.System;

    public TapePlacement Tape { get; set; } = TapePlacement.Left;

    public bool AlwaysVisible { get; set; }

    public UiSize Size { get; set; } = UiSize.Large;

    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "MyCalcTape",
        "settings.json");

    public static AppSettings Load(string? path = null)
    {
        path ??= DefaultPath;

        try
        {
            if (!File.Exists(path))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), SerializerOptions)
                   ?? new AppSettings();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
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

            File.WriteAllText(path, JsonSerializer.Serialize(this, SerializerOptions));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Settings are best-effort: never break the calculator because of the file.
        }
    }
}

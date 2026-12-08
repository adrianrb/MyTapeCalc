using System.Reflection;

namespace CalcTape.App;

/// <summary>Loads the application icon (generated from res/icon192x192.png).</summary>
internal static class AppIcon
{
    private const string ResourceName = "CalcTape.App.app.ico";

    public static Icon Create()
    {
        try
        {
            using Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName);
            if (stream is not null)
                return new Icon(stream);
        }
        catch (Exception ex) when (ex is IOException or ArgumentException)
        {
            // Fall through to the generic icon.
        }

        return (Icon)SystemIcons.Application.Clone();
    }
}

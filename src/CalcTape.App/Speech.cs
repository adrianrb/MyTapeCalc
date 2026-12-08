using System.Globalization;
using System.Reflection;

namespace CalcTape.App;

/// <summary>
/// Optional text-to-speech using the Windows SAPI voice. It is best-effort: any
/// failure (missing voice, disabled service, non-Windows host) is ignored.
/// </summary>
internal static class Speech
{
    public static void Speak(string text, AppLanguage language)
    {
        if (string.IsNullOrWhiteSpace(text))
            return;

        try
        {
            Type? voiceType = Type.GetTypeFromProgID("SAPI.SpVoice");
            if (voiceType is null)
                return;

            object? voice = Activator.CreateInstance(voiceType);
            if (voice is null)
                return;

            SelectVoice(voiceType, voice, Localization.CultureCode(language));
            voiceType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { text });
        }
        catch
        {
            // Speech is a convenience; never let it interfere with the calculator.
        }
    }

    private static void SelectVoice(Type voiceType, object voice, string cultureCode)
    {
        try
        {
            int languageId = CultureInfo.GetCultureInfo(cultureCode).LCID;
            object? tokens = voiceType.InvokeMember(
                "GetVoices",
                BindingFlags.InvokeMethod,
                null,
                voice,
                new object[] { $"Language={languageId}" });

            if (tokens is null)
                return;

            Type tokenType = tokens.GetType();
            object? countValue = tokenType.InvokeMember("Count", BindingFlags.GetProperty, null, tokens, null);
            if (countValue is not int count || count <= 0)
                return;

            object? token = tokenType.InvokeMember("Item", BindingFlags.GetProperty, null, tokens, new object[] { 0 });
            if (token is null)
                return;

            voiceType.InvokeMember("Voice", BindingFlags.SetProperty, null, voice, new[] { token });
        }
        catch
        {
            // Keep the system default voice.
        }
    }
}

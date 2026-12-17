using System.Globalization;
using ParserCore;

namespace ParserDesigner;

internal enum ThemeChoice
{
    Light, Dark, System
}

/// <summary>
/// Saved look of the WinForms edition. An empty font name means the default (Segoe UI for the interface, Consolas for
/// the editors). Sizes are in points, as in the Windows font picker.
/// </summary>
internal sealed record AppearanceSettings(
    ThemeChoice Theme = ThemeChoice.Light,
    string UiFont = "",
    float UiFontSize = Appearance.DefaultUiFontSize,
    FontStyle UiFontStyle = FontStyle.Regular,
    string EditorFont = "",
    float EditorFontSize = Appearance.DefaultEditorFontSize,
    FontStyle EditorFontStyle = FontStyle.Regular);

/// <summary>
/// Reads and writes <see cref="AppearanceSettings"/> as key=value lines in appearance-windows.properties, in the per-user
/// folder shared with the cross-platform edition (which keeps its own appearance.properties, sized in pixels).
/// A missing or invalid file gives the defaults; unknown or out-of-range values fall back one by one.
/// </summary>
internal static class Appearance
{
    public const string DefaultUiFontName = "Segoe UI", DefaultEditorFontName = "Consolas";
    public const float DefaultUiFontSize = 10, MinUiFontSize = 7, MaxUiFontSize = 20;
    public const float DefaultEditorFontSize = 10, MinEditorFontSize = 6, MaxEditorFontSize = 28;
    private const int MaxFontNameLength = 120;
    private const FontStyle AllowedStyles = FontStyle.Bold | FontStyle.Italic;

    public static string SettingsPath { get; set; } = UserData.PathFor("appearance-windows.properties");

    public static AppearanceSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath) || new FileInfo(SettingsPath).Length > 4096)
                return new();
            return Parse(File.ReadAllText(SettingsPath));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new();
        }
    }

    /// <summary>Stores the settings; returns a problem message when they could not be written.</summary>
    public static string? Save(AppearanceSettings settings)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            string temp = SettingsPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
            File.WriteAllText(temp, string.Create(CultureInfo.InvariantCulture,
                $"theme={settings.Theme}\nuiFont={CleanFontName(settings.UiFont)}\nuiFontSize={settings.UiFontSize}\nuiFontStyle={CleanStyle(settings.UiFontStyle)}\n" +
                $"editorFont={CleanFontName(settings.EditorFont)}\neditorFontSize={settings.EditorFontSize}\neditorFontStyle={CleanStyle(settings.EditorFontStyle)}\n"));
            File.Move(temp, SettingsPath, true);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "The appearance is applied, but it could not be saved: " + ex.Message;
        }
    }

    internal static AppearanceSettings Parse(string text)
    {
        var settings = new AppearanceSettings();
        foreach (string raw in text.Split('\n'))
        {
            string line = raw.Trim();
            int equals = line.IndexOf('=');
            if (equals <= 0)
                continue;
            string key = line[..equals].Trim(), value = line[(equals + 1)..].Trim();
            switch (key)
            {
                case "theme" when Enum.TryParse(value, true, out ThemeChoice theme) && Enum.IsDefined(theme):
                    settings = settings with
                    {
                        Theme = theme
                    };
                    break;
                case "uiFont":
                    settings = settings with
                    {
                        UiFont = CleanFontName(value)
                    };
                    break;
                case "editorFont":
                    settings = settings with
                    {
                        EditorFont = CleanFontName(value)
                    };
                    break;
                case "uiFontSize" when float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float uiSize):
                    settings = settings with
                    {
                        UiFontSize = CleanSize(uiSize, MinUiFontSize, MaxUiFontSize, DefaultUiFontSize)
                    };
                    break;
                case "editorFontSize" when float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float editorSize):
                    settings = settings with
                    {
                        EditorFontSize = CleanSize(editorSize, MinEditorFontSize, MaxEditorFontSize, DefaultEditorFontSize)
                    };
                    break;
                case "uiFontStyle" when Enum.TryParse(value, true, out FontStyle uiStyle):
                    settings = settings with
                    {
                        UiFontStyle = CleanStyle(uiStyle)
                    };
                    break;
                case "editorFontStyle" when Enum.TryParse(value, true, out FontStyle editorStyle):
                    settings = settings with
                    {
                        EditorFontStyle = CleanStyle(editorStyle)
                    };
                    break;
            }
        }
        return settings;
    }

    internal static string CleanFontName(string? name)
    {
        string value = (name ?? "").Trim();
        return value.Length > MaxFontNameLength || value.Any(c => char.IsControl(c) || c is ',' or '=') ? "" : value;
    }

    internal static float CleanSize(float size, float min, float max, float fallback) =>
        float.IsFinite(size) ? MathF.Round(Math.Clamp(size, min, max) * 2) / 2 : fallback;

    /// <summary>Only bold and italic are kept; underline and strikeout make code hard to read.</summary>
    internal static FontStyle CleanStyle(FontStyle style) => style & AllowedStyles;
}

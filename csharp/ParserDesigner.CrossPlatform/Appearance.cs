using System.Globalization;
using Avalonia;
using Avalonia.Controls.Documents;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;

namespace ParserDesigner.CrossPlatform;

internal enum ThemeChoice
{
    Light, Dark, System
}
/// <summary>
/// Saved look of the application. An empty font name means the built-in default (Segoe UI or Selawik for the interface,
/// Cascadia Mono for the editors); sizes are in device-independent pixels.
/// </summary>
internal sealed record AppearanceSettings(
    ThemeChoice Theme = ThemeChoice.Light,
    string UiFont = "",
    double UiFontSize = Appearance.DefaultUiFontSize,
    string EditorFont = "",
    double EditorFontSize = Appearance.DefaultEditorFontSize);

/// <summary>
/// Light/dark colors as theme resources, plus fonts and control sizes that follow the chosen interface font size.
/// Controls bind to the resource keys below, so a change applies to open windows immediately.
/// </summary>
internal static class Appearance
{
    public const string WindowBackground = "PdWindowBackground";
    public const string EditorBackground = "PdEditorBackground";
    public const string EditorForeground = "PdEditorForeground";
    public const string EditorBorder = "PdEditorBorder";
    public const string CardBackground = "PdCardBackground";
    public const string HeaderBackground = "PdHeaderBackground";
    public const string HeaderSubtle = "PdHeaderSubtle";
    public const string Splitter = "PdSplitter";
    public const string GroupBorder = "PdGroupBorder";
    public const string MutedText = "PdMutedText";
    public const string NeutralText = "PdNeutralText";
    public const string ErrorText = "PdErrorText";
    public const string WarningText = "PdWarningText";
    public const string OkText = "PdOkText";
    public const string IconStroke = "PdIconStroke";
    public const string SectionText = "PdSectionText";

    // Font resources. The two Fluent keys size and name the font of every standard control and window;
    // the editor keys drive the Message, pattern, configuration and other text editors.
    public const string UiFontSizeKey = "ControlContentThemeFontSize";
    public const string UiFontFamilyKey = "ContentControlThemeFontFamily";
    public const string ToolTipFontSizeKey = "ToolTipContentThemeFontSize";
    public const string EditorFontSizeKey = "PdEditorFontSize";
    public const string EditorFontFamilyKey = "PdEditorFontFamily";
    public const double DefaultUiFontSize = 14, MinUiFontSize = 9, MaxUiFontSize = 24;
    public const double DefaultEditorFontSize = 14, MinEditorFontSize = 8, MaxEditorFontSize = 32;
    private const int MaxFontNameLength = 120;

    // Text on capture highlights stays dark: the pastel backgrounds are the same in both themes.
    public static readonly IBrush HighlightText = Brush.Parse("#111827");

    private static readonly (string Key, string Light, string Dark)[] Palette =
    [
        (WindowBackground, "#eef2f7", "#161b24"),
        (EditorBackground, "#ffffff", "#0f141b"),
        (EditorForeground, "#000000", "#e6edf3"),
        (EditorBorder, "#9aa8ba", "#3d4b5f"),
        (CardBackground, "#ffffff", "#1f2733"),
        (HeaderBackground, "#142238", "#0b1320"),
        (HeaderSubtle, "#bcd0e8", "#9fb3cc"),
        (Splitter, "#dde5ef", "#2a3443"),
        (GroupBorder, "#c9d4e2", "#344154"),
        (MutedText, "#4a5a70", "#a3b3c6"),
        (NeutralText, "#1e293b", "#e2e8f0"),
        (ErrorText, "#b42318", "#ff8a80"),
        (WarningText, "#8a4b00", "#ffc46b"),
        (OkText, "#166534", "#86d993"),
        (IconStroke, "#315d84", "#8ab8e6"),
        (SectionText, "#4a5a70", "#93a7bf")
    ];

    private static Styles? activeSizing;
    public static AppearanceSettings Current { get; private set; } = new();
    public static string SettingsPath { get; set; } = Ui.LocalDataPath("appearance.properties");

    /// <summary>Registers the light and dark dictionaries once, at application start.</summary>
    public static void Install(Application app)
    {
        var light = new ResourceDictionary();
        var dark = new ResourceDictionary();
        foreach (var (key, lightColor, darkColor) in Palette)
        {
            light[key] = new SolidColorBrush(Color.Parse(lightColor));
            dark[key] = new SolidColorBrush(Color.Parse(darkColor));
        }
        app.Resources.ThemeDictionaries[ThemeVariant.Light] = light;
        app.Resources.ThemeDictionaries[ThemeVariant.Dark] = dark;
        Apply(app, Load(SettingsPath));
    }

    public static void Apply(Application app, AppearanceSettings settings)
    {
        app.RequestedThemeVariant = settings.Theme switch
        {
            ThemeChoice.Dark => ThemeVariant.Dark,
            ThemeChoice.System => ThemeVariant.Default,
            _ => ThemeVariant.Light
        };
        if (activeSizing is not null)
            app.Styles.Remove(activeSizing);
        activeSizing = SizingStyles(settings.UiFontSize);
        app.Styles.Add(activeSizing);
        app.Resources[UiFontSizeKey] = settings.UiFontSize;
        app.Resources[ToolTipFontSizeKey] = Math.Round(settings.UiFontSize * 12 / DefaultUiFontSize, 1);
        app.Resources[UiFontFamilyKey] = settings.UiFont.Length == 0 ? FontFamily.Default : Family(settings.UiFont);
        app.Resources[EditorFontSizeKey] = settings.EditorFontSize;
        app.Resources[EditorFontFamilyKey] = settings.EditorFont.Length == 0 ? Ui.Mono : Family(settings.EditorFont);
        Current = settings;
    }

    /// <summary>Applies and stores the choice; a storage failure leaves the change active for this session.</summary>
    public static string? Change(Application app, AppearanceSettings settings)
    {
        Apply(app, settings);
        try
        {
            Save(SettingsPath, settings);
            return null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return "Appearance applied, but it could not be saved: " + ex.Message;
        }
    }

    /// <summary>
    /// Makes every text editor one pixel larger (+1) or smaller (-1), or resets them to the default size (0), within the
    /// editor size limits, and saves the result. Returns a problem message when the size could not be saved.
    /// </summary>
    public static string? ZoomEditors(Application app, int step)
    {
        double size = step == 0
            ? DefaultEditorFontSize
            : CleanSize(Math.Round(Current.EditorFontSize) + Math.Sign(step), MinEditorFontSize, MaxEditorFontSize, DefaultEditorFontSize);
        return size == Current.EditorFontSize ? null : Change(app, Current with
        {
            EditorFontSize = size
        });
    }

    public static void Use(AvaloniaObject target, AvaloniaProperty property, string key)
    {
        if (target is Control control)
            control.Bind(property, control.GetResourceObservable(key));
    }

    public static IDisposable Track(Control control, AvaloniaProperty property, string key) =>
        control.Bind(property, control.GetResourceObservable(key));

    /// <summary>
    /// Keeps a hard-coded text size (designed for the default 14 px interface font) in proportion to the chosen
    /// interface font size, so headings and small captions grow and shrink with everything else.
    /// </summary>
    public static T ScaleFont<T>(T control, double designSize) where T : Control
    {
        control.Bind(TextElement.FontSizeProperty, control.GetResourceObservable(UiFontSizeKey,
            value => value is double size ? Math.Round(designSize * size / DefaultUiFontSize, 1) : designSize));
        return control;
    }

    /// <summary>Text editors follow the editor font family and size.</summary>
    public static void UseEditorFont(Control control)
    {
        control.Bind(TextElement.FontFamilyProperty, control.GetResourceObservable(EditorFontFamilyKey));
        control.Bind(TextElement.FontSizeProperty, control.GetResourceObservable(EditorFontSizeKey));
    }

    /// <summary>
    /// A font by name. Off Windows, Selawik and Cascadia Mono resolve to the copies bundled with the application;
    /// a name that is not installed falls back to the platform default when text is drawn.
    /// </summary>
    public static FontFamily Family(string name) =>
        !OperatingSystem.IsWindows() && name is "Selawik" or "Cascadia Mono"
            ? new FontFamily(Program.BundledFonts + "#" + name)
            : new FontFamily(name);

    internal static string CleanFontName(string? name)
    {
        string value = (name ?? "").Trim();
        return value.Length > MaxFontNameLength || value.Any(c => char.IsControl(c) || c is '#' or ',') ? "" : value;
    }

    internal static double CleanSize(double size, double min, double max, double fallback) =>
        double.IsFinite(size) ? Math.Round(Math.Clamp(size, min, max), 1) : fallback;

    internal static AppearanceSettings Load(string path)
    {
        try
        {
            if (!File.Exists(path) || new FileInfo(path).Length > 4096)
                return new();
            return Parse(File.ReadAllText(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new();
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
            if (key == "theme" && Enum.TryParse(value, true, out ThemeChoice theme) && Enum.IsDefined(theme))
                settings = settings with
                {
                    Theme = theme
                };
            // "density" (Comfortable/Compact, before 2.8.8) is ignored: control sizes now follow the font size.
            else if (key == "uiFont")
                settings = settings with
                {
                    UiFont = CleanFontName(value)
                };
            else if (key == "editorFont")
                settings = settings with
                {
                    EditorFont = CleanFontName(value)
                };
            else if (key == "uiFontSize" && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double uiSize))
                settings = settings with
                {
                    UiFontSize = CleanSize(uiSize, MinUiFontSize, MaxUiFontSize, DefaultUiFontSize)
                };
            else if (key == "editorFontSize" && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double editorSize))
                settings = settings with
                {
                    EditorFontSize = CleanSize(editorSize, MinEditorFontSize, MaxEditorFontSize, DefaultEditorFontSize)
                };
        }
        return settings;
    }

    internal static void Save(string path, AppearanceSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        File.WriteAllText(temp, string.Create(CultureInfo.InvariantCulture,
            $"theme={settings.Theme}\nuiFont={CleanFontName(settings.UiFont)}\nuiFontSize={settings.UiFontSize}\n" +
            $"editorFont={CleanFontName(settings.EditorFont)}\neditorFontSize={settings.EditorFontSize}\n"));
        File.Move(temp, path, true);
    }

    /// <summary>
    /// Control heights and padding in proportion to the interface font size: at the default 14 px, commands and fields
    /// are 30 px high; smaller text gives tighter controls, larger text roomier ones.
    /// </summary>
    internal static Styles SizingStyles(double uiFontSize)
    {
        double f = uiFontSize / DefaultUiFontSize;
        double S(double value) => Math.Round(value * f, 1);
        return
        [
            MakeStyle(s => s.OfType<Button>().Class("action"), (Layoutable.MinHeightProperty, S(30)), (TemplatedControl.PaddingProperty, new Thickness(S(8), S(3)))),
            MakeStyle(s => s.OfType<TextBox>().Class("field"), (Layoutable.MinHeightProperty, S(30)), (TemplatedControl.PaddingProperty, new Thickness(S(7), S(3)))),
            MakeStyle(s => s.OfType<ComboBox>(), (Layoutable.MinHeightProperty, S(30)), (TemplatedControl.PaddingProperty, new Thickness(S(9), S(3), 0, S(3)))),
            MakeStyle(s => s.OfType<ListBoxItem>(), (TemplatedControl.PaddingProperty, new Thickness(S(8), S(4)))),
            MakeStyle(s => s.OfType<TabItem>(), (Layoutable.MinHeightProperty, S(36)), (TemplatedControl.PaddingProperty, new Thickness(S(10), 0)))
        ];
    }

    private static Style MakeStyle(Func<Selector?, Selector> selector, params (AvaloniaProperty Property, object Value)[] setters)
    {
        var style = new Style(selector);
        foreach (var (property, value) in setters)
            style.Setters.Add(new Setter(property, value));
        return style;
    }
}

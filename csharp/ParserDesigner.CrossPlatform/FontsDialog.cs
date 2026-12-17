using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;

namespace ParserDesigner.CrossPlatform;

/// <summary>
/// Chooses the interface font and the text-editor font, each with its size. Changes show at once in every open
/// window; Save keeps them for this user, and Cancel (or closing the window) restores the previous fonts.
/// </summary>
internal sealed class FontsDialog : Window
{
    internal const string DefaultChoice = "(Default)";
    private const string SampleText = "{\"operationName\": \"ListKeys\", \"resultType\": \"Success\", \"durationMs\": \"111\"}\n" +
        "Dec 14 09:15:02 host sshd[2817]: Accepted publickey for admin from 10.0.0.5 port 52814";

    private readonly AppearanceSettings original = Appearance.Current;
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> MonospacedCache = new(StringComparer.Ordinal);
    private readonly string[] families = InstalledFamilies();
    private readonly ComboBox uiFont = FontChoice(FontFamily.Default), editorFont = FontChoice(Ui.Mono);
    private readonly CheckBox monospacedOnly = new() { Content = "Monospaced only", IsChecked = false };
    private readonly NumericUpDown uiSize = SizeBox(Appearance.MinUiFontSize, Appearance.MaxUiFontSize);
    private readonly NumericUpDown editorSize = SizeBox(Appearance.MinEditorFontSize, Appearance.MaxEditorFontSize);
    private bool saved, loading;

    public FontsDialog()
    {
        Ui.Setup(this, "Fonts", 720, 520);
        ShowSettings(original);
        monospacedOnly.IsCheckedChanged += (_, _) =>
        {
            loading = true;
            Fill(editorFont, EditorFamilies(), FontName(editorFont));
            loading = false;
        };
        foreach (var box in new[] { uiFont, editorFont })
            box.SelectionChanged += (_, _) => Preview();
        foreach (var box in new[] { uiSize, editorSize })
            box.ValueChanged += (_, _) => Preview();
        Ui.Tip(uiFont, "Font of menus, buttons, labels, lists and dialogs. (Default) is Segoe UI on Windows and the bundled Selawik elsewhere.");
        Ui.Tip(uiSize, $"Interface text size in pixels, {Appearance.MinUiFontSize:0} to {Appearance.MaxUiFontSize:0}. Default {Appearance.DefaultUiFontSize:0}.");
        Ui.Tip(editorFont, "Font of the Message, pattern, configuration and other text editors. A monospaced font keeps columns aligned. (Default) is Cascadia Mono.");
        Ui.Tip(editorSize, $"Editor text size in pixels, {Appearance.MinEditorFontSize:0} to {Appearance.MaxEditorFontSize:0}. Default {Appearance.DefaultEditorFontSize:0}.");
        Avalonia.Automation.AutomationProperties.SetName(uiFont, "Interface font");
        Avalonia.Automation.AutomationProperties.SetName(uiSize, "Interface font size");
        Avalonia.Automation.AutomationProperties.SetName(editorFont, "Editor font");
        Avalonia.Automation.AutomationProperties.SetName(editorSize, "Editor font size");
        Ui.Tip(monospacedOnly, "List only fonts whose letters all have the same width, so log columns stay aligned. Off when the dialog opens; the font in use is always listed.");

        var sample = Ui.Editor(SampleText, readOnly: true);
        sample.MinHeight = 90;
        var form = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("Auto,*,Auto"),
            RowDefinitions = new RowDefinitions("Auto,Auto,Auto"),
            ColumnSpacing = 12,
            RowSpacing = 8
        };
        void Row(int row, string caption, Control font, Control size)
        {
            var label = Ui.Label(caption);
            Grid.SetRow(label, row);
            Grid.SetRow(font, row);
            Grid.SetColumn(font, 1);
            Grid.SetRow(size, row);
            Grid.SetColumn(size, 2);
            form.Children.Add(label);
            form.Children.Add(font);
            form.Children.Add(size);
        }
        Row(0, "Interface", uiFont, uiSize);
        Row(1, "Text editors", editorFont, editorSize);
        Grid.SetRow(monospacedOnly, 2);
        Grid.SetColumn(monospacedOnly, 1);
        form.Children.Add(monospacedOnly);
        var buttons = Ui.Bar(
            Ui.Button("Save", Save, "Keep these fonts for this user."),
            Ui.Button("Restore defaults", () => ShowSettings(new AppearanceSettings(original.Theme)), "Put back the default fonts and sizes. Save to keep them."),
            Ui.Button("Cancel", Close, "Return to the fonts in use before this dialog opened."));
        Content = new Border
        {
            Padding = new Thickness(20),
            Child = Ui.Rows("Auto,Auto,Auto,*,Auto",
                Ui.Label("Changes show at once in every window. Sizes are in pixels; headings and captions keep their proportion to the interface size. " +
                    "In any editor, Ctrl+mouse wheel, Ctrl+plus and Ctrl+minus change the editor size, and Ctrl+0 resets it."),
                form,
                Ui.Label("Editor sample"),
                sample,
                buttons)
        };
        Closed += (_, _) =>
        {
            if (!saved && Application.Current is { } app)
                Appearance.Apply(app, original);
        };
    }

    /// <summary>The settings the controls describe now, keeping the theme in use.</summary>
    internal AppearanceSettings Chosen => Appearance.Current with
    {
        UiFont = FontName(uiFont),
        UiFontSize = Size(uiSize, Appearance.MinUiFontSize, Appearance.MaxUiFontSize, Appearance.DefaultUiFontSize),
        EditorFont = FontName(editorFont),
        EditorFontSize = Size(editorSize, Appearance.MinEditorFontSize, Appearance.MaxEditorFontSize, Appearance.DefaultEditorFontSize)
    };

    private void ShowSettings(AppearanceSettings settings)
    {
        loading = true;
        Fill(uiFont, families, settings.UiFont);
        Fill(editorFont, EditorFamilies(), settings.EditorFont);
        uiSize.Value = (decimal)settings.UiFontSize;
        editorSize.Value = (decimal)settings.EditorFontSize;
        loading = false;
        Preview();
    }

    private void Preview()
    {
        if (!loading && Application.Current is { } app && Chosen != Appearance.Current)
            Appearance.Apply(app, Chosen);
    }

    private async void Save()
    {
        if (Application.Current is not { } app)
            return;
        string? problem = Appearance.Change(app, Chosen);
        saved = true;
        if (problem is not null)
            await Ui.Ask(this, "Fonts", problem, "Close");
        Close();
    }

    private static string FontName(ComboBox box) => box.SelectedItem is string name && name != DefaultChoice ? name : "";

    private static double Size(NumericUpDown box, double min, double max, double fallback) =>
        Appearance.CleanSize(box.Value is { } value ? (double)value : fallback, min, max, fallback);

    private IEnumerable<string> EditorFamilies() => monospacedOnly.IsChecked == true ? families.Where(IsMonospaced) : families;

    /// <summary>Lists (Default) and the given fonts and selects <paramref name="name"/>; a font in use that is filtered out
    /// or no longer installed stays listed, so the selection never changes by itself.</summary>
    private static void Fill(ComboBox box, IEnumerable<string> names, string name)
    {
        var items = new List<string> { DefaultChoice };
        items.AddRange(names);
        if (name.Length > 0 && !items.Contains(name))
            items.Insert(1, name);
        box.ItemsSource = items;
        box.SelectedItem = name.Length == 0 ? DefaultChoice : name;
    }

    /// <summary>A font list whose entries are drawn in their own font; (Default) uses <paramref name="defaultFamily"/>.</summary>
    private static ComboBox FontChoice(FontFamily defaultFamily) =>
        new()
        {
            MinWidth = 260,
            MaxDropDownHeight = 360,
            IsTextSearchEnabled = true,
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((name, _) => new TextBlock
            {
                Text = name,
                FontFamily = name is null or DefaultChoice ? defaultFamily : Appearance.Family(name)
            })
        };

    /// <summary>True when the font declares a fixed pitch (every glyph the same width). Cached per name.</summary>
    internal static bool IsMonospaced(string name) => MonospacedCache.GetOrAdd(name, static n =>
    {
        try
        {
            var family = Appearance.Family(n);
            return FontManager.Current.TryGetGlyphTypeface(new Typeface(family), out var glyphs) &&
                glyphs.Metrics.IsFixedPitch &&
                string.Equals(glyphs.FamilyName, family.FamilyNames.PrimaryFamilyName, StringComparison.OrdinalIgnoreCase);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException or IOException)
        {
            return false;
        }
    });

    private static NumericUpDown SizeBox(double min, double max) => new()
    {
        Minimum = (decimal)min,
        Maximum = (decimal)max,
        Increment = 1,
        FormatString = "0.#",
        Width = 130
    };

    /// <summary>Installed font families, plus the fonts bundled with the application, sorted by name.</summary>
    internal static string[] InstalledFamilies()
    {
        var names = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            foreach (var family in FontManager.Current.SystemFonts)
                if (Appearance.CleanFontName(family.Name) is { Length: > 0 } name)
                    names.Add(name);
        }
        catch (Exception ex) when (ex is InvalidOperationException or IOException or NotSupportedException)
        {
            // No font enumeration on this platform: the bundled fonts remain available.
        }
        if (!OperatingSystem.IsWindows())
        {
            names.Add("Selawik");
            names.Add("Cascadia Mono");
        }
        return [.. names];
    }
}

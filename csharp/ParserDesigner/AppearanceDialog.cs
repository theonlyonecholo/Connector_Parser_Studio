namespace ParserDesigner;

/// <summary>
/// Theme and fonts for the WinForms edition. Every change shows at once in all open windows; Save keeps it for this user,
/// and Cancel (or closing the window) restores the previous look. Fonts are chosen with the Windows font picker.
/// </summary>
internal sealed class AppearanceDialog : Form
{
    private const string SampleText = "{\"operationName\": \"ListKeys\", \"resultType\": \"Success\", \"durationMs\": \"111\"}\r\n" +
        "Dec 14 09:15:02 host sshd[2817]: Accepted publickey for admin from 10.0.0.5 port 52814";
    private readonly AppearanceSettings original = Theme.Current;
    private readonly ComboBox theme = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
    private readonly Label uiFontName = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private readonly Label editorFontName = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private readonly CheckBox monospacedOnly = new() { Text = "Monospaced fonts only", Checked = true, AutoSize = true };
    private bool saved, loading;

    /// <summary>The settings currently shown (and previewed).</summary>
    internal AppearanceSettings Chosen
    {
        get; private set;
    }

    public AppearanceDialog()
    {
        Chosen = original;
        Text = "Fonts and theme";
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = MaximizeBox = false;
        Size = new Size(720, 500);
        MinimumSize = new Size(600, 420);
        theme.Items.AddRange(["Light", "Dark", "System theme"]);
        var form = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 3, Padding = new Padding(12) };
        form.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        form.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        Label Caption(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Padding = new Padding(0, 6, 12, 0)
        };
        Button Command(string text, Action action)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += (_, _) => action();
            return button;
        }
        form.Controls.Add(Caption("Theme"), 0, 0);
        form.Controls.Add(theme, 1, 0);
        form.Controls.Add(Caption("Interface font"), 0, 1);
        form.Controls.Add(uiFontName, 1, 1);
        form.Controls.Add(Command("Change…", ChooseUiFont), 2, 1);
        form.Controls.Add(Caption("Editor font"), 0, 2);
        form.Controls.Add(editorFontName, 1, 2);
        form.Controls.Add(Command("Change…", ChooseEditorFont), 2, 2);
        form.Controls.Add(monospacedOnly, 1, 3);
        var hint = new Label
        {
            Text = "Changes show at once in every window. In any editor, Ctrl+mouse wheel, Ctrl+plus and Ctrl+minus change the editor size; Ctrl+0 resets it.",
            Dock = DockStyle.Top,
            AutoSize = false,
            Padding = new Padding(12, 0, 12, 0)
        };
        // Two lines of the interface font, also after a font change in this dialog.
        void SizeHint() => hint.Height = Theme.UiFont.Height * 2 + 10;
        SizeHint();
        Theme.Changed += SizeHint;
        FormClosed += (_, _) => Theme.Changed -= SizeHint;
        var sample = new UndoTextBox
        {
            Multiline = true,
            ReadOnly = true,
            WordWrap = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = Theme.MonoFont,
            Text = SampleText,
            TabStop = false
        };
        // Editors keep their selection visible; the sample starts with none.
        Shown += (_, _) => sample.Select(0, 0);
        var samplePanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 0, 12, 0) };
        samplePanel.Controls.Add(sample);
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, Padding = new Padding(10) };
        buttons.Controls.AddRange([Command("Save", Save), Command("Restore defaults", () => ShowSettings(new AppearanceSettings())), Command("Cancel", Close)]);
        Controls.Add(samplePanel);
        Controls.Add(hint);
        Controls.Add(form);
        Controls.Add(buttons);
        theme.SelectedIndexChanged += (_, _) =>
        {
            if (!loading && theme.SelectedIndex >= 0)
                Preview(Chosen with
                {
                    Theme = (ThemeChoice)theme.SelectedIndex
                });
        };
        FormClosed += (_, _) =>
        {
            if (!saved && Theme.Current != original)
                Theme.Preview(original);
        };
        Theme.Apply(this);
        ShowSettings(original);
        HelpUi.Describe(theme, "appearance", "Light, Dark, or System theme (follows the Windows app mode setting).");
        HelpUi.Describe(monospacedOnly, "appearance", "Offer only fonts whose letters all have the same width for the editors, so log columns stay aligned.");
    }

    private void ShowSettings(AppearanceSettings settings)
    {
        loading = true;
        theme.SelectedIndex = (int)settings.Theme;
        loading = false;
        Preview(settings);
    }

    internal void Preview(AppearanceSettings settings)
    {
        Chosen = settings;
        if (settings != Theme.Current)
            Theme.Preview(settings);
        uiFontName.Text = Describe(Theme.UiFont, settings.UiFont.Length == 0);
        editorFontName.Text = Describe(Theme.MonoFont, settings.EditorFont.Length == 0);
    }

    private static string Describe(Font font, bool isDefault) =>
        $"{font.Name}, {font.SizeInPoints.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)} pt" +
        (font.Bold ? ", bold" : "") + (font.Italic ? ", italic" : "") + (isDefault ? " (default)" : "");

    private void ChooseUiFont()
    {
        using var dialog = new FontDialog
        {
            Font = Theme.UiFont,
            ShowEffects = false,
            FontMustExist = true,
            AllowVerticalFonts = false,
            MinSize = (int)Appearance.MinUiFontSize,
            MaxSize = (int)Appearance.MaxUiFontSize
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        Preview(Chosen with
        {
            UiFont = Appearance.CleanFontName(dialog.Font.Name),
            UiFontSize = Appearance.CleanSize(dialog.Font.SizeInPoints, Appearance.MinUiFontSize, Appearance.MaxUiFontSize, Appearance.DefaultUiFontSize),
            UiFontStyle = Appearance.CleanStyle(dialog.Font.Style)
        });
    }

    private void ChooseEditorFont()
    {
        using var dialog = new FontDialog
        {
            Font = Theme.MonoFont,
            ShowEffects = false,
            FontMustExist = true,
            AllowVerticalFonts = false,
            FixedPitchOnly = monospacedOnly.Checked,
            MinSize = (int)Appearance.MinEditorFontSize,
            MaxSize = (int)Appearance.MaxEditorFontSize
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        Preview(Chosen with
        {
            EditorFont = Appearance.CleanFontName(dialog.Font.Name),
            EditorFontSize = Appearance.CleanSize(dialog.Font.SizeInPoints, Appearance.MinEditorFontSize, Appearance.MaxEditorFontSize, Appearance.DefaultEditorFontSize),
            EditorFontStyle = Appearance.CleanStyle(dialog.Font.Style)
        });
    }

    private void Save()
    {
        saved = true;
        if (Theme.Change(Chosen) is { } problem)
            MessageBox.Show(this, problem, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        Close();
    }
}

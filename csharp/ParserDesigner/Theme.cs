using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ParserDesigner;

/// <summary>
/// Light and dark colors and the chosen fonts for every WinForms window. <see cref="Apply"/> styles a form when it is
/// built; <see cref="Change"/> and <see cref="Preview"/> restyle every open form, so a new theme or font shows at once.
/// </summary>
internal static class Theme
{
    private sealed record Palette(Color Background, Color Ink, Color Surface, Color Border, Color Hover, Color GridLine,
        Color GridHeader, Color AlternateRow, Color SelectionBack, Color SelectionInk, Color Menu);

    private static readonly Palette LightPalette = new(
        Color.FromArgb(241, 245, 249), Color.FromArgb(30, 41, 59), Color.White, Color.FromArgb(203, 213, 225),
        Color.FromArgb(219, 234, 254), Color.FromArgb(226, 232, 240), Color.FromArgb(226, 232, 240), Color.FromArgb(248, 250, 252),
        Color.FromArgb(219, 234, 254), Color.FromArgb(30, 64, 175), Color.White);
    private static readonly Palette DarkPalette = new(
        Color.FromArgb(22, 27, 36), Color.FromArgb(230, 237, 243), Color.FromArgb(15, 20, 27), Color.FromArgb(61, 75, 95),
        Color.FromArgb(42, 52, 67), Color.FromArgb(42, 52, 67), Color.FromArgb(31, 39, 51), Color.FromArgb(19, 25, 34),
        Color.FromArgb(30, 58, 95), Color.FromArgb(219, 234, 254), Color.FromArgb(31, 39, 51));

    // Roles remember which font a control was given, so a later font change restyles it with the same role.
    private enum Role
    {
        Editor, LargeEditor, Header, Subheading, HelpBody, HelpTitle
    }
    private static readonly ConditionalWeakTable<Control, object> Roles = new();
    private static Palette colors = LightPalette;

    public static readonly Color Accent = Color.FromArgb(37, 99, 235);
    /// <summary>Text on capture highlights stays dark: the pastel highlight colors are the same in both themes.</summary>
    public static readonly Color HighlightInk = Color.FromArgb(17, 24, 39);

    public static AppearanceSettings Current { get; private set; } = new();
    public static bool IsDark
    {
        get; private set;
    }
    public static Color Background => colors.Background;
    public static Color Ink => colors.Ink;
    public static Color Surface => colors.Surface;
    public static Color OkInk => IsDark ? Color.FromArgb(134, 217, 147) : Color.SeaGreen;
    public static Color ErrorInk => IsDark ? Color.FromArgb(255, 138, 128) : Color.Firebrick;
    public static Color MutedInk => IsDark ? Color.FromArgb(163, 179, 198) : Color.SlateGray;
    public static Font UiFont { get; private set; } = null!;
    public static Font GridHeaderFont { get; private set; } = null!;
    public static Font HeaderFont { get; private set; } = null!;
    public static Font SubheadingFont { get; private set; } = null!;
    public static Font HelpBodyFont { get; private set; } = null!;
    public static Font HelpTitleFont { get; private set; } = null!;
    public static Font MonoFont { get; private set; } = null!;
    public static Font MonoLargeFont { get; private set; } = null!;

    /// <summary>
    /// True while open forms are restyled. Recoloring a RichTextBox raises TextChanged although the text is the same;
    /// editors that re-analyze on TextChanged ignore those events.
    /// </summary>
    public static bool Restyling
    {
        get; private set;
    }

    /// <summary>Raised after open forms were restyled, for colors painted by code (capture highlights).</summary>
    public static event Action? Changed;

    static Theme() => Use(new());

    /// <summary>Loads the saved settings; called once at startup.</summary>
    public static void Initialize() => Use(Appearance.Load());

    /// <summary>Applies the settings to every open form without saving them (live preview).</summary>
    public static void Preview(AppearanceSettings settings)
    {
        Use(settings);
        Restyling = true;
        try
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
            {
                Apply(form);
                form.Invalidate(true);
            }
        }
        finally { Restyling = false; }
        Changed?.Invoke();
    }

    /// <summary>Applies and saves the settings; returns a problem message when they could not be saved.</summary>
    public static string? Change(AppearanceSettings settings)
    {
        Preview(settings);
        return Appearance.Save(settings);
    }

    /// <summary>Makes every editor one point larger (+1) or smaller (-1), or resets the editor size (0), and saves it.</summary>
    public static string? ZoomEditors(int step)
    {
        float size = step == 0
            ? Appearance.DefaultEditorFontSize
            : Appearance.CleanSize(MathF.Round(Current.EditorFontSize) + Math.Sign(step), Appearance.MinEditorFontSize, Appearance.MaxEditorFontSize, Appearance.DefaultEditorFontSize);
        return size == Current.EditorFontSize ? null : Change(Current with
        {
            EditorFontSize = size
        });
    }

    private static void Use(AppearanceSettings settings)
    {
        Current = settings;
        IsDark = settings.Theme == ThemeChoice.Dark || settings.Theme == ThemeChoice.System && SystemUsesDarkTheme();
        colors = IsDark ? DarkPalette : LightPalette;
        // Earlier fonts are not disposed: controls that are being closed may still draw with them.
        string ui = settings.UiFont.Length == 0 ? Appearance.DefaultUiFontName : settings.UiFont;
        string mono = settings.EditorFont.Length == 0 ? Appearance.DefaultEditorFontName : settings.EditorFont;
        float scale = settings.UiFontSize / Appearance.DefaultUiFontSize;
        UiFont = new Font(ui, settings.UiFontSize, settings.UiFontStyle);
        bool segoe = ui == Appearance.DefaultUiFontName;
        GridHeaderFont = segoe ? new Font("Segoe UI Semibold", 9 * scale) : new Font(ui, 9 * scale, FontStyle.Bold);
        SubheadingFont = segoe ? new Font("Segoe UI Semibold", 11 * scale) : new Font(ui, 11 * scale, FontStyle.Bold);
        HeaderFont = new Font(ui, 13 * scale);
        HelpBodyFont = new Font(ui, 11 * scale);
        HelpTitleFont = new Font(ui, 16 * scale, FontStyle.Bold);
        MonoFont = new Font(mono, settings.EditorFontSize, settings.EditorFontStyle);
        MonoLargeFont = new Font(mono, settings.EditorFontSize + 1, settings.EditorFontStyle);
    }

    /// <summary>Windows' "app mode" setting (Settings → Personalization → Colors); light when it cannot be read.</summary>
    internal static bool SystemUsesDarkTheme()
    {
        try
        {
            using var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int light && light == 0;
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or IOException)
        {
            return false;
        }
    }

    public static void Apply(Control root)
    {
        RememberRole(root);
        root.BackColor = colors.Background;
        root.ForeColor = colors.Ink;
        if (root is Form form)
        {
            SetFont(form, UiFont);
            UseDarkTitleBar(form);
            // The help footer is added here, before the children are styled, so it gets the theme too.
            HelpUi.Install(form);
        }
        foreach (Control c in root.Controls)
            Apply(c);
        if (Roles.TryGetValue(root, out var role))
            SetFont(root, (Role)role switch
            {
                Role.Editor => MonoFont,
                Role.LargeEditor => MonoLargeFont,
                Role.Header => HeaderFont,
                Role.Subheading => SubheadingFont,
                Role.HelpBody => HelpBodyFont,
                Role.HelpTitle => HelpTitleFont,
                _ => root.Font
            });
        switch (root)
        {
            case TextBoxBase text:
                text.BackColor = colors.Surface;
                text.ForeColor = colors.Ink;
                text.BorderStyle = BorderStyle.FixedSingle;
                if (text.Multiline)
                    EditorTools.Attach(text);
                break;
            case ComboBox combo:
                // A flat drop-down list draws its own colors; the system style stays white.
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = colors.Surface;
                break;
            case ListBox or NumericUpDown or TreeView or ListView:
                root.BackColor = colors.Surface;
                break;
            case Button button:
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderColor = colors.Border;
                button.FlatAppearance.MouseOverBackColor = colors.Hover;
                button.BackColor = colors.Surface;
                button.Padding = new Padding(5, 2, 5, 2);
                button.Cursor = Cursors.Hand;
                break;
            case ToolStrip strip:
                strip.Renderer = new ToolStripProfessionalRenderer(new ColorTable(colors));
                SetFont(strip, UiFont);
                StyleItems(strip.Items);
                break;
            case TabControl tabControl:
                StyleTabs(tabControl);
                break;
            case DataGridView grid:
                grid.BackgroundColor = colors.Surface;
                grid.BorderStyle = BorderStyle.None;
                grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                grid.GridColor = colors.GridLine;
                grid.EnableHeadersVisualStyles = false;
                grid.ColumnHeadersDefaultCellStyle.BackColor = colors.GridHeader;
                grid.ColumnHeadersDefaultCellStyle.ForeColor = colors.Ink;
                grid.ColumnHeadersDefaultCellStyle.Font = GridHeaderFont;
                grid.ColumnHeadersHeight = GridHeaderFont.Height + 18;
                grid.DefaultCellStyle.BackColor = colors.Surface;
                grid.DefaultCellStyle.ForeColor = colors.Ink;
                grid.DefaultCellStyle.SelectionBackColor = colors.SelectionBack;
                grid.DefaultCellStyle.SelectionForeColor = colors.SelectionInk;
                grid.AlternatingRowsDefaultCellStyle.BackColor = colors.AlternateRow;
                grid.RowTemplate.Height = UiFont.Height + 12;
                break;
        }
        if (root is Label { Tag: HeaderTag })
        {
            // The header band stays dark in both themes.
            root.BackColor = Color.FromArgb(15, 23, 42);
            root.ForeColor = Color.White;
            root.Height = HeaderFont.Height * 2 + 24;
        }
    }

    /// <summary>
    /// Assigns a font only when it differs: a RichTextBox re-formats all of its text on every Font assignment, which would
    /// clear capture highlights on a theme change.
    /// </summary>
    private static void SetFont(Control control, Font font)
    {
        if (!control.Font.Equals(font))
            control.Font = font;
    }

    /// <summary>Colors menu items, including items added later, such as the recent files list.</summary>
    public static void StyleItems(ToolStripItemCollection items)
    {
        foreach (ToolStripItem item in items)
        {
            item.ForeColor = colors.Ink;
            if (item is ToolStripDropDownItem { DropDown: { } dropDown } parent)
            {
                dropDown.BackColor = colors.Menu;
                dropDown.ForeColor = colors.Ink;
                if (dropDown is ToolStripDropDownMenu menu)
                    menu.Renderer = new ToolStripProfessionalRenderer(new ColorTable(colors));
                StyleItems(parent.DropDownItems);
            }
        }
    }

    private static void RememberRole(Control control)
    {
        // A control without its own font returns its parent's Font object; only explicitly set fonts have a role.
        if (Roles.TryGetValue(control, out _) || control.Parent is { } parent && ReferenceEquals(control.Font, parent.Font))
            return;
        Font font = control.Font;
        Role? role = font.Equals(MonoLargeFont) ? Role.LargeEditor
            : font.Equals(MonoFont) ? Role.Editor
            : font.Equals(HeaderFont) ? Role.Header
            : font.Equals(SubheadingFont) ? Role.Subheading
            : font.Equals(HelpBodyFont) ? Role.HelpBody
            : font.Equals(HelpTitleFont) ? Role.HelpTitle
            : null;
        if (role is { } known)
            Roles.Add(control, known);
    }

    private static readonly ConditionalWeakTable<TabControl, object> StyledTabs = new();

    /// <summary>
    /// Draws tab headers in the theme's colors: the system style stays light in the dark theme. The strip behind the
    /// headers is filled when the first header is drawn.
    /// </summary>
    private static void StyleTabs(TabControl tabControl)
    {
        if (StyledTabs.TryGetValue(tabControl, out _))
        {
            tabControl.Invalidate();
            return;
        }
        StyledTabs.Add(tabControl, new object());
        tabControl.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControl.DrawItem += (sender, e) =>
        {
            var tabs = (TabControl)sender!;
            if (e.Index < 0 || e.Index >= tabs.TabPages.Count)
                return;
            // The strip behind the headers, without the headers: tabs may be drawn in any order.
            using (var strip = new Region(new Rectangle(0, 0, tabs.Width, tabs.GetTabRect(0).Bottom + 3)))
            {
                for (int i = 0; i < tabs.TabPages.Count; i++)
                    strip.Exclude(tabs.GetTabRect(i));
                using var back = new SolidBrush(colors.Background);
                e.Graphics.FillRegion(back, strip);
            }
            bool selected = e.Index == tabs.SelectedIndex;
            Rectangle bounds = tabs.GetTabRect(e.Index);
            using var fill = new SolidBrush(selected ? colors.Surface : colors.GridHeader);
            e.Graphics.FillRectangle(fill, bounds);
            using var border = new Pen(colors.Border);
            e.Graphics.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            if (selected)
            {
                // An accent bar marks the selected tab; bold text would not fit the width Windows measured.
                using var accent = new SolidBrush(Accent);
                e.Graphics.FillRectangle(accent, bounds.X, bounds.Y, bounds.Width, 3);
            }
            TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, bounds, colors.Ink,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
        tabControl.Padding = new Point(Math.Max(tabControl.Padding.X, 10), tabControl.Padding.Y);
    }

    /// <summary>True when the tab control's headers are drawn in the theme colors (for tests).</summary>
    internal static bool DrawsTabs(TabControl tabControl) => StyledTabs.TryGetValue(tabControl, out _) && tabControl.DrawMode == TabDrawMode.OwnerDrawFixed;

    private sealed class HeaderTag;
    public static Label Header(string title, string subtitle) => new()
    {
        Text = title + "\n" + subtitle,
        Dock = DockStyle.Top,
        Height = HeaderFont.Height * 2 + 24,
        BackColor = Color.FromArgb(15, 23, 42),
        ForeColor = Color.White,
        Font = HeaderFont,
        Padding = new Padding(20, 12, 10, 8),
        Tag = new HeaderTag()
    };

    /// <summary>Asks Windows 10 (20H1+) and 11 to draw the title bar dark or light to match the theme.</summary>
    private static void UseDarkTitleBar(Form form)
    {
        void Set()
        {
            int value = IsDark ? 1 : 0;
            _ = DwmSetWindowAttribute(form.Handle, 20, ref value, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
        }
        if (form.IsHandleCreated)
            Set();
        else
            form.HandleCreated += (_, _) => Set();
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr window, int attribute, ref int value, int size);

    private sealed class ColorTable(Palette palette) : ProfessionalColorTable
    {
        public override Color ToolStripGradientBegin => palette.Background;
        public override Color ToolStripGradientMiddle => palette.Background;
        public override Color ToolStripGradientEnd => palette.Background;
        public override Color ToolStripBorder => palette.Background;
        public override Color ToolStripDropDownBackground => palette.Menu;
        public override Color ImageMarginGradientBegin => palette.Menu;
        public override Color ImageMarginGradientMiddle => palette.Menu;
        public override Color ImageMarginGradientEnd => palette.Menu;
        public override Color MenuBorder => palette.Border;
        public override Color MenuItemBorder => palette.Border;
        public override Color MenuItemSelected => palette.Hover;
        public override Color MenuItemSelectedGradientBegin => palette.Hover;
        public override Color MenuItemSelectedGradientEnd => palette.Hover;
        public override Color MenuItemPressedGradientBegin => palette.Hover;
        public override Color MenuItemPressedGradientMiddle => palette.Hover;
        public override Color MenuItemPressedGradientEnd => palette.Hover;
        public override Color ButtonSelectedHighlight => palette.Hover;
        public override Color ButtonSelectedGradientBegin => palette.Hover;
        public override Color ButtonSelectedGradientMiddle => palette.Hover;
        public override Color ButtonSelectedGradientEnd => palette.Hover;
        public override Color ButtonPressedGradientBegin => palette.Hover;
        public override Color ButtonPressedGradientMiddle => palette.Hover;
        public override Color ButtonPressedGradientEnd => palette.Hover;
        public override Color SeparatorDark => palette.Border;
        public override Color SeparatorLight => palette.Border;
        public override Color CheckBackground => palette.SelectionBack;
        public override Color CheckSelectedBackground => palette.SelectionBack;
        public override Color CheckPressedBackground => palette.SelectionBack;
    }
}

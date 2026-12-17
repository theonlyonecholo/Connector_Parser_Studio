using ParserCore;

namespace ParserDesigner;

/// <summary>Owns the editing session, shared controls and UI event wiring.</summary>
/// <remarks>Document actions, analysis, highlighting and toolbar creation live in separate partial files.</remarks>
internal sealed partial class MainForm : Form
{
    private readonly UndoRichTextBox message = new() { Dock = DockStyle.Fill, Font = Theme.MonoLargeFont, DetectUrls = false, HideSelection = false, WordWrap = false };
    private readonly TextBox pattern = Editor();
    private readonly TextBox source = Editor();
    private readonly TextBox report = Editor();
    private readonly Label status = new() { AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly CheckBox automatic = new() { Text = "Automatic", Checked = true, AutoSize = true };
    private readonly CheckBox ignoreCase = new() { Text = "IgnoreCase (i)", AutoSize = true };
    private readonly CheckBox multiline = new() { Text = "Multiline (m)", AutoSize = true };
    private readonly CheckBox singleline = new() { Text = "Singleline (s)", AutoSize = true };
    private readonly CheckBox full = new() { Text = "Entire message", AutoSize = true };
    private readonly CheckBox trim = new() { Text = "Trim spaces/tabs", AutoSize = true };
    private readonly NumericUpDown timeout = new() { Minimum = 10, Maximum = 2000, Value = 250, Increment = 50, Width = 65 };
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        RowHeadersVisible = false,
        MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    };
    private readonly TabControl tabs = new() { Dock = DockStyle.Fill };
    private readonly System.Windows.Forms.Timer debounce = new() { Interval = 250 };
    private readonly SemaphoreSlim worker = new(1, 1);
    private CancellationTokenSource? pending;
    private DebugResult? result;
    private PropertiesDocument? analyzedDocument;
    private string analyzedText = "";
    private IReadOnlyList<RegexGroupRegion> groupRegions = [];
    private int? activeRegexGroup;
    private string? path;
    /// <summary>The parser file's content when it was opened or last saved here; Save warns when the file changed since.</summary>
    private FileFingerprint? savedFingerprint;
    private bool dirty, regexDirty, loading, coloring, populating;
    private int revision;
    private TextBoxBase? lastEditor;
    /// <summary>The editor that last had the focus (Configuration .properties before any other), for View → Find / Replace.</summary>
    private TextBoxBase LastEditor => lastEditor is { IsDisposed: false } editor ? editor : source;

    private static TextBox Editor() => new UndoTextBox()
    {
        Multiline = true,
        AcceptsTab = true,
        AcceptsReturn = true,
        WordWrap = false,
        ScrollBars = ScrollBars.Both,
        Dock = DockStyle.Fill,
        Font = Theme.MonoFont,
        MaxLength = 0
    };

    private readonly Label caretPosition = new() { AutoSize = true, Anchor = AnchorStyles.Right, Padding = new Padding(12, 0, 0, 0) };
    private readonly Label messageCaption = new() { Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly Label patternCaption = new() { Dock = DockStyle.Fill, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
    private readonly LinkLabel reloadMessage = new() { Text = "Reload message", AutoSize = true, Dock = DockStyle.Right, Visible = false, TextAlign = ContentAlignment.MiddleRight };
    private readonly SplitContainer messageSplit = new() { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 6 };
    private readonly SplitContainer patternSplit = new() { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 6 };
    private readonly SplitContainer debugSplit = new() { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 6 };
    private readonly LineNumberGutter sourceGutter;
    /// <summary>Default splitter positions: Message against the rest, the regex against the lower area, the debug grid against Diagnostics.</summary>
    internal static readonly IReadOnlyDictionary<string, double> DefaultShares = new Dictionary<string, double> { ["message"] = 0.2, ["pattern"] = 0.17, ["debug"] = 0.66 };
    private const string MessageHint = "tokens have distinct colors; see the Debug table legend; selected captures are blue";

    public MainForm()
    {
        pattern.WordWrap = true;
        pattern.ScrollBars = ScrollBars.Vertical;
        Size = new Size(1380, 980);
        MinimumSize = new Size(960, 750);
        StartPosition = FormStartPosition.CenterScreen;
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(10) };
        layout.RowStyles.Add(new(SizeType.AutoSize));
        layout.RowStyles.Add(new(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new(SizeType.Percent, 100));
        Controls.Add(layout);
        layout.Controls.Add(CreateToolbar(), 0, 0);

        // Message, the working pattern and the lower area are divided by splitters; their positions are remembered.
        var messageHeader = new Panel { Dock = DockStyle.Top };
        messageHeader.Controls.Add(messageCaption);
        messageHeader.Controls.Add(reloadMessage);
        messageSplit.Panel1.Controls.Add(message);
        messageSplit.Panel1.Controls.Add(messageHeader);
        var patternHeader = new Panel { Dock = DockStyle.Top };
        patternHeader.Controls.Add(patternCaption);
        patternSplit.Panel1.Controls.Add(pattern);
        patternSplit.Panel1.Controls.Add(patternHeader);
        messageSplit.Panel2.Controls.Add(patternSplit);

        var lower = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
        lower.ColumnStyles.Add(new(SizeType.Percent, 100));
        var options = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        options.Controls.AddRange([automatic, ignoreCase, multiline, singleline, full, trim,
            new Label { Text = "Timeout ms:", AutoSize = true, Padding = new Padding(0, 4, 0, 0) }, timeout]);
        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
        AddButton(actions, "Test / Debug (F5)", () => { tabs.SelectedIndex = 1; _ = AnalyzeAsync(); });
        AddButton(actions, "Stop", Stop);
        AddButton(actions, "◀ Previous capture", () => Step(-1));
        AddButton(actions, "Next capture ▶", () => Step(1));
        var statusRow = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        statusRow.ColumnStyles.Add(new(SizeType.Percent, 100));
        statusRow.ColumnStyles.Add(new(SizeType.AutoSize));
        statusRow.Controls.Add(status, 0, 0);
        statusRow.Controls.Add(caretPosition, 1, 0);
        lower.RowStyles.Add(new(SizeType.AutoSize));
        lower.RowStyles.Add(new(SizeType.AutoSize));
        lower.RowStyles.Add(new(SizeType.Absolute, 32));
        lower.RowStyles.Add(new(SizeType.Percent, 100));
        lower.Controls.Add(options, 0, 0);
        lower.Controls.Add(actions, 0, 1);
        lower.Controls.Add(statusRow, 0, 2);
        lower.Controls.Add(tabs, 0, 3);
        patternSplit.Panel2.Controls.Add(lower);
        layout.Controls.Add(messageSplit, 0, 1);
        // Caption and status rows follow the interface font.
        void SizeTextRows()
        {
            messageHeader.Height = patternHeader.Height = Theme.UiFont.Height + 8;
            lower.RowStyles[2].Height = Theme.UiFont.Height + 14;
        }
        SizeTextRows();
        Theme.Changed += SizeTextRows;
        FormClosed += (_, _) => Theme.Changed -= SizeTextRows;

        var configTab = new TabPage("Configuration .properties");
        sourceGutter = new LineNumberGutter(source);
        configTab.Controls.Add(source);
        configTab.Controls.Add(sourceGutter);
        var debugTab = new TabPage("Regex debug");
        debugSplit.Panel1.Controls.Add(grid);
        report.ReadOnly = true;
        debugSplit.Panel2.Controls.Add(report);
        debugTab.Controls.Add(debugSplit);
        tabs.TabPages.AddRange([configTab, debugTab]);
        foreach (string name in new[] { "Match", "Group", "Name / token", "Capture", "Success", "Position (0-based)", "Length", "Value" })
            grid.Columns.Add(name, name);
        grid.Columns[7].FillWeight = 240;
        foreach (DataGridViewColumn column in grid.Columns)
            column.SortMode = DataGridViewColumnSortMode.NotSortable;
        ListCopy.Attach(grid, row => (row.Tag as DebugRow)?.Value);
        grid.SelectionChanged += (_, _) => { if (!populating) HighlightSelected(); };
        reloadMessage.LinkClicked += (_, _) => Guard(ReloadMessage);
        foreach (var split in new[] { messageSplit, patternSplit, debugSplit })
        {
            var target = split;
            target.MouseDoubleClick += (_, _) => PaneLayout.Apply(target, DefaultShares[SplitKey(target)]);
            target.SizeChanged += (_, _) => ApplyPending(target);
        }
        FormClosed += (_, _) => PaneLayout.Save(PaneShares);
        message.SelectionChanged += (_, _) => ShowCaret(message);
        foreach (var editor in new[] { pattern, source, report })
        {
            var target = editor;
            ((UndoTextBox)target).ViewChanged += (_, _) => { if (target.Focused) ShowCaret(target); };
        }
        foreach (TextBoxBase editor in new TextBoxBase[] { message, pattern, source, report })
        {
            var target = editor;
            target.Enter += (_, _) => ShowCaret(target);
        }
        UpdateMessageCaption();
        UpdateFamilyControls();
        source.TextChanged += (_, _) => { if (!loading) { dirty = true; UpdateTitle(); Schedule(); } };
        pattern.TextChanged += (_, _) => { if (!loading) { regexDirty = true; UpdateTitle(); Schedule(); } };
        pattern.MouseUp += (_, _) => HighlightRegexGroup();
        pattern.KeyUp += (_, _) => HighlightRegexGroup();
        pattern.Enter += (_, _) => HighlightRegexGroup();
        message.TextChanged += (_, _) => { if (!coloring && !loading && !Theme.Restyling) { Schedule(); UpdateMessageCaption(); } };
        foreach (TextBoxBase editor in new TextBoxBase[] { message, pattern, source, report })
            editor.Enter += (_, _) => lastEditor = editor;
        // A theme change recolors the editors; repaint the capture highlights on top.
        void Repaint() => PaintHighlights(grid.SelectedRows.Count == 0 ? null : grid.SelectedRows[0].Tag as DebugRow);
        Theme.Changed += Repaint;
        FormClosed += (_, _) => Theme.Changed -= Repaint;
        foreach (var option in new[] { automatic, ignoreCase, multiline, singleline, full, trim })
            option.CheckedChanged += (_, _) => Schedule();
        timeout.ValueChanged += (_, _) => Schedule();
        debounce.Tick += (_, _) => { debounce.Stop(); _ = AnalyzeAsync(); };
        FormClosing += (_, e) => { if (!CanLeave()) e.Cancel = true; else { debounce.Stop(); pending?.Cancel(); } };
        FormClosed += (_, _) => debounce.Dispose();
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                tabs.SelectedIndex = 1;
                _ = AnalyzeAsync();
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                e.SuppressKeyPress = true;
                Guard(() => SaveFile(false));
            }
        };
        loading = true;
        source.Text = "# connector parser Regex Configuration File\r\nregex=status=(\\\\d+) message=(.*)\r\ntoken.count=2\r\ntoken[0].name=Status\r\ntoken[0].type=String\r\ntoken[1].name=Message\r\ntoken[1].type=String\r\nevent.deviceSeverity=Status\r\nevent.message=Message\r\nseverity.map.high.if.deviceSeverity=400..599\r\n";
        pattern.Text = new PropertiesDocument(source.Text).Get("regex");
        message.Text = "status=404 message=Resource missing";
        loading = false;
        UpdateTitle();
        ((UndoTextBox)source).ResetHistory();
        ((UndoTextBox)pattern).ResetHistory();
        message.ResetHistory();
        Theme.Apply(this);
        HelpUi.Describe(message, "regex", "Original log for testing. Pastel colors distinguish tokens; blue marks the selected group or capture.");
        HelpUi.Describe(pattern, "regex", "Decoded regex: enter, for example, \\d. Click inside a group to see its text; long expressions wrap visually.");
        HelpUi.Describe(source, "properties", "The full parser configuration. Backslashes are doubled in properties. Apply changes this text; Save writes it to disk.");
        HelpUi.Describe(report, "limits", "Diagnostics: regex errors, preview limits, token consistency and severity preview.");
        HelpUi.Describe(grid, "regex", "Regex matches and captures. Click a row to highlight its range; column headers have their own descriptions.");
        HelpUi.Describe(automatic, "regex", "Update the preview after a typing pause. When disabled, press F5.");
        HelpUi.Describe(ignoreCase, "regex", "Ignore letter case in the preview only (flag i).");
        HelpUi.Describe(multiline, "regex", "Flag m: ^ and $ work with individual lines. This does not combine log lines.");
        HelpUi.Describe(singleline, "regex", "Flag s: the dot also matches a newline.");
        HelpUi.Describe(full, "regex", "Require the entire message to match; otherwise the preview also finds partial matches.");
        HelpUi.Describe(trim, "regex", "Remove leading and trailing spaces and tabs in the preview. Positions remain relative to the original text.");
        HelpUi.Describe(timeout, "limits", "Time limit per regex operation in milliseconds. On timeout, simplify the expression or adjust the limit.");
        Controls.Add(Theme.Header("PARSER STUDIO", "connector  /  Configuration editor and regex debugger"));
        Shown += (_, _) =>
        {
            ApplyPaneLayout(PaneLayout.Load());
            Schedule();
        };
    }

    private string SplitKey(SplitContainer split) => split == messageSplit ? "message" : split == patternSplit ? "pattern" : "debug";

    // Minimum panel sizes per splitter, and positions still waiting for their splitter to get a size
    // (the debug splitter is on a tab page that has no size until it is first shown).
    private static readonly Dictionary<string, (int Panel1, int Panel2)> Minimums = new()
    {
        ["message"] = (60, 320),
        ["pattern"] = (48, 240),
        ["debug"] = (60, 40)
    };
    private readonly Dictionary<string, double> pendingShares = [];

    /// <summary>The splitter positions as shares, as saved when the window closes.</summary>
    internal IReadOnlyDictionary<string, double> PaneShares => new[] { messageSplit, patternSplit, debugSplit }
        .ToDictionary(SplitKey, split => pendingShares.TryGetValue(SplitKey(split), out double pending) ? pending : PaneLayout.Share(split));

    /// <summary>Applies the saved (or default) splitter positions, each as soon as its splitter has room.</summary>
    internal void ApplyPaneLayout(IReadOnlyDictionary<string, double> saved)
    {
        foreach (var split in new[] { messageSplit, patternSplit, debugSplit })
        {
            string key = SplitKey(split);
            pendingShares[key] = saved.TryGetValue(key, out double share) ? share : DefaultShares[key];
            ApplyPending(split);
        }
    }

    private void ApplyPending(SplitContainer split)
    {
        string key = SplitKey(split);
        if (!pendingShares.TryGetValue(key, out double share))
            return;
        var (panel1, panel2) = Minimums[key];
        int size = (split.Orientation == Orientation.Horizontal ? split.Height : split.Width) - split.SplitterWidth;
        if (size < panel1 + panel2)
            return;
        PaneLayout.SetMinimums(split, panel1, panel2);
        PaneLayout.Apply(split, share);
        pendingShares.Remove(key);
    }

    private void ShowCaret(TextBoxBase editor) => caretPosition.Text = LineNumberGutter.CaretText(editor);

}

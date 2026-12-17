using System.Text;
using System.Text.RegularExpressions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AvaloniaEdit;
using ParserCore;

namespace ParserDesigner.CrossPlatform;

/// <summary>Owns the native editing session. Background previews use immutable snapshots and revision guards.</summary>
internal sealed partial class MainWindow : Window
{
    /// <summary>Release version from csharp/Directory.Build.props, shown in the title bar.</summary>
    internal static readonly string AppVersion = typeof(MainWindow).Assembly.GetName().Version is { } v ? $"{v.Major}.{v.Minor}.{v.Build}" : "";
    internal const string Example = "# connector parser Regex Configuration File\nregex=status=(\\\\d+) message=(.*)\ntoken.count=2\ntoken[0].name=Status\ntoken[0].type=String\ntoken[1].name=Message\ntoken[1].type=String\nevent.deviceSeverity=Status\nevent.message=Message\nseverity.map.high.if.deviceSeverity=400..599\n";
    internal readonly TextEditor Source = Ui.PropertiesEditor(Example);
    internal readonly TextEditor Pattern = Ui.RegexEditor(@"status=(\d+) message=(.*)");
    internal readonly TextEditor Message = Ui.Editor("status=404 message=Resource missing");
    private readonly TextEditor report = Ui.Editor(readOnly: true);
    private readonly ListBox captures = new();
    private readonly TextBlock status = Ui.Label("Ready");
    private readonly TextBlock eventCounter = Ui.Label("");
    private readonly Button previousEventButton;
    private readonly Button nextEventButton;
    private readonly StackPanel eventNavigator;
    private int currentEvent;
    private bool scrollToEvent;
    private const string MessageHint = "token colors follow capture groups or structured field locations";
    private readonly TextBlock messageLabel = Ui.Label("MESSAGE · " + MessageHint);
    private readonly TextBlock caretPosition = Ui.Label("");
    private Button reloadMessageButton = null!;
    /// <summary>Full path of the file last loaded into Message, and its text as loaded; null when Message did not come from a file.</summary>
    private string? messageFile, messageFileText;
    private readonly TextBlock patternLabel = Ui.Label("REGEX · click inside a capturing group to locate its text");
    private readonly TextBlock elementsTabHeader = Ui.Label("Regex elements", 14);
    private readonly TextBlock capturesTabHeader = Ui.Label("Regex captures", 14);
    private readonly CheckBox automatic = new() { Content = "Automatic", IsChecked = true };
    private readonly CheckBox ignoreCase = new() { Content = "Ignore case" };
    private readonly CheckBox multiline = new() { Content = "Multiline" };
    private readonly CheckBox singleline = new() { Content = "Singleline" };
    private readonly CheckBox entire = new() { Content = "Entire message" };
    private readonly CheckBox trim = new() { Content = "Trim spaces/tabs" };
    private readonly NumericUpDown timeout = new() { Minimum = 10, Maximum = 2000, Value = 250, Increment = 50, Width = 150 };
    private readonly Button submessagesButton;
    private readonly Button presetsButton;
    private readonly Button groupButton;
    private readonly Button javaCheckButton;
    private readonly Button writePatternButton;
    private readonly Button loadPatternButton;
    private readonly CaptureHighlighter painter;
    private readonly DispatcherTimer debounce = new() { Interval = TimeSpan.FromMilliseconds(300) };
    private readonly SemaphoreSlim worker = new(1);
    private CancellationTokenSource? previewCancellation;
    private int revision;
    private bool closing, allowClose, checkingClose, loading;
    private string savedSource = Example, savedPattern = @"status=(\d+) message=(.*)";
    private string? path;
    /// <summary>The parser file's content when it was opened or last saved here; Save warns when the file changed since.</summary>
    private FileFingerprint? savedFingerprint;
    private DebugResult? result;
    private JsonEvaluationResult? jsonResult;
    private IReadOnlyList<JsonLeaf> jsonLeaves = [];
    private StructuredEvaluationResult? structuredResult;
    private IReadOnlyList<StructuredLeaf> structuredLeaves = [];
    private IReadOnlyList<RegexGroupRegion> groups = [];
    private readonly TabControl tabs;
    private readonly ListBox elements = new();
    private IReadOnlyList<RegexElement> elementResults = [];
    private ElementDebugResult? elementPreview;
    private bool selectingElement;
    private bool syncingFromMessage;
    private bool movingMessageCaret;
    /// <summary>True while a Message text change is applied; caret moves in that window come from the edit, not the user.</summary>
    private bool editingMessage;
    private (string Text, string Tone) analysisStatus = ("Ready", "neutral");
    internal bool IsDirty => Source.Text != savedSource || Pattern.Text != savedPattern;
    // A pasted parser with plain absolute paths fits JSON and XML; an XML sample in Message decides (see SampleFamilyHint).
    private string? InspectionName => ParserInspection.SampleFamilyHint(Source.Text, path, Message.Text) ?? path;
    internal string ParserFamily
    {
        get
        {
            try
            {
                return ParserInspection.Inspect(Source.Text, InspectionName).Family;
            }
            catch (FormatException) { return "Unknown"; }
        }
    }
    internal bool IsJsonMode => ParserFamily == "JSON";
    /// <summary>Below this window width the infrequent commands move into More….</summary>
    internal const double OverflowWidth = 1100;
    private readonly Button[] overflowCommands;
    private readonly Button moreButton;
    /// <summary>True while the infrequent commands are in More… instead of the toolbar.</summary>
    internal bool CommandsOverflow => moreButton.IsVisible;
    internal void UpdateOverflow(double width)
    {
        bool narrow = width > 0 && width < OverflowWidth;
        moreButton.IsVisible = narrow;
        foreach (var command in overflowCommands)
            command.IsVisible = !narrow;
    }
    private static bool IsStructuredFamily(string family) => family is "Delimited" or "Key-value" or "XML" or "Database" or "SNMP";

    // Default height proportions of the Message, pattern and lower work-area panes.
    private static readonly double[] DefaultPaneWeights = [100, 80, 440];

    public MainWindow()
    {
        Ui.Setup(this, "Connector Parser Studio · New parser · " + AppVersion, 1240, 820);
        MinWidth = 880;
        MinHeight = 760;
        painter = CaptureHighlighter.Attach(Message);
        var subtitle = Appearance.ScaleFont(new TextBlock { Text = "connector · Cross-platform workbench" }, 12);
        Appearance.Use(subtitle, TextBlock.ForegroundProperty, Appearance.HeaderSubtle);
        themeChoice.SelectedIndex = (int)Appearance.Current.Theme;
        themeChoice.SelectionChanged += (_, _) => ChangeAppearance();
        Ui.Tip(themeChoice, "Color theme. System follows the operating system's light or dark setting. Saved for this user.");
        Avalonia.Automation.AutomationProperties.SetName(themeChoice, "Theme");
        var appearance = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Children = { themeChoice, Ui.AsyncButton("Fonts…", () => Ui.Guard(this, () => new FontsDialog().ShowDialog(this)),
                "Choose the font and text size of the interface and of the text editors. Saved for this user."),
                Ui.Help(this, HelpTopicForMode) }
        };
        var header = new Border
        {
            Padding = new Thickness(16, 8),
            Child = Ui.Columns("*,Auto", Ui.Stack(Appearance.ScaleFont(new TextBlock { Text = "PARSER STUDIO", Foreground = Brushes.White }, 19), subtitle), appearance)
        };
        Appearance.Use(header, Border.BackgroundProperty, Appearance.HeaderBackground);
        Button Command(string name, Func<Task> action, string hint) => Ui.AsyncButton(name, () => Ui.Guard(this, action), hint);
        string HelpTopicForMode() => ParserFamily switch
        {
            "JSON" => "json",
            "Delimited" or "Key-value" or "XML" or "Database" or "SNMP" => "parser-formats",
            _ => "start"
        };
        submessagesButton = Command("Submessages…", EditSubmessagesAsync, "Edit message IDs, ordered body patterns and mappings (regex parsers).");
        // Infrequent commands move into More… when the window is narrow (OverflowWidth).
        overflowCommands = [
            Command("Category maps…", EditCategoryMapsAsync, "Create CSV category maps and edit the persistent category dictionary."),
            Command("Severity / processors…", EditAdvancedAsync, "Normalize severity and configure downstream parsers (regex, JSON, delimited, key-value, XML, CSV maps, NT subparser)."),
            Command("CEF events…", () => EventPreviewDialog.ForCef(Message.Text).ShowDialog(this),
                "Read the lines in Message as CEF events, as the connector's native CEF parsing does, and check the fields, escaping and dates.")];
        moreButton = Ui.Button("More…", () => { }, "Commands hidden while the window is narrow: Category maps, Severity / processors and CEF events.");
        var moreMenu = new MenuFlyout();
        foreach (var hidden in overflowCommands)
        {
            var target = hidden;
            var item = new MenuItem { Header = target.Content };
            item.Click += (_, _) => target.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
            moreMenu.Items.Add(item);
        }
        moreButton.Flyout = moreMenu;
        moreButton.IsVisible = false;
        // Commands are grouped by task: files, parser definition, and testing, in one wrapping row.
        var toolbar = Ui.Bar([
            .. Ui.Group("File", false,
                Command("New…", NewParserAsync, "Start a new parser from a template (Regex, JSON, Delimited, Key-value, XML, Database, or SNMP trap)."),
                Command("Save", () => SaveAsync(false), "Save configuration and optionally synchronize the working pattern/setting. Ctrl+S."),
                Command("Save as…", () => SaveAsync(true), "Save the parser to another file."),
                Command("Load message…", LoadMessageAsync, "Load a sample log, JSON, CSV, or XML file into Message."),
                RecentButton()),
            .. Ui.Group("Parser", true,
                Command("Open parser…", OpenAsync, "Open a .properties parser configuration."),
                Command("Tokens…", EditTokensAsync, "Configure named tokens and formats for the active parser family."),
                submessagesButton,
                Command("Event mapping…", EditMappingAsync, "Assign tokens, constants or expressions to event fields and additionaldata entries."),
                overflowCommands[0],
                overflowCommands[1]),
            .. Ui.Group("Testing", true,
                Command("Event preview / tests…", () => new EventPreviewDialog(Source.Text, Message.Text,
                    path is null ? null : Path.GetDirectoryName(path), InspectionName).ShowDialog(this),
                    "Inspect configuration compatibility, final event fields, schema checks, downstream processors and expected-field tests."),
                overflowCommands[2],
                Command("Test log file…", OpenBatchAsync, "Batch-test logs, JSON/NDJSON, CSV, XML, or database sample rows and inspect routes.")),
            moreButton]);
        SizeChanged += (_, e) => UpdateOverflow(e.NewSize.Width);
        previousEventButton = Command("Previous event", () => MoveEventAsync(-1), "Show tokens and highlights for the previous event loaded in Message.");
        nextEventButton = Command("Next event", () => MoveEventAsync(1), "Show tokens and highlights for the next event loaded in Message.");
        eventNavigator = new StackPanel
        {
            Orientation = Avalonia.Layout.Orientation.Horizontal,
            Spacing = 8,
            IsVisible = false,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Children = { previousEventButton, eventCounter, nextEventButton }
        };
        eventCounter.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        status.TextWrapping = TextWrapping.Wrap;
        status.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        caretPosition.Margin = new Thickness(12, 0, 0, 0);
        Appearance.Use(caretPosition, TextBlock.ForegroundProperty, Appearance.MutedText);
        Ui.Tip(caretPosition, "Caret line and column in the editor you are working in.");
        var statusRow = Ui.Columns("*,Auto,Auto", status, eventNavigator, caretPosition);
        var options = Ui.Bar(automatic, ignoreCase, multiline, singleline, entire, trim, Ui.Columns("Auto,Auto", Ui.Label("Timeout (ms)"), timeout));
        foreach (var check in new[] { automatic, ignoreCase, multiline, singleline, entire, trim })
        {
            check.Margin = new Thickness(0, 0, 16, 0);
            check.IsCheckedChanged += (_, _) =>
            {
                if (!settingMultiline)
                    Invalidate();
            };
        }
        // A Multiline click by the user wins over the automatic choice until another message is loaded.
        multiline.IsCheckedChanged += (_, _) => multilineChosen |= !settingMultiline && !loading;
        timeout.ValueChanged += (_, _) => Invalidate();
        Ui.Tip(automatic, "Refresh after a typing pause. Turn off to run with F5 only.");
        Ui.Tip(ignoreCase, "Preview flag i; ignores letter case. Not saved to the parser.");
        Ui.Tip(multiline, "Preview flag m changes ^ and $ boundaries; it does not assemble multiline log events. Turned on automatically when Message has several lines and the regex uses ^ or $; your own choice is kept until another message is loaded.");
        Ui.Tip(singleline, "Preview flag s makes the dot match newlines.");
        Ui.Tip(entire, "Require a whole-input match. File testing always uses whole-event matching.");
        Ui.Tip(trim, "Trim spaces/tabs at both ends for preview; keep original capture positions.");
        Ui.Tip(timeout, "Time limit for each regex operation, from 10 to 2000 milliseconds.");
        Ui.Tip(Pattern, "Working regex, JSON/XML trigger location, delimiter, key-value delimiters, or database SQL query.");
        Ui.Tip(Source, "Java properties syntax. Backslashes are doubled here. Changes remain in memory until Save.");
        Ui.Tip(Message, "Paste a sample log, JSON, CSV, key-value, XML, or database sample row. Extracted tokens are highlighted.");
        Ui.Tip(captures, "Extracted captures or structured tokens. Click to highlight in Message; click a highlighted value in Message to select its row. Ctrl+C copies the row; right-click to copy the full value or all rows.");
        Ui.Tip(elements, "Regex elements, or the JSON/XML/CSV fields found in Message. Ctrl+C copies the row; right-click to copy the full value or all rows.");
        presetsButton = Command("Regex presets…", () => RegexEditorActions.PresetsAsync(this, Pattern), "Manage saved regex presets and replace matching selected text.");
        groupButton = Command("Group selection", () => { RegexEditorActions.Group(Pattern); return Task.CompletedTask; }, "Wrap selected regex text in a capturing group. This changes group numbering; review tokens.");
        javaCheckButton = Command("Java regex check…", () => new JavaRegexDialog(Pattern.Text, Message.Text,
            ignoreCase.IsChecked == true, multiline.IsChecked == true, singleline.IsChecked == true).ShowDialog(this),
            "Compare the regex in java.util.regex (connector) and .NET (this preview) for the events in Message.");
        writePatternButton = Command("Write regex to configuration", () => { WritePattern(); return Task.CompletedTask; }, "Write the working pattern/trigger/delimiter/query into configuration.");
        loadPatternButton = Command("Load regex from configuration", ReadPatternAsync, "Load regex, trigger location, delimiter, or query from configuration into the working field.");
        var actions = Ui.Bar(Command("Test / Debug (F5)", () => AnalyzeAsync(true), "Inspect regex elements/captures or structured token extractions from the current Message."),
            presetsButton,
            groupButton,
            javaCheckButton,
            Ui.Button("Previous element", () => MoveElement(-1)), Ui.Button("Next element", () => MoveElement(1)),
            Ui.Button("Stop", Stop, "Cancel the preview; a running regex is bounded by its timeout."),
            writePatternButton,
            loadPatternButton, Command("Check configuration", CheckConfigurationAsync, "Show suggested fixes in Diagnostics."));
        tabs = new TabControl
        {
            ItemsSource = new[]
            {
                new TabItem { Header = Ui.Label("Configuration .properties", 14), Content = Source },
                new TabItem { Header = elementsTabHeader, Content = elements },
                new TabItem { Header = capturesTabHeader, Content = Ui.Rows("Auto,*", Ui.Bar(Ui.Button("Previous capture", () => MoveCapture(-1)), Ui.Button("Next capture", () => MoveCapture(1))), captures) },
                new TabItem { Header = Ui.Label("Diagnostics", 14), Content = report }
            }
        };
        // Three proportional panes share the card: Message, the working pattern, and the lower work area
        // (options, actions, status and result tabs). Star rows with minimum heights keep every pane on screen
        // however far a splitter is dragged; double-clicking a splitter restores the default proportions.
        reloadMessageButton = Ui.AsyncButton("Reload message", () => Ui.Guard(this, ReloadMessageAsync), "Read the loaded message file again, for example after it changed on disk.");
        reloadMessageButton.IsVisible = false;
        // Compact, so showing it does not make the Message label row taller.
        reloadMessageButton.MinHeight = 0;
        reloadMessageButton.Padding = new Thickness(6, 0);
        Appearance.ScaleFont(reloadMessageButton, 12);
        var messagePane = Ui.Rows("Auto,*", Ui.Columns("*,Auto", messageLabel, reloadMessageButton), Message);
        var patternPane = Ui.Rows("Auto,*", patternLabel, Pattern);
        var controlsPane = Ui.Stack(options, actions, statusRow);
        controlsPane.Spacing = 0;
        var lowerPane = Ui.Rows("Auto,*", controlsPane, tabs);
        messagePane.RowSpacing = patternPane.RowSpacing = 2;
        Message.MinHeight = 48;
        Pattern.MinHeight = 36;
        double[] startWeights = PaneLayout.Load() ?? DefaultPaneWeights;
        var messageRow = new RowDefinition(new GridLength(startWeights[0], GridUnitType.Star)) { MinHeight = 70 };
        var patternRow = new RowDefinition(new GridLength(startWeights[1], GridUnitType.Star)) { MinHeight = 56 };
        var lowerRow = new RowDefinition(new GridLength(startWeights[2], GridUnitType.Star)) { MinHeight = 240 };
        // Pane heights are remembered as proportions, so they suit any window size next time.
        Closed += (_, _) => PaneLayout.Save([messageRow.ActualHeight, patternRow.ActualHeight, lowerRow.ActualHeight]);
        var editors = new Grid { RowDefinitions = { messageRow, new RowDefinition(GridLength.Auto), patternRow, new RowDefinition(GridLength.Auto), lowerRow } };
        // The option and action bars wrap on narrow windows; the lower pane always keeps them plus a usable tab area.
        controlsPane.SizeChanged += (_, e) => lowerRow.MinHeight = e.NewSize.Height + 110;
        void ResetPanes()
        {
            messageRow.Height = new GridLength(DefaultPaneWeights[0], GridUnitType.Star);
            patternRow.Height = new GridLength(DefaultPaneWeights[1], GridUnitType.Star);
            lowerRow.Height = new GridLength(DefaultPaneWeights[2], GridUnitType.Star);
        }
        GridSplitter MakeSplitter()
        {
            var splitter = new GridSplitter { ResizeDirection = GridResizeDirection.Rows, Height = 6, Margin = new Thickness(0, 2) };
            Appearance.Use(splitter, GridSplitter.BackgroundProperty, Appearance.Splitter);
            Ui.Tip(splitter, "Drag to resize. Double-click to restore the default layout.");
            splitter.DoubleTapped += (_, _) => ResetPanes();
            return splitter;
        }
        Control[] editorRows = [messagePane, MakeSplitter(), patternPane, MakeSplitter(), lowerPane];
        for (int i = 0; i < editorRows.Length; i++)
        {
            Grid.SetRow(editorRows[i], i);
            editors.Children.Add(editorRows[i]);
        }
        Content = Ui.Rows("Auto,Auto,*", header, new Border { Padding = new Thickness(16, 0), Child = toolbar },
            new Border { Padding = new Thickness(16, 0, 16, 16), Child = Ui.Card(editors) });
        Source.TextChanged += (_, _) => { UpdateModeUi(); UpdateTitle(); Invalidate(); };
        report.DoubleTapped += (_, _) => GoToReportedLine();
        Ui.AddListCopy(elements, ElementValue);
        Ui.AddListCopy(captures, i => i >= 0 && i < captures.ItemCount ? CaptureValue(captures.Items[i]) : null);
        Ui.Tip(report, "Checker and preview diagnostics. Double-click a line that cites a configuration line number to jump to it. Right-click to copy.");
        Source.TextArea.Caret.PositionChanged += (_, _) => HighlightPropertyInMessage();
        Pattern.TextChanged += (_, _) => { UpdateTitle(); Invalidate(); };
        Message.TextChanged += (_, _) => { currentEvent = 0; UpdateMessageSource(); Invalidate(); };
        Pattern.TextArea.Caret.PositionChanged += (_, _) => HighlightGroup();
        foreach (var (editor, name) in new[] { (Message, "Message"), (Pattern, "Pattern"), (Source, "Configuration"), (report, "Diagnostics") })
        {
            editor.TextArea.Caret.PositionChanged += (_, _) => ShowCaretPosition(editor, name);
            editor.GotFocus += (_, _) => ShowCaretPosition(editor, name);
        }
        elements.SelectionChanged += (_, _) => SelectElement();
        captures.SelectionChanged += (_, _) =>
        {
            if (captures.SelectedItem is not null)
                PaintSelectedCapture();
        };
        // Only caret moves by the user select a row. Moves made by highlighting code (MoveMessageCaret) are ignored, and
        // so are moves caused by a text change (typing, paste, load): a posted selection could otherwise run after the
        // new analysis and replace the selected row.
        // The editor subscribed to UpdateFinished first, so it reports the edit's caret move before the flag clears.
        Message.Document.Changing += (_, _) => editingMessage = true;
        Message.Document.UpdateFinished += (_, _) => editingMessage = false;
        Message.TextArea.Caret.PositionChanged += (_, _) =>
        {
            if (!movingMessageCaret && !editingMessage)
                Dispatcher.UIThread.Post(SelectCaptureAtMessageCaret, DispatcherPriority.Background);
        };
        debounce.Tick += async (_, _) => { debounce.Stop(); await AnalyzeAsync(); };
        Opened += async (_, _) => await AnalyzeAsync();
        KeyDown += async (_, e) =>
        {
            if (e.Key == Key.F5)
            {
                e.Handled = true;
                await AnalyzeAsync(true);
            }
            if (e.Key == Key.S && (e.KeyModifiers.HasFlag(KeyModifiers.Control) || e.KeyModifiers.HasFlag(KeyModifiers.Meta)))
            {
                e.Handled = true;
                await Ui.Guard(this, () => SaveAsync(false));
            }
        };
        Ui.HelpKey(this, HelpTopicForMode);
        Closing += async (_, e) =>
        {
            if (allowClose || !IsDirty)
                return;
            e.Cancel = true;
            if (checkingClose)
                return;
            checkingClose = true;
            try
            {
                if (await ConfirmDiscardAsync())
                {
                    allowClose = true;
                    Close();
                }
            }
            finally { checkingClose = false; }
        };
        Closed += (_, _) => { closing = true; debounce.Stop(); previewCancellation?.Cancel(); };
    }

    private void UpdateModeUi()
    {
        string family = ParserFamily;
        bool isRegex = family is "Regex" or "Unknown";
        var colorizer = Pattern.TextArea.TextView.LineTransformers.OfType<SyntaxColorizer>().Single();
        if (colorizer.Enabled != isRegex)
        {
            colorizer.Enabled = isRegex;
            Pattern.TextArea.TextView.Redraw();
        }
        patternLabel.Text = family switch
        {
            "JSON" => "JSON TRIGGER LOCATION · e.g. / or /records · inspect JSON tokens in Captures and leaf paths in Elements",
            "Delimited" => @"DELIMITED SEPARATOR · e.g. , | ; or \t · inspect columns in Elements and tokens in Captures",
            "Key-value" => "KEY-VALUE DELIMITERS · key.delimiter (or key.delimiter | key.value.delimiter, e.g. && | =)",
            "XML" => "XML EVENT LOCATION · XPath (trigger.node.location, e.g. /Events/Event), dotted node path (unique.element.path, e.g. root.children(Event)) or XQuery (trigger.node.expression, e.g. $host/applications/application)",
            "Database" => "DATABASE SQL QUERY · simulated offline against JSON / CSV / key=value sample rows in Message",
            "SNMP" => "SNMP TRAP TYPES · trap.types, e.g. 0,1,6 (tokens matched by token[n].oid); empty for varbind order · paste traps into Message",
            _ => "REGEX · click inside a capturing group to locate its text"
        };
        elementsTabHeader.Text = family switch
        {
            "JSON" => "JSON fields",
            "Delimited" => "Delimited columns",
            "Key-value" => "Key-value pairs",
            "XML" => "XML fields",
            "Database" => "Database columns",
            "SNMP" => "SNMP varbinds",
            _ => "Regex elements"
        };
        capturesTabHeader.Text = isRegex ? "Regex captures" : $"{family} tokens";
        string writeLabel = isRegex ? "Write regex to configuration" : "Write setting to configuration";
        string loadLabel = isRegex ? "Load regex from configuration" : "Load setting from configuration";
        if (!Equals(writePatternButton.Content, writeLabel))
        {
            writePatternButton.Content = writeLabel;
            Avalonia.Automation.AutomationProperties.SetName(writePatternButton, writeLabel);
        }
        if (!Equals(loadPatternButton.Content, loadLabel))
        {
            loadPatternButton.Content = loadLabel;
            Avalonia.Automation.AutomationProperties.SetName(loadPatternButton, loadLabel);
        }
        ignoreCase.IsEnabled = isRegex;
        multiline.IsEnabled = isRegex;
        singleline.IsEnabled = isRegex;
        entire.IsEnabled = isRegex;
        trim.IsEnabled = isRegex;
        timeout.IsEnabled = isRegex;
        presetsButton.IsEnabled = isRegex;
        javaCheckButton.IsEnabled = isRegex;
        groupButton.IsEnabled = isRegex;
        submessagesButton.IsEnabled = isRegex;
    }

    private static string ReadWorkingPatternFromDoc(PropertiesDocument doc, string family) => WorkingSetting.Read(doc, family);
    private static void WriteWorkingPatternToDoc(PropertiesDocument doc, string family, string pattern) => WorkingSetting.Write(doc, family, pattern);
    private static bool IsPatternSynced(PropertiesDocument doc, string family, string workingPattern) => WorkingSetting.InSync(doc, family, workingPattern);

    private static string SuggestedFileNameForFamily(string family) => WorkingSetting.SuggestedFileName(family);

    private void UpdateTitle() => Title = $"Connector Parser Studio · {Path.GetFileName(path) ?? "New parser"}{(IsDirty ? " *" : "")}"
        + (MessageSourceName is { } message ? $" · Message: {message}" : "") + $" · {AppVersion}";
    /// <summary>File name of the loaded message, marked "(edited)" once Message no longer matches it; null when not loaded from a file.</summary>
    internal string? MessageSourceName => messageFile is null ? null
        : Path.GetFileName(messageFile) + (MessageMatchesFile ? "" : " (edited)");
    // Runs several times per edit and Message can hold megabytes: the answer is cached per document version, and the
    // comparison checks the length first, then compares in chunks and stops at the first difference.
    private (object? Version, string? FileText, bool Matches) messageMatchCache;
    private bool MessageMatchesFile
    {
        get
        {
            if (messageFileText is null)
                return false;
            var document = Message.Document;
            object? version = document.Version;
            if (version is not null && ReferenceEquals(messageMatchCache.Version, version) && ReferenceEquals(messageMatchCache.FileText, messageFileText))
                return messageMatchCache.Matches;
            bool matches = DocumentEquals(document, messageFileText);
            messageMatchCache = (version, messageFileText, matches);
            return matches;
        }
    }
    /// <summary>True when the document holds exactly <paramref name="text"/>, compared without copying the whole document.</summary>
    internal static bool DocumentEquals(AvaloniaEdit.Document.TextDocument document, string text)
    {
        if (document.TextLength != text.Length)
            return false;
        const int Chunk = 16384;
        for (int offset = 0; offset < text.Length; offset += Chunk)
        {
            int length = Math.Min(Chunk, text.Length - offset);
            if (!document.GetText(offset, length).AsSpan().SequenceEqual(text.AsSpan(offset, length)))
                return false;
        }
        return true;
    }
    /// <summary>Records the file loaded into Message (null forgets it) and shows it in the title and the Message label.</summary>
    private void SetMessageSource(string? file, string? text)
    {
        messageFile = file;
        messageFileText = text;
        multilineChosen = false;
        UpdateMessageSource();
    }
    private bool multilineChosen, settingMultiline;
    /// <summary>
    /// Ticks Multiline for a regex preview of a multi-line Message when the regex anchors with ^ or $, so each line is
    /// tested like the connector tests each event. Skipped once the user has set Multiline themselves for this message.
    /// </summary>
    private bool ApplyAutomaticMultiline()
    {
        if (multilineChosen || multiline.IsChecked == true || ParserFamily != "Regex" || !RegexDebugger.NeedsMultiline(Pattern.Text, Message.Text))
            return false;
        settingMultiline = true;
        try
        {
            multiline.IsChecked = true;
        }
        finally
        {
            settingMultiline = false;
        }
        return true;
    }
    private const string AutomaticMultilineNote = " Multiline was turned on: Message has several lines and the regex uses ^ or $, so each line is tested as one event, as the connector does.";
    private void ShowCaretPosition(TextEditor editor, string name)
    {
        if (editor.IsKeyboardFocusWithin)
            caretPosition.Text = $"{name} · Ln {editor.TextArea.Caret.Line}, Col {editor.TextArea.Caret.Column}";
    }
    private void UpdateMessageSource()
    {
        reloadMessageButton.IsVisible = messageFile is not null && Path.IsPathFullyQualified(messageFile);
        string? name = MessageSourceName;
        messageLabel.Text = name is null ? "MESSAGE · " + MessageHint : $"MESSAGE · {name} · {MessageHint}";
        ToolTip.SetTip(messageLabel, messageFile is null
            ? "Message was typed, pasted or comes from a template. Load message… shows the file name here."
            : $"Loaded from {messageFile}" + (MessageMatchesFile ? "" : "\nMessage was edited after loading; the file is unchanged."));
        UpdateTitle();
    }
    internal RegexOptions Options => (ignoreCase.IsChecked == true ? RegexOptions.IgnoreCase : RegexOptions.None)
        | (multiline.IsChecked == true ? RegexOptions.Multiline : RegexOptions.None)
        | (singleline.IsChecked == true ? RegexOptions.Singleline : RegexOptions.None);
    private void Invalidate()
    {
        revision++;
        previewCancellation?.Cancel();
        debounce.Stop();
        result = null;
        jsonResult = null;
        jsonLeaves = [];
        structuredResult = null;
        structuredLeaves = [];
        painter.Paint(Message, []);
        captures.ItemsSource = null;
        elementResults = [];
        elementPreview = null;
        elements.ItemsSource = null;
        if (loading || closing)
            return;
        status.Text = "Preview out of date. Press F5 to evaluate.";
        if (automatic.IsChecked == true)
            debounce.Start();
    }
    private void Stop()
    {
        revision++;
        debounce.Stop();
        previewCancellation?.Cancel();
        status.Text = "Evaluation stopped.";
    }
    /// <summary>Sets the status line and remembers it, so caret-driven token status can return to it.</summary>
    private void SetStatus(string text, string tone = "neutral")
    {
        analysisStatus = (text, tone);
        ShowStatus(text, tone);
    }
    internal void ShowStatus(string text, string tone)
    {
        status.Text = text;
        statusTone?.Dispose();
        statusTone = Appearance.Track(status, TextBlock.ForegroundProperty, tone switch
        {
            "error" => Appearance.ErrorText,
            "warn" => Appearance.WarningText,
            "ok" => Appearance.OkText,
            _ => Appearance.NeutralText
        });
    }
    private IDisposable? statusTone;
    private readonly ComboBox themeChoice = new() { ItemsSource = new[] { "Light", "Dark", "System theme" }, MinWidth = 130 };
    private void ChangeAppearance()
    {
        if (Application.Current is not { } app || themeChoice.SelectedIndex < 0)
            return;
        // Fonts are chosen in the Fonts dialog and kept here.
        var settings = Appearance.Current with
        {
            Theme = (ThemeChoice)themeChoice.SelectedIndex
        };
        if (settings == Appearance.Current)
            return;
        if (Appearance.Change(app, settings) is { } problem)
            ShowStatus(problem, "warn");
    }
    /// <summary>Full text behind an element row (JSON/structured leaf value, or the regex element expression).</summary>
    private string? ElementValue(int index) =>
        index < 0 ? null
        : jsonResult is not null ? (index < jsonLeaves.Count ? jsonLeaves[index].Value : null)
        : structuredResult is not null ? (index < structuredLeaves.Count ? structuredLeaves[index].Value : null)
        : index < elementResults.Count ? elementResults[index].Expression : null;

    /// <summary>Full, unshortened value of a token or capture row; null when it extracted nothing.</summary>
    private static string? CaptureValue(object? item) => item switch
    {
        CaptureItem { Row.Success: true } c => c.Row.Value,
        JsonCaptureItem { Token.Found: true } j => j.Token.Value,
        StructuredCaptureItem { Token.Found: true } t => t.Token.Value,
        _ => null
    };

    /// <summary>
    /// Jumps to the configuration line cited on the Diagnostics line under the caret. Only configuration citations count:
    /// "Line N · …" (Check configuration), "Duplicate key '…': lines N, M" and, when the configuration itself failed to load,
    /// "Line N: …". JSON, delimited, key-value and Java-check reports also say "Line N:" but mean Message lines.
    /// </summary>
    private void GoToReportedLine()
    {
        if (report.Document.TextLength == 0)
            return;
        var reportLine = report.Document.GetLineByOffset(Math.Clamp(report.CaretOffset, 0, report.Document.TextLength));
        string text = report.Document.GetText(reportLine.Offset, reportLine.Length);
        var match = ConfigurationLine().Match(text);
        if (!match.Success && reportIsConfigurationError)
            match = LoadErrorLine().Match(text);
        if (!match.Success || !int.TryParse(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value, out int number) || number < 1 || number > Source.Document.LineCount)
            return;
        var line = Source.Document.GetLineByNumber(number);
        tabs.SelectedIndex = 0;
        Dispatcher.UIThread.Post(() =>
        {
            Source.Focus();
            Source.Select(line.Offset, line.Length);
            Source.ScrollToLine(number);
        }, DispatcherPriority.Background);
        ShowStatus($"Configuration line {number}", "ok");
    }

    [System.Text.RegularExpressions.GeneratedRegex(@"^\s*(?:Warning: )?Line (\d+) · |^\s*(?:Warning: )?Duplicate key '.*?': lines (\d+)")]
    private static partial System.Text.RegularExpressions.Regex ConfigurationLine();
    [System.Text.RegularExpressions.GeneratedRegex(@"^\s*Line (\d+): ")]
    private static partial System.Text.RegularExpressions.Regex LoadErrorLine();
    /// <summary>True while Diagnostics shows a configuration load error, whose "Line N:" cites the configuration.</summary>
    private bool reportIsConfigurationError;

    private async Task CheckConfigurationAsync()
    {
        debounce.Stop();
        previewCancellation?.Cancel();
        int current = ++revision;
        string source = Source.Text;
        string? inspectionName = InspectionName;
        var issues = await Task.Run(() => ConfigurationDiagnostics.Check(source, inspectionName));
        if (closing || current != revision || Source.Text != source)
            return;
        reportIsConfigurationError = false;
        report.Text = issues.Count == 0 ? "No issues found by the local checker." : string.Join("\n\n", issues);
        tabs.SelectedIndex = 3;
        SetStatus(issues.Count == 0 ? "Configuration checked" : $"Configuration issues: {issues.Count}", issues.Count == 0 ? "ok" : "warn");
    }

    internal async Task AnalyzeAsync(bool switchTab = false)
    {
        debounce.Stop();
        previewCancellation?.Cancel();
        bool autoMultiline = ApplyAutomaticMultiline();
        previewCancellation = new();
        var cancellation = previewCancellation.Token;
        int current = ++revision;
        string pattern = Pattern.Text, text = Message.Text, source = Source.Text;
        string? inspectionName = InspectionName;
        int eventIndex = currentEvent;
        var options = Options;
        bool full = entire.IsChecked == true, trimValue = trim.IsChecked == true;
        int timeoutMs = (int)(timeout.Value ?? 250);
        string family;
        try
        {
            family = ParserInspection.Inspect(source, inspectionName).Family;
        }
        catch (FormatException ex)
        {
            SetStatus("Invalid configuration. See Diagnostics.", "error");
            reportIsConfigurationError = true;
            report.Text = ex.Message;
            if (switchTab)
                tabs.SelectedIndex = 3;
            return;
        }
        UpdateModeUi();
        SetStatus(family == "Regex" ? "Evaluating regex…" : $"Evaluating {family} parser…");
        try
        {
            await worker.WaitAsync(cancellation);
            if (family == "JSON")
            {
                JsonEvaluationResult evaluated;
                IReadOnlyList<JsonLeaf> leaves;
                IReadOnlyList<string> warnings;
                PropertiesDocument? doc = null;
                string configError = "";
                try
                {
                    (evaluated, leaves, warnings, doc, configError) = await Task.Run(() =>
                    {
                        PropertiesDocument? parsedDoc = null;
                        string err = "";
                        try
                        {
                            parsedDoc = new PropertiesDocument(source);
                            var draft = new PropertiesDocument(source);
                            draft.Set("trigger.node.location", JsonParserEvaluator.NormalizePath(pattern));
                            var evaluator = new JsonParserEvaluator(draft.Source);
                            var eval = evaluator.Evaluate(text, cancellation);
                            IReadOnlyList<JsonLeaf> foundLeaves;
                            try
                            {
                                foundLeaves = JsonParserEvaluator.InspectLeavesForEvent(text, pattern, eventIndex, cancellation);
                            }
                            catch (System.Text.Json.JsonException)
                            {
                                foundLeaves = [];
                            }
                            return (eval, foundLeaves, evaluator.Warnings, parsedDoc, err);
                        }
                        catch (FormatException ex)
                        {
                            err = ex.Message;
                            return (new JsonEvaluationResult(false, ex.Message, [], ex.Message), (IReadOnlyList<JsonLeaf>)[], (IReadOnlyList<string>)[], parsedDoc, err);
                        }
                    }, cancellation);
                }
                finally { worker.Release(); }
                if (closing || current != revision || cancellation.IsCancellationRequested)
                    return;
                jsonResult = evaluated;
                jsonLeaves = leaves;
                structuredResult = null;
                structuredLeaves = [];
                result = null;
                elementResults = [];
                elementPreview = null;
                selectingElement = true;
                try
                {
                    elements.ItemsSource = leaves.Select(l => $"{l.Path} ({l.SuggestedType}) → {(l.Value.Length > 100 ? l.Value[..100] + "…" : l.Value)}").ToArray();
                }
                finally { selectingElement = false; }
                if (currentEvent >= evaluated.Events.Count)
                    currentEvent = Math.Max(0, evaluated.Events.Count - 1);
                var firstEvent = CurrentJsonEvent;
                captures.ItemsSource = firstEvent?.Tokens.Select(t => new JsonCaptureItem(t, TokenType(doc, t.Index))).ToArray() ?? [];
                var jsonTooLong = OversizedTokenWarnings(firstEvent?.Tokens.Select(t => (t.Name, TokenType(doc, t.Index), t.Found ? t.Value : null)) ?? []);
                UpdateEventNavigator(evaluated.Events.Count);
                string jsonStatus = evaluated.Events.Count > 1 && firstEvent is not null
                    ? $"Event {currentEvent + 1} of {evaluated.Events.Count} ({firstEvent.TriggerPath}) · {firstEvent.Tokens.Count(t => t.Found)}/{firstEvent.Tokens.Count} tokens extracted. Use Previous/Next event, or Test log file… to check all events at once."
                    : evaluated.Status;
                SetStatus(jsonStatus + OversizedStatus(jsonTooLong), !evaluated.Success || configError.Length > 0 ? "error" : warnings.Count > 0 || jsonTooLong.Count > 0 ? "warn" : "ok");
                var diag = new StringBuilder("Mode: connector JSON parser preview.\n");
                foreach (string w in jsonTooLong)
                    diag.AppendLine("Warning: " + w);
                if (configError.Length > 0)
                    diag.AppendLine(configError);
                foreach (string w in warnings)
                    diag.AppendLine("Warning: " + w);
                if (evaluated.Error is not null)
                    diag.AppendLine("JSON error: " + evaluated.Error);
                if (doc is not null)
                {
                    var inspection = ParserInspection.Inspect(source, inspectionName);
                    if (inspection.Diagnostics.Count > 0)
                        diag.AppendLine(string.Join("\n", inspection.Diagnostics));
                    if (!IsPatternSynced(doc, family, pattern))
                        diag.AppendLine("The working trigger.node.location differs from the configuration. Synchronize before file testing.");
                    string sevToken = doc.Get("event.deviceSeverity");
                    var sevMatch = firstEvent?.Tokens.LastOrDefault(t => t.Found && t.Name == sevToken && t.Value is not null);
                    if (sevMatch is not null)
                        try
                        {
                            diag.AppendLine(AdvancedConfiguration.PreviewSeverity(doc, sevMatch.Value!));
                        }
                        catch (FormatException ex) { diag.AppendLine(ex.Message); }
                }
                diag.AppendLine($"Discovered JSON leaf paths under {JsonParserEvaluator.NormalizePath(pattern)}: {leaves.Count}.");
                reportIsConfigurationError = false;
                report.Text = diag.ToString();
                PaintJson();
                if (scrollToEvent && firstEvent?.Tokens.FirstOrDefault(t => t.Found && t.ValueIndex >= 0) is { } anchor)
                    ScrollMessageTo(anchor.ValueIndex, 0);
                scrollToEvent = false;
                if (switchTab && tabs.SelectedIndex == 0)
                    tabs.SelectedIndex = !evaluated.Success || configError.Length > 0 ? 3 : 2;
                return;
            }
            if (IsStructuredFamily(family))
            {
                StructuredEvaluationResult evaluated;
                IReadOnlyList<StructuredLeaf> leaves;
                PropertiesDocument? doc = null;
                string? snmpFileName = InspectionName;
                string configError = "";
                try
                {
                    (evaluated, leaves, doc, configError) = await Task.Run(() =>
                    {
                        PropertiesDocument? parsedDoc = null;
                        string err = "";
                        try
                        {
                            parsedDoc = new PropertiesDocument(source);
                            var draft = new PropertiesDocument(source);
                            WriteWorkingPatternToDoc(draft, family, pattern);
                            StructuredEvaluationResult eval;
                            IReadOnlyList<StructuredLeaf> foundLeaves;
                            switch (family)
                            {
                                case "Delimited":
                                    var delimEval = new DelimitedParserEvaluator(draft.Source);
                                    eval = delimEval.Evaluate(text, cancellation);
                                    string quoteText = draft.Get("quote");
                                    char? q = quoteText.Equals("none", StringComparison.OrdinalIgnoreCase) ? null : quoteText.Length > 0 ? quoteText[0] : '"';
                                    foundLeaves = DelimitedParserEvaluator.InspectLeaves(text, delimEval.Delimiter, q,
                                        draft.Get("trim.tokens").Equals("true", StringComparison.OrdinalIgnoreCase), cancellation);
                                    break;
                                case "Key-value":
                                    var kvEval = new KeyValueParserEvaluator(draft.Source);
                                    eval = kvEval.Evaluate(text, cancellation);
                                    foundLeaves = KeyValueParserEvaluator.InspectLeaves(text, kvEval.KeyDelimiter, kvEval.KeyValueDelimiter, cancellation);
                                    break;
                                case "XML":
                                    var xmlEval = new XmlParserEvaluator(draft.Source);
                                    eval = xmlEval.Evaluate(text, cancellation);
                                    try
                                    {
                                        foundLeaves = xmlEval.InspectEventLeaves(text, cancellation);
                                    }
                                    catch (Exception)
                                    {
                                        foundLeaves = [];
                                    }
                                    break;
                                case "SNMP":
                                    eval = new SnmpTrapParserEvaluator(draft.Source, snmpFileName).Evaluate(text, cancellation);
                                    foundLeaves = SnmpTrapParserEvaluator.InspectLeaves(text, cancellation);
                                    break;
                                default:
                                    var dbEval = new DatabaseParserEvaluator(draft.Source);
                                    eval = dbEval.Evaluate(text, cancellation);
                                    foundLeaves = DatabaseParserEvaluator.InspectLeaves(text, dbEval.Query, cancellation);
                                    break;
                            }
                            return (eval, foundLeaves, parsedDoc, err);
                        }
                        catch (FormatException ex)
                        {
                            err = ex.Message;
                            return (new StructuredEvaluationResult(false, ex.Message, [], ex.Message), (IReadOnlyList<StructuredLeaf>)[], parsedDoc, err);
                        }
                    }, cancellation);
                }
                finally { worker.Release(); }
                if (closing || current != revision || cancellation.IsCancellationRequested)
                    return;
                structuredResult = evaluated;
                structuredLeaves = leaves;
                jsonResult = null;
                jsonLeaves = [];
                result = null;
                elementResults = [];
                elementPreview = null;
                selectingElement = true;
                try
                {
                    elements.ItemsSource = leaves.Select(l => $"{l.Selector} ({l.SuggestedType}) → {(l.Value.Length > 100 ? l.Value[..100] + "…" : l.Value)}").ToArray();
                }
                finally { selectingElement = false; }
                if (currentEvent >= evaluated.Events.Count)
                    currentEvent = Math.Max(0, evaluated.Events.Count - 1);
                var firstEvent = CurrentStructuredEvent;
                captures.ItemsSource = firstEvent?.Tokens.Select(t => new StructuredCaptureItem(t, TokenType(doc, t.Index))).ToArray() ?? [];
                var structuredTooLong = OversizedTokenWarnings(firstEvent?.Tokens.Select(t => (t.Name, TokenType(doc, t.Index), t.Found ? t.Value : null)) ?? []);
                UpdateEventNavigator(evaluated.Events.Count);
                string structuredStatus = evaluated.Events.Count > 1 && firstEvent is not null
                    ? $"Event {currentEvent + 1} of {evaluated.Events.Count} · {firstEvent.Tokens.Count(t => t.Found)}/{firstEvent.Tokens.Count} tokens extracted. Use Previous/Next event, or Test log file… to check all events at once."
                    : evaluated.Status;
                SetStatus(structuredStatus + OversizedStatus(structuredTooLong), !evaluated.Success || configError.Length > 0 ? "error" : structuredTooLong.Count > 0 ? "warn" : "ok");
                var diag = new StringBuilder($"Mode: connector {family} parser preview.\n");
                foreach (string w in structuredTooLong)
                    diag.AppendLine("Warning: " + w);
                if (family == "SNMP")
                    diag.AppendLine("Traps from Message: the connector's trap dump (VarBind #n, OID, StringValue) or one OID = value line per varbind; an empty line or 'Received SNMP' starts the next trap.");
                if (family == "Database")
                    diag.AppendLine("Offline simulation: sample rows from Message (JSON, CSV with header, or key=value) are evaluated without a JDBC connection.");
                if (configError.Length > 0)
                    diag.AppendLine(configError);
                if (evaluated.Error is not null)
                    diag.AppendLine($"{family} error: {evaluated.Error}");
                if (doc is not null)
                {
                    var inspection = ParserInspection.Inspect(source, inspectionName);
                    if (inspection.Diagnostics.Count > 0)
                        diag.AppendLine(string.Join("\n", inspection.Diagnostics));
                    if (!IsPatternSynced(doc, family, pattern))
                        diag.AppendLine("The working setting differs from the configuration. Synchronize before file testing.");
                    string sevToken = doc.Get("event.deviceSeverity");
                    var sevMatch = firstEvent?.Tokens.FirstOrDefault(t => t.Found && t.Name == sevToken && t.Value is not null);
                    if (sevMatch is not null)
                        try
                        {
                            diag.AppendLine(AdvancedConfiguration.PreviewSeverity(doc, sevMatch.Value!));
                        }
                        catch (FormatException ex) { diag.AppendLine(ex.Message); }
                }
                diag.AppendLine($"Discovered {family} fields/leaves: {leaves.Count}.");
                reportIsConfigurationError = false;
                report.Text = diag.ToString();
                PaintStructured();
                if (switchTab && tabs.SelectedIndex == 0)
                    tabs.SelectedIndex = !evaluated.Success || configError.Length > 0 ? 3 : 2;
                return;
            }
            DebugResult analyzed;
            ElementDebugResult elementDebug;
            // A large log file is previewed from its start instead of refused; Test log file… reads all of it.
            string tested = RegexDebugger.LimitInput(text, out bool inputCut);
            try
            {
                analyzed = await Task.Run(() => RegexDebugger.Analyze(pattern, tested, options, full, trimValue, timeoutMs, cancellation), cancellation);
                elementDebug = await Task.Run(() => RegexElementDebugger.Analyze(pattern, tested, options, full, trimValue, timeoutMs, cancellation), cancellation);
            }
            finally { worker.Release(); }
            if (closing || current != revision || cancellation.IsCancellationRequested)
                return;
            result = analyzed;
            UpdateEventNavigator(0);
            jsonResult = null;
            jsonLeaves = [];
            structuredResult = null;
            structuredLeaves = [];
            elementResults = elementDebug.Elements;
            elementPreview = elementDebug;
            selectingElement = true;
            try
            {
                elements.ItemsSource = elementResults.Select(e => $"[{e.Start}..{e.Start + e.Length})  {e.Expression}  → " + (e.Captures.Count == 0 ? "no capture" : string.Join(", ", e.Captures.Take(12).Select(c => $"text[{c.Index}..{c.Index + c.Length})")))).ToArray();
            }
            finally { selectingElement = false; }
            groups = RegexGroupMap.Build(pattern, options);
            PropertiesDocument? regexDoc = null;
            string diagnostics = "Engine: .NET, not Java. Debug shows captures, not backtracking. Positions are UTF-16 indices.\nPreview switches are not saved to the parser.\n";
            try
            {
                regexDoc = new(source);
            }
            catch (FormatException ex) { diagnostics += ex.Message + "\n"; }
            // Only groups declared as tokens (group n = token[n-1], within token.count) reach the destination.
            int regexTokenCount = regexDoc is not null && int.TryParse(regexDoc.Get("token.count"), System.Globalization.NumberStyles.None,
                System.Globalization.CultureInfo.InvariantCulture, out int declaredTokens) ? declaredTokens : 0;
            // A repeated group yields one row per capture, but only its last capture becomes the token value.
            var tokenValues = analyzed.Rows.Where(r => r.Success && r.Group > 0 && r.Group <= regexTokenCount)
                .GroupBy(r => (r.Match, r.Group)).Select(g => g.MaxBy(r => r.Capture)!).ToHashSet();
            bool IsTokenValue(DebugRow r) => tokenValues.Contains(r);
            captures.ItemsSource = analyzed.Rows.Select(row => new CaptureItem(row, row.Group > 0 ? regexDoc?.Get($"token[{row.Group - 1}].name") ?? "" : "Entire match",
                IsTokenValue(row) ? TokenType(regexDoc, row.Group - 1) : null)).ToArray();
            var regexTooLong = OversizedTokenWarnings(analyzed.Rows.Where(IsTokenValue)
                .Select(r => (regexDoc!.Get($"token[{r.Group - 1}].name") is { Length: > 0 } n ? n : $"group {r.Group}", TokenType(regexDoc, r.Group - 1), (string?)r.Value)));
            if (autoMultiline)
                diagnostics += AutomaticMultilineNote.TrimStart() + " Untick Multiline to test the Message as one text.\n";
            string cutNote = "";
            if (inputCut)
            {
                int LineCount(string s) => s.TrimEnd('\r', '\n').Count(c => c == '\n') + 1;
                cutNote = $" Preview tested the first {LineCount(tested):N0} of {LineCount(text):N0} lines ({RegexDebugger.MaxInputLength:N0}-character limit); Test log file… reads the whole file.";
                diagnostics += cutNote.TrimStart() + "\n";
            }
            SetStatus((elementDebug.IsPartial ? elementDebug.Summary : analyzed.Status + $" ({analyzed.Milliseconds:F1} ms)") + OversizedStatus(regexTooLong)
                + cutNote + (autoMultiline ? AutomaticMultilineNote : ""),
                analyzed.Error is not null ? "error" : analyzed.Matches.Count > 0 && regexTooLong.Count == 0 && !inputCut ? "ok" : "warn");
            foreach (string w in regexTooLong)
                diagnostics += "Warning: " + w + "\n";
            if (analyzed.Error is not null)
                diagnostics += analyzed.Error + (analyzed.ErrorOffset is { } errorOffset ? $"\nRegex error position: {errorOffset}" : "") + "\n";
            if (regexDoc is not null)
            {
                diagnostics += string.Join("\n", ParserInspection.Inspect(source, inspectionName).Diagnostics) + "\n";
                if (regexDoc.Get("regex") != pattern)
                    diagnostics += "The working regex differs from the configuration. Synchronize before file testing.\n";
                int count = analyzed.Rows.Where(r => r.Match == 1 && r.Group > 0).Select(r => r.Group).Distinct().Count();
                if (analyzed.Matches.Count > 0 && regexDoc.Get("token.count") != count.ToString(System.Globalization.CultureInfo.InvariantCulture))
                    diagnostics += "token.count differs from the number of capture groups.\n";
                var severity = analyzed.Rows.LastOrDefault(r => r.Match == 1 && r.Group > 0 && r.Success && regexDoc.Get($"token[{r.Group - 1}].name") == regexDoc.Get("event.deviceSeverity"));
                if (severity is not null)
                    try
                    {
                        diagnostics += AdvancedConfiguration.PreviewSeverity(regexDoc, severity.Value) + "\n";
                    }
                    catch (FormatException ex) { diagnostics += ex.Message + "\n"; }
            }
            reportIsConfigurationError = false;
            report.Text = diagnostics + "\nElement debugger: " + elementDebug.Status;
            Paint();
            if (switchTab && tabs.SelectedIndex == 0)
                tabs.SelectedIndex = analyzed.Error is not null ? 3 : 2;
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { if (!closing && current == revision) { SetStatus(ex.Message, "error"); result = null; jsonResult = null; structuredResult = null; elementPreview = null; Paint(); if (switchTab && tabs.SelectedIndex == 0) tabs.SelectedIndex = 3; } }
    }
    private JsonEventResult? CurrentJsonEvent =>
        jsonResult is { Events.Count: > 0 } r ? r.Events[Math.Clamp(currentEvent, 0, r.Events.Count - 1)] : null;
    private StructuredEventResult? CurrentStructuredEvent =>
        structuredResult is { Events.Count: > 0 } r ? r.Events[Math.Clamp(currentEvent, 0, r.Events.Count - 1)] : null;
    private void UpdateEventNavigator(int count)
    {
        eventNavigator.IsVisible = count > 1;
        eventCounter.Text = count > 1 ? $"Event {currentEvent + 1} / {count}" : "";
        previousEventButton.IsEnabled = currentEvent > 0;
        nextEventButton.IsEnabled = currentEvent < count - 1;
    }
    private async Task MoveEventAsync(int direction)
    {
        int count = jsonResult?.Events.Count ?? structuredResult?.Events.Count ?? 0;
        if (count <= 1)
            return;
        int target = Math.Clamp(currentEvent + direction, 0, count - 1);
        if (target == currentEvent)
            return;
        currentEvent = target;
        scrollToEvent = true;
        await AnalyzeAsync();
    }
    private static string TokenType(PropertiesDocument? doc, int index) => doc?.Get($"token[{index}].type") ?? "";
    /// <summary>One warning per String token value longer than the destination limit (TokenLengthLimit).</summary>
    private static List<string> OversizedTokenWarnings(IEnumerable<(string Name, string Type, string? Value)> tokens) =>
        tokens.Where(t => TokenLengthLimit.Exceeds(t.Type, t.Value)).Select(t => TokenLengthLimit.Describe(t.Name, t.Value!.Length)).Distinct(StringComparer.Ordinal).ToList();
    private static string OversizedStatus(IReadOnlyCollection<string> warnings) => warnings.Count == 0 ? ""
        : $" · ⚠ {warnings.Count} String token value{(warnings.Count == 1 ? "" : "s")} over {TokenLengthLimit.Count(TokenLengthLimit.StringLimit)} characters (see Diagnostics)";
    /// <summary>"N chars · " prefix for a token row (flagged over the limit); empty for a null value.</summary>
    private static string LengthPart(string? type, string? value) => value is null ? "" : TokenLengthLimit.Label(type, value) + " · ";
    /// <summary>A regex capture row. <paramref name="Type"/> is the token[n].type when the row is a token value (the last
    /// capture of a group within token.count), or null for group 0, groups beyond token.count and earlier repetitions,
    /// which do not reach the destination and only show their length.</summary>
    private sealed record CaptureItem(DebugRow Row, string Token, string? Type = null)
    {
        public bool IsToken => Type is not null;
        public string LengthLabel => IsToken ? TokenLengthLimit.Label(Type, Row.Value) : TokenLengthLimit.Length(Row.Value);
        public override string ToString() => $"Match {Row.Match} · group {Row.Group} ({Token}) · capture {Row.Capture} · @{Row.Index} +{Row.Length} · {(Row.Success ? (Row.Group > 0 ? LengthLabel + " · " : "") + (Row.Value.Length == 0 ? "(empty capture)" : Row.Value[..Math.Min(500, Row.Value.Length)]) : "— no capture")}";
    }
    private sealed record JsonCaptureItem(JsonExtractedToken Token, string Type = "")
    {
        public override string ToString() => $"Token[{Token.Index}] · {Token.Name} ({Token.Location}) · {(Token.Found ? LengthPart(Type, Token.Value) + (Token.Value is null ? "(null)" : Token.Value.Length == 0 ? "(empty)" : Token.Value[..Math.Min(500, Token.Value.Length)]) : "— not found")}";
    }
    private sealed record StructuredCaptureItem(StructuredExtractedToken Token, string Type = "")
    {
        public override string ToString() => $"Token[{Token.Index}] · {Token.Name} ({Token.Selector}) · {(Token.Found ? LengthPart(Type, Token.Value) + (Token.Value is null ? "(null)" : Token.Value.Length == 0 ? "(empty)" : Token.Value[..Math.Min(500, Token.Value.Length)]) : "— not found")}";
    }
}

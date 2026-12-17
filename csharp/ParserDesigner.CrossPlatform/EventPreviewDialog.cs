using System.Text.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Avalonia.Controls.Templates;
using Avalonia.Media;
using AvaloniaEdit;
using ParserCore;

namespace ParserDesigner.CrossPlatform;

/// <summary>Inspectable event stages, map dependencies and reusable expected-event tests.</summary>
internal sealed class EventPreviewDialog : Window
{
    private readonly string source;
    private readonly string? fileName;
    private readonly TextEditor log, fixture = Ui.Editor(), output = Ui.Editor(readOnly: true);
    private readonly TextEditor traceView = Ui.Editor(readOnly: true), diagnosticsView = Ui.Editor(readOnly: true);
    private readonly TextBox search = Ui.Input("", "Filter fields by name, value, stage or check; every word must match. Type error or warning to list schema findings.");
    private readonly ListBox fieldList = new();
    private readonly TextBlock fieldHistory = new() { TextWrapping = TextWrapping.Wrap, Text = "Select a field to see every stage that wrote it, with the value before and after." };
    private readonly ComboBox profileBox = new() { MinWidth = 280 };
    private readonly TabControl resultTabs;
    private readonly SchemaProfileStore profileStore;
    private IReadOnlyList<SchemaProfile> profiles = [];
    private IReadOnlyList<EventFieldRow> fieldRows = [];
    private static string? lastProfileName;
    private readonly TextBox root;
    private readonly TextBlock status = Ui.Label("Ready");
    private readonly TextBlock eventCounter = Ui.Label("Event 1 / 1");
    private readonly Button prevEventButton;
    private readonly Button nextEventButton;
    private readonly SemaphoreSlim worker = new(1);
    private IReadOnlyList<EventPreview> lastEvents = [];
    private int selectedEventIndex;
    private CancellationTokenSource? pending;
    private int revision;
    private bool closed;
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };
    /// <summary>Reads Message as CEF events (CefEvents) instead of running a parser; tests and dependencies do not apply.</summary>
    private readonly bool cef;

    /// <summary>Event preview for CEF events: each line of <paramref name="sample"/> is read as the connector reads CEF.</summary>
    internal static EventPreviewDialog ForCef(string sample, SchemaProfileStore? profileStore = null) =>
        new("", sample, profileStore: profileStore, cef: true);

    internal EventPreviewDialog(string source, string sample, string? dependencyRoot = null, string? fileName = null, SchemaProfileStore? profileStore = null,
        bool cef = false)
    {
        this.cef = cef;
        this.source = source;
        this.profileStore = profileStore ?? new SchemaProfileStore(Ui.LocalDataPath("schema-profiles.json"));
        this.fileName = fileName;
        log = Ui.Editor(sample);
        root = Ui.Input(dependencyRoot ?? "", "Root used to resolve extraprocessor filename paths. Choose the local equivalent of the connector's fcp/flexagent root.");
        fixture.Text = JsonSerializer.Serialize(new ExpectedEventSuite(1,
            [new("Example — edit expected fields", sample, new() { ["event.name"] = "Expected name" })]), Json);
        Ui.Setup(this, cef ? "CEF event preview" : "Event preview · dependencies · expected-field tests", 1200, 900);
        prevEventButton = Ui.Button("Previous event", () => StepEvent(-1), "Show the previous triggered event in a multi-event JSON, XML, or Database sample.");
        nextEventButton = Ui.Button("Next event", () => StepEvent(1), "Show the next triggered event in a multi-event JSON, XML, or Database sample.");
        prevEventButton.IsEnabled = false;
        nextEventButton.IsEnabled = false;
        // Avalonia passes null while it recycles a row container.
        fieldList.ItemTemplate = new FuncDataTemplate<EventFieldRow?>((row, _) => row is null ? new TextBlock() : FieldRowView(row));
        Ui.Tip(profileBox, "Target connector or destination schema used to check each resolved field.");
        resultTabs = new TabControl
        {
            ItemsSource = new[]
            {
                new TabItem { Header = Ui.Label("Fields"), Content = Ui.Rows("Auto,Auto,*,Auto",
                    Ui.Columns("Auto,*", Ui.Label("Search"), search),
                    FieldHeader(),
                    fieldList,
                    new Border { Padding = new Thickness(12, 8), MaxHeight = 180, Child = new ScrollViewer { Content = fieldHistory } }) },
                new TabItem { Header = Ui.Label("Trace"), Content = traceView },
                new TabItem { Header = Ui.Label("Diagnostics"), Content = diagnosticsView },
                new TabItem { Header = Ui.Label("JSON"), Content = output }
            }
        };
        search.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) ApplyFilter(); };
        fieldList.SelectionChanged += (_, _) => ShowHistory(fieldList.SelectedItem as EventFieldRow);
        Ui.Tip(fieldHistory, "Before/after history of the selected field, in pipeline order.");
        profileBox.SelectionChanged += (_, _) =>
        {
            if (profileBox.SelectedIndex >= 0 && profileBox.SelectedIndex < profiles.Count)
                lastProfileName = profiles[profileBox.SelectedIndex].Name;
            if (lastEvents.Count > 0)
                DisplaySelectedEvent();
        };
        LoadProfiles(lastProfileName);
        Content = new Border
        {
            Padding = new Thickness(16),
            Child = cef ? CefLayout() : Ui.Rows("Auto,Auto,Auto,Auto,*,Auto",
                Ui.Label("Local supported-stage preview, not the connector runtime. Unsupported steps are INCOMPLETE.\nUses the Configuration snapshot. Configured deviceTimeZone is applied when recognized; otherwise UTC is used."),
                Ui.Columns("Auto,*,Auto", Ui.Label("Dependency root"), root,
                    Ui.AsyncButton("Choose folder…", () => Ui.Guard(this, ChooseRootAsync))),
                Ui.Columns("Auto,Auto,Auto,*", Ui.Label("Schema profile"), profileBox,
                    Ui.AsyncButton("Profiles…", () => Ui.Guard(this, ManageProfilesAsync), "Copy, edit and delete local schema profiles."), Ui.Label("")),
                Ui.Bar(Ui.AsyncButton("Evaluate event", () => Ui.Guard(this, EvaluateAsync)),
                    prevEventButton, nextEventButton, eventCounter,
                    Ui.AsyncButton("Run expected tests", () => Ui.Guard(this, TestAsync)),
                    Ui.AsyncButton("Load tests…", () => Ui.Guard(this, LoadAsync)),
                    Ui.AsyncButton("Save tests…", () => Ui.Guard(this, SaveAsync)),
                    Ui.Button("Stop", () => pending?.Cancel()),
                    Ui.Help(this, "mapping")),
                Ui.Columns("*,*", new TabControl
                {
                    ItemsSource = new[]
                    {
                        new TabItem { Header = Ui.Label("Log"), Content = log },
                        new TabItem { Header = Ui.Label("Expected tests (JSON)"), Content = fixture },
                        new TabItem { Header = Ui.Label("Configuration snapshot"), Content = Ui.PropertiesEditor(source, readOnly: true) }
                    }
                }, resultTabs), status)
        };
        void Invalidate()
        {
            pending?.Cancel();
            revision++;
            lastEvents = [];
            selectedEventIndex = 0;
            UpdateEventStepper();
            output.Text = "";
            fieldRows = [];
            ApplyFilter();
            status.Text = "Input changed. Evaluate or run tests again.";
        }
        log.TextChanged += (_, _) => Invalidate();
        fixture.TextChanged += (_, _) => Invalidate();
        root.PropertyChanged += (_, e) => { if (e.Property == TextBox.TextProperty) Invalidate(); };
        Closed += (_, _) => { closed = true; revision++; pending?.Cancel(); };
        Ui.HelpKey(this, "mapping");
        Opened += async (_, _) => await Ui.Guard(this, EvaluateAsync);
    }
    private void StepEvent(int delta)
    {
        if (lastEvents.Count <= 1)
            return;
        selectedEventIndex = Math.Clamp(selectedEventIndex + delta, 0, lastEvents.Count - 1);
        DisplaySelectedEvent();
    }
    private void UpdateEventStepper()
    {
        int count = lastEvents.Count;
        eventCounter.Text = count <= 1 ? "Event 1 / 1" : $"Event {selectedEventIndex + 1} / {count}";
        prevEventButton.IsEnabled = count > 1 && selectedEventIndex > 0;
        nextEventButton.IsEnabled = count > 1 && selectedEventIndex < count - 1;
    }
    private void DisplaySelectedEvent()
    {
        if (lastEvents.Count == 0)
        {
            UpdateEventStepper();
            return;
        }
        var result = lastEvents[selectedEventIndex];
        output.Text = JsonSerializer.Serialize(result, Json);
        traceView.Text = string.Join(Environment.NewLine, result.Trace.Select(t => $"{t.Stage} · {t.Field} · {t.Before ?? "(unset)"} → {t.After ?? "(unset)"} · {t.Status}"));
        var diagnostics = result.Diagnostics.ToList();
        if (EventNameCheck.Hint(result.Fields) is { } nameHint)
            diagnostics.Add(nameHint);
        diagnosticsView.Text = diagnostics.Count == 0 ? "No diagnostics." : string.Join(Environment.NewLine, diagnostics);
        var profile = SelectedProfile;
        fieldRows = EventFieldTable.Build(result, profile);
        ApplyFilter();
        int errors = fieldRows.Count(r => r.Severity == "Error"), warnings = fieldRows.Count(r => r.Severity == "Warning");
        string schema = profile is null ? "" : $" · {errors} schema error{(errors == 1 ? "" : "s")}, {warnings} warning{(warnings == 1 ? "" : "s")} ({profile.Name})";
        status.Text = (lastEvents.Count == 1
            ? $"{result.Family} · {result.ParseState} · {(result.Complete ? "SUPPORTED STAGES EVALUATED" : "INCOMPLETE")} · {result.Fields.Count} fields"
            : $"{result.Family} · Event {selectedEventIndex + 1}/{lastEvents.Count} ({result.Route}) · {(result.Complete ? "SUPPORTED STAGES EVALUATED" : "INCOMPLETE")} · {result.Fields.Count} fields") + schema;
        UpdateEventStepper();
    }
    private SchemaProfile? SelectedProfile =>
        profileBox.SelectedIndex >= 0 && profileBox.SelectedIndex < profiles.Count ? profiles[profileBox.SelectedIndex] : null;

    internal IReadOnlyList<EventFieldRow> VisibleRows => fieldList.ItemsSource as IReadOnlyList<EventFieldRow> ?? [];

    private void ApplyFilter()
    {
        fieldList.ItemsSource = EventFieldTable.Filter(fieldRows, search.Text);
        ShowHistory(null);
    }

    /// <summary>The selected field's before/after history, or the hint when nothing is selected.</summary>
    internal string HistoryText => fieldHistory.Text ?? "";

    private void ShowHistory(EventFieldRow? row) => fieldHistory.Text = row is null
        ? "Select a field to see every stage that wrote it, with the value before and after."
        : "History of " + row.Field + "\n" + string.Join("\n", EventFieldTable.DescribeHistory(row));

    private void LoadProfiles(string? select)
    {
        try
        {
            profiles = profileStore.Load();
        }
        catch (Exception ex) when (ex is FormatException or IOException or UnauthorizedAccessException or JsonException)
        {
            profiles = [SchemaProfileStore.Documented];
            status.Text = "Local schema profiles could not be read: " + ex.Message;
        }
        profileBox.ItemsSource = profiles.Select(p => p.Name).ToArray();
        int index = profiles.ToList().FindIndex(p => p.Name == select);
        profileBox.SelectedIndex = index >= 0 ? index : 0;
    }

    private async Task ManageProfilesAsync()
    {
        string? current = SelectedProfile?.Name;
        await new SchemaProfilesDialog(profileStore, current).ShowDialog(this);
        LoadProfiles(current);
    }

    private const string FieldColumns = "5*,4*,3*,4*";

    // ListBoxItem pads its content by 12; the header uses the same inset so the columns line up.
    private static Control FieldHeader()
    {
        var header = Ui.Columns(FieldColumns, Ui.Label("Field"), Ui.Label("Value"), Ui.Label("Set by"), Ui.Label("Schema check"));
        header.Margin = new Thickness(12, 0, 12, 0);
        return header;
    }

    private static TextBlock Themed(TextBlock text, string key)
    {
        Appearance.Use(text, TextBlock.ForegroundProperty, key);
        return text;
    }

    private static Control FieldRowView(EventFieldRow row)
    {
        string checkKey = row.Severity switch
        {
            "Error" => Appearance.ErrorText,
            "Warning" => Appearance.WarningText,
            _ => Appearance.OkText
        };
        string value = row.Value is null ? "(null)" : row.Value.Length > 300 ? row.Value[..300] + "…" : row.Value;
        var grid = Ui.Columns(FieldColumns,
            new TextBlock { Text = row.Field, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeight.SemiBold },
            new TextBlock { Text = value, TextWrapping = TextWrapping.Wrap },
            Themed(new TextBlock { Text = row.Changes > 1 ? $"{row.SetBy} · {row.Changes} changes" : row.SetBy, TextWrapping = TextWrapping.Wrap }, Appearance.MutedText),
            Themed(new TextBlock { Text = row.Severity.Length > 0 ? row.Severity + ": " + row.Check : EventMapping.IsAdditionalDataField(row.Field) ? "Not checked (additional data)" : "OK", TextWrapping = TextWrapping.Wrap },
                row.Severity.Length == 0 && EventMapping.IsAdditionalDataField(row.Field) ? Appearance.MutedText : checkKey));
        Ui.Tip(grid, row.Field + " = " + (row.Value ?? "(null)") + (row.Check.Length > 0 ? "\n" + row.Check : ""));
        return grid;
    }

    private async Task ChooseRootAsync()
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new()
        {
            Title = "Choose map dependency root",
            AllowMultiple = false
        });
        if (folders.Count > 0)
            root.Text = folders[0].TryGetLocalPath() ?? "";
    }
    private async Task RunAsync(Func<CancellationToken, (string Output, string Status, IReadOnlyList<EventPreview>? Events)> work)
    {
        pending?.Cancel();
        pending = new();
        var cancellation = pending.Token;
        int version = ++revision;
        status.Text = "Evaluating…";
        try
        {
            await worker.WaitAsync(cancellation);
            (string Output, string Status, IReadOnlyList<EventPreview>? Events) result;
            try
            {
                result = await Task.Run(() => work(cancellation), cancellation);
            }
            finally { worker.Release(); }
            if (closed || revision != version)
                return;
            if (result.Events is { Count: > 0 })
            {
                lastEvents = result.Events;
                selectedEventIndex = 0;
                DisplaySelectedEvent();
            }
            else
            {
                lastEvents = [];
                selectedEventIndex = 0;
                UpdateEventStepper();
                output.Text = result.Output;
                status.Text = result.Status;
                resultTabs.SelectedIndex = 3;
            }
        }
        catch (OperationCanceledException) { if (!closed && revision == version) status.Text = "Cancelled"; }
        catch (Exception ex)
        {
            if (!closed && revision == version)
            {
                lastEvents = [];
                selectedEventIndex = 0;
                UpdateEventStepper();
                output.Text = ex.Message;
                status.Text = "INCOMPLETE · evaluation error";
            }
        }
    }
    /// <summary>The CEF layout: the events and the result tabs, without dependency root, tests or configuration.</summary>
    private Control CefLayout() => Ui.Rows("Auto,Auto,Auto,*,Auto",
        Ui.Label("Each line of the log is read as a CEF event, the way the connector's native CEF parsing reads it: header fields, extension keys\n" +
            "(short or full names), CEF dates converted to milliseconds, unknown keys as additional data. Text before CEF: (a syslog header) is ignored."),
        Ui.Columns("Auto,Auto,Auto,*", Ui.Label("Schema profile"), profileBox,
            Ui.AsyncButton("Profiles…", () => Ui.Guard(this, ManageProfilesAsync), "Copy, edit and delete local schema profiles."), Ui.Label("")),
        Ui.Bar(Ui.AsyncButton("Read events", () => Ui.Guard(this, EvaluateAsync)), prevEventButton, nextEventButton, eventCounter,
            Ui.Help(this, "mapping")),
        Ui.Columns("*,*", new TabControl { ItemsSource = new[] { new TabItem { Header = Ui.Label("CEF events"), Content = log } } }, resultTabs),
        status);

    internal Task EvaluateAsync()
    {
        string text = log.Text, directory = root.Text ?? "";
        if (cef)
            return RunAsync(c => ("", "", CefEvents.Evaluate(text, c)));
        return RunAsync(c =>
        {
            var session = new EventPipelineSession(source, directory, fileName);
            var all = session.EvaluateAll(text, c);
            return ("", "", all);
        });
    }
    internal Task TestAsync()
    {
        string tests = fixture.Text, directory = root.Text ?? "";
        return RunAsync(c =>
        {
            var results = EventExpectations.Run(source, tests, directory, c, fileName);
            return (JsonSerializer.Serialize(results, Json),
                $"{results.Count(r => r.Status == "PASS")} PASS · {results.Count(r => r.Status == "FAIL")} FAIL · {results.Count(r => r.Status == "INCOMPLETE")} INCOMPLETE",
                null);
        });
    }
    private async Task LoadAsync()
    {
        var files = await StorageProvider.OpenFilePickerAsync(new()
        {
            Title = "Open expected-event tests",
            FileTypeFilter = [new("JSON fixtures") { Patterns = ["*.json"] }]
        });
        if (files.Count == 0)
            return;
        string path = files[0].TryGetLocalPath() ?? throw new IOException("Select a local file.");
        long size = await Task.Run(() => new FileInfo(path).Length);
        if (size > 4 * 1024 * 1024)
            throw new FormatException("Fixture limit is 4 MB.");
        string text = await File.ReadAllTextAsync(path);
        _ = EventExpectations.Load(text);
        if (!closed)
            fixture.Text = text;
    }
    private async Task SaveAsync()
    {
        string text = fixture.Text;
        _ = EventExpectations.Load(text);
        var file = await StorageProvider.SaveFilePickerAsync(new()
        {
            Title = "Save expected-event tests",
            SuggestedFileName = "expected-events.json",
            DefaultExtension = "json",
            FileTypeChoices = [new("JSON fixtures") { Patterns = ["*.json"] }]
        });
        if (file is null)
            return;
        string path = file.TryGetLocalPath() ?? throw new IOException("Select a local file.");
        await File.WriteAllTextAsync(path, text);
    }
}

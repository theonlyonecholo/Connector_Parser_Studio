using ParserCore;

namespace ParserDesigner;

internal sealed partial class MainForm
{
    private void AddButton(Control parent, string text, Action action)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 29 };
        button.Click += (_, _) => Guard(action);
        parent.Controls.Add(button);
    }
    private void Guard(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or FormatException or ArgumentException)
        {
            MessageBox.Show(this, ex.Message, "Connector Parser Studio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    // The Windows edit control breaks lines only at CRLF: Configuration shows CRLF, and Save writes the file's own line ends.
    private string sourceLineEnding = "\r\n";
    private void ShowSource(string text) => source.Text = text.ReplaceLineEndings("\r\n");
    private static string LineEndingOf(string text) => text.Contains("\r\n", StringComparison.Ordinal) || !text.Contains('\n') ? "\r\n" : "\n";
    private void UpdateTitle() => Text = $"Connector Parser Studio — C# — {path ?? "New parser"}{(dirty || regexDirty ? " *" : "")}"
        + (MessageSourceName is { } messageName ? $" — Message: {messageName}" : "");
    /// <summary>The working field's name in messages: "Regex", or the family's setting such as "JSON event location".</summary>
    private string WorkingFieldName => family switch
    {
        "Regex" => "Regex",
        "JSON" or "XML" => family + " event location",
        "Delimited" => "Delimiter",
        "Key-value" => "Key-value delimiters",
        "Database" => "SQL query",
        "SNMP" => "Trap types",
        _ => "working"
    };
    /// <summary>Regex-only commands explain themselves for other families instead of opening.</summary>
    private bool RequireRegex(string command)
    {
        if (IsRegex)
            return true;
        MessageBox.Show(this, $"{command} works with regex parsers in this edition. This configuration is a {family} parser: its tokens and values appear in the {family} tokens tab; " +
            "the cross-platform edition also edits them and tests log files.", command, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return false;
    }
    private bool CanLeave()
    {
        if (!dirty && !regexDirty)
            return true;
        var choice = MessageBox.Show(this, "You have unsaved changes. Save them before continuing?", "Unsaved changes",
            MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        if (choice == DialogResult.No)
            return true;
        if (choice != DialogResult.Yes)
            return false;
        bool saved = false;
        Guard(() => saved = SaveFile(false));
        return saved;
    }
    private void OpenFile()
    {
        if (!CanLeave())
            return;
        using var dialog = new OpenFileDialog { Filter = "connector parser (*.properties)|*.properties|All files|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        OpenParserFile(dialog.FileName);
    }
    /// <summary>Loads a parser file; the caller has already asked about unsaved changes.</summary>
    private void OpenParserFile(string fileName)
    {
        if (new FileInfo(fileName).Length > 8 * 1024 * 1024)
            throw new IOException("Parser files are limited to 8 MB.");
        var fingerprint = FileFingerprint.Read(fileName);
        var doc = PropertiesDocument.Load(fileName);
        string detected = DetectFamily(doc.Source, fileName);
        loading = true;
        sourceLineEnding = LineEndingOf(doc.Source);
        ShowSource(doc.Source);
        pattern.Text = WorkingSetting.Read(doc, detected);
        trim.Checked = detected == "Regex" && doc.Get("trim.message").Equals("true", StringComparison.OrdinalIgnoreCase);
        loading = false;
        path = fileName;
        family = detected;
        UpdateFamilyControls();
        savedFingerprint = fingerprint;
        RecentFiles.Add(RecentKind.Parser, Path.GetFullPath(fileName));
        ((UndoTextBox)source).ResetHistory();
        ((UndoTextBox)pattern).ResetHistory();
        dirty = regexDirty = false;
        UpdateTitle();
        Schedule();
    }
    private bool SaveFile(bool saveAs)
    {
        if (regexDirty)
        {
            var choice = MessageBox.Show(this, $"Write the current {WorkingFieldName} field into the configuration before saving?",
                "Save " + WorkingFieldName, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (choice == DialogResult.Cancel)
                return false;
            if (choice == DialogResult.Yes)
                WritePattern();
        }
        var doc = new PropertiesDocument(source.Text.ReplaceLineEndings(sourceLineEnding));
        if (IsRegex && !doc.Values.ContainsKey("regex"))
            throw new FormatException("The regex property is missing.");
        string? target = path;
        if (saveAs || target is null)
        {
            using var dialog = new SaveFileDialog { Filter = "connector parser (*.properties)|*.properties", DefaultExt = "properties", FileName = target ?? WorkingSetting.SuggestedFileName(family) };
            if (dialog.ShowDialog(this) != DialogResult.OK)
                return false;
            target = dialog.FileName;
        }
        else if (FileFingerprint.ChangedSince(target, savedFingerprint))
        {
            // Another instance or editor saved this file after it was opened here; saving would discard that version.
            var choice = MessageBox.Show(this,
                $"{Path.GetFileName(target)} was changed outside this window after you opened or last saved it (by another " +
                "Connector Parser Studio window or another editor).\n\nOverwrite it with your version? Choose No and use Save as… to keep both.",
                "Parser changed on disk", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (choice != DialogResult.Yes)
                return false;
        }
        doc.Save(target);
        path = target;
        savedFingerprint = FileFingerprint.Read(target);
        RecentFiles.Add(RecentKind.Parser, Path.GetFullPath(target));
        dirty = false;
        UpdateTitle();
        return true;
    }
    private void ReadPattern()
    {
        var doc = new PropertiesDocument(source.Text);
        RefreshFamily(source.Text);
        if (IsRegex && !doc.Values.ContainsKey("regex"))
            throw new FormatException("The regex property is missing.");
        if (regexDirty && MessageBox.Show(this, $"Replace the unsaved {WorkingFieldName} value with the one from the configuration?", WorkingFieldName,
            MessageBoxButtons.OKCancel) != DialogResult.OK)
            return;
        loading = true;
        pattern.Text = WorkingSetting.Read(doc, family);
        trim.Checked = IsRegex && doc.Get("trim.message").Equals("true", StringComparison.OrdinalIgnoreCase);
        loading = false;
        regexDirty = false;
        UpdateTitle();
        Schedule();
    }
    private void WritePattern()
    {
        var doc = new PropertiesDocument(source.Text);
        WorkingSetting.Write(doc, family, pattern.Text);
        ShowSource(doc.Source);
        regexDirty = false;
        UpdateTitle();
    }
    private void EditAdvanced()
    {
        using var dialog = new AdvancedDialog(source.Text);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ShowSource(dialog.ResultSource);
    }
    private void EditEventMapping()
    {
        using var dialog = new EventMappingDialog(source.Text);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ShowSource(dialog.ResultSource);
    }
    private void OpenBatch()
    {
        if (!RequireRegex("Test log file"))
            return;
        if (regexDirty)
        {
            if (MessageBox.Show(this, "Write the changed Regex into the configuration before testing logs?", "Parser test", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;
            WritePattern();
        }
        var doc = new PropertiesDocument(source.Text);
        if (doc.Values.ContainsKey("multiline.starts.regex"))
            MessageBox.Show(this, "This parser has multiline configuration. File testing currently evaluates individual lines; combine multiline events first.", "Line-by-line mode");
        using var batch = new BatchForm(source.Text, path is null ? "New parser" : Path.GetFileName(path));
        batch.ShowDialog(this);
        if (batch.ConfigurationSource.ReplaceLineEndings("\r\n") != source.Text)
            ApplyEditedSource(batch.ConfigurationSource);
    }
    private void ApplyEditedSource(string text)
    {
        var doc = new PropertiesDocument(text);
        string detected = DetectFamily(text, path);
        loading = true;
        ShowSource(text);
        pattern.Text = WorkingSetting.Read(doc, detected);
        trim.Checked = detected == "Regex" && doc.Get("trim.message").Equals("true", StringComparison.OrdinalIgnoreCase);
        loading = false;
        family = detected;
        UpdateFamilyControls();
        dirty = true;
        regexDirty = false;
        UpdateTitle();
        Schedule();
    }
    private void EditSubmessages()
    {
        if (!RequireRegex("Submessages"))
            return;
        if (regexDirty)
        {
            if (MessageBox.Show(this, "Write the changed Regex into the configuration before editing submessages?", "Submessages", MessageBoxButtons.OKCancel) != DialogResult.OK)
                return;
            WritePattern();
        }
        using var dialog = new SubmessageDialog(source.Text, message.Text);
        if (dialog.ShowDialog(this) == DialogResult.OK)
            ApplyEditedSource(dialog.ResultSource);
    }
    private void GenerateTokens()
    {
        if (!RequireRegex("Tokens from regex"))
            return;
        var options = System.Text.RegularExpressions.RegexOptions.None;
        if (ignoreCase.Checked)
            options |= System.Text.RegularExpressions.RegexOptions.IgnoreCase;
        if (multiline.Checked)
            options |= System.Text.RegularExpressions.RegexOptions.Multiline;
        if (singleline.Checked)
            options |= System.Text.RegularExpressions.RegexOptions.Singleline;
        using var dialog = new TokenDialog(source.Text, pattern.Text, message.Text, options, full.Checked, trim.Checked, (int)timeout.Value);
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        ShowSource(dialog.ResultSource);
        regexDirty = false;
        UpdateTitle();
    }
    private void LoadMessage()
    {
        using var dialog = new OpenFileDialog { Filter = "Log, text and structured samples|*.log;*.txt;*.json;*.jsonl;*.xml;*.csv;*.tsv|All files|*.*" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;
        LoadMessageFile(dialog.FileName);
    }
    private void LoadMessageFile(string fileName)
    {
        if (new FileInfo(fileName).Length > 1024 * 1024)
            throw new IOException("Message file is too large (maximum 1 MB). Use log file testing.");
        message.Text = File.ReadAllText(fileName);
        messageFile = Path.GetFullPath(fileName);
        // RichTextBox keeps \n line ends; compare with the text it holds, not the file's \r\n.
        messageFileText = message.Text;
        RecentFiles.Add(RecentKind.Message, messageFile);
        UpdateMessageCaption();
    }
}

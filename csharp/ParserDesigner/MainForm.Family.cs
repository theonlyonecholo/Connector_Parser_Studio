using ParserCore;

namespace ParserDesigner;

/// <summary>The parser family the configuration belongs to, and the message file shown in Message.</summary>
internal sealed partial class MainForm
{
    private string family = "Regex";
    private string? messageFile, messageFileText;
    private readonly ToolTip captionTip = new();

    /// <summary>The configuration's parser family: Regex, JSON, Delimited, Key-value, XML, Database, SNMP, or a description of a mixed or unknown file.</summary>
    internal string Family => family;
    internal bool IsRegex => family == "Regex";
    private static bool IsStructured(string name) => name is "JSON" or "Delimited" or "Key-value" or "XML" or "Database" or "SNMP";

    private static string DetectFamily(string config, string? fileName)
    {
        try
        {
            return ParserInspection.Inspect(config, fileName).Family;
        }
        catch (FormatException)
        {
            return "Unknown";
        }
    }

    /// <summary>Follows the configuration's family; returns true when it changed.</summary>
    private bool RefreshFamily(string config)
    {
        string detected = DetectFamily(config, path);
        if (detected == family)
            return false;
        family = detected;
        UpdateFamilyControls();
        return true;
    }

    private void UpdateFamilyControls()
    {
        patternCaption.Text = family switch
        {
            "Regex" => "Regex — click inside a group to highlight its captures in Message (or move the cursor with the keyboard)",
            "JSON" => "JSON event location — trigger.node.location, e.g. / or /records; tokens appear in the debug table",
            "Delimited" => @"Delimiter — e.g. , | ; or \t; tokens are read by column index",
            "Key-value" => "Key-value delimiters — key.delimiter, or key.delimiter | key.value.delimiter (e.g. && | =)",
            "XML" => "XML event location — XPath (trigger.node.location), node path (unique.element.path) or XQuery (trigger.node.expression)",
            "Database" => "SQL query — simulated offline against JSON, CSV or key=value sample rows in Message",
            "SNMP" => "SNMP trap types — trap.types, e.g. 0,1,6 (tokens matched by OID); empty for varbind order; paste traps into Message",
            _ => $"Parser family: {family} — event evaluation needs one supported family; see Diagnostics"
        };
        foreach (var option in new[] { ignoreCase, multiline, singleline, full, trim })
            option.Enabled = IsRegex;
        if (tabs.TabPages.Count > 1)
            tabs.TabPages[1].Text = IsRegex ? "Regex debug" : $"{family} tokens";
    }

    /// <summary>True when Message still holds the text loaded from the message file.</summary>
    internal bool MessageMatchesFile => messageFileText is not null && string.Equals(message.Text, messageFileText, StringComparison.Ordinal);
    /// <summary>The message file's name, marked "(edited)" after changes; null when Message was not loaded from a file.</summary>
    internal string? MessageSourceName => messageFile is null ? null : Path.GetFileName(messageFile) + (MessageMatchesFile ? "" : " (edited)");

    private void UpdateMessageCaption()
    {
        string? name = MessageSourceName;
        messageCaption.Text = name is null ? "Message — " + MessageHint : $"Message · {name} — {MessageHint}";
        captionTip.SetToolTip(messageCaption, messageFile ?? "Typed or pasted sample text.");
        reloadMessage.Visible = messageFile is not null;
        UpdateTitle();
    }

    /// <summary>Reads the message file again; asks first when Message was edited.</summary>
    private void ReloadMessage()
    {
        if (messageFile is null)
            return;
        if (!MessageMatchesFile && MessageBox.Show(this, $"Discard the changes in Message and read {Path.GetFileName(messageFile)} again?", "Reload message",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            return;
        LoadMessageFile(messageFile);
    }
}

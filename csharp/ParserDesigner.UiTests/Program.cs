using System.Reflection;
using ParserCore;

internal static class Program
{
    private static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(target)!;
    private static void Invoke(object target, string name) => target.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(target, null);
    private static void Shortcut(Control editor, Keys keys)
    {
        object[] args = [default(Message), keys];
        bool handled = (bool)editor.GetType().GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(editor, args)!;
        if (!handled)
            throw new Exception("Undo/redo shortcut not handled");
    }
    private static void PumpUntil(Func<bool> ready)
    {
        var timer = System.Diagnostics.Stopwatch.StartNew();
        while (!ready() && timer.ElapsedMilliseconds < 5000)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
        if (!ready())
            throw new Exception("UI did not become ready");
        Application.DoEvents();
    }
    private static void Capture(Form form, string file)
    {
        using var bitmap = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, form.Size));
        bitmap.Save(file);
    }
    private static IEnumerable<Control> Descendants(Control control)
    {
        foreach (Control child in control.Controls)
        {
            yield return child;
            foreach (var descendant in Descendants(child))
                yield return descendant;
        }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new Exception(message);
    }
    private static void Key(Control control, Keys keys) =>
        typeof(Control).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(control, [new KeyEventArgs(keys)]);

    /// <summary>Theme, fonts, zoom, Find/Replace and recent files added to the WinForms edition in 2.8.8.</summary>
    private static void CheckAppearanceAndEditorTools(string output)
    {
        using var studio = new ParserDesigner.MainForm();
        studio.ShowInTaskbar = false;
        studio.Opacity = 0;
        studio.Show();
        PumpUntil(() => Field<object?>(studio, "result") is not null);
        var toolbar = Descendants(studio).OfType<ToolStrip>().Single(t => t.Name == "MainToolbar");
        var view = toolbar.Items.OfType<ToolStripDropDownButton>().Single(i => i.Text == "View");
        string[] viewItems = view.DropDownItems.OfType<ToolStripMenuItem>().Select(i => i.Text!).ToArray();
        Require(new[] { "Light theme", "Dark theme", "System theme", "Fonts and theme…", "Find…   Ctrl+F", "Replace…   Ctrl+H", "Zoom in   Ctrl +", "Reset zoom   Ctrl 0" }.All(viewItems.Contains),
            "View menu offers theme, fonts, Find/Replace and zoom");
        var fileMenu = toolbar.Items.OfType<ToolStripDropDownButton>().Single(i => i.Text == "File");
        var recentMenu = fileMenu.DropDownItems.OfType<ToolStripMenuItem>().Single(i => i.Name == "RecentFiles");

        var source = Field<TextBox>(studio, "source");
        var message = Field<RichTextBox>(studio, "message");
        var report = Field<TextBox>(studio, "report");
        Require(source.BackColor.ToArgb() == Color.White.ToArgb() && message.Font.SizeInPoints == 11 && source.Font.Name == "Consolas", "default theme and fonts are light, Consolas 10/11 pt");
        Require(ParserDesigner.Theme.Change(ParserDesigner.Theme.Current with { Theme = ParserDesigner.ThemeChoice.Dark }) is null, "dark theme is saved");
        Application.DoEvents();
        Require(source.BackColor.GetBrightness() < 0.2 && studio.BackColor.GetBrightness() < 0.2 && source.ForeColor.GetBrightness() > 0.8, "dark theme recolors the window and editors");
        message.Select(1, 1);
        Require(message.SelectionBackColor.ToArgb() == Color.FromArgb(255, 235, 130).ToArgb() && message.SelectionColor.ToArgb() == ParserDesigner.Theme.HighlightInk.ToArgb(),
            "capture highlights keep dark text in the dark theme");
        message.Select(0, 0);
        Capture(studio, Path.Combine(output, "ui-dark.png"));
        Require(ParserDesigner.Appearance.Load() == new ParserDesigner.AppearanceSettings(ParserDesigner.ThemeChoice.Dark), "theme choice is stored for the user");

        ParserDesigner.Theme.Preview(ParserDesigner.Theme.Current with
        {
            UiFontSize = 12,
            EditorFont = "Courier New",
            EditorFontSize = 14
        });
        Application.DoEvents();
        Require(studio.Font.SizeInPoints == 12 && source.Font.SizeInPoints == 14 && source.Font.Name == "Courier New" && message.Font.SizeInPoints == 15,
            "font changes restyle the open window: interface, editors and the larger Message editor");
        Key(source, Keys.Control | Keys.Oemplus);
        Require(ParserDesigner.Theme.Current.EditorFontSize == 15 && source.Font.SizeInPoints == 15 && ParserDesigner.Appearance.Load().EditorFontSize == 15,
            "Ctrl+plus in an editor enlarges every editor and saves the size");
        Key(pattern(studio), Keys.Control | Keys.OemMinus);
        Require(source.Font.SizeInPoints == 14, "Ctrl+minus in another editor makes all editors smaller");
        Key(source, Keys.Control | Keys.D0);
        Require(ParserDesigner.Theme.Current.EditorFontSize == ParserDesigner.Appearance.DefaultEditorFontSize, "Ctrl+0 resets the editor size");
        for (int i = 0; i < 40; i++)
            ParserDesigner.Theme.ZoomEditors(-1);
        Require(ParserDesigner.Theme.Current.EditorFontSize == ParserDesigner.Appearance.MinEditorFontSize, "zooming out stops at the smallest size");
        ParserDesigner.Theme.Change(new ParserDesigner.AppearanceSettings(ParserDesigner.ThemeChoice.Dark));

        source.Text = "alpha beta Alpha";
        source.Select(0, 0);
        var finder = ParserDesigner.FindReplaceForm.Open(source, replace: true);
        finder.Opacity = 0;
        Field<TextBox>(finder, "find").Text = "alpha";
        Require(finder.Find(forward: true) && source.SelectionStart == 0, "Find selects the first match");
        Require(finder.Find(forward: true) && source.SelectionStart == 11, "Find ignores case unless Match case is on");
        Require(finder.Find(forward: true) && source.SelectionStart == 0 && Field<Label>(finder, "status").Text == "Wrapped around.", "Find wraps around");
        Require(finder.Find(forward: false) && source.SelectionStart == 11, "Find previous searches backwards with wrap");
        Field<TextBox>(finder, "replacement").Text = "gamma";
        Require(finder.ReplaceAll() == 2 && source.Text == "gamma beta gamma", "Replace all replaces every match");
        Shortcut(source, Keys.Control | Keys.Z);
        Require(source.Text == "alpha beta Alpha", "Replace all is one undo step");
        Field<CheckBox>(finder, "matchCase").Checked = true;
        Require(finder.ReplaceAll() == 1 && source.Text == "gamma beta Alpha", "Match case limits Replace all");
        ParserDesigner.FindReplaceForm.Open(report, replace: true);
        Require(!Field<TextBox>(finder, "replacement").Visible && finder.Text == "Find", "read-only editors offer Find only");
        Field<CheckBox>(finder, "matchCase").Checked = false;
        finder.Close();
        source.Select(0, 0);
        ParserDesigner.FindReplaceForm.FindAgain(source, forward: true);
        Require(source.SelectionStart == 11 && source.SelectionLength == 5, "F3 repeats the last search in the editor");

        string parserFile = Path.Combine(Path.GetTempPath(), "recent-check-" + Guid.NewGuid() + ".properties");
        File.WriteAllText(parserFile, "regex=(\\w+)\ntoken.count=1\ntoken[0].name=Word\ntoken[0].type=String\n");
        try
        {
            studio.GetType().GetMethod("OpenParserFile", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [parserFile]);
            Require(RecentFiles.Get(RecentKind.Parser).FirstOrDefault() == parserFile && !Field<bool>(studio, "dirty"), "opening a parser adds it to the recent files");
            Require(Field<FileFingerprint?>(studio, "savedFingerprint") == FileFingerprint.Read(parserFile),
                "opening a parser records its content so Save can notice changes made by another window");
            var saveFile = studio.GetType().GetMethod("SaveFile", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Require((bool)saveFile.Invoke(studio, [false])! && Field<FileFingerprint?>(studio, "savedFingerprint") == FileFingerprint.Read(parserFile),
                "an unchanged file saves without asking and the fingerprint follows the save");
            studio.GetType().GetMethod("FillRecent", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [recentMenu]);
            Require(recentMenu.DropDownItems.OfType<ToolStripMenuItem>().Any(i => i.ToolTipText == parserFile && i.Enabled) &&
                recentMenu.DropDownItems.OfType<ToolStripMenuItem>().Any(i => i.Text == "Clear recent files"), "File → Recent files lists the parser and Clear recent files");
        }
        finally { File.Delete(parserFile); }
        studio.GetType().GetMethod("FillRecent", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [recentMenu]);
        Require(recentMenu.DropDownItems.OfType<ToolStripMenuItem>().Any(i => i.ToolTipText == parserFile && !i.Enabled && i.Text!.EndsWith("(missing)", StringComparison.Ordinal)),
            "a missing recent file is marked and cannot be opened");

        using (var dialog = new ParserDesigner.AppearanceDialog())
        {
            dialog.ShowInTaskbar = false;
            dialog.Show(studio);
            Application.DoEvents();
            Require(Field<ComboBox>(dialog, "theme").SelectedIndex == (int)ParserDesigner.ThemeChoice.Dark, "Fonts and theme shows the theme in use");
            Capture(dialog, Path.Combine(output, "ui-appearance.png"));
            Field<ComboBox>(dialog, "theme").SelectedIndex = 0;
            Application.DoEvents();
            Require(!ParserDesigner.Theme.IsDark && source.BackColor.ToArgb() == Color.White.ToArgb(), "choosing a theme in the dialog previews it at once");
            dialog.Close();
            Application.DoEvents();
            Require(ParserDesigner.Theme.IsDark && ParserDesigner.Appearance.Load().Theme == ParserDesigner.ThemeChoice.Dark, "closing the dialog without Save restores the previous theme");
        }
        Require(ParserDesigner.Appearance.Parse("theme=nonsense\nuiFontSize=99\neditorFontStyle=Underline\nuiFont=Bad,Name\neditorFontSize=x") ==
            new ParserDesigner.AppearanceSettings(UiFontSize: ParserDesigner.Appearance.MaxUiFontSize), "invalid appearance values fall back safely");
        Require(ParserDesigner.Appearance.Parse("theme=System\nuiFont=Tahoma\nuiFontSize=9.5\nuiFontStyle=Bold\neditorFont=Lucida Console\neditorFontSize=12\neditorFontStyle=Bold, Italic") ==
            new ParserDesigner.AppearanceSettings(ParserDesigner.ThemeChoice.System, "Tahoma", 9.5f, FontStyle.Bold, "Lucida Console", 12, FontStyle.Bold | FontStyle.Italic),
            "appearance settings round-trip through the settings file");
        ParserDesigner.Theme.Change(new ParserDesigner.AppearanceSettings());
        studio.Close();
    }
    private static TextBox pattern(Form form) => Field<TextBox>(form, "pattern");

    /// <summary>Line numbers, caret position, message file, panes, copy menus, tab headers and structured families (2.8.8).</summary>
    private static void CheckEditorsPanesAndFamilies(string output)
    {
        using var studio = new ParserDesigner.MainForm();
        studio.ShowInTaskbar = false;
        studio.Opacity = 0;
        studio.Show();
        PumpUntil(() => Field<object?>(studio, "result") is not null);
        var source = Field<TextBox>(studio, "source");
        var message = Field<RichTextBox>(studio, "message");
        var tabs = Field<TabControl>(studio, "tabs");
        var grid = Field<DataGridView>(studio, "grid");

        Require(ParserDesigner.Theme.DrawsTabs(tabs), "tab headers are drawn in the theme colors");
        var gutter = Field<ParserDesigner.LineNumberGutter>(studio, "sourceGutter");
        tabs.SelectedIndex = 0;
        Application.DoEvents();
        Require(gutter.Visible && gutter.Width > 10 && gutter.FirstVisibleLine == 1 && gutter.Parent == source.Parent, "Configuration .properties shows line numbers");
        source.Text = string.Join("\r\n", Enumerable.Range(1, 12).Select(i => "key" + i + "=value"));
        source.Select(source.GetFirstCharIndexFromLine(2) + 1, 0);
        studio.GetType().GetMethod("ShowCaret", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [source]);
        Require(Field<Label>(studio, "caretPosition").Text == "Ln 3, Col 2", "the status line shows the caret line and column: " + Field<Label>(studio, "caretPosition").Text);
        Require(ParserDesigner.LineNumberGutter.CaretText(new RichTextBox { Text = "ab\ncd" }) == "Ln 1, Col 1", "Ln/Col counts from 1");

        string messageFile = Path.Combine(Path.GetTempPath(), "message-check-" + Guid.NewGuid() + ".log");
        File.WriteAllText(messageFile, "status=200 message=first\r\nstatus=500 message=second");
        try
        {
            studio.GetType().GetMethod("LoadMessageFile", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [messageFile]);
            string name = Path.GetFileName(messageFile);
            Require(studio.MessageSourceName == name && studio.Text.EndsWith("Message: " + name, StringComparison.Ordinal) &&
                Field<Label>(studio, "messageCaption").Text!.Contains(name, StringComparison.Ordinal) && Field<LinkLabel>(studio, "reloadMessage").Visible,
                "the title bar and the Message caption name the loaded file, with Reload message");
            message.AppendText(" more");
            Require(studio.MessageSourceName == name + " (edited)" && studio.Text.Contains("(edited)", StringComparison.Ordinal), "editing Message marks the file name (edited)");
            message.Text = message.Text[..^" more".Length];
            Require(studio.MessageSourceName == name, "undoing the edit removes (edited)");
            File.WriteAllText(messageFile, "status=404 message=changed");
            Invoke(studio, "ReloadMessage");
            Require(message.Text == "status=404 message=changed", "Reload message reads the file again");
        }
        finally { File.Delete(messageFile); }

        Require(grid.ContextMenuStrip is { } gridMenu && gridMenu.Items.Cast<ToolStripItem>().Select(i => i.Text).SequenceEqual(["Copy row   Ctrl+C", "Copy value", "Copy all rows"]) &&
            grid.ClipboardCopyMode == DataGridViewClipboardCopyMode.EnableWithoutHeaderText, "the capture table has Copy row, Copy value and Copy all rows");

        studio.ApplyPaneLayout(new Dictionary<string, double> { ["message"] = 0.3, ["debug"] = 0.5 });
        Require(Math.Abs(studio.PaneShares["message"] - 0.3) < 0.02 && Math.Abs(studio.PaneShares["debug"] - 0.5) < 0.03 &&
            Math.Abs(studio.PaneShares["pattern"] - ParserDesigner.MainForm.DefaultShares["pattern"]) < 0.03, "saved splitter positions are applied, others use the defaults: " +
            string.Join(", ", studio.PaneShares.Select(p => $"{p.Key}={p.Value:0.###}")));

        string jsonParser = Path.Combine(Path.GetTempPath(), "family-check-" + Guid.NewGuid() + ".jsonparser.properties");
        File.WriteAllText(jsonParser, "trigger.node.location=/records\ntoken.count=2\ntoken[0].name=User\ntoken[0].location=/user\ntoken[1].name=Address\ntoken[1].location=/src\nevent.sourceUserName=User\n");
        try
        {
            message.Text = "{\"records\":[{\"user\":\"alice\",\"src\":\"192.0.2.7\"},{\"user\":\"bob\",\"src\":\"198.51.100.4\"}]}";
            studio.GetType().GetMethod("OpenParserFile", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(studio, [jsonParser]);
            Require(studio.Family == "JSON" && pattern(studio).Text == "/records" && tabs.TabPages[1].Text == "JSON tokens" &&
                !Field<CheckBox>(studio, "ignoreCase").Enabled, "a JSON parser opens with its event location in the working field");
            PumpUntil(() => grid.Rows.Count == 4);
            var rows = grid.Rows.Cast<DataGridViewRow>().Select(r => (ParserCore.DebugRow)r.Tag!).ToArray();
            Require(rows[0] is { Match: 1, Group: 1, Name: "User", Value: "alice", Success: true } && rows[3] is { Match: 2, Name: "Address", Value: "198.51.100.4" } &&
                message.Text.Substring(rows[0].Index, rows[0].Length) == "\"alice\"", "JSON tokens appear per event with their positions in Message: " + string.Join(" | ", rows.Select(r => r.ToString())));
            Capture(studio, Path.Combine(output, "ui-json-family.png"));
            pattern(studio).Text = "/missing";
            Invoke(studio, "WritePattern");
            Require(new PropertiesDocument(source.Text).Get("trigger.node.location") == "/missing", "Write the working field updates trigger.node.location");
            Require(source.Lines.Length >= 7, "a parser file with LF line ends shows one property per line");
            var saveFile = studio.GetType().GetMethod("SaveFile", BindingFlags.Instance | BindingFlags.NonPublic)!;
            Require((bool)saveFile.Invoke(studio, [false])!, "the JSON parser saves");
            string savedText = File.ReadAllText(jsonParser);
            Require(!savedText.Contains('\r') && savedText.Contains("trigger.node.location=/missing\n", StringComparison.Ordinal), "Save keeps the file's LF line ends");
        }
        finally { File.Delete(jsonParser); }
        studio.GetType().GetField("dirty", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(studio, false);
        studio.GetType().GetField("regexDirty", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(studio, false);
        studio.Close();
        Require(ParserDesigner.PaneLayout.Load().TryGetValue("message", out double saved) && Math.Abs(saved - 0.3) < 0.02, "closing the window saves the splitter positions");
    }

    [STAThread]
    private static int Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();
            // Never read or overwrite the user's saved theme, fonts or recent files.
            ParserDesigner.Appearance.SettingsPath = Path.Combine(Path.GetTempPath(), "parser-win-appearance-" + Guid.NewGuid() + ".properties");
            RecentFiles.SettingsPath = Path.Combine(Path.GetTempPath(), "parser-win-recent-" + Guid.NewGuid() + ".properties");
            ParserDesigner.PaneLayout.SettingsPath = Path.Combine(Path.GetTempPath(), "parser-win-layout-" + Guid.NewGuid() + ".properties");
            string root = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../../../"));
            string output = Path.Combine(root, "build");
            Directory.CreateDirectory(output);
            var assembly = Assembly.Load("ConnectorParserStudio.Windows");
            using (var help = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.HelpWindow")!, "submessages")!)
            {
                help.ShowInTaskbar = false;
                help.Opacity = 0;
                help.Show();
                Application.DoEvents();
                var helpBody = Field<RichTextBox>(help, "content");
                var helpSearch = Field<TextBox>(help, "search");
                var helpTopics = Field<ListBox>(help, "topics");
                if (!helpBody.Text.Contains("mappings.delimiter", StringComparison.Ordinal))
                    throw new Exception("Contextual submessage help missing");
                int expectedTopics = ((Array)assembly.GetType("ParserDesigner.HelpTopics")!.GetField("All", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!.GetValue(null)!).Length;
                if (helpTopics.Items.Count != expectedTopics || expectedTopics < 12)
                    throw new Exception("Help topics missing");
                helpSearch.Text = "overrideeventmappings";
                if (helpTopics.Items.Count != 1 || !helpBody.Text.Contains("clearfieldafterparsing", StringComparison.Ordinal))
                    throw new Exception("Help must search topic content");
                helpSearch.Text = "no-such-help-topic-123";
                if (helpTopics.Items.Count != 0 || !helpBody.Text.StartsWith("No topics", StringComparison.Ordinal))
                    throw new Exception("Empty help search should explain result");
                helpSearch.Clear();
                if (helpTopics.Items.Count != expectedTopics)
                    throw new Exception("Clearing help search should restore all topics");
                Capture(help, Path.Combine(output, "ui-help.png"));
                help.Close();
            }
            foreach (string type in new[] { "UndoTextBox", "UndoRichTextBox" })
            {
                using var editor = (TextBoxBase)Activator.CreateInstance(assembly.GetType("ParserDesigner." + type)!)!;
                editor.Multiline = true;
                _ = editor.Handle;
                editor.Text = "výchozí 😀\r\n";
                editor.GetType().GetMethod("ResetHistory")!.Invoke(editor, null);
                string initial = editor.Text;
                for (int i = 0; i < 105; i++)
                {
                    editor.Select(editor.TextLength, 0);
                    editor.SelectedText = "x";
                }
                for (int i = 0; i < 100; i++)
                    Shortcut(editor, Keys.Control | Keys.Z);
                if (editor.Text != initial + "xxxxx")
                    throw new Exception(type + ": 100 undo steps failed");
                Shortcut(editor, Keys.Control | Keys.Z);
                if (editor.Text != initial + "xxxxx")
                    throw new Exception("History exceeded 100 steps");
                for (int i = 0; i < 100; i++)
                    Shortcut(editor, Keys.Control | Keys.Y);
                if (editor.Text != initial + new string('x', 105))
                    throw new Exception(type + ": redo failed");
                Shortcut(editor, Keys.Control | Keys.Z);
                editor.Select(editor.TextLength, 0);
                editor.SelectedText = "nové";
                string branch = editor.Text;
                Shortcut(editor, Keys.Control | Keys.Y);
                if (editor.Text != branch)
                    throw new Exception("New edit must discard redo branch");
                editor.Select(0, 7);
                editor.SelectedText = "změna";
                Shortcut(editor, Keys.Control | Keys.Z);
                if (editor.Text != branch)
                    throw new Exception($"{type}: Replacement undo failed: expected [{branch}], actual [{editor.Text}]");
                Shortcut(editor, Keys.Control | Keys.Shift | Keys.Z);
                if (!editor.Text.StartsWith("změna", StringComparison.Ordinal))
                    throw new Exception("Ctrl+Shift+Z redo failed");
                editor.Text = "programový zápis";
                if (editor is RichTextBox richEditor)
                {
                    richEditor.SelectAll();
                    richEditor.SelectionBackColor = Color.Yellow;
                }
                Shortcut(editor, Keys.Control | Keys.Z);
                if (!editor.Text.StartsWith("změna", StringComparison.Ordinal))
                    throw new Exception("Formatting must not consume undo step");
                editor.GetType().GetMethod("ResetHistory")!.Invoke(editor, null);
                string reset = editor.Text;
                Shortcut(editor, Keys.Control | Keys.Z);
                if (editor.Text != reset)
                    throw new Exception("New document history not cleared");
            }
            using var main = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.MainForm")!, true)!;
            main.ShowInTaskbar = false;
            main.Opacity = 0;
            main.Show();
            PumpUntil(() => Field<object?>(main, "result") is not null);
            if (!Field<TextBox>(main, "pattern").AccessibleDescription!.Contains("Decoded", StringComparison.Ordinal))
                throw new Exception("Regex field description missing");
            if (main.Controls.OfType<StatusStrip>().Count() != 1)
                throw new Exception("Help entry missing or duplicated");
            bool f1OpenedRegex = false;
            Field<TextBox>(main, "pattern").Focus();
            using (var closeHelp = new System.Windows.Forms.Timer { Interval = 100 })
            {
                closeHelp.Tick += (_, _) =>
                {
                    var opened = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "HelpWindow");
                    if (opened is null)
                        return;
                    opened.Opacity = 0;
                    f1OpenedRegex = Field<RichTextBox>(opened, "content").Text.StartsWith("Regex, Message", StringComparison.Ordinal);
                    opened.Close();
                    closeHelp.Stop();
                };
                closeHelp.Start();
                typeof(Control).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(main, [new KeyEventArgs(Keys.F1)]);
                closeHelp.Stop();
            }
            if (!f1OpenedRegex)
                throw new Exception("F1 must open help for the focused regex editor");
            var rich = Field<RichTextBox>(main, "message");
            rich.Select(1, 1);
            if (rich.SelectionBackColor.ToArgb() != Color.FromArgb(255, 235, 130).ToArgb())
                throw new Exception("Main highlight missing");
            rich.Select(rich.Text.IndexOf("404", StringComparison.Ordinal), 1);
            Color statusColor = rich.SelectionBackColor;
            rich.Select(rich.Text.IndexOf("Resource", StringComparison.Ordinal), 1);
            Color messageColor = rich.SelectionBackColor;
            if (statusColor == messageColor || statusColor == Color.White || messageColor == Color.White)
                throw new Exception("Tokens need distinct colors");
            var debugGrid = Field<DataGridView>(main, "grid");
            var statusRow = debugGrid.Rows.Cast<DataGridViewRow>().Single(r => r.Tag is DebugRow { Group: 1 });
            if (statusRow.Cells[2].Style.BackColor != statusColor)
                throw new Exception("Token legend differs from text color");
            Capture(main, Path.Combine(output, "ui-main.png"));
            Size largeMain = main.Size;
            main.Size = main.MinimumSize;
            Application.DoEvents();
            var mainToolbar = Descendants(main).OfType<ToolStrip>().Single(t => t.Name == "MainToolbar");
            if (!mainToolbar.Items.OfType<ToolStripDropDownButton>().Select(i => i.Text).SequenceEqual(["File", "Parser", "Testing", "View"]))
                throw new Exception("Main commands must be grouped into the File, Parser, Testing and View menus");
            if (mainToolbar.Items.Cast<ToolStripItem>().Any(i => i.Placement != ToolStripItemPlacement.Main))
                throw new Exception("Toolbar commands must fit at minimum width");
            foreach (var flow in Descendants(main).OfType<FlowLayoutPanel>())
                if (flow.Controls.Cast<Control>().Any(c => c.Bottom > flow.ClientSize.Height || c.Right > flow.ClientSize.Width))
                    throw new Exception("Main actions clipped at minimum size");
            Capture(main, Path.Combine(output, "ui-main-compact.png"));
            main.Size = largeMain;
            Application.DoEvents();
            var regexEditor = Field<TextBox>(main, "pattern");
            regexEditor.SelectionStart = regexEditor.Text.IndexOf("\\d", StringComparison.Ordinal);
            typeof(Control).GetMethod("OnMouseUp", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(regexEditor,
                [new MouseEventArgs(MouseButtons.Left, 1, 0, 0, 0)]);
            rich.Select(rich.Text.IndexOf("404", StringComparison.Ordinal), 1);
            if (rich.SelectionBackColor != Color.LightSkyBlue)
                throw new Exception("Click in regex group did not highlight token");
            if (!Field<Label>(main, "status").Text.Contains("Status", StringComparison.Ordinal))
                throw new Exception("Missing selected token name");
            regexEditor.SelectionStart = regexEditor.Text.IndexOf(".*", StringComparison.Ordinal);
            typeof(Control).GetMethod("OnKeyUp", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(regexEditor, [new KeyEventArgs(Keys.Right)]);
            rich.Select(rich.Text.IndexOf("Resource", StringComparison.Ordinal), 1);
            if (rich.SelectionBackColor != Color.LightSkyBlue)
                throw new Exception("Second regex group not highlighted");
            rich.Select(rich.Text.IndexOf("404", StringComparison.Ordinal), 1);
            if (rich.SelectionBackColor != statusColor)
                throw new Exception("Previous active group not restored");
            Capture(main, Path.Combine(output, "ui-regex-group.png"));
            regexEditor.SelectionStart = 0;
            Invoke(main, "HighlightRegexGroup");
            rich.Select(rich.Text.IndexOf("Resource", StringComparison.Ordinal), 1);
            if (rich.SelectionBackColor != messageColor)
                throw new Exception("Leaving regex group must restore token colors");
            main.GetType().GetField("loading", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(main, true);
            regexEditor.Text = @"(\d)+(?<Empty>)(x)?";
            rich.Text = "123 45";
            main.GetType().GetField("loading", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(main, false);
            Invoke(main, "Schedule");
            PumpUntil(() => Field<DebugResult?>(main, "result") is not null);
            regexEditor.SelectionStart = 2;
            Invoke(main, "HighlightRegexGroup");
            foreach (int position in new[] { 0, 1, 2, 4, 5 })
            {
                rich.Select(position, 1);
                if (rich.SelectionBackColor != Color.LightSkyBlue)
                    throw new Exception("Repeated captures across matches must all highlight");
            }
            regexEditor.SelectionStart = regexEditor.Text.IndexOf("Empty", StringComparison.Ordinal);
            Invoke(main, "HighlightRegexGroup");
            if (!Field<Label>(main, "status").Text.Contains("empty captures", StringComparison.Ordinal))
                throw new Exception("Empty captures must be explained");
            regexEditor.SelectionStart = regexEditor.Text.IndexOf("(x)", StringComparison.Ordinal) + 1;
            Invoke(main, "HighlightRegexGroup");
            if (!Field<Label>(main, "status").Text.Contains("no capture", StringComparison.Ordinal))
                throw new Exception("Unmatched group must be explained");
            var configEditor = Field<TextBox>(main, "source");
            string beforeGenerated = configEditor.Text;
            configEditor.Text = TokenGenerator.Apply(beforeGenerated, "(.*)", TokenGenerator.Draft(beforeGenerated, "(.*)"));
            Shortcut(configEditor, Keys.Control | Keys.Z);
            if (configEditor.Text != beforeGenerated)
                throw new Exception("Generated token configuration must undo in one step");
            main.GetType().GetField("dirty", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(main, false);
            main.Close();

            string source = File.ReadAllText(Path.Combine(root, "examples/submessages.sdkrfilereader.properties"));
            using var subDialog = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.SubmessageDialog")!,
                source, "id=LOGIN body=unrecognized login payload", 0, 1)!;
            subDialog.ShowInTaskbar = false;
            subDialog.Opacity = 0;
            subDialog.Show();
            Application.DoEvents();
            Descendants(subDialog).OfType<Button>().Single(b => b.Text == "+ Pattern").PerformClick();
            var subEdits = Field<Dictionary<string, TextBox>>(subDialog, "edits");
            subEdits["regex"].Text = "(unrecognized login payload)";
            subEdits["fields"].Text = "event.message";
            var subTree = Field<TreeView>(subDialog, "tree");
            subTree.SelectedNode = subTree.Nodes[1].Nodes[0];
            subTree.SelectedNode = subTree.Nodes[0].Nodes[2];
            if (subEdits["regex"].Text != "(unrecognized login payload)")
                throw new Exception("Switching patterns lost edits");
            Descendants(subDialog).OfType<Button>().Single(b => b.Text == "Test log with these changes").PerformClick();
            PumpUntil(() => Field<TextBox>(subDialog, "result").Text.Contains("submessage[0].pattern[2]", StringComparison.Ordinal));
            subEdits["regex"].SelectionStart = 2;
            var highlightSub = (Task)subDialog.GetType().GetMethod("HighlightGroupAsync", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(subDialog, null)!;
            PumpUntil(() => highlightSub.IsCompleted);
            highlightSub.GetAwaiter().GetResult();
            var subSample = Field<RichTextBox>(subDialog, "sample");
            subSample.Select(subSample.Text.IndexOf("unrecognized", StringComparison.Ordinal), 1);
            if (subSample.SelectionBackColor != Color.LightSkyBlue)
                throw new Exception("Submessage group must highlight original log offset");
            Capture(subDialog, Path.Combine(output, "ui-submessages.png"));
            Descendants(subDialog).OfType<Button>().Single(b => b.Text == "Apply to configuration").PerformClick();
            string editedSource = (string)subDialog.GetType().GetProperty("ResultSource")!.GetValue(subDialog)!;
            subDialog.Close();
            using var batch = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.BatchForm")!, source, "submessages.sdkrfilereader.properties")!;
            batch.ShowInTaskbar = false;
            batch.Opacity = 0;
            batch.Show();
            var logs = Field<List<LogEntry>>(batch, "logs");
            logs.AddRange(LogFile.Read(Path.Combine(root, "examples/submessages.log")));
            var run = (Task)batch.GetType().GetMethod("RunAsync", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(batch, null)!;
            PumpUntil(() => run.IsCompleted);
            run.GetAwaiter().GetResult();
            if (Field<ParserResult?[]>(batch, "results").Count(r => r?.Success == true) != 4)
                throw new Exception("Batch UI must report four matches");
            PumpUntil(() => Field<object?>(batch, "selectedResult") is not null);
            var result = Field<ParserResult>(batch, "selectedResult");
            if (!result.Success || result.Route != "submessage[0].pattern[0]")
                throw new Exception("Wrong initial UI selection");
            var text = Field<RichTextBox>(batch, "message");
            text.Select(text.Text.IndexOf("alice", StringComparison.Ordinal), 1);
            Color aliceColor = text.SelectionBackColor;
            text.Select(text.Text.IndexOf("success", StringComparison.Ordinal), 1);
            if (text.SelectionBackColor == aliceColor)
                throw new Exception("Submessage fields need distinct colors");
            var captureGrid = Field<DataGridView>(batch, "captures");
            var aliceRow = captureGrid.Rows.Cast<DataGridViewRow>().Single(r => r.Tag is ParserCapture { Name: "event.sourceUserName" });
            if (aliceRow.Cells[1].Style.BackColor != aliceColor)
                throw new Exception("Submessage color legend mismatch");
            Capture(batch, Path.Combine(output, "ui-batch.png"));
            Size largeBatch = batch.Size;
            batch.Size = batch.MinimumSize;
            Application.DoEvents();
            foreach (var flow in Descendants(batch).OfType<FlowLayoutPanel>())
                if (flow.Controls.Cast<Control>().Any(c => c.Bottom > flow.ClientSize.Height || c.Right > flow.ClientSize.Width))
                    throw new Exception("Batch actions clipped at minimum size");
            Capture(batch, Path.Combine(output, "ui-batch-compact.png"));
            batch.Size = largeBatch;
            Application.DoEvents();
            var filter = Field<ComboBox>(batch, "filter");
            filter.SelectedIndex = 2;
            if (Field<DataGridView>(batch, "list").RowCount != 2)
                throw new Exception("Problem filter should show two logs");
            PumpUntil(() => Field<ParserResult?>(batch, "selectedResult")?.State == ParseState.SubmessageMismatch);
            filter.SelectedIndex = 3;
            Application.DoEvents();
            if (Field<DataGridView>(batch, "list").RowCount != 0 || text.TextLength != 0)
                throw new Exception("Empty filter did not clear detail");
            filter.SelectedIndex = 0;
            Field<DataGridView>(batch, "list").CurrentCell = Field<DataGridView>(batch, "list").Rows[3].Cells[0];
            var applyParser = (Task)batch.GetType().GetMethod("ApplyParserAsync", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(batch, [editedSource])!;
            PumpUntil(() => applyParser.IsCompleted);
            applyParser.GetAwaiter().GetResult();
            PumpUntil(() => Field<ParserResult?>(batch, "selectedResult") is not null);
            if (Field<ParserResult?>(batch, "selectedResult")?.UsedPattern != 2)
                throw new Exception("Wrong retest detail pattern");
            if (Field<DataGridView>(batch, "list").CurrentCell!.RowIndex != 3)
                throw new Exception("Retest lost selected log");
            if (Field<ParserResult?[]>(batch, "results").Count(r => r?.Success == true) != 5)
                throw new Exception("Retest did not use new pattern");
            if ((string)batch.GetType().GetProperty("ConfigurationSource")!.GetValue(batch)! != editedSource)
                throw new Exception("Edited config not returned");
            Capture(batch, Path.Combine(output, "ui-batch-edited.png"));
            batch.Close();
            using var tokenDialog = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.TokenDialog")!,
                "token.count=1\ntoken[0].name=Message", @"(\d+)(?:-)(?<Kind>[A-Z]+)", "404-ERROR")!;
            tokenDialog.ShowInTaskbar = false;
            tokenDialog.Opacity = 0;
            tokenDialog.Show();
            Application.DoEvents();
            var tokenTable = tokenDialog.Controls.OfType<DataGridView>().Single();
            PumpUntil(() => Convert.ToString(tokenTable.Rows[0].Cells[4].Value) == "404");
            if (Convert.ToString(tokenTable.Rows[1].Cells[4].Value) != "ERROR" || !tokenTable.Columns[4].ReadOnly)
                throw new Exception("Token snippet must show the captured text in a read-only column");
            if (tokenTable.Rows.Count != 2)
                throw new Exception("Token preview count incorrect");
            if (tokenTable.Columns[2] is not DataGridViewComboBoxColumn typeColumn || !typeColumn.Items.Contains("RegexToken"))
                throw new Exception("Token type dropdown missing");
            tokenTable.Rows[1].Cells[2].Value = "TimeStamp";
            if (Convert.ToString(tokenTable.Rows[1].Cells[3].Value) != "yyyy-MM-dd HH:mm:ss")
                throw new Exception("Timestamp format suggestion missing");
            tokenTable.Rows[1].Cells[3].Value = "yyyy-MM-dd'T'HH:mm:ss.SSSZ";
            tokenTable.Rows[1].Cells[2].Value = "Date";
            if (Convert.ToString(tokenTable.Rows[1].Cells[3].Value) != "yyyy-MM-dd'T'HH:mm:ss.SSSZ")
                throw new Exception("Changing type overwrote custom format");
            tokenTable.Rows[1].Cells[2].Value = "TimeStamp";
            tokenTable.Rows[0].Cells[1].Value = "Message";
            Capture(tokenDialog, Path.Combine(output, "ui-tokens.png"));
            tokenDialog.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<Button>().First().PerformClick();
            string generated = (string)tokenDialog.GetType().GetProperty("ResultSource")!.GetValue(tokenDialog)!;
            if (new PropertiesDocument(generated).Get("token.count") != "2")
                throw new Exception("Token dialog did not apply");
            if (new PropertiesDocument(generated).Get("token[1].format") != "yyyy-MM-dd'T'HH:mm:ss.SSSZ")
                throw new Exception("Token format export changed syntax");
            if (char.IsWhiteSpace(generated[0]) || generated.Contains("\r\n\r\n", StringComparison.Ordinal))
                throw new Exception("Generated configuration has extra leading or blank lines");
            tokenDialog.Close();
            foreach (var sampleCase in new[]
            {
                (Pattern: "(a)?()", Input: "", First: "— no capture", Second: "(empty capture)"),
                (Pattern: @"(\d)+(x)?", Input: "123", First: "3", Second: "— no capture"),
                (Pattern: "(a)(b)", Input: "xyz", First: "— no capture", Second: "— no capture")
            })
            {
                using var snippetDialog = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.TokenDialog")!, "", sampleCase.Pattern, sampleCase.Input)!;
                snippetDialog.ShowInTaskbar = false;
                snippetDialog.Opacity = 0;
                snippetDialog.Show();
                var snippetTable = snippetDialog.Controls.OfType<DataGridView>().Single();
                PumpUntil(() => Convert.ToString(snippetTable.Rows[0].Cells[4].Value) != "Loading…");
                if (Convert.ToString(snippetTable.Rows[0].Cells[4].Value) != sampleCase.First || Convert.ToString(snippetTable.Rows[1].Cells[4].Value) != sampleCase.Second)
                    throw new Exception("Snippet must distinguish missing, empty and repeated captures");
                snippetDialog.Close();
            }
            using var formatDialog = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.TokenFormatDialog")!, "TimeStamp", "yyyy-MM-dd")!;
            formatDialog.ShowInTaskbar = false;
            formatDialog.Opacity = 0;
            formatDialog.Show();
            Application.DoEvents();
            var formatEdit = Field<TextBox>(formatDialog, "format");
            formatEdit.Select(formatEdit.TextLength, 0);
            Descendants(formatDialog).OfType<Button>().Single(b => b.Text == "HH — Hour 0–23").PerformClick();
            if (formatEdit.Text != "yyyy-MM-ddHH")
                throw new Exception("Format builder must insert at caret");
            Shortcut(formatEdit, Keys.Control | Keys.Z);
            if (formatEdit.Text != "yyyy-MM-dd")
                throw new Exception("Format builder undo failed");
            var presets = Descendants(formatDialog).OfType<ComboBox>().Single();
            presets.SelectedItem = "yyyy-MM-dd'T'HH:mm:ssZ";
            if (formatEdit.Text != "yyyy-MM-dd'T'HH:mm:ssZ")
                throw new Exception("Format preset not selected");
            Capture(formatDialog, Path.Combine(output, "ui-token-format.png"));
            Descendants(formatDialog).OfType<Button>().Single(b => b.Text == "Apply format").PerformClick();
            if ((string)formatDialog.GetType().GetProperty("ResultFormat")!.GetValue(formatDialog)! != "yyyy-MM-dd'T'HH:mm:ssZ")
                throw new Exception("Format builder result incorrect");
            formatDialog.Close();
            Console.WriteLine("PASS UI startup, highlights, submessages, filters, token generation and screenshots.");
            string mappingSource = "token.count=1\ntoken[0].name=Msg\ntoken[0].type=String\nevent.message=Msg\nevent.deviceVendor=__stringConstant(\"Old\")\ncustom.keep=true";
            using var mapping = (Form)Activator.CreateInstance(assembly.GetType("ParserDesigner.EventMappingDialog")!, mappingSource)!;
            mapping.ShowInTaskbar = false;
            mapping.Opacity = 0;
            mapping.Show();
            Application.DoEvents();
            var mappingTable = Field<DataGridView>(mapping, "table");
            var mappingTarget = Field<ComboBox>(mapping, "target");
            var mappingMode = Field<ComboBox>(mapping, "mode");
            var mappingValue = Field<ComboBox>(mapping, "value");
            if (mappingTable.Rows.Count != 2 || !mappingValue.Items.Contains("Msg"))
                throw new Exception("Existing mapping or token choices missing");
            mappingTarget.Text = "event.name";
            mappingMode.SelectedIndex = 1;
            mappingValue.Text = "Přihlášení";
            Descendants(mapping).OfType<Button>().Single(b => b.Text == "Add / update").PerformClick();
            mappingTarget.Text = "event.deviceVendor";
            mappingValue.Text = "New";
            Descendants(mapping).OfType<Button>().Single(b => b.Text == "Add / update").PerformClick();
            if (mappingTable.Rows.Count != 3)
                throw new Exception("Updating existing field created duplicate");
            mappingTable.Rows[0].Cells[1].Value = "__customOperation(Msg)";
            Capture(mapping, Path.Combine(output, "ui-event-mapping.png"));
            mapping.Size = mapping.MinimumSize;
            Application.DoEvents();
            foreach (var flow in Descendants(mapping).OfType<FlowLayoutPanel>())
                if (flow.Controls.Cast<Control>().Any(c => c.Bottom > flow.ClientSize.Height || c.Right > flow.ClientSize.Width))
                    throw new Exception("Mapping actions clipped at minimum size");
            Capture(mapping, Path.Combine(output, "ui-event-mapping-compact.png"));
            Descendants(mapping).OfType<Button>().Single(b => b.Text == "Apply to configuration").PerformClick();
            var mappedDoc = new PropertiesDocument((string)mapping.GetType().GetProperty("ResultSource")!.GetValue(mapping)!);
            if (mappedDoc.Get("event.name") != "__stringConstant(\"Přihlášení\")" || mappedDoc.Get("event.deviceVendor") != "__stringConstant(\"New\")" || mappedDoc.Get("event.message") != "__customOperation(Msg)" || mappedDoc.Get("custom.keep") != "true")
                throw new Exception("Mapping editor export failed");
            mapping.Close();
            Console.WriteLine("PASS event mapping editor, constants, updates and export.");
            CheckAppearanceAndEditorTools(output);
            Console.WriteLine("PASS theme, fonts, editor zoom, Find/Replace and recent files.");
            CheckEditorsPanesAndFamilies(output);
            Console.WriteLine("PASS line numbers, Ln/Col, message file and Reload, remembered panes, copy menus, dark tabs and structured families.");
            return 0;
        }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
}

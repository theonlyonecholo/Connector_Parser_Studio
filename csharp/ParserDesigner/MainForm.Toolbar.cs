
using ParserCore;

namespace ParserDesigner;

internal sealed partial class MainForm
{
    /// <summary>Builds the command groups in parser authoring order.</summary>
    private ToolStrip CreateToolbar()
    {
        var files = new ToolStrip { Name = "MainToolbar", Dock = DockStyle.Fill, GripStyle = ToolStripGripStyle.Hidden, CanOverflow = true, Padding = new Padding(0, 2, 0, 2), RenderMode = ToolStripRenderMode.System, Font = Theme.UiFont };
        ToolStripDropDownButton Menu(string title)
        {
            var menu = new ToolStripDropDownButton(title) { AutoToolTip = false };
            menu.DropDown.ShowItemToolTips = true;
            files.Items.Add(menu);
            return menu;
        }
        ToolStripMenuItem Item(ToolStripDropDownItem menu, string title, Action action, string help)
        {
            var item = new ToolStripMenuItem(title) { ToolTipText = help, AccessibleDescription = help };
            item.Click += (_, _) => Guard(action);
            menu.DropDownItems.Add(item);
            return item;
        }
        var fileMenu = Menu("File");
        Item(fileMenu, "Open parser…", OpenFile, "Load the .properties configuration and main regex.");
        Item(fileMenu, "Save   Ctrl+S", () => SaveFile(false), "Write the configuration to disk.");
        Item(fileMenu, "Save as…", () => SaveFile(true), "Save the parser to another file.");
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        Item(fileMenu, "Load message…", LoadMessage, "Load text into Message to test a single input.");
        fileMenu.DropDownItems.Add(new ToolStripSeparator());
        var recent = new ToolStripMenuItem("Recent files") { Name = "RecentFiles", ToolTipText = "Recently opened parsers and message files, shared with the cross-platform edition." };
        recent.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
        recent.DropDownOpening += (_, _) => FillRecent(recent);
        fileMenu.DropDownItems.Add(recent);
        var parserMenu = Menu("Parser");
        Item(parserMenu, "1. Tokens from regex…", GenerateTokens, "Name capturing groups and select their types and formats.");
        Item(parserMenu, "2. Submessages…", EditSubmessages, "Log body variants and pattern order.");
        Item(parserMenu, "3. Event mapping…", EditEventMapping, "Assign tokens, constants and expressions to event fields.");
        Item(parserMenu, "4. Severity / processors…", EditAdvanced, "Severity normalization and downstream parsers.");
        parserMenu.DropDownItems.Add(new ToolStripSeparator());
        Item(parserMenu, "Regex → Configuration", WritePattern, "Escape the working regex and write it to properties.");
        Item(parserMenu, "Configuration → Regex", ReadPattern, "Load the decoded regex from the configuration.");
        var testMenu = Menu("Testing");
        Item(testMenu, "Test message / Debug   F5", () => { tabs.SelectedIndex = 1; _ = AnalyzeAsync(); }, "Show matches and captures for the working regex.");
        Item(testMenu, "Test log file…", OpenBatch, "Test an entire file and browse and debug its logs.");
        Item(testMenu, "Stop", Stop, "Cancel the running preview.");
        var viewMenu = Menu("View");
        var themeItems = new List<(ToolStripMenuItem Item, ThemeChoice Choice)>();
        foreach (var (title, choice) in new[] { ("Light theme", ThemeChoice.Light), ("Dark theme", ThemeChoice.Dark), ("System theme", ThemeChoice.System) })
            themeItems.Add((Item(viewMenu, title, () => ChangeAppearance(Theme.Current with
            {
                Theme = choice
            }), "Color theme for every window. System follows the Windows app mode setting. Saved for this user."), choice));
        viewMenu.DropDownOpening += (_, _) =>
        {
            foreach (var (item, choice) in themeItems)
                item.Checked = Theme.Current.Theme == choice;
        };
        Item(viewMenu, "Fonts and theme…", () =>
        {
            using var dialog = new AppearanceDialog();
            dialog.ShowDialog(this);
        }, "Choose the theme, the interface font and the editor font (Windows font picker). Saved for this user.");
        viewMenu.DropDownItems.Add(new ToolStripSeparator());
        Item(viewMenu, "Find…   Ctrl+F", () => FindReplaceForm.Open(LastEditor, replace: false), "Find text in the editor you used last.");
        Item(viewMenu, "Replace…   Ctrl+H", () => FindReplaceForm.Open(LastEditor, replace: true), "Find and replace text in the editor you used last (editable text only).");
        viewMenu.DropDownItems.Add(new ToolStripSeparator());
        Item(viewMenu, "Zoom in   Ctrl +", () => EditorTools.Zoom(this, 1), "Make the text in every editor one point larger. Ctrl+mouse wheel also zooms.");
        Item(viewMenu, "Zoom out   Ctrl −", () => EditorTools.Zoom(this, -1), "Make the text in every editor one point smaller.");
        Item(viewMenu, "Reset zoom   Ctrl 0", () => EditorTools.Zoom(this, 0), "Return the editors to the default text size.");
        files.Items.Add(new ToolStripSeparator());
        var save = new ToolStripButton("Save") { ToolTipText = "Save configuration (Ctrl+S)" };
        save.Click += (_, _) => Guard(() => SaveFile(false));
        files.Items.Add(save);
        var batchTest = new ToolStripButton("Test logs…") { ToolTipText = "Test one parser against a log file" };
        batchTest.Click += (_, _) => Guard(OpenBatch);
        files.Items.Add(batchTest);
        return files;
    }

    /// <summary>Lists recent parsers and message files (shared with the cross-platform edition); missing files are disabled.</summary>
    private void FillRecent(ToolStripMenuItem recent)
    {
        recent.DropDownItems.Clear();
        void Section(string caption, RecentKind kind, Action<string> open)
        {
            var files = RecentFiles.Get(kind);
            if (files.Count == 0)
                return;
            if (recent.DropDownItems.Count > 0)
                recent.DropDownItems.Add(new ToolStripSeparator());
            recent.DropDownItems.Add(new ToolStripMenuItem(caption) { Enabled = false, Font = new Font(Theme.UiFont, FontStyle.Bold) });
            foreach (string file in files)
            {
                bool exists = File.Exists(file);
                var item = new ToolStripMenuItem(Path.GetFileName(file) + "   " + Path.GetDirectoryName(file) + (exists ? "" : "   (missing)"))
                {
                    Enabled = exists,
                    ToolTipText = file
                };
                item.Click += (_, _) => Guard(() => open(file));
                recent.DropDownItems.Add(item);
            }
        }
        Section("Parsers", RecentKind.Parser, file => { if (CanLeave()) OpenParserFile(file); });
        Section("Message files", RecentKind.Message, LoadMessageFile);
        if (recent.DropDownItems.Count == 0)
            recent.DropDownItems.Add(new ToolStripMenuItem("(empty)") { Enabled = false });
        else
        {
            recent.DropDownItems.Add(new ToolStripSeparator());
            var clear = new ToolStripMenuItem("Clear recent files");
            clear.Click += (_, _) => RecentFiles.Clear();
            recent.DropDownItems.Add(clear);
        }
        Theme.StyleItems(recent.DropDownItems);
    }

    private void ChangeAppearance(AppearanceSettings settings)
    {
        if (Theme.Change(settings) is { } problem)
            MessageBox.Show(this, problem, "Appearance", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

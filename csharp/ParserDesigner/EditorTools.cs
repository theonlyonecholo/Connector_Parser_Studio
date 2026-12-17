using System.Runtime.CompilerServices;

namespace ParserDesigner;

/// <summary>
/// Keyboard and mouse tools for every multi-line editor: Ctrl+F find, Ctrl+H replace, F3 / Shift+F3 find again,
/// and Ctrl+mouse wheel, Ctrl+plus, Ctrl+minus and Ctrl+0 to zoom all editors (the saved editor font size).
/// </summary>
internal static class EditorTools
{
    private static readonly ConditionalWeakTable<TextBoxBase, object> Attached = new();

    public static void Attach(TextBoxBase editor)
    {
        if (Attached.TryGetValue(editor, out _))
            return;
        Attached.Add(editor, new object());
        // Keep the found text visible while the Find window has the focus.
        editor.HideSelection = false;
        editor.KeyDown += (_, e) =>
        {
            int? zoom = e.Control ? ZoomStep(e.KeyCode) : null;
            bool handled = true;
            if (zoom is { } step)
                Zoom(editor, step);
            else if (e.Control && e.KeyCode == Keys.F)
                FindReplaceForm.Open(editor, replace: false);
            else if (e.Control && e.KeyCode == Keys.H)
                FindReplaceForm.Open(editor, replace: true);
            else if (!e.Control && !e.Alt && e.KeyCode == Keys.F3)
                FindReplaceForm.FindAgain(editor, forward: !e.Shift);
            else
                handled = false;
            if (handled)
            {
                e.Handled = true;
                e.SuppressKeyPress = true; // Ctrl+H would otherwise type a backspace.
            }
        };
        editor.MouseWheel += (_, e) =>
        {
            if ((Control.ModifierKeys & Keys.Control) == 0 || e.Delta == 0)
                return;
            // Handled also stops RichTextBox's own zoom, so every editor keeps the same size.
            if (e is HandledMouseEventArgs handled)
                handled.Handled = true;
            Zoom(editor, e.Delta > 0 ? 1 : -1);
        };
    }

    /// <summary>+1, -1 or 0 (reset) for a zoom key; null for any other key.</summary>
    internal static int? ZoomStep(Keys key) => key switch
    {
        Keys.Oemplus or Keys.Add => 1,
        Keys.OemMinus or Keys.Subtract => -1,
        Keys.D0 or Keys.NumPad0 => 0,
        _ => null
    };

    public static void Zoom(Control owner, int step)
    {
        if (Theme.ZoomEditors(step) is { } problem)
            MessageBox.Show(owner.FindForm(), problem, "Editor size", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}

/// <summary>
/// One modeless Find / Replace window for the editor that opened it. Searches wrap around; Replace all is one undo step.
/// Read-only editors (Diagnostics, help) offer Find only.
/// </summary>
internal sealed class FindReplaceForm : Form
{
    private static FindReplaceForm? instance;
    private static string lastSearch = "";
    private static bool lastMatchCase;
    private readonly TextBox find = new() { Width = 320 };
    private readonly TextBox replacement = new() { Width = 320 };
    private readonly CheckBox matchCase = new() { Text = "Match case", AutoSize = true };
    private readonly Label status = new() { AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private readonly Label replaceLabel = new() { Text = "Replace with", AutoSize = true, Padding = new Padding(0, 6, 0, 0) };
    private readonly Button replaceButton = new() { Text = "Replace", AutoSize = true };
    private readonly Button replaceAllButton = new() { Text = "Replace all", AutoSize = true };
    private TextBoxBase target;

    private FindReplaceForm(TextBoxBase editor)
    {
        target = editor;
        Text = "Find";
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        KeyPreview = true;
        var layout = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(10) };
        layout.Controls.Add(new Label { Text = "Find", AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, 0, 0);
        layout.Controls.Add(find, 1, 0);
        layout.Controls.Add(replaceLabel, 0, 1);
        layout.Controls.Add(replacement, 1, 1);
        layout.Controls.Add(matchCase, 1, 2);
        var buttons = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        Button Command(string text, Action action)
        {
            var button = new Button { Text = text, AutoSize = true };
            button.Click += (_, _) => action();
            buttons.Controls.Add(button);
            return button;
        }
        AcceptButton = Command("Find next", () => Find(forward: true));
        Command("Find previous", () => Find(forward: false));
        replaceButton.Click += (_, _) => ReplaceOne();
        replaceAllButton.Click += (_, _) => ReplaceAll();
        buttons.Controls.Add(replaceButton);
        buttons.Controls.Add(replaceAllButton);
        Command("Close", Close);
        layout.Controls.Add(buttons, 1, 3);
        layout.Controls.Add(status, 1, 4);
        Controls.Add(layout);
        find.Text = lastSearch;
        matchCase.Checked = lastMatchCase;
        find.TextChanged += (_, _) => lastSearch = find.Text;
        matchCase.CheckedChanged += (_, _) => lastMatchCase = matchCase.Checked;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
            else if (e.KeyCode == Keys.F3)
                Find(forward: !e.Shift);
            else
                return;
            e.Handled = e.SuppressKeyPress = true;
        };
        FormClosed += (_, _) => instance = null;
        Theme.Apply(this);
    }

    /// <summary>Opens (or moves) the window to <paramref name="editor"/>; a short one-line selection becomes the search text.</summary>
    public static FindReplaceForm Open(TextBoxBase editor, bool replace)
    {
        instance ??= new FindReplaceForm(editor);
        instance.target = editor;
        string selected = editor.SelectedText;
        if (selected.Length is > 0 and < 200 && !selected.Contains('\n'))
            instance.find.Text = selected;
        bool canReplace = replace && !editor.ReadOnly;
        instance.Text = canReplace ? "Replace" : "Find";
        instance.replaceLabel.Visible = instance.replacement.Visible = instance.replaceButton.Visible = instance.replaceAllButton.Visible = canReplace;
        instance.status.Text = "";
        if (!instance.Visible)
            instance.Show(editor.FindForm());
        instance.Activate();
        instance.find.Focus();
        instance.find.SelectAll();
        return instance;
    }

    /// <summary>F3 in an editor: repeats the last search there, or opens Find when nothing was searched yet.</summary>
    public static void FindAgain(TextBoxBase editor, bool forward)
    {
        if (lastSearch.Length == 0)
        {
            Open(editor, replace: false);
            return;
        }
        if (instance is not null)
            instance.target = editor;
        Search(editor, lastSearch, lastMatchCase, forward, out _);
    }

    internal bool Find(bool forward)
    {
        bool found = Search(target, find.Text, matchCase.Checked, forward, out string message);
        status.Text = message;
        return found;
    }

    /// <summary>Selects the next (or previous) occurrence after (or before) the selection, wrapping around the text.</summary>
    internal static bool Search(TextBoxBase editor, string text, bool caseSensitive, bool forward, out string message)
    {
        message = "";
        if (text.Length == 0)
            return false;
        string content = editor.Text;
        var comparison = caseSensitive ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        int index;
        bool wrapped = false;
        if (forward)
        {
            int from = Math.Min(content.Length, editor.SelectionStart + editor.SelectionLength);
            index = content.IndexOf(text, from, comparison);
            if (index < 0 && from > 0)
            {
                index = content.IndexOf(text, 0, comparison);
                wrapped = true;
            }
        }
        else
        {
            int before = editor.SelectionStart - 1;
            index = before < 0 ? -1 : content.LastIndexOf(text, before, comparison);
            if (index < 0 && content.Length > 0)
            {
                index = content.LastIndexOf(text, content.Length - 1, comparison);
                wrapped = true;
            }
        }
        if (index < 0)
        {
            message = "Not found.";
            return false;
        }
        editor.Select(index, text.Length);
        editor.ScrollToCaret();
        message = wrapped ? "Wrapped around." : "";
        return true;
    }

    internal void ReplaceOne()
    {
        if (target.ReadOnly || find.Text.Length == 0)
            return;
        var comparison = matchCase.Checked ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        if (target.SelectionLength == find.Text.Length && string.Equals(target.SelectedText, find.Text, comparison))
            target.SelectedText = replacement.Text;
        Find(forward: true);
    }

    internal int ReplaceAll()
    {
        if (target.ReadOnly || find.Text.Length == 0)
            return 0;
        var comparison = matchCase.Checked ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        string content = target.Text;
        var result = new System.Text.StringBuilder(content.Length);
        int count = 0, position = 0;
        for (int index = content.IndexOf(find.Text, comparison); index >= 0; index = content.IndexOf(find.Text, position, comparison))
        {
            result.Append(content, position, index - position).Append(replacement.Text);
            position = index + find.Text.Length;
            count++;
        }
        if (count > 0)
        {
            result.Append(content, position, content.Length - position);
            // One assignment is one undo step in the editor's history.
            target.Text = result.ToString();
        }
        status.Text = count == 0 ? "Not found." : "Replaced " + count.ToString("N0", System.Globalization.CultureInfo.InvariantCulture) + (count == 1 ? " occurrence." : " occurrences.");
        return count;
    }
}

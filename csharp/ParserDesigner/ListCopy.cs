namespace ParserDesigner;

/// <summary>Copy commands for result lists: Ctrl+C copies the selected row; the right-click menu adds the full value and all rows.</summary>
internal static class ListCopy
{
    /// <param name="fullValue">The row's complete value (never shortened like the cell text), or null to use the last cell.</param>
    public static void Attach(DataGridView grid, Func<DataGridViewRow, string?>? fullValue = null)
    {
        grid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;
        string RowText(DataGridViewRow row) => string.Join("\t", row.Cells.Cast<DataGridViewCell>().Select(c => c.FormattedValue?.ToString() ?? ""));
        DataGridViewRow? Selected() => grid.SelectedRows.Count > 0 ? grid.SelectedRows[0] : grid.CurrentRow;
        var menu = new ContextMenuStrip();
        var copyRow = new ToolStripMenuItem("Copy row   Ctrl+C", null, (_, _) => { if (Selected() is { } row) Put(RowText(row)); });
        var copyValue = new ToolStripMenuItem("Copy value", null, (_, _) =>
        {
            if (Selected() is { } row)
                Put(fullValue?.Invoke(row) ?? row.Cells[^1].Value?.ToString() ?? "");
        });
        var copyAll = new ToolStripMenuItem("Copy all rows", null, (_, _) =>
        {
            if (grid.Rows.Count > 0)
                Put(string.Join(Environment.NewLine, grid.Rows.Cast<DataGridViewRow>().Select(RowText)));
        });
        menu.Items.AddRange([copyRow, copyValue, copyAll]);
        menu.Opening += (_, e) =>
        {
            copyRow.Enabled = copyValue.Enabled = Selected() is not null;
            copyAll.Enabled = grid.Rows.Count > 0;
            Theme.StyleItems(menu.Items);
            menu.BackColor = Theme.Surface;
        };
        // A right-click selects the row under the mouse first, as in Explorer.
        grid.CellMouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                grid.ClearSelection();
                grid.Rows[e.RowIndex].Selected = true;
                grid.CurrentCell = grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
            }
        };
        grid.ContextMenuStrip = menu;
    }

    public static void Attach(ListBox list)
    {
        var menu = new ContextMenuStrip();
        var copy = new ToolStripMenuItem("Copy   Ctrl+C", null, (_, _) => { if (list.SelectedItem is { } item) Put(item.ToString() ?? ""); });
        var copyAll = new ToolStripMenuItem("Copy all rows", null, (_, _) => Put(string.Join(Environment.NewLine, list.Items.Cast<object>().Select(i => i.ToString()))));
        menu.Items.AddRange([copy, copyAll]);
        menu.Opening += (_, _) =>
        {
            copy.Enabled = list.SelectedItem is not null;
            copyAll.Enabled = list.Items.Count > 0;
            Theme.StyleItems(menu.Items);
            menu.BackColor = Theme.Surface;
        };
        list.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.C && list.SelectedItem is { } item)
            {
                Put(item.ToString() ?? "");
                e.Handled = true;
            }
        };
        list.ContextMenuStrip = menu;
    }

    private static void Put(string text)
    {
        if (text.Length > 0)
            Clipboard.SetText(text);
    }
}

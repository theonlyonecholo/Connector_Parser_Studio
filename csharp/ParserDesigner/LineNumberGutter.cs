using System.Runtime.InteropServices;

namespace ParserDesigner;

/// <summary>Line numbers beside a multi-line editor without word wrap, kept in step with its scrolling.</summary>
internal sealed class LineNumberGutter : Control
{
    private const int EmGetFirstVisibleLine = 0x00CE;
    private readonly TextBoxBase editor;

    public LineNumberGutter(TextBoxBase editor)
    {
        this.editor = editor;
        Dock = DockStyle.Left;
        TabStop = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        editor.TextChanged += (_, _) => UpdateWidthAndRedraw();
        editor.FontChanged += (_, _) => UpdateWidthAndRedraw();
        editor.Resize += (_, _) => Invalidate();
        if (editor is UndoTextBox undo)
            undo.ViewChanged += (_, _) => Invalidate();
        UpdateWidthAndRedraw();
    }

    /// <summary>Number of the first line shown, counted from 1 (for tests).</summary>
    internal int FirstVisibleLine => editor.IsHandleCreated ? (int)SendMessage(editor.Handle, EmGetFirstVisibleLine, IntPtr.Zero, IntPtr.Zero) + 1 : 1;

    private void UpdateWidthAndRedraw()
    {
        int lines = Math.Max(1, editor.GetLineFromCharIndex(editor.TextLength) + 1);
        int width = TextRenderer.MeasureText(new string('9', Math.Max(2, lines.ToString(System.Globalization.CultureInfo.InvariantCulture).Length)), editor.Font).Width + 14;
        if (Width != width)
            Width = width;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(BackColor);
        if (!editor.IsHandleCreated)
            return;
        int first = FirstVisibleLine - 1;
        int total = editor.GetLineFromCharIndex(editor.TextLength) + 1;
        int lineHeight = editor.Font.Height;
        int start = editor.GetFirstCharIndexFromLine(first);
        // The editor's first visible line starts at this height in its client area (border and padding included).
        int top = start >= 0 ? editor.GetPositionFromCharIndex(start).Y : 1;
        // Where the editor's client area starts relative to the gutter (the border, not the scroll bars).
        int offset = editor.PointToScreen(Point.Empty).Y - PointToScreen(Point.Empty).Y;
        var format = TextFormatFlags.Right | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
        for (int line = first, y = top + offset; line < total && y < Height; line++, y += lineHeight)
            TextRenderer.DrawText(e.Graphics, (line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), editor.Font,
                new Rectangle(0, y, Width - 6, lineHeight), Theme.MutedInk, format);
    }

    /// <summary>"Ln 3, Col 7" for the caret of an editor: logical lines and columns, counted from 1.</summary>
    internal static string CaretText(TextBoxBase editor)
    {
        string text = editor.Text;
        int caret = Math.Clamp(editor.SelectionStart, 0, text.Length);
        var before = text.AsSpan(0, caret);
        int line = before.Count('\n') + 1;
        int column = caret - (before.LastIndexOf('\n') + 1) + 1;
        return $"Ln {line}, Col {column}";
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SendMessage(IntPtr handle, int message, IntPtr wParam, IntPtr lParam);
}

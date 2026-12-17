using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;

namespace ParserDesigner.CrossPlatform;

internal sealed class HelpDialog : Window
{
    public HelpDialog(string topic = "start")
    {
        Ui.Setup(this, "Connector Parser Studio · Offline help", 1100, 780);
        var search = Ui.Input("", "Search topic titles and their contents.");
        search.PlaceholderText = "Search help…";
        var topics = new ListBox();
        var body = Ui.Editor(readOnly: true);
        HeadingColorizer.Attach(body);
        topics.SelectionChanged += (_, _) =>
        {
            if (topics.SelectedItem is TopicItem item)
                body.Text = item.Topic.Title + "\n\n" + item.Topic.Text.ReplaceLineEndings("\n");
        };
        void Filter()
        {
            string currentId = (topics.SelectedItem as TopicItem)?.Topic.Id ?? topic;
            var items = HelpTopics.All.Where(t => (t.Title + " " + t.Text).Contains(search.Text ?? "", StringComparison.OrdinalIgnoreCase)).Select(t => new TopicItem(t)).ToArray();
            topics.ItemsSource = items;
            topics.SelectedItem = items.FirstOrDefault(t => t.Topic.Id == currentId)
                ?? items.FirstOrDefault(t => t.Topic.Id == topic)
                ?? items.FirstOrDefault();
            if (items.Length == 0)
                body.Text = "No topics match your search.";
        }
        search.TextChanged += (_, _) => Filter();
        Content = new Border { Padding = new Thickness(18), Child = Ui.Rows("Auto,*", search, Ui.Columns("280,*", topics, body)) };
        Filter();
    }
    /// <summary>Draws the topic title (first line) larger and section headings (HelpTopics.IsHeading) in bold, in the heading color.</summary>
    internal sealed class HeadingColorizer(TextEditor editor) : DocumentColorizingTransformer
    {
        internal const double TitleScale = 1.3;
        private static readonly IBrush Light = Brush.Parse("#1f4e86"), Dark = Brush.Parse("#8ab8e6");
        private TextDocument? lastDocument;
        private ITextSourceVersion? version;
        private HashSet<int> headings = [];

        /// <summary>One-based numbers of the heading lines of the shown text; line 1 is the title when more text follows.</summary>
        internal IReadOnlySet<int> HeadingLines
        {
            get
            {
                Refresh();
                return headings;
            }
        }

        private void Refresh()
        {
            var document = editor.Document;
            if (document == lastDocument && document.Version == version)
                return;
            lastDocument = document;
            version = document.Version;
            string[] lines = document.Text.Split('\n');
            headings = [.. Enumerable.Range(0, lines.Length).Where(i => HelpTopics.IsHeading(lines, i)).Select(i => i + 1)];
        }

        protected override void ColorizeLine(DocumentLine line)
        {
            Refresh();
            bool title = line.LineNumber == 1 && editor.Document.LineCount > 1;
            if (!title && !headings.Contains(line.LineNumber))
                return;
            var brush = editor.ActualThemeVariant == ThemeVariant.Dark ? Dark : Light;
            ChangeLinePart(line.Offset, line.EndOffset, part =>
            {
                var run = part.TextRunProperties;
                run.SetTypeface(new Typeface(run.Typeface.FontFamily, FontStyle.Normal, FontWeight.Bold));
                run.SetForegroundBrush(brush);
                if (title)
                    run.SetFontRenderingEmSize(run.FontRenderingEmSize * TitleScale);
            });
        }

        internal static void Attach(TextEditor editor)
        {
            editor.TextArea.TextView.LineTransformers.Add(new HeadingColorizer(editor));
            editor.ActualThemeVariantChanged += (_, _) => editor.TextArea.TextView.Redraw();
        }
    }

    private sealed record TopicItem(HelpTopic Topic)
    {
        public override string ToString() => Topic.Title;
    }
}

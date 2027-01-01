using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Text struck out with solid bars. The bars follow the real words, so a file keeps its shape when it opens.</summary>
    public class RedactedText : VisualElement
    {
        static Color Bar { get { var c = Palette.Slate; c.a = 0.34f; return c; } }
        readonly List<Rect> bars = new List<Rect>();

        public RedactedText(string text, float fontSize, float width = float.PositiveInfinity)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("redacted");
            generateVisualContent += Draw;
            Set(text, fontSize, width);
        }

        public void Set(string text, float fontSize, float width = float.PositiveInfinity)
        {
            float glyph = fontSize * 0.55f, line = fontSize * 1.3f, bar = fontSize * 0.86f, x = 0f, y = 0f, start = 0f, widest = 0f;
            bars.Clear();
            void Close()
            {
                if (x > start) bars.Add(new Rect(start, y + (line - bar) * 0.5f, x - start, bar));
                widest = Mathf.Max(widest, x);
            }
            foreach (string word in text.Split(' '))
            {
                float length = word.Length * glyph;
                if (x > 0f && x + glyph + length > width) { Close(); y += line; x = start = 0f; }
                else if (x > start) x += glyph;
                x += length;
                if (word.Length == 0 || ".,;:".IndexOf(word[word.Length - 1]) < 0) continue;
                Close();
                start = x += glyph;
            }
            Close();
            style.width = widest;
            style.height = y + line;
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            p.fillColor = Bar;
            foreach (var bar in bars)
            {
                p.BeginPath();
                p.MoveTo(new Vector2(bar.xMin, bar.yMin));
                p.LineTo(new Vector2(bar.xMax, bar.yMin));
                p.LineTo(new Vector2(bar.xMax, bar.yMax));
                p.LineTo(new Vector2(bar.xMin, bar.yMax));
                p.ClosePath();
                p.Fill();
            }
        }
    }

    /// <summary>One file in the list: a name, or the bar where a name would be.</summary>
    public class FileItem : MenuItem
    {
        readonly RedactedText bars = new RedactedText("", 20f);
        readonly Label chapter = new Label { pickingMode = PickingMode.Ignore };
        public Nostrapedia.Entry Entry { get; private set; }

        public FileItem()
        {
            AddToClassList("menu-item");
            AddToClassList("menu-item--small");
            AddToClassList("file-item");
            chapter.AddToClassList("file-item__chapter");
            Insert(0, bars);
            Add(chapter);
        }

        public void Show(Nostrapedia.Entry entry, bool open, string name, bool dead)
        {
            Entry = entry;
            label = open ? name : "";
            bars.Set(open ? "" : entry.name, 20f);
            bars.style.display = open ? DisplayStyle.None : DisplayStyle.Flex;
            chapter.text = !open ? NostrapediaView.Chapter(entry) : dead ? "Deceased" : "";
            chapter.EnableInClassList("file-item__chapter--dead", open && dead);
            detail = open ? $"{entry.title}." : NostrapediaView.Notice(entry);
        }
    }

    /// <summary>The Nostrapedia: a list of files by section, and the page each one opens. The person stands on the ridge beside it.</summary>
    public class NostrapediaView
    {
        const float TextSize = 19f, TextWidth = 640f;

        public readonly List<VisualElement> Lines = new List<VisualElement>();
        public readonly List<VisualElement> PageLines = new List<VisualElement>();
        /// <summary>The file being looked at, or null before the first one.</summary>
        public FileItem Current { get; private set; }

        readonly Nostrapedia files;
        readonly WandererStage stage;
        readonly Action changed;
        readonly ChipRow sections;
        readonly List<FileItem> items = new List<FileItem>();
        readonly MenuItem listBack, pageBack;
        readonly VisualElement head = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly ScrollView page = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
        int section;
        ExpeditionSave save;
        Nostrapedia.Entry[] entries = Array.Empty<Nostrapedia.Entry>();
        /// <summary>More than fit are scrolled through. On a phone the whole view does that already.</summary>
        readonly ScrollView list;

        public NostrapediaView(VisualElement listRoot, VisualElement pageRoot, Nostrapedia files, WandererStage stage, Action changed, Action opened, Action back)
        {
            this.files = files;
            this.stage = stage;
            this.changed = changed;

            Text(listRoot, "NOSTRAPEDIA", "view__title");
            sections = new ChipRow("", Mobile.On ? "" : "Left and right change the section.", Array.ConvertAll(files.sections, s => s.title), () => section, OpenSection);
            listRoot.Add(sections);
            int most = 0;
            foreach (var s in files.sections) most = Mathf.Max(most, s.entries.Length);
            var shelf = new VisualElement { pickingMode = PickingMode.Ignore };
            shelf.AddToClassList("files");
            listRoot.Add(shelf);
            var rows = Mobile.Rows(shelf);
            if (!Mobile.On)
            {
                list = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
                list.AddToClassList("files__list");
                list.verticalScrollerVisibility = list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
                shelf.Add(list);
                rows = list;
            }
            for (int i = 0; i < most; i++)
            {
                var item = new FileItem();
                item.Chosen += () => { Preview(item); opened(); };
                if (list != null) item.RegisterCallback<FocusInEvent>(_ => list.ScrollTo(item));
                items.Add(item);
                rows.Add(item);
            }
            listBack = Back(listRoot, back);

            pageRoot.Add(head);
            page.AddToClassList("file__page");
            page.verticalScrollerVisibility = page.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            pageRoot.Add(page);
            pageBack = Back(pageRoot, back);
            PageLines.Add(pageBack);
        }

        public static string Chapter(Nostrapedia.Entry entry) => string.IsNullOrEmpty(entry.until) ? "Chapter " + Roman(entry.chapter) : "Not met yet";
        public static string Notice(Nostrapedia.Entry entry) => string.IsNullOrEmpty(entry.until) ? $"Classified. This file will be declassified in {Chapter(entry)}." : "Classified. This file will be declassified once you have met them.";

        /// <summary>One line for the main menu.</summary>
        public static string Summary(Nostrapedia files, ExpeditionSave save)
        {
            int open = 0, total = 0;
            foreach (var s in files.sections)
                foreach (var entry in files.Of(s, save)) { total++; if (files.IsOpen(entry, save)) open++; }
            if (open == total) return "Files on the galaxy and the people in it.";
            return open == 0 ? "Files on the galaxy and the people in it. All of them are still classified." : $"Files on the galaxy and the people in it. {open} of {total} declassified.";
        }

        public void Begin(ExpeditionSave from)
        {
            save = from;
            for (int i = 0; i < files.sections.Length; i++) sections.Set(i, Nostrapedia.Name(files.sections[i], save), !files.IsNamed(files.sections[i], save));
            OpenSection(section);
        }

        public IEnumerable<VisualElement> Everything()
        {
            yield return sections;
            foreach (var item in items) yield return item;
            yield return listBack;
            yield return pageBack;
        }

        void OpenSection(int index)
        {
            section = index;
            entries = files.Of(files.sections[index], save);
            Lines.Clear();
            Lines.Add(sections);
            for (int i = 0; i < items.Count; i++)
            {
                bool used = i < entries.Length;
                items[i].style.display = used ? DisplayStyle.Flex : DisplayStyle.None;
                if (!used) continue;
                items[i].Show(entries[i], files.IsOpen(entries[i], save), Nostrapedia.Who(entries[i], save), Nostrapedia.Deceased(entries[i], save) != null);
                Lines.Add(items[i]);
            }
            Lines.Add(listBack);
            sections.Refresh();
            if (list != null) list.scrollOffset = Vector2.zero;
            Preview(items[0]);
        }

        /// <summary>Stands this file's subject on the ridge and gets the page ready.</summary>
        public void Preview(FileItem item)
        {
            Current = item;
            var entry = item.Entry;
            bool open = files.IsOpen(entry, save);
            // Whoever has gone dark beside this wanderer looks it here as well
            var moved = open ? Nostrapedia.Moved(entry, save) : null;
            if (entry.look != null) stage.Show(entry.look);
            else if (entry.body != null) stage.ShowFigure(entry.body, !open, moved.HasValue ? Morals.Dusk(moved.Value.at, moved.Value.file) : 0f);
            Write(entry, open);
            changed();
        }

        /// <summary>The next or previous file of the section.</summary>
        public void Turn(int direction)
        {
            int count = entries.Length;
            if (count > 1) Preview(items[(items.IndexOf(Current) + direction + count) % count]);
        }

        public void Scroll(int direction) => page.scrollOffset += new Vector2(0f, direction * 110f);

        void Write(Nostrapedia.Entry entry, bool open)
        {
            head.Clear();
            page.Clear();
            page.scrollOffset = Vector2.zero;
            pageBack.detail = Mobile.On ? "" : "Up and down scroll." + (entries.Length > 1 ? " Left and right turn to the next file." : "");

            if (open) Text(head, Nostrapedia.Who(entry, save).ToUpperInvariant(), "file__name");
            else Strike(head, entry.name, 34f, "file__name--redacted");
            Text(head, open ? entry.title : Notice(entry), open ? "file__title" : "file__notice");

            string where = open ? Nostrapedia.Deceased(entry, save) : null;
            if (where != null)
            {
                Text(head, "DECEASED", "file__dead");
                Fact("Status", "Deceased");
                Fact("Died", where);
            }
            foreach (var fact in entry.facts)
            {
                if (where != null && fact.label == "Status") continue;
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.AddToClassList("fact");
                page.Add(row);
                if (open)
                {
                    Text(row, where != null && fact.label == "Died" ? "Died before" : fact.label, "fact__label");
                    Text(row, Nostrapedia.Value(entry, fact, save), "fact__value");
                }
                else
                {
                    var label = new VisualElement { pickingMode = PickingMode.Ignore };
                    label.AddToClassList("fact__label");
                    row.Add(label);
                    Strike(label, fact.label, 16f);
                    Strike(row, fact.value, TextSize, null, 450f);
                }
            }
            Paragraph(Nostrapedia.Told(entry, entry.stance, save), open, "file__stance");
            foreach (string paragraph in entry.text) Paragraph(Nostrapedia.Told(entry, paragraph, save), open, "file__text");
        }

        void Fact(string label, string value)
        {
            var row = new VisualElement { pickingMode = PickingMode.Ignore };
            row.AddToClassList("fact");
            page.Add(row);
            Text(row, label, "fact__label");
            Text(row, value, "fact__value");
        }

        void Paragraph(string text, bool open, string style)
        {
            if (string.IsNullOrEmpty(text)) return;
            if (open) Text(page, text, style);
            else Strike(page, text, TextSize, "file__text--redacted", TextWidth);
        }

        static void Strike(VisualElement parent, string text, float size, string style = null, float width = float.PositiveInfinity)
        {
            var bars = new RedactedText(text, size, width);
            if (style != null) bars.AddToClassList(style);
            parent.Add(bars);
        }

        static void Text(VisualElement parent, string text, string style)
        {
            var label = new Label(text) { pickingMode = PickingMode.Ignore };
            label.AddToClassList(style);
            parent.Add(label);
        }

        static MenuItem Back(VisualElement parent, Action chosen)
        {
            var item = new MenuItem { label = "BACK" };
            item.AddToClassList("menu-item");
            item.AddToClassList("menu-item--small");
            item.AddToClassList("files__back");
            item.Chosen += chosen;
            parent.Add(item);
            return item;
        }

        static string Roman(int number)
        {
            string text = "";
            foreach (var (value, numeral) in new[] { (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I") })
                for (; number >= value; number -= value) text += numeral;
            return text;
        }
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One line of the sheet: something to make, to wear, to take or to go to.</summary>
    public class CraftRow
    {
        public string item, label, note = "", about = "";
        /// <summary>A line that cannot be chosen: the name of a group.</summary>
        public bool heading;
        /// <summary>Not possible right now. It can still be read.</summary>
        public bool dim;
        public Action chosen;
    }

    public class CraftPage
    {
        public string title = "", foot = "", empty = "Nothing here yet.";
        public string[] tabs = Array.Empty<string>();
        public int tab;
        public Action<int> turn;
        public List<CraftRow> rows = new List<CraftRow>();
    }

    /// <summary>
    /// The sheet that opens over the world: the bag, everything that can be made, what is worn, chests, mannequins and the teleporters.
    /// It only shows pages; Camp decides what is on them.
    /// </summary>
    public class CraftSheet
    {
        readonly VisualElement box, tabs, details, writing;
        readonly ScrollView rows;
        readonly Label title, foot, name, note, about, ask;
        readonly ItemIcon icon;
        readonly TextField words;
        readonly List<MenuItem> lines = new List<MenuItem>();
        CraftPage page;
        /// <summary>The line whose details are shown.</summary>
        CraftRow picked;
        Action<string> done;
        float ready;
        int focused;
        /// <summary>The line that was tapped last. A finger covers what it is about to do, so the first tap only shows it and the second does it.</summary>
        int tapped;
        readonly MenuItem choose;

        /// <summary>The word in the corner that closes it, for fingers and mice.</summary>
        public event Action Closing;
        public bool Open { get; private set; }
        public bool Writing { get; private set; }

        public CraftSheet(VisualElement root)
        {
            box = root.Q("craft"); tabs = root.Q("craftTabs"); details = root.Q("craftDetails"); writing = root.Q("craftWriting");
            rows = root.Q<ScrollView>("craftRows");
            rows.verticalScrollerVisibility = rows.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            rows.focusable = false;
            title = root.Q<Label>("craftTitle"); foot = root.Q<Label>("craftFoot"); name = root.Q<Label>("craftName"); note = root.Q<Label>("craftNote"); about = root.Q<Label>("craftAbout"); ask = root.Q<Label>("craftAsk");
            var away = new Label("Close");
            away.AddToClassList("craft__tab");
            away.AddToClassList("craft__close");
            away.RegisterCallback<ClickEvent>(_ => Closing?.Invoke());
            tabs.parent.Add(away);
            icon = new ItemIcon();
            icon.AddToClassList("icon--big");
            details.Insert(0, icon);
            if (Mobile.On)
            {
                choose = new MenuItem { label = "Choose" };
                choose.AddToClassList("craft__row");
                choose.AddToClassList("craft__choose");
                choose.Chosen += () => { if (picked?.chosen != null && Time.unscaledTime >= ready) picked.chosen(); };
                details.Add(choose);
                // On its way down to the line, which would act on it.
                rows.RegisterCallback<ClickEvent>(e =>
                {
                    int index = lines.IndexOf(e.target as MenuItem);
                    if (index < 0 || index == tapped) return;
                    tapped = index;
                    e.StopPropagation();
                }, TrickleDown.TrickleDown);
            }
            words = new TextField { maxLength = 90 };
            words.AddToClassList("craft__words");
            writing.Add(words);
            var ok = new MenuItem { label = "Done" };
            ok.AddToClassList("craft__row");
            ok.Chosen += Finish;
            writing.Add(ok);
            // Enter in the line means the same as the button under it.
            words.RegisterCallback<KeyDownEvent>(e => { if (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) { e.StopPropagation(); Finish(); } }, TrickleDown.TrickleDown);
        }

        public void Show(CraftPage next)
        {
            bool same = Open && page != null && page.title == next.title && page.tab == next.tab;
            if (!same) focused = 0;
            if (!Open) ready = Time.unscaledTime + 0.2f;      // the button that opens it also means "choose"
            page = next;
            Open = true;
            Writing = false;
            box.EnableInClassList("is-on", true);
            box.EnableInClassList("is-writing", false);
            box.pickingMode = PickingMode.Position;
            title.text = next.title;
            foot.text = next.foot;
            tabs.Clear();
            for (int i = 0; i < next.tabs.Length; i++)
            {
                int which = i;
                var tab = new Label(next.tabs[i]);
                tab.AddToClassList("craft__tab");
                tab.EnableInClassList("is-chosen", i == next.tab);
                tab.RegisterCallback<ClickEvent>(_ => next.turn?.Invoke(which));
                tabs.Add(tab);
            }
            var kept = rows.scrollOffset;
            rows.Clear();
            lines.Clear();
            foreach (var row in next.rows)
            {
                if (row.heading)
                {
                    var head = new Label(row.label);
                    head.AddToClassList("craft__group");
                    rows.Add(head);
                    continue;
                }
                var line = new MenuItem { label = row.label };
                line.AddToClassList("craft__row");
                line.EnableInClassList("is-dim", row.dim);
                if (row.item != null) line.Insert(0, new ItemIcon { Item = Items.Get(row.item) });
                var side = new Label(row.note) { pickingMode = PickingMode.Ignore };
                side.AddToClassList("craft__side");
                line.Add(side);
                int index = lines.Count;
                line.RegisterCallback<FocusEvent>(_ => { focused = index; foreach (var l in lines) l.EnableInClassList("is-picked", l == line); Tell(row); });
                line.Chosen += () => { if (Time.unscaledTime >= ready) row.chosen?.Invoke(); };
                lines.Add(line);
                rows.Add(line);
            }
            if (lines.Count == 0)
            {
                var none = new Label(next.empty);
                none.AddToClassList("craft__empty");
                rows.Add(none);
                Tell(null);
                return;
            }
            tapped = focused = Mathf.Clamp(focused, 0, lines.Count - 1);
            rows.scrollOffset = same ? kept : Vector2.zero;
            lines[focused].Focus();
        }

        void Tell(CraftRow row)
        {
            details.EnableInClassList("is-on", row != null);
            picked = row;
            if (row == null) return;
            icon.style.display = row.item != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (row.item != null) icon.Item = Items.Get(row.item);
            name.text = row.label;
            note.text = row.note;
            about.text = row.about;
            if (choose != null) { choose.style.display = row.chosen != null ? DisplayStyle.Flex : DisplayStyle.None; choose.EnableInClassList("is-dim", row.dim); }
        }

        /// <summary>Asks for a line of text.</summary>
        public void Write(string heading, string question, string before, int most, Action<string> then)
        {
            Show(new CraftPage { title = heading, empty = "" });
            Writing = true;
            done = then;
            ask.text = question;
            words.maxLength = most;
            words.value = before;
            box.EnableInClassList("is-writing", true);
            words.Focus();
        }

        void Finish()
        {
            if (!Writing || Time.unscaledTime < ready) return;
            Writing = false;
            // Rich text tags in what somebody writes are not markup.
            string text = words.value.Replace("<", "").Replace(">", "").Trim();
            Close();
            done?.Invoke(text);
        }

        public void Close()
        {
            Open = Writing = false;
            page = null;
            box.EnableInClassList("is-on", false);
            box.pickingMode = PickingMode.Ignore;
            rows.Clear();
            lines.Clear();
        }

        /// <summary>The arrows: up and down the list, left and right through the tabs.</summary>
        public void Move(int down, int right)
        {
            if (Writing || page == null) return;
            if (right != 0 && page.tabs.Length > 1) { page.turn?.Invoke((page.tab + right + page.tabs.Length) % page.tabs.Length); return; }
            if (down == 0 || lines.Count == 0) return;
            var next = lines[(focused + down + lines.Count) % lines.Count];
            next.Focus();
            rows.ScrollTo(next);
        }
    }
}

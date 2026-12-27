using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One scene in the list.</summary>
    public class CutItem : MenuItem
    {
        public readonly Cutscenes.Cut Cut;

        public CutItem(Cutscenes.Cut cut, string title)
        {
            Cut = cut;
            label = title;
            detail = Mobile.On ? "Nothing is saved. Skip brings you back here." : "Nothing is saved. Esc brings you back here.";
            AddToClassList("cut");
            var about = new Label($"{cut.chapter}  \u00b7  {cut.about}") { pickingMode = PickingMode.Ignore };
            about.AddToClassList("cut__about");
            Add(about);
        }
    }

    /// <summary>The scenes this wanderer has reached, to be watched again, and how many are still to come.</summary>
    public class CutscenesView
    {
        public readonly List<VisualElement> Lines = new List<VisualElement>();
        /// <summary>The scene that was watched last, or the first line.</summary>
        public VisualElement Current { get; private set; }

        readonly ScrollView list = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
        readonly Label note = new Label { pickingMode = PickingMode.Ignore };
        readonly MenuItem back = new MenuItem { label = "BACK" };
        readonly Action<Cutscenes.Cut> chosen;
        readonly Action<VisualElement> watch;

        public CutscenesView(VisualElement root, Action<Cutscenes.Cut> chosen, Action<VisualElement> watch, Action leave)
        {
            this.chosen = chosen;
            this.watch = watch;
            var title = new Label("CUTSCENES") { pickingMode = PickingMode.Ignore };
            title.AddToClassList("view__title");
            root.Add(title);
            list.AddToClassList("people");
            list.AddToClassList("cuts");
            list.verticalScrollerVisibility = list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            root.Add(list);
            note.AddToClassList("slots__note");
            root.Add(note);
            back.AddToClassList("menu-item");
            back.AddToClassList("menu-item--small");
            back.Chosen += leave;
            root.Add(back);
            watch(back);
        }

        /// <param name="last">The scene they have just come back from. Null for none.</param>
        public void Begin(ExpeditionSave save, string last = null)
        {
            list.Clear();
            Lines.Clear();
            Current = null;
            foreach (var cut in Cutscenes.All)
            {
                if (!Cutscenes.Reached(cut, save)) continue;
                var item = new CutItem(cut, Cutscenes.Title(cut, save));
                item.Chosen += () => chosen(cut);
                list.Add(item);
                Lines.Add(item);
                watch(item);
                if (cut.id == last) Current = item;
            }
            int left = Cutscenes.All.Length - Lines.Count;
            note.text = Lines.Count == 0 ? $"Nothing yet. {left} to find as you play." : left == 0 ? "You have found every cutscene." : $"{left} more to find as you play on.";
            Lines.Add(back);
            Current ??= Lines[0];
        }

        public void Reveal(VisualElement line) { if (list.Contains(line)) list.ScrollTo(line); }
    }
}
